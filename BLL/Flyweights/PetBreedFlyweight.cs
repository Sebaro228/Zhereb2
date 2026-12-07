using Zhereb2.Models.Enums;

namespace BLL.Flyweights
{
    public sealed record PetBreedFlyweight(
        Species Species,
        string Breed,
        int RevaccinationMonths,
        string DefaultCareNotes)
    {
        public DateOnly CalculateNextRevaccinationDate(DateOnly vaccinationDate) =>
            vaccinationDate.AddMonths(RevaccinationMonths);
    }
}
