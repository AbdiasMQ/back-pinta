using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pinta.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceReactionTypeIdWithEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reactions_ReactionTypes_ReactionTypeId",
                table: "Reactions");

            migrationBuilder.DropTable(
                name: "ReactionTypes");

            migrationBuilder.DropIndex(
                name: "IX_Reactions_ReactionTypeId",
                table: "Reactions");

            migrationBuilder.RenameColumn(
                name: "ReactionTypeId",
                table: "Reactions",
                newName: "ReactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReactionType",
                table: "Reactions",
                newName: "ReactionTypeId");

            migrationBuilder.CreateTable(
                name: "ReactionTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Dislike = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Like = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReactionTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_ReactionTypeId",
                table: "Reactions",
                column: "ReactionTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reactions_ReactionTypes_ReactionTypeId",
                table: "Reactions",
                column: "ReactionTypeId",
                principalTable: "ReactionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
