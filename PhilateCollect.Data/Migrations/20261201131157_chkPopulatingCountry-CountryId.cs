using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhilateCollect.Data.Migrations
{
    /// <inheritdoc />
    public partial class chkPopulatingCountryCountryId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CountryId",
                table: "Publicationcountries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Publicationcountries");
        }
    }
}
