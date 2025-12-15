using Best_Practices.ModelBuilders;
using Best_Practices.Models;
using System;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordVehicleFactory : IVehicleFactory
    {
        public Vehicle Create(string model)
        {
            var builder = new CarBuilder();

            switch (model)
            {
                case "Mustang":
                    return builder
                        .SetModel("Mustang")
                        .SetColor("Red")
                        .Build();

                case "Explorer":
                    return builder
                        .SetModel("Explorer")
                        .SetColor("Black")
                        .Build();

                case "Escape":
                    return builder
                        .SetModel("Escape")
                        .SetColor("Red")
                        .Build();

                default:
                    throw new Exception("Vehicle model not supported");
            }
        }
    }
}
