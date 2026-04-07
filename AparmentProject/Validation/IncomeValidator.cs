using AparmentProject.Models;
using FluentValidation;

namespace AparmentProject.Validation
{
    public class IncomeValidator: AbstractValidator<Income>
    {
        public IncomeValidator() {
            RuleFor(x => x.Amount)
             .NotEmpty().WithMessage("Lütfen gelir miktarını giriniz.") 
             .NotNull().WithMessage("Lütfen gelir miktarını giriniz.")  
             .GreaterThan(0).WithMessage("Gelir miktarı 0'dan büyük olmalıdır."); 
            RuleFor(x => x.Description).NotEmpty().WithMessage("Lütfen bir açıklama yazınız.");
            RuleFor(x => x.CategoryId)
          .NotEmpty().WithMessage("Lütfen bir kategori seçiniz.")
          .NotNull().WithMessage("Lütfen bir kategori seçiniz.");
        }
    }
}
