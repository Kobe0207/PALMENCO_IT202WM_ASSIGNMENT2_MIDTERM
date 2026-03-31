using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PALMENCO_IT202WM_ASSIGNMENT2_MIDTERM
{
    public partial class NotesJournalForm : Form
    {
        public NotesJournalForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtJournalEntry.Text))
            {
                throw new Exception("You cannot save an empty note!");
            }

            string timestamp = DateTime.Now.ToString("MMMM dd, yyyy - hh:mm tt");

            MessageBox.Show($"Note successfully saved at {timestamp}!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtJournalEntry_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to clear your notes?",
                                                 "Clear Journal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                txtJournalEntry.Clear();
                txtJournalEntry.Focus();
            }
        }
    }
}
