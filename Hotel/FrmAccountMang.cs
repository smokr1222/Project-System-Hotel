using Hotel.contextt;
using Hotel.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class FrmAccountMang : Form
    {
        appdbcontext db = new appdbcontext();
        users us = new users();

        public FrmAccountMang()
        {
            InitializeComponent();
        }

        private void btnCancelAccount_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmHome frmHome = new FrmHome();
            frmHome.Show();
        }

        private void FrmAccountMang_Load(object sender, EventArgs e)
        {

        }

        private void txtُCurrentUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnChangeAccount_Click(object sender, EventArgs e)
        {
            try
            {
          string userss= db.Users.Select(x=>x.user_name).FirstOrDefault();
                    string password = db.Users.Select(x => x.password).FirstOrDefault();
                    int rowindex= db.Users.Select(x=>x.id).FirstOrDefault();

                    if (userss==txtُCurrentUserName.Text)
                    {
                        if (password == txtOldPassword.Text)
                        {
                            var user = db.Users.Find(rowindex);
                  
                            if (txtNewPassword.Text==txtPasswordConfirmation.Text)
                            {
                                user.user_name=txtNewUserName.Text;
                                user.password=txtNewPassword.Text;
                            }
                            else
                            {
                                MessageBox.Show("كلمة المرور ليست متاطبقه","error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                            }
                            //db.Users.AddOrUpdate(us);
                            //us = db.Users.Where(x => x.user_name == txtNewUserName.Text).FirstOrDefault();
                            //db.Entry(us).State = System.Data.Entity.EntityState.Modified;
                           int save= db.SaveChanges();
                            if (save>0)
                            {
                                MessageBox.Show("تم تغير كلمة سر");

                            }

                        }
                
                    }
                    else
                    {
                        MessageBox.Show("اسم المستخدم ليست متطابقة","error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
         


        }
    }
}
