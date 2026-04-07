using DepartStoreManagementSystem.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DepartStoreManagementSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}

namespace DepartStoreManagementSystem.UI
{
    using System.Drawing;
    using System.Windows.Forms;

    public static class ThemeManager
    {
        // Dark Theme Color Palette
        private static readonly Color DarkBackground = Color.FromArgb(30, 35, 45);      // Very dark blue-gray
        private static readonly Color DarkSurface = Color.FromArgb(45, 50, 65);         // Dark surface
        private static readonly Color DarkAccent = Color.FromArgb(70, 130, 180);        // Steel blue (Steel Blue)
        private static readonly Color DarkAccentHover = Color.FromArgb(100, 160, 210);  // Lighter steel blue
        private static readonly Color TextPrimary = Color.FromArgb(230, 235, 245);      // Light text
        private static readonly Color TextSecondary = Color.FromArgb(180, 190, 210);    // Secondary text
        private static readonly Color BorderColor = Color.FromArgb(60, 70, 85);         // Dark borders
        private static readonly Color SelectionColor = Color.FromArgb(70, 130, 180);    // Selection color

        public static void ApplyTheme(Form form)
        {
            // Main form styling
            form.BackColor = DarkBackground;
            form.ForeColor = TextPrimary;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            form.StartPosition = FormStartPosition.CenterScreen;

            ApplyThemeRecursive(form.Controls);
        }

        private static void ApplyThemeRecursive(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button)
                {
                    Button btn = (Button)control;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = DarkAccent;
                    btn.BackColor = DarkAccent;
                    btn.ForeColor = TextPrimary;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.Padding = new Padding(8, 6, 8, 6);
                    
                    // Hover effect
                    btn.MouseEnter += (s, e) => {
                        btn.BackColor = DarkAccentHover;
                    };
                    btn.MouseLeave += (s, e) => {
                        btn.BackColor = DarkAccent;
                    };
                }
                else if (control is TextBox)
                {
                    TextBox txt = (TextBox)control;
                    txt.BackColor = DarkSurface;
                    txt.ForeColor = TextPrimary;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Segoe UI", 10F);
                }
                else if (control is ComboBox)
                {
                    ComboBox cmb = (ComboBox)control;
                    cmb.BackColor = DarkSurface;
                    cmb.ForeColor = TextPrimary;
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.Font = new Font("Segoe UI", 10F);
                }
                else if (control is DataGridView)
                {
                    DataGridView dgv = (DataGridView)control;
                    dgv.BackgroundColor = DarkBackground;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.GridColor = BorderColor;
                    
                    // Default cell styling
                    dgv.DefaultCellStyle.BackColor = DarkSurface;
                    dgv.DefaultCellStyle.ForeColor = TextPrimary;
                    dgv.DefaultCellStyle.SelectionBackColor = SelectionColor;
                    dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
                    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                    
                    // Row header styling
                    dgv.RowHeadersDefaultCellStyle.BackColor = BorderColor;
                    dgv.RowHeadersDefaultCellStyle.ForeColor = TextSecondary;
                    
                    // Column header styling
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkAccent;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.RowHeadersVisible = false;
                    dgv.AllowUserToResizeRows = false;
                    
                    // Alternate row color for better readability
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 56, 75);
                }
                else if (control is MenuStrip)
                {
                    MenuStrip menu = (MenuStrip)control;
                    menu.BackColor = DarkSurface;
                    menu.ForeColor = TextPrimary;
                    menu.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                    menu.Padding = new Padding(5);
                }
                else if (control is Panel)
                {
                    Panel pnl = (Panel)control;
                    pnl.BackColor = DarkBackground;
                    pnl.ForeColor = TextPrimary;
                }
                else if (control is Label)
                {
                    Label lbl = (Label)control;
                    lbl.ForeColor = TextPrimary;
                    lbl.BackColor = Color.Transparent;
                    lbl.Font = new Font("Segoe UI", 10F);
                }

                if (control.HasChildren)
                {
                    ApplyThemeRecursive(control.Controls);
                }
            }
        }
    }
}
