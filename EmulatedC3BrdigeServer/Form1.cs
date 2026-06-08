using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmulatedC3BrdigeServer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rdBtnIdle_CheckedChanged(object sender, EventArgs e)
        {
            if (rdBtnIdle.Checked)
            {
                rdBtnRecording.Checked = false;
                rdBtnICP.Checked = false;

                rdBtnICP.Enabled = true;
                rdBtnRecording.Enabled = true;
                Program.Apprequest = "IDLE";
            }
        }

        private void rdBtnRecording_CheckedChanged(object sender, EventArgs e)
        {
            if (rdBtnRecording.Checked)
            {
                rdBtnIdle.Checked = false;
                rdBtnICP.Checked = false;

                rdBtnICP.Enabled = false;
                rdBtnRecording.Enabled = true;
                Program.Apprequest = "RECORDING";
            }
        }

        private void rdBtnICP_CheckedChanged(object sender, EventArgs e)
        {
            if (rdBtnICP.Checked)
            {
                rdBtnIdle.Checked = false;
                rdBtnIdle.Checked = false;

                rdBtnICP.Enabled = true;
                rdBtnRecording.Enabled = false;
                Program.Apprequest = "ICP";
            }
        }
        private void chkBoxLogPt_CheckedChanged(object sender, EventArgs e)
        {
            Program.LogPt = chkBoxLogPt.Checked;
        }

        private void txtLaserTCP_Leave(object sender, EventArgs e)
        {
            Program.LaserTCP = txtLaserTCP.Text;
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            Program.PanelName = textBox1.Text;
        }
    }
}
