<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductImage.aspx.cs" Inherits="Addmin_ProductImage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link
      rel="icon"
      href="assets/img/kaiadmin/favicon.ico"
      type="image/x-icon"
    />

    <!-- Fonts and icons -->
    <script src="assets/js/plugin/webfont/webfont.min.js"></script>
    <script>
        WebFont.load({
            google: { families: ["Public Sans:300,400,500,600,700"] },
            custom: {
                families: [
                  "Font Awesome 5 Solid",
                  "Font Awesome 5 Regular",
                  "Font Awesome 5 Brands",
                  "simple-line-icons",
                ],
                urls: ["assets/css/fonts.min.css"],
            },
            active: function () {
                sessionStorage.fonts = true;
            },
        });
    </script>

    <!-- CSS Files -->
    <link rel="stylesheet" href="assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="assets/css/plugins.min.css" />
    <link rel="stylesheet" href="assets/css/kaiadmin.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="page-inner">
                <div class="page-header">
                    <h3 class="fw-bold mb-3">Product.photo</h3>
                    <ul class="breadcrumbs mb-3">
                        <li class="nav-home">
                            <a href="#">
                                <i class="icon-home"></i>
                            </a>
                        </li>
                        <li class="separator">
                            <i class="icon-arrow-right"></i>
                        </li>
                        <li class="nav-item">
                            <a href="#">Tables</a>
                        </li>
                        <li class="separator">
                            <i class="icon-arrow-right"></i>
                        </li>
                        <li class="nav-item">
                            <a href="#">Datatables</a>
                        </li>
                    </ul>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="card">
                            <div class="card-header">
                                <h4 class="card-title">Product.Photo</h4>
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/ProductImageList.aspx" 
                                    CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>
                            </div>
                            <div class="card-body">

                                <div class="mb-3">
                                    <label class="form-label">Product image</label>
                                    <asp:FileUpload ID="FileUpload1" runat="server" />
                                    <asp:Image ID="Image1" runat="server" Height="200px" Width="150px" />
                                </div>

                                <div class="mb-3">
                                    <label class="form-label">Color</label>
                                    <asp:TextBox ID="textcolor" CssClass="form-control" runat="server"></asp:TextBox>
                                </div>

                                <div class="mb-3">
                                    <label class="form-label">Status</label>
                                    <asp:DropDownList ID="DropDownStatus" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                        <asp:ListItem Value="True">Active</asp:ListItem>
                                        <asp:ListItem Value="False">DeActive</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="card-footer p-5">
                                    <%--<asp:LinkButton ID="LinkSave" OnClick="LinkSave_Click" CssClass="btn btn-success" runat="server">Save</asp:LinkButton>--%>
                                    <asp:LinkButton ID="Linkphotosave" OnClick="LinkSave_Click" CssClass="btn btn-success" runat="server">Save</asp:LinkButton>
                                    <button type="reset" class="btn btn-danger">Cancel</button>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </form>
</body>
</html>
