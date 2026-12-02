using FluentValidation;
using Zhereb2.Models;

namespace Zhereb2.Validators
{
    public class PetValidator : AbstractValidator<List<Pet>>
    {
        public PetValidator() 
        {
            RuleFor(x => x)
                .Must(HaveUniqueMicrochips)
                .WithMessage("Microchips numbers must be unique");
        }

        bool HaveUniqueMicrochips(List<Pet> list)
        {
            if (list == null) return true;
            return !list.GroupBy(x => x.MicrochipNumber).Any(y => y.Count() > 1);
        }
    }
}
