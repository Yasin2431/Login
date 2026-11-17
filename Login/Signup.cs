using BLL_Login;
using Login;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Notepad;

public partial class Signup : Form
{
    private string phoneNumber;
    private bool password = true;
    private bool aginPassword = true;
    public Signup()
    {
        InitializeComponent();
    }
    private void txt_aginpassword_TextChanged(object sender, EventArgs e)
    {
        lbl_aginpassword.Visible = false;
    }
    private void txt_aginpassword_KeyPress(object sender, KeyPressEventArgs e)
    {
        bool isEnglishLetter =
       (e.KeyChar >= 'A' && e.KeyChar <= 'Z') ||
       (e.KeyChar >= 'a' && e.KeyChar <= 'z');

        bool isNumber = e.KeyChar >= '0' && e.KeyChar <= '9';
        if (!isEnglishLetter && !isNumber && !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void txt_password_KeyPress(object sender, KeyPressEventArgs e)
    {
        bool isEnglishLetter =
       (e.KeyChar >= 'A' && e.KeyChar <= 'Z') ||
       (e.KeyChar >= 'a' && e.KeyChar <= 'z');

        bool isNumber = e.KeyChar >= '0' && e.KeyChar <= '9';

        if (!isEnglishLetter && !isNumber && !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void txt_password_Leave(object sender, EventArgs e)
    {
        string input = txt_password.Text.Trim();

        errorProvider1.SetError(txt_password, "");
        bool count = txt_password.Text.Length >= 8;


        bool hasUpperCase = txt_password.Text.Any(char.IsUpper);


        bool hasLowerCase = txt_password.Text.Any(char.IsLower);


        bool hasDigit = txt_password.Text.Any(char.IsDigit);

        if (!count || !hasUpperCase || !hasLowerCase || !hasDigit)
        {
            errorProvider1.SetError(txt_password, "در رمز عبور خود از حروف بزرگ و کوچیک و عدد استفاده کنید.");
        }

    }

    

    private void txt_aginpassword_Leave(object sender, EventArgs e)
    {
        errorProvider1.SetError(txt_password, "");
        errorProvider1.SetError(txt_aginpassword, "");

        string pass = txt_password.Text.Trim();
        string aginPass = txt_aginpassword.Text.Trim();

        bool isLengthValid = pass.Length >= 8;
        bool hasUpperCase = pass.Any(char.IsUpper);
        bool hasLowerCase = pass.Any(char.IsLower);
        bool hasDigit = pass.Any(char.IsDigit);


        if (!isLengthValid || !hasUpperCase || !hasLowerCase || !hasDigit)
        {
            errorProvider1.SetError(txt_password, "رمز عبور باید حداقل ۸ کاراکتر و شامل حروف بزرگ، کوچک و عدد باشد.");
            password = false;
            txt_password.Focus();
            return;
        }
        else { password = true; }
        if (pass != aginPass)
        {
            errorProvider1.SetError(txt_aginpassword, "تکرار رمز عبور با رمز عبور اصلی مطابقت ندارد.");
            aginPassword = false;
            txt_aginpassword.Focus();

            return;
        }
        else { aginPassword = true; }

    }

    private void show_password_CheckedChanged_1(object sender, EventArgs e)
    {
        txt_password.PasswordChar = show_password.Checked ? '\0' : '*';
        txt_aginpassword.PasswordChar = show_password.Checked ? '\0' : '*';
    }

    private void txt_password_TextChanged(object sender, EventArgs e) { lbl_passwod.Visible = false; }

    private void txt_name_TextChanged(object sender, EventArgs e) { lbl_name.Visible = false; }

    private async void sign_up_Click(object sender, EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(txt_password.Text.Trim())|| string.IsNullOrWhiteSpace(txt_password.Text.Trim())) { password =false;
            aginPassword = false;}
        if (password == false || aginPassword == false)
        {
            errorProvider1.SetError(txt_aginpassword, "تکرار رمز عبور با رمز عبور اصلی مطابقت ندارد.");
            MessageBox.Show("رمز عبور باید حداقل 8 کاراکتر باشد و باید دارای حروف و کوچیک و برزگ انگلیسی باشد و باید تکرار آن با خودش یکی باشد ");

        }
        else
        {
            var authService = new BaleAuthService();
            var randoCode = RandomCode();
            string url = "https://ble.ir/Yasin10bot";

            var bot = MessageBox.Show(
                "برای باز کردن صفحه روی «بله» بزنید.",
                "رفتن به صفحه",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (bot == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
                
            }
            MessageBox.Show($"ربات کتاب‌یار را در بله پیدا کنید و کد {randoCode} را برای آن ارسال کنید.");
           
                var authResult = await authService.UserAuth(randoCode);
            if (authResult.Success)
            {
                MessageBox.Show($"شماره شما تایید شد: {authResult.PhoneNumber}");
                phoneNumber = authResult.PhoneNumber;
            }
            else
            {
                MessageBox.Show("زمان شما به پایان رسید یا عملیات لغو شد.");
            }
            var service = new BLL_LoginService();

            OperationResult result = service.Add(txt_name.Text.Trim(), txt_password.Text.Trim(), true, authResult.PhoneNumber.Trim());


            if (result.IsSuccess)
            {

                MessageBox.Show(result.Message, "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Clear();
                txt_password.Clear();
                var loginform = new LoginForm(txt_name.Text.Trim(), txt_password.Text.Trim(), phoneNumber.Trim());
                loginform.ShowDialog();
            }
            else
            {

                MessageBox.Show(result.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }



    private void Signup_Load(object sender, EventArgs e)
    {

    }

    private void Signup_FormClosing(object sender, FormClosingEventArgs e)
    {
        var loginform = new LoginForm();
        loginform.ShowDialog();

    }
    private string RandomCode()
    {
        int number = RandomNumberGenerator.GetInt32(0, 1_000_000);

        return number.ToString("D6");
    }


}
