<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="MonthReport.aspx.cs" Inherits="Addmin_MonthReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
        <div class="container">
          <div class="page-inner">
            <div class="page-header">
              <h3 class="fw-bold mb-3">State.List</h3>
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
                    <h4 class="card-title">Month Select</h4>
                      <asp:TextBox ID="TextBox1" runat="server" TextMode="Month"></asp:TextBox>
                    <asp:Button ID="Button1" runat="server" Text="Click Here" OnClick="Button1_Click" CssClass=" btn-success" />

                     <%--<a  class="btn-success float-end p-2 rounded-4">Add New</a>--%>

                  </div>
                    <div class="card-body">
                       <asp:GridView ID="MonthReport" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered text-center">
                            <Columns>
                                <asp:TemplateField HeaderText="id">
                                    <ItemTemplate>
                                        <%# Eval("UserId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="BillNo">
                                      <ItemTemplate>
                                        <%# Eval("BillNo") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Price">
                                      <ItemTemplate>
                                        <%# Eval("TotalAmount") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Quntity">
                                     <ItemTemplate>
                                        <%# Eval("TotalQuntity") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="PaymentType">
                                     <ItemTemplate>
                                        <%# Eval("Paymenttype") %>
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

