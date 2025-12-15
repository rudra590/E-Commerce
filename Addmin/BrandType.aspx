<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="BrandType.aspx.cs" Inherits="Addmin_BrandType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
      <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">Brand.Type</h3>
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
                    <h4 class="card-title">Brand.Type</h4>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/BrandList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                  </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label">Brand</label>
                            <asp:TextBox ID="TextBrand" CssClass="form-control" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Enter Brand" ControlToValidate="TextBrand" ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>
                       
                             <div class="mb-3">
                            <label class="form-label">Status</label>
                                 <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                   <asp:ListItem Value="">---Select Value----</asp:ListItem>

                                   <asp:ListItem Value="true">Active</asp:ListItem>
                                   <asp:ListItem Value="false">DeActive</asp:ListItem>

                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextDropStatus" ErrorMessage="Please Select Status" ForeColor="Red"></asp:RequiredFieldValidator>
                        </div>
                        <div class="card-footer p-5">
                            <asp:LinkButton ID="LinkSave" CssClass="btn btn-success" OnClick="LinkSave_Click" runat="server">Save</asp:LinkButton>
                            <button type="reset" class=" btn btn-danger">Cancle</button>
                        </div>

                    </div>
                  
                </div>
              </div>

           

            </div>
          </div>
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
</asp:Content>

