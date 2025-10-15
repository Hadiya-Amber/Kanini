<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="WebApplication1.SignUp" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Sign Up</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
   <form id="form1" runat="server" class="container mt-5">
    <div class="card p-4 shadow-lg">
        <h3 class="text-center">Create Account</h3>

        <div class="mb-3">
            <label>Username</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
        </div>

        <div class="mb-3">
            <label>Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        </div>

        <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" CssClass="btn btn-primary w-100" OnClick="btnSignUp_Click" />

        <br /><br />
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success" />
    </div>
</form>
</body>
</html>
