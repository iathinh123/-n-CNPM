using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
namespace QLKS.Validation
{
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _otherPropertyName;

        public DateGreaterThanAttribute(string otherPropertyName)
        {
            _otherPropertyName = otherPropertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Lấy giá trị ngày cần so sánh
            var endDate = value as DateTime?;

            // Lấy property name khác (ví dụ: StartDate)
            PropertyInfo otherProperty = validationContext.ObjectType.GetProperty(_otherPropertyName);

            if (otherProperty == null)
            {
                return new ValidationResult($"Không tìm thấy property: {_otherPropertyName}");
            }

            var startDate = otherProperty.GetValue(validationContext.ObjectInstance) as DateTime?;

            // Nếu một trong hai null -> hợp lệ (ModelBinder sẽ bắt lỗi riêng)
            if (!startDate.HasValue || !endDate.HasValue)
            {
                return ValidationResult.Success;
            }

            // Kiểm tra ngày
            if (endDate <= startDate)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} phải lớn hơn {_otherPropertyName}");
            }

            return ValidationResult.Success;
        }
    }
}