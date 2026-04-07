using FluentValidation;
using AparmentProject.Models;

namespace AparmentProject.Validation
{
    public class ResidentValidator : AbstractValidator<Resident>
    {
        public ResidentValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Bina sakini ad soyad boş geçilemez!!!");

            // Yeni Eklenen Blok Doğrulaması
            RuleFor(x => x.Block)
                .NotEmpty().WithMessage("Blok bilgisi (Örn: A Blok) boş geçilemez!!!");

            // Yeni Eklenen Kat Doğrulaması
            RuleFor(x => x.Floor)
                .NotNull().WithMessage("Bulunduğu kat bilgisi boş geçilemez!!!");

            RuleFor(x => x.ApartmentNumber)
                .NotEmpty().WithMessage("Daire numarası boş geçilemez!!!")
                .GreaterThan(0).WithMessage("Geçerli bir daire numarası giriniz!!!");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Telefon numarası boş geçilemez!!!")
                .Length(10).WithMessage("Telefon numarası başında 0 olmadan 10 hane olmalıdır!!!");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş geçilemez!!!")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz!!!");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama alanı zorunludur boş geçilemez!!!");
        }
    }
}