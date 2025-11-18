using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false, defaultValueSql: "NEWID()"),
                    Usuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "Estatus", "FechaActualizacion", "FechaCreacion", "Usuario" },
                values: new object[,]
                {
                    { new Guid("011f86fd-f838-4231-aeb5-25e09dc0b4e0"), 0, new DateTime(2025, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), "María Rodríguez 42" },
                    { new Guid("0e33b9e0-672b-460a-81f5-3d961658afb9"), 0, new DateTime(2025, 11, 14, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 14, 8, 0, 0, 0, DateTimeKind.Utc), "Ana García 14" },
                    { new Guid("1480f5b2-935b-4c6f-adaf-bb97f8ec73a4"), 0, new DateTime(2025, 11, 11, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 11, 13, 0, 0, 0, DateTimeKind.Utc), "Laura López 26" },
                    { new Guid("176ac611-27b6-43eb-abef-d49975fedec5"), 0, new DateTime(2025, 11, 5, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 5, 15, 0, 0, 0, DateTimeKind.Utc), "Isabel Rodríguez 50" },
                    { new Guid("1896cf08-e9b3-4f2b-a83a-07bf18e1189e"), 0, new DateTime(2025, 11, 2, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 2, 15, 0, 0, 0, DateTimeKind.Utc), "María Pérez 2" },
                    { new Guid("18a60d42-9420-40f8-a2b6-da386ac6c549"), 1, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Laura García 16" },
                    { new Guid("1a199d67-bea1-4ba0-9408-57d1cd9e5ad9"), 0, new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Utc), "Isabel García 20" },
                    { new Guid("1b452c12-b556-41d9-acbb-56e1405ab923"), 0, new DateTime(2025, 11, 6, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 6, 11, 0, 0, 0, DateTimeKind.Utc), "Laura Martínez 36" },
                    { new Guid("27ede271-89aa-4310-9c8e-bbe4dc88b347"), 1, new DateTime(2025, 11, 4, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 4, 15, 0, 0, 0, DateTimeKind.Utc), "José García 19" },
                    { new Guid("2bcca881-140f-4a87-a64c-f63b1dcb5c67"), 0, new DateTime(2025, 11, 9, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 9, 9, 0, 0, 0, DateTimeKind.Utc), "José Martínez 39" },
                    { new Guid("36ffa4db-7f6e-4987-bd7f-e10738e78f73"), 0, new DateTime(2025, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), "José López 29" },
                    { new Guid("39f3bf34-f9c9-4979-8a30-0ea247e2ce89"), 0, new DateTime(2025, 11, 8, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 8, 15, 0, 0, 0, DateTimeKind.Utc), "Carmen Martínez 38" },
                    { new Guid("3f2e01be-e7bc-4ae7-b69c-5ad89e582487"), 1, new DateTime(2025, 11, 4, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 4, 8, 0, 0, 0, DateTimeKind.Utc), "José Rodríguez 49" },
                    { new Guid("40d79409-9581-4cd6-b80e-acf9739cbaaf"), 1, new DateTime(2025, 11, 4, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 4, 15, 0, 0, 0, DateTimeKind.Utc), "Ana Pérez 4" },
                    { new Guid("41b7396a-4144-4c7e-afc5-e996b34844b5"), 1, new DateTime(2025, 11, 13, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 13, 9, 0, 0, 0, DateTimeKind.Utc), "Pedro Rodríguez 43" },
                    { new Guid("41c5cee0-878e-4899-b13e-bc70571c7054"), 0, new DateTime(2025, 11, 8, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 8, 17, 0, 0, 0, DateTimeKind.Utc), "Carmen Pérez 8" },
                    { new Guid("44b4fc3b-0121-4a0e-a008-77b8fb413eea"), 0, new DateTime(2025, 11, 9, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 9, 16, 0, 0, 0, DateTimeKind.Utc), "Ana López 24" },
                    { new Guid("51c315df-0c4e-42f6-8ea2-9ca21ff2ffc1"), 0, new DateTime(2025, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), "María Martínez 32" },
                    { new Guid("545176ca-9535-4f47-89f3-9956116980d0"), 0, new DateTime(2025, 11, 8, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 8, 13, 0, 0, 0, DateTimeKind.Utc), "Pedro López 23" },
                    { new Guid("5a349b30-a825-4d58-ae8e-e533d4c6c5c6"), 0, new DateTime(2025, 11, 15, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 15, 17, 0, 0, 0, DateTimeKind.Utc), "Carlos García 15" },
                    { new Guid("5eaca92e-96f6-4fc3-886a-5e913ff2b457"), 1, new DateTime(2025, 11, 4, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 4, 15, 0, 0, 0, DateTimeKind.Utc), "Ana Martínez 34" },
                    { new Guid("627097e4-a6fd-4b21-8a2a-f9c3fcdb77d6"), 1, new DateTime(2025, 11, 10, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 10, 9, 0, 0, 0, DateTimeKind.Utc), "Isabel Pérez 10" },
                    { new Guid("65d9ccf8-7627-4e64-a49b-16e71554922a"), 0, new DateTime(2025, 11, 11, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 11, 16, 0, 0, 0, DateTimeKind.Utc), "Juan Rodríguez 41" },
                    { new Guid("68d47975-ee2a-4e77-a689-373d25b88d7b"), 1, new DateTime(2025, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 11, 0, 0, 0, DateTimeKind.Utc), "Laura Rodríguez 46" },
                    { new Guid("76eea0ad-6383-4494-a49f-f4b030596f3f"), 1, new DateTime(2025, 11, 7, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), "Luis Martínez 37" },
                    { new Guid("80ad201f-fbd9-4385-8102-89b1595229db"), 0, new DateTime(2025, 11, 3, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 3, 8, 0, 0, 0, DateTimeKind.Utc), "Carmen García 18" },
                    { new Guid("97c71f5a-5e1f-46cd-9dff-1692f44536c4"), 1, new DateTime(2025, 11, 7, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 7, 13, 0, 0, 0, DateTimeKind.Utc), "María López 22" },
                    { new Guid("9e47345c-3587-4711-b708-2a802b17d2c9"), 0, new DateTime(2025, 11, 9, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 9, 12, 0, 0, 0, DateTimeKind.Utc), "José Pérez 9" },
                    { new Guid("a2a22579-cbcf-49df-a3d3-05171b548998"), 1, new DateTime(2025, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 10, 8, 0, 0, 0, DateTimeKind.Utc), "Isabel Martínez 40" },
                    { new Guid("aa2298c2-228b-4f0c-ae7d-55c28a5618ea"), 0, new DateTime(2025, 11, 12, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 12, 16, 0, 0, 0, DateTimeKind.Utc), "María García 12" },
                    { new Guid("ab48529b-2c56-4c48-a892-3eeedc22b01b"), 0, new DateTime(2025, 11, 11, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 11, 8, 0, 0, 0, DateTimeKind.Utc), "Juan García 11" },
                    { new Guid("abb8001c-53ed-4c10-96da-36172fa2e3c5"), 0, new DateTime(2025, 11, 2, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 2, 15, 0, 0, 0, DateTimeKind.Utc), "Luis García 17" },
                    { new Guid("abe5e0d4-550c-41c3-b518-20a08a12c46f"), 0, new DateTime(2025, 11, 6, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 6, 16, 0, 0, 0, DateTimeKind.Utc), "Juan López 21" },
                    { new Guid("b058ff48-beee-4377-b4f9-cc7858dce23d"), 1, new DateTime(2025, 11, 13, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 13, 17, 0, 0, 0, DateTimeKind.Utc), "Carmen López 28" },
                    { new Guid("b960660f-dc8f-4826-88e0-508dc95860e4"), 1, new DateTime(2025, 11, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 17, 0, 0, 0, DateTimeKind.Utc), "Juan Martínez 31" },
                    { new Guid("bc481f98-508b-4ec4-90a3-2669605c5ab4"), 0, new DateTime(2025, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), "Carlos Martínez 35" },
                    { new Guid("be6e706f-6f0c-4005-852a-a1e332454c61"), 0, new DateTime(2025, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), "Pedro Pérez 3" },
                    { new Guid("cc15d1f3-6be7-4e7a-b924-528423aa43e8"), 1, new DateTime(2025, 11, 10, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 10, 15, 0, 0, 0, DateTimeKind.Utc), "Carlos López 25" },
                    { new Guid("cec2a9f7-c13b-4c0a-b67c-5e2a59284304"), 1, new DateTime(2025, 11, 13, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 13, 13, 0, 0, 0, DateTimeKind.Utc), "Pedro García 13" },
                    { new Guid("cfd1accf-aa4d-4f04-9b4f-7a98b47a9221"), 0, new DateTime(2025, 11, 6, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 6, 9, 0, 0, 0, DateTimeKind.Utc), "Laura Pérez 6" },
                    { new Guid("d00f3e65-5991-4a28-b52a-e33d743b7d83"), 1, new DateTime(2025, 11, 7, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), "Luis Pérez 7" },
                    { new Guid("d107b98d-74ba-45f4-a7a4-6c9c30eea0eb"), 0, new DateTime(2025, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), "Luis Rodríguez 47" },
                    { new Guid("d31ec219-ab7a-4990-aa23-f5b635befca4"), 0, new DateTime(2025, 11, 14, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 14, 8, 0, 0, 0, DateTimeKind.Utc), "Ana Rodríguez 44" },
                    { new Guid("db3e1470-4b37-43ab-b5ac-3a386fd287e3"), 0, new DateTime(2025, 11, 12, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 12, 8, 0, 0, 0, DateTimeKind.Utc), "Luis López 27" },
                    { new Guid("e42b289f-698c-4248-bad4-a5bc72f03d96"), 0, new DateTime(2025, 11, 3, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 3, 8, 0, 0, 0, DateTimeKind.Utc), "Carmen Rodríguez 48" },
                    { new Guid("e637a98d-e9d0-4f08-9f4f-dece7e77fb7a"), 0, new DateTime(2025, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Carlos Rodríguez 45" },
                    { new Guid("e9837054-e0a6-4a5e-9f2a-384010881e50"), 0, new DateTime(2025, 11, 15, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 15, 15, 0, 0, 0, DateTimeKind.Utc), "Isabel López 30" },
                    { new Guid("ed505716-b171-4f89-a3f4-b4bd4f4424c6"), 1, new DateTime(2025, 11, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 1, 17, 0, 0, 0, DateTimeKind.Utc), "Juan Pérez 1" },
                    { new Guid("f5c0821e-6d0b-40be-a5ad-6c7b34c798ad"), 0, new DateTime(2025, 11, 5, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 5, 8, 0, 0, 0, DateTimeKind.Utc), "Carlos Pérez 5" },
                    { new Guid("f94fac32-d747-4cb4-89be-bd853038dd8a"), 0, new DateTime(2025, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), "Pedro Martínez 33" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Estatus",
                table: "Tickets",
                column: "Estatus");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_FechaCreacion",
                table: "Tickets",
                column: "FechaCreacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");
        }
    }
}
