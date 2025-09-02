using Hotel.contextt;
using Hotel.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class FrmReservationMang : Form
    {

        appdbcontext db1 = new appdbcontext();
        Reservationss model_Reserv = new Reservationss();
        
        int reservation_id = 0;
        public FrmReservationMang()
        {
            InitializeComponent();
            load_datagred_info();
        }
        private void load_datagred_info()
        {

            var includ = db1.reservationsses.Include(x => x.roomss).Select(c => new
            {
                c.Id,
                c.name_Reservation,
                c.type_room,
                c.roomss.number_rooms,
                c.phone,
                c.date_Reservation,
                c.exit_date,
                c.number_person,
                c.total_price
                
            }).ToList(); ;

            dgvResrvationMang.DataSource = includ;

            dgvResrvationMang.Columns["name_Reservation"].HeaderText = "اسم الحاجز";
            dgvResrvationMang.Columns["type_room"].HeaderText = "نوع الغرفة";
            dgvResrvationMang.Columns["number_rooms"].HeaderText = " رقم الغرف";


            dgvResrvationMang.Columns["phone"].HeaderText = " رقم الهاتف";
            dgvResrvationMang.Columns["date_Reservation"].HeaderText = "تاريخ الحجز ";
            dgvResrvationMang.Columns["exit_date"].HeaderText = "تاريخ المغادرة";
            dgvResrvationMang.Columns["number_person"].HeaderText = "عدد الاشخاص";
            dgvResrvationMang.Columns["total_price"].HeaderText = " اجمالي السعر";

        }

        private void btnBackReserva_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmHome frmHome = new FrmHome();
            frmHome.Show();
            this.Close();

        }

        private void btnAddReserva_Click(object sender, EventArgs e)
        {

            FrmAddNewReservation addNewReservation = new FrmAddNewReservation(-1);
            addNewReservation.Show();
        }
        private void btnModifySelectedItemReserva_Click(object sender, EventArgs e)
        {
            FrmAddNewReservation frm=new FrmAddNewReservation(reservation_id);    
            frm.Show();
            this.Close();
        }

        private void dgvResrvationMang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                  appdbcontext db1 = new appdbcontext();
                  Reservationss modelroom = new Reservationss();

                  reservation_id= Convert.ToInt32(dgvResrvationMang.CurrentRow.Cells[0].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtSearchReserva_TextChanged(object sender, EventArgs e)
        {

            try
            {
                    if (txtSearchReserva.Text == "")
                    {
                        load_datagred_info();

                    }
                    else
                    {

                        dgvResrvationMang.DataSource = db1.reservationsses.Select(x=> new
                        {
                            x.Id,
                            x.name_Reservation,
                            x.type_room,
                            x.phone,
                            x.date_Reservation,
                            x.exit_date,
                            x.number_person,
                            x.total_price
                            //x.roomid
                    

                        }).Where(x => x.name_Reservation.Contains(txtSearchReserva.Text.Trim())).ToList();
                    }

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteSelectedItemReserva_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult dr = MessageBox.Show("هل تريد حذف هذا صف  ? ","info" ,MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                 if (dr==DialogResult.Yes)
                 {
                     model_Reserv = db1.reservationsses.Where(x=>x.Id==reservation_id).FirstOrDefault();
                     db1.Entry(model_Reserv).State = System.Data.Entity.EntityState.Deleted;
                     int save = db1.SaveChanges();
                     if (save>0)
                     {
                         MessageBox.Show("  تم الحذف بنجاح !!!","info",MessageBoxButtons.OK,MessageBoxIcon.Information);

                         load_datagred_info();

                     }
                 }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }

        private void FrmReservationMang_Load(object sender, EventArgs e)
        {

        }
    }
    
}
