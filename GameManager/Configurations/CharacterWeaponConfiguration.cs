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
    public class CharacterWeaponConfiguration: IEntityTypeConfiguration<CharacterWeapon>
    {
        public void Configure(EntityTypeBuilder<CharacterWeapon> builder)
        {
            builder.HasKey(cw => new
            {
                cw.CharacterId,
                cw.WeaponId
            });

            builder.HasOne(cw => cw.Character)
                .WithMany(c => c.CharacterWeapons)
                .HasForeignKey(cw => cw.CharacterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cw => cw.Weapon)
                .WithMany(w => w.CharacterWeapons)
                .HasForeignKey(cw => cw.WeaponId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new CharacterWeapon
                {
                    CharacterId = 27,
                    WeaponId = 14
                },
                new CharacterWeapon
                {
                    CharacterId = 27,
                    WeaponId = 16
                },
                new CharacterWeapon
                {
                    CharacterId = 28,
                    WeaponId = 15
                }
            );
        }
    }
}
