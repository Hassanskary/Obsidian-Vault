namespace DeliverApp.Data
{
    public class DAppContext : IdentityDbContext<ApplicationUser>
    {
        public DAppContext(DbContextOptions<DAppContext> options) : base(options)
        {

        }
    }
}
