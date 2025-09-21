using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalManagement_MVC_CodeFirstApproch.Models.ViewModels
{
    public class PatientVM
    {
        public PatientVM()
        {
            this.TestList = new List<int>();
        }
        public int PatientId { get; set; }

        [Required, StringLength(50), Display(Name = "Patient Name")]
        public string PatientName { get; set; }

        public int Age { get; set; }


        [Required, Display(Name = "Admission Date"), DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AdmissionDate { get; set; }


        public string Picture { get; set; }
        [Display(Name = "Picture File")]
        public HttpPostedFileBase PictureFile { get; set; }

       
        public bool IsCritical { get; set; }

        public List<int> TestList { get; set; }
    }
}