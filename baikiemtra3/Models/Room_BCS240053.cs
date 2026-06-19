using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Room_BCS240053
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên phòng không được để trống")]
    public string Name { get; set; } = "";

    [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
    public decimal Price { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Diện tích phải lớn hơn 0")]
    public double Area { get; set; }

    public bool IsAvailable { get; set; }

    public string? Description { get; set; }

    [Required(ErrorMessage = "Phải chọn loại phòng")]
    public int RoomTypeId { get; set; }

    // Navigation properties - phải nullable
    public RoomType_BCS240053? RoomType { get; set; }
    public ICollection<RoomImage_BCS240053>? RoomImages { get; set; }

    // Tính giá/m² - không tạo cột DB
    [NotMapped]
    public decimal PricePerSqm => Area > 0 ? Price / (decimal)Area : 0;
}