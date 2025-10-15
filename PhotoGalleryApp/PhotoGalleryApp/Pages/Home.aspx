<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="PhotoGalleryApp.Home" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Photo Gallery - Home</title>
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            margin: 0;
            background: linear-gradient(to right, #74ebd5, #9face6);
        }

        .banner {
            background-image: url('https://source.unsplash.com/1200x400/?photography,gallery');
            background-size: cover;
            background-position: center;
            height: 400px;
            color: white;
            text-align: center;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .banner h1 {
            background-color: rgba(0, 0, 0, 0.5);
            padding: 20px 40px;
            border-radius: 12px;
            font-size: 48px;
        }

        .content {
            text-align: center;
            margin-top: 50px;
        }

        .content h2 {
            color: #333;
            font-size: 32px;
        }

        .content p {
            color: #555;
            font-size: 18px;
            margin-bottom: 30px;
        }

        .btn-primary {
            background-color: #007bff;
            padding: 12px 24px;
            color: white;
            font-size: 18px;
            border-radius: 8px;
            text-decoration: none;
            transition: background-color 0.3s ease;
            margin: 10px;
            display: inline-block;
        }

        .btn-primary:hover {
            background-color: #0056b3;
        }

        .footer {
            text-align: center;
            margin-top: 60px;
            padding: 20px;
            background-color: #f4f4f4;
            font-size: 14px;
            color: #777;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="banner">
            <h1>Welcome to PhotoGallery</h1>
        </div>

        <div class="content">
            <h2>Hello, <%= Session["UserName"] != null ? Session["UserName"].ToString() : "Guest" %>!</h2>
            <p>Start organizing and managing your beautiful photo albums easily.</p>

            <!-- Manage Albums Button -->
            <asp:HyperLink ID="lnkAlbums" runat="server" NavigateUrl="Album.aspx" CssClass="btn-primary">
                Manage Albums
            </asp:HyperLink>

            <!-- View Albums Button -->
            <!-- View Albums Button -->
<asp:HyperLink ID="lnkViewGallery" runat="server" NavigateUrl="ViewAlbums.aspx" CssClass="btn-primary">
    View Gallery
</asp:HyperLink>

        </div>

        <div class="footer">
            &copy; <%= DateTime.Now.Year %> PhotoGalleryApp. All rights reserved.
        </div>
    </form>
</body>
</html>
