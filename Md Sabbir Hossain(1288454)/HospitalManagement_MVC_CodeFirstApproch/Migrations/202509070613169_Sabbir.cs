namespace HospitalManagement_MVC_CodeFirstApproch.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Sabbir : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Patients",
                c => new
                    {
                        PatientId = c.Int(nullable: false, identity: true),
                        PatientName = c.String(nullable: false, maxLength: 50),
                        Age = c.Int(nullable: false),
                        AdmissionDate = c.DateTime(nullable: false),
                        Picture = c.String(),
                        IsCritical = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.PatientId);
            
            CreateTable(
                "dbo.TestRecords",
                c => new
                    {
                        TestRecordId = c.Int(nullable: false, identity: true),
                        PatientId = c.Int(nullable: false),
                        TestId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.TestRecordId)
                .ForeignKey("dbo.Patients", t => t.PatientId, cascadeDelete: true)
                .ForeignKey("dbo.Tests", t => t.TestId, cascadeDelete: true)
                .Index(t => t.PatientId)
                .Index(t => t.TestId);
            
            CreateTable(
                "dbo.Tests",
                c => new
                    {
                        TestId = c.Int(nullable: false, identity: true),
                        TestName = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.TestId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TestRecords", "TestId", "dbo.Tests");
            DropForeignKey("dbo.TestRecords", "PatientId", "dbo.Patients");
            DropIndex("dbo.TestRecords", new[] { "TestId" });
            DropIndex("dbo.TestRecords", new[] { "PatientId" });
            DropTable("dbo.Tests");
            DropTable("dbo.TestRecords");
            DropTable("dbo.Patients");
        }
    }
}
