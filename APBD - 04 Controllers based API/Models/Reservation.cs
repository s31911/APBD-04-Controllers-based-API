using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace APBD___04_Controllers_based_API.Models;

public class Reservation
{
    [Required]
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(50)] 
    public string OrganizerName { get; set; }

    [Required]
    [MaxLength(50)]
    public string Topic { get; set; }
    [Required]
    public DateTime Date { get; set; }
    [Required]
    public DateTime StartTime { get; set; }
    [Required]
    public DateTime EndTime { get; set; }
    [Required]
    public Status ReservationStatus {get; set;}
    
    
    // Will this work?
    public enum Status
    {
        Planned = 1,
        Confirmed = 2,
        Completed = 3 
    }

    public static Status CreateStatus(string status)
    {

        if (Enum.TryParse<Status>(status, true, out var result))
        {
            return result;
        }

        throw new ArgumentException("Invalid status value");
    }

    public static bool IsTimeColiding(int roomId, DateTime stTime,DateTime edTime)
    {
        return Database.Reservations.Any(x =>
            x.RoomId == roomId &&
            x.StartTime < edTime &&
            x.EndTime > stTime
        );
    }

    public void OverrideReservation(Reservation reservation)
    {
        Id = reservation.Id;
        RoomId = reservation.RoomId;
        OrganizerName = reservation.OrganizerName;
        Topic = reservation.Topic;
        Date = reservation.Date;
        StartTime = reservation.StartTime;
        EndTime = reservation.EndTime;
        ReservationStatus = reservation.ReservationStatus;
    }
}