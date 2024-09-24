using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AlterTablesNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Projects_project_id",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectMembers_Projects_project_id",
                table: "ProjectMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectMembers_Users_user_id",
                table: "ProjectMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_Records_Categories_category_id",
                table: "Records");

            migrationBuilder.DropForeignKey(
                name: "FK_Records_Projects_project_id",
                table: "Records");

            migrationBuilder.DropForeignKey(
                name: "FK_Records_Users_user_id",
                table: "Records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Records",
                table: "Records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Projects",
                table: "Projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectMembers",
                table: "ProjectMembers");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Records",
                newName: "records");

            migrationBuilder.RenameTable(
                name: "Projects",
                newName: "projects");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "categories");

            migrationBuilder.RenameTable(
                name: "ProjectMembers",
                newName: "project_members");

            migrationBuilder.RenameIndex(
                name: "IX_Records_user_id",
                table: "records",
                newName: "IX_records_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_Records_project_id",
                table: "records",
                newName: "IX_records_project_id");

            migrationBuilder.RenameIndex(
                name: "IX_Records_category_id",
                table: "records",
                newName: "IX_records_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_Categories_project_id",
                table: "categories",
                newName: "IX_categories_project_id");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectMembers_project_id",
                table: "project_members",
                newName: "IX_project_members_project_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_records",
                table: "records",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_projects",
                table: "projects",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_categories",
                table: "categories",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_project_members",
                table: "project_members",
                columns: new[] { "user_id", "project_id" });

            migrationBuilder.AddForeignKey(
                name: "FK_categories_projects_project_id",
                table: "categories",
                column: "project_id",
                principalTable: "projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_project_members_projects_project_id",
                table: "project_members",
                column: "project_id",
                principalTable: "projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_project_members_users_user_id",
                table: "project_members",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_records_categories_category_id",
                table: "records",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_records_projects_project_id",
                table: "records",
                column: "project_id",
                principalTable: "projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_records_users_user_id",
                table: "records",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_categories_projects_project_id",
                table: "categories");

            migrationBuilder.DropForeignKey(
                name: "FK_project_members_projects_project_id",
                table: "project_members");

            migrationBuilder.DropForeignKey(
                name: "FK_project_members_users_user_id",
                table: "project_members");

            migrationBuilder.DropForeignKey(
                name: "FK_records_categories_category_id",
                table: "records");

            migrationBuilder.DropForeignKey(
                name: "FK_records_projects_project_id",
                table: "records");

            migrationBuilder.DropForeignKey(
                name: "FK_records_users_user_id",
                table: "records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_records",
                table: "records");

            migrationBuilder.DropPrimaryKey(
                name: "PK_projects",
                table: "projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_categories",
                table: "categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_project_members",
                table: "project_members");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "records",
                newName: "Records");

            migrationBuilder.RenameTable(
                name: "projects",
                newName: "Projects");

            migrationBuilder.RenameTable(
                name: "categories",
                newName: "Categories");

            migrationBuilder.RenameTable(
                name: "project_members",
                newName: "ProjectMembers");

            migrationBuilder.RenameIndex(
                name: "IX_records_user_id",
                table: "Records",
                newName: "IX_Records_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_records_project_id",
                table: "Records",
                newName: "IX_Records_project_id");

            migrationBuilder.RenameIndex(
                name: "IX_records_category_id",
                table: "Records",
                newName: "IX_Records_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_categories_project_id",
                table: "Categories",
                newName: "IX_Categories_project_id");

            migrationBuilder.RenameIndex(
                name: "IX_project_members_project_id",
                table: "ProjectMembers",
                newName: "IX_ProjectMembers_project_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Records",
                table: "Records",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Projects",
                table: "Projects",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectMembers",
                table: "ProjectMembers",
                columns: new[] { "user_id", "project_id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Projects_project_id",
                table: "Categories",
                column: "project_id",
                principalTable: "Projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectMembers_Projects_project_id",
                table: "ProjectMembers",
                column: "project_id",
                principalTable: "Projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectMembers_Users_user_id",
                table: "ProjectMembers",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Categories_category_id",
                table: "Records",
                column: "category_id",
                principalTable: "Categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Projects_project_id",
                table: "Records",
                column: "project_id",
                principalTable: "Projects",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Records_Users_user_id",
                table: "Records",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
