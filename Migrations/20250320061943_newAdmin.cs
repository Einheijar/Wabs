using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Work_Avenue.Migrations
{
    /// <inheritdoc />
    public partial class newAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AdminReg",
                table: "AdminReg");

            migrationBuilder.RenameTable(
                name: "AdminReg",
                newName: "Admin");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admin",
                table: "Admin",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Admin",
                table: "Admin");

            migrationBuilder.RenameTable(
                name: "Admin",
                newName: "AdminReg");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AdminReg",
                table: "AdminReg",
                column: "Id");
        }
    }
}
