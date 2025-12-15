<%@ Page Title="" Language="C#" MasterPageFile="~/E-Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="AddressAdd.aspx.cs" Inherits="E_Client_AddressAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceMiddle" Runat="Server">
    <section class="about_us mt-5">
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-12">
                <div class="card shadow-lg border-0 rounded-4 w-100">
                    <div class="card-body py-5">

                        <h2 class="fw-bold text-center text-primary mb-4">Address</h2>

                        <!-- Row 1: Name & Email -->
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">First Name</label>
                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server" placeholder="Enter your name"></asp:TextBox>
                               <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                                    ErrorMessage="Please enter your name" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Name can contain only letters" ValidationExpression="^[a-zA-Z\s]+$" ControlToValidate="txtName" ForeColor="Red"></asp:RegularExpressionValidator>
                            </div>
                         
                        </div>

                        <!-- Row 2: Password & Mobile -->
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">LandMark</label>
                                <asp:TextBox ID="txtLandMark" CssClass="form-control" runat="server" placeholder="Enter your LandMark"></asp:TextBox>
                        <        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtLandMark"
                                    ErrorMessage="Please enter your LandMark" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">Altemate Mobile</label>
                                <asp:TextBox ID="TextAltMob" CssClass="form-control" runat="server" placeholder="Enter your Altemate Mobile"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="altmob" runat="server" ControlToValidate="TextAltMob"
                                    ErrorMessage="Please enter your Altemate Mobile" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                             <div class="col-md-6">
                                <label class="form-label fw-semibold">PinCode</label>
                                <asp:TextBox ID="TextPin" CssClass="form-control" runat="server" placeholder="Enter your  PinCode"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="pincode" runat="server" ControlToValidate="TextPin"
                                    ErrorMessage="Please enter your PinCode" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">Mobile</label>
                                <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server" placeholder="Enter your mobile number"></asp:TextBox>
                             <asp:RequiredFieldValidator ID="rfvMobile" runat="server" ControlToValidate="txtMobile"
                                    ErrorMessage="Please enter your mobile" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Enter a valid 10-digit mobile number" ControlToValidate="txtMobile" ValidationExpression="^[0-9]{10}$" ForeColor="Red"></asp:RegularExpressionValidator>

                            </div>
                        </div>

                        <!-- Row 3: Country -->
                        <div class="row mb-3">
                            <div class="col-md-12">
                                <label class="form-label fw-semibold">Country</label>
                                <asp:DropDownList ID="ddlCountry" CssClass="form-select" runat="server" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                 
                                </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlCountry"
                                    ErrorMessage="Please Select Country" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <!-- Row 4: City & State -->
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">City</label>
                                   <asp:DropDownList ID="DdCity" CssClass="form-select" runat="server" AutoPostBack="true">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                 
                                </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="DdCity"
                                    ErrorMessage="Please Enter City" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">State</label>
                                <asp:DropDownList ID="DdState" CssClass="form-select" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdState_SelectedIndexChanged">
                                    <asp:ListItem Value="">---Select Value----</asp:ListItem>
                                 
                                </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="DdState"
                                    ErrorMessage="Please Enter State" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <!-- Row 5: Gender & Address -->
                        <div class="row mb-3">
                        
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">Address</label>
                                <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" placeholder="Enter your address"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtAddress"
                                    ErrorMessage="Please Enter Address" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                              <div class="col-md-6">
                                <label class="form-label fw-semibold">Locality</label>
                                <asp:TextBox ID="TextLocality" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" placeholder="Enter your Locality"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="TextLocality"
                                    ErrorMessage="Please Enter Locality" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="--Select Status--" Value=""></asp:ListItem>
                                         <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                                       <asp:ListItem Text="Deactive" Value="0"></asp:ListItem>
</asp:DropDownList>

                        </div>

                        <!-- register button -->
                      <div class="text-center mt-3">
                            <asp:button id="btnregister" runat="server" text="register" OnClick="btnregister_Click" cssclass="btn btn-primary px-4 py-1 fw-semibold" />
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</section>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="content" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="javascript" Runat="Server">
</asp:Content>

