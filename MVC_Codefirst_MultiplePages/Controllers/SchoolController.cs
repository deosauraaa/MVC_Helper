using Microsoft.AspNetCore.Mvc;
using MVC_Codefirst_MultiplePages.DAL;
using MVC_Codefirst_MultiplePages.DAL.Entitys;
using MVC_Codefirst_MultiplePages.Models;

namespace MVC_Codefirst_MultiplePages.Controllers
{
    public class SchoolController : Controller
    {
        private readonly ApplicationDdContext _dbContext;

        public SchoolController(ApplicationDdContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        //public IActionResult Add()
        //{
        //    return View();
        //}

        [HttpPost]
        public IActionResult Add(SchoolViewModel model)
        {
            if (model.Id == 0) 
            {
                var school = new School
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description
                };
                var res = _dbContext.Schools.Add(school);
                var res1 = _dbContext.SaveChanges();

                if (res1 > 0)
                    return Json(new { result = true, message = "School addded successfuly!" });
            }
            else
            {
                var school = _dbContext.Schools.Where(x => x.Id == model.Id).FirstOrDefault();
                school.Name = model.Name;
                school.Description = model.Description;

                _dbContext.Schools.Update(school);
                var result = _dbContext.SaveChanges();

                if (result > 0)
                    return Json(new { result = result, message = "School updated succesfulu!" });
            }
            
            return Json(new {result=false, message = "Modelstate not valid!" });
        }

        public IActionResult GetData()
        {
            var data = _dbContext.Schools.OrderByDescending(x => x.Id).ToList();

            return Json(new { data = data });
        }

        [HttpPost]
        public IActionResult Delete(int Id)
        {
            int result = 0;
            if (Id != 0)
            {
                var school = _dbContext.Schools.Where(x => x.Id == Id).FirstOrDefault();
                if (school != null)
                {
                    _dbContext.Schools.Remove(school);
                    result = _dbContext.SaveChanges();
                }
            }

            if (result != 0)
            {
                return Json(new { result = true, message = "Schol deleted sucessfuly!" });
            }
            else
            {
                return Json(new { result = false, message = "Schol not deleted!" });
            }
        }

        [HttpPost]
        public IActionResult Update(int Id)
        {
            if (Id != null || Id != 0)
            {
                var school = _dbContext.Schools.Where(x => x.Id == Id).FirstOrDefault();
                SchoolViewModel viewModel = new SchoolViewModel { Description = school.Description, Id = school.Id, Name = school.Name };
                if (school != null)
                    return Json(new { result = true, data = viewModel });
                else
                    return Json(new { result = false, message = "Something went wrong!" });
            }
            return Json(new { result = false, mesage = "This school not found in lis!" });
        }
    }
}
