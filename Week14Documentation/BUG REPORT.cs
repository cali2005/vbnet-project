using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week14Documentation
{
    public partial class BugReportForm : Form
    {
        public BugReportForm()
        {
            InitializeComponent();

            dataGridView1.Rows.Add("Bug ID", "Unique identifier", "BUG-001");

            dataGridView1.Rows.Add("Title", "Short summary of issue", "Login crashes");

            dataGridView1.Rows.Add("Severity", "Critical / High / Medium / Low", "High");

            dataGridView1.Rows.Add("Steps to Reproduce", "Step-by-step to trigger", "1. Open app 2. Leave blank 3. Click Login");

            dataGridView1.Rows.Add("Expected Result", "What should happen", "Error message appears");

            dataGridView1.Rows.Add("Actual Result", "What actually happens", "Application crashes");

            dataGridView1.Rows.Add("Reporter", "Name of tester", "Jerwin");

            dataGridView1.Rows.Add("Status", "Open / In Progress / Resolved", "Open");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}