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

namespace DLMS__Driving_License_Management_System.Tests
{
    public partial class frmTakeTest : Form
    {

        private int _AppointmentID;
        private clsTestType.enTestType _TestType;


        private int _TestID = -1;

        private clsTest _Test;


   
        public frmTakeTest(int AppointmentID, clsTestType.enTestType TestType)
        {
            InitializeComponent();

            _AppointmentID = AppointmentID;
            _TestType = TestType;
        }


        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.TestTypeID = _TestType;

            ctrlScheduledTest1.LoadInfo(_AppointmentID);


          

            if(ctrlScheduledTest1.TestAppointmentID==-1)
              btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

           _TestID = ctrlScheduledTest1.TestID;

            if (_TestID != -1)
            {
                _Test = clsTest.Find(_TestID);

                if (_Test.TestResult)
                    rdPass.Checked = true;
                else
                    rdFail.Checked = true;
                txtNotes.Text = _Test.Notes;


                lblUserMessage.Visible = true;
                rdFail.Enabled = false;
                rdPass.Enabled = false;

                btnSave.Enabled = false;

            }

            else
                _Test = new clsTest();

        }



        private void btnSave_Click(object sender, EventArgs e)
        {

            // This validation ensures that the user cannot save a Pass or Fail result
            // if the test appointment date is still in the future.

            clsTestAppointment Appointment = clsTestAppointment.Find(_AppointmentID);
            if (Appointment == null)
                return;

            if (Appointment.AppointmentDate.Date > DateTime.Today)
            {
                MessageBox.Show("You cannot take the test befor its scheduled date", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            if (MessageBox.Show("Are you sure you want to Save? After that you cannot change the Pass/Fail result after you save?.","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.No)
            {
                return;
            }

            _Test.TestAppointmentID= _AppointmentID;
            _Test.TestResult = rdPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                this.Close();
            }

            else
                MessageBox.Show("Error: Data Is not Saved Succefully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlScheduledTest1_Load(object sender, EventArgs e)
        {

        }
    }
}
