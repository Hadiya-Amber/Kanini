<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DisconnectedPhotoEditor.aspx.cs" Inherits="SnapShot.Admin.DisconnectedPhotoEditor" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Disconnected Photo Editor</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .img-thumb {
            height: 80px;
            width: auto;
        }
        .gridview th, .gridview td {
            vertical-align: middle !important;
            text-align: center;
        }
    </style>
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="container mt-4">
        <h2 class="mb-4 text-primary">Disconnected Photo Editor</h2>

        <asp:GridView ID="gvPhotos" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered gridview"
            DataKeyNames="PhotoID" OnRowEditing="gvPhotos_RowEditing" OnRowCancelingEdit="gvPhotos_RowCancelingEdit"
            OnRowUpdating="gvPhotos_RowUpdating" OnRowDeleting="gvPhotos_RowDeleting">
            <Columns>
                <asp:BoundField DataField="PhotoID" HeaderText="PhotoID" ReadOnly="True" Visible="False" />
                <asp:TemplateField HeaderText="Photo">
                    <ItemTemplate>
                        <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="img-thumb" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:FileUpload ID="fuPhoto" runat="server" />
                        <br />
                        <img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' class="img-thumb" />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="PhotoTitle" HeaderText="Title" />
                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>

        <asp:Label ID="lblMessage" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
        <br />
       <asp:Button ID="btnExportXml" runat="server" Text="Export to XML" CssClass="btn btn-warning" OnClick="btnExportXml_Click" />
<asp:Button ID="btnExportPdf" runat="server" Text="Export to PDF" CssClass="btn btn-danger" OnClick="btnExportPdf_Click" style="margin-left:10px;" />
<br /><br />
<asp:Label ID="Label1" runat="server" ForeColor="Green"></asp:Label>

    </form>
</body>
</html>
