using FluentValidation;
using AparmentProject.Models;


namespace AparmentProject.Validation
{
    public class UserValidator:AbstractValidator<User>
    {
        public UserValidator() {
            RuleFor(x => x.Ad).NotEmpty().WithMessage("Ad alanı boş geçilemez!!!").MaximumLength(100).WithMessage("Ad alanı çok uzun 100 karakteri geçmemeli!!!");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Mail alanı boş geçilemez!!!").EmailAddress().WithMessage("Geçerli bir mail adresi giriniz!!!");
            RuleFor(x => x.Sifre).NotEmpty().WithMessage("Sifre alanı boş geçilemez!!!").MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır!!!");
            RuleFor(x => x.KullanıcıAdi).NotEmpty().WithMessage("Kullanıcı adı boş geilemez!!!");
         
        }
    }
}
