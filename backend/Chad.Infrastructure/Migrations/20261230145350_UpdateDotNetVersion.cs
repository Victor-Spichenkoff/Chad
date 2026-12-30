using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chad.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDotNetVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Conversations_Label_ProfileId",
                table: "Conversations",
                columns: new[] { "Label", "ProfileId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_Label_ProfileId",
                table: "Conversations");
        }
    }
}
