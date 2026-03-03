using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Entities3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MASTER_SEQUENCE",
                columns: table => new
                {
                    MASTER_SEQUENCE_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MASTER_SEQ_CODE = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    SEQUENCE_NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SEQ_NO = table.Column<int>(type: "integer", nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MASTER_SEQUENCE", x => x.MASTER_SEQUENCE_ID);
                });

            migrationBuilder.CreateTable(
                name: "REF_ZIPCODE",
                columns: table => new
                {
                    REF_ZIPCODE_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZIPCODE = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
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
                    table.PrimaryKey("PK_REF_ZIPCODE", x => x.REF_ZIPCODE_ID);
                });

            migrationBuilder.CreateTable(
                name: "ROOM_TYPE",
                columns: table => new
                {
                    ROOM_TYPE_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ROOM_TYPE_CODE = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    ROOM_TYPE_NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROOM_TYPE", x => x.ROOM_TYPE_ID);
                });

            migrationBuilder.CreateTable(
                name: "ROOM",
                columns: table => new
                {
                    ROOM_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ROOM_NUMBER = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ROOM_STAT = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ROOM_TYPE_ID = table.Column<long>(type: "bigint", nullable: false),
                    PRICE_PER_NIGHT = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    MAX_CAPACITY = table.Column<int>(type: "integer", nullable: false),
                    CONNECTED_ROOM_ID = table.Column<long>(type: "bigint", nullable: false),
                    USR_CRT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    USR_UPD = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DTM_CRT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DTM_UPD = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    INTEGRITY_VALUE = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ROW_VERSION = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROOM", x => x.ROOM_ID);
                    table.ForeignKey(
                        name: "FK_ROOM_ROOM_TYPE",
                        column: x => x.ROOM_TYPE_ID,
                        principalTable: "ROOM_TYPE",
                        principalColumn: "ROOM_TYPE_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ROOM_ROOM_TYPE_ID",
                table: "ROOM",
                column: "ROOM_TYPE_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MASTER_SEQUENCE");

            migrationBuilder.DropTable(
                name: "REF_ZIPCODE");

            migrationBuilder.DropTable(
                name: "ROOM");

            migrationBuilder.DropTable(
                name: "ROOM_TYPE");
        }
    }
}
