using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Licenses.Controls;
using DLMS__Driving_License_Management_System.Properties;
using DLMS_Business;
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

namespace DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls
{
    public partial class ctrDriverLicenseInfo : UserControl
    {

        private int _LicenseID;
        private clsLicense _License;


        public ctrDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public int LicenseID
        {
            get { return _LicenseID; } 
        }

        public clsLicense SelectedLicensInfo
        {
            get { return _License; } 
        }

        private void ctrDriverLicenseInfo_Load(object sender, EventArgs e)
        {

           


        }

        private void _LoadPersonImage()
        {


            if (_License.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.Person_32;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
            else
                    MessageBox.Show("Could not Find this Image:= "+ImagePath,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

        }



         public void LoadInfo(int LicenseID)
         {
            _LicenseID = LicenseID;
             _License = clsLicense.Find(_LicenseID);
       
             if(_License  == null)
             {
                MessageBox.Show("Could not find License ID:" + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
             }
       
       
             lblClass.Text= _License.LicenseClassInfo.ClassName;
             lblName.Text= _License.DriverInfo.PersonInfo.FullName.ToString();
             lblLicenseID.Text= _License.LicenseID.ToString();
             lblNationalNo.Text= _License.DriverInfo.PersonInfo.NationalNo.ToString();
             lblGendor.Text= _License.DriverInfo.PersonInfo.Gendor ==0?"Male":"Female";
             lblIssueDate.Text= clsFormat.DateToShort(_License.IssueDate);
             lblssueReason.Text= _License.IssueReasonText;
             lblNotes.Text= _License.Notes==""?"No Notes": _License.Notes;
             lblIsActive.Text= _License.IsActive?"Yes":"No";
             lblDateOfBirth.Text= clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth); 
             lblDriverID.Text= _License.DriverID.ToString();
             lblExpirationDate.Text= clsFormat.DateToShort(_License.ExpirationDate);
             lblIsDetained.Text= _License.IsDetained?"Yes":"No";
            _LoadPersonImage();


         }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
