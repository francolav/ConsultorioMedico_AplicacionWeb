<%@ Page Title="Tu Agenda" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Agenda.aspx.cs" Inherits="Web_ConsultorioMedico.Agenda" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="agenda-layout">
        <section class="agenda-panel agenda-panel--turnos">
            <h2>Turnos asignados</h2>
            <asp:Label ID="lblMensaje" runat="server" CssClass="agenda-message" Visible="false" />
            <asp:GridView ID="gvAgenda" runat="server" AutoGenerateColumns="false" DataKeyNames="Id" CssClass="clinic-table agenda-table" EmptyDataText="No hay turnos para hoy." OnRowCommand="gvAgenda_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Hora" HeaderText="Hora" DataFormatString="{0:hh\:mm}" />
                    <asp:BoundField DataField="PacienteNombre" HeaderText="Paciente" />
                    <asp:BoundField DataField="EspecialidadNombre" HeaderText="Especialidad" />
                    <asp:BoundField DataField="EstadoDescripcion" HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Historia médica">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnVerHistoria" runat="server" CommandName="VerHistoria" CommandArgument='<%# Eval("Id") %>' Text="Ver Historia Médica" CssClass="clinic-button clinic-button--primary clinic-button--small" CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </section>

        <section class="agenda-panel agenda-panel--detalle">
            <h2>Detalle del paciente</h2>
            <p class="agenda-hint">Seleccioná un turno para consultar los datos y registrar el detalle de la consulta.</p>
            <asp:Panel ID="pnlDetallePaciente" runat="server" Visible="false">
                <dl class="agenda-patient-details">
                    <div><dt>Nombre</dt><dd><asp:Label ID="lblNombrePaciente" runat="server" /></dd></div>
                    <div><dt>Apellido</dt><dd><asp:Label ID="lblApellidoPaciente" runat="server" /></dd></div>
                    <div><dt>Edad</dt><dd><asp:Label ID="lblEdadPaciente" runat="server" /></dd></div>
                    <div><dt>Teléfono</dt><dd><asp:Label ID="lblTelefonoPaciente" runat="server" /></dd></div>
                    <div><dt>Email</dt><dd><asp:Label ID="lblEmailPaciente" runat="server" /></dd></div>
                </dl>
                <h3>Consultas anteriores</h3>
                <asp:GridView ID="gvHistorialPaciente" runat="server" AutoGenerateColumns="false" CssClass="clinic-table agenda-history-table" EmptyDataText="No hay consultas anteriores registradas.">
                    <Columns>
                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Diagnostico" HeaderText="Detalle" />
                    </Columns>
                </asp:GridView>
                <div class="agenda-consultation-form">
                    <asp:Label ID="lblDetalleConsulta" runat="server" AssociatedControlID="txtDetalleConsulta" CssClass="form-label" Text="Detalle de la consulta" />
                    <asp:TextBox ID="txtDetalleConsulta" runat="server" TextMode="MultiLine" Rows="5" MaxLength="200" CssClass="form-control" />
                    <small>Máximo 200 caracteres.</small>
                    <asp:Button ID="btnGuardarConsulta" runat="server" Text="Guardar consulta" CssClass="clinic-button clinic-button--primary" OnClick="btnGuardarConsulta_Click" />
                </div>
            </asp:Panel>
            <asp:Label ID="lblEstadoConsulta" runat="server" CssClass="agenda-message" />
        </section>
    </div>
</asp:Content>
