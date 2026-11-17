using BLL_Login;
using DAL_Login.Migrations;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Login;


public partial class logForm : Form
{
    private string name;
    private string passwordUser;
    private string phoneNumberUser;


    public logForm(string _name, string _password, string _phoneNumber)
    {
        InitializeComponent();
        name = _name.Trim();
        passwordUser = _password.Trim();
        phoneNumberUser = _phoneNumber.Trim();
    }

    private void logForm_Load(object sender, EventArgs e)
    {
        var service = new BLL_LoginService();
        dataGridView1.DataSource = service.GetAll();
    }

    private void logForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        var service = new BLL_LoginService();
        OperationResult result = service.GetUser(name, passwordUser,phoneNumberUser, false);
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
