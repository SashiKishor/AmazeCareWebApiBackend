using AmazeCareWebApi.Dtos.PrescriptionDtos;
using FluentValidation;

namespace AmazeCareWebApi.Validations.PerscriptionValidation
{
    public class PerscriptionUpdateDtoValidation:AbstractValidator<PrescriptionCreateDto>
    {
        public PerscriptionUpdateDtoValidation()
        {
            RuleFor(a => a.RecordId)
                .NotEmpty()
                .WithMessage("Medical Record Id is required");
        }
    }
}
