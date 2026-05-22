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

namespace Dormitory
{
    public partial class Rooms : Form
    {
        public Rooms()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Rooms_Load);
        }



        public void selectedRoom(object sender, EventArgs e)
        {
            Button selectedButton = sender as Button;
            if (selectedButton != null)
            {
                reserve_checkin form = new reserve_checkin();
                form.UserRole = UserSession.CurrentRole;
                form.RoomName = selectedButton.Text;

                if (selectedButton.BackColor == Color.Red)
                {
                    form.GetType().GetProperty("inforoom", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(form, "checked in");
                }
                else if (selectedButton.BackColor == Color.Yellow)
                {
                    form.GetType().GetProperty("inforoom", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(form, "reserved");
                }

                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (form.inforoom == "checked in")
                    {
                        selectedButton.BackColor = Color.Red;
                        selectedButton.ForeColor = Color.White;

                        if (UserSession.CurrentRole != "admin")
                        {
                            selectedButton.Enabled = false;
                        }
                    }
                    else if (form.inforoom == "reserved")
                    {
                        selectedButton.BackColor = Color.Yellow;
                        selectedButton.ForeColor = Color.Black;

                        if (UserSession.CurrentRole != "admin")
                        {
                            selectedButton.Enabled = false;
                        }
                    }
                    else if (form.inforoom == "available")
                    {
                        selectedButton.BackColor = SystemColors.Control;
                        selectedButton.ForeColor = SystemColors.ControlText;
                        selectedButton.Enabled = true;
                    }
                }
            }
        }

        private void Rooms_Load(object sender, EventArgs e)
        {
            RestrictButtonsForCurrentSession(this);
            LoadSavedRoomStates(this);
        }

        private void RestrictButtonsForCurrentSession(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button)
                {
                    Button roomButton = (Button)control;

                    if (roomButton.BackColor == Color.Red || roomButton.BackColor == Color.Yellow)
                    {
                        roomButton.Enabled = (UserSession.CurrentRole == "admin");
                    }
                }

                if (control.HasChildren)
                {
                    RestrictButtonsForCurrentSession(control);
                }
            }
        }

        private void LoadSavedRoomStates(Control parent)
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DormitoryDB;Integrated Security=True"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT roomName, status FROM tenant WHERE roomName IS NOT NULL", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string dbRoomName = reader["roomName"].ToString();
                        string dbStatus = reader["status"].ToString();

                        Button foundButton = FindButtonByRoomName(parent, dbRoomName);
                        if (foundButton != null)
                        {
                            if (dbStatus == "checked in")
                            {
                                foundButton.BackColor = Color.Red;
                                foundButton.ForeColor = Color.White;
                            }
                            else if (dbStatus == "reserved")
                            {
                                foundButton.BackColor = Color.Yellow;
                                foundButton.ForeColor = Color.Black;
                            }
                        }
                    }
                }
            }
        }

        private Button FindButtonByRoomName(Control parent, string roomName)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button && control.Text == roomName)
                {
                    return (Button)control;
                }

                if (control.HasChildren)
                {
                    Button result = FindButtonByRoomName(control, roomName);
                    if (result != null) return result;
                }
            }
            return null;
        }

    }
}