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
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
        }

        private void btnReserva_Click(object sender, EventArgs e)
        {
            FrmReservationMang reservationMang = new FrmReservationMang();
            reservationMang.Show();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            FrmRoomMang roomMang = new FrmRoomMang();
            roomMang.Show();

        }

        private void btnPersonnelMang_Click(object sender, EventArgs e)
        {
            FrmPersonnelMang personnelMang = new FrmPersonnelMang();
            personnelMang.Show();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            FrmLogin Login = new FrmLogin();
            Login.Show();
            this.Close();

        }

        private void FrmHome_Load(object sender, EventArgs e)
        {

        }

        private void btnAccountMang_Click(object sender, EventArgs e)
        {

            FrmAccountMang frmAccount = new FrmAccountMang();
            frmAccount.Show();
        }

        private void btnAboutSystem_Click(object sender, EventArgs e)
        {
            FrmAboutSystem frmAboutSystem = new FrmAboutSystem();
            frmAboutSystem.Show();
        }
    }
}
