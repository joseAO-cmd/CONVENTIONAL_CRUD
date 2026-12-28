using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261228033655_HousingValidation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddCheckConstraint(
            name: "CK_Houses_Address",
            table: "Houses",
            sql: "length(trim(\"Address\")) > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Houses_Name",
            table: "Houses",
            sql: "length(trim(\"Name\")) > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_HouseParts_Location",
            table: "HouseParts",
            sql: "length(trim(\"Location\")) > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_HouseParts_Name",
            table: "HouseParts",
            sql: "length(trim(\"Name\")) > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_HouseParts_Size",
            table: "HouseParts",
            sql: "\"Size\" > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Houses_Address",
            table: "Houses");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Houses_Name",
            table: "Houses");

        migrationBuilder.DropCheckConstraint(
            name: "CK_HouseParts_Location",
            table: "HouseParts");

        migrationBuilder.DropCheckConstraint(
            name: "CK_HouseParts_Name",
            table: "HouseParts");

        migrationBuilder.DropCheckConstraint(
            name: "CK_HouseParts_Size",
            table: "HouseParts");
    }
}
