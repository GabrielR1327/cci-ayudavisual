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
            SqlConnection connIf = new SqlConnection();
            SqlConnection connIfLote = new SqlConnection();
            connIfLote.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;
            var connectionOracle = new OdbcConnection();

            try
            {
                connectionOracle.ConnectionString = ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString;
                connectionOracle.Open();
                OdbcCommand commOracle = new OdbcCommand("select case when LHPQLC <> 'Y' then 0 else 1 end as resultado from LOTHIS WHERE LHRLLT ='" + txtLote.Text + "'", connectionOracle);
                commOracle.CommandType = CommandType.Text;
                OdbcDataReader drOracle = commOracle.ExecuteReader();
                drOracle.Read();

                connIfLote.Open();
                string queryIfLote = "IF EXISTS (SELECT * FROM AVHistory WHERE Lote ='" + txtLote.Text + "') select 1 else select 0";
                SqlCommand commIfLote = new SqlCommand(queryIfLote, connIfLote);
                commIfLote.CommandType = CommandType.Text;
                SqlDataReader drIfLote = commIfLote.ExecuteReader();
                drIfLote.Read();

                // Validación 1: Formato del lote
                if (letras != "1T" || textValue.Length < 13 || textValue.Length > 13)
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "INGRESE UN NUMERO DE LOTE VALIDO";
                    lblMessage.Visible = true;
                }

                // Validación 2: Lote ya registrado en historial
                else if (drIfLote.GetInt32(0) == 1)
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "ESE LOTE YA FUE REGISTRADO, REVISAR EN HISTORIAL";
                    lblMessage.Visible = true;
                    LimpiarCampos();
                }

                // Validación 3: Lote ya registrado en Oracle
                else if (drOracle.GetInt32(0) == 1)
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "LOTE YA REGISTRADO";
                    lblMessage.Visible = true;
                    LimpiarCampos();
                }

                // Si llega aquí, todas las validaciones pasaron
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

                        if (dr.Read())
                        {
                            string itemNumber = dr.GetString(0);
                            lblItemNumber.Text = itemNumber;
                            string quantity = dr.GetDecimal(1).ToString();
                            lblQty.Text = quantity;
                            string session = dr.GetString(2);
                            lblSession.Text = session;
                            string sO = dr.GetString(3);
                            LBLSO.Text = sO;

                            imgPartNumber.ImageUrl = "~/ViewImage.aspx?PartNumber=" + lblItemNumber.Text;
                            pnlLiberar.Visible = true;
                            btnLiberar.Enabled = true;
                        }
                        else
                        {
                            lblMessage.ForeColor = Color.Red;
                            lblMessage.Text = "NO SE ENCONTRÓ INFORMACIÓN PARA ESTE LOTE";
                            lblMessage.Visible = true;
                            LimpiarCampos();
                        }
                    }
                    catch (OdbcException ex)
                    {
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Text = "ERROR AL CONSULTAR LA BASE DE DATOS";
                        lblMessage.Visible = true;
                        LimpiarCampos();
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "ERROR INESPERADO: " + ex.Message;
                lblMessage.Visible = true;
                LimpiarCampos();
            }
            finally
            {
                if (connectionOracle.State == ConnectionState.Open)
                    connectionOracle.Close();
                if (connIfLote.State == ConnectionState.Open)
                    connIfLote.Close();
            }
        }


        public void TestOdbcStoredProcedure()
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
            // VERSIÓN SIMPLIFICADA: Solo verificar que los datos estén presentes
            if (string.IsNullOrEmpty(txtLote.Text) || string.IsNullOrEmpty(lblItemNumber.Text) ||
                string.IsNullOrEmpty(lblQty.Text) || string.IsNullOrEmpty(lblSession.Text))
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "DEBE VALIDAR EL LOTE PRIMERO";
                lblMessage.Visible = true;
                return;
            }

            // Validación adicional del usuario QA
            if (string.IsNullOrEmpty(drpUserQA.Text))
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "DEBE SELECCIONAR UN USUARIO DE QA";
                lblMessage.Visible = true;
                return;
            }

            var connection = new OdbcConnection();
            SqlConnection connSql = new SqlConnection();
            SqlCommand command = new SqlCommand();
            SqlConnection conn1Sql = new SqlConnection();
            SqlCommand command1 = new SqlCommand();
            SqlConnection conn2Sql = new SqlConnection();
            SqlCommand command2 = new SqlCommand();
            SqlConnection connIf = new SqlConnection();

            string fecha = DateTime.Now.ToString("1yyMMdd");
            decimal decFecha = Convert.ToDecimal(fecha);

            string time = DateTime.Now.ToString("Hmmss");
            decimal decTime = Convert.ToDecimal(time);

            try
            {
                connection.ConnectionString = ConfigurationManager.ConnectionStrings["ODBCSite"].ConnectionString;
                connIf.ConnectionString = conn1Sql.ConnectionString = conn2Sql.ConnectionString = connSql.ConnectionString = ConfigurationManager.ConnectionStrings["SqlSite"].ConnectionString;

                // Verificar que el part number existe en inventario
                connIf.Open();
                string queryIf = "IF EXISTS (SELECT * FROM AVInventory WHERE PartNumber ='" + lblItemNumber.Text + "') select 1 else select 0";
                SqlCommand commIf = new SqlCommand(queryIf, connIf);
                commIf.CommandType = CommandType.Text;
                SqlDataReader drIf = commIf.ExecuteReader();

                drIf.Read();

                if (drIf.GetInt32(0) == 1)
                {
                    drIf.Close();
                    connIf.Close();

                    // Actualizar Oracle
                    connection.Open();
                    OdbcCommand comm = new OdbcCommand("Update LOTHIS set LHPQLC= 'Y',LHPQLU='" + drpUserQA.Text + "', " +
                        "LHCHGD='" + decFecha + "',LHCHGT='" + decTime + "',LHCHGU='" + lblSession.Text + "',LHCHGP = 'PASSQA' " +
                        " where LHRLLT ='" + txtLote.Text + "'", connection);
                    comm.CommandType = CommandType.Text;
                    comm.ExecuteNonQuery();

                    // EJECUTAR EL STORED PROCEDURE
                    TestOdbcStoredProcedure();

                    // Insertar en historial SQL Server
                    connSql.Open();
                    conn1Sql.Open();
                    conn2Sql.Open();
                    command.Connection = connSql;
                    command1.Connection = conn1Sql;
                    command2.Connection = conn2Sql;

                    command1.CommandText = "Select ID_Inventory from AVInventory where PartNumber ='" + lblItemNumber.Text + "'";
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
                    lblMessage.Text = "SE ACTUALIZARON LOS DATOS Y SE AGREGÓ UN NUEVO REGISTRO AL HISTORIAL";
                    lblMessage.Visible = true;

                    LimpiarCampos();
                    txtLote.Focus();
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "FALTA DAR DE ALTA ESE NUMERO DE PARTE";
                    lblMessage.Visible = true;
                    LimpiarCampos();
                }
            }
            catch (OdbcException Oex)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "ERROR EN LA BASE DE DATOS ORACLE: " + Oex.Message;
                lblMessage.Visible = true;
            }
            catch (SqlException SqlEx)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "ERROR EN LA BASE DE DATOS SQL SERVER: " + SqlEx.Message;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "ERROR INESPERADO: " + ex.Message;
                lblMessage.Visible = true;
            }
            finally
            {
                // Cerrar todas las conexiones
                if (connection.State == ConnectionState.Open) connection.Close();
                if (connSql.State == ConnectionState.Open) connSql.Close();
                if (conn1Sql.State == ConnectionState.Open) conn1Sql.Close();
                if (conn2Sql.State == ConnectionState.Open) conn2Sql.Close();
                if (connIf.State == ConnectionState.Open) connIf.Close();
            }
        }


        // Método auxiliar para limpiar campos
        private void LimpiarCampos()
        {
            txtLote.Text = "";
            lblItemNumber.Text = "";
            lblQty.Text = "";
            lblSession.Text = "";
            pnlLiberar.Visible = false;
            imgPartNumber.ImageUrl = "";
            LBLSO.Text = "";
            txtLote.Focus();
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