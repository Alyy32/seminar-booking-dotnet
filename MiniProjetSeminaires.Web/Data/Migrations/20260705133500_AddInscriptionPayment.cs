using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniProjetSeminaires.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInscriptionPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DatePaiement",
                table: "Inscriptions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstPayee",
                table: "Inscriptions",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatePaiement",
                table: "Inscriptions");

            migrationBuilder.DropColumn(
                name: "EstPayee",
                table: "Inscriptions");
        }
    }
}
