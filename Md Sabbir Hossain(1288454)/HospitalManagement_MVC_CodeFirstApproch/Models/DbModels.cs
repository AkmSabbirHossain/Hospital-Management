 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace HospitalManagement_MVC_CodeFirstApproch.Models
{
    

    public class Patient
    {
        public Patient()
        {
            this.TestRecords = new List<TestRecord>();
        }

        public int PatientId { get; set; }

        [Required, StringLength(50), Display(Name = "Patient Name")]
        public string PatientName { get; set; }

        public int Age { get; set; }


        [Required, Display(Name = "Admission Date"), DataType(DataType.Date),
         DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AdmissionDate { get; set; }

       
       
        public string Picture { get; set; }

        public bool IsCritical { get; set; } 

      
        public virtual ICollection<TestRecord> TestRecords { get; set; }
    }



    public class Test
    {
        public Test()
        {
            this.TestRecords = new List<TestRecord>();
        }

        public int TestId { get; set; }

        [Required, StringLength(50), Display(Name = "Test Name")]
        public string TestName { get; set; }

     
        public virtual ICollection<TestRecord> TestRecords { get; set; }
    }




    public class TestRecord
    {
        public int TestRecordId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        [ForeignKey("Test")]
        public int TestId { get; set; }


        public virtual Patient Patient { get; set; }
        public virtual Test Test { get; set; }
    }




    public class PatientTestDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<TestRecord> TestRecords { get; set; }
    }
      
}