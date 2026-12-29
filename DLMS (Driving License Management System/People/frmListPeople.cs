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


namespace DLMS__Driving_License_Management_System.People
{
    public partial class frmListPeople : Form
    {


        private static DataTable _dtAllPeople= clsPerson.GetAllPeople();

        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "DateOfBirth", "CountryName", "Phone", "Email");

        public frmListPeople()
        {
            InitializeComponent();
        }


        private void _RefreshPeoplList()
        {
            _dtAllPeople = clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "Gendor", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");

            dgvPeople.DataSource = _dtPeople;
            lblRecordsCount.Text = dgvPeople.Rows.Count.ToString();
        }
        private void frmListPeople_Load(object sender, EventArgs e)
        {
      
            dgvPeople.DataSource= _dtPeople;
            lblRecordsCount.Text= dgvPeople.Rows.Count.ToString();

     

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if(cbFilterBy.Text== "None")
            {
                txtFilterValue.Visible = false;
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsCount.Text=dgvPeople.Rows.Count.ToString();
            }

            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm=new frmAddUpdatePerson();
            frm.ShowDialog();
            _RefreshPeoplList();

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID=(int)dgvPeople.CurrentRow.Cells[0].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();

        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.ShowDialog();
            _RefreshPeoplList();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            frmAddUpdatePerson frm = new frmAddUpdatePerson(PersonID);
            frm.ShowDialog();

            _RefreshPeoplList();




        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete Person [" + PersonID + "]?",
                        "Confirm Delete",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question) == DialogResult.OK)

            if (clsPerson.DeletePerson(PersonID))
            {
                MessageBox.Show("Deleted Successfully","Successful",MessageBoxButtons.OK,MessageBoxIcon.Information);


                    _RefreshPeoplList();
                }
            else
            {
                MessageBox.Show("Person was not deleted due to data linked to it.", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }



        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string filterColumn = cbFilterBy.Text;

            // Reset filter if search box is empty
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()))
            {
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsCount.Text=dgvPeople.Rows.Count.ToString();
                return;
            }


            switch (filterColumn)
            {
                case "Person ID":
                    filterColumn = "PersonID";
                    break;

                case "National No":
                    filterColumn = "NationalNo";
                    break;

                case "First Name":
                    filterColumn = "FirstName";
                    break;

                case "Second Name":
                    filterColumn = "SecondName";
                    break;

                case "Third Name":
                    filterColumn = "ThirdName";
                    break;

                case "Last Name":
                    filterColumn = "LastName";
                    break;

                case "Nationality":
                    filterColumn = "CountryName"; // adjust to match your DataTable column name
                    break;

                default:
                    filterColumn = cbFilterBy.Text;
                    break;
            }


            // Handle integer search for PersonID

            if (filterColumn == "PersonID" || filterColumn == "NationalityCountryID" || filterColumn == "Gendor")
            {
                // Convert integer columns to string dynamically so LIKE operator works without crashing
                _dtPeople.DefaultView.RowFilter = $"CONVERT([{filterColumn}], 'System.String') LIKE '{txtFilterValue.Text.Trim()}%'";
            }
            else
            {
                // Regular string columns
                _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] LIKE '{txtFilterValue.Text.Trim()}%'";
            }


            lblRecordsCount.Text = dgvPeople.Rows.Count.ToString();


            }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (cbFilterBy.Text == "PersonID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
    }




