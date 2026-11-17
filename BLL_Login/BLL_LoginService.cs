using DAL_Login;
using Microsoft.Identity.Client;

namespace BLL_Login
{
    public class BLL_LoginService
    {
        LibraryDBcontext _db;
        public BLL_LoginService()
        {
            _db = new LibraryDBcontext();
        }
        public List<Login> GetAll()
        {
            return _db.logins.ToList();
        }
        public OperationResult Add(string userName, string password, bool _log, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                return OperationResult.Failure("نام کاربری و رمز عبور نمی‌توانند خالی باشند.");
            }
            string _userName = userName.Trim();
            string _Password = password.Trim();
            string _phoneNumber = phoneNumber.Trim();

            if (_Password.Length < 6)
            {
                return OperationResult.Failure("رمز عبور باید حداقل 6 کاراکتر باشد.");
            }
            if (_phoneNumber.Length > 15)
            {
                return OperationResult.Failure("شماره تلفن باید کم تر از 15 رقم باشد");
            }

            bool userExists = _db.logins.Any(u => u.userName == _userName);
            bool phoneExists = _db.logins.Any(u => u.phoneNumber == _phoneNumber);

            if (userExists)
            {
                return OperationResult.Failure("این نام کاربری از قبل وجود دارد.");
            }
            if (phoneExists) { return OperationResult.Failure("این شماره تلفن از قبل وجود دارد"); }

            var login = new Login()
            {
                userName = _userName,
                password = _Password,
                phoneNumber = _phoneNumber,
                log = _log


            };

            _db.logins.Add(login);
            _db.SaveChanges();

            return OperationResult.Success("کاربر با موفقیت اضافه شد.");
        }
        public OperationResult<Login> GetUser(string userName, string password, string phoneNumber,bool _log)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                return OperationResult<Login>.Failure("نام کاربری و رمز عبور را وارد کنید.");
            }

            string _userName = userName.Trim();
            string _Password = password.Trim();
            string _phoneNumber = phoneNumber.Trim();

            var user = _db.logins.FirstOrDefault(u => u.userName == _userName && u.password == _Password && u.phoneNumber == _phoneNumber);

            if (user == null)
            {
                return OperationResult<Login>.Failure("کاربری با این مشخصات یافت نشد.");
            }

            var login = new Login()
            {
                userName = _userName,
                password = _Password,
                phoneNumber = _phoneNumber,
                log = _log


            };

            _db.logins.Add(login);
            _db.SaveChanges();
            return OperationResult<Login>.Success(user, "کاربر با موفقیت یافت شد.");

        }



    }
}
