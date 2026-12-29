using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DLMS_Business;

namespace DLMS__Driving_License_Management_System.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {

       
        public event Action OnPersonInfoUpdated;

        private clsPerson _Person;
        private int _PersonID = -1;
        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        public int PersonID
        {
            get { return _PersonID; }
        }
         public clsPerson SelectedPersonInfo
        {
            get { return _Person;}
        }

        private void _FillPersonInfo()
        {

            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblFullName.Text = _Person.FullName;
            lblNationalNo.Text = _Person.NationalNo;
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            lblCountry.Text= (_Person.CountryInfo != null) ? _Person.CountryInfo.CountryName : "Unknown";


            if (_Person.Gendor == 0)
            {
                lblGendor.Text = "Male";

                pbGendor.Image = Properties.Resources.Person_324;

            }
            else
            {
                lblGendor.Text = "Female";
              
                pbGendor.Image = Properties.Resources.Female_512;
            }

            if (_Person.ImagePath != "" && File.Exists(_Person.ImagePath))
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
            }
             else
             {
                 if (_Person.Gendor == 0)
          
                     pbPersonImage.Image = Properties.Resources.Person_324;
                 else
                     pbPersonImage.Image = Properties.Resources.Female_512;
          
             }  
            
        }


        public void ResetPersonInfo()
        {
            _Person = null;
            lblPersonID.Text = "[???]";
            lblFullName.Text = "[???]";
            lblNationalNo.Text = "[???]";
            lblGendor.Text = "[???]";
            lblEmail.Text = "[???]";
            lblAddress.Text = "[???]";
            lblDateOfBirth.Text = "[???]";
            lblPhone.Text = "[???]";
            lblCountry.Text = "[???]";
            pbPersonImage.Image = Properties.Resources.Person_324; // or your default image asset
        }

        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {
            pbPersonImage.Image = Properties.Resources.Person_324;


        }


        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);
            if( _Person == null )
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID: " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No: " + NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _FillPersonInfo();
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmAddUpdatePerson frm= new frmAddUpdatePerson(_Person.PersonID);
 
             frm.ShowDialog();

            //refresh
            LoadPersonInfo(_PersonID);

        }

        private void pbPersonImage_Click(object sender, EventArgs e)
        {

        }

        private void lblDateOfBirth_Click(object sender, EventArgs e)
        {

        }
    }
}
