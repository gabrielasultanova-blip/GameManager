using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameManager.Migrations
{
    /// <inheritdoc />
    public partial class AddFluentConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Games_GameId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterWeapons_Characters_CharacterId",
                table: "CharacterWeapons");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterWeapons_Weapons_WeaponId",
                table: "CharacterWeapons");

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "AgeRating", "Developer", "Genre", "ReleaseYear", "Title" },
                values: new object[] { 12, "M", "Capcom", "Survival Horror", 2026, "Resident Evil Requiem" });

            migrationBuilder.InsertData(
                table: "Weapons",
                columns: new[] { "Id", "Damage", "Name", "Type" },
                values: new object[,]
                {
                    { 14, 25, "Handgun", "Pistol" },
                    { 15, 80, "Shotgun", "Shotgun" },
                    { 16, 15, "Combat Knife", "Melee" }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Age", "FirstName", "GameId", "LastName", "Role" },
                values: new object[,]
                {
                    { 27, 28, "Grace", 12, "Ashcroft", "FBI Analyst" },
                    { 28, 51, "Leon", 12, "Kennedy", "Protagonist" }
                });

            migrationBuilder.InsertData(
                table: "CharacterWeapons",
                columns: new[] { "CharacterId", "WeaponId" },
                values: new object[,]
                {
                    { 27, 14 },
                    { 27, 16 },
                    { 28, 15 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Games_GameId",
                table: "Characters",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterWeapons_Characters_CharacterId",
                table: "CharacterWeapons",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterWeapons_Weapons_WeaponId",
                table: "CharacterWeapons",
                column: "WeaponId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Games_GameId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterWeapons_Characters_CharacterId",
                table: "CharacterWeapons");

            migrationBuilder.DropForeignKey(
                name: "FK_CharacterWeapons_Weapons_WeaponId",
                table: "CharacterWeapons");

            migrationBuilder.DeleteData(
                table: "CharacterWeapons",
                keyColumns: new[] { "CharacterId", "WeaponId" },
                keyValues: new object[] { 27, 14 });

            migrationBuilder.DeleteData(
                table: "CharacterWeapons",
                keyColumns: new[] { "CharacterId", "WeaponId" },
                keyValues: new object[] { 27, 16 });

            migrationBuilder.DeleteData(
                table: "CharacterWeapons",
                keyColumns: new[] { "CharacterId", "WeaponId" },
                keyValues: new object[] { 28, 15 });

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Games_GameId",
                table: "Characters",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterWeapons_Characters_CharacterId",
                table: "CharacterWeapons",
                column: "CharacterId",
                principalTable: "Characters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CharacterWeapons_Weapons_WeaponId",
                table: "CharacterWeapons",
                column: "WeaponId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
