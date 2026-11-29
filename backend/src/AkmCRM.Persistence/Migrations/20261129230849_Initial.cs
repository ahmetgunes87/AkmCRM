using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkmCRM.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfilePhoto = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreateUserId = table.Column<int>(type: "int", nullable: true),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(128)", maxLength: 128, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(64)", maxLength: 64, nullable: false),
                    AuthenticatorType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Towns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    TownName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Towns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Towns_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RoleOperationClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    OperationClaimId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleOperationClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleOperationClaims_OperationClaims_OperationClaimId",
                        column: x => x.OperationClaimId,
                        principalTable: "OperationClaims",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoleOperationClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Advances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestUserId = table.Column<int>(type: "int", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResponseUserId = table.Column<int>(type: "int", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResponseMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Advances_Users_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Advances_Users_ResponseUserId",
                        column: x => x.ResponseUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreateUserId = table.Column<int>(type: "int", nullable: false),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Announcements_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Announcements_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CollectionDatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataType = table.Column<byte>(type: "tinyint", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<byte>(type: "tinyint", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreateUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionDatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CollectionDatas_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Costs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CostType = table.Column<int>(type: "int", nullable: false),
                    RequestUserId = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    RequestDate = table.Column<DateTime>(type: "date", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Vat = table.Column<int>(type: "int", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ResponseUserId = table.Column<int>(type: "int", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Costs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Costs_Users_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Costs_Users_ResponseUserId",
                        column: x => x.ResponseUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Demands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    RequestUserId = table.Column<int>(type: "int", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "date", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ResponseUserId = table.Column<int>(type: "int", nullable: true),
                    ResponseMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Demands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Demands_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Demands_Users_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Demands_Users_ResponseUserId",
                        column: x => x.ResponseUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeOfTheMonths",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<byte>(type: "tinyint", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreateUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeOfTheMonths", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeOfTheMonths_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeOfTheMonths_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Logs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Permits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermitType = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RequestUserId = table.Column<int>(type: "int", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseUserId = table.Column<int>(type: "int", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaskDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResponseMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permits_Users_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Permits_Users_ResponseUserId",
                        column: x => x.ResponseUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RevokedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ReplacedByToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ReasonRevoked = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    AppointedUserId = table.Column<int>(type: "int", nullable: true),
                    RequestUserId = table.Column<int>(type: "int", nullable: false),
                    TicketDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Priority = table.Column<byte>(type: "tinyint", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_Users_AppointedUserId",
                        column: x => x.AppointedUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tickets_Users_RequestUserId",
                        column: x => x.RequestUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserDetails",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IdentityNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    School = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Job = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Experience = table.Column<byte>(type: "tinyint", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Iban = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: false),
                    StartDateOfWork = table.Column<DateTime>(type: "date", nullable: false),
                    EndDateOfWork = table.Column<DateTime>(type: "date", nullable: true),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetails", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserDetails_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserDetails_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserOperationClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OperationClaimId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOperationClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserOperationClaims_OperationClaims_OperationClaimId",
                        column: x => x.OperationClaimId,
                        principalTable: "OperationClaims",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserOperationClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TownId = table.Column<int>(type: "int", nullable: false),
                    DistrictName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_Towns_TownId",
                        column: x => x.TownId,
                        principalTable: "Towns",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TicketMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MessageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketMessages_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TicketMessages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ScanDatas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    TownId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BuildingNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BuildingName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ElevatorCount = table.Column<int>(type: "int", nullable: false),
                    MaintenanceFirm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ManagerFullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TagDate = table.Column<DateTime>(type: "date", nullable: true),
                    TagColor = table.Column<int>(type: "int", nullable: true),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateUserId = table.Column<int>(type: "int", nullable: false),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScanDatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScanDatas_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ScanDatas_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ScanDatas_Towns_TownId",
                        column: x => x.TownId,
                        principalTable: "Towns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ScanDatas_Users_CreateUserId",
                        column: x => x.CreateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ScanDatas_Users_UpdateUserId",
                        column: x => x.UpdateUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "OperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "DashboardTotals.Read", null },
                    { 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tickets.Read", null },
                    { 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tickets.Create", null },
                    { 4, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tickets.Update", null },
                    { 5, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tickets.Delete", null },
                    { 6, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllTickets.Read", null },
                    { 7, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllTickets.Update", null },
                    { 8, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllTickets.Delete", null },
                    { 9, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyPermits.Read", null },
                    { 10, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyPermits.Create", null },
                    { 11, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyPermits.Delete", null },
                    { 12, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyCosts.Read", null },
                    { 13, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyCosts.Create", null },
                    { 14, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyCosts.Delete", null },
                    { 15, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyAdvances.Read", null },
                    { 16, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyAdvances.Create", null },
                    { 17, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyAdvances.Delete", null },
                    { 18, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyDemands.Read", null },
                    { 19, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyDemands.Create", null },
                    { 20, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "MyDemands.Delete", null },
                    { 21, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelPermits.Read", null },
                    { 22, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelPermits.Update", null },
                    { 23, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelPermits.Delete", null },
                    { 24, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PermitTable.Read", null },
                    { 25, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelCosts.Read", null },
                    { 26, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelCosts.Update", null },
                    { 27, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelCosts.Delete", null },
                    { 28, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelAdvances.Read", null },
                    { 29, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelAdvances.Update", null },
                    { 30, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelAdvances.Delete", null },
                    { 31, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelDemands.Read", null },
                    { 32, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelDemands.Update", null },
                    { 33, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "PersonnelDemands.Delete", null },
                    { 34, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ScanDatas.Read", null },
                    { 35, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ScanDatas.Create", null },
                    { 36, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ScanDatas.Update", null },
                    { 37, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ScanDatas.Delete", null },
                    { 38, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllScanDatas.Read", null },
                    { 39, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllScanDatas.Update", null },
                    { 40, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AllScanDatas.Delete", null },
                    { 41, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Users.Read", null },
                    { 42, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Users.Create", null },
                    { 43, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Users.Update", null },
                    { 44, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "UserDetails.Read", null },
                    { 45, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "UserDetails.Update", null },
                    { 46, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Products.Read", null },
                    { 47, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Products.Create", null },
                    { 48, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Products.Update", null },
                    { 49, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Announcements.Read", null },
                    { 50, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Announcements.Create", null },
                    { 51, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Announcements.Update", null },
                    { 52, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Announcements.Delete", null },
                    { 53, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "EmployeesOfTheMonth.Read", null },
                    { 54, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "EmployeesOfTheMonth.Create", null },
                    { 55, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "EmployeesOfTheMonth.Delete", null },
                    { 56, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "CollectionDatas.Read", null },
                    { 57, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "CollectionDatas.Create", null },
                    { 58, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "CollectionDatas.Delete", null },
                    { 59, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "AuditLogs.Read", null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Admin", null },
                    { 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Yönetici", null },
                    { 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tarama Elemani", null },
                    { 4, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Insan Kaynaklari", null },
                    { 5, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mühendis", null },
                    { 6, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Muhasebe", null },
                    { 7, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Planlama Uzmani", null }
                });

            migrationBuilder.InsertData(
                table: "RoleOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "RoleId", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 2, null },
                    { 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 2, null },
                    { 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 2, null },
                    { 4, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 2, null },
                    { 5, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 2, null },
                    { 6, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 2, null },
                    { 7, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 2, null },
                    { 8, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 2, null },
                    { 9, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 2, null },
                    { 10, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 2, null },
                    { 11, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 2, null },
                    { 12, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 2, null },
                    { 13, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 2, null },
                    { 14, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 2, null },
                    { 15, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 2, null },
                    { 16, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 2, null },
                    { 17, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 41, 2, null },
                    { 18, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 42, 2, null },
                    { 19, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 43, 2, null },
                    { 20, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 44, 2, null },
                    { 21, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 45, 2, null },
                    { 22, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 46, 2, null },
                    { 23, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 47, 2, null },
                    { 24, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 48, 2, null },
                    { 25, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 49, 2, null },
                    { 26, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 50, 2, null },
                    { 27, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 51, 2, null },
                    { 28, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 52, 2, null },
                    { 29, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 53, 2, null },
                    { 30, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 54, 2, null },
                    { 31, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 55, 2, null },
                    { 32, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 56, 2, null },
                    { 33, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 57, 2, null },
                    { 34, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 58, 2, null },
                    { 35, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 31, 2, null },
                    { 36, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 32, 2, null },
                    { 37, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21, 2, null },
                    { 38, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22, 2, null },
                    { 39, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24, 2, null },
                    { 40, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25, 2, null },
                    { 41, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26, 2, null },
                    { 42, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 28, 2, null },
                    { 43, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 29, 2, null },
                    { 44, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 34, 2, null },
                    { 45, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 35, 2, null },
                    { 46, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 36, 2, null },
                    { 47, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 38, 2, null },
                    { 48, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 39, 2, null },
                    { 49, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 2, null },
                    { 50, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 37, 2, null },
                    { 51, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 40, 2, null },
                    { 52, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 3, null },
                    { 53, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 3, null },
                    { 54, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 3, null },
                    { 55, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 3, null },
                    { 56, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 3, null },
                    { 57, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 3, null },
                    { 58, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 3, null },
                    { 59, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 3, null },
                    { 60, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 3, null },
                    { 61, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 3, null },
                    { 62, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 3, null },
                    { 63, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 3, null },
                    { 64, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 3, null },
                    { 65, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 3, null },
                    { 66, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 3, null },
                    { 67, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 3, null },
                    { 68, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 34, 3, null },
                    { 69, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 35, 3, null },
                    { 70, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 36, 3, null },
                    { 71, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 4, null },
                    { 72, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 4, null },
                    { 73, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 4, null },
                    { 74, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 4, null },
                    { 75, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 4, null },
                    { 76, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 4, null },
                    { 77, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 4, null },
                    { 78, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 4, null },
                    { 79, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 4, null },
                    { 80, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 4, null },
                    { 81, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 4, null },
                    { 82, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 4, null },
                    { 83, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 4, null },
                    { 84, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 4, null },
                    { 85, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 4, null },
                    { 86, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 4, null },
                    { 87, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 41, 4, null },
                    { 88, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 42, 4, null },
                    { 89, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 43, 4, null },
                    { 90, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 44, 4, null },
                    { 91, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 45, 4, null },
                    { 92, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 46, 4, null },
                    { 93, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 47, 4, null },
                    { 94, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 48, 4, null },
                    { 95, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 49, 4, null },
                    { 96, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 50, 4, null },
                    { 97, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 51, 4, null },
                    { 98, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 52, 4, null },
                    { 99, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 53, 4, null },
                    { 100, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 54, 4, null },
                    { 101, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 55, 4, null },
                    { 102, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 56, 4, null },
                    { 103, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 57, 4, null },
                    { 104, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 58, 4, null },
                    { 105, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 31, 4, null },
                    { 106, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 32, 4, null },
                    { 107, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21, 4, null },
                    { 108, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22, 4, null },
                    { 109, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24, 4, null },
                    { 110, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 5, null },
                    { 111, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 5, null },
                    { 112, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 5, null },
                    { 113, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 5, null },
                    { 114, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 5, null },
                    { 115, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 5, null },
                    { 116, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 5, null },
                    { 117, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 5, null },
                    { 118, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 5, null },
                    { 119, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 5, null },
                    { 120, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 5, null },
                    { 121, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 5, null },
                    { 122, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 5, null },
                    { 123, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 5, null },
                    { 124, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 5, null },
                    { 125, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 5, null },
                    { 126, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 34, 5, null },
                    { 127, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 35, 5, null },
                    { 128, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 36, 5, null },
                    { 129, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 6, null },
                    { 130, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 6, null },
                    { 131, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 6, null },
                    { 132, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 6, null },
                    { 133, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 6, null },
                    { 134, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 6, null },
                    { 135, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 6, null },
                    { 136, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 6, null },
                    { 137, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 6, null },
                    { 138, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 6, null },
                    { 139, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 6, null },
                    { 140, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 6, null },
                    { 141, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 6, null },
                    { 142, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 6, null },
                    { 143, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 6, null },
                    { 144, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 6, null },
                    { 145, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25, 6, null },
                    { 146, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26, 6, null },
                    { 147, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 28, 6, null },
                    { 148, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 29, 6, null },
                    { 149, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21, 6, null },
                    { 150, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, 7, null },
                    { 151, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, 7, null },
                    { 152, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, 7, null },
                    { 153, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12, 7, null },
                    { 154, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13, 7, null },
                    { 155, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14, 7, null },
                    { 156, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15, 7, null },
                    { 157, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16, 7, null },
                    { 158, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17, 7, null },
                    { 159, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18, 7, null },
                    { 160, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19, 7, null },
                    { 161, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20, 7, null },
                    { 162, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 7, null },
                    { 163, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, 7, null },
                    { 164, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 7, null },
                    { 165, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 7, null },
                    { 166, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 34, 7, null },
                    { 167, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 35, 7, null },
                    { 168, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 36, 7, null },
                    { 169, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 38, 7, null },
                    { 170, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 39, 7, null },
                    { 171, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21, 7, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Advances_RequestDate",
                table: "Advances",
                column: "RequestDate");

            migrationBuilder.CreateIndex(
                name: "IX_Advances_RequestUserId",
                table: "Advances",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Advances_ResponseUserId",
                table: "Advances",
                column: "ResponseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CreateUserId",
                table: "Announcements",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_UpdateUserId",
                table: "Announcements",
                column: "UpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionDatas_CreateUserId",
                table: "CollectionDatas",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionDatas_DataType_Year_Month",
                table: "CollectionDatas",
                columns: new[] { "DataType", "Year", "Month" },
                unique: true,
                filter: "[DeletedDate] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Costs_RequestDate",
                table: "Costs",
                column: "RequestDate");

            migrationBuilder.CreateIndex(
                name: "IX_Costs_RequestUserId",
                table: "Costs",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Costs_ResponseUserId",
                table: "Costs",
                column: "ResponseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Demands_ProductId",
                table: "Demands",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Demands_RequestDate",
                table: "Demands",
                column: "RequestDate");

            migrationBuilder.CreateIndex(
                name: "IX_Demands_RequestUserId",
                table: "Demands",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Demands_ResponseUserId",
                table: "Demands",
                column: "ResponseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_TownId",
                table: "Districts",
                column: "TownId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeOfTheMonths_CreateUserId",
                table: "EmployeeOfTheMonths",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeOfTheMonths_UserId",
                table: "EmployeeOfTheMonths",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeOfTheMonths_Year_Month",
                table: "EmployeeOfTheMonths",
                columns: new[] { "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Date",
                table: "Logs",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_UserId",
                table: "Logs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationClaims_Name",
                table: "OperationClaims",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permits_EndDate",
                table: "Permits",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Permits_RequestDate",
                table: "Permits",
                column: "RequestDate");

            migrationBuilder.CreateIndex(
                name: "IX_Permits_RequestUserId",
                table: "Permits",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Permits_ResponseUserId",
                table: "Permits",
                column: "ResponseUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleOperationClaims_OperationClaimId",
                table: "RoleOperationClaims",
                column: "OperationClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleOperationClaims_RoleId_OperationClaimId",
                table: "RoleOperationClaims",
                columns: new[] { "RoleId", "OperationClaimId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true,
                filter: "[DeletedDate] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_CityId",
                table: "ScanDatas",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_CreatedDate",
                table: "ScanDatas",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_CreateUserId",
                table: "ScanDatas",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_DistrictId",
                table: "ScanDatas",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_TownId",
                table: "ScanDatas",
                column: "TownId");

            migrationBuilder.CreateIndex(
                name: "IX_ScanDatas_UpdateUserId",
                table: "ScanDatas",
                column: "UpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TicketId",
                table: "TicketMessages",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_UserId",
                table: "TicketMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AppointedUserId",
                table: "Tickets",
                column: "AppointedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_RequestUserId",
                table: "Tickets",
                column: "RequestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_RoleId",
                table: "Tickets",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Towns_CityId",
                table: "Towns",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_UpdateUserId",
                table: "UserDetails",
                column: "UpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOperationClaims_OperationClaimId",
                table: "UserOperationClaims",
                column: "OperationClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOperationClaims_UserId_OperationClaimId",
                table: "UserOperationClaims",
                columns: new[] { "UserId", "OperationClaimId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_RoleId",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreateUserId",
                table: "Users",
                column: "CreateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[DeletedDate] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UpdateUserId",
                table: "Users",
                column: "UpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Advances");

            migrationBuilder.DropTable(
                name: "Announcements");

            migrationBuilder.DropTable(
                name: "CollectionDatas");

            migrationBuilder.DropTable(
                name: "Costs");

            migrationBuilder.DropTable(
                name: "Demands");

            migrationBuilder.DropTable(
                name: "EmployeeOfTheMonths");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "Permits");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RoleOperationClaims");

            migrationBuilder.DropTable(
                name: "ScanDatas");

            migrationBuilder.DropTable(
                name: "TicketMessages");

            migrationBuilder.DropTable(
                name: "UserDetails");

            migrationBuilder.DropTable(
                name: "UserOperationClaims");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "OperationClaims");

            migrationBuilder.DropTable(
                name: "Towns");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
