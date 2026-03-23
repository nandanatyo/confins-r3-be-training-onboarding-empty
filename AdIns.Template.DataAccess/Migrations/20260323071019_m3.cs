using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_zipcode",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_zipcode",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_zipcode",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_zipcode",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_zipcode",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_zipcode",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_tax_scheme",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_tax_scheme",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_tax_scheme",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_tax_scheme",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_tax_scheme",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_tax_scheme",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_family_relation",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_family_relation",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_family_relation",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_family_relation",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_family_relation",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_family_relation",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "office",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "office",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "office",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "office",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "office",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "office",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "master_sequence",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "master_sequence",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "master_sequence",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "master_sequence",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "employee_history",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "employee_history",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "employee_history",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "employee_history",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "employee_history",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "employee_history",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "employee_family",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "employee_family",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "employee_family",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "employee_family",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "employee_family",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "employee_family",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "employee",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "employee",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "employee",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "employee",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "employee",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "employee",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "emp_tax_scheme",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "emp_tax_scheme",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "emp_tax_scheme",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "emp_tax_scheme",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "emp_tax_scheme",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "emp_tax_scheme",
                type: "xid",
                rowVersion: true,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_tax_scheme");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_family_relation");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "office");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "office");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "office");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "office");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "office");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "office");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "employee_history");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "employee_family");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "employee");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "emp_tax_scheme");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "emp_tax_scheme");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "emp_tax_scheme");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "emp_tax_scheme");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "emp_tax_scheme");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "emp_tax_scheme");
        }
    }
}
