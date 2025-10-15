<%@ Page Title="Manage Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageCategories.aspx.cs" Inherits="SnapShot.Admin.ManageCategories" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="text-center text-dark mb-4">🗂️ Manage Categories</h3>

        <div class="row mb-3">
            <div class="col-md-6">
                <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control" placeholder="Enter new category" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-success w-100" OnClick="btnAdd_Click" />
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-success mb-3" />

        <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-bordered"
                      DataKeyNames="CategoryID" OnRowEditing="gvCategories_RowEditing" OnRowUpdating="gvCategories_RowUpdating"
                      OnRowCancelingEdit="gvCategories_RowCancelingEdit" OnRowDeleting="gvCategories_RowDeleting">
            <Columns>
                <asp:BoundField DataField="CategoryID" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="CategoryName" HeaderText="Category Name" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
