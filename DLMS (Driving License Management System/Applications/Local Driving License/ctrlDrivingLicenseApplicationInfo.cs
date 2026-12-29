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

namespace DLMS__Driving_License_Management_System.Applications.Local_Driving_License
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        private int _LocalDrivingLicenseApplicationID=-1;

        private int _LicenseID;
        
        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        }

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

      

        public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication==null)
            {


             _ResetLocalDrivingLicenseApplicationInfo();

                MessageBox.Show("No Applicatioin With Application ID: " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }



       public void  LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            if( _LocalDrivingLicenseApplication==null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();

                MessageBox.Show("No Applicatioin With Application ID: " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



                return;
            }
            _FillLocalDrivingLicenseApplicationInfo();   

        }


        private void _FillLocalDrivingLicenseApplicationInfo()
        {

            _LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;

            _LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();


            //enable a link
            llShowLicenceInfo.Enabled = (_LicenseID != -1);

            lblLocalDrivingLicenseApplicationIDD.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedForr.Text = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName;
            lblPaassedTestss.Text = _LocalDrivingLicenseApplication.GetPassedTestCount().ToString()+"/3";

            ctrlApplicationBasicInfo2.LoadApplicationInfo(_LocalDrivingLicenseApplication.ApplicationID);

        }


        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            _LicenseID = -1;
            llShowLicenceInfo.Enabled = false;
            _LocalDrivingLicenseApplicationID = -1;
            ctrlApplicationBasicInfo2.ResetApplicationInfo();
            lblLocalDrivingLicenseApplicationIDD.Text = "[??????]";
            lblAppliedForr.Text = "[????]";
            lblPaassedTestss.Text = "[????]";
        

        }
    
        private void ctrDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }

     
        private void ctrlApplicationBasicInfo1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void ctrlDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {

        }

        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

           frmShowLicenseInfo frm =new frmShowLicenseInfo(_LicenseID);
            
            frm.ShowDialog();
        }



        private void ctrlApplicationBasicInfo2_Load(object sender, EventArgs e)
        {

        }
    }
}
