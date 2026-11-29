using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Competition.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueGeoSlugs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Live rows that already share a slug would make the unique index fail. The oldest row keeps the slug;
            // later ones get part of their Id appended, which can't clash with another slug.
            foreach (var table in new[] { "Countries", "Cities", "Stadiums" })
            {
                migrationBuilder.Sql($"""
                    UPDATE "{table}" t
                    SET "Slug" = left(d."Slug", 100) || '-' || left(t."Id"::text, 8)
                    FROM (
                        SELECT "Id", "Slug",
                               row_number() OVER (PARTITION BY "Slug" ORDER BY "CreatedAt", "Id") AS rn
                        FROM "{table}"
                        WHERE "DeletedAt" IS NULL
                    ) d
                    WHERE t."Id" = d."Id" AND d.rn > 1;
                    """);
            }

            migrationBuilder.CreateIndex(
                name: "IX_Stadiums_Slug",
                table: "Stadiums",
                column: "Slug",
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_Slug",
                table: "Countries",
                column: "Slug",
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Slug",
                table: "Cities",
                column: "Slug",
                unique: true,
                filter: "\"DeletedAt\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Stadiums_Slug",
                table: "Stadiums");

            migrationBuilder.DropIndex(
                name: "IX_Countries_Slug",
                table: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Cities_Slug",
                table: "Cities");
        }
    }
}
