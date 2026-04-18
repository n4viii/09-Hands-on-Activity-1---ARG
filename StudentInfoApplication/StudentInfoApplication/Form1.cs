using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            MakeRounded(panelCard, 16);
            MakeRounded(pnlStudentID, 8);
            MakeRounded(pnlLastName, 8);
            MakeRounded(pnlFirstName, 8);
            MakeRounded(btnSubmit, 6);
            MakeRounded(btnClear, 6);

            AddHoverEffect(btnSubmit,
                Color.FromArgb(0, 122, 204),
                Color.FromArgb(0, 100, 170));

            AddHoverEffect(btnClear,
                Color.FromArgb(220, 53, 69),
                Color.FromArgb(180, 45, 58));
        }

        private void MakeRounded(Control control, int radius)
        {
            Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(rect.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void AddHoverEffect(Button button, Color normal, Color hover)
        {
            button.BackColor = normal;
            button.ForeColor = Color.White;

            button.MouseEnter += (s, e) => button.BackColor = hover;
            button.MouseLeave += (s, e) => button.BackColor = normal;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(
                txtStudentID.Text,
                txtFirstName.Text,
                txtLastName.Text);

            lstStudentID.Items.Add(student.StudentId);
            lstFirstName.Items.Add(student.FirstName);
            lstLastName.Items.Add(student.LastName);

            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();

            lstStudentID.Items.Clear();
            lstFirstName.Items.Clear();
            lstLastName.Items.Clear();

        }
    }
}