using APBD___04_Controllers_based_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD___04_Controllers_based_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationsController : Controller
{
    //TODO
    // Metoda Endpoint Opis
    // GET /api/reservations Zwraca wszystkie rezerwacje. DONE
    // GET /api/reservations/{id} Zwraca jedną rezerwację. DONE
    // GET /api/reservations?date=2026-05-10&status=confirmed&roomId=2 Zwraca rezerwacje przefiltrowane po query stringu. DONE
    // POST /api/reservations Tworzy nową rezerwację.
    // PUT /api/reservations/{id} Aktualizuje istniejącą rezerwację. DONE
    // DELETE /api/reservations/{id} Usuwa rezerwację. DONE
    // Najważniejsze. W zadaniu muszą pojawić się różne sposoby przekazywania danych: id i buildingCode z trasy, filtry z query stringa oraz dane obiektów z body żądania w formacie JSON.

    /*
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Database.Reservations);
    }
    */

    [Route("{id:int}")]
    [HttpGet]
    public IActionResult GetById(int id)
    {
        var reservation = Database.Reservations.FirstOrDefault(x => x.Id == id);
        
        if (reservation == null) return NotFound();
        
        return Ok(reservation);
    }

    [HttpGet]
    public IActionResult GetByReservationByFilter([FromQuery] DateTime? date, string? status, int? roomId)
    {
        
        if(date == null || status == null || roomId == null)
        {
            return Ok(Database.Reservations);
        }
            
        Reservation.Status parsedStatus;
        try
        {
            parsedStatus = Reservation.CreateStatus(status);
        }
        catch (ArgumentException e)
        {
            return  BadRequest("Invalid status value");
        }
        
        var rooms = Database.Reservations.FindAll(x => x.Date == date && x.ReservationStatus == parsedStatus && x.RoomId == roomId);
        
        if(rooms.Count == 0) return NotFound();

        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        if(reservation.StartTime > reservation.EndTime) return BadRequest("Start time must be before end time");
        
        if(Reservation.IsTimeColiding(reservation.RoomId,reservation.StartTime,reservation.EndTime)) return Conflict("Starting time colidates with another reservation in specified room");
    
        if(!Database.Rooms.Any(x=>x.Id == reservation.RoomId)) return NotFound("Room with that Id does not exists");
        
        if(Database.Rooms.Any(room => room.Id == reservation.RoomId && !room.IsActive )) return Conflict("Room is inactive");
        
        Database.Reservations.Add(reservation);
        
        return CreatedAtAction("GetById", new { id = reservation.Id }, reservation);
    }

    [HttpPut]
    public IActionResult Put([FromBody] Reservation reservation)
    {
        if(reservation.StartTime < reservation.EndTime) return BadRequest("Start time must be before end time");
        
        var reservationDb = Database.Reservations.FirstOrDefault(x => x.Id == reservation.Id);

        if (reservationDb == null)
        {
            return NotFound();
        }
        
        if(Reservation.IsTimeColiding(reservation.RoomId,reservation.StartTime,reservation.EndTime)) return Conflict("Starting time colidates with another reservation in specified room");
    
        if(!Database.Rooms.Any(x=>x.Id == reservation.RoomId)) return NotFound("Room with that Id does not exists");
        
        if(Database.Rooms.Any(room => room.Id == reservation.RoomId && !room.IsActive )) return Conflict("Room is inactive");
        
        reservationDb.OverrideReservation(reservation);
        
        return Ok();
        
    }
    
    

    [HttpDelete]
    [Route("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = Database.Reservations.FirstOrDefault(x => x.Id == id);
        
        if (reservation == null) return NotFound();
        
        Database.Reservations.Remove(reservation);
        
        return NoContent();
    }
    
    
}
