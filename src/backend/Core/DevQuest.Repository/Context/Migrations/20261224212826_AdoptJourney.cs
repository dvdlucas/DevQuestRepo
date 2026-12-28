using Microsoft.EntityFrameworkCore.Migrations;

namespace DevQuest.Repository.Context.Migrations;

public partial class AdoptJourney : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF OBJECT_ID(N'dbo.Journey', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Journey (
                    Id int PRIMARY KEY CHECK (Id = 1),
                    StateJson nvarchar(max) NOT NULL CHECK (ISJSON(StateJson) = 1)
                );
            END
            """);
        migrationBuilder.Sql("""
            IF NOT EXISTS (SELECT 1 FROM dbo.Journey WHERE Id=1)
                INSERT dbo.Journey (Id,StateJson) VALUES (1,N'{}');
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // A tabela pode ter sido criada pelo protótipo. Preserve o histórico.
    }
}
