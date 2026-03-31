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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void DailyPlannerForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTaskName.Text))
            {
                string priority = cmbPriority.SelectedItem?.ToString() ?? "Low";
                lstTasks.Items.Add($"[{priority}] {txtTaskName.Text}");
                txtTaskName.Clear();             
                cmbPriority.SelectedIndex = -1;  
            }
            else
            {
                MessageBox.Show("Task name cannot be empty!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            txtTaskName.Clear();

            cmbPriority.SelectedIndex = -1;

            lstTasks.Items.Clear();

            txtTaskName.Focus();

       
        }
    }
}
