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
    public partial class FrmAddNewReservation : Form
    {
        appdbcontext db = new appdbcontext();
        Rooms room = new Rooms();
        Reservationss Reserv = new Reservationss();
        string Imagepath = String.Empty;
        int Reservid = 0;
        public FrmAddNewReservation(int reservid)
        {

            Reservid =reservid ;
          
            InitializeComponent();
            load_avaliable_Room();
            add_or_update_item();


        }



        private void load_avaliable_Room()
        {
            
            var idd = db.roomss.ToList();
           
            foreach (var item in idd)
            {
                if (item.stetes=="متاحة" && (string)comboRoomType2.SelectedItem == item.type_room)
                {
                      coboRoomAvailable.Items.Add(item.number_rooms);
                }
            }


        }


        private void load_prise_Room()
        {

            var idd = db.roomss.ToList();

            foreach (var item in idd)
            {
                if (item.number_rooms == (int)coboRoomAvailable.SelectedItem && (string)comboRoomType2.SelectedItem == item.type_room)
                {
                    txtPriceRoom.Text=item.prise_room.ToString();


                }
                
            }
            comboRoomType2.SelectedItem = " ";


        }

        private void btnCancelReserve_Click(object sender, EventArgs e)
        {
            this.Close();

            FrmReservationMang reservationMang = new FrmReservationMang();
            reservationMang.Show();
        }

      

      

        private void FrmAddNewReservation_Load(object sender, EventArgs e)
        {
            dtpRreservationDate.Value = DateTime.Now;

        }


        private void comboRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void coboRoomAvailable_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_prise_Room();
        }

        private void comboRoomType2_SelectedIndexChanged(object sender, EventArgs e)
        {
            coboRoomAvailable.Items.Clear();
            load_avaliable_Room();
        }

        private void restart()
        {
            txtBarrierName.Text = " ";
            txtPhoneNumber.Text = " ";
            txtNumberOfPeople.Text = " ";
            comboRoomType2.SelectedItem=null;
            coboRoomAvailable.SelectedItem = null;
            txtPriceRoom.Text = " ";
            txtPriceRoom.Text = " ";
            pictureBox1.Image=null;
            txtTotalPrice.Text = null;
        }

        private void add_or_update_item()
        {


            try
            {

            


                if (Reservid > -1)
                {
                    Reserv = db.reservationsses.Where(x => x.Id == Reservid).FirstOrDefault();
                    txtBarrierName.Text = Reserv.name_Reservation;
                    txtNumberOfPeople.Text = Convert.ToString(Reserv.number_person);
                    txtPhoneNumber.Text = (Reserv.phone);
                    var roooom = db.roomss.ToList();
                    foreach (var ro in roooom)
                    {
                        if (ro.id == Reserv.roomid)
                        {
                            txtPriceRoom.Text = ro.prise_room.ToString();
                            break;
                        }
                    }
                    txtTotalPrice.Text = Reserv.total_price.ToString();
                    dtpRreservationDate.Value= Reserv.date_Reservation;
                    dtpDepartureDate.Value = Reserv.exit_date;

                    pictureBox1.Load(Reserv.passport);

                    foreach (var ro in roooom)
                    {
                        if (ro.id == Reserv.roomid)
                        {
                          coboRoomAvailable.SelectedValue = ro.number_rooms;
                       
                            break;

                        }
                    }
                    comboRoomType2.SelectedItem = Reserv.type_room;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(" خطأ في ادخال",ex.Message);
            }


        }


        private void btnReserve_Click(object sender, EventArgs e)
        {
            try
            {

            

                    var idd = db.roomss.ToList();
                    Reserv.name_Reservation = txtBarrierName.Text;
                    Reserv.phone = txtPhoneNumber.Text;
                    Reserv.total_price= total_prise();
                    Reserv.type_room = (string)comboRoomType2.SelectedItem;
                    Reserv.number_person = int.Parse( txtNumberOfPeople.Text);
                    Reserv.exit_date = dtpDepartureDate.Value;
                    Reserv.date_Reservation = dtpRreservationDate.Value;
                    Reserv.passport =Imagepath;
                    var roooom= db.roomss.ToList();
           
                    //room.stetes = "غير متاحة";

                    foreach (var item in idd)
                    {
                        if (item.number_rooms == (int)coboRoomAvailable.SelectedItem)
                        {
                   
                            Reserv.roomid = item.id;
                            break;


                        }
                
                    }

                    foreach (var ro in roooom)
                    {
                        if (ro.id == Reserv.roomid)
                        {
                            room = ro;
                            room.stetes = "غير متاحة";
                            break;

                        }
                    }


                    db.roomss.AddOrUpdate(room);
                    db.reservationsses.AddOrUpdate(Reserv);
                    int seve= db.SaveChanges();
                    if (seve > 0)
                    {
                        MessageBox.Show("تم حجز بنجاح");

                        restart();
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private double total_prise()
        {
            DateTime currentDate1 = dtpDepartureDate.Value;

            DateTime currentDate2 = dtpRreservationDate.Value;
            
            TimeSpan timeSpan = currentDate1.Subtract(currentDate2);
            txtTotalPrice.Text = ((double)timeSpan.Days * double.Parse( txtPriceRoom.Text)).ToString();
            return double.Parse(txtTotalPrice.Text);
        }

        private void dtpDepartureDate_ValueChanged(object sender, EventArgs e)
        {
            total_prise();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {

                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Select an Image";
                ofd.Filter = "JPG Files (*.jpg)|*.jpg|PNG Files(*.png)|*.png|GIF Files(*.gif)|*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Imagepath = ofd.FileName;
                    pictureBox1.Image = new Bitmap(ofd.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void FrmAddNewReservation_Load_1(object sender, EventArgs e)
        {

        }
    }
}
