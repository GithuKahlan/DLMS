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
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        private int _LocalApplicationID = -1;

        public frmLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
           
        }
        public frmLocalDrivingLicenseApplicationInfo(int LocalApplicationID)
        {
            InitializeComponent();
            _LocalApplicationID=LocalApplicationID;
        }

     

        private void ctrlDrivingLicenseApplicationInfo1_Load_1(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalApplicationID);


        }
    }
}
