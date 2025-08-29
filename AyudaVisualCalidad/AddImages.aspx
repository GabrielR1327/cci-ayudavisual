<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddImages.aspx.cs" Inherits="AyudaVisualCalidad.Contact" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server"> 
    
    <div class="container-fluid">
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
            <asp:Panel runat="server" ID="pnlAddImg" Visible="false">
                <div class="row justify-content-center align-items-center">
                    <div class="col-5">
                    <div class="row justify-content-end">
                        <table border="0">
                            <tr>
                                <td align="center" colspan="2"><h2>Agregar Imagen</h2></td>
                            </tr>

                            <tr>
                                <td><asp:Label Text="No Parte : " runat="server" /></td>
                                <td><asp:TextBox ID="txtNoParte" runat="server" /></td>
                            </tr>

                            <tr>
                                <td><asp:Label Text="Imagen" runat="server" /></td>
                                <td><asp:FileUpload ID="fileImage" runat="server" /></td>
                            </tr>

                            <tr>
                                <td align ="center" colspan="2"><asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"/></td>
                            </tr>
                            
                            <tr>
                                <td align ="center" colspan="2"><asp:Label ID="lblMessage" runat="server" Text=""/></td>
                            </tr> 
            
                            <tr>
                                <td align ="center" colspan="2"><asp:Button ID="btnView" runat="server" Text="View Image" OnClick="btnView_Click"/></td>
                            </tr>
                        </table>
                    </div>
                
                    </div>
           
                    <br />
                    <br />
                    <div class="col-7">
                        <asp:Image ID="imgPartNumber" runat="server" Height="300px" Width="300px" BorderStyle="Solid" /> 
                    </div>

                </div>
            </asp:Panel>
    </div>
</asp:Content>
