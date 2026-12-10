using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OHM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAnomalyAssessments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnomalyAssessments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessmentTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vibration = table.Column<double>(type: "float", nullable: false),
                    Temperature = table.Column<double>(type: "float", nullable: false),
                    Pressure = table.Column<double>(type: "float", nullable: false),
                    AnomalyScore = table.Column<double>(type: "float", nullable: false),
                    IsAnomaly = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnomalyAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnomalyAssessments_IndustrialEquipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "IndustrialEquipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnomalyAssessments_EquipmentId_AssessmentTimestamp",
                table: "AnomalyAssessments",
                columns: new[] { "EquipmentId", "AssessmentTimestamp" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnomalyAssessments");
        }
    }
}
