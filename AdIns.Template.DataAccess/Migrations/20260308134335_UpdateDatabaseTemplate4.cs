using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payment_reservation",
                table: "payment");

            migrationBuilder.DropForeignKey(
                name: "fk_reservation_guest",
                table: "reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_reservation_room_room_id",
                table: "reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_roomservice_reservation",
                table: "roomservice");

            migrationBuilder.DropTable(
                name: "ref_zipcode");

            migrationBuilder.DropColumn(
                name: "room_i_d",
                table: "room");

            migrationBuilder.DropColumn(
                name: "room_type_i_d",
                table: "room");

            migrationBuilder.CreateIndex(
                name: "ix_room_connected_room_id",
                table: "room",
                column: "connected_room_id");

            migrationBuilder.AddForeignKey(
                name: "fk_payment_reservation_reservation_i_d",
                table: "payment",
                column: "reservation_i_d",
                principalTable: "reservation",
                principalColumn: "reservation_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_reservation_guest_guest_id",
                table: "reservation",
                column: "guest_id",
                principalTable: "guest",
                principalColumn: "guest_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_reservation_room",
                table: "reservation",
                column: "room_id",
                principalTable: "room",
                principalColumn: "room_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_room_parent",
                table: "room",
                column: "connected_room_id",
                principalTable: "room",
                principalColumn: "room_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_roomservice_reservation_reservation_id",
                table: "roomservice",
                column: "reservation_id",
                principalTable: "reservation",
                principalColumn: "reservation_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payment_reservation_reservation_i_d",
                table: "payment");

            migrationBuilder.DropForeignKey(
                name: "fk_reservation_guest_guest_id",
                table: "reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_reservation_room",
                table: "reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_room_parent",
                table: "room");

            migrationBuilder.DropForeignKey(
                name: "fk_roomservice_reservation_reservation_id",
                table: "roomservice");

            migrationBuilder.DropIndex(
                name: "ix_room_connected_room_id",
                table: "room");

            migrationBuilder.AddColumn<long>(
                name: "room_i_d",
                table: "room",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "room_type_i_d",
                table: "room",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "ref_zipcode",
                columns: table => new
                {
                    ref_zipcode_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    city = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    kecamatan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    kelurahan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    zipcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_zipcode", x => x.ref_zipcode_id);
                });

            migrationBuilder.AddForeignKey(
                name: "fk_payment_reservation",
                table: "payment",
                column: "reservation_i_d",
                principalTable: "reservation",
                principalColumn: "reservation_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_reservation_guest",
                table: "reservation",
                column: "guest_id",
                principalTable: "guest",
                principalColumn: "guest_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_reservation_room_room_id",
                table: "reservation",
                column: "room_id",
                principalTable: "room",
                principalColumn: "room_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_roomservice_reservation",
                table: "roomservice",
                column: "reservation_id",
                principalTable: "reservation",
                principalColumn: "reservation_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
