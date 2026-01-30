using GiftOfTheGivers.Models;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.Data
{
    public class WebAppDbContext:DbContext
    {
        public WebAppDbContext(DbContextOptions<WebAppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<ReliefEffort> ReliefEfforts { get; set; }
        public DbSet<DisasterReport> DisasterReports { get; set; }


    }
}
