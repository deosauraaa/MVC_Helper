using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MVC_Codefirst_MultiplePages.DAL;
using MVC_Codefirst_MultiplePages.DAL.Entitys;
using MVC_Codefirst_MultiplePages.Models;
using System.Diagnostics;
using System.Numerics;

namespace MVC_Codefirst_MultiplePages.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDdContext _dbConntext;
        public StudentController(ApplicationDdContext dbContext)
        {
            _dbConntext = dbContext;
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult getData()
        {
            var subjects = _dbConntext.UDC.ToList();
            var studentData = _dbConntext.Students
                              .Include(x => x.Subjects)
                              .ThenInclude(x => x.UDC)
                              .Include(x => x.School)
                              .Select(x => new StudentViewModel
                              {
                                  Id = x.Id,
                                  Name = x.Name,
                                  Email = x.Email,
                                  Phone = x.Phone,
                                  SchoolName = x.School.Name,
                              
                                  SubjectsSelected = string.Join(", ",
                                      x.Subjects.Select(s => s.UDC.Value))
                              })
                              .ToList();

            return Json(new {data = studentData});
        }

        [HttpGet]
        public IActionResult Delete(string id)
        {
            if(id != null)
            {
                var student = _dbConntext.Students.Where(x => x.Id.ToString() == id).FirstOrDefault();
                if (student != null)
                {
                    _dbConntext.Students.Remove(student);
                    _dbConntext.SaveChanges();
                }
            }
            return(Redirect("Index"));
        }

        public IActionResult Edit(string id)
        {
            var student = _dbConntext.Students.Where(x => x.Id.ToString() == id).FirstOrDefault();
            var viewModelStudent = new StudentViewModel { Email = student.Email, Id = student.Id, Name = student.Name, IsSubscribed = student.IsSubscribed, Phone = student.Phone,
                Schools = _dbConntext.Schools.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList(),
                SubjectList = _dbConntext.UDC.Where(x => x.Parent.Value.ToUpper() == "SUBJECTS").Select(x => new SelectListItem { Text = x.Value, Value = x.Id.ToString() }).ToList()
            };

            ViewBag.AddUpdate = "Update";
            return (View("Add", viewModelStudent));
        }
        [HttpPost]
        public IActionResult Edit(StudentViewModel model)
        {
            var student = _dbConntext.Students.Where(x => x.Id == model.Id).FirstOrDefault();
            student.Id = model.Id; student.Name = model.Name; student.Email = model.Email; student.IsSubscribed = model.IsSubscribed; student.Phone = model.Phone;
            var update = _dbConntext.Students.Update(student);
            _dbConntext.SaveChanges();
            return Redirect("Index");
        }

            #region Add
            [HttpGet]
        public IActionResult Add()
        {
            var viewModelStudent = new StudentViewModel
            {
               Schools = _dbConntext.Schools.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList(),
               SubjectList = _dbConntext.UDC.Where(x => x.Parent.Value.ToUpper() == "SUBJECTS").Select(x => new SelectListItem { Text = x.Value, Value = x.Id.ToString()}).ToList()
            };
            ViewBag.AddUpdate = "Add";
            return View(viewModelStudent);
        }

        [HttpPost]
        public async Task<IActionResult> Add(StudentViewModel model)
            {
            Student student = new Student
                {
                    Name = model.Name,
                    Phone = model.Phone,
                    Email = model.Email,
                    IsSubscribed = model.IsSubscribed,
                    ScoolId = model.SchoolId
                };

                await _dbConntext.Students.AddAsync(student);
                var Res = await _dbConntext.SaveChangesAsync();
            if (Res > 0)
            {
                foreach (var item in model.Subjects)
                {
                    Subjects subject = new Subjects { StudentId = student.Id, SubjectId = item };
                    _dbConntext.Subjects.Add(subject);
                    _dbConntext.SaveChanges();
                }
            }


            var viewModelStudent = new StudentViewModel
            {
                Schools = _dbConntext.Schools.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList(),
                SubjectList = _dbConntext.UDC.Where(x => x.Parent.Value.ToUpper() == "SUBJECTS").Select(x => new SelectListItem { Text = x.Value, Value = x.Id.ToString() }).ToList()
            };

            ViewBag.AddUpdate = "Add";
            return RedirectToAction("Index");
        }
        #endregion
    }
}
