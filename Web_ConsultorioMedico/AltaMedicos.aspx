    <%@ Page Title="Medicos" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AltaMedicos.aspx.cs" Inherits="Web_ConsultorioMedico.AltaMedicos" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container text-center ">
        <h1><asp:Literal ID="litTituloFormulario" runat="server" Text="Gestión de Médicos" /></h1>
    </div>

    <div class="container ">
        <div class="row ">

            <div class="col">

                <asp:Panel ID="PnlDatosDni" runat="server">
                    <div>
                        <asp:Label ID="LbDNI" runat="server" Text="DNI Medico:" CssClass="form-label"></asp:Label>
                        <asp:TextBox ID="TxDniMedico" runat="server" CssClass="form-control" OnTextChanged="TxDniMedico_TextChange" AutoPostBack="true"></asp:TextBox>
                    </div>
                </asp:Panel>

                <div>


                    <asp:Label ID="LbNombre" runat="server" Text="Nombre:" CssClass="form-label"></asp:Label>

                    <asp:TextBox ID="TxNombre" runat="server" CssClass="form-control"></asp:TextBox>

                </div>

                <div>

                    <asp:Label ID="LbTelefono" runat="server" Text="Teléfono:" CssClass="form-label"></asp:Label>

                    <asp:TextBox ID="TxTelefono" runat="server" CssClass="form-control"></asp:TextBox>


                </div>
                <div>

                    <asp:Label ID="LbEmail" runat="server" Text="Email:" CssClass="form-label"></asp:Label>

                    <asp:TextBox ID="TxEmail" runat="server" CssClass="form-control"></asp:TextBox>


                </div>

            </div>

            <div class="col">
                <div>

                    <asp:Label ID="LbApellido" runat="server" Text="Apellido:" CssClass="form-label"></asp:Label>

                    <asp:TextBox ID="TxApellido" runat="server" CssClass="form-control"></asp:TextBox>

                </div>

                <asp:Panel ID="PnlDatosMatricula" runat="server">
                    <div>
                        <asp:Label ID="LbMatricula" runat="server" Text="Matrícula:" CssClass="form-label"></asp:Label>
                        <asp:TextBox ID="TxMatricula" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </asp:Panel>

                <asp:Panel ID="PnlDatosTelefonoAlternativo" runat="server">
                    <div>
                        <asp:Label ID="LbTelefonoAlternativo" runat="server" Text="Teléfono Alternativo:" CssClass="form-label"></asp:Label>
                        <asp:TextBox ID="TxTelefonoAlternativo" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </asp:Panel>

                <asp:Panel ID="PnlDatosEspecialidad" runat="server">
                    <div>
                        <asp:Label ID="LbEspecialidad" runat="server" Text="Especialidad:" CssClass="form-label"></asp:Label>
                        <asp:DropDownList ID="DdlEspecialidad" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                            <asp:ListItem Value="">Seleccione....</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="PnlCrearUsuario" runat="server" CssClass="form-grupo alta-medico-checkbox" style="max-width: 520px; margin-top: 20px;">
            <asp:CheckBox ID="CheckBoxCrearUsuario" runat="server" Text="¿Desea crear también el usuario del nuevo médico?" AutoPostBack="true" OnCheckedChanged="CheckBoxCrearUsuario_CheckedChanged" />
        </asp:Panel>
        <asp:Panel ID="PnlUsuarioMedico" runat="server" CssClass="form-grupo" style="max-width: 420px; margin-top: 20px;" Visible="false">
            <asp:Label ID="LbUsername" runat="server" Text="Usuario para el médico:" CssClass="form-label" AssociatedControlID="TxUsername" />
            <asp:TextBox ID="TxUsername" runat="server" CssClass="form-control" MaxLength="50" AutoPostBack="true" OnTextChanged="TxUsername_TextChanged" autocomplete="username" />
            <asp:Label ID="LbDisponibilidadUsername" runat="server" CssClass="form-ayuda" role="status" aria-live="polite" />
        </asp:Panel>
        <asp:Panel ID="PnlConfirmarPasswordAdministrador" runat="server" CssClass="form-grupo" style="max-width: 420px; margin-top: 20px;" Visible="false">
            <asp:Label ID="LblPasswordAdministrador" runat="server" Text="Tu contraseña actual de administrador:" CssClass="form-label" AssociatedControlID="TxPasswordAdministrador" />
            <asp:TextBox ID="TxPasswordAdministrador" runat="server" CssClass="form-control" TextMode="Password" autocomplete="current-password" />
            <p class="form-ayuda">El nuevo administrador recibirá la contraseña temporal 1234 y deberá cambiarla al ingresar.</p>
        </asp:Panel>
    </div>
    <div class="container align-items-center" style="margin-block: 30px;">
        <div class="row g-3 align-items-center" style="margin-bottom: 30px;">
            <div class="col">

                <asp:Button ID="BtnVolver" runat="server" Text="Volver" CssClass="clinic-button clinic-button--secondary" OnClick="BtnVolver_Click" />
                <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" CssClass="clinic-button clinic-button--primary" OnClick="BtnGuardar_Click" />


            </div>

        </div>
    </div>
</asp:Content>
