<%@ Page Title="Usuarios " Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="Web_ConsultorioMedico.Usuarios" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <p>Al restablecer una cuenta activa, su contraseña temporal será <strong>1234</strong> y deberá cambiarla en el próximo inicio de sesión.</p>
        <asp:Label ID="lblResultado" runat="server" Visible="false" CssClass="form-exito" />
        <asp:Panel ID="pnlAgregarUsuario" runat="server" CssClass="form-grupo usuarios-add-panel" Visible="false">
            <h2>Agregar usuario a un médico</h2>
            <asp:Panel ID="pnlMedicosDisponibles" runat="server">
                <asp:Label ID="lblMedicoDisponible" runat="server" Text="Médico registrado:" CssClass="form-label" AssociatedControlID="ddlMedicosDisponibles" />
                <asp:DropDownList ID="ddlMedicosDisponibles" runat="server" CssClass="form-control" />
                <asp:Label ID="lblUsernameNuevo" runat="server" Text="Nombre de usuario:" CssClass="form-label" AssociatedControlID="txtUsernameNuevo" />
                <asp:TextBox ID="txtUsernameNuevo" runat="server" CssClass="form-control" autocomplete="username" />
                <p class="form-ayuda">La contraseña inicial será 1234 y deberá cambiarse en el primer ingreso.</p>
                <asp:Button ID="btnCrearUsuario" runat="server" Text="Crear usuario" CssClass="clinic-button clinic-button--primary" OnClick="btnCrearUsuario_Click" />
            </asp:Panel>
            <asp:Panel ID="pnlSinMedicosDisponibles" runat="server" Visible="false">
                <p>El médico ya debe estar registrado, ¿desea registrarlo?</p>
                <asp:HyperLink ID="lnkRegistrarMedico" runat="server" NavigateUrl="~/AltaMedicos.aspx" Text="Registrar médico" CssClass="clinic-button clinic-button--primary" />
            </asp:Panel>
        </asp:Panel>
        <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="IdUsuario"
            CssClass="clinic-table usuarios-table" EmptyDataText="No hay usuarios registrados."
            OnRowCommand="gvUsuarios_RowCommand">
            <Columns>
                <asp:BoundField DataField="Username" HeaderText="Usuario" />
                <asp:CheckBoxField DataField="Activo" HeaderText="Activo" ReadOnly="true" />
                <asp:CheckBoxField DataField="requiereCambioPassword" HeaderText="Debe cambiar clave" ReadOnly="true" />
                <asp:TemplateField HeaderText="Acción">
                    <ItemTemplate>
                        <asp:Button ID="btnRestablecer" runat="server" Text="Restablecer contraseña" CssClass="clinic-button clinic-button--warning clinic-button--small"
                            CommandName="Restablecer" CommandArgument='<%# Eval("IdUsuario") %>'
                            Enabled='<%# Eval("Activo") %>'
                            OnClientClick="return confirm('¿Restablecer la contraseña de este usuario a 1234? Deberá cambiarla al iniciar sesión.');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
