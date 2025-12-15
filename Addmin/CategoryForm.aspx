<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master"  AutoEventWireup="true" CodeFile="CategoryForm.aspx.cs" Inherits="Addmin_CategoryForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
    <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">Category.Form</h3>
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
                    <h4 class="card-title">Category.Form</h4>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/CategoryList.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Back</asp:HyperLink>

                  </div>
                    <div class="card-body">
                        <%-- textbox----------------------------------------------------------------------------------------------- --%>
                        <div class="mb-3">
                            <label class="form-label">Category</label>
                            <asp:TextBox ID="TextCategory" CssClass="form-control" runat="server"></asp:TextBox>
                           
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Enter CategoryName" ControlToValidate="TextCategory"  ForeColor="red"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Enter Name in Alfabet Between 1 to 50 " ControlToValidate="TextCategory" ForeColor="Red" ValidationExpression="[A-Za-z/s]{1,50}"></asp:RegularExpressionValidator>
                        </div>
                        <%-- img------------------------------------------------------------------------------------------------------------------------ --%>
                             <div class="mb-3">
                            <label class="form-label">Image</label>
                            <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                            <asp:Image ID="Image1" runat="server" Height="150px" Width="150px" />
                             <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Image" ControlToValidate="FileUpload1"  ForeColor="Red"></asp:RequiredFieldValidator>--%>

                        </div> 
                        <%--  dropdown cat---------------------------------------------------------------------------------------------------------------- --%>
                             <div class="mb-3">
                            <label class="form-label">Status</label>
                                 <asp:DropDownList ID="TextCatDropStatus" CssClass="form-control" runat="server" DataValueField="0" OnSelectedIndexChanged="TextCatDropStatus_SelectedIndexChanged">
                                   <asp:ListItem Value="">---Select Status----</asp:ListItem>

                                   <asp:ListItem Value="True">Active</asp:ListItem>
                                   <asp:ListItem Value="False">DeActive</asp:ListItem>

                                     
                                 </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select CategoryStatus" ControlToValidate="TextCatDropStatus"  ForeColor="red"></asp:RequiredFieldValidator>
                        </div>

                        <%-- save btn----------------------------------------------------------------------------------------------------------- --%>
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

