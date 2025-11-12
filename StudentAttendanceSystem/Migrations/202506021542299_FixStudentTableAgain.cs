namespace StudentAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixStudentTableAgain : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Students", "ClassId", "dbo.Classes");

            // Drop all indexes on dbo.Students before renaming/altering
            DropIndex("dbo.Students", "IX_ClassId");
            DropIndex("dbo.Students", "IX_Students_RegistrationNumber");
            DropIndex("dbo.Students", "IX_Student_Registration_Class");
            DropIndex("dbo.Students", "IX_RegistrationNumber");

            RenameTable(name: "dbo.Attendances", newName: "Attendance");
            RenameTable(name: "dbo.Classes", newName: "Class");
            RenameTable(name: "dbo.Students", newName: "Student");

            CreateTable(
                "dbo.StudentClass",
                c => new
                {
                    StudentId = c.Int(nullable: false),
                    ClassId = c.Int(nullable: false)
                })
                .PrimaryKey(t => new { t.StudentId, t.ClassId })
                .ForeignKey("dbo.Class", t => t.ClassId, cascadeDelete: true)
                .ForeignKey("dbo.Student", t => t.StudentId, cascadeDelete: true)
                .Index(t => new { t.StudentId, t.ClassId }, unique: true, name: "IX_StudentClass");

            AlterColumn("dbo.Student", "RegistrationNumber", c => c.String(nullable: false, maxLength: 100));
            CreateIndex("dbo.Student", "RegistrationNumber", unique: true);

            DropColumn("dbo.Student", "ClassId");
        }


        public override void Down()
        {
            AddColumn("dbo.Student", "ClassId", c => c.Int(nullable: false));

            DropForeignKey("dbo.StudentClass", "StudentId", "dbo.Student");
            DropForeignKey("dbo.StudentClass", "ClassId", "dbo.Class");

            DropIndex("dbo.Student", new[] { "RegistrationNumber" });

            // Drop the index on junction table
            DropIndex("dbo.StudentClass", "IX_StudentClass");

            // If there were other indexes you dropped in Up(), drop them here too.
            // For safety, drop the same indexes you dropped in Up() (with new table names)
            // If the indexes no longer exist on "Student", no harm, but it's safe to be explicit.

            AlterColumn("dbo.Student", "RegistrationNumber", c => c.String(maxLength: 100));

            DropTable("dbo.StudentClass");

            CreateIndex("dbo.Student", "ClassId");
            CreateIndex("dbo.Student", "RegistrationNumber", unique: true);
            AddForeignKey("dbo.Student", "ClassId", "dbo.Class", "ClassId", cascadeDelete: true);

            RenameTable(name: "dbo.Student", newName: "Students");
            RenameTable(name: "dbo.Class", newName: "Classes");
            RenameTable(name: "dbo.Attendance", newName: "Attendances");
        }

    }
}
