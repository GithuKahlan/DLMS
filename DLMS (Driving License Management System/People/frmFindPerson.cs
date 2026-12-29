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

    public partial class frmFindPerson : Form
    {
        //declear a delegate
        public delegate void DataBackEventHandler(object sender, int Persono);

        // Declear an event using the delegate

        public event DataBackEventHandler DataBack;



        public frmFindPerson()
        {
            InitializeComponent();
        }



        private void btnClose_Click(object sender, EventArgs e)
        {

            DataBack?.Invoke(this, ctrlPersonCardWithFilter1.PersonID);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmFindPerson_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

   

        private void ctrlPersonCardWithFilter1_ParentChanged(object sender, EventArgs e)
        {

        }

        private void ctrlPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
