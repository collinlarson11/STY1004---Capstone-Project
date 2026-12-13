using IoTPlatform.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.Web.Controllers
{
    public class IntersectionDevicesController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View(new IntersectionDeviceViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IntersectionDeviceViewModel device)
        {
            if (!ModelState.IsValid)
            {
                return View(device);
            }

            ViewData["StatusMessage"] =
                "The form passed validation. Saving will be available when the API is connected.";

            return View(device);
        }

        public IActionResult Index()
        {
            return View(GetSampleDevices());
        }

        [HttpGet]
        public IActionResult Details(string deviceSerial)
        {
            var device = GetSampleDevices()
                .Find(item => item.DeviceSerial == deviceSerial);

            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }

        private static List<IntersectionDeviceViewModel> GetSampleDevices()
        {
            return new List<IntersectionDeviceViewModel>
            {
                new IntersectionDeviceViewModel
                {
                    DeviceSerial = "CAM-001",
                    LocationSerial = "INT-001",
                    Name = "Sample Camera",
                    FacingDirection = "North",
                    FirmwareVersion = "1.0",
                    Status = "Commissioned"
                }
            };
        }
    }
}
