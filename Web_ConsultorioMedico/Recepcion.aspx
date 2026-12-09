<%@ Page Title="Recepcion " Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Recepcion.aspx.cs" Inherits="Web_ConsultorioMedico.Recepcion" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="agenda-layout recepcion-layout">
        <section class="agenda-panel">
            <h2>Médicos de turno hoy</h2>
            <asp:GridView CssClass="clinic-table agenda-table" ID="GvMedicosTurno" runat="server" AutoGenerateColumns="false" EmptyDataText="No hay médicos con agenda para hoy.">
                <Columns>
                    <asp:BoundField DataField="NombreCompleto" HeaderText="Médico" />
                    <asp:BoundField DataField="Especialidades" HeaderText="Especialidades" />
                    <asp:BoundField DataField="HorarioTurno" HeaderText="Horario" />
                </Columns>
            </asp:GridView>
        </section>

        <section class="agenda-panel">
            <h2>Consultar turnos</h2>
            <asp:Label ID="lblResultadoTurnos" runat="server" CssClass="agenda-hint" Text="Usá Consultar turno en el encabezado para buscar por apellido o DNI." />
            <asp:Panel ID="PnConsultarTurno" runat="server" CssClass="recepcion-search">
                <div class="recepcion-search-field">
                    <asp:Label ID="lblBuscarPor" runat="server" AssociatedControlID="DdlBuscarPor" CssClass="form-label" Text="Buscar por" />
                    <asp:DropDownList ID="DdlBuscarPor" runat="server" CssClass="form-control">
                        <asp:ListItem Value="Apellido">Apellido</asp:ListItem>
                        <asp:ListItem Value="DNI">DNI</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="recepcion-search-field">
                    <asp:Label ID="lblCriterioBusqueda" runat="server" AssociatedControlID="TxtBuscar" CssClass="form-label" Text="Apellido o DNI" />
                    <asp:TextBox ID="TxtBuscar" runat="server" CssClass="form-control" />
                </div>
                <asp:Button ID="BtnBuscar" runat="server" Text="Buscar" CssClass="clinic-button clinic-button--primary" OnClick="BtnBuscar_Click" CausesValidation="false" />
            </asp:Panel>
            <asp:GridView ID="GvTurnos" runat="server" CssClass="clinic-table agenda-table" AutoGenerateColumns="false" DataKeyNames="Id" EmptyDataText="Realizá una búsqueda para ver turnos." OnRowCommand="GvTurnos_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Hora" HeaderText="Hora" DataFormatString="{0:hh\:mm}" />
                    <asp:BoundField DataField="PacienteNombre" HeaderText="Paciente" />
                    <asp:BoundField DataField="EspecialidadNombre" HeaderText="Especialidad" />
                    <asp:BoundField DataField="EstadoDescripcion" HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnReprogramar" runat="server" CommandName="Reprogramar" CommandArgument='<%# Eval("Id") %>' Text="Reprogramar" CssClass="clinic-button clinic-button--secondary clinic-button--small" CausesValidation="false" Visible='<%# Convert.ToInt32(Eval("Estado")) == 1 || Convert.ToInt32(Eval("Estado")) == 2 %>' />
                            <asp:LinkButton ID="btnCancelarTurno" runat="server" CommandName="Cancelar" CommandArgument='<%# Eval("Id") %>' Text="Cancelar" CssClass="clinic-button clinic-button--danger clinic-button--small" CausesValidation="false" OnClientClick="return confirm('¿Confirmás cancelar este turno?');" Visible='<%# Convert.ToInt32(Eval("Estado")) == 1 || Convert.ToInt32(Eval("Estado")) == 2 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </section>
    </div>

    <asp:Panel ID="pnlReprogramarTurno" runat="server" CssClass="clinic-modal" Visible="false">
        <section class="clinic-modal__dialog" role="dialog" aria-modal="true" aria-labelledby="tituloReprogramarTurno">
            <h2 id="tituloReprogramarTurno">Reprogramar turno</h2>
            <div class="recepcion-reschedule-fields">
                <div class="recepcion-search-field">
                    <asp:Label ID="lblNuevaFecha" runat="server" AssociatedControlID="txtNuevaFecha" CssClass="form-label" Text="Nueva fecha" />
                    <asp:TextBox ID="txtNuevaFecha" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="recepcion-search-field">
                    <asp:Label ID="lblNuevaHora" runat="server" AssociatedControlID="txtNuevaHora" CssClass="form-label" Text="Nueva hora" />
                    <asp:TextBox ID="txtNuevaHora" runat="server" TextMode="Time" CssClass="form-control" />
                </div>
            </div>
            <asp:Label ID="lblErrorReprogramar" runat="server" CssClass="agenda-message" Visible="false" />
            <div class="clinic-modal__actions">
                <asp:Button ID="btnCancelarReprogramacion" runat="server" Text="Volver" CssClass="clinic-button clinic-button--secondary" OnClick="btnCancelarReprogramacion_Click" CausesValidation="false" />
                <asp:Button ID="btnConfirmarReprogramacion" runat="server" Text="Guardar reprogramación" CssClass="clinic-button clinic-button--primary" OnClick="btnConfirmarReprogramacion_Click" />
            </div>
        </section>
    </asp:Panel>
</asp:Content>
