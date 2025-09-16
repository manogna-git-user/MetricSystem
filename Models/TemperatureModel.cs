using System;
using System.ComponentModel.DataAnnotations;

namespace MetricSystemNew.Models
{
    public class TemperatureModel
    {
        [Required(ErrorMessage = "Fahrenheit value is required.")]
        [Range(-1000, 1000, ErrorMessage = "Fahrenheit must be between -1000 and 1000.")]
        public double? Fahrenheit { get; set; }


        public double? Celsius { get; set; }

        
        public void ConvertToCelsius()
        {
            if (Fahrenheit.HasValue)
            {
                Celsius = Math.Round((Fahrenheit.Value - 32) * 5.0 / 9.0, 2);
            }
            else
            {
                Celsius = null;
            }
        }
    }
}
