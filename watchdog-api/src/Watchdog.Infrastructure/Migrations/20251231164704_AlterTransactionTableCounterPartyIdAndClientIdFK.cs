using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Watchdog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlterTransactionTableCounterPartyIdAndClientIdFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_transactions_clients_counter_party_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_counter_party_id",
                table: "transactions");

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_clients_client_id",
                table: "transactions",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_transactions_clients_client_id",
                table: "transactions");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_counter_party_id",
                table: "transactions",
                column: "counter_party_id");

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_clients_counter_party_id",
                table: "transactions",
                column: "counter_party_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
