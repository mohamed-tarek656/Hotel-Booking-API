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
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.Property(r => r.RoomNumber)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(r => r.Type)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(r => r.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(r => r.ImageUrl)
                   .HasMaxLength(500);
            builder.HasData(
    new Room
    {
        id = 1,
        RoomNumber = "101",
        Type = "Single",
        Price = 1500,
        Capacity = 2,
        ImageUrl = "room1.jpg",
        IsAvailable = true
    },

    new Room
    {
        id = 2,
        RoomNumber = "102",
        Type = "Double",
        Price = 2500,
        Capacity = 4,
        ImageUrl = "room2.jpg",
        IsAvailable = true
    }
);

        }
    }
}
