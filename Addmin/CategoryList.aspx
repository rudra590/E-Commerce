    <%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="CategoryList.aspx.cs" Inherits="Addmin_CategoryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
   
    <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">Category.List</h3>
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
                    <h4 class="card-title">Category.List</h4>
                     <%--<a  class="btn-success float-end p-2 rounded-4">Add New</a>--%>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/CategoryForm.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Add New</asp:HyperLink>

                  </div>
                    <div class="card-body table-responsive">
                        <asp:GridView ID="GridCategory" runat="server" CssClass="table table-bordered text-center"  AutoGenerateColumns="false" OnRowCommand="GridCategory_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="ID">
                                    <ItemTemplate>
                                        <%#Eval("CategoryId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Category">
                                    <ItemTemplate>
                                        <%#Eval("Category") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="icon">
                                    <ItemTemplate>
                                        <asp:Image runat="server" ImageUrl='<%#Eval("Icon") %>'  Height="100px" Width="100px" />
                                        
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <%#Eval("Status").ToString()  == "True"?"Active":"DeActive" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    
                                    <ItemTemplate>
                                        <a href="CategoryForm.aspx?CategoryId=<%#Eval("CategoryId") %> "class="btn btn-info">Edit</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delet">
                                    <ItemTemplate>
                      
                                        <asp:LinkButton ID="LinkDelet" OnClientClick="return confirm('Are You Sure Want To Delet Data')" runat="server" CssClass="btn btn-danger"  CommandArgument='<%#Eval("CategoryId") %>'>Delet
                                            
                                        </asp:LinkButton>
                             

                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                  
                </div>
              </div>

           

            </div>
          </div>
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
</asp:Content>

