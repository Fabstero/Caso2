using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Caso2.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duenos",
                columns: table => new
                {
                    IdDueno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duenos", x => x.IdDueno);
                    table.CheckConstraint("CK_Duenos_Telefono", "LEN([Telefono]) = 8 AND [Telefono] NOT LIKE '%[^0-9]%'");
                });

            migrationBuilder.CreateTable(
                name: "Mascotas",
                columns: table => new
                {
                    IdMascota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Especie = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    IdDueno = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mascotas", x => x.IdMascota);
                    table.CheckConstraint("CK_Mascotas_Edad", "[Edad] >= 0");
                    table.ForeignKey(
                        name: "FK_Mascotas_Duenos_IdDueno",
                        column: x => x.IdDueno,
                        principalTable: "Duenos",
                        principalColumn: "IdDueno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CitasMedicas",
                columns: table => new
                {
                    IdCita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMascota = table.Column<int>(type: "int", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CitasMedicas", x => x.IdCita);
                    table.ForeignKey(
                        name: "FK_CitasMedicas_Mascotas_IdMascota",
                        column: x => x.IdMascota,
                        principalTable: "Mascotas",
                        principalColumn: "IdMascota",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CitasMedicas_FechaHora",
                table: "CitasMedicas",
                column: "FechaHora");

            migrationBuilder.CreateIndex(
                name: "UQ_CitasMedicas_IdMascota_FechaHora",
                table: "CitasMedicas",
                columns: new[] { "IdMascota", "FechaHora" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Duenos_Nombre",
                table: "Duenos",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_IdDueno",
                table: "Mascotas",
                column: "IdDueno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CitasMedicas");

            migrationBuilder.DropTable(
                name: "Mascotas");

            migrationBuilder.DropTable(
                name: "Duenos");
        }
    }
}
