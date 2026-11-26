using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly ServiceRequestDAL _dal;

        public ServiceRequestController(ServiceRequestDAL dal)
        {
            _dal = dal;
        }

        // GET: ServiceRequest
        public IActionResult Index()
        {
            return View(_dal.GetAll());
        }

        // GET: ServiceRequest/Create
        public IActionResult Create()
        {
            return View(new ServiceRequest());
        }

        // POST: ServiceRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                _dal.Insert(request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        // GET: ServiceRequest/UpdateStatus/1
        public IActionResult UpdateStatus(int id)
        {
            ServiceRequest? item = _dal.GetById(id);
            if (item == null)
            {
                return NotFound();
            }

            ViewBag.RequestId = item.RequestId;
            ViewBag.StudentName = item.StudentName;
            ViewBag.ServiceType = item.ServiceType;
            ViewBag.CurrentStatus = item.Status;
            return View();
        }

        // POST: ServiceRequest/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return RedirectToAction(nameof(Index));
            }

            _dal.UpdateStatus(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}
