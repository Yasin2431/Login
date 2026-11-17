namespace Login
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txt_name = new TextBox();
            txt_password = new TextBox();
            login = new Button();
            show_password = new CheckBox();
            sign_up = new Button();
            lbl_passwod = new Label();
            lbl_name = new Label();
            lbl_phoneNumber = new Label();
            txt_phoneNumber = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txt_name
            // 
            txt_name.Location = new Point(72, 29);
            txt_name.Margin = new Padding(3, 4, 3, 4);
            txt_name.Multiline = true;
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(167, 45);
            txt_name.TabIndex = 0;
            txt_name.TextChanged += txt_name_TextChanged;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(72, 82);
            txt_password.Margin = new Padding(3, 4, 3, 4);
            txt_password.Multiline = true;
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(167, 45);
            txt_password.TabIndex = 1;
            txt_password.TextChanged += txt_password_TextChanged;
            txt_password.KeyPress += txt_password_KeyPress;
            txt_password.Leave += txt_password_Leave;
            // 
            // login
            // 
            login.Location = new Point(72, 220);
            login.Margin = new Padding(3, 4, 3, 4);
            login.Name = "login";
            login.Size = new Size(167, 36);
            login.TabIndex = 2;
            login.Text = "Login";
            login.UseVisualStyleBackColor = true;
            login.Click += login_Click;
            // 
            // show_password
            // 
            show_password.AutoSize = true;
            show_password.Location = new Point(72, 135);
            show_password.Margin = new Padding(3, 4, 3, 4);
            show_password.Name = "show_password";
            show_password.Size = new Size(132, 24);
            show_password.TabIndex = 3;
            show_password.Text = "show password";
            show_password.UseVisualStyleBackColor = true;
            show_password.CheckedChanged += show_password_CheckedChanged;
            // 
            // sign_up
            // 
            sign_up.Location = new Point(72, 265);
            sign_up.Margin = new Padding(3, 4, 3, 4);
            sign_up.Name = "sign_up";
            sign_up.Size = new Size(167, 36);
            sign_up.TabIndex = 4;
            sign_up.Text = "Sign up";
            sign_up.UseVisualStyleBackColor = true;
            sign_up.Click += sign_up_Click;
            // 
            // lbl_passwod
            // 
            lbl_passwod.AutoSize = true;
            lbl_passwod.BackColor = Color.White;
            lbl_passwod.Enabled = false;
            lbl_passwod.Location = new Point(85, 86);
            lbl_passwod.Name = "lbl_passwod";
            lbl_passwod.Size = new Size(72, 20);
            lbl_passwod.TabIndex = 5;
            lbl_passwod.Text = "password";
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.BackColor = Color.White;
            lbl_name.Enabled = false;
            lbl_name.Location = new Point(85, 32);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(49, 20);
            lbl_name.TabIndex = 6;
            lbl_name.Text = "Name";
            // 
            // lbl_phoneNumber
            // 
            lbl_phoneNumber.AutoSize = true;
            lbl_phoneNumber.BackColor = Color.White;
            lbl_phoneNumber.Enabled = false;
            lbl_phoneNumber.Location = new Point(85, 171);
            lbl_phoneNumber.Name = "lbl_phoneNumber";
            lbl_phoneNumber.Size = new Size(104, 20);
            lbl_phoneNumber.TabIndex = 8;
            lbl_phoneNumber.Text = "PhoneNumber";
            // 
            // txt_phoneNumber
            // 
            txt_phoneNumber.Location = new Point(72, 167);
            txt_phoneNumber.Margin = new Padding(3, 4, 3, 4);
            txt_phoneNumber.Multiline = true;
            txt_phoneNumber.Name = "txt_phoneNumber";
            txt_phoneNumber.Size = new Size(167, 45);
            txt_phoneNumber.TabIndex = 7;
            txt_phoneNumber.TextChanged += txt_phoneNumber_TextChanged;
            txt_phoneNumber.KeyPress += txt_phoneNumber_KeyPress;
            txt_phoneNumber.Leave += txt_phoneNumber_Leave;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(305, 316);
            Controls.Add(lbl_phoneNumber);
            Controls.Add(txt_phoneNumber);
            Controls.Add(lbl_name);
            Controls.Add(lbl_passwod);
            Controls.Add(sign_up);
            Controls.Add(show_password);
            Controls.Add(login);
            Controls.Add(txt_password);
            Controls.Add(txt_name);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_name;
        private TextBox txt_password;
        private Button login;
        private CheckBox show_password;
        private Button sign_up;
        private Label lbl_passwod;
        private Label lbl_name;
        private Label lbl_phoneNumber;
        private TextBox txt_phoneNumber;
        private ErrorProvider errorProvider1;
    }
}

