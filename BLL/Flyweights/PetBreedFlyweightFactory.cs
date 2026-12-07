using System.Collections.Concurrent;
using Zhereb2.Models.Enums;

namespace BLL.Flyweights
{
    public class PetBreedFlyweightFactory : IPetBreedFlyweightFactory
    {
        private readonly ConcurrentDictionary<(Species Species, string NormalizedBreed), PetBreedFlyweight> _cache = new();

        public int CachedCount => _cache.Count;

        public PetBreedFlyweight GetFlyweight(Species species, string? breed)
        {
            var displayBreed = string.IsNullOrWhiteSpace(breed) ? "Unknown" : breed.Trim();
            var normalizedBreed = displayBreed.ToLowerInvariant();

            return _cache.GetOrAdd(
                (species, normalizedBreed),
                _ => CreateDefault(species, displayBreed));
        }

        private static PetBreedFlyweight CreateDefault(Species species, string breed) => species switch
        {
            Species.Dog => new(species, breed, 12, "Annual core vaccination and parasite prevention"),
            Species.Cat => new(species, breed, 12, "Annual core vaccination and dental check"),
            Species.Rabbit => new(species, breed, 6, "Semiannual vaccination and teeth/digestive check"),
            Species.Hamster => new(species, breed, 12, "Regular weight and respiratory check"),
            Species.Parrot => new(species, breed, 12, "Annual avian checkup and beak/feather inspection"),
            Species.Turtle => new(species, breed, 12, "Shell, hydration, and UV-lighting assessment"),
            Species.Fish => new(species, breed, 12, "Water quality and fin/gill health review"),
            _ => new(species, breed, 12, "Standard species-specific checkup")
        };
    }
}
