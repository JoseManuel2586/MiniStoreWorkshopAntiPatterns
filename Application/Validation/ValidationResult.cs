using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStoreWorkshopAntiPatterns.Application.Validation
{
    public record ValidationError(string Field, string Code, string Message);

    public class ValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public List<ValidationError> Errors { get; } = new();

        public static ValidationResult Ok() => new();
        public static ValidationResult Fail(params ValidationError[] errors)
        {
            var r = new ValidationResult();
            r.Errors.AddRange(errors);
            return r;
        }
    }
}
