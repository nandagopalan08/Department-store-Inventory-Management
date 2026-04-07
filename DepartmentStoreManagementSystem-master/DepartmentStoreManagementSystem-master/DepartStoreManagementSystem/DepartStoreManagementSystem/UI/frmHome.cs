using DepartStoreManagementSystem.DAL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.UI
{
    public partial class frmHome : Form
    {
        private Form activeForm = null;

        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            
            UserDAL userDal = new UserDAL();
            string username = frmLogin.username;
            string usertype = frmLogin.usertype;
            labelUser.Text = "Welcome, " + userDal.Get_Users_FullName(username) + " (" + usertype + ")";

            // Access Control based on Usertype
            if (usertype == "Admin")
            {
                // Has access to everything, nothing hidden
            }
            else if (usertype == "User") // Staff
            {
                btnUsers.Visible = false;
                btnPurchases.Visible = false;
                btnSales.Visible = false;
                // Has access to Products and Dashboard
            }
            else if (usertype == "Vendor")
            {
                btnUsers.Visible = false;
                btnSales.Visible = false;
                // Has access to Purchases (Add stock) and Products (Update price)
            }
            else if (usertype == "Customer")
            {
                btnUsers.Visible = false;
                btnPurchases.Visible = false;
                // Has access to Sales (Buy product) and Products (View only)
            }

            // Load Dashboard by default
            LoadDashboard();
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            
            panelDesktop.Controls.Clear();
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void LoadDashboard()
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
            panelDesktop.Controls.Clear();

            labelTitle.Text = "DASHBOARD";

            ProductDAL prodDal = new ProductDAL();
            UserDAL userDal = new UserDAL();
            TransactionDAL transDal = new TransactionDAL();

            string usertype = frmLogin.usertype;

            int yOffset = 50;
            int xOffset = 50;
            int margin = 250;

            if (usertype == "Admin")
            {
                Panel pnlProd = CreateWidget("Total Products", prodDal.Get_Products().ToString(), Color.FromArgb(78, 184, 206), new Point(xOffset, yOffset));
                panelDesktop.Controls.Add(pnlProd);
            
                Panel pnlUser = CreateWidget("Total Users", userDal.Get_Users().ToString(), Color.FromArgb(39, 174, 96), new Point(xOffset + margin, yOffset));
                panelDesktop.Controls.Add(pnlUser);
            }

            Panel pnlSale = CreateWidget("Total Sales", transDal.Get_Transaction_Count("Sale").ToString(), Color.FromArgb(142, 68, 173), new Point(usertype == "Admin" ? xOffset + margin * 2 : xOffset, yOffset));
            panelDesktop.Controls.Add(pnlSale);

            Panel pnlPurch = CreateWidget("Total Purchases", transDal.Get_Transaction_Count("Purchase").ToString(), Color.FromArgb(211, 84, 0), new Point(usertype == "Admin" ? xOffset + margin * 3 : xOffset + margin, yOffset));
            panelDesktop.Controls.Add(pnlPurch);

            // Add Transaction Chart
            System.Windows.Forms.DataVisualization.Charting.Chart chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);
            
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("Transactions");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series.Points.AddXY("Sales", transDal.Get_Transaction_Count("Sale"));
            series.Points.AddXY("Purchases", transDal.Get_Transaction_Count("Purchase"));
            series.Points[0].Color = Color.FromArgb(142, 68, 173);
            series.Points[1].Color = Color.FromArgb(211, 84, 0);
            
            chart.Series.Add(series);
            chart.Location = new Point(xOffset, yOffset + 150);
            chart.Size = new Size(600, 300);
            panelDesktop.Controls.Add(chart);
        }

        private Panel CreateWidget(string title, string count, Color bg, Point loc)
        {
            Panel p = new Panel();
            p.Size = new Size(220, 120);
            p.Location = loc;
            p.BackColor = bg;
            p.BorderStyle = BorderStyle.None;
            p.Tag = loc; // For hover effect
            
            // Add shadow/border effect
            Panel shadow = new Panel();
            shadow.Size = new Size(220, 120);
            shadow.Location = new Point(0, 0);
            shadow.BackColor = Color.FromArgb(50, 0, 0, 0);
            shadow.BorderStyle = BorderStyle.None;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblTitle.Location = new Point(15, 12);
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;

            Label lblCount = new Label();
            lblCount.Text = count;
            lblCount.ForeColor = Color.White;
            lblCount.Font = new Font("Segoe UI", 40, FontStyle.Bold);
            lblCount.Location = new Point(10, 40);
            lblCount.AutoSize = true;
            lblCount.BackColor = Color.Transparent;

            p.Controls.Add(lblTitle);
            p.Controls.Add(lblCount);
            
            // Add hover effect
            p.MouseEnter += (s, e) =>
            {
                p.Size = new Size(230, 125);
                p.Location = new Point(loc.X - 5, loc.Y - 5);
            };
            p.MouseLeave += (s, e) =>
            {
                p.Size = new Size(220, 120);
                p.Location = loc;
            };

            return p;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            labelTitle.Text = "MANAGE USERS";
            OpenChildForm(new frmUser());
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            labelTitle.Text = "MANAGE PRODUCTS";
            OpenChildForm(new frmProduct());
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            labelTitle.Text = "MANAGE PURCHASES";
            OpenChildForm(new frmPurchase());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            labelTitle.Text = "MANAGE SALES";
            OpenChildForm(new frmSale());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();
        }
    }
}
