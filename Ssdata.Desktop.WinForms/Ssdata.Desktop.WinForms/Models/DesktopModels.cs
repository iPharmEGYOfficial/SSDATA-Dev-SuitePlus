namespace Ssdata.Desktop.WinForms.Models;

public sealed class UserSessionDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserCode { get; set; } = string.Empty;
    public int UserGroup { get; set; }
    public string BranchCode { get; set; } = string.Empty;
    public string? StoreCode { get; set; }
}

public sealed class ItemCatalogDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string? ScientificName { get; set; }
    public string? PrimaryBarcode { get; set; }
    public string? UnitCode { get; set; }
    public string? UnitName { get; set; }
    public string? ClassifCode { get; set; }
    public string? ClassifNameAr { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal SalePriceWithTax { get; set; }
    public decimal TaxPercent { get; set; }
    public string? ItemExpiry { get; set; }
    public string? ItemNoMoreUse { get; set; }
    public byte ItemArchive { get; set; }
    public DateTime? LastUpdate { get; set; }
}

public sealed class StockBalanceDto
{
    public string BranchCode { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string StoreCode { get; set; } = string.Empty;
    public string? StoreName { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal NowQty { get; set; }
    public decimal NowCostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal SalePriceWithTax { get; set; }
    public string? ItemExpiry { get; set; }
    public DateTime? ModifLastUpdate { get; set; }
}

public sealed record PostStockLineRequest(
    string BranchCode,
    string DocCode,
    decimal DocNumber,
    DateTime DocDate,
    string StoreCode,
    string ItemCode,
    decimal QtyDelta,
    decimal UnitPrice,
    decimal SalePrice,
    DateTime? ItemExpiryDate
);

public sealed record CloseShiftRequest(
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
    int Currency,
    decimal RateAvg,
    string? BankCode
);

public sealed class MonthlyOverviewDto
{
    public string YearMonth { get; set; } = string.Empty;
    public int SalesInvoicesCount { get; set; }
    public decimal TotalSalesValue { get; set; }
    public decimal ItemMasterCostTotal { get; set; }
    public decimal GrossMarginFromItemCost { get; set; }
    public decimal CustomerReturnsValue { get; set; }
    public int PurchaseInvoicesCount { get; set; }
    public decimal TotalPurchasesValue { get; set; }
    public decimal SupplierReturnsValue { get; set; }
    public decimal InventorySurplusValue { get; set; }
    public decimal InventoryShortageValue { get; set; }
}

public sealed class TopItemReportDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string? MainBarcode { get; set; }
    public int InvoicesCount { get; set; }
    public decimal TotalSoldQty { get; set; }
    public decimal TotalSalesValue { get; set; }
    public decimal TotalCostValue { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal CurrentStockQty { get; set; }
}

public sealed class UserPerformanceDto
{
    public string UserCode { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string? UserGroup { get; set; }
    public int SalesInvoicesCount { get; set; }
    public decimal TotalSalesValue { get; set; }
    public int CustomerReturnsCount { get; set; }
    public decimal CustomerReturnsValue { get; set; }
    public int PurchaseInvoicesCount { get; set; }
    public decimal TotalPurchasesValue { get; set; }
    public DateTime? LastActivityTime { get; set; }
}

public sealed class CustomerSummaryDto
{
    public string BranchCustCode { get; set; } = string.Empty;
    public string BranchCustName { get; set; } = string.Empty;
    public string? MobileNo { get; set; }
    public string? ZoneName { get; set; }
    public string? StreetName1 { get; set; }
    public int InvoicesCount { get; set; }
    public decimal TotalInvoicesValue { get; set; }
    public decimal TotalPaidValue { get; set; }
    public DateTime? LastOrderTime { get; set; }
}

public sealed class StockDiscrepancyDto
{
    public string StoreCode { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal StkBalQty { get; set; }
    public decimal StkBalExpiryQty { get; set; }
    public decimal QtyDiff { get; set; }
}

public sealed class ExpiringStockDto
{
    public string StoreCode { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public DateTime ItemExpiryDate { get; set; }
    public decimal ItemQty { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCostAtRisk { get; set; }
    public int DaysToExpiry { get; set; }
}