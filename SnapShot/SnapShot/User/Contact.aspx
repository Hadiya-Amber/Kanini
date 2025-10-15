<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="SnapShot.User.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <h2 class="mb-4 text-center"><i class="bi bi-envelope-fill me-2"></i>Contact Us</h2>
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card shadow-sm border-0">
                    <div class="card-body">
                        <div class="mb-3">
                            <label for="txtName" class="form-label">Your Name</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter your name" />
                        </div>
                        <div class="mb-3">
                            <label for="txtEmail" class="form-label">Email address</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="you@example.com" TextMode="Email" />
                        </div>
                        <div class="mb-3">
                            <label for="txtMessage" class="form-label">Message</label>
                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Your message..." />
                        </div>
                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Send Message" OnClick="btnSubmit_Click" />
                        <asp:Label ID="lblStatus" runat="server" CssClass="mt-3 d-block text-success" />
                        <hr />
                        <asp:LinkButton ID="btnLogout" runat="server" CssClass="btn btn-outline-danger mt-3" OnClick="btnLogout_Click">
                            <i class="bi bi-box-arrow-right"></i> Logout
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
