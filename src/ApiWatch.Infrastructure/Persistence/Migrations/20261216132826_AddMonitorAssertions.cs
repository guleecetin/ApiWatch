using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiWatch.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMonitorAssertions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonitorAssertions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MonitorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    JsonPath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Operator = table.Column<int>(type: "integer", nullable: false),
                    ExpectedValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitorAssertions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitorAssertions_Monitors_MonitorId",
                        column: x => x.MonitorId,
                        principalTable: "Monitors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonitorAssertions_MonitorId",
                table: "MonitorAssertions",
                column: "MonitorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonitorAssertions");
        }
    }
}
