using GameManager.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameManager.Configurations
{
    public class GameConfiguration: IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Genre)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(g => g.ReleaseYear)
                .IsRequired();

            builder.Property(g => g.AgeRating)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(g => g.Developer)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(g => g.User)
                .WithMany(u => u.Games)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Game
                {
                    Id = 12,
                    Title = "Resident Evil Requiem",
                    Genre = "Survival Horror",
                    ReleaseYear = 2026,
                    AgeRating = "M",
                    Developer = "Capcom"
                }
            );
        }
    }
}
