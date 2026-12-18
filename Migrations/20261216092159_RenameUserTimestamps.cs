using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VillaApi.Migrations;

/// <inheritdoc />
public partial class _20261216092159_RenameUserTimestamps : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Updated",
            table: "User",
            newName: "UpdatedAt");

        migrationBuilder.RenameColumn(
            name: "Created",
            table: "User",
            newName: "CreatedAt");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "UpdatedAt",
            table: "User",
            newName: "Updated");

        migrationBuilder.RenameColumn(
            name: "CreatedAt",
            table: "User",
            newName: "Created");
    }
}
