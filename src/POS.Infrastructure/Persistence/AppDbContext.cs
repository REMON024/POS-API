using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<
        ApplicationUser,
        IdentityRole,
        string,
        IdentityUserClaim<string>,
        IdentityUserRole<string>,
        IdentityUserLogin<string>,
        IdentityRoleClaim<string>,
        IdentityUserToken<string>>(options)
{
    // ── Identity tables (explicitly declared) ────────────────────────────
    public override DbSet<ApplicationUser>           Users       => Set<ApplicationUser>();
    public override DbSet<IdentityRole>              Roles       => Set<IdentityRole>();
    public override DbSet<IdentityUserRole<string>>  UserRoles   => Set<IdentityUserRole<string>>();
    public override DbSet<IdentityUserClaim<string>> UserClaims  => Set<IdentityUserClaim<string>>();
    public override DbSet<IdentityUserLogin<string>> UserLogins  => Set<IdentityUserLogin<string>>();
    public override DbSet<IdentityUserToken<string>> UserTokens  => Set<IdentityUserToken<string>>();
    public override DbSet<IdentityRoleClaim<string>> RoleClaims  => Set<IdentityRoleClaim<string>>();

    // ── Access control ───────────────────────────────────────────────────
    public DbSet<Counter>        Counters  => Set<Counter>();
    public DbSet<Session>        Sessions  => Set<Session>();

    // ── Product catalogue ────────────────────────────────────────────────
    public DbSet<Category>       Categories    => Set<Category>();
    public DbSet<Product>        Products      => Set<Product>();
    public DbSet<ProductImage>   ProductImages => Set<ProductImage>();

    // ── Inventory ────────────────────────────────────────────────────────
    public DbSet<StockLevel>     StockLevels    => Set<StockLevel>();
    public DbSet<StockMovement>  StockMovements => Set<StockMovement>();

    // ── Held carts ───────────────────────────────────────────────────────
    public DbSet<HeldCart>       HeldCarts     => Set<HeldCart>();
    public DbSet<HeldCartItem>   HeldCartItems => Set<HeldCartItem>();

    // ── Promotions & coupons ─────────────────────────────────────────────
    public DbSet<Promotion>      Promotions => Set<Promotion>();
    public DbSet<Coupon>         Coupons    => Set<Coupon>();

    // ── Loyalty ──────────────────────────────────────────────────────────
    public DbSet<LoyaltyAccount>     LoyaltyAccounts     => Set<LoyaltyAccount>();
    public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();

    // ── Orders & checkout ────────────────────────────────────────────────
    public DbSet<Order>     Orders     => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // ── Payments ─────────────────────────────────────────────────────────
    public DbSet<Payment> Payments => Set<Payment>();

    // ── Returns & refunds ────────────────────────────────────────────────
    public DbSet<OrderReturn> OrderReturns => Set<OrderReturn>();
    public DbSet<ReturnItem>  ReturnItems  => Set<ReturnItem>();

    // ── Purchase orders ──────────────────────────────────────────────────
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    // ── Audit log ────────────────────────────────────────────────────────
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // ── Menu & role-based permissions ─────────────────────────────────────
    public DbSet<Menu>               Menus               => Set<Menu>();
    public DbSet<RoleMenuPermission> RoleMenuPermissions => Set<RoleMenuPermission>();

    // ── Accounting ────────────────────────────────────────────────────────
    public DbSet<ChartOfAccount>      ChartOfAccounts      => Set<ChartOfAccount>();
    public DbSet<FiscalPeriod>        FiscalPeriods        => Set<FiscalPeriod>();
    public DbSet<JournalEntry>        JournalEntries       => Set<JournalEntry>();
    public DbSet<JournalEntryLine>    JournalEntryLines    => Set<JournalEntryLine>();
    public DbSet<CashDrawerSession>   CashDrawerSessions   => Set<CashDrawerSession>();
    public DbSet<CashDrawerTransaction> CashDrawerTransactions => Set<CashDrawerTransaction>();
    public DbSet<Expense>             Expenses             => Set<Expense>();
    public DbSet<SupplierInvoice>     SupplierInvoices     => Set<SupplierInvoice>();
    public DbSet<TaxEntry>            TaxEntries           => Set<TaxEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ── Rename Identity tables to snake_case (Postgres convention) ───
        builder.Entity<ApplicationUser>          ().ToTable("users");
        builder.Entity<IdentityRole>             ().ToTable("roles");
        builder.Entity<IdentityUserRole<string>> ().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("user_logins");
        builder.Entity<IdentityUserToken<string>>().ToTable("user_tokens");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("role_claims");

        // Apply all IEntityTypeConfiguration<T> from this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
