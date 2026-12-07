using FluentValidation;
using HotelProject.WebUI.Dtos.GuestDtos;

namespace HotelProject.WebUI.ValidationRules.GuestValidationRules
{
	public class CreateGuestValidator : AbstractValidator<CreateGuestDto>
	{
		public CreateGuestValidator()
		{
			RuleFor(x => x.GuestName).NotEmpty().WithMessage("İsim boş geçilemez!");
			RuleFor(x => x.GuestSurname).NotEmpty().WithMessage("Soyisim boş geçilemez!");
			RuleFor(x => x.GuestCity).NotEmpty().WithMessage("Şehir boş geçilemez!");

			RuleFor(x => x.GuestName).MinimumLength(2).WithMessage("En az 2 karakter!");
			RuleFor(x => x.GuestSurname).MinimumLength(2).WithMessage("En az 2 karakter!");
			RuleFor(x => x.GuestCity).MinimumLength(2).WithMessage("En az 2 karakter!");

			RuleFor(x => x.GuestName).MaximumLength(25).WithMessage("En fazla 25 karakter!");
			RuleFor(x => x.GuestSurname).MaximumLength(25).WithMessage("En fazla 25 karakter!");
			RuleFor(x => x.GuestCity).MaximumLength(25).WithMessage("En fazla 25 karakter!");

		}
	}
}
