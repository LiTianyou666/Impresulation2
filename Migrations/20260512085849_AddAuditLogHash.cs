using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingSecureAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Hash",
                table: "AuditLogs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hash",
                table: "AuditLogs");
        }
    }
}
