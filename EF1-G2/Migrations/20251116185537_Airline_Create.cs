using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF1_G2.Migrations
{
    /// <inheritdoc />
    public partial class Airline_Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AircraftRouteTable",
                columns: table => new
                {
                    Ac_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Route_id = table.Column<int>(type: "int", nullable: false),
                    Departure = table.Column<TimeOnly>(type: "time", nullable: false),
                    NumOFPass = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Arrival = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftRouteTable", x => x.Ac_id);
                });

            migrationBuilder.CreateTable(
                name: "AircraftTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Capcity = table.Column<int>(type: "int", nullable: false),
                    ModelName = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    PilotName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    AssistantName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Host1 = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Host2 = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Al_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AirLinePhones",
                columns: table => new
                {
                    Al_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phone = table.Column<int>(type: "int", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AirLinePhones", x => x.Al_id);
                });

            migrationBuilder.CreateTable(
                name: "AirLineTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AirlineName = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    AirlineAddress = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    CountPerson = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AirLineTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeName = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Address = table.Column<int>(type: "int", maxLength: 500, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    BdYear = table.Column<int>(type: "int", maxLength: 4, nullable: false),
                    BdMonth = table.Column<int>(type: "int", nullable: false),
                    bdDay = table.Column<int>(type: "int", nullable: false),
                    Al_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmpQualification",
                columns: table => new
                {
                    Emp_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qualification = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpQualification", x => x.Emp_id);
                });

            migrationBuilder.CreateTable(
                name: "RouteTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Distance = table.Column<int>(type: "int", nullable: false),
                    Destination = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Origin = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Classification = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteTable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransactionTable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionDescription = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Al_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionTable", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AircraftRouteTable");

            migrationBuilder.DropTable(
                name: "AircraftTable");

            migrationBuilder.DropTable(
                name: "AirLinePhones");

            migrationBuilder.DropTable(
                name: "AirLineTable");

            migrationBuilder.DropTable(
                name: "EmployeeTable");

            migrationBuilder.DropTable(
                name: "EmpQualification");

            migrationBuilder.DropTable(
                name: "RouteTable");

            migrationBuilder.DropTable(
                name: "TransactionTable");
        }
    }
}
