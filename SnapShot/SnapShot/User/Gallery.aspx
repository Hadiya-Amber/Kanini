<%@ Page Title="Gallery" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="SnapShot.User.Gallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2 class="text-center text-dark mb-4">📷 Explore Gallery</h2>

        <!-- 🔍 Search and Filter -->
        <div class="row mb-4">
            <div class="col-md-5">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="🔍 Search by photo title..." />
            </div>
            <div class="col-md-4">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnSearch" runat="server" Text="Apply Filters" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
            </div>
        </div>

        <!-- ❤️ View Favorites Button -->
        <div class="text-end mb-3">
            <asp:Button ID="btnViewFavorites" runat="server" Text="❤️ View Favorites" CssClass="btn btn-success"
                PostBackUrl="~/User/Favorites.aspx" />
        </div>

        <!-- 💾 Gallery Cards -->
        <asp:Repeater ID="rptPhotos" runat="server">
            <HeaderTemplate>
                <div class="row row-cols-1 row-cols-sm-2 row-cols-md-3 row-cols-lg-4 g-4">
            </HeaderTemplate>

            <ItemTemplate>
                <div class="col">
                    <div class="card h-100 shadow-sm">
                        <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="card-img-top" style="height: 180px; object-fit: cover;" data-bs-toggle="modal" data-bs-target="#modal<%# Eval("PhotoID") %>" />

                        <div class="card-body">
                            <h6 class="card-title fw-bold"><%# Eval("PhotoTitle") %></h6>
                            <p class="card-text text-muted mb-2"><%# Eval("CategoryName") %></p>

                         <div class="d-flex flex-wrap align-items-center gap-2 mt-2">
    <!-- Add to Favorites -->
    <asp:Button ID="btnAddFav" runat="server"
    Text='<%# GetFavoriteButtonText(Eval("PhotoID")) %>'
    CommandName="AddToFavorites"
    CommandArgument='<%# Eval("PhotoID") %>'
    CssClass="btn btn-outline-primary"
    Enabled='<%# !IsFavoriteButtonDisabled(Eval("PhotoID")) %>'
    OnCommand="btnAddFav_Command" />


    <!-- Like Button -->
    <asp:Button ID="btnLike" runat="server" Text="❤️ Like"
        CommandName="LikePhoto"
        CommandArgument='<%# Eval("PhotoID") %>'
        CssClass="btn btn-outline-danger"
        OnCommand="btnLike_Command" />

    <!-- Like Count -->
    <asp:Label ID="lblLikeCount" runat="server"
        Text='<%# GetLikeCount(Eval("PhotoID")) %>'
        CssClass="badge bg-danger" />
</div>
<div class="card-body text-center">
                
               <a href='<%# ResolveUrl("~/User/DownloadPhoto.aspx?file=" + Eval("PhotoPath")) %>' class="btn btn-sm btn-success">
    ⬇️ Download
</a>

            </div>



                        </div>
                    </div>
                </div>

                <!-- Modal -->
                <div class="modal fade" id="modal<%# Eval("PhotoID") %>" tabindex="-1" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered modal-lg">
                        <div class="modal-content">
                            <div class="modal-body p-0">
                                <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="img-fluid w-100 rounded" />
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
