<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="SnapShot.Admin.ManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <h2 class="text-center mb-4 text-dark">👥 Manage Users</h2>

        <!-- Add New User -->
        <div class="card p-4 bg-light mb-4 shadow-sm">
            <h5 class="text-primary mb-3">➕ Add New User</h5>
            <div class="row g-3">
                <div class="col-md-3">
                    <asp:TextBox ID="txtNewUsername" runat="server" CssClass="form-control" placeholder="Username" />
                </div>
                <div class="col-md-3">
                    <asp:TextBox ID="txtNewEmail" runat="server" CssClass="form-control" placeholder="Email" TextMode="Email" />
                </div>
                <div class="col-md-3">
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" />
                </div>
                <div class="col-md-2">
                    <asp:DropDownList ID="ddlNewRole" runat="server" CssClass="form-select">
                        <asp:ListItem Text="User" Value="User" />
                        <asp:ListItem Text="Admin" Value="Admin" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-1">
                    <asp:Button ID="btnAddUser" runat="server" CssClass="btn btn-primary w-100" Text="Add" OnClick="btnAddUser_Click" />
                </div>
            </div>
        </div>

        <!-- Users Table -->
        <asp:GridView ID="gvUsers" runat="server" CssClass="table table-bordered table-striped bg-light shadow"
            AutoGenerateColumns="False" DataKeyNames="UserID"
            OnRowEditing="gvUsers_RowEditing"
            OnRowCancelingEdit="gvUsers_RowCancelingEdit"
            OnRowUpdating="gvUsers_RowUpdating"
            OnRowDeleting="gvUsers_RowDeleting">

            <Columns>
                <asp:BoundField DataField="UserID" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="Username" HeaderText="Username" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Role" HeaderText="Role" />

                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button"
                    EditText="✏️ Edit" DeleteText="🗑 Delete" UpdateText="💾 Update" CancelText="❌ Cancel" />
            </Columns>
        </asp:GridView>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mt-3" />
    </div>
</asp:Content>
