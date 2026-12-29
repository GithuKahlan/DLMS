using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Licenses;
using DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls;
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

namespace DLMS__Driving_License_Management_System.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {

        private int _SelectedLicenseID = -1;

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }


        public frmReleaseDetainedLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID=LicenseID;

            ctrDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);

            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;

        }


        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID=obj;

            lblLicenseID.Text= _SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);

            if(_SelectedLicenseID==-1)
            {
                btnRelease.Enabled = false;
                return;
            }

            // Make sure the License is not detained

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {

                MessageBox.Show("Selected License is not detained", "Not Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }

            lblApplicationFees.Text =clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees.ToString();

            lblDetainID.Text=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblLicenseID.Text=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseID.ToString();


            lblCreatedByUser.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.CreatedByUserIDInfo.UserName;
            lblDetainDate.Text = clsFormat.DateToShort(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainedDate);

            lblFineFees.Text=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();

            lblTotalFees.Text=(Convert.ToSingle(lblApplicationFees.Text)+Convert.ToSingle(lblFineFees.Text)).ToString();

            btnRelease.Enabled = true;
        }

        private void frmReleaseDetainedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to release this detained license?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;

            bool IsReleased = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);


            lblApplicationID.Text = ApplicationID.ToString();

            if(!IsReleased)
            {
                MessageBox.Show("Failed to release the Detained License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Released Detianed License Successffully", "Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;

        }

        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
