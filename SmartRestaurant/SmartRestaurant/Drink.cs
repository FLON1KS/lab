using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public class Drink : MenuItem
    {
        public int VolumeMl { get; }
        public bool IsAlcoholic { get; }

        public Drink(string name, decimal price, int volume, bool alcoholic)
            : base(name, price)
        {
            VolumeMl = volume;
            IsAlcoholic = alcoholic;
        }

        public override string GetInfo()
        {
            return $"{Name} ({VolumeMl} мл, {(IsAlcoholic ? "алкогольний" : "без алкоголю")}) - {Price} грн";
        }
    }
}