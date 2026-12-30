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

namespace WinFrmDVLDPresentaionLayer.User
{
    public partial class frmAddUpdateUser : Form
    {
        private enum enMode { AddNew =0 , Update = 1};

        private enMode _Mode = enMode.AddNew;

        private int _UserID = -1;
        private clsUser _User = null; 
        public frmAddUpdateUser()
        {
            InitializeComponent();
        }
        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _UserID = UserID;

        }

        private void _ResetDefualtValues ()
        {
            if (_Mode==enMode.AddNew)
            {
                this.Text = "Add New User";
                lbTitle.Text = "Add New User";
                _User = new clsUser();
                tpLoginInfo.Enabled = false;
                ctrlPersonCardWithFilter1.FilterFocus();
            }else
            {
                this.Text = "Update New User";
                lbTitle.Text = "Update New User";
                tpLoginInfo.Enabled = true;
            }
        }

        private void _Loaddata()
        {
            _User = clsUser.FindByUserID(_UserID);
              ctrlPersonCardWithFilter1.FilterEnabled = false;

            if (_User==null)
            {
                MessageBox.Show("User N." + _UserID + " Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
          //  lblUserID
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode==enMode.Update)
            {
                _Loaddata();
            }
        }
    }
}
