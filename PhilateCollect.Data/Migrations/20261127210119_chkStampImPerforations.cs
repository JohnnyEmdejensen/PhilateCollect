using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhilateCollect.Data.Migrations
{
    /// <inheritdoc />
    public partial class chkStampImPerforations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImperforationV",
                table: "Stamps",
                newName: "ImperforationVId");

            migrationBuilder.RenameColumn(
                name: "ImperforationH",
                table: "Stamps",
                newName: "ImperforationHId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImperforationVId",
                table: "Stamps",
                newName: "ImperforationV");

            migrationBuilder.RenameColumn(
                name: "ImperforationHId",
                table: "Stamps",
                newName: "ImperforationH");
        }
    }
}
