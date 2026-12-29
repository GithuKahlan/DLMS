using DLMS__Driving_License_Management_System.Applications.International_License;
using DLMS__Driving_License_Management_System.Licenses;
using DLMS__Driving_License_Management_System.People;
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

namespace DLMS__Driving_License_Management_System.Drivers
{
    public partial class frmListDrivers : Form
    {
        private DataTable _dtAllDrivers;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;

            _dtAllDrivers=clsDriver.GetAllDrivers();

            dgvDriver.DataSource = _dtAllDrivers;

            lblRecordsCount.Text = dgvDriver.Rows.Count.ToString();


            if (dgvDriver.Rows.Count > 0 )
            {
                dgvDriver.Columns[0].HeaderText = "Driver ID";
                dgvDriver.Columns[0].Width =120;

                dgvDriver.Columns[1].HeaderText = "Person ID";
                dgvDriver.Columns[1].Width =120;

                dgvDriver.Columns[2].HeaderText = "National No.";
                dgvDriver.Columns[2].Width =140;

                dgvDriver.Columns[3].HeaderText = "Full Name";
                dgvDriver.Columns[3].Width =320;

                dgvDriver.Columns[4].HeaderText = "Date";
                dgvDriver.Columns[4].Width =170;

                dgvDriver.Columns[5].HeaderText = "Active Licenses";
                dgvDriver.Columns[5].Width =150;


            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text !="None");


            if(cbFilterBy.Text=="None")
            {
                txtFilterValue.Enabled = false;
            }

            else
                txtFilterValue.Enabled=true;

            txtFilterValue.Text = "";
            txtFilterValue.Focus();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map selected Filter to real column name

            switch(cbFilterBy.Text)
            {

                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the Filterrs in case nothing selected or filer value contains nothing

            if(txtFilterValue.Text.Trim()==""||FilterColumn=="None")
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text=dgvDriver.Rows.Count.ToString();
                return;
            }

            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                //in this case we deal only with numbers
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}]LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());


            lblRecordsCount.Text = _dtAllDrivers.DefaultView.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow numbers incase Person ID and Driver ID

            if (cbFilterBy.Text == "Driver ID"||cbFilterBy.Text=="Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar)&& !Char.IsControl(e.KeyChar);
            }

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDriver.CurrentRow.Cells[1].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();   
            //refresh
            frmListDrivers_Load(null, null);

        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm=new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            frmListDrivers_Load(null, null);

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDriver.CurrentRow.Cells[1].Value;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();

        }
    }
}
