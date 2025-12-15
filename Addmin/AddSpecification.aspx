<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddSpecification.aspx.cs" Inherits="Addmin_AddSpecification" %>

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
                    <h3 class="fw-bold mb-3">Specification.Type</h3>
                  <%--  <ul class="breadcrumbs mb-3">
                        <li class="nav-home">
                            <a href="#">
                                <i class="icon-home"></i>
                            </a>
                        </li>
                        <li class="separator"><i class="icon-arrow-right"></i></li>
                        <li class="nav-item"><a href="#">Tables</a></li>
                        <li class="separator"><i class="icon-arrow-right"></i></li>
                        <li class="nav-item"><a href="#">Datatables</a></li>
                    </ul>--%>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="card">
                            <div class="card-header">
                                <h4 class="card-title">Specification.Type</h4>
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/SpecitionList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>
                            </div>

                            <div class="card-body">
                                <div class="mb-3">
                                    <label class="form-label">Specification Name</label>

                                    <asp:DropDownList ID="SpeName"  AutoPostBack="true" OnSelectedIndexChanged="DropDownName_SelectedIndexChanged"   runat="server" CssClass="form-control">
                                        <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                    </asp:DropDownList>
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ForeColor="red" ErrorMessage="Please Enter Specificsation Name" ControlToValidate="DropDownName" ></asp:RequiredFieldValidator>--%>
                                </div>

                              

                                <div class="mb-3">
                                    <label class="form-label">Specification Type</label>
                                    <asp:Panel ID="droppanel"  runat="server" Visible="true">
                                    <asp:DropDownList ID="DropDownType" Visible="true" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                    </asp:DropDownList>
                                        </asp:Panel>
                                    <asp:Panel ID="textpanel" runat="server" Visible="false">
                                    <asp:TextBox ID="textValue" runat="server" CssClass="form-control"></asp:TextBox>
                                    </asp:Panel>
                                </div>

                                <div class="mb-3">
                                    <label class="form-label">Status</label>
                                    <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">-----Select Status-------</asp:ListItem>
                                        <asp:ListItem Value="True">Active</asp:ListItem>
                                        <asp:ListItem Value="False">DeActive</asp:ListItem>
                                    </asp:DropDownList>
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ForeColor="red" ErrorMessage="Please Enter Status" ControlToValidate="DropDownName" ></asp:RequiredFieldValidator>--%>

                                </div>

                                <div class="card-footer p-5">
                                    <asp:LinkButton ID="AddSpeBtn" OnClick="AddSpeBtn_Click" runat="server" CssClass="btn btn-success">Save</asp:LinkButton>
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
