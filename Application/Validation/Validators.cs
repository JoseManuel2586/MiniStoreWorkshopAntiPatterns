using MiniStoreWorkshopAntiPatterns.Application.DTOs;
using MiniStoreWorkshopAntiPatterns.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.Validation
{
    public static class Validators
    {
        private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static ValidationResult Validate(RegisterCustomerRequest req)
        {
            var r = new ValidationResult();
            if (string.IsNullOrWhiteSpace(req.Name))
                r.Errors.Add(new("Name", "Required", "El nombre es requerido."));
            if (string.IsNullOrWhiteSpace(req.Email) || !EmailRx.IsMatch(req.Email))
                r.Errors.Add(new("Email", "Invalid", "Email inválido."));
            if (string.IsNullOrWhiteSpace(req.Phone))
                r.Errors.Add(new("Phone", "Required", "El teléfono es requerido."));
            return r;
        }

        public static ValidationResult Validate(CreateOrderRequest req, IProductRepository products, ICustomerRepository customers)
        {
            var r = new ValidationResult();
            if (string.IsNullOrWhiteSpace(req.CustomerId))
                r.Errors.Add(new("CustomerId", "Required", "Id de cliente requerido."));
            else if (customers.GetById(req.CustomerId) is null)
                r.Errors.Add(new("CustomerId", "NotFound", "Cliente no existe."));

            if (string.IsNullOrWhiteSpace(req.Sku))
                r.Errors.Add(new("Sku", "Required", "SKU requerido."));
            else if (products.GetBySku(req.Sku) is null)
                r.Errors.Add(new("Sku", "NotFound", "Producto no existe."));

            if (req.Qty <= 0)
                r.Errors.Add(new("Qty", "Invalid", "Cantidad debe ser > 0."));

            if (string.IsNullOrWhiteSpace(req.PaymentType))
                r.Errors.Add(new("PaymentType", "Required", "Tipo de pago requerido."));

            if (string.IsNullOrWhiteSpace(req.ShippingType))
                r.Errors.Add(new("ShippingType", "Required", "Tipo de envío requerido."));

            return r;
        }
    }
}
