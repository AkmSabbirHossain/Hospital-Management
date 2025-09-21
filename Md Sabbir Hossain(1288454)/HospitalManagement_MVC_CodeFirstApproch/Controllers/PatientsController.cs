using HospitalManagement_MVC_CodeFirstApproch.Models;
using HospitalManagement_MVC_CodeFirstApproch.Models.ViewModels;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;


namespace HospitalManagement_MVC_CodeFirstApproch.Controllers
{
    public class PatientsController : Controller
    {
        private readonly PatientTestDbContext db = new PatientTestDbContext();

        [Authorize]
        public ActionResult Index(string searchString, int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);

            var patients = db.Patients.Include(c => c.TestRecords.Select(b => b.Test))
                                      .OrderByDescending(x => x.PatientId)
                                      .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                patients = patients.Where(p => p.PatientName.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            return View(patients.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult AddNewTest(int? id)
        {
            ViewBag.tests = new SelectList(db.Tests.ToList(), "TestId", "TestName", (id != null) ? id.ToString() : "");
            return PartialView("_addNewTest");
        }
        public ActionResult Create()
        {

            return View();
        }
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PatientVM patientVM, int[] testId)
        {
   
            testId = testId ?? new int[] { };

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                return Json(new { redirectToUrl = Url.Action("Index", "Patients") });
            }

            Patient patient = new Patient
            {
                PatientName = patientVM.PatientName,
                AdmissionDate = patientVM.AdmissionDate,
                Age = patientVM.Age,
                IsCritical = patientVM.IsCritical
            };

   
            if (patientVM.PictureFile != null && patientVM.PictureFile.ContentLength > 0)
            {
                var fileName = Path.GetFileName(patientVM.PictureFile.FileName);
           
                var imagesDir = Server.MapPath("~/Images/");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }
                var fullPath = Path.Combine(imagesDir, fileName);
                patientVM.PictureFile.SaveAs(fullPath);
                patient.Picture = "/Images/" + fileName;
            }
            db.Patients.Add(patient);
            db.SaveChanges();      
            foreach (var tId in testId)
            {
                var tr = new TestRecord
                {
                    PatientId = patient.PatientId,
                    TestId = tId
                };
                db.TestRecords.Add(tr);
            }
            db.SaveChanges();
            return Json(new { redirectToUrl = Url.Action("Index", "Patients") });
        }
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var patient = db.Patients.Include("TestRecords").FirstOrDefault(p => p.PatientId == id);
            if (patient == null)
                return HttpNotFound();
            var patientVM = new PatientVM
            {
                PatientId = patient.PatientId,
                PatientName = patient.PatientName,
                AdmissionDate = patient.AdmissionDate,
                Age = patient.Age,
                IsCritical = patient.IsCritical,
                TestList = patient.TestRecords.Select(tr => tr.TestId).ToList()
            };
            ViewBag.Tests = new SelectList(db.Tests, "TestId", "TestName");
            return View(patientVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PatientVM patientVM, int[] testId)
        {
            testId = testId ?? new int[] { };

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage)
                                .ToList();
                return Json(new { success = false, errors = errors });
            }

            var patient = db.Patients.Include("TestRecords").FirstOrDefault(p => p.PatientId == patientVM.PatientId);
            if (patient == null)
                return HttpNotFound();

            patient.PatientName = patientVM.PatientName;
            patient.AdmissionDate = patientVM.AdmissionDate;
            patient.Age = patientVM.Age;
            patient.IsCritical = patientVM.IsCritical;

            if (patientVM.PictureFile != null && patientVM.PictureFile.ContentLength > 0)
            {
                var fileName = Path.GetFileName(patientVM.PictureFile.FileName);
                var imagesDir = Server.MapPath("~/Images/");
                if (!Directory.Exists(imagesDir))
                Directory.CreateDirectory(imagesDir);
                var fullPath = Path.Combine(imagesDir, fileName);
                patientVM.PictureFile.SaveAs(fullPath);
                patient.Picture = "/Images/" + fileName;
            }
            var oldRecords = patient.TestRecords.ToList();
            foreach (var or in oldRecords)
             db.TestRecords.Remove(or);
            foreach (var tId in testId)
            {
                db.TestRecords.Add(new TestRecord
                {
                    PatientId = patient.PatientId,
                    TestId = tId
                });
            }
            db.SaveChanges();
            return Json(new { success = true, redirectUrl = Url.Action("Index", "Patients") });
        }
        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                var ptnt = db.Patients.FirstOrDefault(x => x.PatientId == id);
                var recordInfo = db.TestRecords.FirstOrDefault(x => x.PatientId == id);

                db.TestRecords.Remove(recordInfo);
                db.Patients.Remove(ptnt);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Index");
        }


    }
}









