using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;
using System.Text;
using System.Text.Json;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        
    var factory = new OmniReserveWebApplicationFactory(); 

    var client = factory.CreateClient();

    var response = await client.GetAsync("/api/rooms");

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    }

    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var fakeId = Guid.NewGuid(); // Un ID que es imposible que exista

      
        var response = await client.GetAsync($"/api/rooms/{fakeId}");

        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

 //Las pruebas de integración para el endpoint de creación de habitaciones se han agregado para verificar que la API maneje correctamente las solicitudes con datos inválidos, devolviendo un estado HTTP 400 Bad Request cuando sea necesario.
    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        
        var badRequestPayload = new { RoomNumber = "", Type = 0, PricePerNight = -10 }; 
        var content = new StringContent(
            JsonSerializer.Serialize(badRequestPayload), 
            Encoding.UTF8, 
            "application/json");

        
        var response = await client.PostAsync("/api/rooms", content); 

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    //La prueba de integración para el endpoint de creación de habitaciones se ha agregado para verificar que la API maneje correctamente las solicitudes válidas, devolviendo un estado HTTP 201 Created y proporcionando la ubicación del recurso recién creado.

    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        
        var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();

        var newRoom = new 
        { 
            RoomNumber = "999", 
            Type = 2, 
            PricePerNight = 500m 
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newRoom),
            Encoding.UTF8,
            "application/json"
        );

        
        var response = await client.PostAsync("/api/rooms", content);

        
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        Assert.NotNull(response.Headers.Location);
    }
}