<%@ Page Title="Resumen Médico " Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ResumenMedicos.aspx.cs" Inherits="Web_ConsultorioMedico.ResumenMedicos" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container resumen-medicos">
        <asp:Panel ID="pnlResumenMedico" runat="server" Visible="false">
            <p>Turnos confirmados para hoy: <asp:Label ID="lblTurnosHoy" runat="server" Text="0" /></p>
            <!--<p>Turnos próximos (7 días): <asp:Label ID="lblTurnosProximos" runat="server" Text="0" /></p>-->
            <asp:Label ID="lblMensaje" runat="server" Visible="false" />
        </asp:Panel>
        <asp:Panel ID="pnlResumenAdministracion" runat="server" Visible="false">
            <p>Bienvenido. Desde el menú de navegación podés administrar profesionales, pacientes, turnos, obras sociales y usuarios.</p>
        </asp:Panel>
    </div>
</asp:Content>
