<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ComplaintNew.aspx.cs" EnableEventValidation="false" ValidateRequest="false" Inherits="CallCenter_ComplaintNew" EnableSessionState="ReadOnly" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <%-------------FeedBack-------------%>
    <link href="Content/Feedback.css" rel="stylesheet" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="shortcut icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="apple-touch-icon" href="NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />

    <script type="text/javascript" language="javascript">
        function toggleDivs() {

            var RB1 = document.getElementById("<%=rbtnCallRegarding.ClientID%>");
            var radio = RB1.getElementsByTagName("input");
            var divEnquiry = document.getElementById('<%= divEnquiry.ClientID %>');
            var divFeedback = document.getElementById('<%= divFeedback.ClientID %>');
            if (radio[3].checked == true) {
                divEnquiry.style.display = 'none';
                divsavedetails.style.display = 'none';
                divUser.style.display = 'none';
                divGrievanceby.style.display = 'none';
                divFeedback.style.display = 'block';
                return false;
            }
            else {
                divGrievanceby.style.display = 'block';
                divUser.style.display = 'block';
                divEnquiry.style.display = 'block';
                divsavedetails.style.display = 'block';
                divFeedback.style.display = 'none';
            }


        }
    </script>
    t>

    <script type="text/javascript" language="javascript">
        function selfclose() {
            window.opener.location.reload(true);
            self.close();
        }
        function ValidateDate() {
            var dt = document.getElementById('<%=txtDOB.ClientID %>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }

                return date1();
            }
            return true
        }

        function expmisValidate() {
            if (!ValidateDate()) {
                return false;
            }
        }
    </script>
    <script type="text/javascript" language="javascript" id="cal0x">
        var cal0x = new CalendarPopup("Div1");
        cal0x.showNavigationDropdowns();
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'Div1' || id == 'anchor3x' || id == 'anchor2x')
                document.getElementById('Div1').style.display = 'block';
            else
                document.getElementById('Div1').style.display = 'none';
        });
    </script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript">

        function EmailIdValidCheck(emailid) {
            var emailfilter = /^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
            if (emailid.length > 0) {
                if (!emailfilter.test(emailid)) { return false; }
                else { return true; }
            }
            else {
                return true;
            }
        }

        function SetContextkey1() {

    </script>
    <script type="text/javascript" language="javascript" id="Script1">
            var cal1x = new CalendarPopup("testdiv1");


            function popupcal(i) {
                var ca = new CalendarPopup("testdiv1");
                ca.select(txt, a, 'dd/MM/yyyy');
            }
    </script>
    <script language="javascript" type="text/javascript">
            function allownumbers(e) {
                var a = e.charCode;
                if (a == 0) { return; }
                return ((a >= 48 && a <= 57));
            }

           <%-- function FinalValidation() {
                var RB1 = document.getElementById("<%=rbtnCallRegarding.ClientID%>");
                var radio = RB1.getElementsByTagName("input");
                if (radio[0].checked == false && radio[1].checked == false) {
                    alert("Please Select Call Regarding  !!");
                    radio[0].focus();
                    return false;
                }


                if (document.getElementById('<%=txtIssuedetails.ClientID %>').value.length < 3) {
                    alert("Please Enter Coplaint Discription !!");
                    document.getElementById('<%=txtIssuedetails.ClientID %>').focus();
                    return false;
                }
                if (/[`~<>;:"/[\]|{}()=+!@#$%^&]/.test(document.getElementById('<%=txtIssuedetails.ClientID %>').value)) {

                    alert("Special Characters not allowed for Coplaint Discription  !!");
                    document.getElementById('<%=txtIssuedetails.ClientID %>').focus();
                    return false;
                }


                if (radio[1].checked == true) {
                    if (document.getElementById('<%=txtActionTaken.ClientID %>').value.length < 3) {
                        alert("Please Enter Action Taken !!");
                        document.getElementById('<%=txtActionTaken.ClientID %>').focus();
                        return false;
                    }
                }
                if (/[`~<>;:"/[\]|{}()=+!@#$%^&]/.test(document.getElementById('<%=txtActionTaken.ClientID %>').value)) {
                    alert("Special Characters not allowed for Action Taken !!");
                    document.getElementById('<%=txtActionTaken.ClientID %>').focus();
                    return false;
                }

                if (document.getElementById('<%=txtAADHAARNo.ClientID%>').value.length > 0) {
                    if (document.getElementById('<%=txtAADHAARNo.ClientID%>').value.match(numbers)) { }
                    else {
                        alert('Please Enter Aadhaar No. in Numbers !!');
                        document.getElementById('<%=txtAADHAARNo.ClientID %>').focus();
                        return false;
                    }
                    if (parseInt(document.getElementById('<%=txtAADHAARNo.ClientID%>').value.length) != 12) {
                        alert("Please Enter 12 digit Aadhaar CardNo !!");
                        document.getElementById("<%=txtAADHAARNo.ClientID%>").focus();
                        return false;
                    }
                }

                var uplcnt = 0;
                if (document.getElementById('<%=LBFile1.ClientID%>')) {
                    uplcnt = parseInt(uplcnt) + 1;
                }
                if (document.getElementById('<%=LBFile2.ClientID%>')) {
                    uplcnt = parseInt(uplcnt) + 1;
                }
                if (document.getElementById('<%=LBFile3.ClientID%>')) {
                    uplcnt = parseInt(uplcnt) + 1;
                }

                var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
                var control = new Array("<%=ftpUploadFiles1.ClientID%>", "<%=ftpUploadFiles2.ClientID%>", "<%=ftpUploadFiles3.ClientID%>");
                var flag = true;
                var upload_size = '<%=ViewState["upload_size"]%>';
                var upload_size_mb = Math.floor(upload_size / 1024);
                upload_size_mb = Math.floor(upload_size_mb / 1024);

                for (i = 0; i < 3; i++) {
                    if (document.getElementById(control[i])) {
                        if (document.getElementById(control[i]).value.length > 3) {
                            if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                                flag = false;
                                break;
                            }
                            if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                                alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                                return false;
                            }
                            var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                            if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
                                alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
                                return false;
                            }
                        }
                    }
                }
                if (!flag) {
                    alert("Only PDF,JPEG and JPG File Format is Allowed !!");
                    return false;
                }
                if (!Remove()) {
                    return false;
                }
            }
            function Remove() {
                var control = new Array("<%=ftpUploadFiles1.ClientID%>", "<%=ftpUploadFiles2.ClientID%>", "<%=ftpUploadFiles3.ClientID%>");
                if (document.getElementById(control[0]).value.length > 3 && document.getElementById(control[1]).value.length > 3) {
                    if (document.getElementById(control[0]).value.toLowerCase() == document.getElementById(control[1]).value.toLowerCase()) {
                        alert("Uploaded Files Should be With Different Name !!");
                        return false;
                    }
                    else { return true; }
                }
                else {
                    return true;
                }

            }--%>
    </script>
    <script type="text/javascript">           
            let countdown = 60;
            let timerInterval;

            function startTimer() {
                if (timerInterval) {
                    return; // Prevent multiple intervals
                }

                function updateTimer() {
                    const minutes = Math.floor(countdown / 60);
                    const seconds = countdown % 60;
                    const formattedTime = `${minutes < 10 ? '0' + minutes : minutes}:${seconds < 10 ? '0' + seconds : seconds}`;

                    if (document.getElementById('<%= Hdn_OTP.ClientID %>').value == "Resend OTP") {
                        document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = `Time remaining to resend OTP: ${formattedTime}`;
                    }
                    if (countdown <= 0) {
                        clearInterval(timerInterval);
                        timerInterval = null;
                        document.getElementById('<%= btn_Generate.ClientID %>').style.display = "block";
                        document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = "You can now resend the OTP.";
                    }
                    countdown--;
                }

                timerInterval = setInterval(updateTimer, 1000);
            }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">

    <div class="container-fluid">

        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
            <div class="container-fluid card">
                <div id="divHeaderRegister" class="card-header">
                    <div class="col-sm-12"><a>Register Grievance</a></div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-6">
                            <label for="rbtnCallRegarding" class="form-label small">
                                Grievance Regarding <sup style="color: red">*</sup>
                            </label>


                            <asp:RadioButtonList ID="rbtnCallRegarding" runat="server" RepeatDirection="Horizontal" CssClass="form-check-radio small" OnSelectedIndexChanged="rbtnCallRegarding_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="Enquiry" Text="Enquiry"></asp:ListItem>
                                <asp:ListItem Value="Complaint" Text="Complaint"></asp:ListItem>
                                <asp:ListItem Value="Request" Text="Request"></asp:ListItem>
                                <asp:ListItem Value="Feedback" Text="Feedback"></asp:ListItem>
                            </asp:RadioButtonList>

                        </div>

                        <div class="col-sm-4" id="divGrievanceby">
                            <label for="ddlGrievanceby" class="form-label small">
                                Grievance By
                            </label>
                            <asp:DropDownList ID="ddlGrievanceby" Enabled="false" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2"></div>
                    </div>
                </div>
            </div>
        </div>
        <div id="divUser" runat="server" class="card">
            <div class="row">
                <div class="card-header" id="divUserDetails">
                    <a>User Details</a>
                </div>
                <div class="col-sm-3">
                    <label for="txtName" class="form-label small">Name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control small"></asp:TextBox>
                </div>

                <div class="col-sm-3">
                    <label for="txtEmailid" class="form-label small">Email</label>
                    <asp:TextBox ID="txtEmailid" TextMode="Email" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="txtMob" class="form-label small">Mobile</label>
                    <div class="d-flex align-items-center justify-content-center">
                        <asp:TextBox ID="txtMob" runat="server" MaxLength="10" CssClass="form-control small" onkeypress="return validateMobile(event);"></asp:TextBox>
                        <asp:ImageButton ID="btn_Generate" runat="server" ImageUrl="../NewUI_V4/img/OTP.png" Width="30px" Height="30px" CssClass="refresh-button" ToolTip="OTP Validation" OnClick="btn_Generate_Click" OnClientClick="return validateMobile(null, true);" />

                        <asp:HiddenField ID="Hdn_OTP" runat="server" Value="Send OTP" />
                    </div>
                    <div class="timer" id="Div_OTP_Timer" runat="server" style="color: #0a66c2; font-family: Verdana; font-size: 14px;"></div>
                </div>
                <div class="col-sm-3">
                    <label runat="server" for="txtotp" class="form-label small">OTP</label>
                    <div class="d-flex">
                        <asp:TextBox ID="txtotp" Enabled="false" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                        <asp:Button ID="btnotpVerify" runat="server" Text="Verify" CssClass="btn btn-primary btn-sm" OnClick="btnotpVerify_Click" />
                    </div>
                </div>
            </div>
        </div>
        <div id="divEnquiry" runat="server" class="card" style="display: block;">

            <div class="row">
                <div class="card-header" id="divHeader">
                    <a>Enquiry/Complaint</a>
                </div>
                <div class="col-sm-3">
                    <asp:Label runat="server" for="ddlGrievanceAgainst" ID="lblGrievanceAgainst" class="form-label small">Complaint</asp:Label>
                    <asp:DropDownList ID="ddlGrievanceAgainst" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlGender" class="form-label small">Gender</label>
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>

                <div class="col-sm-3">
                      <label for="txtState" class="form-label small">State</label>
                    <asp:TextBox ID="txtState" runat="server" CssClass="form-control small" ReadOnly="true"></asp:TextBox>
                  <%--  <label for="txtComplainant" class="form-label small">Complainant Name</label>
                    <asp:TextBox ID="txtComplainant" runat="server" CssClass="form-control small"></asp:TextBox>--%>
                </div>
                <div class="col-sm-3">

                    <label for="txtDOB" class="form-label small">D.O.B</label>
                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;"></div>
                    <div class="d-flex ">
                        <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control small" Width="90%"></asp:TextBox>
                        <a id="anchor2x" onclick="cal0x.select(document.getElementById('<%=txtDOB.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                            <img alt="" src="../images/calendar.jpg" /></a>
                    </div>
                </div>
            </div>

            <div class="row">

                <div class="col-sm-3">
                   <label for="ddlNature" class="form-label small">Nature of Complaint</label>
                    <asp:DropDownList ID="ddlNature" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlDistrict" class="form-label small">District</label>
                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                  <label for="ddlStatus" class="form-label small">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlPriority" class="form-label small">Priority</label>
                    <asp:DropDownList ID="ddlPriority" runat="server" Enabled="false" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">

                <div class="col-sm-3">
                    <label for="ddlMuchspmjay" class="form-label small">MUCHS_PMJAY</label>
                    <asp:DropDownList ID="ddlMuchspmjay" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlEscalated" class="form-label small">Escalated To</label>
                    <asp:DropDownList ID="ddlEscalated" runat="server" Enabled="false" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
               
                <div class="col-sm-3">
                    <label for="ddlHospital" class="form-label small">Hospital</label>
                    <asp:DropDownList ID="ddlHospital" runat="server" CssClass="form-select small">
                    </asp:DropDownList>
                </div>
            </div>

            <div class="row">

                <div class="col-sm-3">
                   
                </div>
            </div>

            <div class="row">
                <div class="col-sm-12">

                    <div class="row">
                        <div class="col-sm-6">
                            <label for="txtIssuedetails" class="form-label small">Complaint Discription <sup style="color: red">*</sup></label>
                            <asp:TextBox ID="txtIssuedetails" runat="server" TextMode="MultiLine" MaxLength="2000" Rows="3" CssClass="form-control small"></asp:TextBox>
                        </div>
                        <div class="col-sm-6">
                            <label for="lblActionTaken" class="form-label small">Action Taken</label>
                            <asp:Label ID="lblActionTaken" runat="server" ForeColor="Red" Text="*" CssClass="form-label small"></asp:Label>
                            <asp:TextBox ID="txtActionTaken" runat="server" Enabled="false" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>

                        </div>
                    </div>

                </div>
            </div>


        </div>
        <div id="divFiles" runat="server" class="card" style="display: block;">
            <div class="row">
                <div class="card-header" id="divHeaderUploadFiles">
                    <a>Upload Files<asp:Label ID="lblupl_1" runat="server"></asp:Label></a>
                </div>
                <div class="col-sm-12">

                    <table class="gridview" style="width: 100%;">
                        <tbody>
                            <tr>
                                <td>
                                    <label for="" class="form-label small">Upload File1</label></td>
                                <td>
                                    <asp:FileUpload ID="ftpUploadFiles1" runat="server" CssClass="form-control small" /></td>
                                <td>
                                    <asp:LinkButton ID="LBFile1" runat="server" Visible="false" OnClick="LBFile1_Click" CssClass="form-link small"></asp:LinkButton></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="" class="form-label small">Upload File2</label></td>
                                <td>
                                    <asp:FileUpload ID="ftpUploadFiles2" runat="server" CssClass="form-control small" /></td>
                                <td>
                                    <asp:LinkButton ID="LBFile2" runat="server" Visible="false" OnClick="LBFile2_Click" CssClass="form-link small"></asp:LinkButton></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="" class="form-label small">Upload File3</label></td>
                                <td>
                                    <asp:FileUpload ID="ftpUploadFiles3" runat="server" CssClass="form-control small" /></td>
                                <td>
                                    <asp:LinkButton ID="LBFile3" runat="server" Visible="false" OnClick="LBFile3_Click" CssClass="form-link small"></asp:LinkButton></td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <div id="divFeedback" class="card" style="display: none" runat="server">

            <div class="card-header" id="myHeader">
                <a>Feedback</a>
            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="txtURN_Number" class="form-label small">URN Number</label>
                    <div class="input-group">
                        <asp:TextBox ID="txtURN_Number" MaxLength="30" runat="server" CssClass="form-control small" placeholder="Enter URN Number"></asp:TextBox>
                        <asp:Button ID="Button1" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" />
                    </div>
                </div>
                <div class="col-sm-3">
                    <label for="txtaadhaar" class="form-label small">AADHAAR Number</label>
                    <asp:TextBox ID="txtaadhaar" MaxLength="14" runat="server" CssClass="form-control small"
                        Placeholder="Enter 12-digit AADHAAR number"
                        oninput="formatAadhaar(this)" onkeypress="return NumValidate(event);" Enabled="false" />
                    <span id="aadhaarError" class="text-danger" style="display: none;"></span>
                </div>


                <div class="col-sm-3">
                    <label for="txtMobile" class="form-label small">Mobile No</label>
                    <asp:TextBox ID="TextBox1" runat="server" MaxLength="10" CssClass="form-control small"
                        placeholder="9999999999" oninput="validateMobileNumber() "
                        onkeypress="return NumValidate_Mob(event);" Enabled="false" />
                    <span id="lblMobileNumberError" class="text-danger" style="display: none;"></span>
                </div>

                <div class="col-sm-3">
                    <label for="txtBeneficiary" class="form-label small">Beneficiary Name</label>
                    <asp:TextBox ID="Beneficiary" runat="server" MaxLength="10" CssClass="form-control small" Enabled="false"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="txtBeneficiaryref" class="form-label small">Beneficiary Ref Number</label>
                    <asp:TextBox ID="txtBeneficiaryref" MaxLength="30" runat="server" CssClass="form-control small" Enabled="false"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="txtRationCard" class="form-label small">Ration Card Number</label>
                    <asp:TextBox ID="TextBox2" MaxLength="150" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" Enabled="false"></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <label for="ddlHospname" class="form-label small">Hospital Name</label>
                    <asp:DropDownList ID="ddlHospname" runat="server" CssClass="form-select small" Enabled="false">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlOwnership" class="form-label small">Ownership Type</label>
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-select small" Enabled="false">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="ddlHospDC" class="form-label small">Hospital/DC</label>
                    <asp:DropDownList ID="ddlHospDC" runat="server" CssClass="form-select small">
                        <asp:ListItem Value="">Select Hospital / DC</asp:ListItem>
                        <asp:ListItem Value="Private" Selected="True">Hospital</asp:ListItem>
                        <asp:ListItem Value="Government">DC</asp:ListItem>
                    </asp:DropDownList>

                </div>
                <div class="col-sm-3">
                    <label for="ddlhospDist" class="form-label small">Hospital District</label>
                    <asp:DropDownList ID="ddlhospDist" runat="server" CssClass="form-select small" Enabled="false">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="ddlBenDist" class="form-label small">Beneficiary District</label>
                    <span runat="server" id="sp_ddlBenDist" visible="true" style="color: #1b6599;">*</span>
                    <asp:DropDownList ID="ddlBenDist" runat="server" CssClass="form-select small" Enabled="false">
                    </asp:DropDownList>
                </div>
                <div class="col-sm-3">
                    <label for="txtEmail" class="form-label small">Email</label>
                    <asp:TextBox ID="TextBox3" runat="server" MaxLength="30" CssClass="form-control small" placeholder="Enter your email" Enabled="false"></asp:TextBox>

                </div>

            </div>
            <div class="row">
                <div class="col-sm-3">
                    <label for="ddltreQuality" class="form-label small">Treatment Quality</label>
                    <asp:DropDownList ID="ddltreQuality" runat="server" CssClass="form-select small">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="1">Excellent</asp:ListItem>
                        <asp:ListItem Value="2">Good</asp:ListItem>
                        <asp:ListItem Value="3">Average</asp:ListItem>
                        <asp:ListItem Value="4">Not Good</asp:ListItem>
                        <asp:ListItem Value="5">Poor</asp:ListItem>
                    </asp:DropDownList>

                    <asp:RequiredFieldValidator
                        ID="rfvTreatmentQuality"
                        runat="server"
                        ControlToValidate="ddltreQuality"
                        InitialValue="0"
                        ErrorMessage="Please select a treatment quality."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ForeColor="Red" />
                </div>


            </div>
            <div class="row">
                <div class="col-sm-6">
                    <label for="lblstarService" class="form-label small">How would you rate the quality of the healthcare services you received?</label>
                    <div class="star-rating">
                        <input type="radio" id="star5" name="healthcareRating" value="5" onclick="setRating(this, 'healthcare')" />
                        <label for="star5" title="5 stars">&#9733;</label>
                        <input type="radio" id="star4" name="healthcareRating" value="4" onclick="setRating(this, 'healthcare')" />
                        <label for="star4" title="4 stars">&#9733;</label>
                        <input type="radio" id="star3" name="healthcareRating" value="3" onclick="setRating(this, 'healthcare')" />
                        <label for="star3" title="3 stars">&#9733;</label>
                        <input type="radio" id="star2" name="healthcareRating" value="2" onclick="setRating(this, 'healthcare')" />
                        <label for="star2" title="2 stars">&#9733;</label>
                        <input type="radio" id="star1" name="healthcareRating" value="1" onclick="setRating(this, 'healthcare')" />
                        <label for="star1" title="1 star">&#9733;</label>
                    </div>
                    <asp:CustomValidator
                        ID="cvHealthcareRating"
                        runat="server"
                        ClientValidationFunction="validateHealthcareRating"
                        ErrorMessage="Users must select at least one star."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ForeColor="Red" />
                </div>

                <div class="col-sm-6">
                    <label for="lblmucusServices" class="form-label small">How satisfied are you with the process of availing the AB PMJAY services?</label>
                    <div class="star-rating">
                        <input type="radio" id="star51" name="muchsRating" value="5" onclick="setRating(this, 'muchs')" />
                        <label for="star51" title="5 stars">&#9733;</label>
                        <input type="radio" id="star41" name="muchsRating" value="4" onclick="setRating(this, 'muchs')" />
                        <label for="star41" title="4 stars">&#9733;</label>
                        <input type="radio" id="star31" name="muchsRating" value="3" onclick="setRating(this, 'muchs')" />
                        <label for="star31" title="3 stars">&#9733;</label>
                        <input type="radio" id="star21" name="muchsRating" value="2" onclick="setRating(this, 'muchs')" />
                        <label for="star21" title="2 stars">&#9733;</label>
                        <input type="radio" id="star11" name="muchsRating" value="1" onclick="setRating(this, 'muchs')" />
                        <label for="star11" title="1 star">&#9733;</label>
                    </div>
                    <asp:CustomValidator
                        ID="cvMuchsRating"
                        runat="server"
                        ClientValidationFunction="validateMuchsRating"
                        ErrorMessage="Users must select at least one star."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ForeColor="Red" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-6">
                    <label for="lblstarService" class="form-label small">Were the staff and medical professionals helpful and courteous?</label>
                    <asp:RadioButtonList ID="RadEligibility" runat="server" RepeatDirection="Horizontal" CssClass="radio-options">
                        <asp:ListItem Value="Yes" Text="Yes" />
                        <asp:ListItem Value="No" Text="No" />
                        <asp:ListItem Value="SomeWhat" Text="Somewhat" />
                    </asp:RadioButtonList>

                    <asp:RequiredFieldValidator
                        ID="rfvRadEligibility"
                        runat="server"
                        ControlToValidate="RadEligibility"
                        ErrorMessage="Please select one option."
                        CssClass="text-danger small"
                        Display="Dynamic"
                        ForeColor="Red"
                        InitialValue="" />
                    <!-- Set InitialValue to an empty string -->
                </div>


                <div class="col-sm-6">
                    <label for="ddlmuchusfac" class="form-label small">How easy was it to acess the MUCHS_PMJAY services at the healthcare facility?</label>
                    <div class="col-sm-5">
                        <asp:DropDownList ID="ddlmuchusfac" runat="server" CssClass="form-select small">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="1">Very Easy</asp:ListItem>
                            <asp:ListItem Value="2">Easy</asp:ListItem>
                            <asp:ListItem Value="3">Neutral</asp:ListItem>
                            <asp:ListItem Value="4">Difficult</asp:ListItem>
                            <asp:ListItem Value="5">Very Difficult</asp:ListItem>
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="rfvDdlMuchusfac"
                            runat="server"
                            ControlToValidate="ddlmuchusfac"
                            ErrorMessage="Please select an option."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ForeColor="Red"
                            InitialValue="0" />
                    </div>

                </div>

            </div>
            <div class="row">
                <div class="col-sm-6">
                    <label for="ddlmuchusfac" class="form-label small">Please provide any additional comments or suggestions for improvements:</label>
                    <textarea id="txtWadh" runat="server" style="width: 100%; height: 65px;" class="form-control"> </textarea>
                </div>
            </div>
            <div style="text-align: center; padding-top: 10px;">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn_Grievance btn-primary btn-sm" />
            </div>

        </div>

        <div class="container-fluid" style="display: block;">

            <div runat="server" id="divsavedetails" class="row" style="overflow-y: hidden;">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="BtnSave" runat="server" Text="Submit" OnClientClick="return FinalValidation();" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_Click" />
                    <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="btn btn-secondary btn-sm" OnClick="BtnClear_Click" />
                    <asp:HiddenField ID="hidRefno" runat="server" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ForeColor="Red" Visible="false" ></asp:Label>
                </div>
            </div>
            <%--<div class="card-body bg-white">
                            
                            
                        </div>--%>

            <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                <div class="container">
                    <div class="header">
                        Checking...
                    </div>
                    <div class="body">
                        <img src="../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>

</asp:Content>

