using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Ssdata.Api.Models;
using Ssdata.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddSingleton<SsdataRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowDashboardAndMobile", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowDashboardAndMobile");

app.UseAuthentication();
app.UseAuthorization();

static bool HasBranchAccess(ClaimsPrincipal user, string branchCode)
{
    var groupClaim = user.FindFirst("usergroup")?.Value;
    if (groupClaim is "1" or "10") return true;

    var userBranch = user.FindFirst("branchcode")?.Value;
    return string.Equals(userBranch, branchCode, StringComparison.OrdinalIgnoreCase);
}

app.MapGet("/api/v1/health", async (SsdataRepository repo, CancellationToken ct) =>
{
    try
    {
        var dbOk = await repo.CheckHealthAsync(ct);
        return dbOk
            ? Results.Ok(new { status = "Healthy", database = "Connected", utcTime = DateTime.UtcNow })
            : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception ex)
    {
        return Results.Json(
            new { status = "Unhealthy", database = "Disconnected", error = ex.Message },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapPost("/api/v1/auth/login", async (LoginRequest req, SsdataRepository repo, CancellationToken ct) =>
{
    var user = await repo.ValidateUserAsync(req.UserId, req.Password, ct);
    if (user is null)
        return Results.Unauthorized();

    var expires = DateTime.UtcNow.AddMinutes(builder.Configuration.GetValue<int>("Jwt:ExpireMinutes", 480));
    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Value.UserId),
        new Claim("usercode", user.Value.UserCode),
        new Claim("usergroup", user.Value.UserGroup.ToString()),
        new Claim("branchcode", user.Value.BranchCode),
        new Claim("storecode", user.Value.StoreCode ?? string.Empty)
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var tokenDescriptor = new JwtSecurityToken(
        issuer: jwtIssuer,
        audience: jwtAudience,
        claims: claims,
        expires: expires,
        signingCredentials: creds
    );

    var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

    return Results.Ok(new LoginResponse(
        Token: tokenString,
        ExpiresAtUtc: expires,
        UserId: user.Value.UserId,
        UserCode: user.Value.UserCode,
        UserGroup: user.Value.UserGroup,
        BranchCode: user.Value.BranchCode,
        StoreCode: user.Value.StoreCode
    ));
});

app.MapGet("/api/v1/items", async (
    string? search,
    int page,
    int pageSize,
    DateTime? updatedAfter,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var items = await repo.GetItemsAsync(
        search,
        page == 0 ? 1 : page,
        pageSize == 0 ? 50 : pageSize,
        updatedAfter,
        ct);
    return Results.Ok(items);
}).RequireAuthorization();

app.MapGet("/api/v1/stock/balances", async (
    string branchCode,
    string? storeCode,
    string? itemCode,
    ClaimsPrincipal user,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    if (!HasBranchAccess(user, branchCode))
        return Results.Forbid();

    var balances = await repo.GetStockBalancesAsync(branchCode, storeCode, itemCode, ct);
    return Results.Ok(balances);
}).RequireAuthorization();

app.MapPost("/api/v1/stock/transactions", async (
    PostStockLineRequest req,
    ClaimsPrincipal user,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    if (!HasBranchAccess(user, req.BranchCode))
        return Results.Forbid();

    var userCode = user.FindFirst("usercode")?.Value ?? "SYS";

    try
    {
        await repo.PostStockLineAsync(req, userCode, ct);
        return Results.Ok(new { message = "تم ترحيل الحركة وتحديث الرصيد بنجاح." });
    }
    catch (SqlException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}).RequireAuthorization();

app.MapPost("/api/v1/shifts/close", async (
    CloseShiftRequest req,
    ClaimsPrincipal user,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    if (!HasBranchAccess(user, req.BranchCode))
        return Results.Forbid();

    var userCode = user.FindFirst("usercode")?.Value ?? "SYS";

    try
    {
        await repo.CloseShiftAsync(req, userCode, ct);
        return Results.Ok(new { message = "تم حفظ إقفال الوردية بنجاح." });
    }
    catch (SqlException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}).RequireAuthorization();

app.MapGet("/api/v1/reports/sales-daily", async (
    string branchCode,
    DateTime? date,
    ClaimsPrincipal user,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    if (!HasBranchAccess(user, branchCode))
        return Results.Forbid();

    var summary = await repo.GetDailySalesAsync(branchCode, date ?? DateTime.Today, ct);
    return Results.Ok(summary);
}).RequireAuthorization();

app.MapGet("/api/v1/reports/monthly-overview", async (
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var overview = await repo.GetMonthlyOverviewAsync(ct);
    return Results.Ok(overview);
}).RequireAuthorization();

app.MapGet("/api/v1/reports/top-items", async (
    int? top,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var topItems = await repo.GetTopItemsAsync(top ?? 30, ct);
    return Results.Ok(topItems);
}).RequireAuthorization();

app.MapGet("/api/v1/reports/users-performance", async (
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var usersPerf = await repo.GetUsersPerformanceAsync(ct);
    return Results.Ok(usersPerf);
}).RequireAuthorization();

app.MapGet("/api/v1/reports/customers-summary", async (
    int? top,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var customers = await repo.GetCustomersSummaryAsync(top ?? 30, ct);
    return Results.Ok(customers);
}).RequireAuthorization();

app.MapGet("/api/v1/stock/discrepancies", async (
    int? top,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var discrepancies = await repo.GetStockDiscrepanciesAsync(top ?? 30, ct);
    return Results.Ok(discrepancies);
}).RequireAuthorization();

app.MapGet("/api/v1/stock/expiring", async (
    int? daysAhead,
    int? top,
    SsdataRepository repo,
    CancellationToken ct) =>
{
    var expiring = await repo.GetExpiringStockAsync(daysAhead ?? 90, top ?? 30, ct);
    return Results.Ok(expiring);
}).RequireAuthorization();

app.Run();