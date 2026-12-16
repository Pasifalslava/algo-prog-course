const double FreezingPointF = 32.0;
const double KelvinOffset = 273.15;

double celsius = 23.5;
double fahrenheit = celsius * 9.0 / 5.0 + FreezingPointF;
double kelvin = celsius + KelvinOffset;

Console.WriteLine($"{celsius}°C = {fahrenheit}°F = {kelvin}K");
