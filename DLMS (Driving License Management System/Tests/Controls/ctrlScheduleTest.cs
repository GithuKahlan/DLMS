using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.Properties;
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
using static System.Net.Mime.MediaTypeNames;

namespace DLMS__Driving_License_Management_System.Tests.Controls
{
    public partial class ctrlScheduleTest : UserControl
    {

        public enum enMode {AddNew=0,Update=1 }
        private enMode _Mode=enMode.AddNew;

        public enum enCreationMode { FirstTimeSchedule=0,RetakeTestScheule=1}

        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;


        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _localDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID = -1;
       
        

        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }

            set 
            {

                _TestTypeID = value;

                switch (_TestTypeID)
                {

                    case clsTestType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestTypeImage.Image = Resources.Vision_512;
                            break;
                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestTypeImage.Image = Resources.Written_Test_512;
                            break;
                        }

                    case clsTestType.enTestType.StreetTest:
                       { 
                        gbTestType.Text = "Street Test";
                            pbTestTypeImage.Image = Resources.driving_test_512;
                        break;

                       }

                }
                          
            
            }
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID, int AppointmentID=-1)
        {

            //if no appointment id this means AddNew mode otherwise it's update mode.
            if (AppointmentID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;

            _localDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID= AppointmentID;  
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_localDrivingLicenseApplicationID);

     


            if (_LocalDrivingLicenseApplication== null)
            {

                MessageBox.Show("Error: No Local Driving License Application with ID: " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;

            }

            //decide if the createion mode is retake test or not based if the person attended this test before


            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_TestTypeID))
                _CreationMode = enCreationMode.RetakeTestScheule;

            else
                _CreationMode = enCreationMode.FirstTimeSchedule;



            if(_CreationMode==enCreationMode.RetakeTestScheule)
            {
                lblRetakeFees.Text=clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();
                gbRetakeTest.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeID.Text = "0";
            }

            else
            {
                gbRetakeTest.Enabled = false;
                lblTitle.Text = "Schedule Test";
                lblRetakeFees.Text = "0";
                lblRetakeID.Text = "N/A";
            }

            lblLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblFullName.Text = _LocalDrivingLicenseApplication.PersonFullName;

            //this will show the trials for this test before  

            lblTrial.Text= _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();
            

            if(_Mode==enMode.AddNew)
            {
                lblFees.Text=clsTestType.Find(_TestTypeID).Fees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRetakeID.Text = "N/A";
                _TestAppointment=new clsTestAppointment();
            }

            // if the mode is update we need to check if the there is an appointment by calling the _LoadTestAppointmentData method
            else
            {
               
                if (!_LoadTestAppointmentData())
                    return;
            }

            


            lblTotalFees.Text=(Convert.ToSingle(lblFees.Text)+ Convert.ToSingle(lblRetakeFees.Text)).ToString();


            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePrviousTestConstraint())
                return;


        }



        private bool _HandleActiveTestAppointmentConstraint()
        {

            if(_Mode==enMode.AddNew && clsLocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_localDrivingLicenseApplicationID, _TestTypeID))
            {
                lblUserMessage.Text = "Person Already has an Active appointment for this test";
                btnSave.Enabled = false;    
                dtpTestDate.Enabled = false;
                return false;

            }

            return true;
        }




        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);


           if(_TestAppointment==null)
            {

                MessageBox.Show("Error: No Appointment with ID: " + _TestAppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnSave.Enabled = false;
                return false;
            }

           lblFees.Text= _TestAppointment.PaidFees.ToString();

            //we compare the current date with the appointment date to set the min date.
            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0) // is Date1 earlier than Date2?? example: Today is 15 Dec and AppointmentDate is 20 Dec(Futur)
                dtpTestDate.MinDate = DateTime.Now; // Earliest selectable date = 15 Dec

            // Date1 equal or not earlier than Date2. Example: Today is 15 Dec and AppointmentDate is 10 Dec (Past)
            else
                dtpTestDate.MinDate = _TestAppointment.AppointmentDate;  // Earliest selectable date = 10 Dec


            dtpTestDate.Value= _TestAppointment.AppointmentDate;



            if(_TestAppointment.RetakeTestApplicationID==-1)
            {
                lblRetakeFees.Text = "0";
                lblRetakeID.Text = "N/A";
            }


            else
            {
                lblRetakeFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTest.Enabled = true;

                lblTitle.Text = "Schedule Retake Test";
                lblRetakeID.Text= _TestAppointment.RetakeTestApplicationID.ToString();
            }

            return true;

        }

        private bool _HandleAppointmentLockedConstraint()
        {

            //if appointment is locked that means the person already sat for this test
            //we cannot update locked appointment

            if(_TestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person already sat for the test, appointment locked.";
                dtpTestDate.Enabled = false;
                btnSave.Enabled = false;
                return false;


            }

            else
                lblUserMessage.Visible = false;

                return true;
        }


        private bool _HandlePrviousTestConstraint()
        {
            //we need to make sure that this person passed the prvious required test before apply to the new test.
            //person cannno apply for written test unless s/he passes the vision test.
            //person cannot apply for street test unless s/he passes the written test.


            switch(TestTypeID)
            {

                case clsTestType.enTestType.VisionTest:
                    // in this case no required previous test to pass. 
                   lblUserMessage.Visible = false;
                    return true;
                
                case clsTestType.enTestType.WrittenTest:
                    //Written Test, you cannot schedule it before person passes the vision test.
                    // we check if pass visiontest 1.

                    if(!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest))
                    {

                        lblUserMessage.Text = "Cannot Schedule, Vision Test Should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled= false;
                        return false;
                    }

                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                    }

                    return true;


                case clsTestType.enTestType.StreetTest:

                    //Street Test, you cannot schedule it before passes the written test

                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest))
                    {

                        lblUserMessage.Text = "Cannot Schedule, Written Test Should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;


                    }

                    else
                    {

                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;

                    }
                    return true;
            }

            return true;
        }



        // This Validation is that a written test date can not be before the VisionTest and street test date can not be before written test or vision test dates
        private bool _HandleTestDateConstraint()
        {

            // Vision Test has no required previous test.
            if (_TestTypeID == clsTestType.enTestType.VisionTest)
                return true;



            // Retrieve the previous Vision Test.
            clsTest VisionTest = _LocalDrivingLicenseApplication.GetLastTestPerTestType(clsTestType.enTestType.VisionTest);

            //Written and Street Tests cannot be before the Vision Test.
            if(VisionTest!=null && dtpTestDate.Value.Date<= VisionTest.TestAppointmentInfo.AppointmentDate.Date)// It checks whether the newly selected test date is earlier than the previous Vision Test date, ignoring the time.
            {
                MessageBox.Show("The test must be scheduled after the previous test date", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }


            //// Street Test date cannot be before the Written Test.
            
            if(_TestTypeID==clsTestType.enTestType.StreetTest)
            {
                clsTest WrittenTest = _LocalDrivingLicenseApplication.GetLastTestPerTestType(clsTestType.enTestType.WrittenTest);


                if(WrittenTest!=null&& dtpTestDate.Value.Date<=WrittenTest.TestAppointmentInfo.AppointmentDate.Date)
                {


                    MessageBox.Show("The test must be scheduled after the previous test date", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;

                }



            }

            return true;


        }

        private bool _HandleRetakeApplication()
        {
            // this will decide to create a seperate application for retake test or not.
            // and will create it if needed, then it will link it to the appointment.


            if(_Mode==enMode.AddNew && _CreationMode==enCreationMode.RetakeTestScheule)
            {
                //incase nthe mode is add new and creation mode is retake test, we should create a sperate application for it.
                // then we link it with the appointment


                //First create Application

                clsApplication Application=new clsApplication();    
                Application.ApplicantPersonID= _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationStatus=clsApplication.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                Application.CreatedByUserID=clsGlobal.CurrentUser.UserID;   

                if(!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Failed to Created application","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);

                    return false;

                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID; // the ApplicationID comes after the Save();

            }

            return true;


        }
      

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

     
      
        private void btnSave_Click_1(object sender, EventArgs e)
        {

            if (!_HandleTestDateConstraint())
                return;

            if (!_HandleRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpTestDate.Value;
            _TestAppointment.PaidFees = Convert.ToSingle(lblFees.Text);
            _TestAppointment.CreatedByUserID=clsGlobal.CurrentUser.UserID;


            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.FindForm()?.Close();
            }
            else
                MessageBox.Show("Erro: Data is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
