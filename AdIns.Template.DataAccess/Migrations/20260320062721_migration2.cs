using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "loan_header",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "loan_header",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "loan_header",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "loan_header",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "loan_header",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "loan_header",
                type: "xid",
                rowVersion: true,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "loan_header");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "loan_header");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "loan_header");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "loan_header");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "loan_header");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "loan_header");
        }
    }
}
