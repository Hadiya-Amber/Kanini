<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SnapShot.Account.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-center align-items-center" style="min-height: 80vh;">
        <div class="card shadow-lg p-4" style="width: 100%; max-width: 450px;">
            <h2 class="text-center text-success mb-4">Welcome Back!</h2>

            <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />

            <div class="mb-3">
                <asp:Label ID="lblUsername" runat="server" Text="Username:" CssClass="form-label" />
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ControlToValidate="txtUsername" runat="server" ErrorMessage="Required" CssClass="text-danger" />
            </div>

            <div class="mb-4">
                <asp:Label ID="lblPassword" runat="server" Text="Password:" CssClass="form-label" />
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator ControlToValidate="txtPassword" runat="server" ErrorMessage="Required" CssClass="text-danger" />
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-success w-100" OnClick="btnLogin_Click" />

            <div class="text-center mt-3">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />
                <br />
                <asp:HyperLink ID="hlSignUp" runat="server" NavigateUrl="~/Account/Register.aspx" CssClass="text-decoration-none text-muted">
                    New user? Sign up here
                </asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
