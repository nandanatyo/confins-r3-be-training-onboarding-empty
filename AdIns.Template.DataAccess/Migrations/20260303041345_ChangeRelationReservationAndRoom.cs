using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRelationReservationAndRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_reservation_room_id",
                table: "reservation");

            migrationBuilder.CreateIndex(
                name: "ix_reservation_room_id",
                table: "reservation",
                column: "room_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_reservation_room_id",
                table: "reservation");

            migrationBuilder.CreateIndex(
                name: "ix_reservation_room_id",
                table: "reservation",
                column: "room_id",
                unique: true);
        }
    }
}
