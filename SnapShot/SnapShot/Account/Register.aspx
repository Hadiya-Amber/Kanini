<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SnapShot.Account.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-center align-items-center" style="min-height: 80vh;">
        <div class="card shadow-lg p-4" style="width: 100%; max-width: 500px;">
            <h2 class="text-center text-primary mb-4">Create New Account</h2>

            <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger mb-3" />

            <!-- ✅ Username Field -->
            <div class="mb-3">
                <asp:Label ID="lblUsername" runat="server" Text="Username:" CssClass="form-label" AssociatedControlID="txtUsername" />
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvUsername" ControlToValidate="txtUsername" runat="server" ErrorMessage="Username is required" CssClass="text-danger" Display="Dynamic" />
            </div>

            <!-- ✅ Email Field -->
            <div class="mb-3">
                <asp:Label ID="lblEmail" runat="server" Text="Email:" CssClass="form-label" AssociatedControlID="txtEmail" />
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                <asp:RequiredFieldValidator ID="rfvEmail" ControlToValidate="txtEmail" runat="server" ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic" />
            </div>

            <!-- ✅ Password Field -->
            <div class="mb-3">
                <asp:Label ID="lblPassword" runat="server" Text="Password:" CssClass="form-label" AssociatedControlID="txtPassword" />
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                <asp:RequiredFieldValidator ID="rfvPassword" ControlToValidate="txtPassword" runat="server" ErrorMessage="Password is required" CssClass="text-danger" Display="Dynamic" />
            </div>

            <!-- ✅ Role Selection -->
            <div class="mb-4">
                <asp:Label ID="lblRole" runat="server" Text="Select Role:" CssClass="form-label" AssociatedControlID="ddlRole" />
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Select Role" Value="" />
                    <asp:ListItem Text="User" Value="User" />
                    <asp:ListItem Text="Admin" Value="Admin" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvRole" ControlToValidate="ddlRole" InitialValue="" runat="server" ErrorMessage="Please select a role" CssClass="text-danger" Display="Dynamic" />
            </div>

            <!-- ✅ Register Button -->
            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary w-100" OnClick="btnRegister_Click" />

            <!-- ✅ Message Label and Login Link -->
            <div class="text-center mt-3">
                <asp:Label ID="lblMessage" runat="server" />
                <br />
                <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="~/Account/Login.aspx" CssClass="text-decoration-none text-muted">
                    Already have an account? Login here
                </asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
