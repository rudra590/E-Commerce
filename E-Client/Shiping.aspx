<%@ Page Title="" Language="C#" MasterPageFile="~/E-Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="Shiping.aspx.cs" Inherits="E_Client_Shiping" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="Server">
    <style>
        #addressStep {
            margin-right: 50px;
            margin-top: 20px;
            border-radius: 50px;
        }

        #OrderSummery {
            margin-right: 50px;
            margin-top: 20px;
            border-radius: 50px;
        }

        #Payment {
            margin-top: 20px;
            border-radius: 50px;
        }

        .box1 {
            width: 500px;
            height: 200px;
        }

        .Order {
            margin-top: 50px;
        }

        .product_img {
            width: 70px;
            height: 70px;
            border-radius: 8px;
        }

        .card-title {
            display: inline-block;
            font-size: 14px;
            margin-right: 20px;
        }

        /*.d-done {
    display: none !important;
}*/
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceMiddle" runat="Server">
    <div class="page_banner" style="background: url(assets/images/page_banner_bg.jpg);">
        <div class="page_banner_overlay">
            <div class="container">
                <div class="row">
                    <div class="col-12">
                        <div class="page_banner_text wow fadeInUp">
                            <h1>CheckOut</h1>
                            <ul>
                                <li><a href="#"><i class="fal fa-home-lg"></i>Home</a></li>
                                <li><a href="#">CheckOut</a></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="container">
        <div class="row">
            <div class="Step-Container">
                <ul class="step-Container list-unstyled d-flex justify-content-center">
                    <li class="mt-3 mr_10">
                        <%--<a href="#Add" class="Step-Active btn btn-outline-warning"data-bs-tab="tab" id="btnaddress">Address</a>--%>
                        <asp:Button ID="Button1" runat="server" Text="Address" CssClass="Step-Active btn btn-outline-warning" OnClick="Button1_Click" />
                    </li>
                    <li class="mt-3 mr_10">
                        <%--<a href="#Order" class="Step-Active btn btn-outline-warning" data-bs-tab="tab" id="btnsummery">Order Summery</a>--%>
                        <asp:Button ID="Button2" runat="server" Text="Order" CssClass="Step-Active btn btn-outline-warning" OnClick="Button2_Click" />

                    </li>
                    <li class="mt-3">
                        <%--<a href="#Payment" class="Step-Active btn btn-outline-warning" data-bs-tab="tab" id="btnPayment">Payment</a>--%>
                        <asp:Button ID="Button3" runat="server" Text="Payment" CssClass="Step-Active btn btn-outline-warning" OnClick="Button3_Click" />

                    </li>
                </ul>
            </div>
        </div>
    </div>
    <asp:Panel runat="server" Visible="true" ID="AddressPnl">
        <section class="checkout_page mt_100 mb_100 panel" id="Add">
            <div class="container">
                <div class="row">
                    <div class="col-lg-8 wow fadeInUp">
                        <div class="checkout_header">
                            <h3>Shipping Information</h3>

                        </div>

                        <div class="checkout_address_area">
                            <div class="row">
                                <div class="col-md-6">
                                    <asp:Repeater runat="server" ID="repAddress">
                                        <ItemTemplate>

                                            <div class="checkout_single_address">
                                                <div class="form-check form-check-inline">
                                                    <asp:LinkButton ID="LinkButton1" runat="server" CommandName="selectAddress" CssClass=" form-check-input w-10 h-10"></asp:LinkButton>

                                                    <label class="form-check-label" for="inlineRadioAddress01">
                                                        <span>Address:-
                                                <%# Eval("Address") %>
                                                        </span>
                                                        <span>Email:-
                                                <%# Eval("Email") %>
                                               
                                                        </span>
                                                        <span>Mobile:-
                                                +91
                                               <%# Eval("Mobile") %>

                                                        </span>

                                                    </label>
                                                </div>
                                            </div>


                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                                <div class="col-md-6">
                                    <asp:Repeater runat="server" ID="repNewAddress" OnItemCommand="repNewAddress_ItemCommand">
                                        <ItemTemplate>

                                            <div class="checkout_single_address">
                                                <div class="form-check form-check-inline">
                                                    <asp:LinkButton ID="LinkButton1" runat="server"   CommandArgument='<%# Eval("ShippingId") %>' CommandName="selectAddress" CssClass="form-check-input w-10 h-10"></asp:LinkButton>
                                                    <%--<asp:HiddenField ID="HiddenField1" Value='<%# Eval("ShippingId") %>' runat="server"></asp:HiddenField>--%>

                                                    <label class="form-check-label" for="inlineRadioAddress01">
                                                        <span>Address:-
                                                <%# Eval("Address") %>
                                                        </span>
                                                        <span>AltemateMobile:-
                                                  +91
                                                <%# Eval("AltemateMobile") %>
                                               
                                                        </span>
                                                        <span>Mobile:-
                                                +91
                                               <%# Eval("Mobile") %>

                                                        </span>
                                                        <span>Landmark:-
                                               <%# Eval("Landmark") %>

                                                        </span>

                                                    </label>
                                                </div>
                                            </div>


                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                                <div class="col-6">
                                    <div class="Address">
                                        <%--<asp:LinkButton ID="LinkButton1" CssClass="btn btn-warning" runat="server">Add New Address</asp:LinkButton>--%>
                                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/E-Client/AddressAdd.aspx" CssClass="btn btn-warning">Add Address</asp:HyperLink>
                                    </div>
                                    <div class="Order">
                                        <asp:LinkButton ID="LinkButton2" CssClass="btn btn-warning" runat="server"> Order Summerry </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--<div class="box1 border border-secondary">
                        <h5>Address</h5>
                        <p>laxmipura palanpur c-78</p>
                    </div>--%>
                    </div>

                </div>
            </div>
        </section>
    </asp:Panel>
    <asp:Panel ID="Panel1" Visible="false" runat="server">
        <section id="Order" class="d-done panel mt-4 mb-5">
            <div class="container">
                <div class="row justify-content-start">
                    <div class=" col-8">
                        <div class="card shadow-lg border-0 rounded-4 w-100">
                            <div class="card-header d-flex justify-content-between align-items-center">
                                <h6>Image</h6>

                                <h6 class=" mb-0">product</h6>
                                <h6>Qty</h6>
                                <h6>Price</h6>
                                <h6>SubTotal</h6>






                            </div>
                            <asp:Repeater runat="server" ID="repOrderSum">
                                <ItemTemplate>
                                    <table class="table ">
                                        <thead>

                                            <tr>
                                                <td class="product_img">
                                                    <asp:Image ImageUrl='<%# Eval("Photo") %>' CssClass="product_img" runat="server" />
                                                </td>

                                                <td><%# Eval("Name") %></td>
                                                <td>
                                                    <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Qty") %>'></asp:Label></td>
                                                <td>
                                                  
                                                     <asp:Label ID="lblprice" runat="server" Text='<%# Eval("Price") %>'></asp:Label></td>
                                                </td>

                                                <td><%# Convert.ToDecimal(Eval("Qty")) * Convert.ToDecimal(Eval("Price")) %></td>

                                            </tr>
                                        </thead>
                                    </table>
                                </ItemTemplate>
                            </asp:Repeater>

                            <div class="card-footer">
                                <%--<a class="btn btn-danger" runat="server" href="AddressAdd.aspx" id="text1">Back  To Address</a>--%>
                                <asp:Button ID="Button4" runat="server" Text="Back to Address" CssClass=" btn btn-danger w-25" OnClick="Button4_Click" />

                            </div>
                        </div>
                    </div>
                    <div class="col-4">
                        <div class="card shadow-lg border-0 rounded-4">
                            <div class="card-body">
                                <h6>Apply Promocode</h6>
                            </div>
                            <div class="card-body">
                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server" placeholder="Prmotion Disscount code"></asp:TextBox>

                            </div>
                            <div class="card-footer">
                                <asp:Button Text="Apply" CssClass="btn btn-primary" ID="Button5" runat="server" />

                            </div>

                        </div>
                        <div class="card shadow-lg border-0 rounded-4 mt-4">

                            <div class="card-body">
                                <h6 class="mt-2 d-flex justify-content-between">SubTotal:-<span>
                                    <asp:Label Text="" runat="server" ID="subtotalLbl" />
                                </span></h6>
                                <h6 class="mt-2 d-flex justify-content-between">Coupan Discount:-<span>
                                    <asp:Label Text="00" runat="server" />
                                </span></h6>
                                <h6 class="mt-2 d-flex justify-content-between">Tax:-
              <asp:Label Text="00" ID="tax" runat="server" />
                                </h6>

                                <h6 class="mt-2 d-flex justify-content-between">Shiping charge:-
              <asp:Label Text="50" ID="Label1" runat="server" /></h6>

                            </div>


                        </div>
                        <div class="card shadow-lg border-0 rounded-4">
                            <div class="card-footer">
                                <h6 class="mt-2 d-flex justify-content-between">Total:-<span>
                                    <asp:Label Text="" runat="server" ID="GrandTotal" />

                                </span></h6>
                            </div>
                            <div class="card-footer">
                                <asp:Button Text="Process to Payment" CssClass="btn btn-primary" ID="btn1" runat="server" />
                            </div>

                        </div>
                    </div>
                </div>



            </div>

        </section>
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server" Visible="false">
        <section id="Payment" class="d-done panel">
            <div class="container">
                <div class="container">
                    <div class="row">

                        <div class="col-8">
                            <div class="card shadow-lg border-0 rounded-4">

                                <div class="card-header">
                                    <h3>Payment Method</h3>

                                </div>
                                <div class="card-body">
                                    <div class="form-check d-flex align-items-center radbtn">
                                        <asp:RadioButton ID="RadioButton1" GroupName="a" CssClass="form-check-input me-2" runat="server"></asp:RadioButton>

                                        <label id="lbl1" runat="server">Pay with Gpay</label>

                                    </div>
                                    <div class="form-check d-flex align-items-center radbtn">
                                        <asp:RadioButton ID="RadioButton2" GroupName="a" CssClass="form-check-input me-2" runat="server"></asp:RadioButton>
                                        <label id="lbl2" runat="server">COD</label>

                                    </div>
                                </div>
                            </div>

                        </div>
                        <div class="col-4">
                            <div class="card shadow-lg border-0 rounded-4">
                            </div>
                            <div class="card shadow-lg border-0 rounded-4 mt-4">

                                <div class="card-body">
                                    <h6 class="mt-2 d-flex justify-content-between">SubTotal:-<span>
                                        <asp:Label Text="" runat="server" ID="subtotalLbl1" />
                                    </span></h6>
                                    <h6 class="mt-2 d-flex justify-content-between">Coupan Discount:-<span>
                                        <asp:Label Text="00" runat="server" />
                                    </span></h6>
                                    <h6 class="mt-2 d-flex justify-content-between">Tax:-
              <asp:Label Text="00" ID="tax1" runat="server" />
                                    </h6>

                                    <h6 class="mt-2 d-flex justify-content-between">Shiping charge:-
              <asp:Label Text="50" ID="Shiping" runat="server" /></h6>

                                </div>


                            </div>
                            <div class="card shadow-lg border-0 rounded-4">
                                <div class="card-footer">
                                    <h6 class="mt-2 d-flex justify-content-between">Total:-<span>
                                        <asp:Label Text="" runat="server" ID="GrandTotal1" />

                                    </span></h6>
                                </div>
                                <div class="card-footer">
                                    <asp:Button Text="PLACE ORDER" CssClass="btn btn-success" ID="Button6" runat="server" OnClick="Button6_Click" />

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </asp:Panel>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="content" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="javascript" runat="Server">
</asp:Content>

