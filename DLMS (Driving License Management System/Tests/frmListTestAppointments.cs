using DLMS__Driving_License_Management_System.Properties;
using DLMS_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DLMS_Business.clsTestType;
using static System.Net.Mime.MediaTypeNames;

namespace DLMS__Driving_License_Management_System.Tests
{
    public partial class frmListTestAppointments : Form
    {

        private int _localDrivingLicenseApplicationID;
        private clsTestType.enTestType _testType = clsTestType.enTestType.VisionTest;

        private DataTable _dtLicenseTestAppointments;


        public frmListTestAppointments(int LocalDrivingLiecensApplication, clsTestType.enTestType testType)
        {
            InitializeComponent();

            _localDrivingLicenseApplicationID = LocalDrivingLiecensApplication;
            _testType = testType;

        }




        private void TitelAndImageChange()
        {

            if (_testType == enTestType.VisionTest)
            {
                lblTitle.Text = "Vision Test";
                this.Text = lblTitle.Text;
                pbTestTypeImage.Image = Resources.Vision_512;
            }

            else if (_testType == enTestType.WrittenTest)
            {
                lblTitle.Text = "Written Test";
                this.Text = lblTitle.Text;
                pbTestTypeImage.Image = Resources.Written_Test_512;
            }

            else
            {
                lblTitle.Text = "Street Test";
                this.Text = lblTitle.Text;
                pbTestTypeImage.Image = Resources.driving_test_512;
            }

        }
        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            TitelAndImageChange();

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_localDrivingLicenseApplicationID);

            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_localDrivingLicenseApplicationID, _testType);

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecords.Text = dgvLicenseTestAppointments.Rows.Count.ToString();


            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {

                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 150;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 200;


                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 150;


                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 100;
            }

        }


        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {

            /*before opening the scheduling form, you must check:
                 1. Active appointment: Does the applicant already have an active appointment for this test type? If yes, reject.
                 2.  Has the applicant taken this test before && passed so we reject but if not we call the form                
                 4. Open the scheduling form and refresh the appointment list after closing it.
            */

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_localDrivingLicenseApplicationID);


            if(localDrivingLicenseApplication == null )
            {
                MessageBox.Show("Application not existed", "Not Existed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_testType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, you cannot add new appointment", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


           // Has the applicant taken this test before && passed so we reject but if not we call the form

            clsTest LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(_testType);
            if (LastTest != null && LastTest.TestResult==true)
            {
                MessageBox.Show("Person Already passed this test before, you can only take retake failed test", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                
            }

            // frmScheduleTest >> Schedules an appointment for an application

            frmScheduleTest frm1 = new frmScheduleTest(_localDrivingLicenseApplicationID, _testType);
            frm1.ShowDialog();

            frmListTestAppointments_Load(null, null);
              
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;

            frmScheduleTest frm1 = new frmScheduleTest(_localDrivingLicenseApplicationID, _testType, TestAppointmentID);
            frm1.ShowDialog();

            frmListTestAppointments_Load(null, null);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;

            //frmTakeTest >> Records a test result for a specific appointment.

            frmTakeTest frm1 = new frmTakeTest(TestAppointmentID, _testType);// here I do not send the localapplicationId Because the TestAppointmentID already identifies an appointment that contains the LocalDrivingLicenseApplicationID.
            frm1.ShowDialog();

            frmListTestAppointments_Load(null,null);    



        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
