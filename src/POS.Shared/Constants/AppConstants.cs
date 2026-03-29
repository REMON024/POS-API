namespace POS.Shared.Constants;

public static class AppConstants
{
    public static class OrderNumber
    {
        public const string Prefix    = "TXN-";
        public const int    PadLength = 5;
    }

    public static class Pagination
    {
        public const int DefaultPage     = 1;
        public const int DefaultPageSize = 20;
        public const int MaxPageSize     = 100;
    }

    public static class Stock
    {
        public const int DefaultReorderThreshold = 10;
    }

    public static class Loyalty
    {
        public const int PointsPerCurrencyUnit = 1;   // 1 point per 1 currency spent
        public const int PointsRedemptionValue = 1;   // 1 point = 1 currency unit
    }

    public static class Auth
    {
        public const int MaxFailedAttempts      = 5;
        public const int LockoutDurationMinutes = 30;
        public const int SessionExpiryMinutes   = 480; // 8-hour shift
    }

    public static class Claim
    {
        public const string UserId    = "sub";
        public const string Email     = "email";
        public const string Role      = "role";
        public const string FirstName = "firstName";
        public const string LastName  = "lastName";
    }
}
