//using BLL.DTOs;
//using IntegrationTests.Tests;
//using System.Net;
//using System.Net.Http.Json;
//using Zhereb2.Models;
//using Zhereb2.Models.Enums;

//namespace IntegrationTests;

//public class ControllerTests : BaseIntegrationTest
//{
//    public ControllerTests(CustomWebApplicationFactory factory) : base(factory)
//    {
//    }

//    [Fact]
//    public async Task AddPetTest()
//    {
//        var dto = new CreatePetDto
//        {
//            Name = "Buddy",
//            MicrochipNumber = "123456789012345",
//            Species = Species.Dog,
//            VaccinStatus = VaccinStatus.UpToDate,
//            Breed = "Labrador",
//            IsStray = false,
//            Age = 3,
//            Emergency = false
//        };
//        var response = await Client.PostAsJsonAsync("/api/Pet/AddPet", dto);
//        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
//        var created = await response.Content.ReadFromJsonAsync<Pet>();
//        Assert.NotNull(created);
//        Assert.Equal(dto.Name, created.Name);
//    }
//    [Fact]
//    public async Task GetAllPetsTest()
//    {
//        var response = await Client.GetAsync("/api/Pet/GetAllPets");
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        var pets = await response.Content.ReadFromJsonAsync<IEnumerable<Pet>>();
//        Assert.NotNull(pets);
//    }
//    [Fact]
//    public async Task GetPetTest()
//    {
//        var dto = new CreatePetDto
//        {
//            Name = "Buddy",
//            MicrochipNumber = "123456789012345",
//            Species = Species.Dog,
//            VaccinStatus = VaccinStatus.UpToDate,
//            Breed = "Labrador",
//            IsStray = false,
//            Age = 3,
//            Emergency = false
//        };
//        var responce = await Client.PostAsJsonAsync("/api/Pet/AddPet", dto);
//        var expected = await responce.Content.ReadFromJsonAsync<Pet>();
//        var result = await Client.GetAsync($"/api/Pet/GetPet/{expected.Id}");
//        var pet = await result.Content.ReadFromJsonAsync<Pet>();
//        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
//        Assert.Equal(pet.Name, expected.Name);
//    }
//    [Fact]
//    public async Task DeletePetTest()
//    {
//        var dto = new CreatePetDto
//        {
//            Name = "Buddy",
//            MicrochipNumber = "123456789012345",
//            Species = Species.Dog,
//            VaccinStatus = VaccinStatus.UpToDate,
//            Breed = "Labrador",
//            IsStray = false,
//            Age = 3,
//            Emergency = false
//        };
//        var responce = await Client.PostAsJsonAsync("/api/Pet/AddPet", dto);
//        var expected = await responce.Content.ReadFromJsonAsync<Pet>();
//        var result = await Client.DeleteAsync($"/api/Pet/DeletePet/{expected.Id}");
//        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
//        var responce2 = await Client.GetAsync($"/api/Pet/GetPet/{expected.Id}");
//        Assert.Equal(HttpStatusCode.NotFound, responce2.StatusCode);
//    }
//    [Fact]
//    public async Task UpdatePetTest()
//    {
//        var dto = new CreatePetDto
//        {
//            Name = "Buddy",
//            MicrochipNumber = "123456789012345",
//            Species = Species.Dog,
//            VaccinStatus = VaccinStatus.UpToDate,
//            Breed = "Labrador",
//            IsStray = false,
//            Age = 3,
//            Emergency = false
//        };
//        var responce = await Client.PostAsJsonAsync("/api/Pet/AddPet", dto);
//        var expected = await responce.Content.ReadFromJsonAsync<Pet>();
//        var updateDto = new UpdatePetDto
//        {
//            Name = "Max",
//            MicrochipNumber = "123456789012345",
//            VaccinStatus = VaccinStatus.UpToDate,
//            IsStray = false,
//            Age = 4,
//            Emergency = false
//        };
//        var result = await Client.PutAsJsonAsync($"/api/Pet/UpdatePet/{expected.Id}", updateDto);
//        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
//        var updatedPet = await result.Content.ReadFromJsonAsync<Pet>();
//        Assert.Equal(updateDto.Name, updatedPet.Name);
//    }

//    [Fact]
//    public async Task GetPet_WithNonExistentId()
//    {
//        var response = await Client.GetAsync("/api/Pet/GetPet/brbrbrbr");
//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }

//    [Fact]
//    public async Task UpdatePet_WithNonExistentId_ReturnsNotFound()
//    {
//        var updateDto = new UpdatePetDto
//        {
//            Name = "Max",
//            MicrochipNumber = "123456789012345",
//            VaccinStatus = VaccinStatus.UpToDate,
//            IsStray = false,
//            Age = 4,
//            Emergency = false
//        };

//        var response = await Client.PutAsJsonAsync("/api/Pet/UpdatePet/brbrbrbr", updateDto);

//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }

//    [Fact]
//    public async Task DeletePet_WithNonExistentId_ReturnsNotFound()
//    {
//        var response = await Client.DeleteAsync("/api/Pet/DeletePet/brbrbrbr");

//        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
//    }
//}
