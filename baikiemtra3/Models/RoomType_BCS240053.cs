using System.ComponentModel.DataAnnotations;

public class RoomType_BCS240053
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên loại phòng không được để trống")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public ICollection<Room_BCS240053>? Rooms { get; set; }
}