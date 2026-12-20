using clsBusinessLayer;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WinFrmDVLDPresentaionLayer.People
{
    public partial class frmListPeople : Form
    {
        private static DataTable _dtAllPeople = clsPerson.GetAllPeople();


        public frmListPeople()
        {
            InitializeComponent();
            dgvPeople.DataSource = _dtAllPeople;
            DrowingDGV();
           
        }

         private void DrowingDGV()
        {
            dgvPeople.BackgroundColor = Color.FromArgb(30, 30, 30);

            dgvPeople.DefaultCellStyle.BackColor =
                Color.FromArgb(45, 45, 48);

            dgvPeople.DefaultCellStyle.ForeColor = Color.White;

            dgvPeople.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(100, 65, 165);

            dgvPeople.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvPeople.EnableHeadersVisualStyles = false;

            dgvPeople.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(55, 40, 75);

            dgvPeople.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvPeople.GridColor = Color.FromArgb(70, 70, 75);
        }



 

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            Form frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            frmAddOrEditPersonInfo frm = new frmAddOrEditPersonInfo();
            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddOrEditPersonInfo frm = new frmAddOrEditPersonInfo(((int)(dgvPeople.CurrentRow.Cells[0].Value)));
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                   "FirstName", "SecondName", "ThirdName", "LastName",
                                                   "GendorCaption", "DateOfBirth", "CountryName",
                                                   "Phone", "Email");

        private void _RefreshPeoplList()
        {
            _dtAllPeople = clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");

            dgvPeople.DataSource = _dtPeople;
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Delete Person N " + dgvPeople.CurrentRow.Cells[0].Value+"]" , "Confirm Delete",
                MessageBoxButtons.OKCancel,MessageBoxIcon.Question )== DialogResult.OK)
            {
                if (clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshPeoplList();
                }else
                {
                    MessageBox.Show("Person wasn't Deleted due to it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
