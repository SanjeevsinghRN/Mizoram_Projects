<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalEmpanellmentRequest.aspx.cs" Inherits="HospEmpanel_HospitalEmpanellmentRequest" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Hospital Empanellment Search  </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <style type="text/css">
        .form-label,
        .gridView tr td,
        .form-control,
        .btn,
        .headerContent2 {
            font-size: 1.5rem !important;
        }

        h6, .h6 {
            font-size: 2rem;
        }

        .card .card-header a {
            font-size: 2rem;
        }

        .otp-panel {
            position: fixed;
            top: 50%;
            left: 50%;
            width: 40%;
            height: 30%;
            max-width: 400px;
            background: white;
            border-radius: 10px;
            box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.2);
        }

            .otp-panel .card {
                border: none;
                padding: 20px;
            }

            .otp-panel .form-control {
                width: 80%;
                font-size: 1rem;
                text-align: center;
                border: 1px solid #ccc;
                border-radius: 5px;
                padding: 8px;
            }

        .gridView {
            border: 2px solid #cccccc !important
        }

            .gridView tr td {
                border: 2px solid #cccccc !important
            }

            .gridView tbody tr th {
                border: 2px solid #cccccc !important
            }
    </style>
    <script language="javascript" type="text/javascript">


        function ValidateOtherReport() {

            <%--var Mobile = document.getElementById('<%=TxtMobile.ClientID%>').value;
            var CEOemail = document.getElementById('<%=TxtCEOemail.ClientID%>').value;
            var regno = document.getElementById('<%=TxtEntityRegNo.ClientID%>').value;
            var count = 0;

            if (Mobile.length > 0) {
                count = count + 1;
            }
            if (CEOemail.length > 0) {
                count = count + 1;
            }
           
            if (regno.length > 0) {
                count = count + 1;
            }

            if (document.getElementById('<%=TxtApptId.ClientID%>').value.length < 5) {
                alert("Please Enter Empanellment Request Ref.Id");
                document.getElementById('<%=TxtApptId.ClientID%>').focus();
                return false;
            }
            else if (count < 1) {
                alert("Please Enter  Two More fields Data For Search");
                return false;
            }
            else if (count < 2) {
                alert("Please Enter One More  fields Data For Search");
                return false;
            }--%>
           <%-- if ((document.getElementById('<%=TxtMobile.ClientID%>').value.length > 0) && document.getElementById('<%=TxtMobile.ClientID%>').value.length < 10) {
                alert("Please Enter Mobile No.(10 digit)");
                document.getElementById("<%=TxtMobile.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtMobile.ClientID%>').value.length > 0 && isNaN(parseInt(document.getElementById('<%=TxtMobile.ClientID%>').value))) {
                alert("Please Enter Mobile No. in Numbers");
                document.getElementById("<%=TxtMobile.ClientID%>").focus();
                return false;
            }
            if (EmailValidCheck('TxtCEOemail') == false) {
                return false;
            }

            if (document.getElementById('<%=TxtApptId.ClientID%>').value.length > 0) {
                if (document.getElementById('<%=TxtApptId.ClientID%>').value.length < 5) {
                    alert("Please Enter Empanellment Request Ref.Id");
                    document.getElementById('<%=TxtApptId.ClientID%>').focus();
                    return false;
                }
            }--%>
            <%--if (document.getElementById('<%=TxtEntityRegNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtEntityRegNo.ClientID%>").value, "Entity Registration No")) {
                    return false;
                }
            }--%>
        }


        function validateCEOInfo() {
          <%--  var mobile = document.getElementById('<%= TxtMobile.ClientID %>').value.trim();
            var email = document.getElementById('<%= TxtCEOemail.ClientID %>').value.trim();--%>

            // Mobile validation: 10-15 digits, only numbers
            var mobilePattern = /^[0-9]{10,15}$/;

            // Email validation: Basic format check
            var emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

            if (mobile === "" || !mobilePattern.test(mobile)) {
                alert("Please enter a valid CEO Mobile Number (10-digits).");
                return false;
            }

            if (email === "" || !emailPattern.test(email)) {
                alert("Please enter a valid CEO Email.");
                return false;
            }

            return true; // Proceed with request
        }

      <%--  function Validatesearch() {
            return validateSearchinput(document.getElementById("<%=TxtApptId.ClientID%>"));
        }--%>

        function EmailValidCheck(emailtxt) {
            var email1 = document.getElementById(emailtxt).value;
            var emailfilter = /^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
            if (email1.length > 0) {
                var returnval = emailfilter.test(email1);
                if (returnval == false) {
                    alert("Please Enter Valid Employee Email ID")
                    document.getElementById(emailtxt).focus();
                    return false;
                }
            }
        }

        function ValidateOTP() {
            if (document.getElementById('<%=TxtOTP.ClientID%>').value.length < 6) {
                alert("Please Enter OTP.");
                document.getElementById('<%=TxtOTP.ClientID%>').focus();
                return false;
            }
<%--            document.getElementById('<%=BtnShow.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnShow.ClientID%>').style.display=''", 10000)--%>
        }

        //function ValidateEmpanelmentDetails() {

        //}

    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div id="form2" runat="server" autocomplete="off">
        <div class="content" style="overflow-x: auto; padding-top: 20px;">
        <%--<header style="height: 50px;">
            <div class="header">
                <div class="container-fluid">
                    <div class="row text-align-center" style="height: 80px;">
                        <div class="col-1"></div>
                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/Logo.png" style="height: 50px; width: 50px;" alt="Mizoram Logo" id="hconlogo" runat="server" />
                            </div>
                        </div>
                        <div class="col-8">
                            <div class="header-text align-content-center" style="height: 50%;">
                                Mizoram State Health Care Society, Government of Mizoram
                            </div>
                        </div>
                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/PMJAY-Preview.png" alt="PMJAY Logo" id="pmjay_logo" style="height: 50%;" />
                            </div>
                        </div>
                        <div class="col-2" style="height: 100%;">
                        </div>
                    </div>
                </div>
            </div>
        </header>--%>

        <div class="form-header" id="myHeader" style="margin-top: 15px; font-size:2rem">
            <div>Health Care Provider Empanellment Information </div>
        </div>

        <div class="container-fluid" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div id="accordion1">
                <div id="Div_SpecialityDetails">
                   <%-- <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                    </div>--%>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <%--<div class="row">
                                <div class="col-sm-4">
                                    <label for="TxtMobile" class="form-label small">CEO Mobile<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtMobile" runat="server" CssClass="form-control small" MaxLength="10"></asp:TextBox>
                                </div>
                                <div class="col-sm-4">
                                    <label for="TxtCEOemail" class="form-label small">CEO Email<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtCEOemail" runat="server" CssClass="form-control small" MaxLength="100"></asp:TextBox>
                                </div>
                                <div class="col-sm-4">
                                    <label for="TxtApptId" class="form-label small">Ref. Id</label>
                                    <asp:TextBox ID="TxtApptId" runat="server" CssClass="form-control small" MaxLength="30"></asp:TextBox>
                                </div>

                            </div>--%>
                            <!-- New row for buttons -->
                            <%--<div class="row mt-4">
                                <div class="col-sm-2 text-start">
                                    <asp:Button ID="Btn_OTP" runat="server" Text="Request OTP" CssClass="btn btn-primary btn-sm" OnClientClick="return validateCEOInfo();" OnClick="BtnOTP_Click" />
                                    <asp:Button ID="BtnShow" runat="server" Text="Find Status" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateOtherReport();" OnClick="BtnShow_Click" />
                                </div>
                            </div>--%>
                            <br />

                            <div class="row">
                                <%--<div class="row">
                                    <asp:Button ID="BtnAddHos" runat="server" Text="ADD HOSPITAL" CssClass="btn btn-primary btn-sm" OnClick="BtnAddHos_Click" Style="margin-left: 85%;" Width="150px" />
                                </div>--%>
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:GridView ID="GV_EmpanelmentSearch" runat="server" CssClass="custom-grid display" Width="100%" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"  AllowPaging="true" PageSize="10"
                                               RowStyle-HorizontalAlign="Left" AutoGenerateColumns="False" OnSelectedIndexChanged="GV_EmpanelmentSearch_SelectedIndexChanged" DataKeyNames="provider_status,HID,REFNO" OnRowDataBound="GV_EmpanelmentSearch_RowDataBound"
                                                OnRowCommand="GV_EmpanelmentSearch_RowCommand" AlternatingRowStyle-BackColor="GhostWhite">
<%--                                                <RowStyle HorizontalAlign="Center" />--%>
                                                <Columns>
                                                    <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,REFNO"
                                                        DataNavigateUrlFormatString="~/HospEmpanel/Stage1.aspx?refno={1}&HID={0}" HeaderText="History Id" />
                                                    <asp:BoundField DataField="provider_status" HeaderText="Hospital Request" />
                                                    <asp:BoundField DataField="STATUS1" HeaderText="Payer Response" />
                                                    <asp:BoundField DataField="CURRENT_STATUS" HeaderText="Status" />
                                                    <asp:BoundField DataField="PROVIDER_SUBMIT_TIME" HeaderText="Submit Time" />
                                                    <asp:BoundField DataField="STATUSTIME" HeaderText="Process Time" />
                                                    <asp:BoundField DataField="APPLICANT_NAME" HeaderText="Applicant" />
                                                    <asp:BoundField DataField="APPLICANT_MOBILE_NO" HeaderText="Applicant Mobile" />
                                                    <asp:TemplateField HeaderText="Registration Status">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRegistrationStatus" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:HyperLinkField  DataNavigateUrlFields="HID,REFNO,provider_status" DataNavigateUrlFormatString="ProviderLetter.aspx?refno={1}&HID={0}&Userid='Hospital'" Text="View"/>--%>
                                                    <asp:TemplateField HeaderText="Payer Letter" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" Text="View" Visible="false"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                              <%--  <HeaderStyle CssClass="form-label small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                <PagerTemplate>
                                                    <div class="pager">
                                                        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                                        <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
                                                            Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                                        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true" />
                                                        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
                                                    </div>
                                                </PagerTemplate>
                                            </asp:GridView>
                                        </ContentTemplate>
                                       <%-- <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnShow" />
                                        </Triggers>--%>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>




        <%-- <asp:Panel ID="pnl_OTP" runat="server" Style="display: none; width: 30%; top: 50%; height: 30%" CssClass="card">
            <div class="card-header">
                <a>Enter OTP  &nbsp;</a>
            </div>
            <div class="card-body text-center">
                <asp:TextBox ID="TxtOTP" runat="server" CssClass="form-control small" MaxLength="6" Style="width: 70%; margin: 0 auto; display: block;" TextAlign="Center"></asp:TextBox>
                <br />
                <asp:Button Text="Submit" runat="server" ID="BtnSaveOTP" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateOTP();" OnClick="BtnSaveOTP_Click" />
                &nbsp;
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" />
                <input type="hidden" id="hdnrefno" runat="server" />
            </div>
        </asp:Panel>--%>

        <asp:Panel ID="pnl_OTP" runat="server" CssClass="otp-panel">
            <div class="card">
                <div class="card-header text-center">
                    <strong>Enter OTP</strong>
                </div>
                <div class="card-body text-center">
                    <asp:TextBox ID="TxtOTP" runat="server" CssClass="form-control small text-center"
                        MaxLength="6" Style="width: 90%; margin-top: 20px; margin-left: 15px;" placeholder="Enter OTP Here"></asp:TextBox>
                    <br />
                    <br />
                    <asp:Button Text="Submit" runat="server" ID="BtnSaveOTP"
                        CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateOTP();"
                        OnClick="BtnSaveOTP_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel"
                        CssClass="btn btn-secondary btn-sm" />
                </div>
            </div>
            <input type="hidden" id="hdnrefno" runat="server" />
        </asp:Panel>

        <ajaxToolkit:ModalPopupExtender ID="ModalPopupSaveOTP" runat="server" BackgroundCssClass="modalBackground"
            TargetControlID="hdnrefno" BehaviorID="MPE1" RepositionMode="None" PopupControlID="pnl_OTP" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnl_OTP" />

        </div>
    </div>
</asp:Content>
