<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Album.aspx.cs" Inherits="PhotoGalleryApp.Album" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manage Albums</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f2f6ff;
            margin: 0;
            padding: 0;
        }

        .container {
            display: flex;
            flex-direction: column;
            align-items: center;
            padding: 30px;
        }

        .form-container {
            margin: 20px;
            padding: 20px;
            border: 2px solid #007BFF;
            border-radius: 10px;
            width: 400px;
            background-color: #ffffff;
            box-shadow: 0 0 10px rgba(0, 123, 255, 0.1);
        }

        .form-container h2 {
            color: #007BFF;
            text-align: center;
        }

        .form-container label {
            font-weight: bold;
            display: block;
            margin-top: 10px;
        }

        .form-container input[type="text"],
        .form-container select {
            width: 100%;
            padding: 8px;
            margin-top: 5px;
            margin-bottom: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }

        .form-container input[type="submit"],
        .form-container input[type="button"],
        .form-container .aspNet-Button {
            background-color: #007BFF;
            color: white;
            border: none;
            padding: 8px 15px;
            margin-top: 10px;
            cursor: pointer;
            border-radius: 4px;
        }

        .form-container input[type="submit"]:hover,
        .form-container input[type="button"]:hover {
            background-color: #0056b3;
        }

        .message {
            font-weight: bold;
            color: green;
            margin-top: 10px;
            text-align: center;
        }

        .search-bar {
            margin: 20px auto;
            text-align: center;
        }

        .gridview-container {
            width: 90%;
            max-width: 900px;
            margin: 20px auto;
        }

        .gridview-container table {
            width: 100%;
            border-collapse: collapse;
        }

        .gridview-container th,
        .gridview-container td {
            padding: 10px;
            border: 1px solid #ccc;
            text-align: center;
        }

        .gridview-container th {
            background-color: #007BFF;
            color: white;
        }

        .gridview-container tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        .action-btn {
            margin: 0 5px;
        }

        .aspNet-Button {
            margin: 0 3px;
        }

        .aspNet-Button:hover {
            background-color: #0056b3;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <div class="form-container">
                <h2>Album Form</h2>
                <asp:HiddenField ID="hfAlbumID" runat="server" />
                <label>Album Name:</label>
                <asp:TextBox ID="txtAlbumName" runat="server" />
                <label>Category:</label>
                <asp:DropDownList ID="ddlCategory" runat="server" />
                <asp:Button ID="btnSave" runat="server" Text="Save Album" CssClass="aspNet-Button" OnClick="btnSave_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="message" />
            </div>

            <div class="search-bar">
                <label>Filter by Category:</label>
                <asp:DropDownList ID="ddlSearchCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchCategory_SelectedIndexChanged" />
                <asp:Button ID="btnClearFilter" runat="server" Text="Clear Filter" CssClass="aspNet-Button" OnClick="btnClearFilter_Click" />
            </div>

            <div class="gridview-container">
                <asp:GridView ID="gvAlbums" runat="server" AutoGenerateColumns="False" OnRowCommand="gvAlbums_RowCommand" CssClass="gridview">
                    <Columns>
                        <%-- Removed ID Column --%>
                        <asp:BoundField DataField="AlbumName" HeaderText="Album Name" />
                        <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="aspNet-Button" CommandName="EditAlbum" CommandArgument='<%# Eval("AlbumID") %>' />
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="aspNet-Button" CommandName="DeleteAlbum" CommandArgument='<%# Eval("AlbumID") %>' OnClientClick="return confirm('Are you sure you want to delete this album?');" />
                                <asp:HyperLink ID="btnAddPhoto" runat="server" Text="Add Photo" CssClass="aspNet-Button"
                                    NavigateUrl='<%# "Photo.aspx?AlbumID=" + Eval("AlbumID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>
