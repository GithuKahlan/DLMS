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

namespace DLMS__Driving_License_Management_System.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        //define a custome event hanlder delgate with paremeters

        public event Action<int> OnPersonSelected;

        // create a protected method to raise the event with a prameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if(handler!=null)
            {
                handler(PersonID);//raise the event with the paremeter
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;

            }

            set
            {
                _ShowAddPerson = value;
                btnAddPerson.Visible = _ShowAddPerson;

            }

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
                gbFilters.Enabled= _FilterEnabled;
                
            }
        }

        private int _PersonID=-1;
        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {

            get { return ctrlPersonCard1.SelectedPersonInfo; }


        }


        public void LoadPersonInfo(int PersonID)
        {
            cbFilter.SelectedIndex = 0;
            txtFilterValue.Text=PersonID.ToString();

            FindNow();

        }


        private void FindNow()
        {
            switch(cbFilter.Text)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilterValue.Text));
                    break;

                case "National No":
                    ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text);
                    break;

                default:
                    break;
            }


            if (OnPersonSelected != null && FilterEnabled)// //raise the event with a parameter
                OnPersonSelected(ctrlPersonCard1.PersonID);

        }


        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("some fileds are not valid!, put the ouse  over the red icon to read the erro");
                return;
            }

            FindNow();
        }


        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {

            cbFilter.SelectedIndex = 0;
            txtFilterValue.Focus();


        }



        private void txtSearchBy_TextChanged(object sender, EventArgs e)
        {

            
        }

     

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.DataBack += DataBackEvent; // Subscribe to the event
            frm.ShowDialog();
            
        }


        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilter.SelectedIndex = 0;
            txtFilterValue.Text=PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);


        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }


        private void gbFilters_Enter(object sender, EventArgs e)
        {

        }


        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if(e.KeyChar ==(char)13)
            {
                btnSearch.PerformClick();
            }

            if(cbFilter.Text=="Person ID")
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);



        }

        private void ctrlPersonCard1_Load(object sender, EventArgs e)
        {

        }

        private void cbFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
