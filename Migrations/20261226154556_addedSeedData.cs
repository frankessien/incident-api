using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace incident_api.Migrations;

/// <inheritdoc />
public partial class _20261226154556_addedSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Incidents",
            columns: new[] { "Id", "CreatedAt", "Description", "Priority", "ReferenceCode", "ReportedBy", "ResolvedAt", "Status", "TechnicianId", "Title", "UpdatedAt" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 12, 23, 9, 15, 0, 0, DateTimeKind.Unspecified), "HP LaserJet 400 not responding to print jobs since 9 AM.", 0, "INC-001", "j.smith", null, 3, null, "Printer offline on 3rd floor", null },
                { 5, new DateTime(2026, 12, 25, 2, 0, 0, 0, DateTimeKind.Unspecified), "Nightly SQL backup to NAS failed with disk full error.", 2, "INC-005", "system", null, 3, null, "Backup job failed", null }
            });

        migrationBuilder.InsertData(
            table: "Technicians",
            columns: new[] { "Id", "Email", "FullName", "IsActive" },
            values: new object[,]
            {
                { 1, "james@email.com", "james", true },
                { 2, "Frank@email.com", "Frank", true },
                { 3, "Mike@email.com", "Mike", false }
            });

        migrationBuilder.InsertData(
            table: "IncidentComments",
            columns: new[] { "Id", "Author", "CreatedAt", "IncidentId", "Message" },
            values: new object[] { 1, "John Smith", new DateTime(2026, 12, 26, 14, 30, 0, 0, DateTimeKind.Unspecified), 1, "Server restored to full capacity after failover to backup cluster. Root cause: disk failure on node-3." });

        migrationBuilder.InsertData(
            table: "Incidents",
            columns: new[] { "Id", "CreatedAt", "Description", "Priority", "ReferenceCode", "ReportedBy", "ResolvedAt", "Status", "TechnicianId", "Title", "UpdatedAt" },
            values: new object[,]
            {
                { 2, new DateTime(2026, 12, 24, 14, 30, 0, 0, DateTimeKind.Unspecified), "Exchange server not sending outbound mail. Affects all departments.", 3, "INC-002", "m.chen", null, 4, 2, "Email server down", null },
                { 3, new DateTime(2026, 12, 20, 11, 0, 0, 0, DateTimeKind.Unspecified), "Speeds dropping below 5 Mbps during video calls.", 1, "INC-003", "a.okafor", new DateTime(2026, 12, 20, 16, 45, 0, 0, DateTimeKind.Unspecified), 5, 1, "Slow internet in meeting room B", null },
                { 4, new DateTime(2026, 12, 25, 8, 10, 0, 0, DateTimeKind.Unspecified), "Windows Update stuck at 87%, machine stuck in reboot loop.", 2, "INC-004", "r.patel", null, 4, 1, "Laptop won't boot after update", null }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "IncidentComments",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Incidents",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Incidents",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Incidents",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Incidents",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Technicians",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Incidents",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Technicians",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Technicians",
            keyColumn: "Id",
            keyValue: 2);
    }
}
