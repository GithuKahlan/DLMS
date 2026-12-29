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

namespace DLMS__Driving_License_Management_System.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            clsUser user = clsUser.FindByUsrNameAndPassword(txtusername.Text.Trim(), txtPassword.Text.Trim());


            if (user != null)
            {
              
                if(chkRemeberMe.Checked)
                {

                    //store username and password using Registrt we studied in course 20

                    clsGlobal.RememberUsernameAndPassword(txtusername.Text.Trim(),txtPassword.Text.Trim());
                }

                else
                {
                    //store empty username and password

                    clsGlobal.RememberUsernameAndPassword("","");
                }


                if(!user.IsActive)
                {
                    txtusername.Focus();
                    MessageBox.Show("Your account is not active, Contact your admin","Non Active UserAccount",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }

                clsGlobal.CurrentUser = user;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();

                this.Close();
            }

            else
            {
                txtusername.Focus();
                MessageBox.Show("Invalid Username/Password.","Wrong credintials",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
               
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void frmLogin_Load(object sender, EventArgs e)
        {

            string username="", password = "";

            // retrieving username and password using Registrt we studied in course 20
            if (clsGlobal.GetStoredCredential(ref username, ref password))
            {
                txtusername.Text = username;
                txtPassword.Text = password;
                chkRemeberMe.Checked = true;

            }

            else
                chkRemeberMe.Checked = false;

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkRemeberMe_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
