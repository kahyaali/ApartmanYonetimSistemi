using FluentValidation;
using AparmentProject.Models;

namespace AparmentProject.Validation
{
    public class ExpenseValidator:AbstractValidator<Expense>
    {
        public ExpenseValidator() {
            RuleFor(x => x.ContactName).NotEmpty().WithMessage("Firma adı boş geçilemez!!!");
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Gider tutarı sıfırdan büyük olmalıdır!!!");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Gider açıklaması zorunludur!!!");
        }
    }
}
