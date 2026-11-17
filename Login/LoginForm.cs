using BLL_Login;
using Notepad;

namespace Login;

public partial class LoginForm : Form
{
    private string name;
    private string passwordUser;
    private string phoneNumberUser;
    private bool password = true;
    private bool phoneNumber = true;

    public LoginForm() { InitializeComponent(); }

    public LoginForm(string _name, string _password, string _phoneNumber)
    {
        InitializeComponent();
        name = _name.Trim();
        passwordUser = _password.Trim();
        phoneNumberUser = _phoneNumber.Trim();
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
            password = false;
            txt_password.Focus();
        }
        else { password = true; }
    }
    private void txt_phoneNumber_Leave(object sender, EventArgs e)


    {
        string input = txt_phoneNumber.Text.Trim();

        errorProvider1.SetError(txt_phoneNumber, "");

        if (input.Length != 11 || !input.StartsWith("0"))
        {
            errorProvider1.SetError(
                txt_phoneNumber,
                "شماره باید دقیقاً ۱۱ رقم باشد و با ۰ شروع شود."
               
            );
            phoneNumber = false;
            txt_phoneNumber.Focus();
            return;
        }
        phoneNumber = true;
        txt_phoneNumber.Text = "98" + input.Substring(1);
    }
    private void LoginForm_Load(object sender, EventArgs e)
    {

    }

    private void login_Click(object sender, EventArgs e)
    {
        if (password==false || phoneNumber==false)
        {
            MessageBox.Show("رمز عبور باید حداقل 8 کاراکتر باشد و باید دارای  حروف کوچک و بزرگ آنگلیسی باشد" +
                "شماره تلفن بیشتر از 11 نمیتواند باشد ");

        }
        else
        {
            var service = new BLL_LoginService();
            OperationResult result = service.GetUser(txt_name.Text.Trim(), txt_password.Text.Trim(),txt_phoneNumber.Text.Trim(),true);


            if (result.IsSuccess)
            {

                MessageBox.Show(result.Message, "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                name = txt_name.Text;
                passwordUser = txt_password.Text;
                phoneNumberUser = txt_phoneNumber.Text;
                var logform = new logForm(name, passwordUser, phoneNumberUser);
                logform.ShowDialog();
                this.Close();
            }
            else
            {

                MessageBox.Show(result.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
    }

    private void sign_up_Click(object sender, EventArgs e)
    {
        var signup = new Signup();
        signup.ShowDialog();
        this.Close();
    }

    private void txt_name_TextChanged(object sender, EventArgs e)
    {
        lbl_name.Visible = false;
    }

    private void txt_password_TextChanged(object sender, EventArgs e)
    {
        lbl_passwod.Visible = false;
    }

    private void show_password_CheckedChanged(object sender, EventArgs e)
    {
        txt_password.PasswordChar = show_password.Checked ? '\0' : '*';
    }

    private void txt_phoneNumber_TextChanged(object sender, EventArgs e)
    {
        lbl_phoneNumber.Visible = false;
    }

    private void txt_phoneNumber_KeyPress(object sender, KeyPressEventArgs e)
    {

        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    
    
}

