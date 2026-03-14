using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Codefirst_MultiplePages.DAL;
using MVC_Codefirst_MultiplePages.DAL.Entitys;
using MVC_Codefirst_MultiplePages.Models;

namespace MVC_Codefirst_MultiplePages.Controllers
{
    public class UDCController : Controller
    {
        private readonly ApplicationDdContext _dbContext;
        public UDCController(ApplicationDdContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            ViewBag.FormRequest = "Add";
            var ViewModel = new UDCViewModel { Parents = GetList() };
            return View(ViewModel);
        }

        public IActionResult Add(UDCViewModel model)
        {
            UDC udc = new UDC { Value = model.Value, Description = model.Description, ParentId = model.ParentId, IsParent = model.IsParent };
            _dbContext.UDC.Add(udc);
            var Result = _dbContext.SaveChanges();

            if (Result > 0)
                return (Redirect("Index"));
            ViewBag.FormRequest = "Add";
            var ViewModel = new UDCViewModel { Parents = GetList() };
            return View(model);
        }

        [HttpGet]
        public IActionResult Update(int Id)
        {
            if(Id != null || Id != 0)
            {
                var udc = _dbContext.UDC.Where(x => x.Id == Id).FirstOrDefault();
                var ViewModel = new UDCViewModel { Parents = GetList(), Id = udc.Id, Description = udc.Description, IsParent = udc.IsParent, ParentId = udc.ParentId, Value = udc.Value };
                ViewBag.FormRequest = "Update";
                return View("Index", ViewModel);
            }
            else {  return RedirectToAction("Index"); }
        }
        [HttpPost]
        public IActionResult Update(UDCViewModel model)
        {
            var ViewModel = new UDCViewModel { Parents = GetList() };
            if (model != null)
            {
                var udcEntity = _dbContext.UDC.Where(x => x.Id ==  model.Id).FirstOrDefault();
                udcEntity.IsParent = model.IsParent;
                udcEntity.Description = model.Description;
                udcEntity.Value = model.Value;
                udcEntity.ParentId = model.ParentId;
                _dbContext.UDC.Update(udcEntity);
                var Result = _dbContext.SaveChanges();

                ViewBag.FormRequest = "Add";
                return RedirectToAction("Index");
            }
            else { return RedirectToAction("Index"); }
        }

        public IActionResult getData()
        {
            var data = _dbContext.UDC.ToList().Select(x => new UDCViewModel
            {
                Id = x.Id, Description = x.Description, Value = x.Value, Parent = x.ParentId.ToString(), IsParent = x.IsParent
            } ).OrderByDescending(x => x.Id);
            //UDCViewModel ViewData = new UDCViewModel { Id = }
            return Json(new { data = data });
        }

        public IActionResult Delete(int Id)
        {
            var udc = _dbContext.UDC.Where(x => x.Id == Id).FirstOrDefault();
            _dbContext.Remove(udc);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetList()
        {
            return _dbContext.UDC.Where(x => x.IsParent == true).Select(udc => new SelectListItem { Text = udc.Value, Value = udc.Id.ToString() }).ToList();
        }
    }
}
