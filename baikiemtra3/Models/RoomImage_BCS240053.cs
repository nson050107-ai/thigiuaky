using System.ComponentModel.DataAnnotations;

public class RoomImage_BCS240053
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Đường dẫn ảnh không được để trống")]
    public string ImageUrl { get; set; } = "";

    public bool IsThumbnail { get; set; }

    public int RoomId { get; set; }

    public Room_BCS240053? Room { get; set; }
}