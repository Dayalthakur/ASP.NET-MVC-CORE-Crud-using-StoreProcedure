using System.Diagnostics;
using ADO_.NET.DAL;
using ADO_.NET.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADO_.NET.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StudentDal _dal;
        public HomeController(ILogger<HomeController> logger, StudentDal dal)
        {
            _dal = dal;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var users = _dal.GetAllUser();
            //var users = _dal.GetbyId();
            return View(users);
        }
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult Edit(int id)
        {
            var data=_dal.GetbyId(id);
            return View(data);
        }
        [HttpPost]
        public ActionResult Edit(Student_Crud stud)
        {
            _dal.EditUser(stud);
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id) {
            var data = _dal.GetbyId(id);
            return View(data);
        }
        public ActionResult DeleteConfirm(int id) {
            _dal.DeleteUser(id);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Create(Student_Crud student)
        {
            _dal.AddUser(student);
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
