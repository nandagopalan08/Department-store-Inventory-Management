using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.Class
{
    public static class ExportHelper
    {
        public static void ExportToExcel(DataGridView dgv, string defaultFilename)
        {
            if (dgv == null || dgv.Rows.Count == 0 || (dgv.Rows.Count == 1 && dgv.Rows[0].IsNewRow))
            {
                MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV (Comma delimited) (*.csv)|*.csv|All files (*.*)|*.*";
            sfd.FileName = defaultFilename + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
            
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    
                    // Headers
                    string[] headers = new string[dgv.Columns.Count];
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        headers[i] = dgv.Columns[i].HeaderText;
                    }
                    sb.AppendLine(string.Join(",", headers));
                    
                    // Rows
                    for (int i = 0; i < dgv.Rows.Count; i++)
                    {
                        if (!dgv.Rows[i].IsNewRow)
                        {
                            string[] cells = new string[dgv.Columns.Count];
                            for (int j = 0; j < dgv.Columns.Count; j++)
                            {
                                string cellValue = Convert.ToString(dgv.Rows[i].Cells[j].Value);
                                if (cellValue.Contains(",") || cellValue.Contains("\"") || cellValue.Contains("\n") || cellValue.Contains("\r"))
                                {
                                    cellValue = "\"" + cellValue.Replace("\"", "\"\"") + "\"";
                                }
                                cells[j] = cellValue;
                            }
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }
                    
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Export completed successfully to:\n" + sfd.FileName, "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during export: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
