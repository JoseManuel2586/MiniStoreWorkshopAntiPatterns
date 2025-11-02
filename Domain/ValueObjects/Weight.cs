using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Domain.ValueObjects
{
    public readonly record struct Weight
    {
        public decimal Kg { get; }

        private Weight(decimal kg)
        {
            if (kg < 0) throw new ArgumentOutOfRangeException(nameof(kg), "El peso no puede ser negativo.");
            Kg = kg;
        }

        public static Weight FromKg(decimal kg) => new(kg);
        public static Weight FromGrams(decimal grams) => new(grams / 1000m);

        
        public static Weight operator +(Weight a, Weight b) => FromKg(a.Kg + b.Kg);
        public static Weight operator *(Weight a, int qty) => FromKg(a.Kg * qty);
        public static Weight operator *(int qty, Weight a) => a * qty;

        public override string ToString() => $"{Kg}kg";
    }
}
