namespace MetricSystemNew.Models
{
    public class MetricModel
    {
        // nullable so empty form posts don't break binding
        public double? Fahrenheit { get; set; }
        public double? Celsius { get; set; }
    }
}
