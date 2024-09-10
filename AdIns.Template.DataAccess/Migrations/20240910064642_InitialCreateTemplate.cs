using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "holiday_schm_h",
                columns: table => new
                {
                    holiday_schm_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    holiday_schm_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    holiday_schm_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("pk_holiday_schm_h", x => x.holiday_schm_h_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_curr",
                columns: table => new
                {
                    reff_curr_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    curr_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    curr_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("pk_ref_curr", x => x.reff_curr_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_master_type",
                columns: table => new
                {
                    ref_master_type_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_master_type", x => x.ref_master_type_code);
                });

            migrationBuilder.CreateTable(
                name: "ref_prov_district",
                columns: table => new
                {
                    ref_prov_district_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    prov_district_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    prov_district_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    district_reg_rpt_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    parent_id = table.Column<long>(type: "bigint", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    phn_area = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_prov_district", x => x.ref_prov_district_id);
                    table.ForeignKey(
                        name: "fk_ref_prov_district_parent",
                        column: x => x.parent_id,
                        principalTable: "ref_prov_district",
                        principalColumn: "ref_prov_district_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ref_role",
                columns: table => new
                {
                    ref_role_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("pk_ref_role", x => x.ref_role_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_user",
                columns: table => new
                {
                    ref_user_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("pk_ref_user", x => x.ref_user_id);
                });

            migrationBuilder.CreateTable(
                name: "working_hour_schm_h",
                columns: table => new
                {
                    working_hour_schm_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    working_hour_schm_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    working_hour_schm_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("pk_working_hour_schm_h", x => x.working_hour_schm_h_id);
                });

            migrationBuilder.CreateTable(
                name: "holiday_schm_d",
                columns: table => new
                {
                    holiday_schm_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    holiday_schm_h_id = table.Column<long>(type: "bigint", nullable: false),
                    holiday_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_public_holiday = table.Column<bool>(type: "boolean", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_holiday_schm_d", x => x.holiday_schm_d_id);
                    table.ForeignKey(
                        name: "fk_holiday_schm_h_holiday_schm_d",
                        column: x => x.holiday_schm_h_id,
                        principalTable: "holiday_schm_h",
                        principalColumn: "holiday_schm_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ref_master",
                columns: table => new
                {
                    ref_master_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descr = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ref_master_type_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    seq_no = table.Column<int>(type: "integer", nullable: false),
                    is_deletable = table.Column<bool>(type: "boolean", nullable: false),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_ref_master", x => x.ref_master_id);
                    table.ForeignKey(
                        name: "fk_ref_master_type_ref_master",
                        column: x => x.ref_master_type_code,
                        principalTable: "ref_master_type",
                        principalColumn: "ref_master_type_code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ref_zipcode",
                columns: table => new
                {
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    area_code_1 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    area_code_2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    city = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    zipcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ref_prov_district_id = table.Column<long>(type: "bigint", nullable: false),
                    sub_zipcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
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
                    table.ForeignKey(
                        name: "fk_ref_prov_district_ref_zipcode",
                        column: x => x.ref_prov_district_id,
                        principalTable: "ref_prov_district",
                        principalColumn: "ref_prov_district_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ref_user_of_role",
                columns: table => new
                {
                    ref_user_of_role_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ref_user_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_role_id = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_user_of_role", x => x.ref_user_of_role_id);
                    table.ForeignKey(
                        name: "fk_ref_role_ref_user_of_role",
                        column: x => x.ref_role_id,
                        principalTable: "ref_role",
                        principalColumn: "ref_role_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ref_user_ref_user_of_role",
                        column: x => x.ref_user_id,
                        principalTable: "ref_user",
                        principalColumn: "ref_user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "working_hour_schm_d",
                columns: table => new
                {
                    working_hour_schm_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    working_hour_schm_h_id = table.Column<long>(type: "bigint", nullable: false),
                    working_hour_schm_day = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    working_hour_from_1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    working_hour_to_1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    working_hour_from_2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    working_hour_to_2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_working_hour_schm_d", x => x.working_hour_schm_d_id);
                    table.ForeignKey(
                        name: "fk_working_hour_schm_h_working_hour_schm_d",
                        column: x => x.working_hour_schm_h_id,
                        principalTable: "working_hour_schm_h",
                        principalColumn: "working_hour_schm_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_holiday_schm_d_holiday_schm_h",
                table: "holiday_schm_d",
                column: "holiday_schm_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_ref_master_ref_master_type",
                table: "ref_master",
                column: "ref_master_type_code");

            migrationBuilder.CreateIndex(
                name: "ix_ref_prov_district_parent",
                table: "ref_prov_district",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_ref_user_of_role_ref_role_id",
                table: "ref_user_of_role",
                column: "ref_role_id");

            migrationBuilder.CreateIndex(
                name: "ix_ref_user_of_role_ref_user_id",
                table: "ref_user_of_role",
                column: "ref_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_ref_zipcode_ref_prov_district_id",
                table: "ref_zipcode",
                column: "ref_prov_district_id");

            migrationBuilder.CreateIndex(
                name: "ix_working_hour_schm_d_working_hour_schm_h_id",
                table: "working_hour_schm_d",
                column: "working_hour_schm_h_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "holiday_schm_d");

            migrationBuilder.DropTable(
                name: "ref_curr");

            migrationBuilder.DropTable(
                name: "ref_master");

            migrationBuilder.DropTable(
                name: "ref_user_of_role");

            migrationBuilder.DropTable(
                name: "ref_zipcode");

            migrationBuilder.DropTable(
                name: "working_hour_schm_d");

            migrationBuilder.DropTable(
                name: "holiday_schm_h");

            migrationBuilder.DropTable(
                name: "ref_master_type");

            migrationBuilder.DropTable(
                name: "ref_role");

            migrationBuilder.DropTable(
                name: "ref_user");

            migrationBuilder.DropTable(
                name: "ref_prov_district");

            migrationBuilder.DropTable(
                name: "working_hour_schm_h");
        }
    }
}
