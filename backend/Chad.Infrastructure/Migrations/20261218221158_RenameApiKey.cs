using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chad.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameApiKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApiKey",
                table: "Models",
                newName: "EncryptedApiKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EncryptedApiKey",
                table: "Models",
                newName: "ApiKey");
        }
    }
}
