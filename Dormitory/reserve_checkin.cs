using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Dormitory
{
    public partial class reserve_checkin : Form
    {
        public string inforoom { get; private set; }
        public string UserRole { get; set; }
        public string RoomName { get; set; }

        public reserve_checkin()
        {
            InitializeComponent();
        }

        private void reserve_checkin_Load(object sender, EventArgs e)
        {
            if (UserRole == "user")
            {
                btnRCI.Enabled = false;
                btnRCI.Text = "Admin Only";
            }
            else
            {
                btnRCI.Enabled = true;
            }

            if (inforoom == "checked in" || inforoom == "reserved")
            {
                LoadTenantInformation();
                btnCheckIn.Enabled = false;
                btnReserve.Enabled = false;
                btnRCI.Enabled = false;
            }
        }

        private void LoadTenantInformation()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DormitoryDB;Integrated Security=True"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT fullname, email, studentID, contactNumber, guardian, gender FROM tenant WHERE roomName = @roomName", conn);
                cmd.Parameters.AddWithValue("@roomName", RoomName);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFN.Text = reader["fullname"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                        txtStudentID.Text = reader["studentID"].ToString();
                        txtNo.Text = reader["contactNumber"].ToString();
                        txtGuardianFN.Text = reader["guardian"].ToString();
                        cmbGender.Text = reader["gender"].ToString();
                    }
                }
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            string studentID = txtStudentID.Text;
            string contactNo = txtNo.Text;
            if (!studentID.All(char.IsDigit))
            {
                MessageBox.Show("StudentID must be number only!!");
                return;
            }

            if (!contactNo.All(char.IsDigit))
            {
                MessageBox.Show("Contact Number must be number only!!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFN.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtGuardianFN.Text))
            {
                MessageBox.Show("Need to fill", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DormitoryDB;Integrated Security=True");
                conn.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO tenant (fullname, email, studentID, contactNumber, guardian, gender, roomName, status) VALUES (@fullname, @email, @studentID, @contactNumber, @guardian, @gender, @roomName, @status)", conn);
                cmd.Parameters.AddWithValue("@fullname", (txtFN.Text));
                cmd.Parameters.AddWithValue("@email", (txtEmail.Text));
                cmd.Parameters.AddWithValue("@studentID", int.Parse(txtStudentID.Text));
                cmd.Parameters.AddWithValue("@contactNumber", (txtNo.Text));
                cmd.Parameters.AddWithValue("@guardian", (txtGuardianFN.Text));
                cmd.Parameters.AddWithValue("@gender", (cmbGender.Text));
                cmd.Parameters.AddWithValue("@roomName", RoomName);
                cmd.Parameters.AddWithValue("@status", "checked in");

                cmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Saved!");

                inforoom = "checked in";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            string studentID = txtStudentID.Text;
            string contactNo = txtNo.Text;
            if (!studentID.All(char.IsDigit))
            {
                MessageBox.Show("StudentID must be number only!!");
                return;
            }

            if (!contactNo.All(char.IsDigit))
            {
                MessageBox.Show("Contact Number must be number only!!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFN.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtGuardianFN.Text))
            {
                MessageBox.Show("Need to fill", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DormitoryDB;Integrated Security=True");
                conn.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO tenant (fullname, email, studentID, contactNumber, guardian, gender, roomName, status) VALUES (@fullname, @email, @studentID, @contactNumber, @guardian, @gender, @roomName, @status)", conn);
                cmd.Parameters.AddWithValue("@fullname", (txtFN.Text));
                cmd.Parameters.AddWithValue("@email", (txtEmail.Text));
                cmd.Parameters.AddWithValue("@studentID", int.Parse(txtStudentID.Text));
                cmd.Parameters.AddWithValue("@contactNumber", (txtNo.Text));
                cmd.Parameters.AddWithValue("@guardian", (txtGuardianFN.Text));
                cmd.Parameters.AddWithValue("@gender", (cmbGender.Text));
                cmd.Parameters.AddWithValue("@roomName", RoomName);
                cmd.Parameters.AddWithValue("@status", "reserved");

                cmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Saved!");

                inforoom = "reserved";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnRCI_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFN.Text))
            {
                MessageBox.Show("Need to fill", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DormitoryDB;Integrated Security=True"))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM tenant WHERE fullname = @fullname", conn);
                checkCmd.Parameters.AddWithValue("@fullname", txtFN.Text.Trim());

                int tenantCount = (int)checkCmd.ExecuteScalar();

                if (tenantCount == 0)
                {
                    MessageBox.Show("No tenant exist with this name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SqlCommand updateCmd = new SqlCommand("UPDATE tenant SET roomName = @roomName, status = @status WHERE fullname = @fullname", conn);
                    updateCmd.Parameters.AddWithValue("@roomName", RoomName);
                    updateCmd.Parameters.AddWithValue("@status", "checked in");
                    updateCmd.Parameters.AddWithValue("@fullname", txtFN.Text.Trim());
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show("Successfully Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    inforoom = "checked in";
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}