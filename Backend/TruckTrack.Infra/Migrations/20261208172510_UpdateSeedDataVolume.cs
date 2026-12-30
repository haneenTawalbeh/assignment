using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TruckTrack.Infra.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedDataVolume : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "Trips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "IsActive", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "orders@jordanlogistics.jo", true, "Jordan Logistics & Trade Co.", "+96265510011" },
                    { 2, "supply@ammanfresh.jo", true, "Amman Fresh Markets", "+96265520022" },
                    { 3, "receiving@aqabaindustrial.jo", true, "Aqaba Industrial Supplies", "+96232010033" },
                    { 4, "dispatch@irbidcold.jo", true, "Irbid Cold Storage & Foods", "+96227240044" },
                    { 5, "logistics@zarqabuild.jo", true, "Zarqa Construction Materials", "+96253980055" },
                    { 6, "warehouse@deadseapharma.jo", true, "Dead Sea Pharma Distributors", "+96265850066" }
                });

            migrationBuilder.InsertData(
                table: "Trucks",
                columns: new[] { "Id", "CapacityTons", "Model", "PhotoUrl", "PlateNumber", "Status" },
                values: new object[,]
                {
                    { 1, 18.5m, "Mercedes-Benz Actros 2024", null, "50-10001", "OnTrip" },
                    { 2, 22.0m, "Volvo FH16 2023", null, "50-10002", "OnTrip" },
                    { 3, 16.0m, "MAN TGX 2023", null, "50-10003", "Available" },
                    { 4, 20.0m, "Scania R500 2022", null, "50-10004", "Available" },
                    { 5, 19.0m, "DAF XF 480 2022", null, "50-10005", "Available" },
                    { 6, 15.0m, "Iveco S-Way 2021", null, "50-10006", "Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "LicenceExpiry", "LicenceNumber", "PasswordHash", "PhoneNumber", "PhotoUrl", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "admin@trucktrack.jo", "System Admin", true, null, null, "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000001", null, 1 },
                    { 2, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "dispatcher1@trucktrack.jo", "Sara Al-Khatib", true, null, null, "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000002", null, 2 },
                    { 3, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "dispatcher2@trucktrack.jo", "Rami Haddadin", true, null, null, "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000003", null, 2 },
                    { 4, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver1@trucktrack.jo", "Ahmad Mansour", true, new DateTime(2029, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1001", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000004", null, 3 },
                    { 5, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver2@trucktrack.jo", "Khaled Obeidat", true, new DateTime(2028, 11, 20, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1002", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000005", null, 3 },
                    { 6, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver3@trucktrack.jo", "Omar Al-Zoubi", true, new DateTime(2030, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1003", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000006", null, 3 },
                    { 7, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver4@trucktrack.jo", "Tariq Al-Momani", true, new DateTime(2029, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1004", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000007", null, 3 },
                    { 8, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver5@trucktrack.jo", "Yousef Abu-Ruman", true, new DateTime(2028, 8, 25, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1005", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000008", null, 3 },
                    { 9, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Utc), "driver6@trucktrack.jo", "Zaid Al-Majali", true, new DateTime(2030, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "JO-DRV-1006", "$2a$11$8K1p/a0dL3.0R/2u/6.5/.Z8x7c6v5b4n3m2l1k0j9h8g7f6e5d4c", "+962790000009", null, 3 }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "CustomerId", "Latitude", "Longitude", "Name", "RadiusMeters", "Type" },
                values: new object[,]
                {
                    { 1, null, 31.8706, 36.004800000000003, "Sahab Central Warehouse", 350.0, "Warehouse" },
                    { 2, null, 32.083599999999997, 36.195, "Zarqa Free Zone Depot", 400.0, "Warehouse" },
                    { 9, null, 31.951599999999999, 35.933300000000003, "Downtown Amman Restricted Zone", 250.0, "Restricted" },
                    { 10, null, 31.969000000000001, 35.936, "Royal Palaces Perimeter Restricted", 300.0, "Restricted" }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAt", "IsRead", "Link", "Message", "Title", "UserId" },
                values: new object[] { 1, new DateTime(2026, 12, 8, 9, 0, 0, 0, DateTimeKind.Utc), true, "/trips/1", "Trip TRP-2026-001 has been assigned to you.", "Trip Dispatched", 4 });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAt", "Link", "Message", "Title", "UserId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 12, 8, 11, 0, 0, 0, DateTimeKind.Utc), "/alerts/1", "Speeding alert triggered on trip TRP-2026-003.", "Speeding Alert", 2 },
                    { 3, new DateTime(2026, 12, 8, 11, 30, 0, 0, DateTimeKind.Utc), "/alerts/2", "Truck entered restricted zone on trip TRP-2026-007.", "Restricted Zone Entry", 3 }
                });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "CancelReason", "CompletedAt", "CustomerEmail", "CustomerId", "CustomerName", "CustomerPhone", "DeliveredAt", "DriverId", "ExpectedArrival", "PlannedStart", "Reference", "StartedAt", "Status", "TrackingToken", "TruckId" },
                values: new object[,]
                {
                    { 1, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 12, 8, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-001", new DateTime(2026, 12, 8, 11, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000001A1B2C3D4E5F60718293A4B5C6D7E8F9000001EEF1122334455667788", 1 },
                    { 2, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", null, 5, new DateTime(2026, 12, 7, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-002", new DateTime(2026, 12, 7, 10, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000002A1B2C3D4E5F60718293A4B5C6D7E8F9000003DDE1122334455667788", 2 },
                    { 3, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", new DateTime(2026, 12, 7, 12, 30, 0, 0, DateTimeKind.Utc), 6, new DateTime(2026, 12, 7, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 7, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-003", new DateTime(2026, 12, 7, 9, 10, 0, 0, DateTimeKind.Utc), "Delivered", "00000003A1B2C3D4E5F60718293A4B5C6D7E8F9000005CCD1122334455667788", 5 },
                    { 4, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", null, 7, new DateTime(2026, 12, 6, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-004", new DateTime(2026, 12, 6, 8, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000004A1B2C3D4E5F60718293A4B5C6D7E8F9000007BBC1122334455667788", 2 },
                    { 5, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", null, 8, new DateTime(2026, 12, 8, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 18, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-005", null, "Dispatched", "00000005A1B2C3D4E5F60718293A4B5C6D7E8F9000009AAB1122334455667788", 4 },
                    { 6, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", null, 9, new DateTime(2026, 12, 8, 23, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 19, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-006", null, "Planned", "00000006A1B2C3D4E5F60718293A4B5C6D7E8F900000B99A1122334455667788", 5 },
                    { 7, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 12, 4, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-007", null, "Cancelled", "00000007A1B2C3D4E5F60718293A4B5C6D7E8F900000D8891122334455667788", 3 },
                    { 8, null, new DateTime(2026, 12, 4, 14, 0, 0, 0, DateTimeKind.Utc), "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", new DateTime(2026, 12, 4, 13, 30, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 12, 4, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-008", new DateTime(2026, 12, 4, 10, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000008A1B2C3D4E5F60718293A4B5C6D7E8F900000F7781122334455667788", 4 },
                    { 9, null, new DateTime(2026, 12, 3, 13, 0, 0, 0, DateTimeKind.Utc), "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", new DateTime(2026, 12, 3, 12, 30, 0, 0, DateTimeKind.Utc), 6, new DateTime(2026, 12, 3, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-009", new DateTime(2026, 12, 3, 9, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000009A1B2C3D4E5F60718293A4B5C6D7E8F90000116671122334455667788", 5 },
                    { 10, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", new DateTime(2026, 12, 3, 11, 30, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 12, 3, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-010", new DateTime(2026, 12, 3, 8, 10, 0, 0, DateTimeKind.Utc), "Delivered", "0000000AA1B2C3D4E5F60718293A4B5C6D7E8F90000135561122334455667788", 3 },
                    { 11, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", null, 8, new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 7, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-011", new DateTime(2026, 12, 2, 7, 10, 0, 0, DateTimeKind.Utc), "InTransit", "0000000BA1B2C3D4E5F60718293A4B5C6D7E8F90000154451122334455667788", 1 },
                    { 12, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", null, 9, new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 13, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-012", null, "Dispatched", "0000000CA1B2C3D4E5F60718293A4B5C6D7E8F90000173341122334455667788", 5 },
                    { 13, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 12, 8, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-013", null, "Planned", "0000000DA1B2C3D4E5F60718293A4B5C6D7E8F90000192231122334455667788", 3 },
                    { 14, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", null, 5, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-014", null, "Cancelled", "0000000EA1B2C3D4E5F60718293A4B5C6D7E8F900001B1121122334455667788", 4 },
                    { 15, null, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Utc), "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Utc), 6, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-015", new DateTime(2026, 11, 30, 9, 10, 0, 0, DateTimeKind.Utc), "Completed", "0000000FA1B2C3D4E5F60718293A4B5C6D7E8F900001D0011122334455667788", 5 },
                    { 16, null, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", new DateTime(2026, 11, 29, 11, 30, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 29, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-016", new DateTime(2026, 11, 29, 8, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000010A1B2C3D4E5F60718293A4B5C6D7E8F900001EEF01122334455667788", 3 },
                    { 17, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", new DateTime(2026, 11, 29, 10, 30, 0, 0, DateTimeKind.Utc), 8, new DateTime(2026, 11, 29, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 29, 7, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-017", new DateTime(2026, 11, 29, 7, 10, 0, 0, DateTimeKind.Utc), "Delivered", "00000011A1B2C3D4E5F60718293A4B5C6D7E8F9000020DDF1122334455667788", 4 },
                    { 18, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", null, 9, new DateTime(2026, 11, 28, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-018", new DateTime(2026, 11, 28, 12, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000012A1B2C3D4E5F60718293A4B5C6D7E8F9000022CCE1122334455667788", 2 },
                    { 19, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 20, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-019", null, "Dispatched", "00000013A1B2C3D4E5F60718293A4B5C6D7E8F9000024BBD1122334455667788", 3 },
                    { 20, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", null, 5, new DateTime(2026, 12, 9, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 21, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-020", null, "Planned", "00000014A1B2C3D4E5F60718293A4B5C6D7E8F9000026AAC1122334455667788", 4 },
                    { 21, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", null, 6, new DateTime(2026, 11, 26, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 26, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-021", null, "Cancelled", "00000015A1B2C3D4E5F60718293A4B5C6D7E8F900002899B1122334455667788", 5 },
                    { 22, null, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", new DateTime(2026, 11, 26, 11, 30, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 26, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-022", new DateTime(2026, 11, 26, 8, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000016A1B2C3D4E5F60718293A4B5C6D7E8F900002A88A1122334455667788", 3 },
                    { 23, null, new DateTime(2026, 11, 25, 11, 0, 0, 0, DateTimeKind.Utc), "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", new DateTime(2026, 11, 25, 10, 30, 0, 0, DateTimeKind.Utc), 8, new DateTime(2026, 11, 25, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 7, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-023", new DateTime(2026, 11, 25, 7, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000017A1B2C3D4E5F60718293A4B5C6D7E8F900002C7791122334455667788", 4 },
                    { 24, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", new DateTime(2026, 11, 25, 15, 30, 0, 0, DateTimeKind.Utc), 9, new DateTime(2026, 11, 25, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-024", new DateTime(2026, 11, 25, 12, 10, 0, 0, DateTimeKind.Utc), "Delivered", "00000018A1B2C3D4E5F60718293A4B5C6D7E8F900002E6681122334455667788", 5 },
                    { 25, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 11, 24, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 24, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-025", new DateTime(2026, 11, 24, 11, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000019A1B2C3D4E5F60718293A4B5C6D7E8F90000305571122334455667788", 1 },
                    { 26, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", null, 5, new DateTime(2026, 12, 8, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 15, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-026", null, "Dispatched", "0000001AA1B2C3D4E5F60718293A4B5C6D7E8F90000324461122334455667788", 4 },
                    { 27, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", null, 6, new DateTime(2026, 12, 8, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 16, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-027", null, "Planned", "0000001BA1B2C3D4E5F60718293A4B5C6D7E8F90000343351122334455667788", 5 },
                    { 28, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", null, 7, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 22, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-028", null, "Cancelled", "0000001CA1B2C3D4E5F60718293A4B5C6D7E8F90000362241122334455667788", 3 },
                    { 29, null, new DateTime(2026, 11, 22, 11, 0, 0, 0, DateTimeKind.Utc), "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", new DateTime(2026, 11, 22, 10, 30, 0, 0, DateTimeKind.Utc), 8, new DateTime(2026, 11, 22, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 22, 7, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-029", new DateTime(2026, 11, 22, 7, 10, 0, 0, DateTimeKind.Utc), "Completed", "0000001DA1B2C3D4E5F60718293A4B5C6D7E8F90000381131122334455667788", 4 },
                    { 30, null, new DateTime(2026, 11, 21, 16, 0, 0, 0, DateTimeKind.Utc), "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", new DateTime(2026, 11, 21, 15, 30, 0, 0, DateTimeKind.Utc), 9, new DateTime(2026, 11, 21, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-030", new DateTime(2026, 11, 21, 12, 10, 0, 0, DateTimeKind.Utc), "Completed", "0000001EA1B2C3D4E5F60718293A4B5C6D7E8F900003A0021122334455667788", 5 },
                    { 31, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", new DateTime(2026, 11, 21, 14, 30, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 11, 21, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 21, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-031", new DateTime(2026, 11, 21, 11, 10, 0, 0, DateTimeKind.Utc), "Delivered", "0000001FA1B2C3D4E5F60718293A4B5C6D7E8F900003BEF11122334455667788", 3 },
                    { 32, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", null, 5, new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-032", new DateTime(2026, 11, 20, 10, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000020A1B2C3D4E5F60718293A4B5C6D7E8F900003DDE01122334455667788", 2 },
                    { 33, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", null, 6, new DateTime(2026, 12, 9, 2, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 22, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-033", null, "Dispatched", "00000021A1B2C3D4E5F60718293A4B5C6D7E8F900003FCCF1122334455667788", 5 },
                    { 34, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", null, 7, new DateTime(2026, 12, 9, 3, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 23, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-034", null, "Planned", "00000022A1B2C3D4E5F60718293A4B5C6D7E8F9000041BBE1122334455667788", 3 },
                    { 35, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", null, 8, new DateTime(2026, 11, 18, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 18, 7, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-035", null, "Cancelled", "00000023A1B2C3D4E5F60718293A4B5C6D7E8F9000043AAD1122334455667788", 4 },
                    { 36, null, new DateTime(2026, 11, 18, 16, 0, 0, 0, DateTimeKind.Utc), "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", new DateTime(2026, 11, 18, 15, 30, 0, 0, DateTimeKind.Utc), 9, new DateTime(2026, 11, 18, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 18, 12, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-036", new DateTime(2026, 11, 18, 12, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000024A1B2C3D4E5F60718293A4B5C6D7E8F900004599C1122334455667788", 5 },
                    { 37, null, new DateTime(2026, 11, 17, 15, 0, 0, 0, DateTimeKind.Utc), "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", new DateTime(2026, 11, 17, 14, 30, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 11, 17, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 17, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-037", new DateTime(2026, 11, 17, 11, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000025A1B2C3D4E5F60718293A4B5C6D7E8F900004788B1122334455667788", 3 },
                    { 38, null, null, "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", new DateTime(2026, 11, 16, 13, 30, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 11, 16, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-038", new DateTime(2026, 11, 16, 10, 10, 0, 0, DateTimeKind.Utc), "Delivered", "00000026A1B2C3D4E5F60718293A4B5C6D7E8F900004977A1122334455667788", 4 },
                    { 39, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", null, 6, new DateTime(2026, 11, 16, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-039", new DateTime(2026, 11, 16, 9, 10, 0, 0, DateTimeKind.Utc), "InTransit", "00000027A1B2C3D4E5F60718293A4B5C6D7E8F900004B6691122334455667788", 1 },
                    { 40, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", null, 7, new DateTime(2026, 12, 8, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-040", null, "Dispatched", "00000028A1B2C3D4E5F60718293A4B5C6D7E8F900004D5581122334455667788", 3 },
                    { 41, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", null, 8, new DateTime(2026, 12, 8, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 18, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-041", null, "Planned", "00000029A1B2C3D4E5F60718293A4B5C6D7E8F900004F4471122334455667788", 4 },
                    { 42, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", null, 9, new DateTime(2026, 11, 14, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-042", null, "Cancelled", "0000002AA1B2C3D4E5F60718293A4B5C6D7E8F90000513361122334455667788", 5 },
                    { 43, null, new DateTime(2026, 11, 14, 15, 0, 0, 0, DateTimeKind.Utc), "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", new DateTime(2026, 11, 14, 14, 30, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 11, 14, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 14, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-043", new DateTime(2026, 11, 14, 11, 10, 0, 0, DateTimeKind.Utc), "Completed", "0000002BA1B2C3D4E5F60718293A4B5C6D7E8F90000532251122334455667788", 3 },
                    { 44, null, new DateTime(2026, 11, 13, 14, 0, 0, 0, DateTimeKind.Utc), "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", new DateTime(2026, 11, 13, 13, 30, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 11, 13, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 13, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-044", new DateTime(2026, 11, 13, 10, 10, 0, 0, DateTimeKind.Utc), "Completed", "0000002CA1B2C3D4E5F60718293A4B5C6D7E8F90000551141122334455667788", 4 },
                    { 45, null, null, "receiving@aqabaindustrial.jo", 3, "Aqaba Industrial Supplies", "+96232010033", new DateTime(2026, 11, 12, 12, 30, 0, 0, DateTimeKind.Utc), 6, new DateTime(2026, 11, 12, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-045", new DateTime(2026, 11, 12, 9, 10, 0, 0, DateTimeKind.Utc), "Delivered", "0000002DA1B2C3D4E5F60718293A4B5C6D7E8F90000570031122334455667788", 5 },
                    { 46, null, null, "dispatch@irbidcold.jo", 4, "Irbid Cold Storage & Foods", "+96227240044", null, 7, new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 8, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-046", new DateTime(2026, 11, 12, 8, 10, 0, 0, DateTimeKind.Utc), "InTransit", "0000002EA1B2C3D4E5F60718293A4B5C6D7E8F9000058EF21122334455667788", 2 },
                    { 47, null, null, "logistics@zarqabuild.jo", 5, "Zarqa Construction Materials", "+96253980055", null, 8, new DateTime(2026, 12, 9, 4, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-047", null, "Dispatched", "0000002FA1B2C3D4E5F60718293A4B5C6D7E8F900005ADE11122334455667788", 4 },
                    { 48, null, null, "warehouse@deadseapharma.jo", 6, "Dead Sea Pharma Distributors", "+96265850066", null, 9, new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 13, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-048", null, "Planned", "00000030A1B2C3D4E5F60718293A4B5C6D7E8F900005CCD01122334455667788", 5 },
                    { 49, null, null, "orders@jordanlogistics.jo", 1, "Jordan Logistics & Trade Co.", "+96265510011", null, 4, new DateTime(2026, 11, 10, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 10, 11, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-049", null, "Cancelled", "00000031A1B2C3D4E5F60718293A4B5C6D7E8F900005EBBF1122334455667788", 3 },
                    { 50, null, new DateTime(2026, 11, 9, 14, 0, 0, 0, DateTimeKind.Utc), "supply@ammanfresh.jo", 2, "Amman Fresh Markets", "+96265520022", new DateTime(2026, 11, 9, 13, 30, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 11, 9, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 9, 10, 0, 0, 0, DateTimeKind.Utc), "TRP-2026-050", new DateTime(2026, 11, 9, 10, 10, 0, 0, DateTimeKind.Utc), "Completed", "00000032A1B2C3D4E5F60718293A4B5C6D7E8F9000060AAE1122334455667788", 4 }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "CustomerId", "Latitude", "Longitude", "Name", "RadiusMeters", "Type" },
                values: new object[,]
                {
                    { 3, 1, 31.962800000000001, 35.908200000000001, "Abdali Distribution Hub", 200.0, "Delivery" },
                    { 4, 2, 31.996500000000001, 35.8504, "Khalda Retail Branch", 150.0, "Delivery" },
                    { 5, 3, 29.515000000000001, 35.002000000000002, "Aqaba Port Terminal Gate", 300.0, "Delivery" },
                    { 6, 4, 32.556800000000003, 35.846899999999998, "Irbid Northern Hub", 220.0, "Delivery" },
                    { 7, 5, 32.0608, 36.094200000000001, "Zarqa Industrial Yard", 250.0, "Delivery" },
                    { 8, 6, 31.7683, 35.588099999999997, "Sweimeh Medical Storage", 180.0, "Delivery" }
                });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "Id", "CreatedAt", "HandledById", "Latitude", "Longitude", "Message", "ResolutionNote", "Status", "TripId", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 7, 10, 10, 0, 0, DateTimeKind.Utc), null, 31.940999999999999, 35.936999999999998, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-003.", null, 2, 3, 0 },
                    { 2, new DateTime(2026, 12, 3, 10, 10, 0, 0, DateTimeKind.Utc), null, 32.012999999999998, 35.906999999999996, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-009.", null, 2, 9, 0 },
                    { 3, new DateTime(2026, 11, 30, 10, 10, 0, 0, DateTimeKind.Utc), null, 31.964999999999996, 35.996999999999993, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-015.", null, 2, 15, 0 }
                });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "Id", "CreatedAt", "HandledById", "Latitude", "Longitude", "Message", "ResolutionNote", "TripId", "Type" },
                values: new object[] { 4, new DateTime(2026, 11, 28, 13, 10, 0, 0, DateTimeKind.Utc), null, 32.000999999999998, 35.921999999999997, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-018.", null, 18, 0 });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "Id", "CreatedAt", "HandledById", "Latitude", "Longitude", "Message", "ResolutionNote", "Status", "TripId", "Type" },
                values: new object[,]
                {
                    { 5, new DateTime(2026, 11, 25, 13, 10, 0, 0, DateTimeKind.Utc), null, 31.952999999999996, 35.891999999999996, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-024.", null, 2, 24, 0 },
                    { 6, new DateTime(2026, 11, 21, 13, 10, 0, 0, DateTimeKind.Utc), null, 31.904999999999998, 35.981999999999999, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-030.", null, 2, 30, 0 },
                    { 7, new DateTime(2026, 11, 18, 13, 10, 0, 0, DateTimeKind.Utc), null, 31.976999999999997, 35.951999999999998, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-036.", null, 2, 36, 0 }
                });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "Id", "CreatedAt", "HandledById", "Latitude", "Longitude", "Message", "ResolutionNote", "TripId", "Type" },
                values: new object[] { 8, new DateTime(2026, 11, 16, 10, 10, 0, 0, DateTimeKind.Utc), null, 32.012999999999998, 35.996999999999993, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-039.", null, 39, 0 });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "Id", "CreatedAt", "HandledById", "Latitude", "Longitude", "Message", "ResolutionNote", "Status", "TripId", "Type" },
                values: new object[] { 9, new DateTime(2026, 11, 12, 10, 10, 0, 0, DateTimeKind.Utc), null, 31.964999999999996, 35.966999999999999, "Speeding detected: 98.5 km/h exceeded 90 km/h limit on TRP-2026-045.", null, 2, 45, 0 });

            migrationBuilder.InsertData(
                table: "LocationPings",
                columns: new[] { "Id", "Latitude", "Longitude", "RecordedAt", "SpeedKmh", "TripId" },
                values: new object[,]
                {
                    { 1, 31.891999999999999, 35.924999999999997, new DateTime(2026, 12, 8, 11, 40, 0, 0, DateTimeKind.Utc), 66.0, 1 },
                    { 2, 31.916999999999998, 35.906999999999996, new DateTime(2026, 12, 8, 12, 10, 0, 0, DateTimeKind.Utc), 74.0, 1 },
                    { 3, 31.904, 35.939999999999998, new DateTime(2026, 12, 7, 10, 40, 0, 0, DateTimeKind.Utc), 67.0, 2 },
                    { 4, 31.928999999999998, 35.921999999999997, new DateTime(2026, 12, 7, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 2 },
                    { 5, 31.916, 35.954999999999998, new DateTime(2026, 12, 7, 9, 40, 0, 0, DateTimeKind.Utc), 68.0, 3 },
                    { 6, 31.940999999999999, 35.936999999999998, new DateTime(2026, 12, 7, 10, 10, 0, 0, DateTimeKind.Utc), 98.5, 3 },
                    { 7, 31.927999999999997, 35.969999999999999, new DateTime(2026, 12, 6, 8, 40, 0, 0, DateTimeKind.Utc), 69.0, 4 },
                    { 8, 31.952999999999996, 35.951999999999998, new DateTime(2026, 12, 6, 9, 10, 0, 0, DateTimeKind.Utc), 74.0, 4 },
                    { 9, 31.975999999999999, 35.909999999999997, new DateTime(2026, 12, 4, 10, 40, 0, 0, DateTimeKind.Utc), 73.0, 8 },
                    { 10, 32.000999999999998, 35.891999999999996, new DateTime(2026, 12, 4, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 8 },
                    { 11, 31.988, 35.924999999999997, new DateTime(2026, 12, 3, 9, 40, 0, 0, DateTimeKind.Utc), 74.0, 9 },
                    { 12, 32.012999999999998, 35.906999999999996, new DateTime(2026, 12, 3, 10, 10, 0, 0, DateTimeKind.Utc), 98.5, 9 },
                    { 13, 31.879999999999999, 35.939999999999998, new DateTime(2026, 12, 3, 8, 40, 0, 0, DateTimeKind.Utc), 75.0, 10 },
                    { 14, 31.904999999999998, 35.921999999999997, new DateTime(2026, 12, 3, 9, 10, 0, 0, DateTimeKind.Utc), 74.0, 10 },
                    { 15, 31.891999999999999, 35.954999999999998, new DateTime(2026, 12, 2, 7, 40, 0, 0, DateTimeKind.Utc), 76.0, 11 },
                    { 16, 31.916999999999998, 35.936999999999998, new DateTime(2026, 12, 2, 8, 10, 0, 0, DateTimeKind.Utc), 74.0, 11 },
                    { 17, 31.939999999999998, 36.014999999999993, new DateTime(2026, 11, 30, 9, 40, 0, 0, DateTimeKind.Utc), 80.0, 15 },
                    { 18, 31.964999999999996, 35.996999999999993, new DateTime(2026, 11, 30, 10, 10, 0, 0, DateTimeKind.Utc), 98.5, 15 },
                    { 19, 31.951999999999998, 35.909999999999997, new DateTime(2026, 11, 29, 8, 40, 0, 0, DateTimeKind.Utc), 81.0, 16 },
                    { 20, 31.976999999999997, 35.891999999999996, new DateTime(2026, 11, 29, 9, 10, 0, 0, DateTimeKind.Utc), 74.0, 16 },
                    { 21, 31.963999999999999, 35.924999999999997, new DateTime(2026, 11, 29, 7, 40, 0, 0, DateTimeKind.Utc), 82.0, 17 },
                    { 22, 31.988999999999997, 35.906999999999996, new DateTime(2026, 11, 29, 8, 10, 0, 0, DateTimeKind.Utc), 74.0, 17 },
                    { 23, 31.975999999999999, 35.939999999999998, new DateTime(2026, 11, 28, 12, 40, 0, 0, DateTimeKind.Utc), 83.0, 18 },
                    { 24, 32.000999999999998, 35.921999999999997, new DateTime(2026, 11, 28, 13, 10, 0, 0, DateTimeKind.Utc), 98.5, 18 },
                    { 25, 31.904, 36.0, new DateTime(2026, 11, 26, 8, 40, 0, 0, DateTimeKind.Utc), 67.0, 22 },
                    { 26, 31.928999999999998, 35.981999999999999, new DateTime(2026, 11, 26, 9, 10, 0, 0, DateTimeKind.Utc), 74.0, 22 },
                    { 27, 31.916, 36.014999999999993, new DateTime(2026, 11, 25, 7, 40, 0, 0, DateTimeKind.Utc), 68.0, 23 },
                    { 28, 31.940999999999999, 35.996999999999993, new DateTime(2026, 11, 25, 8, 10, 0, 0, DateTimeKind.Utc), 74.0, 23 },
                    { 29, 31.927999999999997, 35.909999999999997, new DateTime(2026, 11, 25, 12, 40, 0, 0, DateTimeKind.Utc), 69.0, 24 },
                    { 30, 31.952999999999996, 35.891999999999996, new DateTime(2026, 11, 25, 13, 10, 0, 0, DateTimeKind.Utc), 98.5, 24 },
                    { 31, 31.939999999999998, 35.924999999999997, new DateTime(2026, 11, 24, 11, 40, 0, 0, DateTimeKind.Utc), 70.0, 25 },
                    { 32, 31.964999999999996, 35.906999999999996, new DateTime(2026, 11, 24, 12, 10, 0, 0, DateTimeKind.Utc), 74.0, 25 },
                    { 33, 31.988, 35.984999999999999, new DateTime(2026, 11, 22, 7, 40, 0, 0, DateTimeKind.Utc), 74.0, 29 },
                    { 34, 32.012999999999998, 35.966999999999999, new DateTime(2026, 11, 22, 8, 10, 0, 0, DateTimeKind.Utc), 74.0, 29 },
                    { 35, 31.879999999999999, 36.0, new DateTime(2026, 11, 21, 12, 40, 0, 0, DateTimeKind.Utc), 75.0, 30 },
                    { 36, 31.904999999999998, 35.981999999999999, new DateTime(2026, 11, 21, 13, 10, 0, 0, DateTimeKind.Utc), 98.5, 30 },
                    { 37, 31.891999999999999, 36.014999999999993, new DateTime(2026, 11, 21, 11, 40, 0, 0, DateTimeKind.Utc), 76.0, 31 },
                    { 38, 31.916999999999998, 35.996999999999993, new DateTime(2026, 11, 21, 12, 10, 0, 0, DateTimeKind.Utc), 74.0, 31 },
                    { 39, 31.904, 35.909999999999997, new DateTime(2026, 11, 20, 10, 40, 0, 0, DateTimeKind.Utc), 77.0, 32 },
                    { 40, 31.928999999999998, 35.891999999999996, new DateTime(2026, 11, 20, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 32 },
                    { 41, 31.951999999999998, 35.969999999999999, new DateTime(2026, 11, 18, 12, 40, 0, 0, DateTimeKind.Utc), 81.0, 36 },
                    { 42, 31.976999999999997, 35.951999999999998, new DateTime(2026, 11, 18, 13, 10, 0, 0, DateTimeKind.Utc), 98.5, 36 },
                    { 43, 31.963999999999999, 35.984999999999999, new DateTime(2026, 11, 17, 11, 40, 0, 0, DateTimeKind.Utc), 82.0, 37 },
                    { 44, 31.988999999999997, 35.966999999999999, new DateTime(2026, 11, 17, 12, 10, 0, 0, DateTimeKind.Utc), 74.0, 37 },
                    { 45, 31.975999999999999, 36.0, new DateTime(2026, 11, 16, 10, 40, 0, 0, DateTimeKind.Utc), 83.0, 38 },
                    { 46, 32.000999999999998, 35.981999999999999, new DateTime(2026, 11, 16, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 38 },
                    { 47, 31.988, 36.014999999999993, new DateTime(2026, 11, 16, 9, 40, 0, 0, DateTimeKind.Utc), 84.0, 39 },
                    { 48, 32.012999999999998, 35.996999999999993, new DateTime(2026, 11, 16, 10, 10, 0, 0, DateTimeKind.Utc), 98.5, 39 },
                    { 49, 31.916, 35.954999999999998, new DateTime(2026, 11, 14, 11, 40, 0, 0, DateTimeKind.Utc), 68.0, 43 },
                    { 50, 31.940999999999999, 35.936999999999998, new DateTime(2026, 11, 14, 12, 10, 0, 0, DateTimeKind.Utc), 74.0, 43 },
                    { 51, 31.927999999999997, 35.969999999999999, new DateTime(2026, 11, 13, 10, 40, 0, 0, DateTimeKind.Utc), 69.0, 44 },
                    { 52, 31.952999999999996, 35.951999999999998, new DateTime(2026, 11, 13, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 44 },
                    { 53, 31.939999999999998, 35.984999999999999, new DateTime(2026, 11, 12, 9, 40, 0, 0, DateTimeKind.Utc), 70.0, 45 },
                    { 54, 31.964999999999996, 35.966999999999999, new DateTime(2026, 11, 12, 10, 10, 0, 0, DateTimeKind.Utc), 98.5, 45 },
                    { 55, 31.951999999999998, 36.0, new DateTime(2026, 11, 12, 8, 40, 0, 0, DateTimeKind.Utc), 71.0, 46 },
                    { 56, 31.976999999999997, 35.981999999999999, new DateTime(2026, 11, 12, 9, 10, 0, 0, DateTimeKind.Utc), 74.0, 46 },
                    { 57, 31.879999999999999, 35.939999999999998, new DateTime(2026, 11, 9, 10, 40, 0, 0, DateTimeKind.Utc), 75.0, 50 },
                    { 58, 31.904999999999998, 35.921999999999997, new DateTime(2026, 11, 9, 11, 10, 0, 0, DateTimeKind.Utc), 74.0, 50 }
                });

            migrationBuilder.InsertData(
                table: "TripStops",
                columns: new[] { "Id", "ArrivedAt", "PodPhotoUrl", "ReceiverName", "Sequence", "TripId", "ZoneId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 8, 11, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 1, 1 },
                    { 2, null, null, null, 2, 1, 3 },
                    { 3, new DateTime(2026, 12, 7, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 2, 2 },
                    { 4, null, null, null, 2, 2, 4 },
                    { 5, new DateTime(2026, 12, 7, 9, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 3, 1 },
                    { 6, new DateTime(2026, 12, 7, 12, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #3", 2, 3, 5 },
                    { 7, new DateTime(2026, 12, 6, 8, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 4, 2 },
                    { 8, null, null, null, 2, 4, 6 },
                    { 9, null, null, null, 1, 5, 1 },
                    { 10, null, null, null, 2, 5, 7 },
                    { 11, null, null, null, 1, 6, 2 },
                    { 12, null, null, null, 2, 6, 8 },
                    { 13, null, null, null, 1, 7, 1 },
                    { 14, null, null, null, 2, 7, 3 },
                    { 15, new DateTime(2026, 12, 4, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 8, 2 },
                    { 16, new DateTime(2026, 12, 4, 13, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #8", 2, 8, 4 },
                    { 17, new DateTime(2026, 12, 3, 9, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 9, 1 },
                    { 18, new DateTime(2026, 12, 3, 12, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #9", 2, 9, 5 },
                    { 19, new DateTime(2026, 12, 3, 8, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 10, 2 },
                    { 20, new DateTime(2026, 12, 3, 11, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #10", 2, 10, 6 },
                    { 21, new DateTime(2026, 12, 2, 7, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 11, 1 },
                    { 22, null, null, null, 2, 11, 7 },
                    { 23, null, null, null, 1, 12, 2 },
                    { 24, null, null, null, 2, 12, 8 },
                    { 25, null, null, null, 1, 13, 1 },
                    { 26, null, null, null, 2, 13, 3 },
                    { 27, null, null, null, 1, 14, 2 },
                    { 28, null, null, null, 2, 14, 4 },
                    { 29, new DateTime(2026, 11, 30, 9, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 15, 1 },
                    { 30, new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #15", 2, 15, 5 },
                    { 31, new DateTime(2026, 11, 29, 8, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 16, 2 },
                    { 32, new DateTime(2026, 11, 29, 11, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #16", 2, 16, 6 },
                    { 33, new DateTime(2026, 11, 29, 7, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 17, 1 },
                    { 34, new DateTime(2026, 11, 29, 10, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #17", 2, 17, 7 },
                    { 35, new DateTime(2026, 11, 28, 12, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 18, 2 },
                    { 36, null, null, null, 2, 18, 8 },
                    { 37, null, null, null, 1, 19, 1 },
                    { 38, null, null, null, 2, 19, 3 },
                    { 39, null, null, null, 1, 20, 2 },
                    { 40, null, null, null, 2, 20, 4 },
                    { 41, null, null, null, 1, 21, 1 },
                    { 42, null, null, null, 2, 21, 5 },
                    { 43, new DateTime(2026, 11, 26, 8, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 22, 2 },
                    { 44, new DateTime(2026, 11, 26, 11, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #22", 2, 22, 6 },
                    { 45, new DateTime(2026, 11, 25, 7, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 23, 1 },
                    { 46, new DateTime(2026, 11, 25, 10, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #23", 2, 23, 7 },
                    { 47, new DateTime(2026, 11, 25, 12, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 24, 2 },
                    { 48, new DateTime(2026, 11, 25, 15, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #24", 2, 24, 8 },
                    { 49, new DateTime(2026, 11, 24, 11, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 25, 1 },
                    { 50, null, null, null, 2, 25, 3 },
                    { 51, null, null, null, 1, 26, 2 },
                    { 52, null, null, null, 2, 26, 4 },
                    { 53, null, null, null, 1, 27, 1 },
                    { 54, null, null, null, 2, 27, 5 },
                    { 55, null, null, null, 1, 28, 2 },
                    { 56, null, null, null, 2, 28, 6 },
                    { 57, new DateTime(2026, 11, 22, 7, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 29, 1 },
                    { 58, new DateTime(2026, 11, 22, 10, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #29", 2, 29, 7 },
                    { 59, new DateTime(2026, 11, 21, 12, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 30, 2 },
                    { 60, new DateTime(2026, 11, 21, 15, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #30", 2, 30, 8 },
                    { 61, new DateTime(2026, 11, 21, 11, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 31, 1 },
                    { 62, new DateTime(2026, 11, 21, 14, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #31", 2, 31, 3 },
                    { 63, new DateTime(2026, 11, 20, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 32, 2 },
                    { 64, null, null, null, 2, 32, 4 },
                    { 65, null, null, null, 1, 33, 1 },
                    { 66, null, null, null, 2, 33, 5 },
                    { 67, null, null, null, 1, 34, 2 },
                    { 68, null, null, null, 2, 34, 6 },
                    { 69, null, null, null, 1, 35, 1 },
                    { 70, null, null, null, 2, 35, 7 },
                    { 71, new DateTime(2026, 11, 18, 12, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 36, 2 },
                    { 72, new DateTime(2026, 11, 18, 15, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #36", 2, 36, 8 },
                    { 73, new DateTime(2026, 11, 17, 11, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 37, 1 },
                    { 74, new DateTime(2026, 11, 17, 14, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #37", 2, 37, 3 },
                    { 75, new DateTime(2026, 11, 16, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 38, 2 },
                    { 76, new DateTime(2026, 11, 16, 13, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #38", 2, 38, 4 },
                    { 77, new DateTime(2026, 11, 16, 9, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 39, 1 },
                    { 78, null, null, null, 2, 39, 5 },
                    { 79, null, null, null, 1, 40, 2 },
                    { 80, null, null, null, 2, 40, 6 },
                    { 81, null, null, null, 1, 41, 1 },
                    { 82, null, null, null, 2, 41, 7 },
                    { 83, null, null, null, 1, 42, 2 },
                    { 84, null, null, null, 2, 42, 8 },
                    { 85, new DateTime(2026, 11, 14, 11, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 43, 1 },
                    { 86, new DateTime(2026, 11, 14, 14, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #43", 2, 43, 3 },
                    { 87, new DateTime(2026, 11, 13, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 44, 2 },
                    { 88, new DateTime(2026, 11, 13, 13, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #44", 2, 44, 4 },
                    { 89, new DateTime(2026, 11, 12, 9, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 45, 1 },
                    { 90, new DateTime(2026, 11, 12, 12, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #45", 2, 45, 5 },
                    { 91, new DateTime(2026, 11, 12, 8, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 46, 2 },
                    { 92, null, null, null, 2, 46, 6 },
                    { 93, null, null, null, 1, 47, 1 },
                    { 94, null, null, null, 2, 47, 7 },
                    { 95, null, null, null, 1, 48, 2 },
                    { 96, null, null, null, 2, 48, 8 },
                    { 97, null, null, null, 1, 49, 1 },
                    { 98, null, null, null, 2, 49, 3 },
                    { 99, new DateTime(2026, 11, 9, 10, 15, 0, 0, DateTimeKind.Utc), null, null, 1, 50, 2 },
                    { 100, new DateTime(2026, 11, 9, 13, 30, 0, 0, DateTimeKind.Utc), null, "Receiver #50", 2, 50, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Alerts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "LocationPings",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "TripStops",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trucks",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "Trips");
        }
    }
}
