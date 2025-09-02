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
    public partial class FrmAddNewEmployee : Form
    {

        appdbcontext db1 = new appdbcontext();
        Employee modelEmployee = new Employee();
        int EmployeeID;
        public FrmAddNewEmployee(int EmployeeId)
        {
            InitializeComponent();
            EmployeeID = EmployeeId;
            add_or_update_item();
            
        }

        private void btnCancelEmployee_Click(object sender, EventArgs e)
        {
            FrmPersonnelMang frmPersonnelMang = new FrmPersonnelMang();
            frmPersonnelMang.Show();
        }
        private void add_or_update_item()
        {
            if (EmployeeID > -1)
            {
                modelEmployee = db1.Employees.Where(x => x.Id == EmployeeID).FirstOrDefault();
                txtُEmployeeName.Text = Convert.ToString(modelEmployee.Name);
                comboJobType.Text = Convert.ToString(modelEmployee.Job);
                txtSalary.Text = (modelEmployee.Salary.ToString());
                txtPhone.Text = modelEmployee.Phone;
                txtEmail.Text = modelEmployee.Email;
            }

        }
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                     FrmPersonnelMang per = new FrmPersonnelMang();

                    Employee  Employee= new Employee();
                    modelEmployee.Id = EmployeeID;
                    modelEmployee.Name = txtُEmployeeName.Text;
                    modelEmployee.Job = comboJobType.Text;
                    modelEmployee.Salary = Convert.ToInt32(txtSalary.Text);
                    modelEmployee.Phone = txtPhone.Text;
                    modelEmployee.Email = txtEmail.Text;
           

                    db1.Employees.AddOrUpdate(modelEmployee);

                    int seve = db1.SaveChanges();
                    if (seve > 0)
                    {
                        MessageBox.Show("تم اضافة بنجاح ");
                        per.Show();
                        this.Close();
                        per.Load_DataGridView();


                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

           
        }

        private void FrmAddNewEmployee_Load(object sender, EventArgs e)
        {

        }
    }
}
