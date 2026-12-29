using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Licenses;
using DLMS__Driving_License_Management_System.Licenses.International_Licenses;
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

namespace DLMS__Driving_License_Management_System.Applications.International_License
{
    public partial class frmNewInternationalLicenseApplication : Form
    {

        private int _InternationalLicenseID = -1;

        private clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }


        private void ctrDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {

            /*1. Check whether the local license exists.
               2. Check whether it is Class 3.
               3. Check whether the driver already has an active international license.
               4. Check whether the local license is inactive.
               5. Enable the Issue button.
            */
            int SelectedLicenseID = obj;


            btnIssueLicense.Enabled = false; // I disabled the issueing button at the beginning istead or writing this line in every invalid condition below. And If it passed the conditions I enabled it again at the end

            lblLocalLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseInfo.Enabled = false;//Prevents displaying the previous international license

            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            _InternationalLicenseID = -1;  // Clears the previous international license ID so we don't accidentally use it for the newly selected driver.

            if (SelectedLicenseID == -1)
            {
                return;
            }
            //check the license class, person could not issue international license without having
            //normal license of class 3.

            if (ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Selected License Should be of class 3, select anohter one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

      


            //Check if Person already has an active international License

            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID);


            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("Person already has an active international licnese with ID =" + ActiveInternationalLicenseID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                llShowLicenseInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternationalLicenseID;
                return;

            }


            if (!ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The selected local license is inactive", "InActive", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnIssueLicense.Enabled = true;

         

        }




        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(1));// add one year
            lblFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

        }


      

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue the international License?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsInternationalLicense InternationalLicense = new clsInternationalLicense();

            //those are the information for the base application, becaues it inhirts form application, they are part of the sub class

            InternationalLicense.ApplicantPersonID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            InternationalLicense.CreatedByUserID=clsGlobal.CurrentUser.UserID;




            InternationalLicense.DriverID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);

            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if(!InternationalLicense.Save())
            {

                MessageBox.Show("Failed to Issue International License","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }



            lblApplicationID.Text= InternationalLicense.ApplicationID.ToString();
            _InternationalLicenseID= InternationalLicense.InternationalLicenseID;
            lblInternationalLicenseID.Text= InternationalLicense.InternationalLicenseID.ToString();
            MessageBox.Show("International License issued Successfully with ID:" + InternationalLicense.InternationalLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);


            btnIssueLicense.Enabled = false;
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;

            llShowLicenseInfo.Enabled = true;


        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);

            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();


        }


        private void frmNewInternationalLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
