using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_Habitus.Migrations
{
    /// <inheritdoc />
    public partial class AddCrudFields1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Habits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Goal = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Completed = table.Column<bool>(type: "bit", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    TargetValue = table.Column<double>(type: "float", nullable: false),
                    TargetUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PagesPerDay = table.Column<int>(type: "int", nullable: true),
                    ReminderTimes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    DndMode = table.Column<bool>(type: "bit", nullable: true),
                    MusicId = table.Column<int>(type: "int", nullable: true),
                    JournalEnabled = table.Column<bool>(type: "bit", nullable: true),
                    GymDays = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WaterGoalGlasses = table.Column<int>(type: "int", nullable: true),
                    OneClickComplete = table.Column<bool>(type: "bit", nullable: true),
                    EnglishMode = table.Column<bool>(type: "bit", nullable: true),
                    CodingMode = table.Column<bool>(type: "bit", nullable: true),
                    HabitIcon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Scores",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HabitId = table.Column<long>(type: "bigint", nullable: false),
                    HabitTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Scores_Habits_HabitId",
                        column: x => x.HabitId,
                        principalTable: "Habits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Habits_Completed",
                table: "Habits",
                column: "Completed");

            migrationBuilder.CreateIndex(
                name: "IX_Habits_CreatedAt",
                table: "Habits",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Habits_Type",
                table: "Habits",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_Date",
                table: "Scores",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_HabitId",
                table: "Scores",
                column: "HabitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Scores");

            migrationBuilder.DropTable(
                name: "Habits");
        }
    }
}
