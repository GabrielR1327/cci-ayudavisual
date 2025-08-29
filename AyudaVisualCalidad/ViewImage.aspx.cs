using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;

namespace AyudaVisualCalidad
{
    public partial class ViewImage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            SqlCommand command = new SqlCommand();
            try
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;
                conn.Open(); command.Connection = conn;

                command.CommandText = "Select * from AVInventory where PartNumber = @PartNumber";
                command.Parameters.Add("@PartNumber", SqlDbType.NVarChar, -1).Value = Request.QueryString["PartNumber"];
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    byte[] imagen = (byte[])dr["Image_PartNumber"];
                    Response.BinaryWrite(imagen);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}