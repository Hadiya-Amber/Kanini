<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="SnapShot.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="mb-4 text-center">
            <h2 class="fw-bold text-dark">👋 Welcome, <asp:Label ID="lblAdminName" runat="server" CssClass="text-primary" /> (Admin)</h2>
            <p class="text-muted">Here's a quick overview of your SnapShot platform</p>
        </div>

        <div class="row g-4">
            <!-- USERS -->
            <div class="col-md-3">
                <div class="card border-0 bg-gradient shadow-sm" style="background-color: #d9d9d9;">
                    <div class="card-body text-center">
                        <h5 class="text-secondary">👥 Users</h5>
                        <asp:Label ID="lblUsers" runat="server" CssClass="fs-1 fw-semibold text-dark" />
                    </div>
                </div>
            </div>

            <!-- PHOTOS -->
            <div class="col-md-3">
                <div class="card border-0 bg-gradient shadow-sm" style="background-color: #c5c5c5;">
                    <div class="card-body text-center">
                        <h5 class="text-secondary">📸 Photos</h5>
                        <asp:Label ID="lblPhotos" runat="server" CssClass="fs-1 fw-semibold text-dark" />
                    </div>
                </div>
            </div>

            <!-- LIKES -->
            <div class="col-md-3">
                <div class="card border-0 bg-gradient shadow-sm" style="background-color: #b0b0b0;">
                    <div class="card-body text-center">
                        <h5 class="text-secondary">❤️ Likes</h5>
                        <asp:Label ID="lblLikes" runat="server" CssClass="fs-1 fw-semibold text-dark" />
                    </div>
                </div>
            </div>

            <!-- FAVORITES -->
            <div class="col-md-3">
                <div class="card border-0 bg-gradient shadow-sm" style="background-color: #9c9c9c;">
                    <div class="card-body text-center">
                        <h5 class="text-secondary">⭐ Favorites</h5>
                        <asp:Label ID="lblFavorites" runat="server" CssClass="fs-1 fw-semibold text-dark" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Admin Actions -->
        <div class="mt-5 text-center">
            <asp:HyperLink NavigateUrl="ManageUsers.aspx" runat="server" CssClass="btn btn-outline-dark btn-lg me-3">
                👤 Manage Users
            </asp:HyperLink>

            <asp:HyperLink NavigateUrl="ManagePhotos.aspx" runat="server" CssClass="btn btn-outline-dark btn-lg me-3">
                🖼️ Manage Photos
            </asp:HyperLink>

             <asp:HyperLink NavigateUrl="ManageCategories.aspx" runat="server" CssClass="btn btn-outline-dark btn-lg me-3">
        📂 Manage Categories
    </asp:HyperLink>

            <asp:HyperLink NavigateUrl="DisconnectedPhotoEditor.aspx" runat="server" CssClass="btn btn-outline-dark btn-lg">
                📦 Bulk Photo Editor
            </asp:HyperLink>

            <asp:Button ID="btnViewDownloads" runat="server" Text="📥 View Photo Downloads"
    CssClass="btn btn-info mb-3" PostBackUrl="~/Admin/DownloadedPhotos.aspx" />

        </div>
    </div>
</asp:Content>
