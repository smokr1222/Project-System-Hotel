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
    public partial class FrmRoomMang : Form
    {
        appdbcontext db1 = new appdbcontext();
        Rooms modelroom = new Rooms();
        int rowindex;
        int roomid;



        public FrmRoomMang()
        {
            InitializeComponent();
            loid_login();
        }

        private void btnBackRoom_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmHome frmHome = new FrmHome();
            frmHome.Show();
            this.Close();

        }
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            roomid = -1;

            FrmAddNewRoom addNewRoom = new FrmAddNewRoom(roomid);
            addNewRoom.Show();
        }
        public void loid_login()
        {
            dgvRoomMang.DataSource = db1.roomss.ToList();
            dgvRoomMang.Columns[1].HeaderText = "رقم الغرفه";
            dgvRoomMang.Columns[2].HeaderText = "نوع الغرفه";
            dgvRoomMang.Columns[3].HeaderText = "سعر الغرفه";
            dgvRoomMang.Columns[4].HeaderText = "سعة الغرفه";
            dgvRoomMang.Columns[5].HeaderText = "رقم الدور";
            dgvRoomMang.Columns[6].HeaderText = "حالة الغرفه";
        }
        private void dgvRoomMang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                appdbcontext db1 = new appdbcontext();
                Rooms modelroom = new Rooms();

                roomid = Convert.ToInt32(dgvRoomMang.CurrentRow.Cells[0].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }
       
        private void btnModifySelectedItemInRoom_Click(object sender, EventArgs e)
        {

            FrmAddNewRoom edit =new FrmAddNewRoom(roomid);
            
            edit.Show();

        }

        private void btnDeleteSelectedItemInRoom_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dr = MessageBox.Show("هل تريد حذفة ? ","info" ,MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (dr==DialogResult.Yes)
                {
                    modelroom= db1.roomss.Where(x=>x.id==roomid).FirstOrDefault();
                    db1.Entry(modelroom).State = System.Data.Entity.EntityState.Deleted;
                    int save = db1.SaveChanges();
                    if (save>0)
                    {
                        MessageBox.Show("  تم الحذف بنجاح!!!","info",MessageBoxButtons.OK,MessageBoxIcon.Information);

                        loid_login();

                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtSearchRoom_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (txtSearchRoom.Text == "")
                {
                    loid_login();

                }
                else
                {
                   dgvRoomMang.DataSource = db1.roomss.Where(x => x.type_room.Contains(txtSearchRoom.Text.Trim())).ToList();
            
                }
          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void FrmRoomMang_Load(object sender, EventArgs e)
        {

        }
    }
}
