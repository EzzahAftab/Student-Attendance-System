namespace StudentAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUniqueIndexOnRegistrationNumber : DbMigration
    {
        public override void Up()
        {
            CreateIndex(
    "dbo.Students",
    new[] { "RegistrationNumber", "ClassId" },
    unique: true,
    name: "IX_Student_Registration_Class"
);
        }
        
        public override void Down()
        {
        }
    }
}
