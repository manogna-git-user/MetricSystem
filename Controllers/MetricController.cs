using Microsoft.AspNetCore.Mvc;
using MetricSystemNew.Models;
using System;

namespace MetricSystemNew.Controllers
{
    public class MetricController : Controller
    {
        [HttpGet]
        public IActionResult Fahrenheit()
        {
            // show an empty form
            return View(new MetricModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Fahrenheit([FromForm] double? Fahrenheit, MetricModel model = null)
        {
            // prefer model.Fahrenheit if model binder set it, otherwise use the simple form param
            double? f = model?.Fahrenheit ?? Fahrenheit;

            var result = new MetricModel
            {
                Fahrenheit = f
            };

            if (f.HasValue)
            {
                result.Celsius = Math.Round((f.Value - 32.0) * 5.0 / 9.0, 2);
            }

            return View(result);
        }
    }
}
