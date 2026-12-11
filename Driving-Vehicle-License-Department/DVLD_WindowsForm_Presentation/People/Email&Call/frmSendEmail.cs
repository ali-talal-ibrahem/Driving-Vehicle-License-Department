using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_WindowsForm_Presentation.People.Email_Call
{
    public partial class frmSendEmail : Form
    {

        private string _Email;

        public frmSendEmail(string Email)
        {
            InitializeComponent();
            _Email = Email;

        }

        private void frmSendEmail_Load(object sender, EventArgs e)
        {
            lbl_Email.Text = _Email;
        }

        private void btn_Bold_Click(object sender, EventArgs e)
        {
            textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style ^ FontStyle.Bold);
        }

        private void btn_Under_Click(object sender, EventArgs e)
        {
            textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style ^ FontStyle.Underline);
        }

        private void btn_Italic_Click(object sender, EventArgs e)
        {
            textBox1.Font = new Font(textBox1.Font, textBox1.Font.Style ^ FontStyle.Italic);
        }

        private void btn_Send_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Success Send Email To " + _Email.ToString(), "Success Send !", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            this.Close();
        }

        private void btn_Cansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
