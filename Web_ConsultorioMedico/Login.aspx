<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Interfaz_de_usuario.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Iniciar Sesión - SanaSana</title>

    <link href="Styles/login.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-layout">
            <!-- Columna izquierda: Formulario -->
            <section class="login-panel">
                <div class="login-card">
                    <!-- Logo SanaSana -->
                    <div class="login-brand">
                        <div class="brand-logo-icon">
                            <svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="currentColor" stroke-width="2.2">
                                <line x1="12" y1="5" x2="12" y2="19"></line>
                                <line x1="5" y1="12" x2="19" y2="12"></line>
                            </svg>
                        </div>
                        <div class="brand-text">
                            <span class="brand-title">SanaSana</span>
                            <span class="brand-subtitle">GESTIÓN CLÍNICA</span>
                        </div>
                    </div>

                    <div class="login-heading">
                        <h1>Bienvenido, por favor identifíquese</h1>
                        <p>Ingresá con tu usuario y contraseña.</p>
                    </div>
                    <asp:Label ID="lblLoginMensaje" runat="server" CssClass="login-error" Visible="false" role="alert"></asp:Label>

                    <!-- Campo Usuario -->
                    <div class="input-group">
                        <span class="input-icon" aria-hidden="true">
                            <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2">
                                <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path>
                                <circle cx="12" cy="7" r="4"></circle>
                            </svg>
                        </span>
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input-control" placeholder="Usuario"></asp:TextBox>
                    </div>

                    <!-- Campo Contraseña -->
                    <div class="input-group">
                        <span class="input-icon" aria-hidden="true">
                            <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2">
                                <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                                <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>
                            </svg>
                        </span>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="input-control" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" CssClass="btn-login" OnClick="btnLogin_Click" />
                    <p class="login-links"><a href="#" onclick="mostrarPanel('primerAcceso'); return false;">¿Inicias sesión por primera vez?</a></p>
                    <p class="login-links"><a href="#" onclick="mostrarPanel('recuperacion'); return false;">¿Olvidaste tu clave?</a></p>
                    <asp:Label ID="lblRecuperacion" runat="server" CssClass="login-message" Style="display:none" Text="Solicitá a Administración que restablezca tu contraseña. La clave temporal será 1234." />
                    <asp:Panel ID="pnlPrimerAcceso" runat="server" Style="display:none" CssClass="first-access-panel">
                        <h2>Activá tu cuenta</h2>
                        <p>Ingresá tu usuario, la clave temporal 1234 y elegí una nueva contraseña.</p>
                        <div class="input-group"><asp:TextBox ID="txtPrimerUsuario" runat="server" CssClass="input-control" placeholder="Usuario" autocomplete="username" /></div>
                        <div class="input-group"><asp:TextBox ID="txtClaveTemporal" runat="server" CssClass="input-control" TextMode="Password" placeholder="Clave temporal" autocomplete="current-password" /></div>
                        <div class="input-group"><asp:TextBox ID="txtNuevaPassword" runat="server" CssClass="input-control" TextMode="Password" placeholder="Nueva contraseña" autocomplete="new-password" /></div>
                        <div class="input-group"><asp:TextBox ID="txtConfirmarPassword" runat="server" CssClass="input-control" TextMode="Password" placeholder="Confirmar contraseña" autocomplete="new-password" /></div>
                        <asp:Button ID="btnPrimerAcceso" runat="server" Text="Guardar nueva contraseña" CssClass="btn-login" OnClick="btnPrimerAcceso_Click" />
                    </asp:Panel>
                </div>
            </section>

            <!-- Columna derecha: Imagen lateral -->
            <aside class="login-visual" aria-hidden="true">
                <img src="Images/login-bg.jpg" alt="bg de login" />
            </aside>
        </div>
    </form>

    <script>
        function mostrarPanel(id) {
            var panel = document.getElementById(id === 'primerAcceso' ? '<%= pnlPrimerAcceso.ClientID %>' : '<%= lblRecuperacion.ClientID %>');
            if (panel) panel.style.display = panel.style.display === 'none' ? 'block' : 'none';
        }
    </script>
</body>
</html>