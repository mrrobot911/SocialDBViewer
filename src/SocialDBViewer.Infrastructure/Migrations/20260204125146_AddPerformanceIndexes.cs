#nullable disable

namespace SocialDBViewer.Infrastructure.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_users_name",
                table: "Users",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "ix_friends_status_from_to",
                table: "Friends",
                columns: new[] { "Status", "FromUserId", "ToUserId" });

            migrationBuilder.CreateIndex(
                name: "ix_friends_status_to_from",
                table: "Friends",
                columns: new[] { "Status", "ToUserId", "FromUserId" });

            migrationBuilder.CreateIndex(
                name: "ix_friends_to_status_date",
                table: "Friends",
                columns: new[] { "ToUserId", "Status", "SendDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_users_name",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "ix_friends_status_from_to",
                table: "Friends");

            migrationBuilder.DropIndex(
                name: "ix_friends_status_to_from",
                table: "Friends");

            migrationBuilder.DropIndex(
                name: "ix_friends_to_status_date",
                table: "Friends");
        }
    }
}
