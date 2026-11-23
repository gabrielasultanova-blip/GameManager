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
    public class CharacterConfiguration: IEntityTypeConfiguration<Character>
    {
        public void Configure(EntityTypeBuilder<Character> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Role)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Age)
                .IsRequired();

            builder.HasOne(c => c.Game)
                .WithMany(g => g.Characters)
                .HasForeignKey(c => c.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Character
                {
                    Id = 27,
                    FirstName = "Grace",
                    LastName = "Ashcroft",
                    Role = "FBI Analyst",
                    Age = 28,
                    GameId = 12
                },
                new Character
                {
                    Id = 28,
                    FirstName = "Leon",
                    LastName = "Kennedy",
                    Role = "Protagonist",
                    Age = 51,
                    GameId = 12
                }
            );
        }
    }
}
