using APBD___04_Controllers_based_API.Models;

namespace APBD___04_Controllers_based_API;

public class Database
{
    public static List<Room> Rooms = new List<Room>();
    public static List<Reservation> Reservations = new List<Reservation>();

    public static void SeedDatabase()
    {
        Rooms.AddRange(new List<Room>
        {
            new Room
            {
                Id = 1, Name = "Alpha", BuildingCode = 100, Floor = 1, Capacity = 10, HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 2, Name = "Beta", BuildingCode = 100, Floor = 2, Capacity = 20, HasProjector = false,
                IsActive = true
            },
            new Room
            {
                Id = 3, Name = "Gamma", BuildingCode = 200, Floor = 1, Capacity = 15, HasProjector = true,
                IsActive = true
            },
            new Room
            {
                Id = 4, Name = "Delta", BuildingCode = 200, Floor = 3, Capacity = 30, HasProjector = true,
                IsActive = false
            }
        });

        Reservations.AddRange(new List<Reservation>
        {
            new Reservation
            {
                Id = 1,
                RoomId = 1,
                OrganizerName = "Jan Kowalski",
                Topic = "Sprint Planning",
                Date = DateTime.Today,
                StartTime = DateTime.Today.AddHours(9),
                EndTime = DateTime.Today.AddHours(10),
                ReservationStatus = Reservation.Status.Planned
            },
            new Reservation
            {
                Id = 2,
                RoomId = 2,
                OrganizerName = "Anna Nowak",
                Topic = "Team Meeting",
                Date = DateTime.Today,
                StartTime = DateTime.Today.AddHours(11),
                EndTime = DateTime.Today.AddHours(12),
                ReservationStatus = Reservation.Status.Confirmed
            },
            new Reservation
            {
                Id = 3,
                RoomId = 3,
                OrganizerName = "Piotr Wiśniewski",
                Topic = "Workshop",
                Date = DateTime.Today.AddDays(1),
                StartTime = DateTime.Today.AddDays(1).AddHours(10),
                EndTime = DateTime.Today.AddDays(1).AddHours(13),
                ReservationStatus = Reservation.Status.Planned
            },
            new Reservation
            {
                Id = 4,
                RoomId = 1,
                OrganizerName = "Katarzyna Zielińska",
                Topic = "Retrospective",
                Date = DateTime.Today.AddDays(-1),
                StartTime = DateTime.Today.AddDays(-1).AddHours(14),
                EndTime = DateTime.Today.AddDays(-1).AddHours(15),
                ReservationStatus = Reservation.Status.Completed
            },
            new Reservation
            {
                Id = 5,
                RoomId = 4,
                OrganizerName = "Tomasz Lewandowski",
                Topic = "Management Meeting",
                Date = DateTime.Today.AddDays(2),
                StartTime = DateTime.Today.AddDays(2).AddHours(9),
                EndTime = DateTime.Today.AddDays(2).AddHours(11),
                ReservationStatus = Reservation.Status.Confirmed
            },
            new Reservation
            {
                Id = 6,
                RoomId = 2,
                OrganizerName = "Magdalena Król",
                Topic = "Training",
                Date = DateTime.Today,
                StartTime = DateTime.Today.AddHours(15),
                EndTime = DateTime.Today.AddHours(17),
                ReservationStatus = Reservation.Status.Planned
            }
        });
    }
}