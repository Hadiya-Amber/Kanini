<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewAlbums.aspx.cs" Inherits="PhotoGalleryApp.Pages.ViewAlbums" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>View Gallery</title>
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background: linear-gradient(to right, #d0e1ff, #c2e9fb);
            margin: 0;
            padding: 0;
        }

        h2 {
            text-align: center;
            color: #003f8a;
            margin-top: 30px;
        }

        .gallery {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            margin: 30px;
        }

        .card {
            width: 320px;
            background-color: white;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
            margin: 15px;
            overflow: hidden;
            display: flex;
            flex-direction: column;
        }

        .card img {
            width: 100%;
            height: 220px;
            object-fit: cover;
        }

        .card-body {
            padding: 14px;
            text-align: center;
        }

        .photo-title {
            font-size: 18px;
            font-weight: bold;
            color: #003f8a;
        }

        .photo-category {
            font-size: 14px;
            color: #666;
            margin-bottom: 10px;
        }

        .add-button {
            background-color: #e63946;
            color: white;
            padding: 10px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 14px;
        }

        .add-button:hover {
            background-color: #c21826;
        }

        .top-bar {
            text-align: center;
            margin-top: 20px;
        }

        .btn-secondary {
            background-color: #007bff;
            padding: 10px 20px;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 14px;
            text-decoration: none;
        }

        .btn-secondary:hover {
            background-color: #0056b3;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Gallery</h2>

        <div class="top-bar">
           <asp:HyperLink ID="btnFavorites" runat="server" NavigateUrl="~/Pages/Favourites.aspx" CssClass="btn-secondary">
    View Favorites
</asp:HyperLink>

        </div>

        <div class="gallery">
            <asp:Repeater ID="rptPhotos" runat="server" OnItemCommand="rptPhotos_ItemCommand">
                <ItemTemplate>
                    <div class="card">
                        <img src='<%# ResolveUrl("~/Images/") + Eval("PhotoPath") %>' alt="Photo" />
                        <div class="card-body">
                            <div class="photo-title"><%# Eval("PhotoTitle") %></div>
                            <div class="photo-category">Category: <%# Eval("CategoryName") %></div>
                            <asp:Button ID="btnAddFavorite" runat="server" Text="❤️ Add to Favorites"
                                CommandName="AddFavorite"
                                CommandArgument='<%# Eval("PhotoID") %>'
                                CssClass="add-button" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>
