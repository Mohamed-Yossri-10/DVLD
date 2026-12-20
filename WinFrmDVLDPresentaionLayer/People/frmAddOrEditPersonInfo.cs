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
using TheArtOfDevHtmlRenderer.Adapters;
using WinFrmDVLDPresentaionLayer.Properties;

namespace WinFrmDVLDPresentaionLayer.People
{
    public partial class frmAddOrEditPersonInfo : Form
    {
        //18:00
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;
        public frmAddOrEditPersonInfo()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            
        }
        public frmAddOrEditPersonInfo(int PersonID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _PersonID = PersonID;
            lblTitle.Text = "Update Person Info";
            
        }

        public enum enGendor { Male = 1, Female = 2 };

        public enum enMode { Update = 1, AddNew = 2 };

        private enMode _Mode;
        private enGendor _Gendor;

        private int _PersonID = -1;
        clsPerson _Person;
        private void _FillCountriesInComoboBox()
        {
            DataTable dt = clsCountry.GetAllCountries();
           // MessageBox.Show("Rows :" + dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                cbCountries.Items.Add(row["CountryName"]);
            }
        }

        private void _ResetAllComponent()
        {
            _FillCountriesInComoboBox();
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";
                _Person = new clsPerson();

            } else
            {
                lblTitle.Text = "Update Person info";

            }
            // Plz Cheack

            if (rdbtnMale.Checked)
                pbPersonImage.Image = Resources.Female_512;
            else
                pbPersonImage.Image = Resources.Male_512;

            lblPersonID.Text = "N/A";
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalN.Text = "";
            rdbtnMale.Checked = true;
            txtEmail.Text = "";
            txtAddress.Text = "";

            txtPhone.Text = "";
            dtDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtDateOfBirth.Value = dtDateOfBirth.MaxDate;
            dtDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            cbCountries.SelectedIndex = cbCountries.FindString("Egypt");

        }
        private void _LoadData()
        {
            _Person = clsPerson.Find(_PersonID);
            if (_Person == null)
            {
                MessageBox.Show("Person N." + _PersonID.ToString() + "Not Found", "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblPersonID.Text = (_Person.PersonID).ToString();

            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalN.Text = _Person.NationalNo;

            if (_Person.Gendor == 0)
            {
                rdbtnMale.Checked = true;
            } else
            {
                rdbtnFemale.Checked = true;
            }
            txtEmail.Text = _Person.Email;
            txtAddress.Text = _Person.Address;
            lblRemove.Visible = false;
            if (_Person.ImagePath != "")
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
            }
            txtPhone.Text = _Person.Phone;

            lblRemove.Visible = (_Person.ImagePath != "");
        }

        private void frmAddOrEditPersonInfo_Load(object sender, EventArgs e)
        {
            _ResetAllComponent();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

      
        /*
       Handel Person Image

  After time
      private bool _HandlePersonImage()
        {
            if (_Person.ImagePath!=pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath!="")
                {

                }
            }
        }*/



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //if (!Handle)
            //  return;
            int NationlaityCountryID = clsCountry.Find(cbCountries.Text).CountryID;
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalN.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtDateOfBirth.Value;
            if (rdbtnMale.Checked)
                _Person.Gendor = (short)enGendor.Male;
            else
                _Person.Gendor = (short)enGendor.Female;

            _Person.NationalityCountryID = NationlaityCountryID;

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = pbPersonImage.ImageLocation;
            else
                _Person.ImagePath = "";
            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Person";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }
        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            //no need to validate the email incase it's empty.
            if (txtEmail.Text.Trim() == "")
                return;

            //validate email format
            if (!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
            ;

        }
        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(temp.Text.Trim())) 
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "This Field is Required !");

            }
            else {
                errorProvider1.SetError(temp, null);
            }
        }

        private void rdbtnMale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Male_512;
        }

        private void rdbtnFemale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Female_512;
        }

        private void txtNationalN_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalN.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalN, "This Field Is Required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalN, null);
            }

            if (txtNationalN.Text.Trim() != _Person.NationalNo &&clsPerson.isPersonExists(txtNationalN.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalN, "National Number is used for another person!");
            }
            else
            {
                errorProvider1.SetError(txtNationalN, null);
            }
        }

        private void lblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            if (rdbtnMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
                pbPersonImage.Image = Resources.Female_512;
            lblRemove.Visible = false;
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                lblRemove.Visible = true;
                // ...
            }
        }
    }
}


