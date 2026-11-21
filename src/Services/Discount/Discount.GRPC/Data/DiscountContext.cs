using Discount.GRPC.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.GRPC.Data
{
    public class DiscountContext:DbContext 
    {
        public DbSet<Coupon> coupons { get; set; } = default!;
        public DiscountContext (DbContextOptions<DiscountContext> options) :base (options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>()
                .HasData(
                new Coupon { Id=1, ProductName="phone x",Description="description" ,Amount=100},
                new Coupon { Id = 2, ProductName = "phone y", Description = "description", Amount = 100 }
                );
        }

    }
}
