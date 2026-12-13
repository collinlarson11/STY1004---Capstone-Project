using IoTPlatform.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.Web.Controllers
{
    public class IntersectionLocationsController : Controller
    {
        public IActionResult Index()
        {
            return View(GetSampleLocations());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new IntersectionLocationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IntersectionLocationViewModel location)
        {
            if (!ModelState.IsValid)
            {
                return View(location);
            }

            ViewData["StatusMessage"] =
                "The form passed validation. Saving will be available when the API is connected.";

            return View(location);
        }

        [HttpGet]
        public IActionResult Details(string locationSerial)
        {
            var location = GetSampleLocations()
                .Find(item => item.LocationSerial == locationSerial);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        private static List<IntersectionLocationViewModel> GetSampleLocations()
        {
            return new List<IntersectionLocationViewModel>
    {
        new IntersectionLocationViewModel
        {
            LocationSerial = "INT-001",
            Name = "Sample Intersection",
            Latitude = 0,
            Longitude = 0
        }
    };
        }
    }
}
