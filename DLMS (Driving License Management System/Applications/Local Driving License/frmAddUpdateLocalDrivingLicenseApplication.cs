using DLMS__Driving_License_Management_System.GlobalClasses;
using DLMS__Driving_License_Management_System.People.Controls;
using DLMS_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLMS__Driving_License_Management_System.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {

        public enum enMode { AddNew=0, Update=1 };

        private enMode _Mode;
        private int _LocalApplicationID=-1;
        private int _SelectedPersonID=-1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int LocalApplicationID)
        {
          
            InitializeComponent();
        
            _Mode = enMode.Update;
            _LocalApplicationID = LocalApplicationID;            
        }



        private void _LoadData()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LocalApplicationID);


            if( _LocalDrivingLicenseApplication== null)
            {
                MessageBox.Show("No Application with ID"+ _LocalApplicationID," Application Not Found",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _SelectedPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);



            lblLocalApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDate.Text = clsFormat.DateToShort(_LocalDrivingLicenseApplication.ApplicationDate);
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);

            lblFees.Text= _LocalDrivingLicenseApplication.PaidFees.ToString();
           lblCreatedByUser.Text = clsUser.FindByUserID(_LocalDrivingLicenseApplication.CreatedByUserID).UserName;

        }


        private void _FillLicenseClassesInComoboBox()
        {

            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach(DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }




        }


        private void _FormTitle()
        {

            if (_Mode == enMode.Update)
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = lblTitle.Text;
            }

            else
                lblTitle.Text = "Add New Local Driving License Application";
                 this.Text = lblTitle.Text;



        }

        private void _ResetDefualtValues()
        {

            _FillLicenseClassesInComoboBox();

            _FormTitle();

            if (_Mode==enMode.AddNew)
            {
                _LocalDrivingLicenseApplication=new clsLocalDrivingLicenseApplication();

                ctrlPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                cbLicenseClass.SelectedIndex = 2;
                lblFees.Text=clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                lblDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;


            }

            else
            {
                _LoadData();


            }


        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            _ResetDefualtValues();

        }

        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {

          if (ctrlPersonCardWithFilter1.PersonID != -1)
          {
             _SelectedPersonID = ctrlPersonCardWithFilter1.PersonID;

                btnSave.Enabled = true;
            tpApplicationInfo.Enabled = true;
            tcApplicationInfo.SelectedTab = tpApplicationInfo;
          }          
            else
          {
                
              MessageBox.Show("Please Select A person","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
                
          }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            // before we save we need to check two things 1- if that person already has a License with the same class and 2- checkif he already has an active application of the same class type

            int LicenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;

            _SelectedPersonID = ctrlPersonCardWithFilter1.PersonID;

            int ActiveApplicationID = clsApplication.GetActiveApplicationID(_SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClassID); // we selected NewDriving because we need to check for the active driving license application c



            //check if ]that person already has an active application for the same class type

            if (ActiveApplicationID != -1 && ActiveApplicationID != _LocalDrivingLicenseApplication.ApplicationID) // so if it does not return -1 so that person has an active application for the same selected class// and if the user did go to edit but did not change the class and pressed save it must allow the saving not reject it because there is still no dublicate class// if (139 != -1 && 139 != 139) true& false= false so the erro not appear becaues the user pressed save for the same applicationID without editing the class.
            {

                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus(); 
                return;
            }


            //check if user already have issued license of the same driving  class
            
            if(clsLicense.IsLicenseExistByPersonID(ctrlPersonCardWithFilter1.PersonID, LicenseClassID))
            {

                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                cbLicenseClass.Focus();
                return;

            }



            _LocalDrivingLicenseApplication.ApplicantPersonID=ctrlPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.ApplicationDate=DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1; // class Type= NewDrivingLicense

            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.PaidFees = Convert.ToSingle(lblFees.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID=clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;


            if(_LocalDrivingLicenseApplication.Save())
            {
                lblLocalApplicationID.Text= _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();

                _Mode = enMode.Update;

                _FormTitle();// After adding successfully, the application now exists. so title should be changed to Update
                ctrlPersonCardWithFilter1.FilterEnabled = false; // this one is for good practice so after we save the filter is disabled so it Prevents changing the applicant after the application has been created

                _LocalApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;// it is not importatn but if we need to use here or there


                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }

  

        private void ctrlPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
