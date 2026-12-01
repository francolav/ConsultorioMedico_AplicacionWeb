<%@ Page Title="Recepcion" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Recepcion.aspx.cs" Inherits="Web_ConsultorioMedico.Recepcion" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">



    <div class="container text-center">
        <div class="row align-items-start">
            <div class="col col-md-6">
                <div>
                    <h3>Medicos de turno </h3>
                </div>

                <asp:GridView CssClass="clinic-table" ID="GvMedicosTurno" runat="server" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="NombreCompleto" HeaderText="Médico" />
                        <asp:TemplateField HeaderText="Especialidades">
                            <ItemTemplate>
                                <%# Eval("NombresEspecialidades") != null ? string.Join(", ", (System.Collections.Generic.List<string>)Eval("NombresEspecialidades")) : "" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="matricula" HeaderText="Matrícula" />
                    </Columns>
                </asp:GridView>
            </div>

            <div class="col">
                <h3>Turnos en Proceso</h3>
                <div align="center" style="width: 300px; height: 200px; background-color: blueviolet;">
                    <h1>FALTA GRIDVIEW</h1>
                </div>
                <asp:GridView ID="GvTurnosEnProceso" runat="server" CssClass="clinic-table"></asp:GridView>
            </div>
        </div>

        <div style="margin-top: 50px;">
            <h2>Gestion de Turnos
            </h2>
        </div>
    </div>
    <div class="row align-items-start" style="margin-top: 30px;">
        <div class="col">
        </div>
        <div class="col" align="center">

            <asp:Button ID="BtnNuevoTurno" runat="server" Text="Nuevo turno" CssClass="clinic-button clinic-button--primary" OnClick="BtnNuevoTurno_Click" />
        </div>
        <div class="col" align="center">
            <asp:Button ID="BtnConsultarTurno" runat="server" Text="Consultar turno" CssClass="clinic-button clinic-button--secondary" OnClick="BtnConsultarTurnos_Click" />
        </div>
        <div class="col">
        </div>

    </div>
    <div style="margin-top: 50px; margin-block-end: 100px;">

        <asp:Panel ID="PnConsultarTurno" runat="server" CssClass="form-group">
            <div class="row align-items-start">
                <div class="col" align="right">
                    <label for="Buscar Por" class="form-label">Buscar por:</label>
                </div>
                <div class="col">
                    <asp:DropDownList ID="DdlBuscarPor" runat="server" CssClass="form-control">
                        <asp:ListItem Value="Apellido">Apellido</asp:ListItem>
                        <asp:ListItem Value="DNI">DNI</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col">
                    <asp:TextBox ID="TxtBuscar" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col">
                    <asp:Button ID="BtnBuscar" runat="server" Text="Buscar" CssClass="clinic-button clinic-button--primary" />
                </div>
            </div>
            <div class="container-text-center">
                <asp:GridView ID="GvTurnos" runat="server" CssClass="clinic-table"></asp:GridView>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
