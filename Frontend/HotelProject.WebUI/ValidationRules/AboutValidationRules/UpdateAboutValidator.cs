using FluentValidation;
using HotelProject.WebUI.Dtos.AboutDtos;

namespace HotelProject.WebUI.ValidationRules.AboutValidationRules
{
	public class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
	{
		public UpdateAboutValidator()
		{
			RuleFor(x => x.AboutTitle1).NotEmpty().WithMessage("Başlık 1 boş geçilemez!");
			RuleFor(x => x.AboutTitle2).NotEmpty().WithMessage("Başlık 2 boş geçilemez!");
			RuleFor(x => x.AboutContent).NotEmpty().WithMessage("İçerik boş geçilemez!");

			RuleFor(x => x.AboutTitle1).MinimumLength(2).WithMessage("En az 2 karakter!");
			RuleFor(x => x.AboutTitle2).MinimumLength(2).WithMessage("En az 2 karakter!");
			RuleFor(x => x.AboutContent).MinimumLength(20).WithMessage("En az 20 karakter!");

			RuleFor(x => x.AboutTitle1).MaximumLength(25).WithMessage("En fazla 25 karakter!");
			RuleFor(x => x.AboutTitle2).MaximumLength(25).WithMessage("En fazla 25 karakter!");
			RuleFor(x => x.AboutContent).MaximumLength(250).WithMessage("En fazla 250 karakter!");
		}
	}
}
