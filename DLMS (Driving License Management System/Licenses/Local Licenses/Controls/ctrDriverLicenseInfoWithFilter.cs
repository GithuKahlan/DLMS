using DLMS__Driving_License_Management_System.Applications.Local_Driving_License;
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

namespace DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls
{
    public partial class ctrDriverLicenseInfoWithFilter : UserControl
    {
        //Define a custome event handler delegate with parameters
        public event Action<int> OnLicenseSelected;

        //Created a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;

            if(handler != null)
            {
                handler(LicenseID);//Raise the event with the parameter
            }
        }   
        public ctrDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;  
            }

            set
            {
                _FilterEnabled = value;
                gpFilters.Enabled = _FilterEnabled;
            }
        }

        private int _LicenseID = -1;

        public int LicenseID
        {
            get { return ctrDriverLicenseInfo1.LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        {
            get { return ctrDriverLicenseInfo1.SelectedLicensInfo; }

        }

        public void LoadLicenseInfo(int LicenseID)
        {

            txtLicenseID.Text=LicenseID.ToString();
            ctrDriverLicenseInfo1.LoadInfo(LicenseID);
            _LicenseID = ctrDriverLicenseInfo1.LicenseID;

            if(OnLicenseSelected!= null&&FilterEnabled)
                //Raise The event with a parameter
                OnLicenseSelected(_LicenseID);

        }
     

       

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {

            //it allows only number and Enter button and Backspace button

            e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar); 


            //check if the user pressed button Enter (character code 13) 

            if(e.KeyChar==(char)13)
            {
                btnFind.PerformClick();
            }


        }

        private void ctrDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                //Here we do not continue because the form is not valid

                MessageBox.Show("Some filed are not valid!, Put the mouse over the red icon to see the erro type", "Validation Error");
                txtLicenseID.Focus();   
                return;
            }

            _LicenseID=int.Parse(txtLicenseID.Text);
            LoadLicenseInfo(_LicenseID);
        }

        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtLicenseID.Text.Trim()))
            {
                e.Cancel=true;
                errorProvider1.SetError(txtLicenseID, "This field is required!");
            }

            else
            {
                //e.Cancel=false
                errorProvider1.SetError(txtLicenseID, null);
            }
        }
    }
}
