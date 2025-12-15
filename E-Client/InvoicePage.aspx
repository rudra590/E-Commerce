<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InvoicePage.aspx.cs" Inherits="E_Client_InvoicePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
    body {
        background: #f7f7f7;
        font-family: Arial, sans-serif;
    }

    #invoice {
        max-width: 900px;
        margin: 20px auto;
        background: #fff;
        padding: 25px;
        border-radius: 10px;
        box-shadow: 0 0 10px rgba(0,0,0,0.1);
    }

    .dashboard_order_invoice {
        padding: 20px;
    }

    .dashboard_invoice_logo_area {
        display: flex;
        align-items: center;
        justify-content: space-between;
        border-bottom: 2px solid #eee;
        padding-bottom: 15px;
        margin-bottom: 20px;
    }

    .invoice_logo img {
        width: 120px;
    }

    .dashboard_invoice_logo_area .text h2 {
        text-transform: uppercase;
        font-size: 25px;
        margin: 0;
        font-weight: bold;
    }

    .dashboard_invoice_logo_area .text p {
        margin: 3px 0;
        font-size: 14px;
    }

    .dashboard_invoice_header {
        background: #f9f9f9;
        padding: 15px;
        border-left: 4px solid #007bff;
        margin-bottom: 25px;
    }

    .dashboard_invoice_header h2 {
        margin-bottom: 10px;
        font-size: 20px;
    }

    .dashboard_invoice_header ul {
        list-style: none;
        padding: 0;
        margin: 0;
    }

    .dashboard_invoice_header ul li {
        margin-bottom: 5px;
        font-size: 14px;
    }

    .dashboard_invoice_header span {
        font-weight: bold;
        margin-right: 5px;
    }

    .invoice_table table {
        width: 100%;
        border-collapse: collapse;
    }

    .invoice_table th {
        background: #007bff;
        color: white;
        padding: 10px;
        text-align: left;
    }

    .invoice_table td {
        padding: 10px;
        border-bottom: 1px solid #ddd;
        font-size: 14px;
    }

    .invoice_table tr:nth-child(even) {
        background: #f9f9f9;
    }

    .invoice_table tr:last-child td {
        border-bottom: none;
    }

    .dashboard_invoice_footer {
        margin-top: 20px;
        text-align: center;
    }

    .dashboard_invoice_footer h4 {
        margin-bottom: 10px;
    }

    .common_btn {
        display: inline-block;
        padding: 8px 18px;
        background: #007bff;
        color: white;
        text-decoration: none;
        margin: 5px;
        border-radius: 4px;
        transition: .3s;
    }

    .common_btn:hover {
        background: #0056b3;
    }

    /* PRINT CSS */
    @media print {
        body {
            background: white;
        }
        #invoice {
            box-shadow: none;
            border-radius: 0;
        }
        .common_btn {
            display: none !important;
        }
    }
</style>
</head>
<body>
        <div class="dashboard_order_invoice_area" id="invoice">
                            


                                    <div class="dashboard_order_invoice">
                                        <div class="dashboard_invoice_logo_area">
                                            <div class="invoice_logo">
                                                <img src="assets/images/logo_2.png" alt="logo" class="img-fluid w-100">
                                            </div>
                                            <div class="text">
                                                <h2>invoice</h2>
                                                <p>
                                                    <asp:Label  runat="server" ID="lBLBill" />
                                                </p>
                                                <p>date:
                                                    <asp:Label  ID="lBLDate" runat="server"  />

                                                </p>
                                            </div>
                                        </div>
                                        <div class="dashboard_invoice_header">
                                           
                                            <div class="text">
                                                <h2>Ship To</h2>
                                                <ul>
                                                    <li><span>Name:</span>
                                                        <asp:Label  runat="server" ID="ShiName" />
                                                    </li>
                                                    <li><span>Email:</span> example@yahoo.com</li>
                                                    <li><span>Phone:</span>
                                                        <asp:Label  runat="server" ID="ShipMob" />

                                                    </li>
                                                    <li><span>Address:</span>
                                                        <asp:Label  runat="server" ID="ShiAddress" />

                                                    </li>
                                                                    <li><span>AltMobile:</span>
                                                        <asp:Label runat="server" ID="AltMob" />

                                                    </li>
                                                </ul>
                                            </div>
                                        </div>
                                        <div class="invoice_table">
                                            <div class="table-responsive">
                                                <table class="table">
                                                    <thead>
                                                        <tr>
                                                            <th>Name</th>
                                                            <th>Price</th>
                                                            <th>Quantity</th>
                                                            <th>Total</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:Repeater runat="server" ID="InvBill"   >
                                <ItemTemplate>
                                                        <tr>
                                                            <td>
                                                                <asp:Label Text='<%# Eval("ProductName") %>' runat="server" ID="PName" />
                                                            </td>
                                                            <td>
                                                                <asp:Label Text='<%# Eval("Price") %>' runat="server" ID="Pprice" />

                                                            </td>
                                                            <td>
                                                                <asp:Label Text='<%# Eval("Quntity") %>' runat="server" ID="Qty" />

                                                            </td>
                                                            <td>
                                                                   <asp:Label Text='<%# Eval("Total") %>' runat="server" ID="Total" />
                                                            </td>
                                                        </tr>

                                                   
                                                       
                                      </ItemTemplate>
                            </asp:Repeater>
                                                         <tr>
                                                            <td colspan="3"><b>Subtotal</b></td>
                                                            <td><b>
                                                                   <asp:Label  runat="server" ID="GTotal" Text='<%# Eval("Total") %>' />

                                                                </b></td>
                                                        </tr>
                                               <%--         <tr>
                                                            <td colspan="3">Delivery Charge</td>
                                                            <td>$10.00</td>
                                                        </tr>--%>
                                                       
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                        <div class="dashboard_invoice_footer">
                                            <h4>Notes</h4>
                                            <p>Thanks for your purchase</p>
                                            <a class="common_btn" href="#" onclick="window.print()">Print PDF</a>
                                            <a class="common_btn" href="#" onclick="downloadBill()">Download Bill</a>

                                        </div>
                                    </div>
                              
                        </div>
</body>
</html>
