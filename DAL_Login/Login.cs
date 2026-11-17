using System;
using System.ComponentModel.DataAnnotations;

namespace DAL_Login;

public class Login
{
    public Login() { }
    public Login(string _userName, string _password, string _phoneNumber, bool _log = true )
    {
        userName = _userName;
        password = _password;
        log = _log;
        phoneNumber= _phoneNumber;  
    }

    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "نام کاربر الزامی است.")]
    [StringLength(50, ErrorMessage = "نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    public string userName { get; set; } = string.Empty;

    [Required(ErrorMessage = "وارد کردن رمز عبور الزامی است.")]
    [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد.")]
    [StringLength(50, ErrorMessage = "رمز عبور نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    public string password { get; set; } = string.Empty;

    public DateTime logTime { get; set; } = DateTime.Now;
    public bool log { get; set; }
    [Required(ErrorMessage = "شماره تلفن الزامی است.")]
    [StringLength(50, ErrorMessage = "شماره تلفن نمیواند بیشتر از 15 رقم باشد.")]
    public string phoneNumber { get; set; } = string.Empty;
}
