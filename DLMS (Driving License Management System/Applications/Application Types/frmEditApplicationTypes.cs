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

namespace DLMS__Driving_License_Management_System.Applications.Application_Types
{
    public partial class frmEditApplicationTypes : Form
    {

       private int _ApplicationTypeID = -1;
        private clsApplicationTypes _ApplicationTypes;
        public frmEditApplicationTypes(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID= ApplicationTypeID; ;

        }

        private void frmEditApplicationTypes_Load(object sender, EventArgs e)
        {


            lblID.Text= _ApplicationTypeID.ToString();
            _ApplicationTypes = clsApplicationTypes.Find(_ApplicationTypeID);
            if( _ApplicationTypes != null)
            {
                txtTitle.Text = _ApplicationTypes.ApplicationTypeTitle;
                txtFees.Text = _ApplicationTypes.ApplicationFees.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

          if(!this.ValidateChildren())
            {

                MessageBox.Show("Some fields are not valid, put the mouse over the red icon to see the error type", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ApplicationTypes.ApplicationTypeTitle = txtTitle.Text.Trim();
            _ApplicationTypes.ApplicationFees = Convert.ToSingle(txtFees.Text.Trim());

                if (_ApplicationTypes.Save())
                {

                  MessageBox.Show("Data Updated successfuly", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
            else
                MessageBox.Show("Error, Data is not saved","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title can not be empty");
             
            }

            else
            {
                errorProvider1.SetError(txtTitle, null);
            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees can not be empty");
                return;
            }

            else
            {
                errorProvider1.SetError(txtFees,null);
            }

            if(!clsValidation.IsNumber(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "invalid input");


            }
            else
            {
                errorProvider1.SetError(txtFees, null);
            }
        }







        private void txtFees_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
