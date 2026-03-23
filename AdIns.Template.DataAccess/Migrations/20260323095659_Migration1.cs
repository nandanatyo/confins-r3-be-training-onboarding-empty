using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Migration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "master_sequence",
                columns: table => new
                {
                    master_sequence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_seq_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sequence_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seq_no = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_sequence", x => x.master_sequence_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_family_relation",
                columns: table => new
                {
                    ref_family_relation_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    family_relation_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_family_relation", x => x.ref_family_relation_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_tax_scheme",
                columns: table => new
                {
                    ref_tax_scheme_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    contract_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    item_desc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    item_key = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_tax_scheme", x => x.ref_tax_scheme_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_zipcode",
                columns: table => new
                {
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    zipcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    kecamatan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    kelurahan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    kota = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_zipcode", x => x.ref_zipcode_id);
                });

            migrationBuilder.CreateTable(
                name: "office",
                columns: table => new
                {
                    office_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    office_code = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    office_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    main_branch = table.Column<bool>(type: "boolean", nullable: false),
                    office_parent_id = table.Column<long>(type: "bigint", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    office_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    office_phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_office", x => x.office_id);
                    table.ForeignKey(
                        name: "fk_office_parent",
                        column: x => x.office_parent_id,
                        principalTable: "office",
                        principalColumn: "office_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_office_zipcode",
                        column: x => x.ref_zipcode_id,
                        principalTable: "ref_zipcode",
                        principalColumn: "ref_zipcode_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employee",
                columns: table => new
                {
                    employee_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    employee_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    office_id = table.Column<long>(type: "bigint", nullable: false),
                    ktp_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    gender = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    is_married = table.Column<bool>(type: "boolean", nullable: false),
                    join_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    employee_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    employee_phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    employee_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    contract_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    assigned_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee", x => x.employee_id);
                    table.ForeignKey(
                        name: "fk_employee_office",
                        column: x => x.office_id,
                        principalTable: "office",
                        principalColumn: "office_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_employee_zipcode",
                        column: x => x.ref_zipcode_id,
                        principalTable: "ref_zipcode",
                        principalColumn: "ref_zipcode_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "emp_tax_scheme",
                columns: table => new
                {
                    emp_tax_scheme_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    emp_item_key = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ref_tax_scheme_id = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emp_tax_scheme", x => x.emp_tax_scheme_id);
                    table.ForeignKey(
                        name: "fk_emp_tax_scheme_employee",
                        column: x => x.employee_id,
                        principalTable: "employee",
                        principalColumn: "employee_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_emp_tax_scheme_ref",
                        column: x => x.ref_tax_scheme_id,
                        principalTable: "ref_tax_scheme",
                        principalColumn: "ref_tax_scheme_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employee_family",
                columns: table => new
                {
                    employee_family_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    family_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ref_family_relation_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    family_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    family_phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_family", x => x.employee_family_id);
                    table.ForeignKey(
                        name: "fk_employee_family_employee",
                        column: x => x.employee_id,
                        principalTable: "employee",
                        principalColumn: "employee_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employee_family_ref_relation",
                        column: x => x.ref_family_relation_id,
                        principalTable: "ref_family_relation",
                        principalColumn: "ref_family_relation_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employee_history",
                columns: table => new
                {
                    employee_history_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<long>(type: "bigint", nullable: false),
                    employee_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    employee_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    office_id = table.Column<long>(type: "bigint", nullable: false),
                    ktp_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    gender = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    is_married = table.Column<bool>(type: "boolean", nullable: false),
                    join_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    employee_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    employee_phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    employee_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    contract_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    assigned_status = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false),
                    update_seq = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employee_history", x => x.employee_history_id);
                    table.ForeignKey(
                        name: "fk_employee_history_employee",
                        column: x => x.employee_id,
                        principalTable: "employee",
                        principalColumn: "employee_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_employee_history_office",
                        column: x => x.office_id,
                        principalTable: "office",
                        principalColumn: "office_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_employee_history_zipcode",
                        column: x => x.ref_zipcode_id,
                        principalTable: "ref_zipcode",
                        principalColumn: "ref_zipcode_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_emp_tax_scheme_employee_id",
                table: "emp_tax_scheme",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_emp_tax_scheme_ref_tax_scheme_id",
                table: "emp_tax_scheme",
                column: "ref_tax_scheme_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_office_id",
                table: "employee",
                column: "office_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_ref_zipcode_id",
                table: "employee",
                column: "ref_zipcode_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_family_employee_id",
                table: "employee_family",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_family_ref_family_relation_id",
                table: "employee_family",
                column: "ref_family_relation_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_history_employee_id",
                table: "employee_history",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_history_office_id",
                table: "employee_history",
                column: "office_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_history_ref_zipcode_id",
                table: "employee_history",
                column: "ref_zipcode_id");

            migrationBuilder.CreateIndex(
                name: "ix_office_office_parent_id",
                table: "office",
                column: "office_parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_office_ref_zipcode_id",
                table: "office",
                column: "ref_zipcode_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emp_tax_scheme");

            migrationBuilder.DropTable(
                name: "employee_family");

            migrationBuilder.DropTable(
                name: "employee_history");

            migrationBuilder.DropTable(
                name: "master_sequence");

            migrationBuilder.DropTable(
                name: "ref_tax_scheme");

            migrationBuilder.DropTable(
                name: "ref_family_relation");

            migrationBuilder.DropTable(
                name: "employee");

            migrationBuilder.DropTable(
                name: "office");

            migrationBuilder.DropTable(
                name: "ref_zipcode");
        }
    }
}
