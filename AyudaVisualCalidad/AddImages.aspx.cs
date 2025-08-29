using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace AyudaVisualCalidad
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
         
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();  SqlCommand command = new SqlCommand();
            try
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;
                conn.Open();  command.Connection = conn;
          


                command.CommandText = "IF EXISTS (SELECT * FROM AVInventory WHERE PartNumber = '" + txtNoParte.Text + "') select 1 else select 0";
                SqlDataReader reader = command.ExecuteReader();

                reader.Read();

                if (!fileImage.HasFile)
                {
                    lblMessage.Text = "";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Falta ingresar una imagen. ";  
                }

                else if ( txtNoParte.Text == "")
                {
                    lblMessage.Text = "";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Falta ingresar un numero de parte. ";
                }


                else if (reader.GetInt32(0) ==1)
                {
                    conn.Close();

                    conn.Open(); command.Connection = conn;

                    command.CommandText = "Update  AVInventory set Image_PartNumber = @Image_PartNumber where PartNumber = '" + txtNoParte.Text + "'";
                    command.Parameters.Add("@Image_PartNumber", SqlDbType.VarBinary).Value = fileImage.FileBytes;
                    command.ExecuteNonQuery();
                    lblMessage.ForeColor = Color.Blue;
                    lblMessage.Text = "No. Parte actualizado correctamente";
                    btnView_Click(sender, e);
                }
                
                else
                {
                    conn.Close();

                    conn.Open();
                    command.Connection = conn;

                    command.CommandText = "INSERT INTO AVInventory (PartNumber, Image_PartNumber) VALUES (@PartNumber, @Image_PartNumber)";
                    command.Parameters.Add("@PartNumber", SqlDbType.Text).Value = txtNoParte.Text;
                    command.Parameters.Add("@Image_PartNumber", SqlDbType.VarBinary).Value = fileImage.FileBytes;
                    command.ExecuteNonQuery();
                    

                    btnView_Click(sender, e);
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Registrado correctamente";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
            finally
            {
                conn.Close();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            if (txtNoParte.Text == "")
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "No ha elegido un numero de parte";
            }
            else
            {
                lblMessage.Text = "";
                imgPartNumber.ImageUrl = "~/ViewImage.aspx?PartNumber=" + txtNoParte.Text;
            }
        }

        protected void btnEnter_Click(object sender, EventArgs e)
        {

            if(txtUserName.Text== "ezarrazaga" && txtPassword.Text== "calidad2024"){
                pnlLogin.Visible = false;
                pnlAddImg.Visible = true;
                lblMessageLogin.Visible = false;
            }
            else
            {
                lblMessageLogin.Visible = true;
                lblMessage.ForeColor = Color.Red;
                lblMessageLogin.Text = "Usuario o contraseña incorrecto";
            }
        }
    }
}