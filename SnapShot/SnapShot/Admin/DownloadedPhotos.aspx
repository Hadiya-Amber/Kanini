<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DownloadedPhotos.aspx.cs" Inherits="SnapShot.Admin.DownloadedPhotos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Downloaded Photos</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">
        <h2>📥 Downloaded Photos Log</h2>
        <asp:GridView ID="GridViewDownloads" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover mt-3">
            <Columns>
                <asp:BoundField DataField="DownloadID" HeaderText="ID" />
                <asp:BoundField DataField="PhotoPath" HeaderText="Photo Path" />
                <asp:ImageField DataImageUrlField="PhotoPath" HeaderText="Preview" ControlStyle-Height="100px" ControlStyle-Width="100px" />
                <asp:BoundField DataField="Username" HeaderText="Downloaded By" />
                <asp:BoundField DataField="DownloadedOn" HeaderText="Downloaded On" DataFormatString="{0:g}" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
