<%@ Page Title="" Language="C#" MasterPageFile="~/Addmin/AdimMasterpage.master" AutoEventWireup="true" CodeFile="DashBoard.aspx.cs" Inherits="Addmin_DashBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" Runat="Server">
     <div class="container">
          <div class="page-inner">
            <div class="d-flex align-items-left align-items-md-center flex-column flex-md-row pt-2 pb-4"
            
              <div>
                <h3 class="fw-bold mb-3">Dashboard</h3>
              </div>
              <div class="ms-md-auto py-2 py-md-0">
                <a href="#" class="btn btn-label-info btn-round me-2">Manage</a>
                <a href="#" class="btn btn-primary btn-round">Add Customer</a>
              </div>
            </div>
              
                <%--  Today Start --%>
              <div class="row">
                <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-wallet text-info" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Today's Income</b></h6>
                    <h4 class="text-info fw-bold mb-0">
                        <asp:Label Text="0.00" ID="TodayEarnning" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
             <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-shopping-cart text-success" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Total Orders</b></h6>
                    <h4 class="text-success fw-bold mb-0">
                        <asp:Label Text="00" ID="TOrder" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
              
        

       <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-users text-primary" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>New Users</b></h6>
                    <h4 class="text-primary fw-bold mb-0">
                        <asp:Label Text="00" ID="NewUsers" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
</div>
                <%--  Today  End --%>

                <%--  Month Start --%>
                 <div class="row">
                <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-wallet text-info" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Month Income</b></h6>
                    <h4 class="text-info fw-bold mb-0">
                        <asp:Label Text="0.00" ID="MIncome" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
             <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-shopping-cart text-success" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Month  Orders</b></h6>
                    <h4 class="text-success fw-bold mb-0">
                        <asp:Label Text="00" ID="MOrder" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
              
        

       <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-users text-primary" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Month Users</b></h6>
                    <h4 class="text-primary fw-bold mb-0">
                        <asp:Label Text="00" ID="MUser" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
</div>
              <%--  Month End --%>

              <%-- Year Start --%>


              <div class="row">
                <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-wallet text-info" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Year Income</b></h6>
                    <h4 class="text-info fw-bold mb-0">
                        <asp:Label Text="0.00" ID="YIncome" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
             <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-shopping-cart text-success" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>Year  Orders</b></h6>
                    <h4 class="text-success fw-bold mb-0">
                        <asp:Label Text="00" ID="YOrder" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
              
         

       <div class="col-12 col-sm-6 col-md-4 mb-3">
        <div class="card">
            <div class="card-body d-flex align-items-center justify-content-between">
                
                <!-- ICON -->
                <div>
                    <i class="fa fa-users text-primary" style="font-size:32px;"></i>
                </div>

                <!-- TEXT -->
                <div class="text-end">
                    <h6 class="mb-1"><b>year Users</b></h6>
                    <h4 class="text-primary fw-bold mb-0">
                        <asp:Label Text="00" ID="Yuser" runat="server" />
                    </h4>
                </div>

            </div>
        </div>
    </div>
</div>

               <%-- Year End --%>

          </div>
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" Runat="Server">
</asp:Content>

