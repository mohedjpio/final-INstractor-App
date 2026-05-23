using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstructorApp.Migrations
{
    /// <inheritdoc />
    public partial class AddManyToManyDepartmentInstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Drop old FK columns that no longer exist on Instructor ────────
            // Only drop if they exist (guard for fresh databases that used the new model)

            // Drop foreign key constraint for CrsId if it exists
            migrationBuilder.Sql(@"
                SET @fk_name = (
                    SELECT CONSTRAINT_NAME 
                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'Instructors'
                      AND COLUMN_NAME = 'CrsId'
                      AND REFERENCED_TABLE_NAME IS NOT NULL
                    LIMIT 1
                );
                SET @sql = IF(@fk_name IS NOT NULL,
                    CONCAT('ALTER TABLE `Instructors` DROP FOREIGN KEY `', @fk_name, '`'),
                    'SELECT 1');
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
            ");

            // Drop foreign key constraint for DeptId if it exists
            migrationBuilder.Sql(@"
                SET @fk_name2 = (
                    SELECT CONSTRAINT_NAME 
                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'Instructors'
                      AND COLUMN_NAME = 'DeptId'
                      AND REFERENCED_TABLE_NAME IS NOT NULL
                    LIMIT 1
                );
                SET @sql2 = IF(@fk_name2 IS NOT NULL,
                    CONCAT('ALTER TABLE `Instructors` DROP FOREIGN KEY `', @fk_name2, '`'),
                    'SELECT 1');
                PREPARE stmt2 FROM @sql2;
                EXECUTE stmt2;
                DEALLOCATE PREPARE stmt2;
            ");

            // Drop CrsId column if it exists
            migrationBuilder.Sql(@"
                SET @col1 = (
                    SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'Instructors'
                      AND COLUMN_NAME = 'CrsId'
                    LIMIT 1
                );
                SET @sql3 = IF(@col1 IS NOT NULL,
                    'ALTER TABLE `Instructors` DROP COLUMN `CrsId`',
                    'SELECT 1');
                PREPARE stmt3 FROM @sql3;
                EXECUTE stmt3;
                DEALLOCATE PREPARE stmt3;
            ");

            // Drop DeptId column if it exists
            migrationBuilder.Sql(@"
                SET @col2 = (
                    SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                      AND TABLE_NAME = 'Instructors'
                      AND COLUMN_NAME = 'DeptId'
                    LIMIT 1
                );
                SET @sql4 = IF(@col2 IS NOT NULL,
                    'ALTER TABLE `Instructors` DROP COLUMN `DeptId`',
                    'SELECT 1');
                PREPARE stmt4 FROM @sql4;
                EXECUTE stmt4;
                DEALLOCATE PREPARE stmt4;
            ");

            // ── Create DepartmentInstructor join table ─────────────────────────
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS `DepartmentInstructor` (
                    `DepartmentsId` int NOT NULL,
                    `InstructorsId` int NOT NULL,
                    PRIMARY KEY (`DepartmentsId`, `InstructorsId`),
                    CONSTRAINT `FK_DeptInstr_Dept` FOREIGN KEY (`DepartmentsId`) REFERENCES `Departments`(`Id`) ON DELETE CASCADE,
                    CONSTRAINT `FK_DeptInstr_Instr` FOREIGN KEY (`InstructorsId`) REFERENCES `Instructors`(`Id`) ON DELETE CASCADE
                ) CHARACTER SET=utf8mb4;
            ");

            // ── Recreate CourseInstructor if missing (may already exist) ──────
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS `CourseInstructor` (
                    `InstructorsId` int NOT NULL,
                    `TaughtCoursesId` int NOT NULL,
                    PRIMARY KEY (`InstructorsId`, `TaughtCoursesId`),
                    CONSTRAINT `FK_CrsInstr_Instr` FOREIGN KEY (`InstructorsId`) REFERENCES `Instructors`(`Id`) ON DELETE CASCADE,
                    CONSTRAINT `FK_CrsInstr_Crs` FOREIGN KEY (`TaughtCoursesId`) REFERENCES `Courses`(`Id`) ON DELETE CASCADE
                ) CHARACTER SET=utf8mb4;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS `DepartmentInstructor`;");

            // Restore DeptId column
            migrationBuilder.AddColumn<int>(
                name: "DeptId",
                table: "Instructors",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }
    }
}
