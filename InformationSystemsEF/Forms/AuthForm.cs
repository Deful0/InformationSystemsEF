using InformationSystemsEF.MyClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InformationSystemsEF.Forms
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Aythentication.AuthUser(tb_login.Text, tb_pass.Text))
            {
                this.Hide();
                
                Form1 form_1 = new Form1();
                form_1.Show();

            }
            else
            {
                lb_error.Text = "Не верный логин или пароль";
            }
        }
    }
}
