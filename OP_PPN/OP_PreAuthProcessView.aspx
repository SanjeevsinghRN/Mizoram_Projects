<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="OP_PreAuthProcessView.aspx.cs" Inherits="OP_PPN_OP_PreAuthProcessView" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>remedinet.com: Online Health Insurance Network </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script language="javascript" type="text/javascript">
        function ShowCancelAuthPanel(e) {
            $find('MPE3').show();
            var pnlPopup = $get('<%= this.PanelCancelAuth.ClientID %>');
            var x = 300;
            var y = document.body.scrollTop + 800;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
            return false;
        }

        function ValidateCloseRem() {
            var IsValid = true;
            if (IsValid && document.getElementById('<%=DdlCancelType.ClientID %>').value == "0") {
                alert("Please Select Cancellation Type");
                document.getElementById('<%=DdlCancelType.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtCancelRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtCancelRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelRemarks.ClientID%>").value, "Cacellation Remarks");
            }
            var file1 = document.getElementById('<%=File1.ClientID%>').value;
            if (IsValid && (file1.length < 3)) {
                alert("Please Upload Cancellation File");
                IsValid = false;
            }



            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=File1.ClientID%>");
            var flag = true;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);
            for (i = 0; i < 1; i++) {
                if (IsValid && document.getElementById(control[i])) {
                    if (IsValid && document.getElementById(control[i]).value.length > 3) {
                        if (IsValid && document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            IsValid = false;
                            break;
                        }

                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            IsValid = false;
                        }
                    }
                }
            }
            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                IsValid = false;
            }
            if (!IsValid) {
                return false;
            }

        }


        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }
        function validateRemarks() {
            var IsValid = true;
            if (IsValid && document.getElementById('<%=LBLauthNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=LBLauthNo.ClientID%>").value, "Authorization No");
            }
            if (IsValid && document.getElementById('<%=TxtClaimno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtClaimno.ClientID%>").value, "Claim No");
            }
            if (IsValid && document.getElementById('<%=TxtFileNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFileNo.ClientID%>").value, "File No");
            }
            if (IsValid && document.getElementById('<%=txtappamount.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtappamount.ClientID%>").value, "Approved Amount");
            }
            if (IsValid && document.getElementById('<%=txtappinwords.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtappinwords.ClientID%>").value, "Approved Amount in words");
            }
            if (IsValid && document.getElementById('<%=TxtValidation.ClientID %>').value.length < 5) {
                alert("Please Enter Validation Remarks");
                document.getElementById('<%=TxtValidation.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtValidation.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtValidation.ClientID%>").value, "Validation Remarks");
            }
            if (IsValid && document.getElementById('<%=DdlCancellationType.ClientID %>') != null && document.getElementById('<%=lblreqtypeh.ClientID %>') != null && document.getElementById('<%=DdlCancellationType.ClientID %>').value == 0 && document.getElementById('<%=lblreqtypeh.ClientID %>').innerHTML == "CANCEL") {
                alert("Please Select  Cancellation Type");
                document.getElementById('<%=DdlCancellationType.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=hidPrevPre.ClientID %>').value == '0') {
                document.getElementById('<%=hidPrevPre.ClientID %>').value = 1;
                alert("Please Check for the \"Previous Claims\" link for previous related Claims");
                IsValid = false;
            }
            if (!IsValid) {
                return false;
            }
        }

        function ValidateAuthAmnt() {

            var IsValid = true;
            if (IsValid && document.getElementById('<%=LBLauthNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=LBLauthNo.ClientID%>").value, "Authorization No");
            }
            if (IsValid && document.getElementById('<%=TxtClaimno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtClaimno.ClientID%>").value, "Claim No");
            }
            if (IsValid && document.getElementById('<%=TxtFileNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFileNo.ClientID%>").value, "File No");
            }
            var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
            if (IsValid && status == "Select Status") {
                alert("Please Select Status");
                document.getElementById('<%=ddlstatus.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtAppRemarks.ClientID %>')) {
                if ((status == "1") || (status == "3") || (status == "14")) {
                    var remarks = document.getElementById('<%=txtAppRemarks.ClientID %>').value;
                    if (IsValid && remarks.length < 1) {
                        alert('Please enter remarks');
                        document.getElementById('<%=txtAppRemarks.ClientID %>').focus();
                        IsValid = false;
                    }
                    if (IsValid && document.getElementById('<%=txtAppRemarks.ClientID%>').value.length > 0) {
                        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAppRemarks.ClientID%>").value, "Approver Remarks");
                    }
                }
            }
            if (IsValid && document.getElementById('<%=txtappamount.ClientID %>')) {
                if ((status == "2") || (status == "4") || (status == "15")) {
                    var appamt = document.getElementById('<%=txtappamount.ClientID %>').value;
                    if (appamt.length < 1) {
                        alert('Please enter approved/enhanced amount');
                        document.getElementById('<%=txtappamount.ClientID %>').focus();
                        IsValid = false;
                    }
                    else {
                        if (parseInt(appamt) < 1) {
                            alert('Approved/Enhanced Amount should be greater than 0');
                            document.getElementById('<%=txtappamount.ClientID %>').focus();
                            IsValid = false;
                        }
                    }
                    var trtcost = document.getElementById('<%=lbltcost.ClientID%>').innerHTML;
                    if (IsValid && (parseInt(appamt) > parseInt(trtcost))) {
                        alert("Approved Amount Cannot Exceed The Requested Amount");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        IsValid = false;
                    }
                    var balamt = document.getElementById('<%=lblPkgBuffer.ClientID%>').innerHTML;
                    if (IsValid && (parseInt(appamt) > parseInt(balamt))) {
                        alert("Approved Amount cannot Exceed the Remaining Amount");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        IsValid = false;
                    }
        //if(document.getElementById('<%=TR_BalanceSumAssured.ClientID %>'))
        // {
        //    var rem_amount= document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
        //    if(parseInt(appamt,10)>parseInt(rem_amount,10))
        //    {
        //     alert("Approved Amount Cannot Exceed The Remaining Amount !!");
        //     document.getElementById('<%=txtappamount.ClientID%>').focus();
        //     return false;
        //    } 
        //    
        //    var Member_PolicyValid=document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
        //    if(Member_PolicyValid.search("No")>=0||Member_PolicyValid.search("Expired")>=0)
        //    {
        //     alert("You Cannot Approve This Case as Member is Invalid or Policy Expired !!");
        //     document.getElementById('<%=ddlstatus.ClientID%>').focus();
                    //     return false;
                    //    }
                    // }
                }
            }
            if (IsValid && document.getElementById('<%=hidPrevPre.ClientID %>').value == '0') {
                document.getElementById('<%=hidPrevPre.ClientID %>').value = 1;
                var msg = ""; //document.getElementById('<%=lblRemAmt.ClientID %>').innerHTML;
                msg = msg.concat("\n Please Check for the \"Previous Claims\" link for previous related Claims");
                alert(msg);
                IsValid = false;
            }
            if (!IsValid) {
                return false;
            }
            document.getElementById('<%=ImageButton1.ClientID%>').style.display = 'none';
            CounterStart = 15;
            enablebutton();
        }
        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
        function enablebutton() {
            CounterStart--;
            if (CounterStart <= 0) {
                document.getElementById('<%=ImageButton1.ClientID%>').style.display = '';
            }
            else { setTimeout('enablebutton()', 1000); }
        }

        function validate(thisObject) {
            //CalculateCopayAbsValue();
            var input = thisObject.value;
            if (input.length > 0) {
                convert(input);
            }
            else {
                document.getElementById('<%=txtappinwords.ClientID%>').value = "";
            }
        }

        function d1(x) {
            switch (x) {
                case '0': n = ""; break;
                case '1': n = " One "; break;
                case '2': n = " Two "; break;
                case '3': n = " Three "; break;
                case '4': n = " Four "; break;
                case '5': n = " Five "; break;
                case '6': n = " Six "; break;
                case '7': n = " Seven "; break;
                case '8': n = " Eight "; break;
                case '9': n = " Nine "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function d2(x) {
            switch (x) {
                case '0': n = ""; break;
                case '1': n = ""; break;
                case '2': n = " Twenty "; break;
                case '3': n = " Thirty "; break;
                case '4': n = " Forty "; break;
                case '5': n = " Fifty "; break;
                case '6': n = " Sixty "; break;
                case '7': n = " Seventy "; break;
                case '8': n = " Eighty "; break;
                case '9': n = " Ninety "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function d3(x) {
            switch (x) {
                case '0': n = " Ten "; break;
                case '1': n = " Eleven "; break;
                case '2': n = " Twelve "; break;
                case '3': n = " Thirteen "; break;
                case '4': n = " Fourteen "; break;
                case '5': n = " Fifteen "; break;
                case '6': n = " Sixteen "; break;
                case '7': n = " Seventeen "; break;
                case '8': n = " Eighteen "; break;
                case '9': n = " Nineteen "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function convert(input) {
            var inputlength = input.length;

            //alert(inputlength + ',' + input);
            var x = 0;
            var teen1 = "";
            var teen2 = "";
            var teen3 = "";

            var invalidNum = "";
            var a1 = "";
            var a2 = "";
            var a3 = "";
            var a4 = "";
            var a5 = "";
            digit = new Array(inputlength);

            for (i = 0; i < inputlength; i++) {

                digit[inputlength - i] = input.charAt(i)
            };

            store = new Array(9); // store output

            for (i = 0; i < inputlength; i++) {
                x = inputlength - i;
                switch (x) {
                    case x = 9: d1(digit[x]); store[x] = n; break;
                    case x = 8: if (digit[x] == "1") { teen3 = "yes" }
                    else { teen3 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 7: if (teen3 == "yes") { teen3 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                    case x = 6: d1(digit[x]); store[x] = n; break;
                    case x = 5: if (digit[x] == "1") { teen2 = "yes" }
                    else { teen2 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 4: if (teen2 == "yes") { teen2 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                    case x = 3: d1(digit[x]); store[x] = n; break;
                    case x = 2: if (digit[x] == "1") { teen1 = "yes" }
                    else { teen1 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 1: if (teen1 == "yes") { teen1 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                }

                if (store[x] == "Not a Number") { invalidNum = "yes" };

                switch (inputlength) {
                    case 1: store[2] = "";
                    case 2: store[3] = "";
                    case 3: store[4] = "";
                    case 4: store[5] = "";
                    case 5: store[6] = "";
                    case 6: store[7] = "";
                    case 7: store[8] = "";
                    case 8: store[9] = "";
                }

                if (store[9] != "") { a1 = " Hundred, " } else { a1 = "" };
                if ((store[9] != "") || (store[8] != "") || (store[7] != "")) { a2 = " Million, " } else { a2 = "" };
                if (store[6] != "") { a3 = " Hundred " } else { a3 = "" };
                if ((store[6] != "") || (store[5] != "") || (store[4] != "")) { a4 = " Thousand, " } else { a4 = "" };
                if (store[3] != "") { a5 = " Hundred " } else { a5 = "" };
            }

            if (invalidNum == "yes") { numName = "Invalid Input" }
            else {
                numName = store[9] + a1 + store[8] + store[7]
                    + a2 + store[6] + a3 + store[5] + store[4]
                    + a4 + store[3] + a5 + store[2] + store[1];
            }

            store[1] = ""; store[2] = ""; store[3] = "";
            store[4] = ""; store[5] = ""; store[6] = "";
            store[7] = ""; store[8] = ""; store[9] = "";
            if (numName == "") { numName = "Zero" };
            document.getElementById('<%=txtappinwords.ClientID%>').value = numName + " Only";
            return true;
        }

    </script>
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <div class="form-header" id="myHeader">
            <h6>&nbsp;</h6>
        </div>
        <div class="container-fluid">
            <div class="row">
                <div class="col-sm-12 text-end">
                    <asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims" Visible="false"></asp:HyperLink>
                    <a id="a_ViewClaims" runat="server" target="_blank" visible="false">Previous Claims</a>
                    <a id="a_mailBox" runat="server" target="_blank">
                        <img runat="server" alt="Mail Box" id="ImgMailBox" src="~/images/ReadMail.gif" style="vertical-align: middle; border: 0;" />MailBox</a>
                    <a id="a_RelClaims" runat="server" target="_blank" visible="false">Related Claims</a>
                    <asp:LinkButton ID="btnCaseWithHeld" runat="server" ForeColor="blue" Text="Case Withheld" Visible="false" OnClick="btnCaseWithHeld_Click"></asp:LinkButton>
                    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" Visible="False"></asp:LinkButton>
                    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" Visible="False"></asp:LinkButton>
                    <%--<div class="col-sm-3">
<asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims" Visible="false" ></asp:HyperLink>
&nbsp;&nbsp;<asp:LinkButton ID="btnCaseWithHeld"  runat="server" ForeColor="blue" Text="Case Withheld" Visible="false" Font-Underline="true"></asp:LinkButton>
</div>--%>
                </div>
            </div>
        </div>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div id="RefID" class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Ref ID:
                    <asp:Label ID="LBLRefId" runat="server" Text="RefId"></asp:Label>
                                <a class="header-link">
                                    <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="300px" Visible="false"></asp:HyperLink></a>
                                <asp:Label ID="LBLhistoryid" runat="server" Visible="false" Text="PreAuth History Id:"></asp:Label>
                                &nbsp;&nbsp<asp:Label ID="LblLockedBy" runat="server" ForeColor="red" /></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="HistoryGridView" CssClass="gridView" runat="server" RowStyle-HorizontalAlign="Center" AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                                    <Columns>
                                                        <asp:HyperLinkField DataTextField="HISTORYID" DataNavigateUrlFields="HISTORYID,REFNO,"
                                                            DataNavigateUrlFormatString="OP_PreAuthProcessView.aspx?refno={1}&amp;historyid={0}"
                                                            HeaderText="History Id" />
                                                        <asp:BoundField DataField="HOSPREQUEST" HeaderText="Hospital Request" />
                                                        <asp:BoundField DataField="TPARESPONSE" HeaderText="TPA Response" />
                                                        <asp:BoundField DataField="preauthstatus" HeaderText="Preauth Status" />
                                                        <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                                                        <asp:BoundField DataField="appamount" HeaderText="Approved Amt." />
                                                        <asp:BoundField DataField="approvedby" HeaderText="Processed By" />
                                                        <asp:TemplateField HeaderText="Approval Letter">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="LBApprovalLetter" runat="server" Text="View" OnClick="LBApprovalLetter_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="HistoryGridView" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Patient Information</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Patient Name</label>
                                        <asp:Label ID="lblpname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Age/Sex</label>
                                        <div class="input-group">
                                            <asp:Label ID="lblage" CssClass="form-label-value small" runat="server" Width="45%"></asp:Label>
                                            <font>/</font><asp:Label ID="lblsex" CssClass="form-label-value small" runat="server" Width="45%"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Date of Birth of the Member</label>
                                        <asp:Label ID="lblDateOfBirth" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Mobile No.</label>
                                        <asp:Label ID="lblmobile" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">TPA/Payer</label>
                                        <asp:Label ID="lbltpa" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD_EmpidVal">
                                        <label id="TD_EmpidLbl" runat="server" for="" class="form-label small">Payer Zone / Patient District</label>
                                        <asp:Label ID="lblPayerZone" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">URN No.</label>
                                        <asp:Label ID="Label1" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" NavigateUrl="" Target="_blank" Style="display: none"></asp:HyperLink>
                                    </div>
                                    <div class="col-sm-3" id="TD2" runat="server">
                                        <label id="TD1" runat="server" for="" class="form-label small">Ration Card No./Family Card No.</label>
                                        <asp:Label ID="Label2" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" OnClientClick="return ShowPopup();" Style="display: none"></asp:LinkButton>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Enrolled Type</label>
                                        <asp:HiddenField ID="hidEnrolmentType" runat="server" Value="0"></asp:HiddenField>
                                        <asp:Label ID="lblEnrolmentTypeDesc" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                        <asp:Label ID="LblAadharCardNo" CssClass="form-label-value small" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Aadhaar Seeding</label>
                                        <asp:Label ID="lblAadhaarSeeding" CssClass="form-label-value small" runat="server" />
                                        <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Family Head Name</label>
                                        <asp:Label ID="lblfamilyheadname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_CardFamily_type" runat="server" visible="true">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Card Type</asp:Label>
                                        <asp:Label ID="lblcardtype" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Family Type</asp:Label>
                                        <asp:Label ID="lblfamilytype" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Relationship with Family Head</label>
                                        <asp:Label ID="lblrelationwithfamhead" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Marital Status</label>
                                        <asp:Label ID="lblMaritalStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">If Patient Has Child</label>
                                        <asp:Label ID="lblChildYesNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Address</label>
                                        <asp:Label ID="lbladdr" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_Village" runat="server" visible="true">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Village</label>
                                        <asp:Label ID="LblVillage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">City/ Taluk</label>
                                        <asp:Label ID="LblCity" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">District</label>
                                        <asp:Label ID="LblDistrict" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">State</label>
                                        <asp:Label ID="lblState" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Country</label>
                                        <asp:Label ID="lblCountry" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Pincode</label>
                                        <asp:Label ID="LblPostalCode" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">E-Mail ID</label>
                                        <asp:Label ID="lblmail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Patient 0P No.</label>
                                        <asp:Label ID="lbl0PNo" CssClass="form-label-value small" runat="server" Text="IP Number"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Member Caste / Category</label>
                                        <asp:Label ID="lblMembcast" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Insurance Company</label>
                                        <asp:Label ID="LblInscompname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Card Issued Date</label>
                                        <asp:Label ID="lblCardIssueDate" CssClass="form-label-value small" runat="server" Text="IP Number"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Reporting Date to Diagnostic Center</label>
                                        <asp:Label ID="lblReportgDateHospital" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Tr_dcname" runat="server">
                                        <asp:Label CssClass="form-label small" runat="server"> Provider/Diagnostic Center</asp:Label>
                                        <asp:Label ID="Lblprovider" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Referrer Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referal Type</label>
                                        <asp:Label ID="lblReferalType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Date of Referal</label>
                                        <asp:Label ID="lblDateOfReferal" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referal ID</label>
                                        <asp:Label ID="lblReferalID" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Remarks</label>
                                        <asp:Label ID="lblReferalRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Hospital</label>
                                        <asp:Label ID="lblDCName" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Location</label>
                                        <asp:Label ID="lblDCLocation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Hospital Address</label>
                                        <asp:Label ID="lblDCAddress" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Contact No.</label>
                                        <asp:Label ID="lblDCContactNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Doctor</label>
                                        <asp:Label ID="lbldoctor" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Doctor's Registration Number</label>
                                        <asp:Label ID="lbldoctorRegno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Patient Medical Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Chief Complaints with Duration</label>
                                        <asp:Label ID="lblaail" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="lblICD1" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Past History of Present Ailment</label>
                                        <asp:Label ID="lbldurpail" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="lblICD2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_RelevantClinical" runat="server">
                                        <label for="" class="form-label small">Relevant Findings</label>
                                        <asp:Label ID="lblrcf" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="lblICD3" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row card-header">
                                    <div class="col-sm-9" style="margin-left: -12px;"><a>Diagnosis</a></div>
                                    <div class="col-sm-3"><a>ICD CODE</a></div>
                                </div>
                                <div class="row" id="TR1" runat="server">
                                    <div class="col-sm-3">Diagnosis</div>
                                    <div class="col-sm-6">
                                        <asp:Label ID="lblprodiag" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblICD4" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Diagnostic Service Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Admission date</label>
                                        <asp:Label ID="lbladate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Request Type</label>
                                        <asp:Label ID="lblreqtypeh" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treating Doctor (Dr.)</label>
                                        <asp:Label ID="lbltreatingdoc" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treating Doctor Registration No.</label>
                                        <asp:Label ID="lbltreatdcoregno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label class="form-label small" runat="server">Diagnostic Procedure Code & Package</asp:Label><br />
                                        <asp:Label ID="lblPackageRate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treatment Cost</label>
                                        <asp:Label ID="lbltcost" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treatment Cost (In Words)</label>
                                        <asp:Label ID="lblcinwords" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Provider Remarks</label>
                                        <asp:Label ID="lblremarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="td_CancellationType" visible="false" runat="server">
                                        Cancellation Type
                    <asp:Label ID="LblCancellationType" runat="server" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="td_CancellationRemarks" visible="false" runat="server">
                                        Cancellation Remarks
                    <asp:Label ID="LblCancellationRemarks" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="td_lblcanelhead" visible="false" runat="server">
                                        Upload Cancellation File
                    <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-sm-3" id="a_intMessages" runat="server">
                                        <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif"
                                            style="vertical-align: middle; border: 0;" />
                                        <asp:LinkButton ID="lblinternalMsg" runat="server" OnClick="a_intMessages_Click">Internal Messages</asp:LinkButton>
                                    </div>
                                    <div class="col-sm-3" id="TR_Download" runat="server" visible="false">
                                        <asp:Button ID="LbDownloadAll" Text="Download Consolidated File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="btn btn-primary btn-sm" Visible="false"></asp:Button>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="gridView"
                                            Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                            <Columns>
                                                <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Reports/Files">
                                                    <HeaderStyle Width="40%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="remarks" HeaderText="Remarks" HeaderStyle-Width="45%" />
                                                <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                            </Columns>
                                            <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                        </asp:GridView>
                                        <br />
                                    </div>
                                </div>
                                <div class="contentbold" align="center">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="MessageLBL" runat="server" ForeColor="Red"></asp:Label>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                                <asp:AsyncPostBackTrigger ControlID="btnCaseWithHeld" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnClaimRem" />
                                                <asp:AsyncPostBackTrigger ControlID="btnReRequest" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Processing Time Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Submission Time</label>
                                        <asp:Label ID="lblsubmittime" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Process Time</label>
                                        <asp:Label ID="lblauthtime" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">First Submission Time</label>
                                        <asp:Label ID="lblFirstSubmitTime" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:CheckBox ID="chkFirstSubmitTime" runat="server" Text="Verified" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblDraftSubmitTimeHead" runat="server" Text="Draft Submission Time" Visible="false"></asp:Label>
                                        <asp:Label ID="lblDraftSubmitTime" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Payer/TPA Approved Details</a></div>
                                </div>
                                <div class="row" runat="server" id="TR_Auth">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Authorization No.</label>
                                        <asp:TextBox ID="LBLauthNo" CssClass="form-control small" runat="server" MaxLength="30"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3" id="tdpackagerate" runat="server">
                                        <label for="" class="form-label small">Package Rate.</label>
                                        <asp:UpdatePanel ID="UpdatePanel11" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:LinkButton ID="View_PackageRate" runat="server" CssClass="btn-link small" OnClick="View_PackageRate_Click">View Package Rate</asp:LinkButton>
                                                <asp:Label ID="LblHospcode" runat="server" Visible="False"></asp:Label>
                                                <a href="http://www.aiims.edu/aiims/hosp-serv/hosp-rates/revised-rates-main.htm" id="a_aiims" runat="server" target="_blank" visible="false">AIIMS Rates </a>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Claim No.</label>
                                        <asp:TextBox ID="TxtClaimno" CssClass="form-control small" runat="server" MaxLength="50" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">File No.</label>
                                        <asp:TextBox ID="TxtFileNo" CssClass="form-control small" runat="server" Width="98%" MaxLength="50" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="TR_BalanceSumAssured1" visible="false">
                                    <div runat="server" id="TR_BalanceSumAssured" visible="false">
                                        <label for="" class="form-label small">Valid Member & Policy</label>
                                        <asp:Label ID="LblMember_PolicyValid" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Remaining Sum Assured</label>
                                        <asp:Label ID="lblRemAmt" runat="server" CssClass="form-label-value small" Style="display: none"></asp:Label><input type="hidden" id="TxtHidRemAmt" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Open PreAuth</label>
                                        <asp:Label ID="LblPreAuth" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Open Claims</label>
                                        <asp:Label ID="LblClaim" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div runat="server" id="TR72" class="row">
                                    <div class="col-sm-3" runat="server" id="TR_PackageBuffer">
                                        <label for="" class="form-label small">Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label><asp:Label ID="lblCHBuffer" runat="server"></asp:Label></label>
                                        <asp:Label ID="lblIsPkgBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="lblIsCmoBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="lblIsCHBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Policy Sum Assured / Max Buffer</label>
                                        <asp:Label ID="lblPolicySum" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <input type="hidden" id="Hidden3" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Total Claimed Amount / Requested Amount</label>
                                        <asp:Label ID="lblTotalClaimed" CssClass="form-label-value small" runat="server"></asp:Label><asp:HiddenField ID="hidTotalClaimed" runat="server" />
                                        <asp:HiddenField ID="hidPackageRateBuffer" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Remaining Sum Assured</label>
                                        <asp:Label ID="lblPkgBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" runat="server" id="TR_AppAmt0">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Approved Amount</label>
                                        <asp:TextBox ID="txtappamount" CssClass="form-control small" onkeyup="return validate(this)" runat="server" MaxLength="10" AutoCompleteType="none" autocomplete="False"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-6">
                                        <label for="" class="form-label small">Approved Amount in words</label>
                                        <input id="txtappinwords" class="form-control small" runat="server" type="text" maxlength="200" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Status<sup>*</sup></label>
                                        <asp:DropDownList ID="ddlstatus" CssClass="form-control small" runat="server"></asp:DropDownList><asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label>
                                    </div>
                                                                        <div class="col-sm-3" id="TR_Validator" runat="server" visible="false">
                                        <label for="" class="form-label small">Validation Severity</label>
                                        <asp:RadioButtonList ID="RadSeverity" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                            <asp:ListItem>HIGH</asp:ListItem>
                                            <asp:ListItem Selected="True">MEDIUM</asp:ListItem>
                                            <asp:ListItem>LOW</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Cancellation Type<sup>*</sup></label>
                                        <asp:DropDownList ID="DdlCancellationType" CssClass="form-select small" runat="server" Enabled="false">
                                        </asp:DropDownList>
                                    </div>                                    
                                </div>

                                <div id="TR_ProcessInfo1" runat="server" visible="false" class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Approved Amount</label>
                                        <asp:Label CssClass="blueContentBold" ID="lblapproovedamt" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Amount In Words</label>
                                        <asp:Label CssClass="blueContentBold" ID="lblamtinwords" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div id="TR_AppRemarks" runat="server" class="col-sm-6">
                                        <label for="" class="form-label small">Remarks</label>
                                        <textarea id="txtAppRemarks" class="form-control small" runat="server" rows="2"></textarea>
                                    </div>
                                    <div class="col-sm-6" id="TR_CGHS_ECHS" runat="server" visible="true">
                                        <label for="" class="form-label small">Validation Remarks <sup>*</sup></label>
                                        <asp:TextBox ID="TxtValidation" CssClass="form-control small" runat="server" TextMode="MultiLine" Rows="2" MaxLength="1000" ReadOnly="true"></asp:TextBox>
                                        <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:Label ID="LblApproverTime" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        <asp:Label ID="LblAdmitTime" runat="server" CssClass="bluecontentbold"></asp:Label>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:HiddenField ID="hidPrevPre" runat="server" />
                                        <asp:Button ID="BtnClaimRem" runat="server" Text="Validate" Width="110px" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnClaimRem_Click" OnClientClick="return validateRemarks();" />
                                        <asp:Button ID="ImageButton1" runat="server" Text="Process PreAuth" CssClass="btn btn-primary btn-sm" Width="130px" OnClick="ImageButton1_Click" OnClientClick="return ValidateAuthAmnt();" />
                                        <asp:Button ID="btnReRequest" runat="server" Text="Re-Request/Enhance" CssClass="btn btn-primary btn-sm" OnClick="btnReRequest_Click1" />
                                        <asp:Button ID="BtnCancel" runat="server" Text="Cancel PreAuth" OnClientClick="return ShowCancelAuthPanel();" CssClass="btn btn-primary btn-sm" />
                                        <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnUnlock_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="container-fluid">
                <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width: 300px" CssClass="modalPopup">
                    <div class="headerContent1">
                        Policy Card Data 
                    </div>
                    <br />
                    <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                    <asp:GridView ID="GridCardData" runat="server" Width="95%" CssClass="content" OnRowDataBound="GridCardData_RowDataBound"
                        AutoGenerateColumns="False">
                        <HeaderStyle CssClass="gridheader" />
                        <AlternatingRowStyle BackColor="GhostWhite" />
                        <RowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank" />
                        </Columns>
                    </asp:GridView>
                    <br />
                    <input type="hidden" id="HidTarget" runat="server" />
                    <div style="text-align: center;">
                        <asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="formbutton" />
                    </div>
                </asp:Panel>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                    TargetControlID="HidTarget" BehaviorID="MPE1"
                    PopupControlID="PanelCardData" CancelControlID="BtnClose" X="300" Y="300" PopupDragHandleControlID="PanelCardData" />
                <input type="hidden" id="hidenrolled" runat="server" />
                <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                    <div class="headerContent1">
                        Enrolment Type
                    </div>
                    <br />
                    <span class="form-label small">Enrolment Type is not available. Do you want to save?</span>
                    <div style="text-align: center;">
                        <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
                        &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click" />
                        <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" Style="display: none" />
                    </div>
                </asp:Panel>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                    TargetControlID="hidenrolled" BehaviorID="MPE5" RepositionMode="None"
                    PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />
                <asp:Panel ID="PanelCancelAuth" runat="server" Style="display: none; width: 700px;" CssClass="modalPopup">
                    <div class="headerContent1">
                        Cancel Preauth
                    </div>
                    <br />
                    <span class="form-label small">Cancellation Type</span><sup>*</sup>
                    <asp:DropDownList ID="DdlCancelType" runat="server" AutoPostBack="false"></asp:DropDownList>
                    <br />
                    <span class="form-label small">Remarks</span><sup>*</sup>
                    <asp:TextBox ID="TxtCancelRemarks" runat="server" MaxLength="1000" Width="90%"></asp:TextBox>
                    <br />
                    <span class="form-label small">Upload Cancellation File(only PDF and JPG)</span><sup>*</sup>
                    <asp:FileUpload ID="File1" runat="server" />
                    <br />
                    <input type="hidden" id="Hidden2" runat="server" />
                    <div style="text-align: center;">
                        <asp:Button Text="Cancel Preauth" runat="server" ID="BtnCancelPreauth1" CssClass="formbutton" OnClientClick="return ValidateCloseRem();" OnClick="BtnCancelPreauth_Click" />
                        &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="formbutton" />
                    </div>
                </asp:Panel>
                <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                    TargetControlID="Hidden2" BehaviorID="MPE3" RepositionMode="None"
                    PopupControlID="PanelCancelAuth" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelCancelAuth" />
            </div>
            <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
        </div>
    </body>
</asp:Content>

