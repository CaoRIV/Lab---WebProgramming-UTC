using System.ComponentModel.DataAnnotations;//Add DataAAnnotiations by import 
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab1_WebProgramming.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên của bạn.")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Tên phải có độ dài từ 4 đến 100 ký tự.")]
        public string? Name { get; set; }

        [Required(ErrorMessage ="Email này bắt buộc phải được nhập")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}")]
        public string? Email { get; set; }
        [StringLength(100, MinimumLength = 8)]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu của bạn.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt.")]
        public string? Password { get; set; }
        [Required(ErrorMessage ="Vui lòng nhập giới tính của bạn.")]
        public Gender? Gender { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập chuyên ngành của bạn.")]
        public Branch? Branch { get; set; }
        public bool IsRegular { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ của bạn.")]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập ngày sinh nhật của bạn.")]
        [Range(typeof(DateTime), "1/1/1990" , "1/1/2006" )]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Vui lòng thêm tệp hình ảnh của bạn.")]
        public string? AvatarUrl { get; set; }
        [NotMapped]
        public IFormFile? AvatarFile { get; set; }
        [Required(ErrorMessage = "Điểm phải nằm trong khoảng từ 0.0 đến 10.0."), Range(typeof(double), "0.00", "10.00")]
        public double Score { get; set; }
    }
}
