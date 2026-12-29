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

namespace DLMS__Driving_License_Management_System.Users
{
    public partial class frmChangePassword : Form
    {

        private int _UserID;
        private clsUser _User;
      
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;

        }

       private void _ResetDefaultValues()
        {
            txtCurrentPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtNewPassword.Text = "";
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            this.Text = "Change Password";
            _ResetDefaultValues();

            _User = clsUser.FindByUserID(_UserID);

            if (_User==null)
            {
                MessageBox.Show("User with ID:" + _UserID + "Does not exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                return;
            }


            ctrlUserCard1.LoadUserInfo(_UserID);
        }


      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtCurrentPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Currneet Password can not be blank");
                return;
            }

            else
            {
                errorProvider1.SetError(txtCurrentPassword, null);
            };


            if (_User.Password != txtCurrentPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Current Password is Wrong");
                return;

            }

            else
            {
                errorProvider1.SetError(txtCurrentPassword, null);
            }
        }

    

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(txtNewPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "New Password can not be blank");
                return;
            }

            else
            {
                errorProvider1.SetError(txtNewPassword, null);
            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {



            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Cofirmation Password can not be blank");
                return;
            }

            else
            {
                errorProvider1.SetError(txtNewPassword, null);
            }

            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match new Password");
                return;
            }

            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Here we dont continue becuase the form is not valid

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are not valid, hover the mouse over each the red icon to see the the error Cause", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _User.Password = txtNewPassword.Text.Trim();

            if(_User.Save())
            {
                MessageBox.Show("Password Change Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _ResetDefaultValues();
                
            }

            else
            {
                MessageBox.Show("Password did not change", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
    }
}
