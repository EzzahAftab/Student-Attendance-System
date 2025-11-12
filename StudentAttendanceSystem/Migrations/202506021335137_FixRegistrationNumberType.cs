namespace StudentAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixRegistrationNumberType : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Students", "RegistrationNumber", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "RegistrationNumber", c => c.String());
        }
    }
}
