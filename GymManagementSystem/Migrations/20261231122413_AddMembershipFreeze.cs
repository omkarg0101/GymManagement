using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMembershipFreeze : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FrozenDays",
                table: "MemberSubscription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FrozenFrom",
                table: "MemberSubscription",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FrozenTo",
                table: "MemberSubscription",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FrozenDays",
                table: "MemberSubscription");

            migrationBuilder.DropColumn(
                name: "FrozenFrom",
                table: "MemberSubscription");

            migrationBuilder.DropColumn(
                name: "FrozenTo",
                table: "MemberSubscription");
        }
    }
}
