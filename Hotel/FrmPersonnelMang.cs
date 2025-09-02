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
    public partial class FrmPersonnelMang : Form
    {
        appdbcontext db = new appdbcontext();
        Employee Employee = new Employee();
        public int EmployeeID;
        public FrmPersonnelMang()
        {
            InitializeComponent();
            Load_DataGridView();
        }
        private void btnBackPersonnelMang_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmHome frmHome = new FrmHome();
            frmHome.Show();
            this.Close();
        }
        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            FrmAddNewEmployee newEmployee = new FrmAddNewEmployee(-1);
            newEmployee.Show();
        }
        private void btnModifySelectedItemInPersonnelMang_Click(object sender, EventArgs e)
        {
            FrmAddNewEmployee frmAddNewEmployee = new FrmAddNewEmployee(EmployeeID);
            frmAddNewEmployee.Show();
        }
        public void Load_DataGridView()
        {
            dgvEmployeesMang.DataSource = db.Employees.ToList();
            dgvEmployeesMang.Columns[1].HeaderText = "الاسم ";
            dgvEmployeesMang.Columns[2].HeaderText = " الوظيفة";
            dgvEmployeesMang.Columns[3].HeaderText = "الايميل ";
            dgvEmployeesMang.Columns[4].HeaderText = "الراتب ";
            dgvEmployeesMang.Columns[5].HeaderText = " رقم الهاتف";
        }
        private void dgvEmployeesMang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            EmployeeID = Convert.ToInt32(dgvEmployeesMang.CurrentRow.Cells[0].Value);
        }
        private void btnDeleteSelectedItemInPersonnelMang_Click(object sender, EventArgs e)
        {
            try
            {
               DialogResult dr = MessageBox.Show("هل تريد حذف هذا صف  ? ", "confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        Employee = db.Employees.Where(x => x.Id == EmployeeID).FirstOrDefault();
                        db.Entry(Employee).State = System.Data.Entity.EntityState.Deleted;
                        int save = db.SaveChanges();
                        if (save > 0)
                        {
                            MessageBox.Show(" تم الحذف بنجاح !!!", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Load_DataGridView();
                        }
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

           
        }
        private void txtSearchPersonnelMang_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchPersonnelMang.Text == "")
            {
                Load_DataGridView();

            }
            else
            {
                dgvEmployeesMang.DataSource = db.Employees.Where(x => x.Name.Contains(txtSearchPersonnelMang.Text.Trim())).ToList();

            }
        }

        private void FrmPersonnelMang_Load(object sender, EventArgs e)
        {

        }
    }
}
