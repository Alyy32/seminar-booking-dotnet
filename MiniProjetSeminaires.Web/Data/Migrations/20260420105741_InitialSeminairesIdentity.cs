using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniProjetSeminaires.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeminairesIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Seminaires",
                columns: table => new
                {
                    Code = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Intitule = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Lieu = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Tarif = table.Column<double>(type: "REAL", nullable: false),
                    DateSeminaire = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NombreMaximal = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seminaires", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Specialites",
                columns: table => new
                {
                    SpecialiteId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Abreviation = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specialites", x => x.SpecialiteId);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Prenom = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    NumeroTelephone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TypeParticipant = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    Fonction = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    NomEntreprise = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Niveau = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    NomInstitut = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    SpecialiteId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Participants_Specialites_SpecialiteId",
                        column: x => x.SpecialiteId,
                        principalTable: "Specialites",
                        principalColumn: "SpecialiteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Inscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SeminaireCode = table.Column<int>(type: "INTEGER", nullable: false),
                    ParticipantId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateInscription = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TauxReduction = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Seminaires_SeminaireCode",
                        column: x => x.SeminaireCode,
                        principalTable: "Seminaires",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ParticipantId",
                table: "Inscriptions",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_SeminaireCode_ParticipantId",
                table: "Inscriptions",
                columns: new[] { "SeminaireCode", "ParticipantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Participants_SpecialiteId",
                table: "Participants",
                column: "SpecialiteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inscriptions");

            migrationBuilder.DropTable(
                name: "Participants");

            migrationBuilder.DropTable(
                name: "Seminaires");

            migrationBuilder.DropTable(
                name: "Specialites");
        }
    }
}
