<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Complaint_New.aspx.cs" Inherits="CallCenter_Complaint_New" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <%-------------FeedBack-------------%>
    <link href="../Content/Feedback.css" rel="stylesheet" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="shortcut icon" href="NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="apple-touch-icon" href="NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />
    <link rel="icon" href="NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />
    <script type="text/javascript">
        function positionTestDiv() {
            var txtDOB = document.getElementById('<%= txtDOB.ClientID %>');
            var testDiv = document.getElementById('testdiv1');
            var txtDOBPosition = txtDOB.getBoundingClientRect();
            testDiv.style.top = '50px';
            testDiv.style.left = '20px';
            testDiv.style.visibility = 'visible';
        }
</script>
    <script type="text/javascript">
        function selfclose() {
            window.opener.location.reload(true);
            self.close();
        }
        function validateMobile(event) {
            var key = event.which || event.keyCode;
            var mobile = event.target.value;
            if (key < 48 || key > 57) {
                if (key !== 8) {
                    return false;
                }
            }
            if (mobile.length === 0 && (key < 54 || key > 57)) {
                alert("Mobile number must start with 6-9.");
                return false;
            }
            if (mobile.length >= 10) {
                return false;
            }
            return true;
        }
    </script>

    <script type="text/javascript" language="javascript">       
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
    <script type="text/javascript" language="javascript" id="cal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor2x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
        window.addEventListener('beforeunload', function (event) {
            document.getElementById('testdiv1').style.display = 'none';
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
            function FinalValidation() {
                var RB1 = document.getElementById("<%=rbtnCallRegarding.ClientID%>");
                var radio = RB1.getElementsByTagName("input");
                if (radio[0].checked == false && radio[1].checked == false) {
                    alert("Please Select Grievance Regarding  !!");
                    radio[0].focus();
                    return false;
                }
                if (document.getElementById('<%=ddlDistrict.ClientID%>').value == "0") {
                    alert("Please Select District. !!");
                    document.getElementById("<%=ddlDistrict.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById('<%=ddlNature.ClientID%>').value == "0") {
                    alert("Please select a Nature of Complaint.!");
                    document.getElementById("<%=ddlNature.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById('<%=ddlMuchspmjay.ClientID%>').value == "0") {
                    alert("Please select a MUCHS Id Available .!");
                    document.getElementById("<%=ddlMuchspmjay.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById('<%=txtDOB.ClientID %>').value.length < 3) {
                    alert("Please Enter D.O.B !!");
                    document.getElementById('<%=txtDOB.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=txtMUCHSId.ClientID %>').value.length < 3) {
                    alert("Please Enter Muchs Id !!");
                    document.getElementById('<%=txtMUCHSId.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=txtIssuedetails.ClientID %>').value.length < 3) {
                    alert("Please Enter Complaint Discription !!");
                    document.getElementById('<%=txtIssuedetails.ClientID %>').focus();
                    return false;
                }
                if (/[`~<>;:"/[\]|{}()=+!@#$%^&]/.test(document.getElementById('<%=txtIssuedetails.ClientID %>').value)) {

                    alert("Special Characters not allowed for Complaint Discription  !!");
                    document.getElementById('<%=txtIssuedetails.ClientID %>').focus();
                    return false;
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
            }
    </script>
    <script type="text/javascript">           
            let countdown = 60;
            let timerInterval;

            function startTimer() {
                if (timerInterval) {
                    return;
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

</head>
<body>

    <div class="header">
        <div class="container-fluid">
            <div class="row text-align-center" style="height: 50px;">
                <div class="col-2 align-content-center">
                    <div class="logo" style="height: 100%; text-align: center;">
                        <img src="../NewUI_V4/img/Logo.png" id="hconlogo" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo">
                    </div>
                </div>
                <div class="col-8">
                    <div class="header-text align-content-center" style="height: 100%;">MUHCS</div>
                </div>
                <div class="col-2 align-content-center">
                    <div class="logo" style="height: 100%; text-align: center;">
                        <img src="../NewUI_V4/img/MHSSP.png" id="Img1" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo">
                    </div>
                </div>
            </div>

            <form id="form1" runat="server" style="overflow-x: hidden; margin-top: 10px; overflow-y: auto; height: 80vh;">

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

                                <div class="col-sm-4" id="divGrievanceby" runat="server" visible="false">
                                    <label for="ddlGrievanceby" class="form-label small">
                                        Grievance By
                                    </label>
                                    <asp:DropDownList ID="ddlGrievanceby"  runat="server" AutoPostBack="true" CssClass="form-select small" OnSelectedIndexChanged="ddlGrievanceby_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2"></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="divUser" visible="false" runat="server" class="card">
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
                        <div class="col-sm-3" runat="server" id="divOtp" visible="false">
                            <label runat="server" for="txtotp" class="form-label small">OTP</label>
                            <div class="d-flex">
                                <asp:TextBox ID="txtotp" Enabled="false" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                <asp:Button ID="btnotpVerify" runat="server" Text="Verify" CssClass="btn btn-primary btn-sm ms-1" OnClick="btnotpVerify_Click" />

                            </div>
                        </div>
                        <div class="col-sm-3" runat="server" id="divgender" visible="false">
                            <label for="ddlGender" class="form-label small">Gender</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divuserdetail" visible="false">

                        <div class="col-sm-3">
                            <label for="txtDOB" class="form-label small">DOB<sup style="color: red;">*</sup></label>
                            <div class="input-group-row">
                                <asp:TextBox ID="txtDOB" runat="server" MaxLength="15" Width="98%" CssClass="form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtDOB.ClientID%>'),'anchor2x','dd/MM/yyyy');positionTestDiv(); return false;">
                                    <img alt="" src="../images/calendar.jpg" /></a>
                            </div>
                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; z-index: 9999;" ondeactivate='date1()'></div>

                        </div>
                        <div class="col-sm-3">
                            <label for="txtState" class="form-label small">State</label>
                            <asp:TextBox ID="txtState" runat="server" CssClass="form-control small" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label for="ddlDistrict" class="form-label small">District<sup style="color: red;">*</sup></label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="ddlMuchspmjay" class="form-label small">MUCHS Id Available</label>
                            <asp:DropDownList ID="ddlMuchspmjay" runat="server" AutoPostBack="true" CssClass="form-select small" OnSelectedIndexChanged="ddlMuchspmjay_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" runat="server" id="divMUCHS" visible="false">
                        <div class="col-sm-3" runat="server" id="divMuchid" visible="false">
                            <label for="txtMUCHSId" class="form-label small">MUCHS Id</label>
                            <asp:TextBox ID="txtMUCHSId" runat="server" CssClass="form-control small"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div id="divEnquiry" runat="server" class="card" style="display: block;" visible="false">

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
                            <label for="ddlNature" class="form-label small">Nature of Complaint<sup style="color: red;">*</sup></label>
                            <asp:DropDownList ID="ddlNature" runat="server" CssClass="form-select small">
                            </asp:DropDownList>

                        </div>
                        <div class="col-sm-3">
                            <label for="ddlHospital" class="form-label small">Hospital</label>
                            <asp:DropDownList ID="ddlHospital" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>

                    </div>

                    <div class="row">
                    </div>
                    <div class="row">
                        <div class="col-sm-6">
                            <label for="txtIssuedetails" class="form-label small">Complaint Discription <sup style="color: red">*</sup></label>
                            <asp:TextBox ID="txtIssuedetails" runat="server" TextMode="MultiLine" MaxLength="2000" Rows="3" CssClass="form-control-multi small"></asp:TextBox>

                        </div>
                    </div>
                    <div class="row" runat="server" visible="false">

                        <div class="col-sm-3">
                            <label for="ddlPriority" class="form-label small">Priority</label>
                            <asp:DropDownList ID="ddlPriority" runat="server" Enabled="false" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="ddlEscalated" class="form-label small">Escalated To</label>
                            <asp:DropDownList ID="ddlEscalated" runat="server" Enabled="false" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="ddlStatus" class="form-label small">Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-3">
                            <label for="lblActionTaken" class="form-label small">Action Taken</label>
                            <asp:Label ID="lblActionTaken" runat="server" ForeColor="Red" Text="*" CssClass="form-label small"></asp:Label>
                            <asp:TextBox ID="txtActionTaken" runat="server" Enabled="false" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>

                        </div>

                    </div>


                </div>
                <div id="divFiles" runat="server" class="card" style="display: block;" visible="false">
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

                <div id="divFeedback" class="card" runat="server" visible="false">

                    <div class="card-header" id="myHeader">
                        <a>Feedback</a>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label for="txtURN_Number" class="form-label small">UGN Number</label>
                            <div class="input-group d-flex align-items-center">
                                <asp:TextBox ID="txtURN_Number" MaxLength="30" runat="server" CssClass="form-control small me-2" placeholder="Enter UGN Number"></asp:TextBox>

                            </div>
                        </div>
                        <div class="col-sm-3">
                            <label for="txtFeedback_mob" class="form-label small">Mobile No</label>
                            <asp:TextBox ID="txtFeedback_mob" runat="server" MaxLength="10" CssClass="form-control small"
                                placeholder="9999999999" oninput="validateMobileNumber() "
                                onkeypress="return NumValidate_Mob(event);" />
                            <span id="lblMobileNumberError" class="text-danger" style="display: none;"></span>

                        </div>


                        <div class="col-sm-3">
                            <label for="txtfeedback_Name" class="form-label small">Name</label>
                            <asp:TextBox ID="txtfeedback_Name" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label for="ddlHospname" class="form-label small">Hospital Name</label>
                            <asp:DropDownList ID="ddlHospname" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-3">

                            <label for="ddlfeedbackDist" class="form-label small">District</label>
                            <asp:DropDownList ID="ddlfeedbackDist" runat="server" CssClass="form-select small">
                            </asp:DropDownList>

                        </div>
                        <div class="col-sm-3">
                            <label for="txtFeedback_Email" class="form-label small">Email</label>
                            <asp:TextBox ID="txtFeedback_Email" runat="server" MaxLength="30" CssClass="form-control small" placeholder="Enter your email"></asp:TextBox>

                        </div>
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
                        <div class="col-sm-3">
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
                            <label for="lblmucusServices" class="form-label small">How satisfied are you with the process of availing the MUHCS Grievance services?</label>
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
                            <asp:RadioButtonList ID="RadEligibility" runat="server" RepeatDirection="Horizontal" CssClass="form-check-radio small">
                                <asp:ListItem Value="1" Text="Yes" />
                                <asp:ListItem Value="2" Text="No" />
                                <asp:ListItem Value="3" Text="Somewhat" />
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
                            <label for="ddlmuchusfac" class="form-label small">How easy was it to acess the MUCHS Grievance services at the healthcare facility?</label>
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
                            <label for="txtWadh" class="form-label small">Please provide any additional comments or suggestions for improvements:</label>
                            <textarea id="txtWadh" runat="server" style="width: 100%; height: 65px;" class="form-control-multi"> </textarea>
                        </div>
                    </div>
                    <div style="text-align: center; padding-top: 10px;">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn_Grievance btn-primary btn-sm" OnClick="btnSubmit_Click1" />
                    </div>

                </div>

                <div class="container-fluid" style="display: block;">

                    <div runat="server" id="divsavedetails" class="row" style="overflow-y: hidden;" visible="false">
                        <div class="col-sm-12 text-center">
                            <asp:Button ID="BtnSave" runat="server" Text="Submit" OnClientClick="return FinalValidation();" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_Click" />
                            <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="btn btn-secondary btn-sm" OnClick="BtnClear_Click" />
                            <asp:HiddenField ID="hidRefno" runat="server" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12">
                            <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ForeColor="Red" Visible="false"></asp:Label>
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
            </form>

        </div>

    </div>

</body>
</html>
