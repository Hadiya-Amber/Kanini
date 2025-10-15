<%@ Page Title="My Favorites" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Favorites.aspx.cs" Inherits="SnapShot.User.Favorites" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2 class="text-center text-danger mb-4">❤️ My Favorite Photos</h2>

        <div class="text-end mb-3">
            <asp:Button ID="btnBackToGallery" runat="server" Text="← Back to Gallery" CssClass="btn btn-dark"
                PostBackUrl="~/User/Gallery.aspx" />
        </div>

        <asp:Repeater ID="rptFavorites" runat="server">
            <HeaderTemplate>
                <div class="row row-cols-1 row-cols-sm-2 row-cols-md-3 row-cols-lg-4 g-4">
            </HeaderTemplate>

            <ItemTemplate>
                <div class="col">
                    <div class="card h-100 shadow-sm">
                        <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="card-img-top" style="height:180px; object-fit: cover;" />
                        <div class="card-body">
                            <h6 class="fw-bold"><%# Eval("PhotoTitle") %></h6>
                            <p class="text-muted"><%# Eval("CategoryName") %></p>
                            <asp:Button ID="btnRemove" runat="server" CssClass="btn btn-outline-secondary btn-sm w-100"
                                CommandName="RemoveFavorite"
                                CommandArgument='<%# Eval("PhotoID") %>'
                                Text="❌ Remove from Favorites"
                                OnCommand="RemoveFavorite_Command" />
                        </div>
                    </div>
                </div>
            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-bold mt-3 d-block" />
    </div>
</asp:Content>
