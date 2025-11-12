namespace StudentAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class CorrectAppDbContext : DbMigration
    {
        public override void Up()
        {
            // Remove old index if it existed
            DropIndex("dbo.StudentClass", "IX_StudentClass");

            // Recreate separate indexes for foreign keys if needed
            CreateIndex("dbo.StudentClass", "StudentId");
            CreateIndex("dbo.StudentClass", "ClassId");

            // ⚠️ DO NOT drop 'Id' if it doesn't exist
            // DropColumn("dbo.StudentClass", "Id"); // REMOVE THIS LINE
        }

        public override void Down()
        {
            // If you really had an 'Id' column before and you want to revert to that state
            // you can keep this, otherwise remove it too

            // AddColumn("dbo.StudentClass", "Id", c => c.Int(nullable: false)); // REMOVE IF YOU NEVER HAD IT

            DropIndex("dbo.StudentClass", new[] { "ClassId" });
            DropIndex("dbo.StudentClass", new[] { "StudentId" });

            CreateIndex("dbo.StudentClass", new[] { "StudentId", "ClassId" }, unique: true, name: "IX_StudentClass");
        }
    }
}
