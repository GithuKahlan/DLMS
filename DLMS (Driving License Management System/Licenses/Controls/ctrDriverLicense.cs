using DLMS_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DLMS__Driving_License_Management_System.Licenses.Local_Licenses.Controls;

using System.Windows.Forms;
using DLMS__Driving_License_Management_System.Licenses.International_Licenses;

namespace DLMS__Driving_License_Management_System.Licenses.Controls
{
    public partial class ctrDriverLicense : UserControl
    {

        private int _DriverID;
        private clsDriver _Driver;
        private DataTable _dtDriverLocalLicenseHistory;
        private DataTable _dtDriverInternationalLicenseHistory;


        public ctrDriverLicense()
        {
            InitializeComponent();
        }


        private void _LoadLocalLicenseInfo()
        {
           _dtDriverLocalLicenseHistory = clsDriver.GetLicenses(_DriverID);


            dgvLocalLicensesHistoryyy.DataSource= _dtDriverLocalLicenseHistory;
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistoryyy.Rows.Count.ToString();
            if(dgvLocalLicensesHistoryyy.Rows.Count > 0 )
            {
                dgvLocalLicensesHistoryyy.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicensesHistoryyy.Columns[0].Width =110;

                dgvLocalLicensesHistoryyy.Columns[1].HeaderText = "App.ID";
                dgvLocalLicensesHistoryyy.Columns[1].Width = 110;

                dgvLocalLicensesHistoryyy.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistoryyy.Columns[2].Width = 270;

                dgvLocalLicensesHistoryyy.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistoryyy.Columns[3].Width = 170;

                dgvLocalLicensesHistoryyy.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistoryyy.Columns[4].Width = 170;

                dgvLocalLicensesHistoryyy.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistoryyy.Columns[5].Width = 110;

            }

        }

        private void _LoadInternationalLicenseInfo()
        {
            _dtDriverInternationalLicenseHistory = clsDriver.GetInternationalLicenses(_DriverID);

            dgvInternationalLicensesHistory.DataSource= _dtDriverInternationalLicenseHistory;
            lblInternationalLicensesRecord.Text = dgvInternationalLicensesHistory.Rows.Count.ToString();

            if(dgvInternationalLicensesHistory.Rows.Count>0)
            {

                dgvInternationalLicensesHistory.Columns[0].HeaderText = "Int.License.ID";
                dgvInternationalLicensesHistory.Columns[0].Width = 160;

                dgvInternationalLicensesHistory.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicensesHistory.Columns[1].Width = 130;

                dgvInternationalLicensesHistory.Columns[2].HeaderText = "L.License ID";
                dgvInternationalLicensesHistory.Columns[2].Width = 130;

                dgvInternationalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicensesHistory.Columns[3].Width = 180;

                dgvInternationalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicensesHistory.Columns[4].Width = 180;

                dgvInternationalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicensesHistory.Columns[5].Width = 120;

            }


        }


        public void LoadInfo(int DriverID)
        {
            _DriverID=DriverID;
            _Driver = clsDriver.FindByDriverID(_DriverID);

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();

        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver=clsDriver.FindByPersonID(PersonID);

            if (_Driver != null)
            {
                _DriverID = _Driver.DriverID;
            }
            else
                _DriverID = -1;

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();



        }

    

        private void ShowLicenseInfoToolStripMenue_Click(object sender, EventArgs e)
        {
            int LicenseID=(int)dgvLocalLicensesHistoryyy.CurrentRow.Cells[0].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();

        }


        //is used when you want to reset the UserControl, for example, when changing or clearing the selected person.
        public void Clear() //Clear() is a built-in method of the DataTable class.
        {
            // I used ?. calls Clear()  to prevent a NullReferenceException if the tables have not been loaded yet.
           _dtDriverLocalLicenseHistory?.Clear();
            _dtDriverInternationalLicenseHistory?.Clear();
        }
        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {


            int InternationalLicenseID=(int)dgvInternationalLicensesHistory.CurrentRow.Cells[0].Value;
          frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);

          frm.ShowDialog();


        }

        private void ctrDriverLicense_Load(object sender, EventArgs e)
        {

        }
    }
}
