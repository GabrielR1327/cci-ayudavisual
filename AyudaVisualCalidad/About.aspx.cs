using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Odbc;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;

namespace AyudaVisualCalidad
{
    public partial class About : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fullGrid();
            }
        }


        
        public void fullGrid()
        {
            dataList.SelectCommand = "select a.SO, a.Lote, a.Quantity, b.PartNumber, c.Name as Usuario, a.GeneratedBy as Session, a.DatePass from AVHistory as a inner join AVInventory as b on b.ID_Inventory = a.ID_Inventory inner join AVUsersQuality as c on c.ID_User = a.ID_User where a.Lote LIKE '%"+txt_busqueda.Text+ "%' or b.PartNumber LIKE '%" + txt_busqueda.Text + "%' or SO LIKE '%" + txt_busqueda.Text + "%' order by a.DatePass desc";
            dataList.DataBind();
        }



        protected void gridHistory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            fullGrid();
        }

        protected void txt_busqueda_TextChanged(object sender, EventArgs e)
        {
            fullGrid();
        }
    }
}