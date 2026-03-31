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
    public partial class FocusTimerForm : Form
    {
        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void UpdateDisplay()
        {
            int min = totalSeconds / 60;
            int sec = totalSeconds % 60;

            lblTimerDisplay.Text = string.Format("{0:D2}:{1:D2}", min, sec);
        }

        int totalSeconds;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
  
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    throw new Exception("Please enter the number of minutes.");
                }

                int minutes = int.Parse(txtMinutes.Text);

                if (minutes <= 0) throw new Exception("Time must be greater than 0.");

                totalSeconds = minutes * 60;


                UpdateDisplay();


                timer1.Enabled = true;
                btnStart.Enabled = false; 
            }

            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            btnStart.Enabled = true;
        }

        private void lblTimerDisplay_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--; 
                UpdateDisplay(); 
            }
            else
            {
                timer1.Enabled = false;
                btnStart.Enabled = true;
                MessageBox.Show("Focus session complete!", "Timer Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}