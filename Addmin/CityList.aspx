<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="CityList.aspx.cs" Inherits="Addmin_CityList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
     <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">City.List</h3>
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
                    <h4 class="card-title">City.List</h4>
                     <%--<a  class="btn-success float-end p-2 rounded-4">Add New</a>--%>
                    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Addmin/CityForm.aspx" CssClass="btn-success float-end p-2 rounded-4" runat="server">Add New</asp:HyperLink>

                  </div>
                    <div class="card-body">
                        <asp:GridView ID="GridCategory"  OnRowCommand="GridCategory_RowCommand" AutoGenerateColumns="false" CssClass="table table-bordered text-center"  runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="id">
                               
                                   <ItemTemplate>
                                          <%#Eval("CityId") %>
                                   </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="StateId"> 
                                      <ItemTemplate>
                                          <%#Eval("State") %>
                                   </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CityName">
                                             <ItemTemplate>
                                          <%#Eval("CityName") %>
                                   </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CountryId">
                                                   <ItemTemplate>
                                          <%#Eval("Name") %>
                                   </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit"> 
                                         <ItemTemplate>
                                        <a href="CityForm.aspx?CityId=<%# Eval("CityId") %>" class="btn btn-info">Edit</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                             <ItemTemplate>
                                          <asp:LinkButton ID="LinkDelet" OnClientClick="return confirm('Are You Sure Want To Delet Data')" runat="server" CssClass="btn btn-danger"  CommandArgument='<%#Eval("CityId") %>'>Delet
                                            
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

