using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public abstract class MenuItem : IMenuItem, IOrderItem
    {
        public string Name { get; protected set; }
        public decimal Price { get; protected set; }

        public MenuItem(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public abstract string GetInfo();

        public override string ToString()
        {
            return GetInfo();
        }
    }
}
