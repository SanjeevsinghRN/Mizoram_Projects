<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimHistory.aspx.cs" Inherits="CGHS_ClaimHistory" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="ClaimHistory.aspx.cs"
    Inherits="CGHS_ClaimHistory" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Insurance Claims Submission </title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.7" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
    <script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js">
    </script>

    <script type="text/javascript" language="javascript">

        function DonotKeyPress(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            return false;
        }

        function DonotKeyDown(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;

            if (keyCode == 8 || keyCode == 46)
                return false;
        }

        function showEnrolmentPopup() {
            $find('MPsave_AadhaarSeeding').hide();
            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;

            if (etype == "0" || etype == "6") {
                $find('MPE5').show();
                return false;
            }
            return true;
        }

        function Confirmation(btn_name) {
            var retvalue = true;
            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            var aaSeeding = document.getElementById('<%=hidAadhaarSeeding.ClientID %>').value;

            if (btn_name == "confirm") {
                retvalue = validateApproverDetails();
                if (retvalue == false) {
                    return false;
                }
            }

            if (btn_name == "confirm" && (aaSeeding == "N")) {
                $find('MPsave_AadhaarSeeding').show();
                return false;
            }

            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPE5').show();
                return false;
            }

            return true;
        }
    </script>
    <script type="text/javascript" language="javascript">
        var refno;
        name = 'refno';
        name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
        var regexS = "[\\?&]" + name + "=([^&#]*)";
        var regex = new RegExp(regexS);
        var results = regex.exec(window.location.href);
        if (results == null)
            refno = "";
        else
            refno = results[1];

        function loadValidationRule() {
            dhtmlwindow.open("googlebox", "iframe", "../LabSync/ClaimsValidationScoreCard.aspx?type=C&refno=" + refno + "", "Preauth/Claims Assessment ScoreCard", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            return false;
        }

        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }

        function ShowFieldVisit() {
            $find('MPE2').show();
            var pnlPopup = $get('<%= this.PanelFieldVisit.ClientID %>');
            var x = 300;
            var y = document.body.scrollHeight - 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
            return false;
        }

        function ShowM_and_M() {
            $find('MPE3').show();
            var pnlPopup = $get('<%= this.PanelM_and_M.ClientID %>');
            var x = 300;
            var y = document.body.scrollHeight - 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=txtM_and_M_Remarks.ClientID %>').focus();
            return false;
        }

        function validate(thisObject) {
            var inputAppAmount = thisObject.value;
            if (inputAppAmount.length > 0) {
                var additionalAmount = 0;
                if (document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML.length > 0) {
                    var percentage = document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML;
                    additionalAmount = parseInt(parseInt(inputAppAmount, 10) * (parseInt(percentage, 10) / 100), 10);
                    document.getElementById('<%=lblAdditionalAmount.ClientID %>').value = additionalAmount;
                }
                document.getElementById('<%=TxtAmount.ClientID%>').value = parseInt(inputAppAmount, 10) + parseInt(additionalAmount, 10);
                var input = document.getElementById('<%=TxtAmount.ClientID%>').value;

                if (input.length > 0) {
                    document.getElementById('<%=TxtAmtWords.ClientID%>').value = convert1(input) + " Rupees Only";
                    document.getElementById('<%=HidTxtAmtWords.ClientID%>').value = convert1(input) + " Rupees Only";
                    var apvr_amount = parseInt(document.getElementById('<%=txtappamount.ClientID %>').innerHTML, 10);
                    document.getElementById('<%=LabeLblCHCMODiffAmount.ClientID %>').innerHTML = parseInt(input, 10) - apvr_amount;
                }
                else {
                    document.getElementById('<%=TxtAmount.ClientID%>').value = "";
                    document.getElementById('<%=lblAdditionalAmount.ClientID %>').value = "";

                    document.getElementById('<%=TxtAmtWords.ClientID%>').value = "";
                    document.getElementById('<%=HidTxtAmtWords.ClientID%>').value = "";
                    document.getElementById('<%=LabeLblCHCMODiffAmount.ClientID %>').innerHTML = "";
                }
            }
        }

        function validateAmt(thisObject) {
            var inputAppAmount = thisObject.value;
            if (inputAppAmount.length > 0) {
                var additionalAmount = 0;
                if (document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML.length > 0) {
                    var percentage = document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML;
                    additionalAmount = parseInt(parseInt(inputAppAmount, 10) * (parseInt(percentage, 10) / 100), 10);
                    document.getElementById('<%=lblAdditionalAmount.ClientID %>').value = additionalAmount;
                }
                document.getElementById('<%=TxtAmount.ClientID%>').value = parseInt(inputAppAmount, 10) + parseInt(additionalAmount, 10);
                var input = document.getElementById('<%=TxtAmount.ClientID%>').value;

                if (input > 0) {
                    document.getElementById('<%=TxtAmtWords.ClientID%>').value = convert1(input) + " Rupees Only";
                    document.getElementById('<%=HidTxtAmtWords.ClientID%>').value = convert1(input) + " Rupees Only";
                    var apvr_amount = parseInt(document.getElementById('<%=txtappamount.ClientID %>').innerHTML, 10);
                    document.getElementById('<%=LabeLblCHCMODiffAmount.ClientID %>').innerHTML = parseInt(input, 10) - apvr_amount;
                    if (parseInt(input, 10) != apvr_amount) {
                        alert("There is a difference between Approver Amount and Claims Head Amount. Kindly Check the Approved Amount.");
                    }
                }
                else {
                    document.getElementById('<%=TxtAmtWords.ClientID%>').value = "";
                    document.getElementById('<%=HidTxtAmtWords.ClientID%>').value = "";
                    document.getElementById('<%=LabeLblCHCMODiffAmount.ClientID %>').innerHTML = "";
                }
            }
        }

        function validateApproverDetails() {
            var status = document.getElementById('<%=DdlStatus.ClientID %>').value;
            if (status == "Select Status") {
                alert("Please Select Status");
                document.getElementById('<%=DdlStatus.ClientID %>').focus();
                return false;
            }
            if (status == "1" && document.getElementById('<%=TxtRemarks.ClientID %>').value.length < 5 || status == "3" && document.getElementById('<%=TxtRemarks.ClientID %>').value.length < 5) {
                alert("Please enter the remarks minimum 5 characters");
                document.getElementById('<%=TxtRemarks.ClientID %>').focus();
                return false;
            }

            var percentage = 0;
            if (document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML.length > 0) {
                percentage = document.getElementById('<%=lblAdditionalPercentage.ClientID%>').innerHTML;
            }
            if (status == "2") {
                var appamt_ch = document.getElementById('<%=TxtAmount_CH.ClientID %>').value;
                if (appamt_ch.length < 1) {
                    alert('Please enter Approved Amount.');
                    document.getElementById('<%=TxtAmount_CH.ClientID %>').focus();
                    return false;
                }
                var appamt = document.getElementById('<%=TxtAmount.ClientID %>').value;
                if (appamt.length < 1) {
                    alert('Please enter Approved Amount.');
                    document.getElementById('<%=TxtAmount.ClientID %>').focus();
                    return false;
                }
       // else {
        //     if (parseInt(appamt, 10) < 1) {
        //      alert('Approved Amount should be greater than 0.');
        //      document.getElementById('<%=TxtAmount.ClientID %>').focus();
                //      return false;
                //  }
                //}

                var billamt = document.getElementById('<%=TextBox163.ClientID %>').innerHTML;
                if (billamt.length > 0) {
                    var billamt_new = 0;
                    if (parseInt(percentage, 10) > 0) {
                        billamt_new = parseInt(billamt, 10) + (parseInt(billamt, 10) * (parseInt(percentage, 10) / 100));
                    }
                    else {
                        billamt_new = billamt;
                    }

                    if (parseInt(appamt, 10) > parseInt(billamt_new, 10)) {
                        alert("Approved Amount Cannot Exceed The Total Bill Amount");
                        document.getElementById('<%=TxtAmount.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=TR_BalanceSumAssured.ClientID %>')) {
                var rem_amount = document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
                if (parseInt(appamt, 10) > parseInt(rem_amount, 10)) {
                    alert("Approved Amount Cannot Exceed The Remaining Amount.");
                    document.getElementById('<%=TxtAmount.ClientID%>').focus();
                    return false;
                }

                if (document.getElementById('<%=LblMember_PolicyValid.ClientID%>')) {
                    var Member_PolicyValid = document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
                    if (Member_PolicyValid.search("No") >= 0 || Member_PolicyValid.search("Expired") >= 0) {
                        alert("You Cannot Approve This Case as Member is Invalid or Policy Expired.");
                        document.getElementById('<%=DdlStatus.ClientID%>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=lnkCommteAppFile.ClientID %>')) {
                var preauthamt_new = 0;
                if (parseInt(percentage, 10) > 0) {
                    preauthamt_new = parseInt(preauthamt, 10) + (parseInt(preauthamt, 10) * (parseInt(percentage, 10) / 100));
                }
                else {
                    preauthamt_new = preauthamt;
                }

                //Added by Nithya on 3/6/2021 - covid package yes
                var isStay = false;
        <%--var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")--%>
                var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")
                for (i = 0; i < pkgNoofStayControl.length; i++) {
                    if (document.getElementById(pkgNoofStayControl[i]).value.toLowerCase() == "yes") {
                        isStay = true;
                        break;
                    }
                }

                if (preauthamt_new.length > 0 && document.getElementById('<%=lnkCommteAppFile.ClientID %>').innerHTML.length == 0) {
                    if (parseInt(appamt, 10) > parseInt(preauthamt_new, 10) && isStay == false) {
                        alert("Approved Amount Cannot Exceed The Preauth Amount");
                        document.getElementById('<%=TxtAmount.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=TxtAmount.ClientID %>').value.length > 0) {
                if (!isNumeric(document.getElementById('<%=TxtAmount.ClientID %>').value, "Approved Amount")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtRemarks.ClientID %>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById('<%=TxtRemarks.ClientID %>').value, "Claims Head Remarks")) {
                    return false;
                }
            }

            document.getElementById('<%=BtnPayerSubmit.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnPayerSubmit.ClientID%>').style.display=''", 10000);
        }


        function ValidateFieldDoc() {
            if (document.getElementById('<%=DdlFieldDoc.ClientID %>').value == "Select Field Doctor") {
                alert("Please Select Assigned Doctor");
                document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtFieldRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtFieldRemarks.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=TxtFieldRemarks.ClientID %>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById('<%=TxtFieldRemarks.ClientID %>').value, "Remarks")) {
                    return false;
                }
            }

            document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility='visible';", 20000);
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
    <body ondragstart="return false" class="card-body" draggable="false" oncontextmenu="return false">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Online Claims Information</h6>
        </div>
        <div class="row">
            <div class="col-sm-12 text-end">
                <a id="a_ppnhome" href="" runat="server" class="btn btn-primary btn-sm">Home</a>&nbsp; &nbsp;
                                    <asp:HyperLink ID="HyperLinkRefId" Target="_blank" runat="server" Text=" PreAuth Information " class="btn btn-primary btn-sm"></asp:HyperLink>&nbsp; 
                                    <a id="a_ViewClaims" runat="server" target="_blank" class="btn btn-primary btn-sm" visible="false">Previous Claims</a>&nbsp;
                                    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" ForeColor="blue" class="card-header" Visible="False"></asp:LinkButton>&nbsp;
                                    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" ForeColor="blue" class="card-header" Visible="False"></asp:LinkButton>
            </div>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Ref ID:<asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink>&nbsp;&nbsp;
                                        <asp:Label ID="LBLHistoryId" runat="server"></asp:Label>&nbsp; &nbsp; 
                                        <asp:Label ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>&nbsp;&nbsp;
                                        <asp:Label ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>&nbsp; &nbsp; 
                                        <asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label>&nbsp;&nbsp;
                                        <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" class="card-header" ForeColor="blue" Text="Case Withheld" Visible="false" Font-Underline="true"></asp:LinkButton>
                        </a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView ID="HistoryGridView" runat="server" CssClass="gridview" RowStyle-HorizontalAlign="Center" OnRowDataBound="HistoryGridView_RowDataBound"
                                        AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
                                                DataNavigateUrlFormatString="ClaimHistory.aspx?refno={1}&amp;historyid={0}"
                                                HeaderText="History Id" />
                                            <asp:BoundField DataField="HOSPCLAIMREQ" HeaderText="Hospital Request" />
                                            <asp:BoundField DataField="CLAIMRESPSTATUS" HeaderText="Payer Response" />
                                            <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
                                            <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submission Time" />
                                            <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
                                            <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Approved Amount" />
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lblRemarks" runat="server" Text="View" OnClick="lblRemarks_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row card-header"><a>Patient Information</a></div>

                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Name</label>
                                    <asp:Label ID="TextBox1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LblTPAIdH" runat="server" CssClass="form-label small">URN Number</asp:Label>
                                    <asp:Label ID="TextBox2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" NavigateUrl="" Target="_blank"></asp:HyperLink>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LblcardHolder1" runat="server" CssClass="form-label small"></asp:Label>
                                    <asp:Label ID="TextBox3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblcardno" runat="server" CssClass="form-label small">Family Card No./ Policy No.</asp:Label>
                                    <asp:Label ID="TextBox4" CssClass="form-label-value small" runat="server"></asp:Label>
                                    <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" OnClientClick="return ShowPopup();"></asp:LinkButton>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Enrolled Type</label>
                                    <asp:Label ID="lblEnrolmentTypeDesc" CssClass="form-label-value small" runat="server" />
                                    <asp:HiddenField ID="hidEnrolmentType" runat="server" />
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
                                    <label for="" class="form-label small">Payer Zone</label>
                                    <asp:Label ID="LblPayerZone" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Sex</label>
                                        <asp:Label ID="lblsex" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Date of Birth of the Member</label>
                                        <asp:Label ID="lblDateOfBirth" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Age</label>
                                        <asp:Label ID="lblage" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:HiddenField ID="hidTotalClaimAmount" runat="server" Value="0"></asp:HiddenField>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Address</label>
                                        <asp:Label ID="lbladdr" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_Village" runat="server">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Village</label>
                                        <asp:Label ID="LblVillage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">District</label>
                                        <asp:Label ID="LblDistrict" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">City/ Taluk</label>
                                        <asp:Label ID="LblCity" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Pincode</label>
                                        <asp:Label ID="LblPostalCode" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Mobile No.</label>
                                        <asp:Label ID="lblmobile" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient IP No.</label>
                                    <asp:Label ID="TextBox5" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Hospital</label>
                                    <asp:Label ID="LblHospital" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblemployer" runat="server" CssClass="form-label small">Employer/Corporate</asp:Label>
                                    <asp:Label ID="TextBox7" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblcardholder" CssClass="form-label small" runat="server">Employee/ Primary Insured/ Main Member Name</asp:Label>
                                    <asp:Label ID="lblempname" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_employee" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label ID="Lblempid" runat="server">Employee Id</asp:Label>
                                    <asp:Label ID="TextBox8" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_PolicyProduct" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label ID="lblcardtype" runat="server">Policy Product/ Card Type</asp:Label>
                                    <asp:Label ID="lblpoltype" runat="server"> </asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">PreAuth Authorization No.</label>
                                    <asp:Label ID="Label9" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LblPayerDispensary" runat="server"></asp:Label>
                                    <asp:Label ID="Lblcghsdisp1" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Pre-Auth Status</label>
                                    <asp:Label ID="lblpreauth" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Pre-Auth Amount</label>
                                    <asp:Label ID="lblpreauthamt" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Admission Date and Time</label>
                                    <asp:Label ID="lbladmittime" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">First Occurence Date</label>
                                    <asp:Label ID="FODateTB" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Discharge Date and Time</label>
                                    <asp:Label ID="Label1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Status</label>
                                    <asp:Label ID="TextBox9" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">FollowUp Date</label>
                                    <asp:Label ID="lblFollowupDate" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Treatment Type</label>
                                    <asp:Label ID="lblTreatmentType" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Surgery Date and Time</label>
                                    <asp:Label ID="lblSurgeryDate" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Treating Doctor 1(Dr.)</label>
                                    <asp:Label ID="lbldoctor1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctors Specialization 1</label>
                                    <asp:Label ID="lblDocDesign1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor Registration No. 1</label>
                                    <asp:Label ID="lblregistrationno1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor&#39;s Phone No. 1</label>
                                    <asp:Label ID="lbldphone1" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Treating Doctor 2(Dr.)</label>
                                    <asp:Label ID="lbldoctor2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctors Specialization 2</label>
                                    <asp:Label ID="lblDocDesign2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor Registration No. 2</label>
                                    <asp:Label ID="lblregistrationno2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor&#39;s Phone No. 2</label>
                                    <asp:Label ID="lbldphone2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Treating Doctor 3(Dr.)</label>
                                    <asp:Label ID="lbldoctor3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctors Specialization 3</label>
                                    <asp:Label ID="lblDocDesign3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor Registration No. 3</label>
                                    <asp:Label ID="lblregistrationno3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor&#39;s Phone No. 3</label>
                                    <asp:Label ID="lbldphone3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Principal Diagnosis</label>
                                    <asp:Label ID="TextBox10" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Diff1" runat="server">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Differential Diagnosis</label>
                                    <asp:Label ID="TextBox11" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Final Diagnosis</label>
                                    <asp:Label ID="TextBox12" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Procedure Code</label>
                                    <asp:Label ID="TextBox13" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Paid Amount</label>
                                    <asp:Label ID="TextBox14" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Procedure description</label>
                                    <asp:Label ID="TextBox15" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Implants Used</label>
                                    <asp:Label ID="lblImplantsUsed" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="tr_Implants" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label ID="lblImplantsOption_hdr" runat="server" Text="Implants Option" Visible="false"></asp:Label>
                                    <asp:Label ID="lblImplantsOption" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblNoOfStendUsed_hdr" runat="server" Text="No of Stend Used" Visible="false"></asp:Label>
                                    <asp:Label ID="lblNoOfStendUsed" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div id="tr_ImplantsDetails" runat="server" class="row">
                                <div class="col-sm-12">
                                    <table class="gridview">
                                        <thead>
                                            <tr id="tr_implants_hdr" runat="server">
                                                <th>Implants Type</th>
                                                <th>Name/Brand Name/Model</th>
                                                <th>Bar Code Number</th>
                                                <th>Expiry Date</th>
                                                <th>Upload Bar Code Image or Sticker (pdf/jpeg)</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr id="tr_implants1" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="lblImplantsType" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsName" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsBarCodeNo" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsExpiryDate" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:LinkButton ID="lnkUploadFileImplants" CssClass="form-label-value small" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants"></asp:LinkButton></td>
                                            </tr>
                                            <tr id="tr_implants2" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="lblImplantsType2" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsName2" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsBarCodeNo2" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsExpiryDate2" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:LinkButton ID="lnkUploadFileImplants2" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants2"></asp:LinkButton></td>
                                            </tr>
                                            <tr id="tr_implants3" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="lblImplantsType3" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsName3" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsBarCodeNo3" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsExpiryDate3" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:LinkButton ID="lnkUploadFileImplants3" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants3"></asp:LinkButton></td>
                                            </tr>
                                            <tr id="tr_implants4" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="lblImplantsType4" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsName4" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsBarCodeNo4" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsExpiryDate4" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:LinkButton ID="lnkUploadFileImplants4" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants4"></asp:LinkButton></td>
                                            </tr>
                                            <tr id="tr_implants5" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="lblImplantsType5" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsName5" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsBarCodeNo5" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblImplantsExpiryDate5" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:LinkButton ID="lnkUploadFileImplants5" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants5"></asp:LinkButton></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12 card-header"><a>NK-48</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Beneficiary is treated under NK-48</label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Ref NO</label>
                                    <asp:Label ID="NK48RefNo" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_CommteAppFile" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Upload Commite Approved File</label>
                                    <asp:LinkButton ID="lnkCommteAppFile" runat="server" CssClass="btn-link small" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                                    <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <a id="a_intMessages" runat="server" target="_blank" class="btn-link small">
                                        <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif" style="vertical-align: middle; border: 0;" />Internal Messages</a>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:HiddenField ID="preauthFile1" runat="server" />
                                    <asp:HiddenField ID="preauthFile2" runat="server" />
                                    <asp:Button ID="LbDownloadAll" Text="Download Consolidated Claims File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="btn btn-primary btn-sm"></asp:Button>
                                    <asp:GridView ID="GridViewShowUploadedFiles5" runat="server" AutoGenerateColumns="False" CssClass="gridview" OnSelectedIndexChanged="GridViewShowUploadedFiles5_SelectedIndexChanged" Width="100%">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Discharge Summary Reports">
                                                <HeaderStyle Width="38%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="50%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True">
                                                <HeaderStyle Width="12%" />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                                        OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged"
                                        Width="100%">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Claim Reports">
                                                <HeaderStyle Width="38%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="50%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True">
                                                <HeaderStyle Width="12%" />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:GridView ID="GridViewShowUploadedFiles2" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                                        Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles2_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Investigation Reports">
                                                <HeaderStyle Width="38%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="50%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True">
                                                <HeaderStyle Width="12%" />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:GridView ID="GridViewShowUploadedFiles3" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                                        Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles3_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Billing Information">
                                                <HeaderStyle Width="38%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="50%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True">
                                                <HeaderStyle Width="12%" />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:GridView ID="GridViewShowUploadedFiles4" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                                        Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles4_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="More Information Files">
                                                <HeaderStyle Width="38%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="50%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True">
                                                <HeaderStyle Width="12%" />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="gridview" Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged">
                                        <Columns>
                                            <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Vedios Files">
                                                <HeaderStyle Width="40%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="45%" />
                                            </asp:BoundField>
                                            <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_fieldDoc2" visible="false">
                            </div>
                            <div class="row" runat="server" id="TR_fieldDoc3" visible="false">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Assigned Doctor</label>
                                    <asp:Label ID="LblAssignedDoc" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Remarks</label>
                                    <asp:Label ID="LblAssignDocRem" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Assigned By</label>
                                    <asp:Label ID="LblAssignedBy" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Assign Time</label>
                                    <asp:Label ID="LblAssignedOn" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_fieldDoc" visible="false">
                            </div>
                            <div class="row" runat="server" id="TR_fieldDoc1" visible="false">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Field Doctor Report</label>
                                    <asp:LinkButton ID="LBFieldReport" runat="server" OnClick="LBFieldReport_Click"></asp:LinkButton>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Field Doctor Remarks</label>
                                    <asp:Label ID="LblFieldRem" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Doctor Name</label>
                                    <asp:Label ID="LblFieldDoctor" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Report Time</label>
                                    <asp:Label ID="LblReoprtTime" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="Detailedserv" runat="server">
                                <div class="col-sm-12 card-header"><a>Detailed Services & Billing Break Up</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <table class="gridview">
                                        <thead>
                                            <tr id="Servicemain" runat="server">
                                                <th>Service Description</th>
                                                <th>Details</th>
                                                <th>Bill Amount<sup style="color: red;">*</sup></th>
                                                <th>Is Part of Package<sup style="color: red;">*</sup></th>
                                                <th>Package Confirmation<sup style="color: red;">*</sup></th>
                                                <th>Amount Payable<sup style="color: red;">*</sup></th>
                                                <th>Amount Not Payable</th>
                                                <th>Payer Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr id="header1" runat="server">
                                                <td colspan="8" class="card-header">Hospital / Nursing Home Charges
                                                </td>
                                            </tr>
                                            <tr class="" id="TR1" runat="server">
                                                <td class="form-label small">Room Rent<sup style="color: red;">*</sup></td>
                                                <td>
                                                    <asp:Label ID="TextBox16" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox17" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList1" CssClass="" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList72" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox166" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox167" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox168" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr id="TR2" runat="server">
                                                <td class="form-label small">Nursing Charges<sup style="color: red;">*</sup></td>
                                                <td>
                                                    <asp:Label ID="TextBox18" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox19" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList2" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList73" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox169" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox170" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox171" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR3" runat="server">
                                                <td class="form-label small">ICU Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox20" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox21" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList3" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList74" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox172" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox173" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox174" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr id="TR4" runat="server">
                                                <td class="form-label small">ICU Nursing Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox22" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox23" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList4" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList75" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox175" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox176" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox177" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR5" runat="server">
                                                <td class="form-label small">Labour Room Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox24" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox25" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList5" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList76" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox178" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox179" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox180" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr id="TR6" runat="server">
                                                <td class="form-label small">Post operative Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox26" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox27" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList6" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList77" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox181" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox182" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox183" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TRow1" runat="server">
                                                <td class="form-label small"></td>
                                                <td></td>
                                                <td class="form-label small">
                                                    <asp:Label ID="Label2" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox384" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td class="form-label small">
                                                    <asp:Label ID="LblNonPay1" CssClass="form-label-value small" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header2" runat="server">
                                                <td colspan="8" class="form-header2">Consultant Charges</td>
                                            </tr>
                                            <tr id="TR7" runat="server">
                                                <td class="form-label small">Specialist<sup style="color: red;">*</sup></td>
                                                <td>
                                                    <asp:Label ID="TextBox28" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox29" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList7" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList78" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox184" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox185" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox186" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR8" runat="server">
                                                <td class="form-label small">Visit Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox30" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox31" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList8" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList79" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox187" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox188" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox189" CssClass="form-label-value small" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR9" runat="server">
                                                <td class="form-label small">DMO Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox32" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox33" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList9" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList80" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox190" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox191" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox192" CssClass="form-label-value small" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR10" runat="server">
                                                <td class="form-label small">Medical Attendance</td>
                                                <td>
                                                    <asp:Label ID="TextBox34" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox35" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList10" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList81" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox193" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox194" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox195" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR11" runat="server">
                                                <td class="form-label small">Duty Doctors</td>
                                                <td>
                                                    <asp:Label ID="TextBox36" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox37" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList11" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList82" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox196" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox197" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox198" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR12" runat="server">
                                                <td class="form-label small">Surgeon Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox38" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox39" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList12" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList83" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox199" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox200" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox201" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR13" runat="server">
                                                <td class="form-label small">Asistant Surgeon</td>
                                                <td>
                                                    <asp:Label ID="TextBox40" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox41" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList13" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList84" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox202" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox203" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox204" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR14" runat="server">
                                                <td class="form-label small">Anaesthaetist Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox42" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox43" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList14" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList85" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox205" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox206" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox207" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR15" runat="server">
                                                <td class="form-label small">Other Consultation Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox44" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox45" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList15" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList86" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox208" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox209" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox210" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TRow2" runat="server">
                                                <td></td>
                                                <td></td>
                                                <td class="form-label small">
                                                    <asp:Label ID="Label3" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox385" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay2" runat="server" Width="97%" ForeColor="red" CssClass="form-label small"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header3" runat="server">
                                                <td colspan="8" class="form-header2">Investigation / Lab Charges
                                                </td>
                                            </tr>

                                            <tr id="TR16" runat="server">
                                                <td class="form-label small">X-Ray</td>
                                                <td>
                                                    <asp:Label ID="TextBox46" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox47" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList16" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList87" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox211" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox212" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox213" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR17" runat="server">
                                                <td class="form-label small">ECG</td>
                                                <td>
                                                    <asp:Label ID="TextBox48" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox49" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList17" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList88" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox214" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox215" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox216" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR18" runat="server">
                                                <td class="form-label small">USG</td>
                                                <td>
                                                    <asp:Label ID="TextBox50" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox51" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList18" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList89" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox217" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox218" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox219" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR19" runat="server">
                                                <td class="form-label small">MRI/CT/PET</td>
                                                <td>
                                                    <asp:Label ID="TextBox52" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox53" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList19" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList90" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox220" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox221" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox222" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR20" runat="server">
                                                <td class="form-label small">HPE</td>
                                                <td>
                                                    <asp:Label ID="TextBox54" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox55" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList20" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList91" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox223" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox224" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox225" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR21" runat="server">
                                                <td class="form-label small">LAB</td>
                                                <td>
                                                    <asp:Label ID="TextBox56" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox57" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList21" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList92" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox226" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox227" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox228" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR22" runat="server">
                                                <td class="form-label small">Biochemistry</td>
                                                <td>
                                                    <asp:Label ID="TextBox58" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox59" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList22" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList93" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox229" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox230" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox231" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR23" runat="server">
                                                <td class="form-label small">Haematology</td>
                                                <td>
                                                    <asp:Label ID="TextBox60" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox61" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList23" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList94" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox232" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox233" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox234" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR24" runat="server">
                                                <td class="form-label small">Microbiology</td>
                                                <td>
                                                    <asp:Label ID="TextBox62" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox63" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList24" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList95" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox235" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox236" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox237" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR25" runat="server">
                                                <td class="form-label small">Other Diagnostic Materials</td>
                                                <td>
                                                    <asp:Label ID="TextBox64" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox65" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList25" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList96" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox238" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox239" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox240" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TRow3" runat="server" class="form-label small">
                                                <td></td>
                                                <td></td>
                                                <td class="form-label small">
                                                    <asp:Label ID="Label4" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox386" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay3" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header4" runat="server">
                                                <td colspan="8" class="form-header2">Pharmary / Medicine Charges
                                                </td>
                                            </tr>
                                            <tr class="" id="TR26" runat="server">
                                                <td class="form-label small">Blood Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox66" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox67" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList26" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList97" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox241" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox242" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox243" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR27" runat="server">
                                                <td class="form-label small">Medicines/Drugs<sup style="color: red;">*</sup></td>
                                                <td>
                                                    <asp:Label ID="TextBox68" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox69" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList27" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList98" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox244" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox245" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox246" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR28" runat="server">
                                                <td class="form-label small">OT Consumables</td>
                                                <td>
                                                    <asp:Label ID="TextBox70" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox71" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList28" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList99" runat="server">
 
 
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox247" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox248" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox249" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR29" runat="server">
                                                <td class="form-label small">Consumables</td>
                                                <td>
                                                    <asp:Label ID="TextBox72" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox73" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList29" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList100" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox250" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox251" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox252" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR30" runat="server">
                                                <td class="form-label small">Implants</td>
                                                <td>
                                                    <asp:Label ID="TextBox74" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox75" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList30" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList101" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox253" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox254" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox255" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR31" runat="server">
                                                <td class="form-label small">Miscellaneous Pharmacy Bills</td>
                                                <td>
                                                    <asp:Label ID="TextBox76" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox77" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList31" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList102" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox256" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox257" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox258" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR32" runat="server">
                                                <td class="form-label small">Artificial Limbs</td>
                                                <td>
                                                    <asp:Label ID="TextBox78" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox79" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList32" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList103" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox259" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox260" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox261" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR33" runat="server">
                                                <td class="form-label small">External Durable Appliances</td>
                                                <td>
                                                    <asp:Label ID="TextBox80" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox81" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList33" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList104" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox262" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox263" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox264" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR34" runat="server">
                                                <td class="form-label small">IV Fluids</td>
                                                <td>
                                                    <asp:Label ID="TextBox82" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox83" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList34" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList105" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox265" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox266" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox267" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TRow4" runat="server" class="form-label small">
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="Label5" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox387" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay4" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header5" runat="server">
                                                <td colspan="8" class="form-header2">Surgery Charges
                                                </td>
                                            </tr>
                                            <tr class="" id="TR35" runat="server">
                                                <td class="form-label small">Operation Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox84" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox85" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList35" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList106" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox268" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox269" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox270" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR36" runat="server">
                                                <td class="form-label small">Instrument Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox86" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox87" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList36" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList107" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox271" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox272" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox273" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR37" runat="server">
                                                <td class="form-label small">Surgery Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox88" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox89" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList37" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList108" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox274" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox275" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox276" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR38" runat="server">
                                                <td class="form-label small">OT Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox90" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox91" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList38" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList109" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox277" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox278" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox279" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR39" runat="server">
                                                <td class="form-label small">Other Surgical Items</td>
                                                <td>
                                                    <asp:Label ID="TextBox92" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox93" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList39" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList110" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox280" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox281" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox282" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TRow5" runat="server" class="form-label small">
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="Label6" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox388" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay5" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header6" runat="server">
                                                <td colspan="8" class="form-header2">Miscellaneous Charges
                                                </td>
                                            </tr>
                                            <tr class="" id="TR40" runat="server">
                                                <td class="form-label small">Dialysis Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox94" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox95" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList40" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList111" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox283" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox284" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox285" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR41" runat="server">
                                                <td class="form-label small">Chemotherapy</td>
                                                <td>
                                                    <asp:Label ID="TextBox96" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox97" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList41" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList112" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox286" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox287" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox288" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR42" runat="server">
                                                <td class="form-label small">Radiotherapy</td>
                                                <td>
                                                    <asp:Label ID="TextBox98" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox99" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList42" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList113" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox289" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox290" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox291" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR43" runat="server">
                                                <td class="form-label small">Admission</td>
                                                <td>
                                                    <asp:Label ID="TextBox100" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox101" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList43" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList114" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox292" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox293" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox294" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR44" runat="server">
                                                <td class="form-label small">Administration</td>
                                                <td>
                                                    <asp:Label ID="TextBox102" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox103" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList44" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList115" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox295" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox296" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox297" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR45" runat="server">
                                                <td class="form-label small">Registration</td>
                                                <td>
                                                    <asp:Label ID="TextBox104" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox105" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList45" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList116" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox298" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox299" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox300" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR46" runat="server">
                                                <td class="form-label small">Service Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox106" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox107" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList46" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList117" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox301" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox302" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox303" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR47" runat="server">
                                                <td class="form-label small">Telephone Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox108" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox109" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList47" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList118" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox304" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox305" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox306" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR48" runat="server">
                                                <td class="form-label small">Diet Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox110" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox111" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList48" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList119" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox307" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox308" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox309" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR49" runat="server">
                                                <td class="form-label small">Ambulance Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox112" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox113" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList49" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList120" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox310" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox311" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox312" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR50" runat="server">
                                                <td class="form-label small">Procedure Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox114" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox115" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList50" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList121" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox313" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox314" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox315" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR51" runat="server">
                                                <td class="form-label small">MLC Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox116" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox117" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList51" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList122" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox316" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox317" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox318" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR52" runat="server">
                                                <td class="form-label small">Phototherapy</td>
                                                <td>
                                                    <asp:Label ID="TextBox118" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox119" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList52" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList123" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox319" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox320" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox321" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR53" runat="server">
                                                <td class="form-label small">Physiotherapy</td>
                                                <td>
                                                    <asp:Label ID="TextBox120" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox121" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList53" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList124" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox322" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox323" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox324" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR54" runat="server">
                                                <td class="form-label small">Dressing</td>
                                                <td>
                                                    <asp:Label ID="TextBox122" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox123" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList54" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList125" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox325" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox326" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox327" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR55" runat="server">
                                                <td class="form-label small">Nebulization</td>
                                                <td>
                                                    <asp:Label ID="TextBox124" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox125" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList55" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList126" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox328" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox329" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox330" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR56" runat="server">
                                                <td class="form-label small">Oxygen Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox126" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox127" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList56" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList127" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox331" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox332" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox333" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR57" runat="server">
                                                <td class="form-label small">Monitor Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox128" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox129" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList57" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList128" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox334" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox335" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox336" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR58" runat="server">
                                                <td class="form-label small">Ventilator Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox130" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox131" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList58" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList129" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox337" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox338" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox339" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR59" runat="server">
                                                <td class="form-label small">Miscellaneous Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox132" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox133" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList59" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList130" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox340" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox341" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox342" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR60" runat="server">
                                                <td class="form-label small">Establishment Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox134" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox135" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList60" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList131" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox343" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox344" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox345" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR61" runat="server">
                                                <td class="form-label small">Other Miscellaneous Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox136" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox137" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList61" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList132" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox346" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox347" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox348" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR62" runat="server">
                                                <td class="form-label small">Documentation Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox138" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox139" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList62" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList133" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox349" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox350" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox351" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR63" runat="server">
                                                <td class="form-label small">TPA Charges</td>
                                                <td>
                                                    <asp:Label ID="TextBox140" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox141" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList63" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList134" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox352" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox353" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox354" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR64" runat="server">
                                                <td class="form-label small">Surcharges</td>
                                                <td>
                                                    <asp:Label ID="TextBox142" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox143" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList64" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList135" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox355" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox356" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox357" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR65" runat="server">
                                                <td class="form-label small">Luxury Tax</td>
                                                <td>
                                                    <asp:Label ID="TextBox144" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox145" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList65" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList136" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox358" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox359" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox360" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR66" runat="server">
                                                <td class="form-label small">Other Taxes Levied By Hospital</td>
                                                <td>
                                                    <asp:Label ID="TextBox146" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox147" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList66" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList137" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox361" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox362" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox363" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TRow6" runat="server" class="form-label small">
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="Label7" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox389" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay6" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                            <tr id="header7" runat="server">
                                                <td colspan="8" class="form-header2">Additional Charges, If any, 
                                                </td>
                                            </tr>
                                            <tr class="" id="TR67" runat="server">
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox158" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox148" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox149" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList67" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList138" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox364" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox365" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox366" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TR68" runat="server">
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox159" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox150" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox151" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList68" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList139" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox367" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox368" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox369" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR69" runat="server">
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox160" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox152" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox153" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList69" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList140" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox370" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox371" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox372" runat="server"></asp:Label>
                                                </td>
                                            </tr>

                                            <tr id="TR70" runat="server">
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox161" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox154" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox155" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList70" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList141" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox373" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox374" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox375" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr class="" id="TR71" runat="server">
                                                <td class="form-label small">
                                                    <asp:Label ID="TextBox162" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox156" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox157" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList71" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="RadioButtonList142" runat="server">
                                                    </asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox376" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox377" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="TextBox378" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="TRow7" runat="server" class="form-label small">
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="Label8" runat="server"></asp:Label></td>
                                                <td></td>
                                                <td></td>
                                                <td>
                                                    <asp:Label ID="TextBox390" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="LblNonPay7" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
                                                <td></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Total Bill Amount</label>
                                    <asp:Label ID="TextBox163" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Package Code : Description : Rate</label>
                                    <asp:Label ID="TextBox165" runat="server"></asp:Label>
                                    <asp:Label ID="TextBox164" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <table class="gridview">
                                        <thead>
                                            <tr>
                                                <th>Treatment/Procedure Code & Package</th>
                                                <th>Package Cost</th>
                                                <th>No of days</th>
                                                <th>Package Sub Total</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="TxtPackage" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate" /></td>
                                                <td>
                                                    <asp:Label ID="txtPackage_Count" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblPackage_SubTotal" CssClass="form-label-value small" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package2" runat="server" visible="false" class="">
                                                <td>
                                                    <asp:Label ID="TxtPackage1" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage1_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate1" /></td>
                                                <td>
                                                    <asp:Label ID="txtPackage1_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage1_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package3" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage2" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage2_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate2" /></td>
                                                <td>
                                                    <asp:Label ID="txtPackage2_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage2_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package4" runat="server" visible="false" class="">
                                                <td>
                                                    <asp:Label ID="TxtPackage3" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage3_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate3" /></td>
                                                <td>
                                                    <asp:Label ID="txtPackage3_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage3_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package5" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage4" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage4_NoofStay" />
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate4" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage4_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage4_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package6" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage5" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage5_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate5" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage5_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage5_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package7" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage6" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage6_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate6" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage6_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage6_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package8" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage7" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage7_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate7" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage7_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage7_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package9" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage8" CssClass="form-label-value small" runat="server" Style="width: 98%"></asp:Label><input type="hidden" runat="server" id="hidPackage8_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate8" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage8_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage8_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package10" runat="server" visible="false">
                                                <td>
                                                    <asp:Label ID="TxtPackage9" CssClass="form-label-value small" runat="server" Style="width: 99%"></asp:Label><input type="hidden" runat="server" id="hidPackage9_NoofStay" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrate9" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="txtPackage9_Count" CssClass="form-label-value small" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage9_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td colspan="2">Total Claims Package Cost</td>
                                                <td>
                                                    <asp:Label ID="txttcost" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Highend Drug</label>
                                    <asp:Label ID="lblHighendDrug" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Investigation</label>
                                    <asp:Label ID="lblInvestigation" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Discharge Type</label>
                                    <asp:Label ID="LblDischargeType" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Provider Remarks</label>
                                    <asp:Label ID="PrRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_PackageApprove" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <table class="gridview">
                                        <thead>
                                            <tr>
                                                <th style="width: 80%;">Treatment/Procedure Code & Package - Approver</th>
                                                <th>Package Cost</th>
                                                <th>No of days</th>
                                                <th>Package Sub Total</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="TxtPackageAP" CssClass="form-label-value small" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage_NoofStayAP" /></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="TxtSelrateAP" /></td>
                                                <td>
                                                    <asp:Label ID="txtPackage_CountAP" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label runat="server" CssClass="form-label-value small" ID="lblPackage_SubTotalAP" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package1AP" runat="server" visible="false" class="">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage1AP" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage1_NoofStayAP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate1AP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage1_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage1_SubTotalAP" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package2AP" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage2AP" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage2_NoofStayAP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate2AP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage2_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage2_SubTotalAP" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package3AP" runat="server" visible="false" class="">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage3AP" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage3_NoofStayAP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate3AP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage3_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage3_SubTotalAP" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="" id="TR_Package4AP" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage4AP" runat="server"></asp:Label><input type="hidden" runat="server" id="hidPackage4_NoofStayAP" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate4AP" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage4_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage4_SubTotalAP" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="">
                                                <td class="form-label small">Highend Drug Amount</td>
                                                <td>
                                                    <asp:Label ID="lblAppHighenddrugApprovalAmt" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                                <td class="form-label small">Investigation Amount
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblAppInvestigationApprovalAmt" CssClass="form-label-value small" runat="server"></asp:Label>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="form-label small">Total Claim Package Amount</td>
                                                <td>
                                                    <asp:Label ID="lblAppTotalClaimPackage" CssClass="form-label-value small" runat="server"></asp:Label></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12 card-header"><a>Payer/TPA Approved CAP Details</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Room Charges/Day CAP</label>
                                    <asp:Label ID="txtrrent" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">ICU Charges/Day CAP</label>
                                    <asp:Label ID="LblICUCap" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Medicine Charges CAP</label>
                                    <asp:Label ID="LblmedicineCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Investigation Charges CAP</label>
                                    <asp:Label ID="LblInvestigationCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Surgeon Charges CAP</label>
                                    <asp:Label ID="LblsurgeonCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Assistant Surgeon Charges CAP</label>
                                    <asp:Label ID="LblAsstSurgeonCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Anesthesia Charges CAP</label>
                                    <asp:Label ID="LblAnesthesiaCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">OT Charges CAP</label>
                                    <asp:Label ID="LblOTCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Consultation Charges CAP</label>
                                    <asp:Label ID="txtdfee" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Other Charges CAP</label>
                                    <asp:Label ID="txtothercaps" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">OT Package  CAP</label>
                                    <asp:Label ID="lblOTPackageCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Stay_OT" runat="server">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Duration of Stay(Days) CAP</label>
                                    <asp:Label ID="lblDurationCAP" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12 card-header"><a>Payer/TPA/CGHS/ECHS Approved Details</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Claim No.</label>
                                    <asp:Label ID="LBLauthNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Lblcopaymentifany" runat="server" Visible="false">CO-PAYMENT, IF ANY</asp:Label>
                                    <asp:Label ID="TextBox383" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_copayment1" runat="server">
                            </div>
                            <div class="row" id="TR_copayment2" runat="server">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Co-Payment</label>
                                    <asp:Label ID="LblCopayment" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Co-Payment Type</label>
                                    <asp:Label ID="lblCopayType" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Co-Payment % / Absolute</label>
                                    <div class="input-group-row">
                                    <asp:Label ID="lblCopayPercent" CssClass="form-label-value small" runat="server"></asp:Label>
                                    /
                    <asp:Label ID="LblAbsValue" runat="server"></asp:Label>
                                        </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Co-Payment Remarks</label>
                                    <asp:Label ID="lblCoPayRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_BalanceSumAssured" visible="false">
                            </div>
                            <div class="row" runat="server" id="TR_BalanceSumAssured1" visible="false">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Valid Member & Policy</label>
                                    <asp:Label ID="LblMember_PolicyValid" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Remaining Sum Assured+Claim Approved Amt.</label>
                                    <asp:Label ID="lblRemAmt" runat="server" CssClass="form-label-value small"></asp:Label>
                                    <input type="hidden" id="TxtHidRemAmt" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Open PreAuth</label>
                                    <asp:Label ID="LblPreAuthCount" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Open Claims</label>
                                    <asp:Label ID="LblClaim" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_PackageBuffer">
                            </div>
                            <div class="row" runat="server" id="TR72">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label>
                                    <div class="input-group-row">
                                        <asp:Label ID="lblCHBuffer" runat="server"></asp:Label></label>
                                    <asp:Label ID="lblIsPkgBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                    <asp:Label ID="lblIsCmoBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                    <asp:Label ID="lblIsCHBuffer" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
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
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">TOTAL CLAIMED AMOUNT </label>
                                    <asp:Label ID="TextBox379" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">AMOUNT PAYABLE</label>
                                    <asp:Label ID="TextBox380" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Package Code : Description : Rate</label>
                                    <asp:Label ID="TextBox381" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">TOTAL PACKAGE RATE APPLICABLE</label>
                                    <asp:Label ID="TextBox382" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="lblCmmtAprAmtHosp" CssClass="form-label-value small" runat="server" Text="Committee Approved Amount" Visible="false"></asp:Label>
                                    <asp:Label ID="lblCmmtAprAmtHospvalue" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Approved Amount (INR)</label>
                                    <asp:Label ID="txtappamount" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Approved Amount ( in words )</label>
                                    <asp:Label ID="txtappinwords" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Confirm the Discharge Summary</label>
                                    <asp:CheckBox ID="chkDischargeConfirm" CssClass="form-label-value small" Text="Confirm" runat="server" Enabled="False" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">First Submission Time</label>
                                    <asp:Label ID="lblFirstSubmitTime" CssClass="form-label-value small" runat="server"></asp:Label><br />
                                    <asp:CheckBox ID="chkFirstSubmitTime_APVR" CssClass="form-label-value small" runat="server" Text="Verified By Approver" />
                                    <asp:CheckBox ID="chkFirstSubmitTime_CMO" CssClass="form-label-value small" runat="server" Text="Verified By CMO" /><br />
                                    <asp:CheckBox ID="chkFirstSubmitTime_CH" CssClass="form-label-value small" runat="server" Text="Verified BY Claims Head" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Status<sup style="color: red;">*</sup></label>
                                    <asp:Label ID="LblStatus" CssClass="form-label-value small" runat="server" Visible="False"></asp:Label>
                                    <br />
                                    <asp:Label ID="llblappname" CssClass="form-label small" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Remarks</label>
                                    <asp:Label ID="txtaremarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6" id="TR_CGHS_ECHS" runat="server" visible="false">
                                    <label for="" class="form-label small">Claims Validation Remarks <a id="aValidation" href="#" runat="server" target="_blank" visible="false">Extended Audit Form</a></label>
                                    <asp:Label ID="TxtValidation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    <asp:Label ID="LblValidatorTime" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_CMO" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td colspan="4" class="card-header"><a>Payer CMO Details</a></td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount</label>
                                                <asp:Label ID="TxtCMOAmt" runat="server"></asp:Label>
                                            </td>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount (In Words)</label>
                                                <asp:Label ID="TxtCMOWords" runat="server"></asp:Label></td>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">CMO Status<sup style="color: red;">*</sup></label>
                                                <asp:Label ID="lblstatuscmo" runat="server" CssClass="bluecontentbold"></asp:Label>
                                            </td>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">CMO Difference Amount</label>
                                                <asp:Label ID="LBLCMODifference" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">CMO Remarks</label>
                                                <asp:Label ID="TxtCMORem" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <div class="row" id="TR_ClaimsHead" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td colspan="4" class="card-header"><a>Payer Claims Head Details</a></td>
                                        </tr>
                                        <tr style="vertical-align:top;">
                                            <td class="form-label small">
                                                <asp:Label ID="lblCmmtAprAmnt" runat="server" Text="Committee Approved Amount"></asp:Label>
                                                <asp:Label ID="lblCmmtAprAmntvalue" runat="server"></asp:Label>
                                            </td>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount</label>
                                                <asp:Label ID="TxtClaimHeadAmt" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount (In Words)</label>
                                                <asp:Label ID="TxtClaimHeadWords" runat="server" CssClass="form-label-value small"></asp:Label></td>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">Claims Head Status<sup style="color: red;">*</sup></label>
                                                <asp:Label ID="LBLClaimHeadStatus" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">Claims Head Difference Amount</label>
                                                <asp:Label ID="LblCHDifference" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                            <td class="form-label small">
                                                <label for="" class="form-label small">Claims Head Remarks</label>
                                                <asp:Label ID="TxtClaimHeadRem" runat="server"  CssClass="form-label-value small"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <div class="row" id="TR_CMO_HEAD" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td colspan="4" class="card-header">
                                                <a>
                                                    <asp:Label runat="server" ID="LblcmoheadH"></asp:Label></a>
                                            </td>
                                        </tr>

                                        <tr runat="server" id="TR73" class="blueContentbold">
                                            <td class="form-label small">
                                                <asp:Label ID="lblApprvedCommiteeAmnt" runat="server" Text="Committee Approved Amount"></asp:Label>
                                                <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox CssClass="form-control small" ID="txtApprvedCommiteeAmnt" runat="server" Text="0" MaxLength="20"></asp:TextBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                        <asp:AsyncPostBackTrigger ControlID="BtnPayerSubmit" />

                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount</label>
                                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox CssClass="form-control small" ID="TxtAmount_CH" runat="server" MaxLength="12" onkeyup="return validate(this);" onblur="return validateAmt(this);"></asp:TextBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                        <asp:AsyncPostBackTrigger ControlID="BtnPayerSubmit" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td class="form-label small" style="width: 25%">
                                                <asp:Label runat="server" ID="lblAdditionalPercentageHead" CssClass="bluecontentbold" Text=""></asp:Label>
                                                <asp:Label runat="server" ID="lblAdditionalPercentage" CssClass="bluecontentbold" Text=""></asp:Label>
                                                <asp:HiddenField runat="server" ID="lblHospOwnerType" Value=""></asp:HiddenField>
                                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox CssClass="form-control small" runat="server" ID="lblAdditionalAmount" Visible="false"></asp:TextBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                        <asp:AsyncPostBackTrigger ControlID="BtnPayerSubmit" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Final Approved Amount</label>
                                                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox CssClass="form-control small" ID="TxtAmount" runat="server" MaxLength="12"></asp:TextBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                        <asp:AsyncPostBackTrigger ControlID="BtnPayerSubmit" />

                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td class="form-label small" style="width: 25%">
                                                <label for="" class="form-label small">Approved Amount (In Words)</label>
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <input type="text" class="form-control small" id="TxtAmtWords" runat="server" maxlength="200" style="width: 100%" disabled="disabled" />
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                                <input type="hidden" id="HidTxtAmtWords" runat="server" />
                                            </td>
                                            <td class="form-label small">
                                                <asp:Label runat="server" ID="LblCMOHeadStaus" CssClass="form-label small">
                                                <sup style="color:red;">*</sup></asp:Label>
                                                <asp:DropDownList ID="DdlStatus" runat="server" CssClass="form-select small" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="form-label small">
                                                <asp:Label ID="LabeLblCHCMODiffAmount_H" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:Label ID="LabeLblCHCMODiffAmount" runat="server" CssClass="form-label-value small"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr class="">
                                            <td class="form-label small" colspan="4">
                                                <asp:Label runat="server" ID="LblCMOHeadRemarks" CssClass="form-label small"></asp:Label>
                                                <asp:UpdatePanel ID="updPR" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox CssClass="form-control small" ID="TxtRemarks" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="2" Width="98%"></asp:TextBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlStatus" />
                                                        <asp:AsyncPostBackTrigger ControlID="BtnPayerSubmit" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnSubmit" runat="server" CssClass="btn btn-primary btn-sm" Text="Re-Submit" Visible="false" OnClick="BtnSubmit_click" Width="120px"></asp:Button>
                                    <asp:Button ID="BtnPayerSubmit" runat="server" CssClass="btn btn-primary btn-sm" Text="Submit" Visible="false" Width="120px" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click"></asp:Button>
                                    <asp:Button ID="BtnFieldVisit" Visible="false" runat="server" Text="Field Doctor Visit" CssClass="btn btn-primary btn-sm" OnClientClick="return ShowFieldVisit();" />
                                    <asp:Button ID="btnM_and_M" runat="server" Text="Move To M&M" CssClass="btn btn-primary btn-sm" OnClientClick="return ShowM_and_M();" Visible="false" />
                                    <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnUnlock_Click" />
                                    <a href="#" id="a_scorecard" runat="server" onclick="return loadValidationRule();" visible="false">Auto Adjudication Assessment ScoreCard</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width: 300px" CssClass="card">
                <div class="form-header1">
                    Policy Card Data 
                </div>
                <br />
                <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                <asp:GridView ID="GridCardData" runat="server" Width="100%" CssClass="gridview"
                    AutoGenerateColumns="False">
                    <Columns>
                        <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank" />
                    </Columns>
                    <HeaderStyle CssClass="form-label-smallgrid small" />
                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                </asp:GridView>
                <br />
                <input type="hidden" id="HidTarget" runat="server" />
                <div style="text-align: center;">
                    <asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="btn btn-primary btn-sm" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="HidTarget" BehaviorID="MPE1"
                PopupControlID="PanelCardData" CancelControlID="BtnClose" X="300" Y="300" PopupDragHandleControlID="PanelCardData" />



            <asp:Panel ID="PanelFieldVisit" runat="server" Style="display: none; width: 700px;" CssClass="card">



                <div class="form-header1">
                    Field Doctor Visit
                </div>

                <br />
                <table class="content" style="width: 100%">
                    <tr>
                        <td class="form-label small" style="width: 22%">Assigned Field Doctor<sup style="color: red;">*</sup><br />
                            <asp:DropDownList ID="DdlFieldDoc" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td class="form-label small">Remarks<sup style="color: red;">*</sup><br />
                            <asp:TextBox CssClass="form-control small" ID="TxtFieldRemarks" runat="server" MaxLength="1000" Width="100%"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <br />
                <input type="hidden" id="Hidden1" runat="server" />
                <div style="text-align: center;">
                    <asp:Button Text="Submit" runat="server" ID="BtnSubmitVisit" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFieldDoc()" OnClick="BtnSubmitVisit_Click" />
                    &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="btn btn-primary btn-sm" />
                </div>
                <br />
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden1" BehaviorID="MPE2" RepositionMode="None"
                PopupControlID="PanelFieldVisit" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelFieldVisit" />

            <asp:Panel ID="PanelM_and_M" runat="server" Style="display: none; width: 700px;" CssClass="card">
                <div class="card-header">
                    <a>M & M Details</a>
                </div>
                <br />
                <table class="card-body" style="width: 100%">
                    <tr>
                        <td class="form-label small">Remarks<sup style="color: red;">*</sup><br />
                            <asp:TextBox CssClass="form-control small" ID="txtM_and_M_Remarks" runat="server" MaxLength="2000" Width="98%" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                </table>

                <br />
                <input type="hidden" id="Hidden2" runat="server" />
                <div class="card-body" style="text-align: center;">
                    <asp:Button Text="Submit" runat="server" ID="btnMM_Submit" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateMoveTo_MM();" OnClick="btnMM_Submit_Click" />
                    &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="btnMM_Cancel" CssClass="btn btn-primary btn-sm" />
                </div>
                <br />
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden2" BehaviorID="MPE3" RepositionMode="None"
                PopupControlID="PanelM_and_M" CancelControlID="btnMM_Cancel" PopupDragHandleControlID="PanelM_and_M" />

            <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="card">
                <div class="card-header">
                    <a>Enrolment Type</a>
                </div>
                <br />               
                <div class="card-body text-center">
                     <span class="form-label small">Enrolment Type is not available. Do you want to save?</span>
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveNo_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="hidenrolled" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="hidenrolled" BehaviorID="MPE5" RepositionMode="None"
                PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

            <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none; width: 300px;" CssClass="card">
                <div class="card-header">
                    <a>Aadhaar Seeding</a>
                </div>
                <br />               
                <div class="card-body text-center">
                     <span class="form-label small">Aadhaar Seeding is not available. Do you want to save?</span>
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClick="btnSaveNo_AadhaarSeeding_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="Hidden5" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
                PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />
        </div>
        <div class="container-fluid">
            <br />
            <br />
            <br />
            &nbsp;&nbsp;
        </div>
    </body>
</asp:Content>
