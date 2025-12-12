using System.ComponentModel.DataAnnotations;

namespace Day03.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        [
            Display(Name = "Họ và tên"),
            Required(ErrorMessage = "Họ tên không được để trống"),
            MinLength(6, ErrorMessage = "Họ tên phải có ít nhất 6 ký tự"),
            MaxLength(50, ErrorMessage = "Họ tên không được vượt quá 50 ký tự")
            ]
        public string FullName { get; set; }

        [
            Display(Name = "Địa chỉ Email"),
            Required(ErrorMessage = "Email không được để trống"),
            EmailAddress(ErrorMessage = "Email không đúng định dạng")
            ]
        public string Email { get; set; }

        [
            Display(Name = "Số điện thoại"),
            Required(ErrorMessage = "Số điện thoại không được để trống"),
            RegularExpression(@"^(0|\+84)(3[2-9]|5[6|8|9]|7[0|6-9]|8[1-5]|9[0-4|6-9])[0-9]{7}$", ErrorMessage = "Số điện thoại không đúng định dạng"),
            DataType(DataType.PhoneNumber)
            ]
        public string Phone { get; set; }

        [
            Display(Name = "Địa chỉ thường chú"),
            Required(ErrorMessage = "Địa chỉ không được để trống"),
            StringLength(100, ErrorMessage = "Địa chỉ không được vượt quá 100 ký tự")
            ]
        public string Address { get; set; }

        [
            Display(Name = "Ảnh đại diện"),
            Required(ErrorMessage = "Ảnh đại diện không được để trống"),
            ]
        public string Avatar { get; set; }

        [
            Display(Name = "Ngày sinh"),
            Required(ErrorMessage = "Ngày sinh không được để trống"),
            DataType(DataType.Date)
            ]
        public DateTime Birthday { get; set; }

        [
            Display(Name = "Giới tính"),
            ]
        public string Gender { get; set; }

        [
            Display(Name = "Mật khẩu"),
            Required(ErrorMessage = "Mật khẩu không được để trống"),
            MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự"),
            DataType(DataType.Password),
            RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
            ErrorMessage = "Mật khẩu phải có ít nhất 1 chữ hoa, 1 chữ thường, 1 số và 1 ký tự đặc biệt")
            ]
        public string Password { get; set; }

        [
            Display(Name = "Facebook"),
            ]
        public string Facebook { get; set; }
    }
}
