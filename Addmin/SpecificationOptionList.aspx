<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="SpecificationOptionList.aspx.cs" Inherits="Addmin_SpecificationOptionList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
    <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">SpecificationOption.List</h3>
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
                    <h4 class="card-title">SpecificationOption.List</h4>
                     <%--<a  class="btn-success float-end p-2 rounded-4">Add New</a>--%>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/SpecificationOptionType.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Add New</asp:HyperLink>

                  </div>
                    <div class="card-body">
                        <asp:GridView ID="GridCategory" AutoGenerateColumns="false" OnRowCommand="GridCategory_RowCommand" CssClass="table table-bordered text-center" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Id">
                                    <ItemTemplate>
                                        <%# Eval("SpecificationoptId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="speId">
                                    <ItemTemplate>
                                        <%# Eval("SpecificationName") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                           
                             <asp:TemplateField HeaderText="Type">
                                    <ItemTemplate>
                                        <%# Eval("SpecificationOptType") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <%# Eval("Status").ToString() == "True" ? "Active" : "DeActive" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="EntryDate">
                                    <ItemTemplate>
                                        <%# Eval("EntryDate").ToString() %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <a href="SpecificationOptionType.aspx?SpecificationoptId=<%# Eval("SpecificationoptId") %>" class="btn btn-info">Edit</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                     <ItemTemplate>
                                          <asp:LinkButton ID="LinkDelet" OnClientClick="return confirm('Are You Sure Want To Delet Data')" runat="server" CssClass="btn btn-danger"  CommandArgument='<%#Eval("SpecificationoptId") %>'>Delet
                                            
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

