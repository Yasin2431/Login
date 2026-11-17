namespace Login
{
    partial class logForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            userName = new DataGridViewTextBoxColumn();
            Id = new DataGridViewTextBoxColumn();
            phoneNumber = new DataGridViewTextBoxColumn();
            log = new DataGridViewTextBoxColumn();
            logTime = new DataGridViewTextBoxColumn();
            password = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { userName, Id, phoneNumber, log, logTime, password });
            dataGridView1.Location = new Point(1, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(718, 453);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.Move += logForm_Load;
            dataGridView1.Resize += logForm_Load;
            // 
            // userName
            // 
            userName.DataPropertyName = "userName";
            userName.HeaderText = "username";
            userName.MinimumWidth = 6;
            userName.Name = "userName";
            userName.ReadOnly = true;
            userName.Width = 125;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            Id.Width = 125;
            // 
            // phoneNumber
            // 
            phoneNumber.DataPropertyName = "phoneNumber";
            phoneNumber.HeaderText = "PhoneNumber";
            phoneNumber.MinimumWidth = 6;
            phoneNumber.Name = "phoneNumber";
            phoneNumber.ReadOnly = true;
            phoneNumber.Width = 125;
            // 
            // log
            // 
            log.DataPropertyName = "log";
            log.HeaderText = "IsLoggedIn";
            log.MinimumWidth = 6;
            log.Name = "log";
            log.ReadOnly = true;
            log.Width = 125;
            // 
            // logTime
            // 
            logTime.DataPropertyName = "logTime";
            logTime.HeaderText = "Time";
            logTime.MinimumWidth = 6;
            logTime.Name = "logTime";
            logTime.ReadOnly = true;
            logTime.Width = 180;
            // 
            // password
            // 
            password.DataPropertyName = "password";
            password.HeaderText = "password";
            password.MinimumWidth = 6;
            password.Name = "password";
            password.Visible = false;
            password.Width = 125;
            // 
            // logForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(717, 450);
            Controls.Add(dataGridView1);
            Name = "logForm";
            Text = "logForm";
            FormClosing += logForm_FormClosing;
            Load += logForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn userName;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn phoneNumber;
        private DataGridViewTextBoxColumn log;
        private DataGridViewTextBoxColumn logTime;
        private DataGridViewTextBoxColumn password;
    }
}