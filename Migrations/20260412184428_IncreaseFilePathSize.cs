using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplaintBoxAPI.Migrations
{
    /// <inheritdoc />
    public partial class IncreaseFilePathSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCommitteeMember",
                table: "users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "complaint_evidence",
                type: "nvarchar(MAX)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCommitteeMember",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "complaint_evidence",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(MAX)");
        }
    }
}
