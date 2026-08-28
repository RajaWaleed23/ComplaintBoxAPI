using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplaintBoxAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToCommittee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "LevelId",
            //    table: "committees",
            //    type: "int",
            //    nullable: true);  

            //migrationBuilder.AddColumn<int>(
            //    name: "UserId",
            //    table: "committees",
            //    type: "int",
            //    nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LevelId",
                table: "committees");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "committees");
        }
    }
}
