namespace StudentAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatedAgain : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Students", "RegistrationNumber", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Students", new[] { "RegistrationNumber" });
        }
    }
}
