using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Work_Avenue.Migrations
{
    /// <inheritdoc />
    public partial class AddDateEditedField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateEdited",
                table: "RegistrationCSR",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateEdited",
                table: "RegistrationCSR");
        }
    }
}
