using Microsoft.AspNetCore.Mvc;
using MMTrips.Core;
using MMTrips.Model;
using MMTrips.Service;

namespace MMTrips.UI.Controllers
{
    public class TripController : Controller
    {
        private readonly ITripService _tripService;

        public TripController(ITripService tripService)
        {
            _tripService = tripService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var trips = _tripService.GetAll();
            return View(trips);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var trips = _tripService.GetTripById(id);
            return View(trips);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TripViewModel trip)
        {
            _tripService.Create(trip);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trips = _tripService.GetTripById(id);
            return View(trips);
        }

        [HttpPost]
        public IActionResult Edit(TripViewModel trip)
        {
            _tripService.Update(trip);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var trips = _tripService.GetTripById(id);
            return View(trips);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirm(int id)
        {
            _tripService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
