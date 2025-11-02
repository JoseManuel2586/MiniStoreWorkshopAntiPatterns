using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Infrastructure.Promotions
{

    public class StandardPromo : IPromoPolicy { public string Code => "standard"; public decimal Apply(decimal s) => s; }
    public class BlackFridayPromo : IPromoPolicy { public string Code => "bf"; public decimal Apply(decimal s) => s * 0.70m; }
    public class VipPromo : IPromoPolicy { public string Code => "vip"; public decimal Apply(decimal s) => s * 0.85m; }
    public class EmployeePromo : IPromoPolicy { public string Code => "employee"; public decimal Apply(decimal s) => s * 0.50m; }

    public static class PromoFactory
    {
        private static readonly IPromoPolicy[] _all = new IPromoPolicy[]
        {
        new StandardPromo(), new BlackFridayPromo(), new VipPromo(), new EmployeePromo()
        };

        public static IPromoPolicy Resolve(string? code)
            => _all.FirstOrDefault(p => p.Code.Equals(code ?? "standard", StringComparison.OrdinalIgnoreCase))
               ?? new StandardPromo();
    }

}
