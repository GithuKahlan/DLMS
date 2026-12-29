using DLMS__Driving_License_Management_System.GlobalClasses;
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

namespace DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {

      private  int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public frmIssueDriverLicenseFirstTime(int LocalDrivinfLicenseApplicationID)
        {
            InitializeComponent();

            _LocalDrivingLicenseApplicationID=LocalDrivinfLicenseApplicationID;
         
        }

       
        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            //check if the application existes
            if( _LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID=" + _LocalDrivingLicenseApplicationID.ToString(), "Not Allowed", MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }

            //Check if passed all test
            if(!_LocalDrivingLicenseApplication.PassedAllTests())
            {
                MessageBox.Show("Person Should pass all Tests first.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            //Does the applicant already have an active license of the same class?
            int LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();

            if( LicenseID != -1 )
            {
                MessageBox.Show("Person already has a License of the same class with ID=" + LicenseID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {

            int LicenseID = _LocalDrivingLicenseApplication.IssueLicenseForTheFirstTime(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if(LicenseID != -1 )
            {

                MessageBox.Show("License Issued Successfully with License ID: "+LicenseID.ToString(),"Succeeded",MessageBoxButtons.OK,MessageBoxIcon.Information);


                this.Close();
            }

            else
            {
                MessageBox.Show("License was not Issued!", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();

        }
    }

}
