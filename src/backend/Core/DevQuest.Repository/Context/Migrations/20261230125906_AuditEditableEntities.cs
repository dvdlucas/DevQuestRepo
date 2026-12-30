using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevQuest.Repository.Context.Migrations;

public partial class AuditEditableEntities : Migration
{
    private static readonly string[] CatalogAndProfile =
    [
        "Users", "Streaks", "StudyPlans", "StudyDays", "Modules", "LearningResources",
        "Questions", "QuestionOptions", "Rewards", "CodeExercises"
    ];

    private static readonly string[] Drafts = ["InterviewAnswers", "CodeSubmissions"];

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var table in CatalogAndProfile)
        {
            migrationBuilder.AddColumn<DateTimeOffset>("CreatedAt", table, nullable: true);
            migrationBuilder.AddColumn<DateTimeOffset>("UpdatedAt", table, nullable: true);
        }

        foreach (var table in Drafts)
        {
            migrationBuilder.AddColumn<DateTimeOffset>("CreatedAt", table, nullable: true);
            migrationBuilder.RenameColumn("Updated", table, "UpdatedAt");
            migrationBuilder.AlterColumn<DateTimeOffset>("UpdatedAt", table, nullable: true,
                oldClrType: typeof(DateTimeOffset), oldType: "datetimeoffset");
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var table in Drafts)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>("UpdatedAt", table, nullable: false,
                oldClrType: typeof(DateTimeOffset), oldType: "datetimeoffset", oldNullable: true);
            migrationBuilder.RenameColumn("UpdatedAt", table, "Updated");
            migrationBuilder.DropColumn("CreatedAt", table);
        }

        foreach (var table in CatalogAndProfile)
        {
            migrationBuilder.DropColumn("CreatedAt", table);
            migrationBuilder.DropColumn("UpdatedAt", table);
        }
    }
}
