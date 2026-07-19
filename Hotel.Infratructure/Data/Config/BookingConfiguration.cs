using Hotel.core.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infratructure.Data.Config
{
    public class BookingConfiguration:IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(b => b.TotalPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.Status)
                   .HasMaxLength(50);

            
            builder.HasOne(b => b.User)
                   .WithMany(u => u.Bookings)
                   .HasForeignKey(b => b.UserId);

           
            builder.HasOne(b => b.Room)
                   .WithMany(r => r.Bookings)
                   .HasForeignKey(b => b.RoomId);
            builder.HasData(

    new Booking
    {
        id = 1,
        CheckInDate = new DateTime(2025, 8, 10),
        CheckOutDate = new DateTime(2025, 8, 15),
        TotalPrice = 7500,
        Status = "Confirmed",

        UserId = 1,
        RoomId = 1
    },

    new Booking
    {
        id = 2,
        CheckInDate = new DateTime(2025, 8, 20),
        CheckOutDate = new DateTime(2025, 8, 25),
        TotalPrice = 10000,
        Status = "Pending",

        UserId = 1,
        RoomId = 2
    }
);
        }
    }
}
