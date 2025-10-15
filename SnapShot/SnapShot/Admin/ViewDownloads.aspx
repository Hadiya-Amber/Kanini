<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewDownloads.aspx.cs" Inherits="SnapShot.Admin.ViewDownloads" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Downloaded Photos</title>
    <link href="~/Styles/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">
        <h2 class="mb-3">Downloaded Photos (Server Folder)</h2>
        <asp:GridView ID="GridViewDownloads" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="DownloadID" HeaderText="ID" />
                <asp:BoundField DataField="PhotoPath" HeaderText="Photo Path" />
                <asp:BoundField DataField="Username" HeaderText="Downloaded By" />
                <asp:BoundField DataField="DownloadedOn" HeaderText="Downloaded On" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
