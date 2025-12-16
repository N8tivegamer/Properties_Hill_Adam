using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_Hill_Adam
{
    internal class Car
    {
        // Backing field for the Model property
        private string model;

        /// <summary>
        /// Gets or sets the model of the car.
        /// Uses the private 'model' field to store the value.
        /// </summary>
        public string Model 
        { 
            get { return model; }
            set { model = value; } 
        }


        /// <summary>
        /// Gets or sets the make of the car.
        /// This uses an auto-implemented property without a backing field.
        /// </summary>
        public string Make { get; set; }


    }
}
