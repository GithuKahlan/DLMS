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
    public partial class frmScheduleTest : Form
    {

        private int _localDrivingLicenseID=-1;
        private clsTestType.enTestType _testType=clsTestType.enTestType.VisionTest;
        private int _TestAppointmentID = -1;
    
        public frmScheduleTest(int localDrivingLicenseID, clsTestType.enTestType testType, int TestAppointmentID=-1)
        {

            InitializeComponent();
            _localDrivingLicenseID = localDrivingLicenseID;
            _testType = testType;
            _TestAppointmentID=TestAppointmentID;


        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
           ctrlScheduleTest1.TestTypeID = _testType;

           ctrlScheduleTest1.LoadInfo(_localDrivingLicenseID, _TestAppointmentID);
        }

        private void ctrlScheduleTest1_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlScheduleTest1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
