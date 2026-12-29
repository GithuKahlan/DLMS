using DLMS__Driving_License_Management_System.Applications.Local_Driving_License;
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
using static DLMS_Business.clsLicense;

namespace DLMS__Driving_License_Management_System.Applications.Replace_Lost_Or_Damaged_License
{
    public partial class frmReplaceLostOrDamageLicenseApplication : Form
    {

        private int _NeweLicenseID = -1;

        public frmReplaceLostOrDamageLicenseApplication()
        {
            InitializeComponent();
        }


        private int _GetApplicationTypeID()
        {
            //this will decide which application type to use according to user selection

            if (rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;

            else
                return (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
        }


        private enIssueReason _GetIssueReason()
        {
            //this will decide which reason to issue a replacement for

            if (rbDamagedLicense.Checked)
                return enIssueReason.DamagedReplacement;

            else
                return enIssueReason.LostReplacement;

        }

        private void frmReplaceLostOrDamageLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text=clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;

            rbDamagedLicense.Checked = true;  //To select Damaged License as the default replacement option when the form opens

        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbDamagedLicense.Checked)
            {
                return;
            }
            lblTitle.Text = "Replacement for Damaged License";
            this.Text=lblTitle.Text;
            lblApplicationFees.Text=clsApplicationTypes.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbLostLicense.Checked)
            {
                return;
            }
            lblTitle.Text = "Replacement for Lost License";
            this.Text=lblTitle.Text;
            lblApplicationFees.Text = clsApplicationTypes.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void frmReplaceLostOrDamageLicenseApplication_Activated(object sender, EventArgs e)
        {

            ctrDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled=(SelectedLicenseID!=-1);

            if(SelectedLicenseID==-1)
            {
                btnIssueReplacement.Enabled = false;
                return;
            }

            //dont allow a replacement if is Active .
            if(!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not active, choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnIssueReplacement.Enabled = false;
                return;

            }

            btnIssueReplacement.Enabled=true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue a Replacement for the License?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.No)
            {

                return;
            }


            clsLicense NewLicense=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Replace(_GetIssueReason(),clsGlobal.CurrentUser.UserID);

            if(NewLicense==null)
            {
                MessageBox.Show("Fail to Issue a replacement for this License","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
               
                return;
            }


            lblApplicationID.Text=NewLicense.ApplicationID.ToString();
            _NeweLicenseID = NewLicense.LicenseID;
            
            lblRreplacedLicenseID.Text= _NeweLicenseID.ToString();

            MessageBox.Show("License Replaced successfully with ID: " + _NeweLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled=false;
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
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NeweLicenseID);
            frm.ShowDialog();

        }
    }
}
