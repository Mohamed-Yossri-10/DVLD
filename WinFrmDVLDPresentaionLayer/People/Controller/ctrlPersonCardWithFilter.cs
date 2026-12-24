using clsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFrmDVLDPresentaionLayer.People.Controller
{
    // should be Review this lesson important   Manage People: Person Card With Filter Control
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler!=null)
            {
                handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson 
        {
            get {
                return _ShowAddPerson;
               }
            set {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }

        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get 
            {
                return _FilterEnabled; 
            }
            set 
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        private int _PersonID = -1;
        public int PersonID
        {
            get 
            {
                return ctrlPersonCard1.PersonID;
            }
            
        }

        public clsPerson SelectedPersonInfo
        {
            get
            {
                return ctrlPersonCard1.SelectedPersonInfo;
            }
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilleterValue.Text = PersonID.ToString();
            FindNow();
        }

        private void FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "Person ID":
                    {
                        ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilleterValue.Text));
                        break;
                    }
                case "National No.":
                    {
                        ctrlPersonCard1.LoadPersonInfo(txtFilleterValue.Text);
                        break;
                    }
                    
            }

            if (OnPersonSelected!=null&&FilterEnabled)
            {
                OnPersonSelected(ctrlPersonCard1.PersonID);
            }
        }

         
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }



        private void hopePictureBox2_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Fileds aren't Valide ! ,Put Mouse Over The Red Icon","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            return;
            }
            FindNow();
        }


        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilleterValue.Focus();
        }

        private void txtFilleterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilleterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilleterValue, "this Field is Required !");

            }else
            {
                errorProvider1.SetError(txtFilleterValue, null);
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddOrEditPersonInfo frm = new frmAddOrEditPersonInfo();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }

        private void DataBackEvent(object sender , int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilleterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        public void FilterFocus()
        {
            txtFilleterValue.Focus();    
        }

        private void txtFilleterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text=="Person ID")
            {
                // this code allowed read numbers Only
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
    }
}
