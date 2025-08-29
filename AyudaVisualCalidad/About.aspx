<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="AyudaVisualCalidad.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
  

   <div class="container-fluid">
       
        <div class="row justify-content-center align-items-center">
            <table>
                <tr>
                    <td>BUSQUEDA : </td>
                    <td><asp:TextBox ID="txt_busqueda" runat="server" AutoPostBack="true" CssClass="form-control" OnTextChanged="txt_busqueda_TextChanged"/></td>
                </tr>
            </table>
            
        </div>
        <div class="row justify-content-center align-items-center">
            <asp:GridView id="gridHistory" DataSourceID="dataList" Runat="Server"  CssClass="table  table-bordered table-condensed table-responsive table-hover"  PageSize="20" AllowSorting="True" AutoGenerateColumns="false"
                          DataKeyNames="Lote"  AllowPaging="true" OnPageIndexChanging="gridHistory_PageIndexChanging" >
                <Columns>                                           
                    <asp:BoundField DataField="Lote" HeaderText="No. Lote" InsertVisible="False" ReadOnly="True" SortExpression="Lote"/>
                    <asp:BoundField DataField="PartNumber" HeaderText="No. Parte" SortExpression="PartNumber"/>
                    <asp:BoundField DataField="Quantity" HeaderText="Order Qty"  SortExpression="Quantity"  />	                                    
                    <asp:BoundField DataField="Usuario" HeaderText="Q.A User"  SortExpression="Usuario"  />	 
                    <asp:BoundField DataField="Session" HeaderText="Session"  SortExpression="Session"  />	 
                    <asp:BoundField DataField="DatePass" HeaderText="Fecha de liberacion"  SortExpression="DatePass"  />	 
                </Columns>
           </asp:GridView>	                                    
        </div>
    </div>

    <asp:SqlDataSource ID="dataList" runat="server"
		ConnectionString="<%$ connectionStrings:SqlSite %>"
		ProviderName="System.Data.SqlClient">
	</asp:SqlDataSource>
    
</asp:Content>
