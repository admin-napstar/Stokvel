using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stokvel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddContributionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ContributionId",
                table: "OwnerPaymentApprovals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Contributions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContributionAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContributionTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contributions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OwnerPaymentApprovals_ContributionId",
                table: "OwnerPaymentApprovals",
                column: "ContributionId");

            migrationBuilder.AddForeignKey(
                name: "FK_OwnerPaymentApprovals_Contributions_ContributionId",
                table: "OwnerPaymentApprovals",
                column: "ContributionId",
                principalTable: "Contributions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OwnerPaymentApprovals_Contributions_ContributionId",
                table: "OwnerPaymentApprovals");

            migrationBuilder.DropTable(
                name: "Contributions");

            migrationBuilder.DropIndex(
                name: "IX_OwnerPaymentApprovals_ContributionId",
                table: "OwnerPaymentApprovals");

            migrationBuilder.DropColumn(
                name: "ContributionId",
                table: "OwnerPaymentApprovals");
        }
    }
}
