using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolPlatform.Migrations
{
    /// <inheritdoc />
    public partial class AddSuperAdminAndSchoolFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Schools",
                newName: "SchoolYearStartDate");

            migrationBuilder.RenameColumn(
                name: "CanAssignTeachersToClasses",
                table: "AspNetUsers",
                newName: "MustChangePassword");

            migrationBuilder.AddColumn<string>(
                name: "AcademicEmail",
                table: "Schools",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsAcceptedBySuperAdmin",
                table: "Schools",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SchoolYearEndDate",
                table: "Schools",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AcademicEmail",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFirstLogin",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicEmail",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "IsAcceptedBySuperAdmin",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "SchoolYearEndDate",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "AcademicEmail",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsFirstLogin",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "SchoolYearStartDate",
                table: "Schools",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "MustChangePassword",
                table: "AspNetUsers",
                newName: "CanAssignTeachersToClasses");
        }
    }
}
