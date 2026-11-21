using Microsoft.EntityFrameworkCore;

namespace Discount.GRPC.Data
{
    public static class Extensions
    {
        public static IApplicationBuilder usemigration (this IApplicationBuilder app)
        {
            using var scope= app.ApplicationServices.CreateScope();
            using var dbcontext = scope.ServiceProvider.GetRequiredService<DiscountContext>();
            dbcontext.Database.Migrate();
            return app;
        }
    }
}
