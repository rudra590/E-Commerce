<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="SpecificationType.aspx.cs" Inherits="Addmin_SpecificationType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
    <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">Specification.Type</h3>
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
                    <h4 class="card-title">Specification.Type</h4>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/SpecitionList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                  </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <label class="form-label">Specification Name</label>
                            <asp:TextBox ID="TextspeNm" CssClass="form-control" runat="server"></asp:TextBox>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select SpecificationName" ControlToValidate="TextspeNm" ForeColor="Red"></asp:RequiredFieldValidator>

                        </div>
                        <div class="mb-3">
                            <label class="form-label">Specification Type</label>
                                 <asp:DropDownList ID="DropDownType" CssClass="form-control" runat="server">
                                   <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                      <asp:ListItem>Option </asp:ListItem>
                                   <asp:ListItem>Text</asp:ListItem>
                                  
                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select SpecificationType" ControlToValidate="DropDownType" ForeColor="Red"></asp:RequiredFieldValidator>

                        </div>
                             <div class="mb-3">
                            <label class="form-label">Status</label>
                                 <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                   <asp:ListItem Value="">-----select Status-------</asp:ListItem>

                                   <asp:ListItem Value="True">Active</asp:ListItem>
                                   <asp:ListItem Value="False">DeActive</asp:ListItem>

                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Select Status" ControlToValidate="TextDropStatus" ForeColor="Red"></asp:RequiredFieldValidator>

                        </div>
                        <div class="card-footer p-5">
                            <asp:LinkButton ID="LinkSave" OnClick="LinkSave_Click" CssClass="btn btn-success" runat="server">Save</asp:LinkButton>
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

