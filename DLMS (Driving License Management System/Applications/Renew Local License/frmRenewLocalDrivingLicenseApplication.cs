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

namespace DLMS__Driving_License_Management_System.Applications.Renew_Local_License
{
    public partial class frmRenewLocalDrivingLicenseApplication : Form
    {
        private int _NewLicenseID = -1;
        public frmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }


 
        private void frmRenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            ctrDriverLicenseInfoWithFilter1.txtLicenseIDFocus();

            lblApplicationDate.Text =clsFormat.DateToShort(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;

            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;

            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if(SelectedLicenseID == -1)
            {
                btnRenewLicense.Enabled = false;
                return;
            }

            int DefaultValidityLength = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.DefaultValidityLength;

            lblExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(DefaultValidityLength));

            lblLicenseFees.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.ClassFees.ToString();
            lblTotalFees.Text=((Convert.ToSingle(lblApplicationFees.Text))+Convert.ToSingle(lblLicenseFees.Text)).ToString();

            txtNotes.Text = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Notes;


            //check the license is not expired.

            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expired, it will expired on:" + clsFormat.DateToShort(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ExpirationDate),"Not allowed",MessageBoxButtons.OK,MessageBoxIcon.Error);

                btnRenewLicense.Enabled = false;
                return;

            }

            //check the license is active

            if((!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive))
            {
                MessageBox.Show("Selected License is not active, choose an active license:", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnRenewLicense.Enabled=false;
                return;
            }

            btnRenewLicense.Enabled = true;

        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to renew the License", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.RenewLicense(txtNotes.Text.Trim(),clsGlobal.CurrentUser.UserID);


            if(NewLicense==null)
            {
                MessageBox.Show("Failed to Renew the License=","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;

            lblRenewedLicenseID.Text=_NewLicenseID.ToString();

            MessageBox.Show("License Renewed Successfully with ID: "+ _NewLicenseID.ToString(),"License Issued",MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenewLicense.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
             this.Close();   
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);

            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();


        }
    }
}
