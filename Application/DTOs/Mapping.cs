using MiniStoreWorkshopAntiPatterns.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.DTOs
{
    public static class Mapping
    {
        public static ProductDto ToDto(this Product p)
            => new(p.Sku, p.Name, p.Price, p.Weight.Kg);

        public static CustomerDto ToDto(this Customer c)
            => new(c.Id, c.Name, c.Email, c.Phone);

        public static OrderLineDto ToDto(this OrderLine l)
            => new(l.Sku, l.Qty, l.UnitPrice);

        public static OrderDto ToDto(this Order o)
            => new(
                o.Id, o.CustomerId, o.Subtotal, o.Shipping, o.Total, o.Paid,
                o.PaymentType, o.ShippingType,
                o.Lines.Select(ToDto).ToList()
            );
    }
}
