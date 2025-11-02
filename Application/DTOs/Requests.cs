using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.DTOs
{
    public record RegisterCustomerRequest(string Name, string Email, string Phone);

    public record CreateOrderRequest(
        string CustomerId,
        string Sku,
        int Qty,
        string? PromoCode,
        string PaymentType,   
        string ShippingType       
    );
}
