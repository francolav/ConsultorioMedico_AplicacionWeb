<%@ Page Title="Gestión de Médicos " Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="GestionMedicos.aspx.cs" Inherits="Web_ConsultorioMedico.GestionMedicos" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="agenda-layout recepcion-layout">
        <section class="agenda-panel">
            <div class="professionals-panel-header">
                <h2>Profesionales</h2>
                <asp:LinkButton ID="btnModificarMedico" runat="server" Text="Modificar Médico" CssClass="clinic-button clinic-button--secondary" OnClick="btnModificarMedico_Click" CausesValidation="false" />
            </div>
            <asp:GridView ID="GvMedicos" runat="server" AutoGenerateColumns="False" CssClass="clinic-table agenda-table"
                AllowPaging="true" PageSize="10" DataKeyNames="Id"
                OnRowCommand="GvMedicos_RowCommand"
                OnRowDeleting="GvMedicos_RowDeleting"
                OnPageIndexChanging="GvMedicos_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre Completo" />
                    <asp:BoundField DataField="Dni" HeaderText="DNI" />
                    <asp:BoundField DataField="Matricula" HeaderText="Matrícula" />
                    <asp:BoundField DataField="Especialidades" HeaderText="Especialidades" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnVerTurnos" runat="server" CommandName="VerTurnos" CommandArgument='<%# Eval("Id") %>' Text="Ver turnos" CssClass="clinic-button clinic-button--primary clinic-button--small" CausesValidation="false" />
                            <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Delete" Text="Eliminar" CssClass="clinic-button clinic-button--danger clinic-button--small" OnClientClick="return confirm('¿Está seguro de que desea eliminar este médico?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </section>

        <asp:Panel ID="pnlSeleccionarMedico" runat="server" CssClass="clinic-modal" Visible="false">
            <section class="clinic-modal__dialog" role="dialog" aria-modal="true" aria-labelledby="tituloSeleccionarMedico">
                <h2 id="tituloSeleccionarMedico">Selecciona el Médico a Modificar</h2>
                <asp:Label ID="lblSeleccionarMedico" runat="server" AssociatedControlID="ddlMedicoModificar" CssClass="form-label" Text="Médico" />
                <asp:DropDownList ID="ddlMedicoModificar" runat="server" CssClass="form-control" />
                <asp:Label ID="lblErrorSeleccionMedico" runat="server" CssClass="form-ayuda" Visible="false" />
                <div class="clinic-modal__actions">
                    <asp:Button ID="btnCancelarSeleccionMedico" runat="server" Text="Cancelar" CssClass="clinic-button clinic-button--secondary" OnClick="btnCancelarSeleccionMedico_Click" CausesValidation="false" />
                    <asp:Button ID="btnConfirmarSeleccionMedico" runat="server" Text="Continuar" CssClass="clinic-button clinic-button--primary" OnClick="btnConfirmarSeleccionMedico_Click" />
                </div>
            </section>
        </asp:Panel>

        <section class="agenda-panel">
            <h2>Turnos futuros</h2>
            <asp:Label ID="lblTurnosMedico" runat="server" CssClass="agenda-hint" Text="Seleccioná Ver turnos en un profesional para consultar sus turnos." />
            <asp:GridView ID="GvTurnosMedico" runat="server" AutoGenerateColumns="false" CssClass="clinic-table agenda-table" EmptyDataText="El profesional seleccionado no tiene turnos futuros.">
                <Columns>
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Hora" HeaderText="Hora" DataFormatString="{0:hh\:mm}" />
                    <asp:BoundField DataField="PacienteNombre" HeaderText="Paciente" />
                    <asp:BoundField DataField="EspecialidadNombre" HeaderText="Especialidad" />
                    <asp:BoundField DataField="EstadoDescripcion" HeaderText="Estado" />
                </Columns>
            </asp:GridView>
        </section>
    </div>
</asp:Content>
