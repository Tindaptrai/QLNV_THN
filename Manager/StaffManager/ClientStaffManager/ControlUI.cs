using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClientStaffManager
{
    public partial class ControlUI : Form
    {
        private Panel panelContainer;
        private Form currentChildForm;

        public ControlUI()
        {
            InitializeComponent();
            SetupContainerPanel();

            button2.Click += (s, e) => OpenChildForm(new Staff());
            button3.Click += (s, e) => OpenChildForm(new Schedule());
            button4.Click += (s, e) => OpenChildForm(new Gmail());
            button5.Click += (s, e) => OpenChildForm(new btnExportAllExcel());
            button6.Click += (s, e) => OpenChildForm(new LeaveRequest());
            button1.Click += (s, e) => this.Close();
        }

        private void SetupContainerPanel()
        {
            if (dataGridView1 != null) dataGridView1.Visible = false;

            panelContainer = new Panel();
            panelContainer.BackColor = Color.WhiteSmoke;

            panelContainer.Location = new Point(233, 0);
            panelContainer.Size = new Size(this.ClientSize.Width - 233, this.ClientSize.Height);

            panelContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            this.Controls.Add(panelContainer);

            panelContainer.SendToBack();
            if (groupBox1 != null) groupBox1.BringToFront();
        }

        private void OpenChildForm(Form childForm)
        {
            try
            {
                if (currentChildForm != null)
                {
                    currentChildForm.Close();
                }

                currentChildForm = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;

                panelContainer.Controls.Clear();
                panelContainer.Controls.Add(childForm);
                panelContainer.Tag = childForm;

                childForm.BringToFront();
                childForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e) { }
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
