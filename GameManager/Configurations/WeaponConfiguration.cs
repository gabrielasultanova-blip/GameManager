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
    public class WeaponConfiguration: IEntityTypeConfiguration<Weapon>
    {
        public void Configure(EntityTypeBuilder<Weapon> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(w => w.Type)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(w => w.Damage)
                .IsRequired();

            builder.HasData(
                new Weapon
                {
                    Id = 14,
                    Name = "Handgun",
                    Type = "Pistol",
                    Damage = 25
                },
                new Weapon
                {
                    Id = 15,
                    Name = "Shotgun",
                    Type = "Shotgun",
                    Damage = 80
                },
                new Weapon
                {
                    Id = 16,
                    Name = "Combat Knife",
                    Type = "Melee",
                    Damage = 15
                }
            );
        }
    }
}
