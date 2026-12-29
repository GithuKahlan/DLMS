using DLMS__Driving_License_Management_System.Licenses;
using DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls;
using DLMS__Driving_License_Management_System.Tests;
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
    public partial class frmListLocalDrivingLicenseApplication : Form
    {

        private DataTable _dtAllLocalDrivingLicenseApplications;
        public frmListLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }


        private void frmListLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();

            dgvLocalDrivingLicenseApplications.DataSource= _dtAllLocalDrivingLicenseApplications;

            lblRecords.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

            if(dgvLocalDrivingLicenseApplications.Rows.Count>0)
            {

                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width =300 ;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No";
                dgvLocalDrivingLicenseApplications.Columns[2].Width =150 ;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width =350 ;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width =170;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Test";
                dgvLocalDrivingLicenseApplications.Columns[5].Width =150;

            }

            cbFilterBy.SelectedIndex = 0;

        }



        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            lblRecords.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 

            switch (cbFilterBy.Text)
            {
                case "L.D.L.AppID":

                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Status":
                    FilterColumn = "Status";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {

                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lblRecords.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();
                return;

            }

            // National no is treated as string since it can be combined with letters and numbers ex. N10

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                //in this case we deal with integer not string.
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecords.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

        }



        private void showApplicationDetailstoolStripMenuItem1_Click(object sender, EventArgs e)
        {
              
        
              int LocalApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmLocalDrivingLicenseApplicationInfo frm=new frmLocalDrivingLicenseApplicationInfo(LocalApplicationID);
            frm.ShowDialog();

            frmListLocalDrivingLicenseApplication_Load(null, null);



        }

        private void edittoolStripMenuItem1_Click(object sender, EventArgs e)
        {

            int LocalApplicationID= (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;


            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication(LocalApplicationID);

            frm.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);



        }
       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();

            frmListLocalDrivingLicenseApplication_Load(null, null);
        }
        private void DeleteApplicationtoolStripMenuItem1_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure that you want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int applicationId = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;


            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(applicationId);


          
            if (localDrivingLicenseApplication != null)
            {

                if (localDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    frmListLocalDrivingLicenseApplication_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Applicaton not found", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void CancelApplicationtoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure that you want to Cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int applicationId = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(applicationId);




            if (localDrivingLicenseApplication != null)
            {

                if (localDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Cancelled Successfully", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmListLocalDrivingLicenseApplication_Load(null, null);

                }

                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            int applicationId = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(applicationId);

            int TotalPassedTest = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;
            bool LicenseExists = localDrivingLicenseApplication.IsLicenseIssued();

            //Enabled only if person passed all tests and Does not have license and if only the application is new( if application is canceled or completed the issuing can not be done). 
            issueDrivingLicenseFirstTimetoolStripMenuItem1.Enabled=(TotalPassedTest==3)&& !LicenseExists&&(localDrivingLicenseApplication.ApplicationStatus==clsApplication.enApplicationStatus.New);

            //Enabled only when license Exists. 
            ShowLicensetoolStripMenuItem1.Enabled=LicenseExists;

            //when License does not exists yet and the application is new
            edittoolStripMenuItem1.Enabled = !LicenseExists && (localDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            //We only cancel the applications with status=new.
            CancelApplicationtoolStripMenuItem1.Enabled = (localDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);


            //We only allow delete incase the application status is new not complete or Cancelled.
            DeleteApplicationtoolStripMenuItem1.Enabled= (localDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);



            //Enable Disable Schedule menue and it's sub menue
            bool PassedVisionTest= localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool PassWrittenTest=localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassStreetTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            ScheduleTesttoolStripMenuItem1.Enabled =(!PassedVisionTest||!PassWrittenTest||!PassStreetTest)&& (localDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);


            if(ScheduleTesttoolStripMenuItem1.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.

                ScheuleVisionTesttoolStripMenuItem1.Enabled=!PassedVisionTest;


                ScheuleWrittenTesttoolStripMenuItem1.Enabled = PassedVisionTest && !PassWrittenTest;
                
                ScheuleStreetTesttoolStripMenuItem1.Enabled=PassedVisionTest&& PassWrittenTest&&!PassStreetTest;

            }

        }


        private void _ScheduleTest(clsTestType.enTestType testType)
        {   
            int LocalDrivingLicenseApplicationID=(int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            
            frmListTestAppointments frm=new frmListTestAppointments(LocalDrivingLicenseApplicationID, testType);

            frm.ShowDialog();

            frmListLocalDrivingLicenseApplication_Load(null, null);

        }
        private void ScheduleTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {





        }
        private void ScheuleVisionTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.VisionTest);

        }

        private void ScheuleWrittenTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.WrittenTest);

        }

        private void ScheuleStreetTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.StreetTest);

        }

        private void issueDrivingLicenseFirstTimetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            frmIssueDriverLicenseFirstTime frm=new frmIssueDriverLicenseFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();


            frmListLocalDrivingLicenseApplication_Load(null,null);


        }

        private void ShowLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!","No License",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
        }

        private void ShowPersonLicenseHistorytoolStripMenuItem1_Click(object sender, EventArgs e)
        {

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);


            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDrivingLicenseApplication.ApplicantPersonID);

                frm.ShowDialog();

        }

    

      
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
          

            if (cbFilterBy.Text == "L.D.L.AppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {

        }

        private void dgvLocalDrivingLicenseApplications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
