using Microsoft.EntityFrameworkCore;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyShipmentConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Shipment>().HasKey(c => c.Id);
        
        // ID autogenerado
        builder.Entity<Shipment>()
            .Property(c => c.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        
        // ShippoIdentifier → columna
        builder.Entity<Shipment>()
            .Property(c =>c.TrackingIdentifier)
            .IsRequired()
            .HasConversion(
                vo => vo.Value,  // C# → DB: guarda el Guid
                value => new ShippoIdentifier(value));// DB → C#: reconstruye el VO
        
        
        // Índice único — previene duplicados a nivel DB
        //"No permite dos Shipment con el mismo ShippoIdentifier".
        builder.Entity<Shipment>()
            .HasIndex(c => c.TrackingIdentifier)
            .IsUnique();
        
        // CarrierId → columna
        builder.Entity<Shipment>()
            .Property(c => c.CarrieId)
            .IsRequired()
            .HasConversion(
                vo => vo.Value,
                value => new CarrierId(value));

// TransitPeriod → OwnsOne (dos columnas)
        builder.Entity<Shipment>()
            .OwnsOne(c => c.TransitPeriod, p =>
            {
                p.WithOwner().HasForeignKey("Id");
                p.Property(x => x.StartDate)
                    .IsRequired()
                    .HasColumnName("transit_start_date");
                p.Property(x => x.EndDate)
                    .IsRequired()
                    .HasColumnName("transit_end_date");
            });

// ShippingCost → OwnsOne (dos columnas)
        builder.Entity<Shipment>()
            .OwnsOne(c => c.ShippingCost, tv =>
            {
                tv.WithOwner().HasForeignKey("Id");
                tv.Property(x => x.Value)
                    .IsRequired()
                    .HasColumnName("shipping_cost_value");
                tv.Property(x => x.Currency)
                    .IsRequired()
                    .HasColumnName("shipping_cost_currency");
            });

// ShipmentStatus → string
        builder.Entity<Shipment>()
            .Property(c => c.Status)
            .IsRequired()
            .HasConversion(
                s => s.ToString(),
                value => Enum.Parse<ShipmentStatus>(value));

// Instructions — opcional
        builder.Entity<Shipment>()
            .Property(c => c.Instructions)
            .IsRequired(false);

    }
}