using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    //El test de integración para el endpoint GetRooms se ha agregado para verificar que la API responde correctamente con un estado HTTP 200 OK.
    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        
        var response = await client.GetAsync("/api/rooms");

        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}