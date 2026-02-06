using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Text.RegularExpressions;
namespace RegisterationForm
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                (!rdoMale.Checked && !rdoFmale.Checked && !rdoOther.Checked)) 
            {
                MessageBox.Show("All fields are required");
                return false;
            }

            if (txtName.Text.Length < 6)
            {
                MessageBox.Show("Name must be at least 6 characters");
                return false;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid Email");
                return false;
            }

            if (!Regex.IsMatch(txtPassword.Text, @"^(?=.*[0-9])(?=.*[\W]).{6,}$"))
            {
                MessageBox.Show("Password must contain numbers and symbols");
                return false;
            }

            return true;
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void BtnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = "Selected Color: " + colorDialog.Color.Name;
                lblSelectedColor.ForeColor = colorDialog.Color;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string gender = rdoMale.Checked ? "Male" : rdoFmale.Checked ? "Female" : "Other";

            string data = Environment.NewLine +
                $"Name:{txtName.Text}{Environment.NewLine}" +
                $"Email:{txtEmail.Text}{Environment.NewLine}" +
                $"Gender:{gender}{Environment.NewLine}" + 
                $"Password:{txtPassword.Text}{Environment.NewLine}" +
                $"Birthdate:{dtBirthdate.Value.ToShortDateString()}{Environment.NewLine}" +  
                $"Color:{lblSelectedColor.Text.Replace("Selected Color: ", "")}{Environment.NewLine}" +
                $"--------------------------";

            File.AppendAllText("data.txt", data);

            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
            }

            MessageBox.Show("تم الحفظ بنجاح");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("data.txt"))
            {
                MessageBox.Show("No data found");
                return;
            }

            string[] lines = File.ReadAllLines("data.txt").Where(line => line.Contains(":")).ToArray();
            if (lines.Length >= 6)
            {
                int total = lines.Length;
                txtName.Text = lines[total - 6].Split(':')[1].Trim();
                txtEmail.Text = lines[total - 5].Split(':')[1].Trim();

                string gender = lines[total - 4].Split(':')[1].Trim();
                if (gender == "Male") rdoMale.Checked = true;
                else if (gender == "Female") rdoFmale.Checked = true;
                else rdoOther.Checked = true;

                txtPassword.Text = lines[total - 3].Split(':')[1].Trim();

                dtBirthdate.Value = DateTime.Parse(lines[total - 2].Split(':')[1].Trim());
                string colorName = lines[total - 1].Split(':')[1].Trim();
                lblSelectedColor.Text = "Selected Color: " + colorName;

                if (File.Exists("student_picture.jpg"))
                {
                    picStudent.Image = Image.FromFile("student_picture.jpg");
                }
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            rdoMale.Checked = false;
            rdoFmale.Checked = false;
            rdoOther.Checked = false;
            dtBirthdate.Value = DateTime.Now;
            lblSelectedColor.Text = "No Color Selected";
            lblSelectedColor.ForeColor = Color.Black;
            picStudent.Image = null;
            if (lstResult != null) lstResult.Items.Clear(); 
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string gender = rdoMale.Checked ? "Male" : rdoFmale.Checked ? "Female" : "Other";

            lstResult.Items.Clear();
            lstResult.Items.Add("Name: " + txtName.Text);
            lstResult.Items.Add("Email: " + txtEmail.Text);
            lstResult.Items.Add("Gender: " + gender);
            lstResult.Items.Add("Password: " + txtPassword.Text);
            lstResult.Items.Add("Birthdate: " + dtBirthdate.Value.ToShortDateString());
            lstResult.Items.Add("Color: " + lblSelectedColor.Text);

             }
            private void btnUpload_Click_1(object sender, EventArgs e)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

    if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    picStudent.Image = Image.FromFile(openFileDialog.FileName);
                }
            }

            private void btnPickColor_Click_1(object sender, EventArgs e)
            {
                ColorDialog colorDialog1 = new ColorDialog();

    if (colorDialog1.ShowDialog() == DialogResult.OK)
                {
                lblSelectedColor.ForeColor = colorDialog1.Color;
                lblSelectedColor.Text = "Selected Color + {colorDialog1.Color.Name}";

                  
                }
            }

        }
    }
   

