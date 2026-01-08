using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Watchdog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateCounterPartyAndCountryTableAndAddedHashPropertyInTransactionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "country_code",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "resolved_at",
                table: "alerts");

            migrationBuilder.AlterColumn<byte>(
                name: "counter_party_id",
                table: "transactions",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "comment",
                table: "transactions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "hash",
                table: "transactions",
                type: "character(64)",
                fixedLength: true,
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "clients",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<byte>(
                name: "country_id",
                table: "clients",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "alerts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "alerts",
                type: "timestamp with time zone",
                nullable: true,
                defaultValueSql: "NOW()");

            migrationBuilder.CreateTable(
                name: "countries",
                columns: table => new
                {
                    id = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_risk_country = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_countries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "counter_parties",
                columns: table => new
                {
                    id = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    country_id = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_counter_parties", x => x.id);
                    table.ForeignKey(
                        name: "fk_counter_parties_countries_country_id",
                        column: x => x.country_id,
                        principalTable: "countries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_transactions_counter_party_id",
                table: "transactions",
                column: "counter_party_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_external_id",
                table: "transactions",
                column: "external_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_hash",
                table: "transactions",
                column: "hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clients_country_id",
                table: "clients",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_counter_parties_country_id",
                table: "counter_parties",
                column: "country_id");

            migrationBuilder.AddForeignKey(
                name: "fk_clients_countries_country_id",
                table: "clients",
                column: "country_id",
                principalTable: "countries",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_counter_parties_counter_party_id",
                table: "transactions",
                column: "counter_party_id",
                principalTable: "counter_parties",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clients_countries_country_id",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "fk_transactions_counter_parties_counter_party_id",
                table: "transactions");

            migrationBuilder.DropTable(
                name: "counter_parties");

            migrationBuilder.DropTable(
                name: "countries");

            migrationBuilder.DropIndex(
                name: "ix_transactions_counter_party_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_external_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_hash",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_clients_country_id",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "comment",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "hash",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "country_id",
                table: "clients");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "alerts");

            migrationBuilder.AlterColumn<long>(
                name: "counter_party_id",
                table: "transactions",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "clients",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "country_code",
                table: "clients",
                type: "character(2)",
                fixedLength: true,
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "alerts",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AddColumn<DateTime>(
                name: "resolved_at",
                table: "alerts",
                type: "timestamp with time zone",
                nullable: true);
        }
    }
}
