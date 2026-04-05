using DepartStoreManagementSystem.Class;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.DAL
{
    class TransactionDAL
    {
        static string myconnstr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;

        public bool Insert_Transaction(TransactionClass transaction, out int transactionID)
        {
            bool isSuccess = false;
            transactionID = -1;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "INSERT INTO tbl_Transaction (TransactionType, SysUser, GrandTotal, TransactionDate) OUTPUT INSERTED.Transaction_ID VALUES (@TransactionType, @SysUser, @GrandTotal, @TransactionDate)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TransactionType", transaction.TransactionType);
                cmd.Parameters.AddWithValue("@SysUser", transaction.SysUser);
                cmd.Parameters.AddWithValue("@GrandTotal", transaction.GrandTotal);
                cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactioDate);
                
                conn.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    transactionID = Convert.ToInt32(res);
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }

        public bool Insert_TransactionDetails(TransactionDetails transactionDetails)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "INSERT INTO tbl_TransactionDetails (TransactionID, ProductID, Tax, Discount, Rate, Quantity, Total) VALUES (@TransactionID, @ProductID, @Tax, @Discount, @Rate, @Quantity, @Total)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TransactionID", transactionDetails.TransactionID);
                cmd.Parameters.AddWithValue("@ProductID", transactionDetails.ProductID);
                cmd.Parameters.AddWithValue("@Tax", transactionDetails.Tax);
                cmd.Parameters.AddWithValue("@Discount", transactionDetails.Discount);
                cmd.Parameters.AddWithValue("@Rate", transactionDetails.Rate);
                cmd.Parameters.AddWithValue("@Quantity", transactionDetails.Quantity);
                cmd.Parameters.AddWithValue("@Total", transactionDetails.Total);
                
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }

        public decimal Get_Transaction_Count(string type)
        {
            decimal count = 0;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "SELECT count(*) FROM tbl_Transaction WHERE TransactionType=@type";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@type", type);
                conn.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    count = Convert.ToDecimal(res);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return count;
        }
    }
}
