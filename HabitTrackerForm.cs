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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHabitName.Text))
            {
                lstHabits.Items.Add(txtHabitName.Text);
                txtHabitName.Clear();
                txtHabitName.Focus();
            }
            else
            {
                MessageBox.Show("Please enter a habit name.", "Input Required");
            }

        }

        private void txtTaskName_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstHabits.SelectedIndex != -1)
            {
                string completedHabit = lstHabits.SelectedItem.ToString();
                lstHabits.Items.RemoveAt(lstHabits.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Please select a habit from the list to mark it as done.", "Selection Required");
            }
        }
    }
}
