using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS_Business;

namespace DLMS__Driving_License_Management_System.People
{
    public partial class frmAddUpdatePerson : Form
    {


        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;


        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _PersonID = -1;
        private clsPerson _Person;


        public frmAddUpdatePerson() // Constructor 1: For Adding a New Person
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }


        public frmAddUpdatePerson(int PersonID) // Constructor 2: For Updating an Existing Person
        {
            InitializeComponent();
            _Mode = enMode.Update;

            _PersonID = PersonID;
        }



        private void _FillCountriesInComboBox()
        {

            DataTable dtCounties = clsCountry.GetAllCountries();
            foreach (DataRow row in dtCounties.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }


        private void _ResetDefaultValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                lblTitle.Text = "Update Person";
            }

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            cbCountry.SelectedIndex = cbCountry.FindString("Yemen");

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;

            txtPhone.Text = "";

            pbPersonImage.Image = Properties.Resources.Person_324;
            txtEmail.Text = "";
            txtAddress.Text = "";

            llRemoveImage.Visible = false;
        }


        private void _LoadData()
        {
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID:" + _PersonID, " Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                this.Close();
                return;
            }

            lblPersonID.Text = _Person.PersonID.ToString();

            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gendor == 0)
                rbMale.Checked = true; 
            else
                rbFemale.Checked = true;

            txtAddress.Text = _Person.Address;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;


            if (_Person.CountryInfo != null)
                cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);


            if (_Person.ImagePath != "" && File.Exists(_Person.ImagePath))
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
                llRemoveImage.Visible = true;

            }

            else
            {
                llRemoveImage.Visible = false;
            }
        }





        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
            

        }


        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Properties.Resources.Person_324;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Properties.Resources.Female_512;

        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;

                // Load into memory stream to prevent locking the file on disk // so when the program is running the photo is already in the file that the photo is in is already in the memory. So if the person delte the file from his computer it does not affect at that time. but next time the user run the program, the photo won't appear
                using (FileStream fs = new FileStream(selectedFilePath, FileMode.Open, FileAccess.Read))
                {
                    pbPersonImage.Image = Image.FromStream(fs);
                }

                pbPersonImage.ImageLocation = selectedFilePath;
                llRemoveImage.Visible = true;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            if (rbMale.Checked)
                pbPersonImage.Image = Properties.Resources.Person_324;
            else
                pbPersonImage.Image = Properties.Resources.Female_512;

            llRemoveImage.Visible = false;

        }


        // Field Validation Events

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field is required!");
                return;
            }

            if (!Regex.IsMatch(txt.Text.Trim(), @"^[a-zA-Z\s]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "Name must contain letters only!");
                return;
            }

            errorProvider1.SetError(txt, null);
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National No cannot be blank!");
                return;
            }

            if (_Mode == enMode.AddNew || (_Person != null && txtNationalNo.Text.Trim() != _Person.NationalNo))
            {
                if (clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtNationalNo, "National Number is already assigned to another Person!");
                    return;
                }
            }
            errorProvider1.SetError(txtNationalNo, null);

        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "Phone number is required!");
                return;
            }

            if (!Regex.IsMatch(txtPhone.Text, @"^\+?[0-9]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "Phone must contain numbers only!");
                return;
            }

            errorProvider1.SetError(txtPhone, null);


        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {


            if (txtEmail.Text.Trim() == "")
                return;
          

            if(!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Format(e.g. name@domain.com)!");
            }

            else
            {
                errorProvider1.SetError(txtEmail, null);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are invalid! Hover over red icons to see errors.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Process image file copy/deletion first (_Person.ImagePath is set inside this method)
            if (!_HandlePersonImage())
                return;

            int NationalityCountryID = clsCountry.Find(cbCountry.Text).ID;
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gendor = rbMale.Checked ? (byte)0 : (byte)1;
            _Person.NationalityCountryID = NationalityCountryID;

            // DO NOT OVERWRITE _Person.ImagePath HERE — _HandlePersonImage already handled it!

            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();
                _Mode = enMode.Update;
                lblTitle.Text = "Update Person";
                MessageBox.Show("Data saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
            {
                MessageBox.Show("Error: Data was not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAddress, "Address is required!");
                return;

            }

            errorProvider1.SetError(txtAddress, null);
        }

        //handles disk files (copying new images to C:\DVLD-People-Images\, deleting old ones, and generating GUID file names).
        private bool _HandlePersonImage()
        {
            // 1. Delete old image if changed
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
                {
                    try { File.Delete(_Person.ImagePath); } catch (IOException) { }
                }
            }

            // 2. Copy new image & update properties
            if (pbPersonImage.ImageLocation != null)
            {
                string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                if (clsUtil.CopyImageToProjectImagesFoldeer(ref SourceImageFile))
                {
                    pbPersonImage.ImageLocation = SourceImageFile;

                    _Person.ImagePath = SourceImageFile;

                    return true;
                }
                else
                {
                    MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                // If image was removed or set to default
                _Person.ImagePath = "";
            }

            return true;
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
