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
using System.Web.Security;
using System.Windows.Forms;


namespace Hotel
{
    public partial class FrmAddNewRoom : Form
    {
        appdbcontext db1 = new appdbcontext();
        Rooms modelroom = new Rooms();
        int roomid ;
        public FrmAddNewRoom(int room_id)
        {
            roomid = room_id;
            InitializeComponent();
            add_or_update_item();
        }
        private void add_or_update_item()
        {
            try
            {
                  if (roomid > -1)
                    {
                        modelroom = db1.roomss.Where(x => x.id == roomid).FirstOrDefault();
                        txtPriceRoom.Text =    Convert.ToString( modelroom.prise_room);
                        txtRommNum.Text =      Convert.ToString( modelroom.number_rooms);
                        nudFloorNum.Value =     ( modelroom.number_floor);
                        comboRoomType.Text =    modelroom.type_room;
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }
        private void btnCancelReserve_Click(object sender, EventArgs e)
        {
            FrmRoomMang roomMang = new FrmRoomMang();
            
            roomMang.Show();
        }
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            try
            {
                FrmRoomMang mang = new FrmRoomMang();
                modelroom.id = roomid;
                modelroom.number_rooms = Convert.ToInt32(txtRommNum.Text);
                modelroom.type_room = comboRoomType.SelectedItem.ToString();
                modelroom.prise_room = Convert.ToInt32(txtPriceRoom.Text);
                modelroom.size_room = Convert.ToInt32(nudRoomCapacity.Value);
                modelroom.number_floor = Convert.ToInt32(nudFloorNum.Value);
                modelroom.stetes = "متاحة";
                db1.roomss.AddOrUpdate(modelroom);
                int seve = db1.SaveChanges();
                if (seve > 0)
                {

                    MessageBox.Show("تم اضافة بنجاح ");
                    mang.Show();
                    this.Close();
                    mang.loid_login();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

           

        }

        private void FrmAddNewRoom_Load(object sender, EventArgs e)
        {

        }

        private void comboRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
