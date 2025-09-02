using Hotel.contextt;
using Hotel.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class FrmLogin : Form
    {

        appdbcontext db = new appdbcontext();
        users model = new users();

        public FrmLogin()
        {
            InitializeComponent();
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            FrmHome Home = new FrmHome();


            bool exists = db.Users.Any(x => x.password == txtPassword.Text);
            bool exists2 = db.Users.Any(x => x.user_name == txtUserName.Text);

            try
            {

                if (exists && exists2)
                {
                    Home.Show();
                    this.Hide();

                }
                else
                {
                    label1.Visible = true;

                    label1.Text = "Error Uesr Name and Password ";

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("هناك خطا في كلمة سر", ex.Message);
            }

            db.SaveChanges();

     





        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                    if (string.IsNullOrWhiteSpace(txtUserName.Text))
                    {
                        txtUserName.Focus();

                        MessageBox.Show("لا يمكنك اضافة فراغ", " Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

           
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        MessageBox.Show("can not password Empty", "password is Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }

        private void picHotel_Click(object sender, EventArgs e)
        {

        }
    }
}
