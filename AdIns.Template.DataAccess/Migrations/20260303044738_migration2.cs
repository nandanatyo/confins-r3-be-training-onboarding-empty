using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_room_reservation",
                table: "room");

            migrationBuilder.AlterColumn<long>(
                name: "room_id",
                table: "room",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "ix_reservation_room_id",
                table: "reservation",
                column: "room_id");

            migrationBuilder.AddForeignKey(
                name: "fk_reservation_room",
                table: "reservation",
                column: "room_id",
                principalTable: "room",
                principalColumn: "room_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_reservation_room",
                table: "reservation");

            migrationBuilder.DropIndex(
                name: "ix_reservation_room_id",
                table: "reservation");

            migrationBuilder.AlterColumn<long>(
                name: "room_id",
                table: "room",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddForeignKey(
                name: "fk_room_reservation",
                table: "room",
                column: "room_id",
                principalTable: "reservation",
                principalColumn: "reservation_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
