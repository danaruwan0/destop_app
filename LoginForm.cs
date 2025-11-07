using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SkillsProject
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;
        Button btnLogin, btnExit;
        Label lblUser, lblPass, lblTitle, lblLoginText;
        PictureBox picLogo;

        public LoginForm()
        {
            // === Form Settings ===
            Text = "Login - Skills International";
            Width = 420;
            Height = 380;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // === Logo ===
            picLogo = new PictureBox()
            {
                ImageLocation = "/assets/0000000000.jpg", 
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 80,
                Height = 80,
                Left = 165,
                Top = 20
            };

            // === Title ===
            lblTitle = new Label()
            {
                Text = "Skills International",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = true,
                Left = 100,
                Top = 110,
                BackColor = Color.Transparent
            };

            // === Login Text ===
            lblLoginText = new Label()
            {
                Text = "Login",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Left = 175,
                Top = 150,
                BackColor = Color.Transparent
            };

            // === Labels ===
            lblUser = new Label()
            {
                Text = "Username:",
                Left = 60,
                Top = 200,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblPass = new Label()
            {
                Text = "Password:",
                Left = 60,
                Top = 240,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // === TextBoxes ===
            txtUser = new TextBox()
            {
                Left = 150,
                Top = 195,
                Width = 180
            };

            txtPass = new TextBox()
            {
                Left = 150,
                Top = 235,
                Width = 180,
                PasswordChar = '*'
            };

            // === Buttons ===
            btnLogin = new Button()
            {
                Text = "Login",
                Left = 110,
                Top = 290,
                Width = 80,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnExit = new Button()
            {
                Text = "Exit",
                Left = 210,
                Top = 290,
                Width = 80,
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnLogin.Click += BtnLogin_Click;
            btnExit.Click += (s, e) => Application.Exit();

            // === Add Controls ===
            Controls.Add(picLogo);
            Controls.Add(lblTitle);
            Controls.Add(lblLoginText);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string conStr = "server=localhost;database=student;uid=root;pwd=acpt;";
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                con.Open();
                string sql = "SELECT * FROM logins WHERE username=@u AND password=@p";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Hide();
                    new RegistrationForm().Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
