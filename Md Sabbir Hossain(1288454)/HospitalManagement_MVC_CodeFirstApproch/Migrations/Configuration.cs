namespace HospitalManagement_MVC_CodeFirstApproch.Migrations
{
    using HospitalManagement_MVC_CodeFirstApproch.Models;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<HospitalManagement_MVC_CodeFirstApproch.Models.PatientTestDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(HospitalManagement_MVC_CodeFirstApproch.Models.PatientTestDbContext context)
        {
            context.Tests.AddOrUpdate(
                t => t.TestName,
                new Test { TestName = "Blood Test" },
                new Test { TestName = "Urine Test" },
                new Test { TestName = "X-Ray" },
                new Test { TestName = "ECG" },
                new Test { TestName = "CBC" }
            );
            context.SaveChanges(); 
            var sabbir = new Patient
            {
                PatientName = "Kamal",
                Age = 30,
                AdmissionDate = DateTime.Now.AddDays(-5),
                Picture = "/Images/Patients/c.jpg",
                IsCritical = false
            };

            var akash = new Patient
            {
                PatientName = "Akash",
                Age = 30,
                AdmissionDate = DateTime.Now.AddDays(-7),
                Picture = "/Images/Patients/d.jpg",
                IsCritical = false
            };

            var karim = new Patient
            {
                PatientName = "Md Sabir Hossain",
                Age = 40,
                AdmissionDate = DateTime.Now.AddDays(-10),
                Picture = "/Images/Patients/sabbir.jpg",
                IsCritical = false
            };
            context.Patients.AddOrUpdate(e => e.PatientName, sabbir, akash,karim);
            context.SaveChanges();      
            var bloodTest = context.Tests.FirstOrDefault(a => a.TestName == "Blood Test");
            var urineTest = context.Tests.FirstOrDefault(b => b.TestName == "Urine Test");
            var xrayTest = context.Tests.FirstOrDefault(c => c.TestName == "X-Ray");
            var ecgTest = context.Tests.FirstOrDefault(d => d.TestName == "ECG");

            if (bloodTest != null && urineTest != null && xrayTest != null && ecgTest != null)
            {
                context.TestRecords.AddOrUpdate(
                    tr => new { tr.PatientId, tr.TestId },                 
                    new TestRecord { PatientId = sabbir.PatientId, TestId = bloodTest.TestId },
                    new TestRecord { PatientId = sabbir.PatientId, TestId = urineTest.TestId },
                    new TestRecord { PatientId = akash.PatientId, TestId = xrayTest.TestId },
                    new TestRecord { PatientId = akash.PatientId, TestId = urineTest.TestId },
                    new TestRecord { PatientId = karim.PatientId, TestId = ecgTest.TestId },
                    new TestRecord { PatientId = karim.PatientId, TestId = bloodTest.TestId }                
                );
            }
            context.SaveChanges();


        }  
    }
}
