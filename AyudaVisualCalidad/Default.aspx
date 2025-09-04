<%@ Page Title="CCI Calidad v.1.1" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AyudaVisualCalidad._Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
  
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="container-fluid"> 
        <div class="row justify-content-center align-items-center" >
            <div class="col-lg-8 col-12">
                <asp:UpdatePanel ID="upPnlInfo" runat="server">
                    <Triggers></Triggers>
                    <ContentTemplate>



                        <asp:Panel ID="pnlLogin" runat="server">
                            <div class="row justify-content-center align-items-center">
                                <table>
                                    <tr>
                                        <td colspan="2" align="center">
                                            <h2>Login</h2>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left">
                                            <asp:Label Text="Username : " runat="server" Font-Size="18px"  />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="left">
                                            <asp:Label Text="Password : " runat="server" Font-Size="18px"  />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"  TextMode="Password" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center">
                                            <asp:Button ID="btnEnter" Text="Entrar" CssClass="btn btn-primary" runat="server" OnClick="btnEnter_Click"/>
                                        </td>
                                    </tr>
                   
                                </table>
                                <br />
                             </div>
                             <div class="row justify-content-center align-items-center">
                                <asp:Label ID="lblMessageLogin" Text="" runat="server" Visible="false" />
                             </div>   
                        </asp:Panel>




                        <asp:Panel runat="server" ID="pnlDespliegue" Visible="false">
                            <div class="row justify-content-center align-items-center">
                                <div class="col justify-content-center">
                                    <div class="row justify-content-end">
                                         <table border="0">
                                    <tr>
                                        <td align="right">
                                            <asp:Label Text="Numero de Lote : " runat="server" Font-Size="16px" Font-Bold="true"/>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtLote" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:Label Text="No. Parte : " runat="server" Font-Size="16px" Font-Bold="true" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblItemNumber" Text="" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">    
                                            <asp:Label Text="Session : " runat="server" Font-Size="16px" Font-Bold="true"   />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSession" Text="" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">    
                                            <asp:Label Text="Cantidad : " runat="server" Font-Size="16px" Font-Bold="true"/>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblQty" Text="" runat="server" />
                                        </td>
                                    </tr>
                                     <tr>
                                        <td align="right">    
                                            <asp:Label Text="SO : " runat="server" Font-Size="16px" Font-Bold="true"/>
                                        </td>
                                        <td>
                                            <asp:Label ID="LBLSO" Text="" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnResponse" Text="View" runat="server" BorderStyle="None" BackColor="white" ForeColor="white" OnClick="btnResponse_Click"/>
                                        </td>
                                    </tr>
                                </table>
                                    </div>
                               
                                </div>
                                <div class="col">
                                    <asp:Panel ID="pnlLiberar" runat="server" Visible="false">
                                        <table>
                                        <tr align="center">
                                            <asp:Label Text="Liberar" runat="server" Font-Bold="true" Font-Size="18px" />
                                        </tr>
                                        <tr>
                                           <td>
                                               <asp:DropDownList ID="drpUserQA" runat="server"></asp:DropDownList>
                                           </td>
                                            <td>
                                                <asp:Button ID="btnLiberar" Text="Liberar" runat="server" OnClick="btnLiberar_Click"  OnClientClick="return confirm('¿Está seguro de liberar este lote?');"/>
                                            </td>
                                        </tr>
                                    </table>
                                    </asp:Panel>
                                
                                </div>
                            </div>
                            <div class="row justify-content-center" >                     
                                <asp:Label ID="lblMessage" Text="" runat="server" Visible="false"/>                           
                            </div>
                            <div class="row justify-content-center" >                     
                                    <asp:Image ID="imgPartNumber" runat="server" Height="450px" Width="700px" BorderStyle="None" />                            
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>  
            </div>
        </div>
 </div>
</asp:Content>
