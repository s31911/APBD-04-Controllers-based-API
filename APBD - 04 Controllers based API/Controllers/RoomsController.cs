using APBD___04_Controllers_based_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD___04_Controllers_based_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : Controller
{
    
    // [HttpGet]
    // public IActionResult Get()
    // {
    //     return Ok(Database.Rooms);
    // }

    [Route("{id:int}")]
    [HttpGet]
    public IActionResult GetById(int id)
    {
        var room = Database.Rooms.FirstOrDefault(room => room.Id == id);

        if (room == null) return NotFound();

        return Ok(room);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Room room)
    {
        Database.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [Route("building/{code}")]
    [HttpGet]
    public IActionResult GetRoomByBuilding([FromRoute] int code)
    {
        var rooms = Database.Rooms.FindAll(room => room.BuildingCode == code);
        
        if(rooms.Count == 0) return NotFound();
        
        return Ok(rooms);
    }

    [HttpGet]
    public IActionResult GetFiltered([FromQuery] int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        if (minCapacity == null && hasProjector == null && activeOnly == null)
        {
            return Ok(Database.Rooms);
        }
        
        var rooms = Database.Rooms.FindAll(room =>
            room.HasProjector == hasProjector &&
            room.Capacity >= minCapacity &&
            (!activeOnly.HasValue || room.IsActive == activeOnly.Value)
        );
        
        if(rooms.Count == 0) return NotFound("No rooms found");
        
        return Ok(rooms);
    }
    


    [Route("{id:int}")]
    [HttpPut]
    public IActionResult Put(int id, [FromBody] Room room)
    {
        var roomDb = Database.Rooms.FirstOrDefault(r => r.Id == id);

        if (roomDb == null)
        {
            return NotFound();
        }
        
        roomDb.OverrideByRoom(room);
        
        return Ok();
    }
    
    [Route("{id:int}")]
    [HttpDelete]
    public IActionResult Delete(int id)
    {
        var room = Database.Rooms.FirstOrDefault(r => r.Id == id);
        
        if(room == null) return NotFound();

        if (Database.Reservations.Any(reservation => reservation.RoomId == id)) return Conflict("Room is related to reservation");
        
        Database.Rooms.Remove(room);

        return NoContent();
    }
    
    //TODO
    // Metoda Endpoint Opis 
    // GET /api/rooms Zwraca wszystkie sale. {DONE} 
    // GET /api/rooms/{id} Zwraca pojedynczą salę po identyfikatorze. {DONE}
    // GET /api/rooms/building/{buildingCode} Zwraca sale z wybranego budynku. Parametr buildingCode ma być pobierany z trasy. {DONE}
    // GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true Zwraca sale przefiltrowane po query stringu.
    // POST /api/rooms Dodaje nową salę.{DONE}
    // PUT /api/rooms/{id} Aktualizuje pełne dane sali. {DONE}
    // DELETE /api/rooms/{id} Usuwa salę.{DONE}
}