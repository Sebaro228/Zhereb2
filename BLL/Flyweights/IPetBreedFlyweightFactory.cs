using Zhereb2.Models.Enums;

namespace BLL.Flyweights
{
    public interface IPetBreedFlyweightFactory
    {
        int CachedCount { get; }
        PetBreedFlyweight GetFlyweight(Species species, string? breed);
    }
}
