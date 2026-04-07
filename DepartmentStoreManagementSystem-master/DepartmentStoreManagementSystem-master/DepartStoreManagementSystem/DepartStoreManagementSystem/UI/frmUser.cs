using DepartStoreManagementSystem.Class;
using DepartStoreManagementSystem.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.UI
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        private void dataGridViewUsers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //Find index of the row clicked
            int index = e.RowIndex;
            //Get VAlues from Row Clicked
            string UserID = dataGridViewUsers.Rows[index].Cells[0].Value.ToString();
            string FullName = dataGridViewUsers.Rows[index].Cells[1].Value.ToString();
            string Username = dataGridViewUsers.Rows[index].Cells[2].Value.ToString();
            string Email = dataGridViewUsers.Rows[index].Cells[3].Value.ToString();
            string Contact = dataGridViewUsers.Rows[index].Cells[4].Value.ToString();
            string Password = dataGridViewUsers.Rows[index].Cells[5].Value.ToString();
            string UserType = dataGridViewUsers.Rows[index].Cells[6].Value.ToString();

            //Write These Values to the Textbox
            textBoxUserID.Text = UserID;
            textBoxFullName.Text = FullName;
            textBoxUsername.Text = Username;
            textBoxEmail.Text = Email;
            textBoxContact.Text = Contact;
            textBoxPassword.Text = Password;
            comboBoxUserType.Text = UserType;
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            UserDAL dal = new UserDAL();
            DataTable dt = dal.Select_User();
            dataGridViewUsers.DataSource = dt;

            // Hide search label and set up a modern watermark text
            foreach (Control c in this.Controls) {
                if (c.Name == "lblSearch" || c.Name == "labelSearch" || c.Text == "Search") c.Visible = false;
            }
            
            txtSearch.Text = "Search...";
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Enter += (s, ev) => { if (txtSearch.Text == "Search...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; } };
            txtSearch.Leave += (s, ev) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Search..."; txtSearch.ForeColor = Color.Gray; } };
        }
        void Clear()
        {
            textBoxUserID.Text = "";
            textBoxFullName.Text = "";
            textBoxUsername.Text = "";
            textBoxEmail.Text = "";
            textBoxContact.Text = "";
            textBoxPassword.Text = "";
            comboBoxUserType.Text = "";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int UserID = 0;
            if (textBoxUserID.Text.Trim() != "")
            {
                UserID = int.Parse(textBoxUserID.Text.Trim());
            }

            if(UserID!=0)
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    User U = new User();
                    U.UserID = UserID;

                    UserDAL dal = new UserDAL();
                    bool success = dal.Delete_User(U);
                if(success==true)
                {
                    MessageBox.Show("User Successfully Deleted.");
                    //Refresh
                    DataTable dt = dal.Select_User();
                    dataGridViewUsers.DataSource = dt;

                    //Clear
                    Clear();
                }
                else
                {
                    MessageBox.Show("Failed to Delete USer.");
                }
             }
            }
            else
            {
                MessageBox.Show("Select User First.");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //Get User Input
            string keyword = txtSearch.Text;

            if(keyword!=null && keyword != "Search...")
            {
                UserDAL dal = new UserDAL();
                DataTable dt = dal.Select_User_By_Keywords(keyword);
                dataGridViewUsers.DataSource = dt;
            }
            else
            {
                UserDAL dal = new UserDAL();
                DataTable dt = dal.Select_User();
                dataGridViewUsers.DataSource = dt;
            }
        }
    }
}
