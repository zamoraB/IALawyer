using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AsistenteJuridico.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QueryLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    CaseText = table.Column<string>(type: "text", nullable: false),
                    LegalArea = table.Column<string>(type: "text", nullable: true),
                    SourcesUsed = table.Column<string>(type: "text", nullable: true),
                    AiModel = table.Column<string>(type: "text", nullable: true),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QueryLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    ParserType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SourceRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalArea = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SourceRules_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Sources",
                columns: new[] { "Id", "Category", "Enabled", "Name", "ParserType", "Priority", "Url" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0001-0001-0001-000000000001"), "Normativa", true, "SCIJ - Normativa", "SCIJ", 1, "https://pgrweb.go.cr/scij/" },
                    { new Guid("a1b2c3d4-0001-0001-0001-000000000002"), "Jurisprudencia", true, "SCIJ - Jurisprudencia", "SCIJ", 2, "https://pgrweb.go.cr/scij/" },
                    { new Guid("a1b2c3d4-0001-0001-0001-000000000003"), "Jurisprudencia", true, "Poder Judicial", "PoderJudicial", 3, "https://www.poder-judicial.go.cr/" }
                });

            migrationBuilder.InsertData(
                table: "SourceRules",
                columns: new[] { "Id", "LegalArea", "SourceId" },
                values: new object[,]
                {
                    { new Guid("c0000001-0000-0000-0000-000000000001"), "Penal", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000001-0000-0000-0000-000000000002"), "Penal", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000001-0000-0000-0000-000000000003"), "Penal", new Guid("a1b2c3d4-0001-0001-0001-000000000003") },
                    { new Guid("c0000002-0000-0000-0000-000000000001"), "Civil", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000002-0000-0000-0000-000000000002"), "Civil", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000002-0000-0000-0000-000000000003"), "Civil", new Guid("a1b2c3d4-0001-0001-0001-000000000003") },
                    { new Guid("c0000003-0000-0000-0000-000000000001"), "Laboral", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000003-0000-0000-0000-000000000002"), "Laboral", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000003-0000-0000-0000-000000000003"), "Laboral", new Guid("a1b2c3d4-0001-0001-0001-000000000003") },
                    { new Guid("c0000004-0000-0000-0000-000000000001"), "Familia", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000004-0000-0000-0000-000000000002"), "Familia", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000004-0000-0000-0000-000000000003"), "Familia", new Guid("a1b2c3d4-0001-0001-0001-000000000003") },
                    { new Guid("c0000005-0000-0000-0000-000000000001"), "Tributario", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000005-0000-0000-0000-000000000002"), "Tributario", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000005-0000-0000-0000-000000000003"), "Tributario", new Guid("a1b2c3d4-0001-0001-0001-000000000003") },
                    { new Guid("c0000006-0000-0000-0000-000000000001"), "Administrativo", new Guid("a1b2c3d4-0001-0001-0001-000000000001") },
                    { new Guid("c0000006-0000-0000-0000-000000000002"), "Administrativo", new Guid("a1b2c3d4-0001-0001-0001-000000000002") },
                    { new Guid("c0000006-0000-0000-0000-000000000003"), "Administrativo", new Guid("a1b2c3d4-0001-0001-0001-000000000003") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SourceRules_SourceId",
                table: "SourceRules",
                column: "SourceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QueryLogs");

            migrationBuilder.DropTable(
                name: "SourceRules");

            migrationBuilder.DropTable(
                name: "Sources");
        }
    }
}
