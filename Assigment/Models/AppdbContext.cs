using Microsoft.EntityFrameworkCore;

namespace Assigment.Models
{
    public class AppdbContext:DbContext
    {
        public AppdbContext(DbContextOptions<AppdbContext>options):base(options) { }
        public DbSet<User> Users { get; set; }  
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<VehicleType> vehicleTypes { get; set; }
        public DbSet<Ride> Rides { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ride>().HasOne(a=>a.User).WithMany(a=>a.Rides).HasForeignKey(a=>a.UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Ride>().HasOne(a => a.Driver).WithMany(a => a.Rides).HasForeignKey(a => a.DriverId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Ride>().HasOne(a => a.VehicleType).WithMany(a => a.Rides).HasForeignKey(a => a.VehicleTypeId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
