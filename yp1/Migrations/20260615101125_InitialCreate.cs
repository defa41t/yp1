using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace yp1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Polzovatelis",
                columns: table => new
                {
                    PolzovateliId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FIO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    pochta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    telefon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polzovatelis", x => x.PolzovateliId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Login = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bronirovaniyas",
                columns: table => new
                {
                    BronirovaniyaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_broni = table.Column<DateTime>(type: "datetime2", nullable: false),
                    stoimost = table.Column<int>(type: "int", nullable: false),
                    PolzovateliId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bronirovaniyas", x => x.BronirovaniyaId);
                    table.ForeignKey(
                        name: "FK_Bronirovaniyas_Polzovatelis_PolzovateliId",
                        column: x => x.PolzovateliId,
                        principalTable: "Polzovatelis",
                        principalColumn: "PolzovateliId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platezhis",
                columns: table => new
                {
                    PlatezhiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    stoimost = table.Column<int>(type: "int", nullable: false),
                    data_platezha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    sposob_oplati = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BronirovaniyaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platezhis", x => x.PlatezhiId);
                    table.ForeignKey(
                        name: "FK_Platezhis_Bronirovaniyas_BronirovaniyaId",
                        column: x => x.BronirovaniyaId,
                        principalTable: "Bronirovaniyas",
                        principalColumn: "BronirovaniyaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bronirovaniyas_PolzovateliId",
                table: "Bronirovaniyas",
                column: "PolzovateliId");

            migrationBuilder.CreateIndex(
                name: "IX_Platezhis_BronirovaniyaId",
                table: "Platezhis",
                column: "BronirovaniyaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Platezhis");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Bronirovaniyas");

            migrationBuilder.DropTable(
                name: "Polzovatelis");
        }
    }
}
