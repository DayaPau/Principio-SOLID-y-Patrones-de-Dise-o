using Best_Practices.Models;
using System;

namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        // Propiedades por defecto
        private string _brand = "Ford";
        private string _model = "Mustang";
        private string _color = "Red";
        private int _year = DateTime.Now.Year;

        // Propiedades futuras (simulación)
        private bool _hasAirConditioning = true;
        private bool _hasABS = true;
        private bool _hasAirbags = true;

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            _year = year;
            return this;
        }

        // Métodos futuros (ejemplo)
        public CarBuilder WithAirConditioning(bool value)
        {
            _hasAirConditioning = value;
            return this;
        }

        public CarBuilder WithABS(bool value)
        {
            _hasABS = value;
            return this;
        }

        public CarBuilder WithAirbags(bool value)
        {
            _hasAirbags = value;
            return this;
        }

        public Car Build()
        {
            return new Car(
                color: _color,
                brand: _brand,
                model: _model,
                year: _year
            );
        }
    }
}
