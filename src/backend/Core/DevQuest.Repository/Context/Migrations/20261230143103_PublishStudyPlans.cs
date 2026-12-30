using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevQuest.Repository.Context.Migrations
{
    /// <inheritdoc />
    public partial class PublishStudyPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActivePlanId",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "DraftVersion",
                table: "StudyPlans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SourceDraftId",
                table: "StudyPlans",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Interview",
                table: "Modules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_StudyPlans_SourceDraftId_DraftVersion",
                table: "StudyPlans",
                columns: new[] { "SourceDraftId", "DraftVersion" },
                unique: true,
                filter: "[SourceDraftId] IS NOT NULL AND [DraftVersion] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudyPlans_SourceDraftId_DraftVersion",
                table: "StudyPlans");

            migrationBuilder.DropColumn(
                name: "ActivePlanId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DraftVersion",
                table: "StudyPlans");

            migrationBuilder.DropColumn(
                name: "SourceDraftId",
                table: "StudyPlans");

            migrationBuilder.DropColumn(
                name: "Interview",
                table: "Modules");
        }
    }
}
