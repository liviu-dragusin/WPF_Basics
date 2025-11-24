namespace Wpf_basics
{
     public class MainWindowLogic
     {
        public string ApplyDescription(string description)
        {
            return string.IsNullOrWhiteSpace(description) ? "No Description" : description;
        }

        public double CalculateMass(double length, double density)
        {
            return length * density;
        }
     }
}