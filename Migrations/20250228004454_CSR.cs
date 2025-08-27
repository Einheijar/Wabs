using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Work_Avenue.Migrations
{
    /// <inheritdoc />
    public partial class CSR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationCSR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    JobPosition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferredInterviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreferredInterviewTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    CoverLetter = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ResumePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdditionalDocumentsPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationCSR", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationCSR");
        }
    }
}
