using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplaintBoxAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLevelAndUserToCommittee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
    name: "LevelId",
    table: "committees",
    type: "int",
    nullable: true);

migrationBuilder.AddColumn<int>(
    name: "UserId",
    table: "committees",
    type: "int",
    nullable: true);
    
            migrationBuilder.AddColumn<int>(
                name: "SubLevelId",
                table: "complaints",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "complaint_sub_levels",
                columns: table => new
                {
                    SubLevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LevelId = table.Column<int>(type: "int", nullable: false),
                    SubLevelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_complaint_sub_levels", x => x.SubLevelId);
                    table.ForeignKey(
                        name: "FK_complaint_sub_levels_complaint_levels_LevelId",
                        column: x => x.LevelId,
                        principalTable: "complaint_levels",
                        principalColumn: "LevelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_complaints_SubLevelId",
                table: "complaints",
                column: "SubLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_committees_LevelId",
                table: "committees",
                column: "LevelId");

            migrationBuilder.CreateIndex(
                name: "IX_committees_UserId",
                table: "committees",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_complaint_sub_levels_LevelId",
                table: "complaint_sub_levels",
                column: "LevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_committees_complaint_levels_LevelId",
                table: "committees",
                column: "LevelId",
                principalTable: "complaint_levels",
                principalColumn: "LevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_committees_users_UserId",
                table: "committees",
                column: "UserId",
                principalTable: "users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_complaints_complaint_sub_levels_SubLevelId",
                table: "complaints",
                column: "SubLevelId",
                principalTable: "complaint_sub_levels",
                principalColumn: "SubLevelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_committees_complaint_levels_LevelId",
                table: "committees");

            migrationBuilder.DropForeignKey(
                name: "FK_committees_users_UserId",
                table: "committees");

            migrationBuilder.DropForeignKey(
                name: "FK_complaints_complaint_sub_levels_SubLevelId",
                table: "complaints");

            migrationBuilder.DropTable(
                name: "complaint_sub_levels");

            migrationBuilder.DropIndex(
                name: "IX_complaints_SubLevelId",
                table: "complaints");

            migrationBuilder.DropIndex(
                name: "IX_committees_LevelId",
                table: "committees");

            migrationBuilder.DropIndex(
                name: "IX_committees_UserId",
                table: "committees");

            migrationBuilder.DropColumn(
                name: "SubLevelId",
                table: "complaints");
        }
    }
}
