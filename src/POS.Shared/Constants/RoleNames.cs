namespace POS.Shared.Constants;

public static class RoleNames
{
    public const string Admin          = "Admin";
    public const string Supervisor     = "Supervisor";
    public const string InventoryStaff = "InventoryStaff";
    public const string Cashier        = "Cashier";

    public static readonly IReadOnlyList<string> All =
        [Admin, Supervisor, InventoryStaff, Cashier];
}
