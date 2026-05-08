using System;

namespace OopBasics
{
    public class Temperature
    {
        private double _celsius;

        public double Celsius
        {
            get { return _celsius; }
            set
            {
                if (value < -273.15)
                {
                    _celsius = -273.15;
                }
                else
                {
                    _celsius = value;
                }
            }
        }

        public double Fahrenheit => Celsius * 9 / 5 + 32;
        public double Kelvin => Celsius + 273.15;

        public Temperature()
        {
            Celsius = 20;
        }

        public Temperature(double celsius)
        {
            Celsius = celsius;
        }

        public static Temperature FromFahrenheit(double f)
        {
            return new Temperature((f - 32) * 5 / 9);
        }

        public static Temperature FromKelvin(double k)
        {
            return new Temperature(k - 273.15);
        }

        public bool IsFreezing() => Celsius <= 0;
        public bool IsBoiling() => Celsius >= 100;

        public string GetState()
        {
            if (Celsius <= 0) return "Лiд";
            if (Celsius >= 100) return "Пара";
            return "Вода";
        }

        public override string ToString()
        {
            return $"{Celsius:F1}°C | {Fahrenheit:F1}°F | {Kelvin:F1}K | {GetState()}";
        }
    }
}