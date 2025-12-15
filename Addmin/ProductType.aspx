<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="ProductType.aspx.cs" Inherits="Addmin_ProductType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="container">
        <div class="page-inner">
            <div class="page-header">
                <h3 class="fw-bold mb-3">Product.Form</h3>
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
                        <div class="card-heder">
                            <h4 class="card-title">Product.Form</h4>
                            <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/ProductList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label class="form-label">Product Name</label>
                                <asp:TextBox ID="TextName" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter Product Name" ControlToValidate="TextName" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Product Price</label>
                                <asp:TextBox ID="TextPrice" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter Product Price" ControlToValidate="TextPrice" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Category</label>
                                <asp:DropDownList ID="DropDownCat" AutoPostBack="true" OnSelectedIndexChanged="DropDownCat_SelectedIndexChanged" CssClass="form-control" runat="server">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>




                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="DropDownCat" ErrorMessage="Please enter Category" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Sub Category</label>
                                <asp:DropDownList ID="DropDownSubCat" AutoPostBack="true" OnSelectedIndexChanged="DropDownSubCat_SelectedIndexChanged" CssClass="form-control" runat="server">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>




                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="DropDownSubCat" ErrorMessage="Please enter SubCategory" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Third Category</label>
                                <asp:DropDownList ID="DropDownThird" CssClass="form-control" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="DropDownThird" ErrorMessage="Please enter ThirdCategory" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                            <div class="mb-3">
                                <label class="form-label">Brand</label>
                                <asp:DropDownList ID="DropDownBrand" CssClass="form-control" runat="server">
                                    <%--                   <asp:ListItem>---Select Value----</asp:ListItem>--%>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="DropDownBrand" ErrorMessage="Please enter Brand" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                            <div class="mb-3">
                                <label class="form-label">Icon</label>
                                <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                                <asp:Image ID="Image1" runat="server" Height="150px" Width="150px" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="FileUpload1" ErrorMessage="Please enter Image" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>

                            <div class="mb-3">
                                <label class="form-label">Discription</label>
                                <asp:TextBox ID="TextDiscription" CssClass="form-control" runat="server"></asp:TextBox>

                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="TextDiscription" ErrorMessage="Please enter Discription" ForeColor="Red"></asp:RequiredFieldValidator>


                            </div>
                            <div class="mb-3">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>

                                    <asp:ListItem Value="True">Active</asp:ListItem>
                                    <asp:ListItem Value="False">DeActive</asp:ListItem>


                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="TextDropStatus" ErrorMessage="Please enter Status" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                            <div class="card-footer p-5">
                                <asp:LinkButton ID="LinkSave" OnClick="LinkSave_Click" CssClass="btn btn-success" runat="server">Save</asp:LinkButton>
                                <button type="reset" class=" btn btn-danger">Cancle</button>
                            </div>
                        </div>
                    </div>


                </div>

                <div class="col-12-md">
                    <div class="card">

                        <div class="card-header">
                            <div class="d-flex justify-content-between align-content-center">
                                <h4>Specification</h4>
                                <asp:Panel ID="Panel1" runat="server" Visible="false">

                                    <button type="button" onclick="newwindow()" class="btn btn-primary waves-effect waves-light me-1">Add Specification</button>
                                </asp:Panel>

                            </div>
                        </div>
                        <asp:Panel ID="Panel4" runat="server" Visible="false">
                        <asp:GridView ID="Gridspe" runat="server" CssClass="table table-bordered text-center" AutoGenerateColumns="false" OnRowCommand="Gridspe_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Id">
                                    <ItemTemplate>
                                        <%# Eval("AddSpeId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="productId">
                                    <ItemTemplate>
                                        <%# Eval("Name") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SpecificationId">
                                    <ItemTemplate>
                                        <%# Eval("SpecificationName") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SpecificationoptId">
                                    <ItemTemplate>
                                        <%# Eval("SpecificationOptType") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <%# Eval("Status").ToString()  == "True"?"Active":"DeActive"%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <a href="AddSpecification.aspx?Edit=<%# Eval("AddSpeId") %>" id="LinkSave" class="btn btn-info">Edit</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LinkDelet" runat="server" CssClass="btn btn-danger" CausesValidation="false"  CommandName="DeleteSpe" CommandArgument='<%#Eval("AddSpeId") %>'>Delet
                                            
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                            </asp:Panel>
                    </div>

                </div>
              
                <div class="col-12-md">
                    <div class="Card">
                        <div class="card-header">
                            <div class="d-flex justify-content-between align-content-center">
                                <h4>Product Image</h4>
                                <asp:Panel ID="Panel2" runat="server" Visible="false">

                                    <button type="button" onclick="newimage()" class="btn btn-primary waves-effect waves-light me-1">Add ProductPhoto</button>
                                </asp:Panel>
                            </div>
                        </div>

                        <asp:Panel ID="Panel3" runat="server" Visible="false">
                            <asp:GridView ID="Gridviesphoto" CssClass="table table-bordered text-center text-bg-secondary"  AutoGenerateColumns="false" OnRowCommand="Gridviesphoto_RowCommand1" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="ProductPhotoId">
                                        <ItemTemplate>
                                            <%# Eval("ProductPhotoId") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ProductId">
                                        <ItemTemplate>
                                            <%# Eval("Name") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="color">
                                        <ItemTemplate>
                                            <%# Eval("PhotoAltText") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Photo">
                                        <ItemTemplate>
                                            <asp:Image runat="server" ImageUrl='<%#Eval("Photo") %>' Height="100px" Width="100px" />

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <%#Eval("Status").ToString()  == "True"?"Active":"DeActive" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Entry Date">
                                        <ItemTemplate>
                                            <%# Eval("EntryDate") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <a href="ProductImage.aspx?ProductPhotoId=<%# Eval("ProductPhotoId") %>" class="btn btn-info">Edit</a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkDelet"  runat="server" CssClass="btn btn-danger" CausesValidation="false"  CommandName="photodelete" CommandArgument='<%#Eval("ProductPhotoId") %>'>Delet
                                            
                                            </asp:LinkButton>
                                            <%--<asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-danger" OnClientClick="return confirm('Are You Sure Want To Delet Data')" CommandName="photodelete" CommandArgument='<%#Eval("ProductPhotoId") %>'>Delete</asp:LinkButton>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>
                        </asp:Panel>
                    </div>






                </div>
            </div>
        </div>
    </div>


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
    <script>
        function newwindow() {
            var qs = new URLSearchParams(window.location.search)
            if (qs.has("ProductId")) {
                var b = qs.get("ProductId")
                window.open("AddSpecification.aspx?ProductId=" + b, "_blank", "width=600,height=600,top=200,left=500");

            }
        }
        // edit popup
        function Editwindow(eid) {
            const queryString = new URLSearchParams(window.location.search);
            const pid = queryString.get("id");
            window.open("AddSpecification.aspx?id=" + pid + "&Edit=" + eid, "", "width=600,height=600,top=200,left=400")

        }
        // productimge
        function newimage() {
            var qs = new URLSearchParams(window.location.search)
            if (qs.has("ProductId")) {
                var b = qs.get("ProductId")
                window.open("ProductImage.aspx?ProductId=" + b, "_blank", "width=600,height=600,top=200,left=500");

            }
        }
        function Editwindow(eid) {
            const queryString = new URLSearchParams(window.location.search);
            const pid = queryString.get("id");
            window.open("ProductImage.aspx?id=" + pid + "&ProductId=" + eid, "", "width=600,height=600,top=200,left=400")

        }
        function newimage(eid) {
            const queryString = new URLSearchParams(window.location.search);
            const pid = queryString.get("ProductId");
            window.open("ProductImage.aspx?ProductId=" + pid , "width=600,height=600,top=200,left=400")

        }
    </script>
</asp:Content>

