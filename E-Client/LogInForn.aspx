<%@ Page Title="" Language="C#" MasterPageFile="~/E-Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="LogInForn.aspx.cs" Inherits="E_Client_LogInForn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceMiddle" Runat="Server">
       <section class="sign_in mt_100 mb_100">
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-xxl-3 col-lg-4 col-xl-4 d-none d-lg-block wow fadeInLeft">
                <div class="sign_in_img">
                    <img src="assets/images/sign_in_img.jpg" alt="Sign In" class="img-fluid w-100">
                </div>
            </div>

            <div class="col-xxl-4 col-lg-7 col-xl-6 col-md-10 wow fadeInRight">
                <div class="sign_in_form">
                    <h3>Sign In to Continue 👋</h3>

                    <div class="row">
                        <!-- Email Field -->
                        <div class="col-xl-12">
                            <div class="single_input">
                                <label>Email</label>
                                <asp:TextBox ID="txt1Email" runat="server" CssClass="form-control" placeholder="example@zenis.com" TextMode="Email"></asp:TextBox>
                                <asp:RequiredFieldValidator 
                                    ID="rfvEmail" 
                                    runat="server" 
                                    ControlToValidate="txt1Email"
                                    ErrorMessage="Email is required" 
                                    ForeColor="Red" 
                                    Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <!-- Password Field -->
                        <div class="col-xl-12">
                            <div class="single_input">
                                <label>Password</label>
                                <asp:TextBox ID="txt1Password" runat="server" CssClass="form-control" placeholder="********"></asp:TextBox>
                                <asp:RequiredFieldValidator 
                                    ID="rfvPassword" 
                                    runat="server" 
                                    ControlToValidate="txt1Password"
                                    ErrorMessage="Password is required" 
                                    ForeColor="Red" 
                                    Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <!-- Login Button -->
                        <div class="col-xl-12">
                            <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="common_btn w-100" OnClick="btnLogin_Click" />
                        </div>
                    </div>

                    <div class="mt-3 text-center">
                        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger fw-bold"></asp:Label>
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

