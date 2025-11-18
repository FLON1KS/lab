using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public class Dish : MenuItem
    {
        public DishCategory Category { get; }

        public enum DishCategory
        {
            FirstCourse,
            MainCourse,
            Dessert
        }

        public Dish(string name, decimal price, DishCategory category)
            : base(name, price)
        {
            Category = category;
        }

        public override string GetInfo()
        {
            return $"{Name} ({Category}) - {Price} грн";
        }
    }
}