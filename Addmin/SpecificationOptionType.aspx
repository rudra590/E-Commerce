<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="SpecificationOptionType.aspx.cs" Inherits="Addmin_SpecificationOptionType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
     <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">SpecificationOption.Form</h3>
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
                    <h4 class="card-title">SpecificationOption.Form</h4>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/SpecificationOptionList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                  </div>
                    <div class="card-body">
                         <div class="mb-3">
                            <label class="form-label">Specification</label>
                                 <asp:DropDownList ID="DropDownName" CssClass="form-control" runat="server">
                                   <asp:ListItem>---Select Value----</asp:ListItem>

                                

                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select Specification" ControlToValidate="DropDownName" ForeColor="Red" InitialValue="0 "></asp:RequiredFieldValidator>

                        </div>
                        <div class="mb-3">
                            <label class="form-label">Value</label>
                            <asp:TextBox ID="TextCategory" CssClass="form-control" runat="server"></asp:TextBox>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select Value" ControlToValidate="TextCategory" ForeColor="Red"></asp:RequiredFieldValidator>
                            
                        </div>
                             <div class="mb-3">
                            <label class="form-label">Status</label>
                                 <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                   <asp:ListItem Value="">---Select Value----</asp:ListItem>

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

