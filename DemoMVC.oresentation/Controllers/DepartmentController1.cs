using DemoMVC.BusinessLogic.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Presentation.Controllers
{
    public class DepartmentController1 : Controller
    {
        private readonly IDepartmentServices _departmentServices;
        public DepartmentController1(IDepartmentServices departmentServices)
        {
            _departmentServices = departmentServices;
        }
        public IActionResult Index()
        {
            var departments = _departmentServices.GetAllDepatments();
            return View();
        }
    }
}
