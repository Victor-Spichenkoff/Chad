using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chad.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDefaultModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Models_DefaultModelId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_DefaultModelId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "DefaultModelId",
                table: "Conversations");

            migrationBuilder.AlterColumn<Guid>(
                name: "CurrentLeafId",
                table: "Conversations",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "CurrentLeafId",
                table: "Conversations",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DefaultModelId",
                table: "Conversations",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_DefaultModelId",
                table: "Conversations",
                column: "DefaultModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Models_DefaultModelId",
                table: "Conversations",
                column: "DefaultModelId",
                principalTable: "Models",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
