using DepartStoreManagementSystem.Class;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DepartStoreManagementSystem.DAL
{
    class ProductDAL
    {
        static string myconnstr = ConfigurationManager.ConnectionStrings["connstr"].ConnectionString;

        public DataTable Select_Product()
        {
            SqlConnection conn = new SqlConnection(myconnstr);
            DataTable dt = new DataTable();
            try
            {
                string sql = "SELECT * FROM tbl_Product";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }

        public Product Select_Product(int productID)
        {
            Product p = new Product();
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "SELECT * FROM tbl_Product WHERE Product_ID = @Product_ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Product_ID", productID);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    p.ProductID = Convert.ToInt32(dr["Product_ID"]);
                    p.ProductName = dr["Product_Name"].ToString();
                    p.Category = dr["Category"].ToString();
                    p.Rate = Convert.ToDecimal(dr["Rate"]);
                    p.Quantity = Convert.ToDecimal(dr["Quantity"]);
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
            return p;
        }

        public bool Insert_Product(Product p)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "INSERT INTO tbl_Product (Product_Name, Category, Rate, Quantity) VALUES (@Product_Name, @Category, @Rate, @Quantity)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Product_Name", p.ProductName);
                cmd.Parameters.AddWithValue("@Category", p.Category);
                cmd.Parameters.AddWithValue("@Rate", p.Rate);
                cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) isSuccess = true;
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

        public bool Update_Product(Product p)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "UPDATE tbl_Product SET Product_Name=@Product_Name, Category=@Category, Rate=@Rate, Quantity=@Quantity WHERE Product_ID=@Product_ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Product_Name", p.ProductName);
                cmd.Parameters.AddWithValue("@Category", p.Category);
                cmd.Parameters.AddWithValue("@Rate", p.Rate);
                cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                cmd.Parameters.AddWithValue("@Product_ID", p.ProductID);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) isSuccess = true;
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

        public bool Delete_Product(Product p)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "DELETE FROM tbl_Product WHERE Product_ID=@Product_ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Product_ID", p.ProductID);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) isSuccess = true;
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

        public decimal Get_Products()
        {
            decimal totalProducts = 0;
            SqlConnection conn = new SqlConnection(myconnstr);
            try
            {
                string sql = "SELECT COUNT(*) FROM tbl_Product";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value) totalProducts = Convert.ToDecimal(res);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return totalProducts;
        }

        public DataTable Select_Produc_By_Keywordst(string keyword)
        {
            SqlConnection conn = new SqlConnection(myconnstr);
            DataTable dt = new DataTable();
            try
            {
                string sql = "SELECT * FROM tbl_Product WHERE CONVERT(VARCHAR, Product_ID) LIKE '%'+@keyword+'%' OR Product_Name LIKE '%'+@keyword+'%'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyword", keyword);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }
    }
}
