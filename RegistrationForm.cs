using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SkillsProject
{
    public class RegistrationForm : Form
    {
        // === Fields ===
        TextBox txtFirst, txtLast, txtAddress, txtEmail, txtMobile, txtHome, txtParent, txtNIC, txtContact;
        ComboBox cmbRegNo;
        RadioButton rdoMale, rdoFemale;
        DateTimePicker dtpDOB;
        Button btnRegister, btnUpdate, btnClear, btnDelete, btnExit;
        LinkLabel lnkLogout;
        string connectionString = "server=localhost;database=student;uid=root;pwd=acpt;";

        public RegistrationForm()
        {
            // === Form Settings ===
            Text = "Student Registration - Skills International";
            Width = 850;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // === Title ===
            Label lblTitle = new Label()
            {
                Text = "Skills International",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Left = 20,
                Top = 10,
                AutoSize = true
            };

            // === Logout ===
            lnkLogout = new LinkLabel()
            {
                Text = "Logout",
                Left = 740,
                Top = 25,
                AutoSize = true,
                LinkColor = Color.Blue
            };
            lnkLogout.Click += (s, e) => LogoutUser();

            // === Main Group ===
            GroupBox grpMain = new GroupBox()
            {
                Text = "Student Registration",
                Left = 20,
                Top = 60,
                Width = 790,
                Height = 520
            };

            // === Basic Details ===
            GroupBox grpBasic = new GroupBox()
            {
                Text = "Basic Details",
                Left = 20,
                Top = 30,
                Width = 360,
                Height = 230
            };

            Label lblReg = new Label() { Text = "Reg No", Left = 20, Top = 30 };
            cmbRegNo = new ComboBox() { Left = 120, Top = 25, Width = 200 };
            cmbRegNo.SelectedIndexChanged += CmbRegNo_SelectedIndexChanged;

            Label lblF = new Label() { Text = "First Name", Left = 20, Top = 70 };
            txtFirst = new TextBox() { Left = 120, Top = 65, Width = 200 };

            Label lblL = new Label() { Text = "Last Name", Left = 20, Top = 110 };
            txtLast = new TextBox() { Left = 120, Top = 105, Width = 200 };

            Label lblDOB = new Label() { Text = "Date of Birth", Left = 20, Top = 150 };
            dtpDOB = new DateTimePicker() { Left = 120, Top = 145, Width = 200 };

            Label lblGender = new Label() { Text = "Gender", Left = 20, Top = 190 };
            rdoMale = new RadioButton() { Text = "Male", Left = 120, Top = 188 };
            rdoFemale = new RadioButton() { Text = "Female", Left = 260, Top = 188 };

            grpBasic.Controls.AddRange(new Control[]
            {
                lblReg, cmbRegNo, lblF, txtFirst, lblL, txtLast,
                lblDOB, dtpDOB, lblGender, rdoMale, rdoFemale
            });

            // === Contact Details ===
            GroupBox grpContact = new GroupBox()
            {
                Text = "Contact Details",
                Left = 400,
                Top = 30,
                Width = 360,
                Height = 230
            };

            Label lblAddr = new Label() { Text = "Address", Left = 20, Top = 30 };
            txtAddress = new TextBox() { Left = 120, Top = 25, Width = 200, Height = 50, Multiline = true };

            Label lblEmail = new Label() { Text = "Email", Left = 20, Top = 90 };
            txtEmail = new TextBox() { Left = 120, Top = 85, Width = 200 };

            Label lblMobile = new Label() { Text = "Mobile Phone", Left = 20, Top = 130 };
            txtMobile = new TextBox() { Left = 120, Top = 125, Width = 200 };

            Label lblHome = new Label() { Text = "Home Phone", Left = 20, Top = 170 };
            txtHome = new TextBox() { Left = 120, Top = 165, Width = 200 };

            grpContact.Controls.AddRange(new Control[]
            {
                lblAddr, txtAddress, lblEmail, txtEmail, lblMobile, txtMobile, lblHome, txtHome
            });

            // === Parent Details ===
            GroupBox grpParent = new GroupBox()
            {
                Text = "Parent Details",
                Left = 20,
                Top = 280,
                Width = 740,
                Height = 150
            };

            Label lblPName = new Label() { Text = "Parent Name", Left = 20, Top = 35 };
            txtParent = new TextBox() { Left = 130, Top = 30, Width = 180 };

            Label lblNIC = new Label()
            {
                Text = "NIC",
                Left = 340,
                Top = 35,
                BackColor = Color.Transparent
            };
            txtNIC = new TextBox() { Left = 500, Top = 30, Width = 180 };

            Label lblCNo = new Label() { Text = "Contact No", Left = 20, Top = 85 };
            txtContact = new TextBox() { Left = 130, Top = 80, Width = 180 };

            grpParent.Controls.AddRange(new Control[] { lblPName, txtParent, lblNIC, txtNIC, lblCNo, txtContact });

            // === Buttons ===
            btnRegister = new Button() { Text = "Register", Left = 100, Top = 450, Width = 150, Height = 50 };
            btnUpdate = new Button() { Text = "Update", Left = 220, Top = 450, Width = 150, Height = 50 };
            btnClear = new Button() { Text = "Clear", Left = 340, Top = 450, Width = 150,Height = 50 };
            btnDelete = new Button() { Text = "Delete", Left = 460, Top = 450, Width = 150,Height = 50 };
            btnExit = new Button() { Text = "Exit", Left = 580, Top = 450, Width = 100, Height = 50, BackColor = Color.Red, ForeColor = Color.White };

            btnExit.Click += (s, e) => Application.Exit();
            btnRegister.Click += BtnRegister_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            grpMain.Controls.AddRange(new Control[]
            {
                grpBasic, grpContact, grpParent,
                btnRegister, btnUpdate, btnClear, btnDelete, btnExit
            });

            Controls.Add(lblTitle);
            Controls.Add(lnkLogout);
            Controls.Add(grpMain);

            LoadRegNo();
        }

        // === Logout and Return to Login Page ===
        private void LogoutUser()
        {
            DialogResult result = MessageBox.Show("Do you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Hide(); // hide current form
                new LoginForm().Show(); // show login form
            }
        }

        // === Load Registration Numbers ===
        private void LoadRegNo()
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT regNo FROM registration", con);
                MySqlDataReader dr = cmd.ExecuteReader();
                cmbRegNo.Items.Clear();
                while (dr.Read())
                    cmbRegNo.Items.Add(dr["regNo"].ToString());
            }
        }

        // === ComboBox change ===
        private void CmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM registration WHERE regNo=@id", con);
                cmd.Parameters.AddWithValue("@id", cmbRegNo.Text);
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtFirst.Text = dr["firstName"].ToString();
                    txtLast.Text = dr["lastName"].ToString();
                    dtpDOB.Value = Convert.ToDateTime(dr["dateOfBirth"]);
                    string gender = dr["gender"].ToString();
                    rdoMale.Checked = gender == "Male";
                    rdoFemale.Checked = gender == "Female";
                    txtAddress.Text = dr["address"].ToString();
                    txtEmail.Text = dr["email"].ToString();
                    txtMobile.Text = dr["mobilePhone"].ToString();
                    txtHome.Text = dr["homePhone"].ToString();
                    txtParent.Text = dr["parentName"].ToString();
                    txtNIC.Text = dr["nic"].ToString();
                    txtContact.Text = dr["contactNo"].ToString();
                }
            }
        }

        // === Register ===
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "";
                string sql = @"INSERT INTO registration 
                (firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo)
                VALUES (@f, @l, @dob, @g, @a, @e, @m, @h, @p, @n, @c)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@f", txtFirst.Text);
                cmd.Parameters.AddWithValue("@l", txtLast.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value);
                cmd.Parameters.AddWithValue("@g", gender);
                cmd.Parameters.AddWithValue("@a", txtAddress.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@m", txtMobile.Text);
                cmd.Parameters.AddWithValue("@h", txtHome.Text);
                cmd.Parameters.AddWithValue("@p", txtParent.Text);
                cmd.Parameters.AddWithValue("@n", txtNIC.Text);
                cmd.Parameters.AddWithValue("@c", txtContact.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Registered Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegNo();
                BtnClear_Click(null, null);
            }
        }

        // === Update ===
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.Text == "")
            {
                MessageBox.Show("Select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "";
                string sql = @"UPDATE registration SET 
                    firstName=@f, lastName=@l, dateOfBirth=@dob, gender=@g, address=@a, email=@e,
                    mobilePhone=@m, homePhone=@h, parentName=@p, nic=@n, contactNo=@c WHERE regNo=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", cmbRegNo.Text);
                cmd.Parameters.AddWithValue("@f", txtFirst.Text);
                cmd.Parameters.AddWithValue("@l", txtLast.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value);
                cmd.Parameters.AddWithValue("@g", gender);
                cmd.Parameters.AddWithValue("@a", txtAddress.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@m", txtMobile.Text);
                cmd.Parameters.AddWithValue("@h", txtHome.Text);
                cmd.Parameters.AddWithValue("@p", txtParent.Text);
                cmd.Parameters.AddWithValue("@n", txtNIC.Text);
                cmd.Parameters.AddWithValue("@c", txtContact.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegNo();
            }
        }

        // === Delete ===
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.Text == "")
            {
                MessageBox.Show("Please select a Reg No to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE FROM registration WHERE regNo=@id", con);
                cmd.Parameters.AddWithValue("@id", cmbRegNo.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegNo();
                BtnClear_Click(null, null);
            }
        }

        // === Clear ===
        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtFirst.Clear();
            txtLast.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txtHome.Clear();
            txtParent.Clear();
            txtNIC.Clear();
            txtContact.Clear();
            cmbRegNo.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            dtpDOB.Value = DateTime.Now;
            txtFirst.Focus();
        }
    }
}
