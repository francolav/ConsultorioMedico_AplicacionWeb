<%@ Page Title="Gestión de Médicos " Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="GestionMedicos.aspx.cs" Inherits="Web_ConsultorioMedico.GestionMedicos" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container text-center">
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GvMedicos" runat="server" AutoGenerateColumns="False" CssClass="clinic-table"
                    AllowPaging="true" PageSize="10" DataKeyNames="Id"
                    OnSelectedIndexChanged="GvMedicos_SelectedIndexChanged"
                    OnRowDeleting="GvMedicos_RowDeleting"
                    OnPageIndexChanging="GvMedicos_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="nombreCompleto" HeaderText="Nombre Completo" />
                        <asp:BoundField DataField="Dni" HeaderText="DNI" />
                        <asp:BoundField DataField="Matricula" HeaderText="Matrícula" />
                        <asp:TemplateField HeaderText="Especialidades">
                            <ItemTemplate>
                                <%#  Eval("NombresEspecialidades") != null ? string.Join(", ", (System.Collections.Generic.List<string>)Eval("NombresEspecialidades")) : "" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEditar" runat="server" CommandName="Select" Text="Modificar" CssClass="clinic-button clinic-button--primary clinic-button--small" />
                                <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Delete" Text="Eliminar" CssClass="clinic-button clinic-button--danger clinic-button--small" OnClientClick="return confirm('¿Está seguro de que desea eliminar este médico?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="row mt-3">
            <div class="col-md-12 text-right">
                
                <asp:Button ID="btnAgregarMedico" runat="server" Text="Agregar Médico" CssClass="clinic-button clinic-button--primary" OnClick="btnAgregarMedico_Click" />
            </div>
        </div>
    </div>
</asp:Content>
