namespace Ssdata.Api.Models;

public record LoginRequest(string UserId, string Password);

public record LoginResponse(
    string Token,
    DateTime ExpiresAtUtc,
    string UserId,
    string UserCode,
    int UserGroup,
    string BranchCode,
    string? StoreCode
);

public record ItemCatalogDto(
    string ItemCode,
    string ItemName,
    string? ScientificName,
    string? UnitCode,
    string? UnitName,
    string? ClassifCode,
    string? ClassifNameAr,
    decimal CostPrice,
    decimal SalePrice,
    decimal SalePriceWithTax,
    decimal TaxPercent,
    string? PrimaryBarcode,
    string? ItemExpiry,
    string? ItemNoMoreUse,
    byte ItemArchive,
    DateTime? LastUpdate
);

public record StockBalanceDto(
    string BranchCode,
    string? BranchName,
    string StoreCode,
    string? StoreName,
    string ItemCode,
    string ItemName,
    decimal NowQty,
    decimal NowCostPrice,
    decimal SalePrice,
    decimal SalePriceWithTax,
    string? ItemExpiry,
    DateTime? ModifLastUpdate
);

public record DailySalesSummaryDto(
    string BranchCode,
    string? BranchName,
    DateTime SaleDate,
    string DocCode,
    decimal DocNumber,
    string PaymentType,
    string UserCode,
    byte Currency,
    decimal Rate,
    decimal TotalPayment,
    decimal TotalPaymentBc,
    DateTime? LastTransTime
);

public record PostStockLineRequest(
    string BranchCode,
    string DocCode,
    decimal DocNumber,
    DateTime DocDate,
    string StoreCode,
    string ItemCode,
    decimal QtyDelta,
    decimal UnitPrice,
    decimal SalePrice,
    DateTime? ItemExpiryDate = null
);

public record CloseShiftRequest(
    string BranchCode,
    string CashierCode,
    string PaymentType,
    DateTime TransTime,
    decimal MoneyValue1,
    decimal MoneyValue2,
    decimal UpToSalesDocNumber,
    decimal UserCashInHand,
    decimal MoneyValueSales,
    decimal MoneyValueRet,
    byte Currency = 1,
    decimal RateAvg = 1m,
    string? BankCode = null
);

public record MonthlyOverviewDto(
    string YearMonth,
    int SalesInvoicesCount,
    decimal TotalSalesValue,
    decimal ItemMasterCostTotal,
    decimal GrossMarginFromItemCost,
    decimal CustomerReturnsValue,
    int PurchaseInvoicesCount,
    decimal TotalPurchasesValue,
    decimal SupplierReturnsValue,
    decimal InventorySurplusValue,
    decimal InventoryShortageValue
);

public record TopItemReportDto(
    string ItemCode,
    string ItemName,
    string? MainBarcode,
    int InvoicesCount,
    decimal TotalSoldQty,
    decimal TotalSalesValue,
    decimal TotalCostValue,
    decimal GrossProfit,
    decimal CurrentStockQty
);

public record UserPerformanceDto(
    string UserCode,
    string UserId,
    string? UserGroup,
    int SalesInvoicesCount,
    decimal TotalSalesValue,
    int CustomerReturnsCount,
    decimal CustomerReturnsValue,
    int PurchaseInvoicesCount,
    decimal TotalPurchasesValue,
    DateTime? LastActivityTime
);

public record CustomerSummaryDto(
    string BranchCustCode,
    string BranchCustName,
    string? MobileNo,
    string? ZoneName,
    string? StreetName1,
    int InvoicesCount,
    decimal TotalInvoicesValue,
    decimal TotalPaidValue,
    DateTime? LastOrderTime
);

public record StockDiscrepancyDto(
    string StoreCode,
    string ItemCode,
    string ItemName,
    decimal StkBalQty,
    decimal StkBalExpiryQty,
    decimal QtyDiff
);

public record ExpiringStockDto(
    string StoreCode,
    string ItemCode,
    string ItemName,
    DateTime ItemExpiryDate,
    decimal ItemQty,
    decimal UnitCost,
    decimal TotalCostAtRisk,
    int DaysToExpiry
);