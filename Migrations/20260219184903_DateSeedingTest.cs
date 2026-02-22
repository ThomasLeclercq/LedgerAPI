using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LedgerAPI.Migrations
{
    /// <inheritdoc />
    public partial class DateSeedingTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "Entity");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateCreated",
                table: "Transaction",
                type: "date",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateCreated",
                table: "Entry",
                type: "date",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateCreated",
                table: "Entity",
                type: "date",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateCreated",
                table: "Account",
                type: "date",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateUpdated",
                table: "Account",
                type: "date",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.Sql(@"
                CREATE FUNCTION update_account_updated_date() returns trigger as $$ 
                    begin
	                    UPDATE Account SET DateUpdated = NOW();
	                end    
	                $$ language plpgsql;

                CREATE TRIGGER Account_Date_Updated_Auto_Update
	                AFTER UPDATE ON public.""Account""
	                EXECUTE FUNCTION update_account_updated_date();
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Entry");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "DateUpdated",
                table: "Account");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "Transaction",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "Entity",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.Sql(@"
                BEGIN
                    drop TRIGGER Account_Date_Updated_Auto_Update ON public.""Account"";
                    drop function update_account_updated_date;
                END;
            ");
        }
    }
}
