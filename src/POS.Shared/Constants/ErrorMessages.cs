namespace POS.Shared.Constants;

public static class ErrorMessages
{
    public static class Auth
    {
        public const string InvalidCredentials  = "Invalid email or password.";
        public const string AccountDisabled     = "Account is disabled.";
        public const string AccountLocked       = "Account is temporarily locked. Try again later.";
        public const string EmailAlreadyInUse   = "Email is already in use.";
        public const string InvalidToken        = "Token is invalid or expired.";
    }

    public static class Product
    {
        public const string NotFound            = "Product not found.";
        public const string BarcodeExists       = "A product with this barcode already exists.";
        public const string SkuExists           = "A product with this SKU already exists.";
    }

    public static class Order
    {
        public const string NotFound            = "Order not found.";
        public const string AlreadyVoided       = "Order has already been voided.";
        public const string InsufficientStock   = "Insufficient stock for one or more items.";
    }

    public static class Return
    {
        public const string NotFound            = "Return record not found.";
        public const string AlreadyProcessed    = "Return has already been processed.";
        public const string QuantityExceeds     = "Return quantity exceeds original order quantity.";
    }

    public static class Loyalty
    {
        public const string AccountNotFound     = "Loyalty account not found.";
        public const string InsufficientPoints  = "Insufficient loyalty points.";
    }

    public static class Coupon
    {
        public const string NotFound            = "Coupon not found or expired.";
        public const string MaxUsesReached      = "Coupon usage limit has been reached.";
        public const string MinOrderNotMet      = "Order total does not meet the minimum required for this coupon.";
    }
}
