using DepartStoreManagementSystem.Class;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.DAL
{
    class InventoryDAL
    {
        static string myconnstr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;

        public decimal Get_Inventory(int ProductID)
        {
            decimal stock = 0;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "SELECT Quantity FROM tbl_Product WHERE Product_ID=@ProductID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ProductID", ProductID);
                conn.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                {
                    stock = Convert.ToDecimal(res);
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
            return stock;
        }

        public bool Increase_Inventory(int ProductID, decimal Increasestock)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "UPDATE tbl_Product SET Quantity=Quantity+@Increase WHERE Product_ID=@ProductID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Increase", Increasestock);
                cmd.Parameters.AddWithValue("@ProductID", ProductID);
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

        public bool Decrease_Inventory(int ProductID, decimal decreaseStock)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "UPDATE tbl_Product SET Quantity=Quantity-@Decrease WHERE Product_ID=@ProductID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Decrease", decreaseStock);
                cmd.Parameters.AddWithValue("@ProductID", ProductID);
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

        public bool Update_Inventory(Inventory inv)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "UPDATE tbl_Product SET Quantity=@Quantity WHERE Product_ID=@ProductID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Quantity", inv.Quantity);
                cmd.Parameters.AddWithValue("@ProductID", inv.ProductID);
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
    }
}
