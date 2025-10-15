<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Favorites.aspx.cs" Inherits="PhotoGalleryApp.Pages.Favorites" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Favorites</title>
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background: linear-gradient(to right, #fefefe, #d0e1ff);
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
        }

        .photo-title {
            font-size: 18px;
            font-weight: bold;
            text-align: center;
            color: #003f8a;
        }

        .photo-category {
            font-size: 14px;
            text-align: center;
            color: #666;
        }

        .remove-button {
            display: block;
            background-color: #e63946;
            color: white;
            padding: 10px;
            margin: 12px auto 0;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            width: 80%;
            font-size: 14px;
        }

        .remove-button:hover {
            background-color: #c21826;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Your Favorite Photos</h2>
        <asp:Repeater ID="rptFavorites" runat="server" OnItemCommand="rptFavorites_ItemCommand">
           <ItemTemplate>
    <div class="card">
        <img src='<%# ResolveUrl("~/Images/") + Eval("PhotoPath") %>' alt="Photo" />
        <div class="card-body">
            <div class="photo-title"><%# Eval("PhotoTitle") %></div>
            <div class="photo-category">Category: <%# Eval("CategoryName") %></div>
            <asp:Button ID="btnRemoveFavorite" runat="server" CommandName="RemoveFavorite" 
                        CommandArgument='<%# Eval("PhotoID") %>' 
                        Text="Remove from Favorites" CssClass="remove-button" />
        </div>
    </div>
</ItemTemplate>

        </asp:Repeater>
    </form>
</body>
</html>
