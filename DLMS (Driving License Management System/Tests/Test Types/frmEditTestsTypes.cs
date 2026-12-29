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

namespace DLMS__Driving_License_Management_System.Tests.Test_Types
{
    public partial class frmEditTestsTypes : Form
    {

        private clsTestType _TestType;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        public frmEditTestsTypes(clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void frmEditTestsTypes_Load(object sender, EventArgs e)
        {
            _TestType = clsTestType.Find(_TestTypeID);

            
            if(_TestType != null)
            {

                lblID.Text = ((int)_TestTypeID).ToString();
                txtTitle.Text = _TestType.TestTitle.ToString();
                txtDescription.Text = _TestType.Description.ToString();
                txtFees.Text = _TestType.Fees.ToString();

            }

            else
            {
                MessageBox.Show("Could not find Test Type with Id:" + _TestTypeID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are not valid, hover over the red sign to read the error type", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TestType.TestTitle = txtTitle.Text.Trim();
            _TestType.Description=txtDescription.Text.Trim();
            _TestType.Fees=Convert.ToSingle(txtFees.Text);


            if(_TestType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
                MessageBox.Show("Error: Data is not Saved Successfully.","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);




        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title cannot be empty!");

            }

            else
            {
                errorProvider1.SetError(txtTitle, null);

            };

        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescription,"Description cannot be empty");
            }
            else
            {
                errorProvider1.SetError(txtDescription,null);
            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty (txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees cannot be empty");
                return;
            }

            else
            {
                errorProvider1.SetError(txtFees, null);
            }

            if(!clsValidation.IsNumber(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid Number");
            }
            else
            {
                errorProvider1.SetError (txtFees, null);
            }

        }

        private void txtFees_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
