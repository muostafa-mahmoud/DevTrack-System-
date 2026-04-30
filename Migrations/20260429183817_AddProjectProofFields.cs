using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevTrackSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectProofFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTracks_AspNetUsers_UserId",
                table: "UserTracks");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "UserTracks",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLate",
                table: "ProjectSubmissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ProofUrl",
                table: "ProjectSubmissions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationDays",
                table: "DevProjects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_UserTracks_AspNetUsers_UserId",
                table: "UserTracks",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTracks_AspNetUsers_UserId",
                table: "UserTracks");

            migrationBuilder.DropColumn(
                name: "IsLate",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "ProofUrl",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "DurationDays",
                table: "DevProjects");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "UserTracks",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTracks_AspNetUsers_UserId",
                table: "UserTracks",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
