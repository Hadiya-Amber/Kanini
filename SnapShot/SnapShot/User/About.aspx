<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SnapShot.User.About" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <h2 class="mb-4 text-center"><i class="bi bi-info-circle-fill me-2"></i>About SnapShot</h2>
        <div class="row justify-content-center">
            <div class="col-md-8">
                <div class="card shadow-sm border-0">
                    <div class="card-body">
                        <p class="fs-5">
                            SnapShot is a modern and user-friendly online photo gallery platform designed for passionate photographers and creative enthusiasts. 
                            Users can upload, browse, and favorite high-quality images across different categories.
                        </p>
                        <p class="fs-5">
                            Our mission is to provide a space where visual stories come to life and connect people through the power of photography.
                        </p>
                        <p class="fs-5">AC
                            Built using ASP.NET Web Forms, SQL Server, and Bootstrap, SnapShot ensures a seamless experience for both users and administrators.
                        </p>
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
