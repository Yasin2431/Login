namespace Notepad
{
    partial class Signup
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lbl_name = new Label();
            lbl_passwod = new Label();
            show_password = new CheckBox();
            txt_password = new TextBox();
            txt_name = new TextBox();
            sign_up = new Button();
            lbl_aginpassword = new Label();
            txt_aginpassword = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.BackColor = Color.White;
            lbl_name.Enabled = false;
            lbl_name.Location = new Point(85, 32);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(46, 20);
            lbl_name.TabIndex = 11;
            lbl_name.Text = "nema";
            // 
            // lbl_passwod
            // 
            lbl_passwod.AutoSize = true;
            lbl_passwod.BackColor = Color.White;
            lbl_passwod.Enabled = false;
            lbl_passwod.Location = new Point(85, 86);
            lbl_passwod.Name = "lbl_passwod";
            lbl_passwod.Size = new Size(72, 20);
            lbl_passwod.TabIndex = 10;
            lbl_passwod.Text = "password";
            // 
            // show_password
            // 
            show_password.AutoSize = true;
            show_password.Location = new Point(72, 188);
            show_password.Margin = new Padding(3, 4, 3, 4);
            show_password.Name = "show_password";
            show_password.Size = new Size(132, 24);
            show_password.TabIndex = 4;
            show_password.Text = "show password";
            show_password.UseVisualStyleBackColor = true;
            show_password.CheckedChanged += show_password_CheckedChanged_1;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(72, 82);
            txt_password.Margin = new Padding(3, 4, 3, 4);
            txt_password.Multiline = true;
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(167, 45);
            txt_password.TabIndex = 2;
            txt_password.TextChanged += txt_password_TextChanged;
            txt_password.KeyPress += txt_password_KeyPress;
            txt_password.Leave += txt_password_Leave;
            // 
            // txt_name
            // 
            txt_name.Location = new Point(72, 29);
            txt_name.Margin = new Padding(3, 4, 3, 4);
            txt_name.Multiline = true;
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(167, 45);
            txt_name.TabIndex = 1;
            txt_name.TextChanged += txt_name_TextChanged;
            // 
            // sign_up
            // 
            sign_up.Location = new Point(72, 220);
            sign_up.Margin = new Padding(3, 4, 3, 4);
            sign_up.Name = "sign_up";
            sign_up.Size = new Size(167, 36);
            sign_up.TabIndex = 3;
            sign_up.Text = "Sign up";
            sign_up.UseVisualStyleBackColor = true;
            sign_up.Click += sign_up_Click;
            // 
            // lbl_aginpassword
            // 
            lbl_aginpassword.AutoSize = true;
            lbl_aginpassword.BackColor = Color.White;
            lbl_aginpassword.Enabled = false;
            lbl_aginpassword.Location = new Point(85, 139);
            lbl_aginpassword.Name = "lbl_aginpassword";
            lbl_aginpassword.Size = new Size(107, 20);
            lbl_aginpassword.TabIndex = 13;
            lbl_aginpassword.Text = "Agin password";
            // 
            // txt_aginpassword
            // 
            txt_aginpassword.Location = new Point(72, 135);
            txt_aginpassword.Margin = new Padding(3, 4, 3, 4);
            txt_aginpassword.Multiline = true;
            txt_aginpassword.Name = "txt_aginpassword";
            txt_aginpassword.PasswordChar = '*';
            txt_aginpassword.Size = new Size(167, 45);
            txt_aginpassword.TabIndex = 12;
            txt_aginpassword.TextChanged += txt_aginpassword_TextChanged;
            txt_aginpassword.KeyPress += txt_aginpassword_KeyPress;
            txt_aginpassword.Leave += txt_aginpassword_Leave;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Signup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(305, 316);
            Controls.Add(lbl_aginpassword);
            Controls.Add(txt_aginpassword);
            Controls.Add(sign_up);
            Controls.Add(lbl_name);
            Controls.Add(lbl_passwod);
            Controls.Add(show_password);
            Controls.Add(txt_password);
            Controls.Add(txt_name);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Signup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Signup";
            FormClosing += Signup_FormClosing;
            Load += Signup_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Label lbl_passwod;
        private System.Windows.Forms.CheckBox show_password;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Button sign_up;
        private Label lbl_aginpassword;
        private TextBox txt_aginpassword;
        private ErrorProvider errorProvider1;
    }
}
