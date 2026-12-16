using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chad.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueContraintToProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Profiles_Name",
                table: "Profiles",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_Name",
                table: "Profiles");
        }
    }
}
