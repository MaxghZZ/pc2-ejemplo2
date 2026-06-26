using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using PC212206.U202312566.Shippo.Platform.Shipping.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.UseSnakeCaseNamingConvention();
        builder.ApplyShipmentConfiguration();

        
    }
}