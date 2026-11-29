using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LapTime
{
    public partial class Form1 : Form
    {
        // Global variable
        int total = 0;
        int fastest = 0;
        int count = 0;
        public Form1()
        {
            InitializeComponent();

            MakeControlsTransparent(this);
        }

        private void MakeControlsTransparent(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                try
                {
                    ctrl.BackColor = Color.Transparent;
                }
                catch (ArgumentException)
                {
                    // Control does not support transparency
                }

                if (ctrl.HasChildren)
                {
                    MakeControlsTransparent(ctrl);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string text = txtSeconds.Text;
            int seconds;

            // Boolean test
            if (ReadSeconds(text, out seconds))
            {
                // Get the counter
                count++;

                RecordLap(seconds, ref fastest, ref total);

                lblFastestLap.Text = FormatTime(fastest);
                lblAverage.Text = FormatTime(total / count);
                

                // Add Items
                lstOutput.Items.Add("Lap " + count + ": " + FormatTime(seconds));
            }

            // Else output
            else
            {
                MessageBox.Show("Please enter a whole number from 1 to 3600 seconds.");
            }
        }

        // boolean method must return nothing if false
        private bool ReadSeconds(string text, out int seconds)
        {
            if (int.TryParse(text, out seconds) &&
                seconds >= 1 && seconds <= 3600)
            {
                return true;
            }

            seconds = 0;
            return false;
        }

        // Format the time
        private string FormatTime(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return minutes + ":" + seconds.ToString("D2");
        }

        // Record the lap
        private void RecordLap(int seconds, ref int fastest, ref int total)
        {
            if (fastest == 0 || seconds < fastest)
            {
                fastest = seconds;
            }

            // Get the total
            total = total + seconds;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstOutput.Items.Clear();
            txtSeconds.Text = "";

            lblFastestLap.Text = "";
            lblAverage.Text = "";

            total = 0;
            fastest = 0;
            count = 0;

            txtSeconds.Focus();
        }
    }
}
