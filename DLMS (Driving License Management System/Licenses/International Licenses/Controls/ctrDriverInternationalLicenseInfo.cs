using DLMS__Driving_License_Management_System.Properties;
using DLMS_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DLMS__Driving_License_Management_System.GlobalClasses;

namespace DLMS__Driving_License_Management_System.Licenses.International_Licenses.Controls
{
    public partial class ctrDriverInternationalLicenseInfo : UserControl
    {

        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicense;
        public ctrDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }
        }

        private void _LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.male;
            else
                pbPersonImage.Image= Resources.female;


            string ImagePath= _InternationalLicense.DriverInfo.PersonInfo.ImagePath;

            if(!string.IsNullOrEmpty(ImagePath))
                if(File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);

                else
                  MessageBox.Show("Could not find this image: = " + ImagePath,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID= InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.Find(_InternationalLicenseID);

            if(_InternationalLicense == null)
            {
                MessageBox.Show("Could not find International License ID =" + _InternationalLicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblIntLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text= _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLicenseID.Text= _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblName.Text= _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text= _InternationalLicense.DriverInfo.PersonInfo.NationalNo.ToString();
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.DriverInfo.PersonInfo.DateOfBirth);

            lblDriverID.Text= _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text= clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_InternationalLicense.ExpirationDate);


           _LoadPersonImage();


        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ctrDriverInternationalLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
