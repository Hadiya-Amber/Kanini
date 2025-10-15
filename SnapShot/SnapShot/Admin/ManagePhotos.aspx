<%@ Page Title="Manage Photos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManagePhotos.aspx.cs" Inherits="SnapShot.Admin.ManagePhotos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2 class="text-center text-dark mb-4">📸 Manage Photos</h2>

        <!-- Upload Section -->
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card p-4 mb-4 shadow" style="background-color: #f1f1f1; border-left: 5px solid #6c757d;">
                    <h4 class="mb-3 text-center text-dark">Upload New Photo</h4>
                    <asp:Label ID="lblMessage" runat="server" CssClass="fw-bold d-block text-center" />

                    <div class="mb-3">
                        <asp:Label runat="server" Text="Title:" CssClass="form-label text-dark" />
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control border-dark-subtle" />
                    </div>

                    <div class="mb-3">
                        <asp:Label runat="server" Text="Select Category:" CssClass="form-label text-dark" />
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select border-dark-subtle" />
                    </div>

                    <div class="mb-3">
                        <asp:Label runat="server" Text="Select Image:" CssClass="form-label text-dark" />
                        <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control border-dark-subtle" />
                    </div>

                    <asp:Button ID="btnUpload" runat="server" Text="Upload Photo" CssClass="btn btn-secondary w-100" OnClick="btnUpload_Click" />
                </div>
            </div>
        </div>

        <!-- Edit Section -->
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card p-4 mb-4 shadow" style="background-color: #e4e4e4; border-left: 5px solid #6c757d;">
                    <h4 class="mb-3 text-center text-dark">Update Photo Details</h4>

                    <asp:Label ID="lblEditMessage" runat="server" CssClass="text-success d-block text-center" />
                    <asp:HiddenField ID="hfPhotoID" runat="server" />

                    <div class="mb-3">
                        <asp:Label runat="server" Text="New Title:" CssClass="form-label text-dark" />
                        <asp:TextBox ID="txtEditTitle" runat="server" CssClass="form-control border-dark-subtle" />
                    </div>

                    <div class="mb-3">
                        <asp:Label runat="server" Text="Change Category:" CssClass="form-label text-dark" />
                        <asp:DropDownList ID="ddlEditCategory" runat="server" CssClass="form-select border-dark-subtle" />
                    </div>


                    <asp:Button ID="btnUpdate" runat="server" Text="Update Photo" CssClass="btn btn-dark w-100" OnClick="btnUpdate_Click" />
                </div>
            </div>
        </div>

        <!-- Filter Dropdown -->
        <div class="row mb-3 justify-content-end">
            <div class="col-md-4">
                <asp:DropDownList ID="ddlFilterCategory" runat="server" AutoPostBack="true" CssClass="form-select border-dark-subtle" OnSelectedIndexChanged="ddlFilterCategory_SelectedIndexChanged" />
            </div>
        </div>

        <!-- Photo GridView -->
        <asp:GridView ID="gvPhotos" runat="server" AutoGenerateColumns="False" DataKeyNames="PhotoID"
            OnRowCommand="gvPhotos_RowCommand" CssClass="table table-bordered table-hover text-center align-middle">
            <Columns>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="EditPhoto" CommandArgument='<%# Eval("PhotoID") %>' CssClass="btn btn-sm btn-outline-dark me-2" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeletePhoto" CommandArgument='<%# Eval("PhotoID") %>' CssClass="btn btn-sm btn-outline-danger" OnClientClick="return confirm('Delete this photo?');" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="PhotoTitle" HeaderText="Title" />
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="img-thumbnail border" style="height:100px; width:100px; object-fit:cover;" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                <asp:BoundField DataField="UploadDate" HeaderText="Uploaded On" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
