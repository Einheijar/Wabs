using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Work_Avenue.Migrations
{
    /// <inheritdoc />
    public partial class appDateDel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateModified",
                table: "ApplicationCSR");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateModified",
                table: "ApplicationCSR",
                type: "datetime2",
                nullable: true);
        }
    }
}
