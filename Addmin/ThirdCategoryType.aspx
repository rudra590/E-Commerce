<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="ThirdCategoryType.aspx.cs" Inherits="Addmin_ThirdCategoryType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
    <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">ThirdCategory.Type</h3>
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
                    <h4 class="card-title">ThirdCategory.Type</h4>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/ThirdCtegoryList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                  </div>
                    <div class="card-body">

                        <%--  dropdown----------------------------------------------------------------- --%>
                         <div class="mb-3">
                            <label class="form-label">Category</label>
                                 <asp:DropDownList ID="categorydrop" AutoPostBack="true" OnSelectedIndexChanged="categorydrop_SelectedIndexChanged" CssClass="form-control" runat="server">
                

                                     
                                 </asp:DropDownList>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select Category" ControlToValidate="categorydrop" ForeColor="Red" InitialValue="0"></asp:RequiredFieldValidator>
                             </div>
                          <div class="mb-3">
                            <label class="form-label">Sub Category</label>
                                 <asp:DropDownList ID="SubCategorydrop" CssClass="form-control" runat="server">
                          
                                     
                                 </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select SubCategory" ControlToValidate="SubCategorydrop" ForeColor="Red"></asp:RequiredFieldValidator>
                             </div>
                         <div class="mb-3">
                            <label class="form-label">Third Category</label>
                             <asp:TextBox ID="TextThirdCategory" CssClass="form-control" runat="server"></asp:TextBox>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter ThirdCategory" ControlToValidate="TextThirdCategory" ForeColor="Red"></asp:RequiredFieldValidator>
                             </div>
                        
                             <div class="mb-3">
                            <label class="form-label">Status</label>
                                 <asp:DropDownList ID="TextDropStatus" CssClass="form-control" runat="server">
                                   <asp:ListItem Value="">---Select Value----</asp:ListItem>

                                   <asp:ListItem Value="True">Active</asp:ListItem>
                                   <asp:ListItem Value="False">DeActive</asp:ListItem>

                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Status" ControlToValidate="TextDropStatus" ForeColor="Red"></asp:RequiredFieldValidator>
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

