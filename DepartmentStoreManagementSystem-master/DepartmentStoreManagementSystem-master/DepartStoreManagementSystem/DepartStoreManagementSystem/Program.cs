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
        public static void ApplyTheme(Form form)
        {
            form.BackColor = Color.FromArgb(245, 246, 250);
            form.ForeColor = Color.FromArgb(47, 54, 64);
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            if (form.StartPosition != FormStartPosition.CenterScreen)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
            }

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
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(64, 115, 158);
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }
                else if (control is TextBox)
                {
                    TextBox txt = (TextBox)control;
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.Black;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox)
                {
                    ComboBox cmb = (ComboBox)control;
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.Black;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (control is DataGridView)
                {
                    DataGridView dgv = (DataGridView)control;
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.DefaultCellStyle.BackColor = Color.White;
                    dgv.DefaultCellStyle.ForeColor = Color.Black;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 240);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 115, 158);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.GridColor = Color.FromArgb(220, 220, 220);
                    dgv.RowHeadersVisible = false;
                }
                else if (control is MenuStrip)
                {
                    MenuStrip menu = (MenuStrip)control;
                    menu.BackColor = Color.FromArgb(64, 115, 158);
                    menu.ForeColor = Color.White;
                    menu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else if (control is Label)
                {
                    Label lbl = (Label)control;
                    lbl.ForeColor = Color.FromArgb(47, 54, 64);
                    lbl.BackColor = Color.Transparent;
                }

                if (control.HasChildren)
                {
                    ApplyThemeRecursive(control.Controls);
                }
            }
        }
    }
}
