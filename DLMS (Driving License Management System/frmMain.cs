using DLMS__Driving_License_Management_System.Applications.Application_Types;
using DLMS__Driving_License_Management_System.Applications.International_License;
using DLMS__Driving_License_Management_System.Applications.Local_Driving_License;
using DLMS__Driving_License_Management_System.Applications.Release_Detained_License;
using DLMS__Driving_License_Management_System.Applications.Renew_Local_License;
using DLMS__Driving_License_Management_System.Applications.Replace_Lost_Or_Damaged_License;
using DLMS__Driving_License_Management_System.Drivers;
using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Licenses.Detain_License;
using DLMS__Driving_License_Management_System.Login;
using DLMS__Driving_License_Management_System.People;
using DLMS__Driving_License_Management_System.Tests.Test_Types;
using DLMS__Driving_License_Management_System.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DLMS__Driving_License_Management_System
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();

        }

     
        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();

        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID); 
            frm.ShowDialog();
            
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm= new frmListApplicationTypes();
            frm.ShowDialog();
        }

        private void manageTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestTypes frm=new frmListTestTypes();
            frm.ShowDialog();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void LocalLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void ManageLocalDrivingLicenseApplicationtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm = new frmListLocalDrivingLicenseApplication();
            frm.ShowDialog();

        }

        private void ManageInternationalLicenseApplicationtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListInternatioalLicenseApplications frm=new frmListInternatioalLicenseApplications();
            frm.ShowDialog();

        }

        private void InternationalLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm=new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void RenewDrivingLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm=new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void ReplacementForLostOrDamageLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamageLicenseApplication frm=new frmReplaceLostOrDamageLicenseApplication();    
            frm.ShowDialog();

        }

        private void ReleaseDetainedDrivingLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm=new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();

        }

        private void RetakeTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm=new frmListLocalDrivingLicenseApplication();
            frm.ShowDialog();

        }

        

        private void ManageDetainedLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {

            frmListDetainedLicenses frm=new frmListDetainedLicenses();
            frm.ShowDialog();

        }

        private void DetainLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm=new frmDetainLicenseApplication();
            frm.ShowDialog();

        }

        private void RealseDetainedLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm= new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();

        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm=new frmListDrivers();
            frm.ShowDialog();
        }
    }
}
