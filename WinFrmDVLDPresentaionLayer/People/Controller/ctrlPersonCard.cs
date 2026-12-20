using clsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFrmDVLDPresentaionLayer.Properties;

namespace WinFrmDVLDPresentaionLayer.People.Controller
{
    public partial class ctrlPersonCard : UserControl
    {
        private clsPerson _Person;

        private int _PersonID = -1;
        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }
        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        public  void _LoadPersonImage()
        {
            if(_Person.Gendor==0)
            {
                pbPersonPhoto.Image = Resources.Male_512;
            }
            else
            {

                pbPersonPhoto.Image = Resources.Female_512;
            }

            string ImagePath = _Person.ImagePath;
            if(ImagePath!="")
            {
                if(File.Exists(ImagePath))
                {
                    pbPersonPhoto.ImageLocation = ImagePath;
                }
                else
                {
                    MessageBox.Show("Couldn't Find This Image : =" + ImagePath, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void _ResetPersonInfo()
        {
            lblName.Text = "[???]";
            lblPersonID.Text = "[???]";
            lblNationalN.Text = "[???]";
            pbGendor.Image = Resources.Man_32;
            lblGendor.Text = "[???]";
            lblEmail.Text = "[???]";
            lblAddress.Text = "[???]";
            lblDateOfBirth.Text = "[???]";
            lblPhone.Text = "[???]";
            lblCountry.Text = "[???]";
            pbPersonPhoto.Image = Resources.Male_512;

        }
        public void _LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);
            if (_Person == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No Person With Person ID [" + PersonID.ToString(), "Error Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _FillPersonData();
            }
        }
        public void _LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No Person With National No. [" + NationalNo, "Error Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _FillPersonData();
            }
        }
        private void _FillPersonData()
        {
            //
            _PersonID = _Person.PersonID;
            lblName.Text = (_Person.FullName).ToString();
            lblPersonID.Text = _Person.PersonID.ToString();
            lblNationalN.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gendor==0?"Male":"Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            lblCountry.Text = clsCountry.Find( _Person.NationalityCountryID).CountryName;
             _LoadPersonImage();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddOrEditPersonInfo frm = new frmAddOrEditPersonInfo(_PersonID);
            frm.ShowDialog();
        }
    }
}
