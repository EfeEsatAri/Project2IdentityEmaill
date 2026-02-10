using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project2IdentityEmaill.Migrations
{
    /// <inheritdoc />
    public partial class MessageCategoryFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MessageCategoryId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MessageCategories",
                columns: table => new
                {
                    MessageCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageCategories", x => x.MessageCategoryId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_MessageCategoryId",
                table: "Messages",
                column: "MessageCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_MessageCategories_MessageCategoryId",
                table: "Messages",
                column: "MessageCategoryId",
                principalTable: "MessageCategories",
                principalColumn: "MessageCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_MessageCategories_MessageCategoryId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "MessageCategories");

            migrationBuilder.DropIndex(
                name: "IX_Messages_MessageCategoryId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "MessageCategoryId",
                table: "Messages");
        }
    }
}
