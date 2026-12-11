using System;
using System.Data;
using DVLD_Business;
using System.Windows.Forms;
using System.Diagnostics;
using DVLD_WindowsForm_Presentation.People.Email_Call;

namespace DVLD_WindowsForm_Presentation.People
{
    public partial class frmManagePeopleForm : Form
    {
        public frmManagePeopleForm()
        {
            InitializeComponent();
        }

        private void _RefreshPeopleList()
        {
            dgv_PeopleInformation.DataSource = clsPerson.GetAllPeople();

            int CountAllPeople = dgv_PeopleInformation.RowCount;
            lbl_ResulrPeopleCount.Text = "Result : " + CountAllPeople.ToString();

            cb_Filter.SelectedIndex = 0;
        }

        private void frmManagePeopleForm_Load(object sender, EventArgs e)
        {
            _RefreshPeopleList();
        }

        private void btn_AddNewPerson_Click(object sender, EventArgs e)
        {
            frmAdd_EditPreson GoAddForm = new frmAdd_EditPreson();
            GoAddForm.ShowDialog();
            _RefreshPeopleList();
        }

        private void btn_CloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        //Context Menu Strip Events
        private void cms_ShowDetails_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Show Details Soon...");
        }

        private void cms_AddNewPerson_Click(object sender, EventArgs e)
        {
            frmAdd_EditPreson GoAddForm = new frmAdd_EditPreson();
            GoAddForm.ShowDialog();
            _RefreshPeopleList();
        }

        private void cms_EditPerson_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgv_PeopleInformation.CurrentRow.Cells[0].Value;
            frmAdd_EditPreson GoEditForm = new frmAdd_EditPreson(PersonID);
            GoEditForm.ShowDialog();
            _RefreshPeopleList();
        }

        private void cms_DeletePerson_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are You Sure You Need Delete Person ID = " + dgv_PeopleInformation.CurrentRow.Cells[0].Value + " ?", "Confirm Delete", MessageBoxButtons.OKCancel , MessageBoxIcon.Warning) == DialogResult.OK) { 
            

            if (clsPerson.DeletePerson((int)dgv_PeopleInformation.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Delete Person ID=" + (int)dgv_PeopleInformation.CurrentRow.Cells[0].Value + " Done!", "Done Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshPeopleList();
            }
            else {
                MessageBox.Show("Error Delete Person ID=" + (int)dgv_PeopleInformation.CurrentRow.Cells[0].Value, "Error Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            }
        }

        private void cms_SendEmail_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgv_PeopleInformation.CurrentRow.Cells[0].Value;
            clsPerson Person = clsPerson.Find(PersonID);
            frmSendEmail SendEmailForm = new frmSendEmail(Person.Email);
            SendEmailForm.ShowDialog();
        }

        private void cms_CallPhone_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Call Phone Soon...");
        }
        //END Context Menu Strip Events


        private void txb_Filter_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_Filter_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    
    
    
    
    }
}
