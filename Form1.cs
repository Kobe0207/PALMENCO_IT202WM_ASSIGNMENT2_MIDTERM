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
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm<T>() where T : Form, new()
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is T)
                {
                    openForm.Focus(); 
                    if (openForm.WindowState == FormWindowState.Minimized)
                        openForm.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            T childForm = new T();
            childForm.MdiParent = this;
            childForm.Show();
        }

        // --- MENU STRIP EVENTS ---

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<DailyPlannerForm>();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<HabitTrackerForm>();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<NotesJournalForm>();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<FocusTimerForm>();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<AboutForm>();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenChildForm<DailyPlannerForm>();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            OpenChildForm<HabitTrackerForm>();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            OpenChildForm<NotesJournalForm>();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            OpenChildForm<FocusTimerForm>();
        }



        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void MDIProductivityDashboard_Load(object sender, EventArgs e) { }
        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}