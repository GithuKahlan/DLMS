using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLMS__Driving_License_Management_System.Licenses.Detain_License
{
    public partial class frmDetainLicenseApplication : Form
    {
        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;
        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {


            //  This ensures the fine fees pass validation before conversion.
            if (!this.ValidateChildren())
                return;

            if (MessageBox.Show("Are you sure you want to detain this license?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            _DetainID=ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text),clsGlobal.CurrentUser.UserID);

            if(_DetainID==-1)
            {
             
                MessageBox.Show("Failed to Detain License","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text= _DetainID.ToString();
            MessageBox.Show("Licenes Detained Successfully with ID:" + _DetainID.ToString(), "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnDetain.Enabled = false;


            lblDetainDate.Text=clsFormat.DateToShort(DateTime.Now);
            ctrDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            llShowLicenseInfo.Enabled = true;


        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {

            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

        }


        private void ctrDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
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
                btnDetain.Enabled = false;
                return;
            }

            //To make sure the Licesne is not detained already.

            if(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License is already detained", "Already detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                return;
            }

            txtFineFees.Focus();
            btnDetain.Enabled = true;

        }

        private void frmDetainLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm=new frmShowPersonLicenseHistory(ctrDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();

        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {


            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty");
                return;
            }

            else
            {
                errorProvider1.SetError(txtFineFees, null);
            };

            if(!clsValidation.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid number");

            }

            else
            {
                errorProvider1.SetError(txtFineFees, null);

            }
        }

    }
}
