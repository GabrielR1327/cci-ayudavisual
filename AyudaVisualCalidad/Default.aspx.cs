using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;

namespace AyudaVisualCalidad
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtLote.Focus();
            preventDoubleClick();
        }

        protected void btnResponse_Click(object sender, EventArgs e)
        {

            string textValue = txtLote.Text;
            string letras = textValue.Substring(0, 2);

            SqlConnection connIf = new SqlConnection(); SqlConnection connIfLote = new SqlConnection();
            connIfLote.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;

            var connectionOracle = new OdbcConnection();
         
                connectionOracle.ConnectionString = ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString;
                connectionOracle.Open();

                OdbcCommand commOracle = new OdbcCommand("select  case when LHPQLC <> 'Y' then 0 else 1 end as resultado from LOTHIS WHERE LHRLLT ='" + txtLote.Text + "'", connectionOracle);
                commOracle.CommandType = CommandType.Text;
                OdbcDataReader drOracle = commOracle.ExecuteReader();

                drOracle.Read();


                connIfLote.Open();
            string queryIfLote = "IF EXISTS (SELECT * FROM AVHistory WHERE Lote ='" + txtLote.Text + "') select 1 else select 0";
            SqlCommand commIfLote = new SqlCommand(queryIfLote, connIfLote);
            commIfLote.CommandType = CommandType.Text;
            SqlDataReader drIfLote = commIfLote.ExecuteReader();

            drIfLote.Read();

            //if (txtLote.Text == "")
            //{
            //    lblMessage.ForeColor = Color.Red;
            //    lblMessage.Text = "INGRESE UN NUMERO DE LOTE";
            //    lblMessage.Visible = true;
            //}
            if (letras != "1T" || textValue.Length < 13 || textValue.Length > 13)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "INGRESE UN NUMERO DE LOTE VALIDO";
                lblMessage.Visible = true;
            }
            else if (drIfLote.GetInt32(0) == 1)
            {

                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "ESE LOTE YA FUE REGISTRADO, REVISAR EN HISTORIAL";
                lblMessage.Visible = true;

                txtLote.Text = "";
                lblItemNumber.Text = "";
                lblQty.Text = "";
                lblSession.Text = "";
                pnlLiberar.Visible = false;
                imgPartNumber.ImageUrl = "";
                LBLSO.Text = "";
                txtLote.Focus();
            }

            else if ( drOracle.GetInt32(0) == 1)
            {

                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "LOTE YA REGISTRADO";
                lblMessage.Visible = true;

                txtLote.Text = "";
                lblItemNumber.Text = "";
                lblQty.Text = "";
                lblSession.Text = "";
                pnlLiberar.Visible = false;
                imgPartNumber.ImageUrl = "";
                LBLSO.Text = "";
                txtLote.Focus();
            }
            else
            {

                lblMessage.Text = "";
                fillDropDownList();

                txtLote.Text = txtLote.Text.ToUpper();

                var connection = new OdbcConnection();
                try
                {
                    connection.ConnectionString = ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString;
                    connection.Open(); 

                    OdbcCommand comm = new OdbcCommand("SELECT LHMFIT,LHLTQT, LHCRTU, LHMFOR FROM LOTHIS where LHRLLT ='" + txtLote.Text + "'", connection);
                    comm.CommandType = CommandType.Text;
                    OdbcDataReader dr = comm.ExecuteReader();
                    
                    dr.Read();

                    string itemNumber = dr.GetString(0);
                    lblItemNumber.Text = itemNumber;

                    string quantity = dr.GetDecimal(1).ToString();
                    lblQty.Text = quantity;

                    string session = dr.GetString(2);
                    lblSession.Text = session;

                    string sO = dr.GetString(3);
                    LBLSO.Text = sO;

                }
                catch (OdbcException ex)
                {

                    throw;
                }
                finally
                {
                    connection.Close();
                    connectionOracle.Close();
                }
                imgPartNumber.ImageUrl = "~/ViewImage.aspx?PartNumber=" + lblItemNumber.Text;
                pnlLiberar.Visible = true;
                btnLiberar.Enabled = true;  
            }
        }

        public  void TestOdbcStoredProcedure()
        {

            using (OdbcConnection connProc = new OdbcConnection(ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString))
            {

                using (OdbcCommand commProc = new OdbcCommand("{CALL PRCITR(?, ?, ?, ?, ?, ?, ?, ?, ?)}", connProc))
                {
                    commProc.Parameters.Add("ITEM", OdbcType.Char, 15).Value = lblItemNumber.Text; // Part Number ***
                    commProc.Parameters.Add("WHSE", OdbcType.Char, 3).Value = "105"; // Warehouse to perform the RM transaction
                    commProc.Parameters.Add("QTY", OdbcType.Decimal, 10).Value = lblQty.Text; // Quantity ***
                    commProc.Parameters.Add("MORDN", OdbcType.Char, 7).Value = LBLSO.Text; // Schedule number S##### ***
                    commProc.Parameters.Add("TRNID", OdbcType.Char, 2).Value = "RM"; // Transaction type (RM, IW, RW)
                    commProc.Parameters.Add("STUOM", OdbcType.Char, 2).Value = "PC"; // Standard unit of measure (PC for finished good)
                    commProc.Parameters.Add("STLOC", OdbcType.Char, 7).Value = "JZSHIP"; // Stocking location
                    commProc.Parameters.Add("BADGE", OdbcType.Numeric, 5).Value = 99999M; // Employee badge number
                    commProc.Parameters.Add("CALPGM", OdbcType.Char, 10).Value = "PASSQA"; // Name of your program

                    commProc.CommandType = CommandType.StoredProcedure;

                    connProc.Open();
                    commProc.ExecuteNonQuery();
                  
                } 
                connProc.Close();
             //   connection.Close();
            }
            
        }

        protected void btnLiberar_Click(object sender, EventArgs e)
        {
            var connection = new OdbcConnection();
            SqlConnection connSql = new SqlConnection(); SqlCommand command = new SqlCommand();
            SqlConnection conn1Sql = new SqlConnection(); SqlCommand command1 = new SqlCommand();
            SqlConnection conn2Sql = new SqlConnection(); SqlCommand command2= new SqlCommand();
            SqlConnection connIf = new SqlConnection(); SqlConnection connIfLote = new SqlConnection();

            string fecha = DateTime.Now.ToString("1yyMMdd");
                decimal decFecha = Convert.ToDecimal(fecha);

                string time = DateTime.Now.ToString("Hmmss");
                decimal decTime = Convert.ToDecimal(time);
            try
            {
             connection.ConnectionString = ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString;
             connIfLote.ConnectionString = connIf.ConnectionString = conn1Sql.ConnectionString = conn2Sql.ConnectionString = connSql.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;

                connIfLote.Open();

                //string queryIfLote = "IF EXISTS (SELECT * FROM AVHistory WHERE Lote ='" + txtLote.Text + "') select 1 else select 0";
                //SqlCommand commIfLote = new SqlCommand(queryIfLote, connIfLote);
                //commIfLote.CommandType = CommandType.Text;
                //SqlDataReader drIfLote = commIfLote.ExecuteReader();

                //drIfLote.Read();

                //if (drIfLote.GetInt32(0) == 1)
                //{

                //    lblMessage.ForeColor = Color.Red;
                //    lblMessage.Text = "Ese lote ya fue registrado, revisar en Historial";
                //    lblMessage.Visible = true;

                //    txtLote.Text = "";
                //    lblItemNumber.Text = "";
                //    lblQty.Text = "";
                //    lblSession.Text = "";
                //    pnlLiberar.Visible = false;
                //    imgPartNumber.ImageUrl = "";
                //    LBLSO.Text = "";
                //    txtLote.Focus();
                //}

                //else
                //{
                    connIf.Open();
                    string queryIf = "IF EXISTS (SELECT * FROM AVInventory WHERE PartNumber ='" + lblItemNumber.Text + "') select 1 else select 0";
                    SqlCommand commIf = new SqlCommand(queryIf, connIf);
                    commIf.CommandType = CommandType.Text;
                    SqlDataReader drIf = commIf.ExecuteReader();

                    drIf.Read();

                    if (drIf.GetInt32(0) == 1)
                    {
                        connection.Open();
                        OdbcCommand comm = new OdbcCommand("Update LOTHIS set LHPQLC= 'Y',LHPQLU='" + drpUserQA.Text + "', " +
                            "LHCHGD='" + decFecha + "',LHCHGT='" + decTime + "',LHCHGU='" + lblSession.Text + "',LHCHGP = 'PASSQA' " +
                            " where LHRLLT ='" + txtLote.Text + "'", connection);
                        comm.CommandType = CommandType.Text;
                        comm.ExecuteNonQuery();


                       TestOdbcStoredProcedure();


                        connSql.Open(); conn1Sql.Open(); conn2Sql.Open();
                        command.Connection = connSql; command1.Connection = conn1Sql; command2.Connection = conn2Sql;

                        command1.CommandText = "Select ID_Inventory from AVInventory where PartNumber ='" +lblItemNumber.Text+ "'";
                        SqlDataReader reader1 = command1.ExecuteReader();
                        reader1.Read();
                        int id_Inventory = reader1.GetInt32(0);
                        reader1.Close();

                        command2.CommandText = "Select ID_User from AVUsersQuality where Iniciales = '" + drpUserQA.Text + "'";
                        SqlDataReader reader2 = command2.ExecuteReader();
                        reader2.Read();
                        int id_User = reader2.GetInt32(0);
                        reader2.Close();


                        command.CommandText = "INSERT INTO AVHistory VALUES ('" + txtLote.Text + "','"
                            + id_Inventory + "','"
                            + lblQty.Text + "','"
                            + id_User + "','"
                            + lblSession.Text + "','" 
                            + DateTime.Now.ToString("yyy-MMM-dd HH:mm:ss") + "','" 
                            + LBLSO.Text + "')";

                        command.ExecuteNonQuery();

                        btnLiberar.Enabled = false;

                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Se actualizaron los datos y se agrego un nuevo registro al historial";
                        lblMessage.Visible = true;

                        txtLote.Text = "";
                        lblItemNumber.Text = "";
                        lblSession.Text = "";
                        lblQty.Text = "";
                        LBLSO.Text = "";
                        imgPartNumber.ImageUrl = "";

                        pnlLiberar.Visible = false;
                        


                        txtLote.Focus();
                    }
                    else
                    {
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Text = "Falta dar de alta ese numero de parte";
                        lblMessage.Visible = true;

                        txtLote.Text = "";
                        lblItemNumber.Text = "";
                        lblSession.Text = "";
                        lblQty.Text = "";
                        LBLSO.Text = "";
                        imgPartNumber.ImageUrl = "";
                        pnlLiberar.Visible = false;

                    }
                //}
            }
            catch (OdbcException Oex)
            {


            }
            finally
            {
                connection.Close(); connSql.Close(); conn1Sql.Close(); conn2Sql.Close(); connIf.Close(); 
            }
          
        }

        public void fillDropDownList()
        {
            SqlConnection connectionSql = new SqlConnection();
            SqlCommand commandSql = new SqlCommand();

            ArrayList ProdLines = new ArrayList();
            try
            {
                connectionSql.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;
                connectionSql.Open(); 
                commandSql.Connection = connectionSql;

                commandSql.CommandText = "select Iniciales from AVUsersQuality";
                SqlDataReader readerSql = commandSql.ExecuteReader();

                while (readerSql.Read())
                {
                    ProdLines.Add(readerSql.GetString(0));
                };

                readerSql.Close();
            }
            catch (Exception ex)
            {

                Console.WriteLine("ERROR EN FILL COMBO BOX" + ex.Message);
            }
            finally
            {
                connectionSql.Close();
                connectionSql.Dispose();
            }       
                drpUserQA.DataSource = ProdLines;
                drpUserQA.DataBind();
        }

        protected void btnEnter_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text == "calidad" && txtPassword.Text == "calidad2024")
            {
                pnlLogin.Visible = false;
                lblMessageLogin.Visible = false;
                pnlDespliegue.Visible = true;
            }
            else
            {
                lblMessageLogin.Visible = true;
                lblMessage.ForeColor = Color.Red;
                lblMessageLogin.Text = "Usuario o contraseña incorrecto";
            }
        }

        private void preventDoubleClick()
        {
            btnLiberar.CausesValidation = false;
            btnLiberar.Attributes.Add("onclick", "if (confirm('¿Confirma que la imagen corresponde al numero de parte?')){this.value='espere por favor...';this.disabled=true;" + btnLiberar.Page.ClientScript.GetPostBackEventReference(btnLiberar, "").ToString() + ";}else{return false;}");

            // If you decide to use validation controls, you will need to use the following code
            //btnLiberar.CausesValidation = false;
            //string validationGroup = this.btnLiberar.ValidationGroup;

            //if (string.IsNullOrWhiteSpace(validationGroup))
            //{
            //    btnLiberar.Attributes.Add("onclick", "if (Page_ClientValidate()) {if (confirm('¿Confirma que la imagen corresponde al numero de parte?')){this.value='espere por favor...';this.disabled=true;" + btnLiberar.Page.ClientScript.GetPostBackEventReference(btnLiberar, "").ToString() + ";}else{return false;}}");
            //}
            //else
            //{
            //    btnLiberar.Attributes.Add("onclick", "if (Page_ClientValidate('" + validationGroup + "')) {if (confirm('¿Confirma que la imagen corresponde al numero de parte?')){this.value='espere por favor...';this.disabled=true;" + btnLiberar.Page.ClientScript.GetPostBackEventReference(btnLiberar, "").ToString() + ";}else{return false;}}");
            //}

        }
    }
}