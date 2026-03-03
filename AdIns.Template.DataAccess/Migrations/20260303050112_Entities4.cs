using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Entities4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GUEST",
                columns: table => new
                {
                    GUEST_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FULL_NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EMAIL = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ID_NO = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    PHONE = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    IS_VIP = table.Column<bool>(type: "boolean", nullable: false),
                    ADDRESS = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ZIP_CODE = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    KECAMATAN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    KELURAHAN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CITY = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GUEST", x => x.GUEST_ID);
                });

            migrationBuilder.CreateTable(
                name: "RESERVATION",
                columns: table => new
                {
                    RESERVATION_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RESERVATION_ID_NO = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    GUEST_ID = table.Column<long>(type: "bigint", nullable: false),
                    ROOM_ID = table.Column<long>(type: "bigint", nullable: false),
                    CHECK_IN_DT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CHECK_OUT_DT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    TOTAL_PRICE = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type:  "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RESERVATION", x => x.RESERVATION_ID);
                    table.ForeignKey(
                        name: "FK_RESERVATION_GUEST",
                        column: x => x.GUEST_ID,
                        principalTable: "GUEST",
                        principalColumn: "GUEST_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RESERVATION_ROOM",
                        column: x => x.ROOM_ID,
                        principalTable: "ROOM",
                        principalColumn: "ROOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PAYMENT",
                columns: table => new
                {
                    PAYMENT_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RESERVATION_ID = table.Column<long>(type: "bigint", nullable: false),
                    PAYMENT_DT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PAYMENT_AMT = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    PAYMENT_METHOD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAYMENT", x => x.PAYMENT_ID);
                    table.ForeignKey(
                        name: "FK_PAYMENT_RESERVATION",
                        column: x => x.RESERVATION_ID,
                        principalTable: "RESERVATION",
                        principalColumn: "RESERVATION_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ROOM_SERVICE",
                columns: table => new
                {
                    SERVICE_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RESERVATION_ID = table.Column<long>(type: "bigint", nullable: false),
                    SERVICE_DESCR = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SERVICE_PRICE = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    SERVICE_DT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROOM_SERVICE", x => x.SERVICE_ID);
                    table.ForeignKey(
                        name: "FK_ROOM_SERVICE_RESERVATION",
                        column: x => x.RESERVATION_ID,
                        principalTable: "RESERVATION",
                        principalColumn: "RESERVATION_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PAYMENT_RESERVATION_ID",
                table: "PAYMENT",
                column: "RESERVATION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RESERVATION_GUEST_ID",
                table: "RESERVATION",
                column: "GUEST_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RESERVATION_ROOM_ID",
                table: "RESERVATION",
                column: "ROOM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ROOM_SERVICE_RESERVATION_ID",
                table: "ROOM_SERVICE",
                column: "RESERVATION_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PAYMENT");

            migrationBuilder.DropTable(
                name: "ROOM_SERVICE");

            migrationBuilder.DropTable(
                name: "RESERVATION");

            migrationBuilder.DropTable(
                name: "GUEST");
        }
    }
}
