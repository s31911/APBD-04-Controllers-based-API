using System.ComponentModel.DataAnnotations;

namespace APBD___04_Controllers_based_API.Models;

public class Room
{
    [Required]
    public int Id { get; set; }
    
    [MaxLength(50)]
    [Required]
    public string Name { get; set; }
 
    [Required]
    [Range(1, int.MaxValue)]
    public int BuildingCode { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Floor { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    
    [Required]
    public bool HasProjector { get; set; }
    
    [Required]
    public bool IsActive { get; set; }
    
    public void OverrideByRoom(Room room)
    {
        Id = room.Id;
        Name = room.Name;
        BuildingCode = room.BuildingCode;
        Floor = room.Floor;
        Capacity = room.Capacity;
        HasProjector = room.HasProjector;
        IsActive = room.IsActive;
    }
}