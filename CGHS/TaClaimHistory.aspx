<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaClaimHistory.aspx.cs" Inherits="CGHS_TaClaimHistory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Online Insurance Claims Submission </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
 var x = 200;
 var y = document.body.scrollHeight - 300;
 Sys.UI.DomElement.setLocation(pnlPopup, x, y);
 document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
 return false;
}

function ShowM_and_M() {
    $find('MPE3').show();
    var pnlPopup = $get('<%= this.PanelM_and_M.ClientID %>');
        var x = 200;
        var y = document.body.scrollHeight - 300;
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
        else {
            if (parseInt(appamt, 10) < 1) {
                alert('Approved Amount should be greater than 0.');
                document.getElementById('<%=TxtAmount.ClientID %>').focus();
                return false;
            }
            else if (parseInt(appamt) > 100000) {
                alert('Approved Amount should be less than 100000');
                document.getElementById('<%=txtappamount.ClientID %>').focus();
                     return false;
                 }
        }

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
        var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")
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
</head>
<body ondragstart="return false" draggable="false" oncontextmenu="return false">
 <form id="form1" runat="server" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<a id="a_ppnhome" href="" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> 
&nbsp; &nbsp; &nbsp;
<asp:HyperLink ID="HyperLinkRefId" Target="_blank" runat="server" Text=" PreAuth Information " CssClass="headerContent"></asp:HyperLink>
 &nbsp; <a id="a_ViewClaims" runat="server" target="_blank" class="headerContent" visible="false">Previous Claims</a>&nbsp;&nbsp;
    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" ForeColor="blue"  class="headerContent" Visible="False"  ></asp:LinkButton>&nbsp;&nbsp;
    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" ForeColor="blue"  class="headerContent" Visible="False"  ></asp:LinkButton>
&nbsp;<div style="width:100%;" class="headerContent">
 Online Claims Information: Ref ID: <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink> 
 <asp:Label ID="LBLHistoryId" runat="server" ></asp:Label>&nbsp; &nbsp; 
 <asp:Label ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>&nbsp; &nbsp; 
  <asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label>
  &nbsp;&nbsp;<asp:LinkButton ID="btnCaseWithHeld"  runat="server" OnClick="btnCaseWithHeld_Click" class="headerContent" ForeColor="blue" Text="Case Withheld" Visible="false" Font-Underline="true"></asp:LinkButton>
 
 </div>
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center" OnRowDataBound="HistoryGridView_RowDataBound"
 AutoGenerateColumns="False">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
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
 <asp:LinkButton ID="lblRemarks" runat="server" Text="View"   OnClick="lblRemarks_Click" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView>
 
 <div style="width:100%;" class="gridheader">Patient Information</div>
 <table style="width:100%;" class="contents">
 <tr>
 <td class="contentField" style="width:25%;">Patient Name</td>
 <td style="width:27%;"> <asp:Label ID="TextBox1" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:24%;">
 <asp:Label ID="LblTPAIdH" runat="server">URN Number</asp:Label>
 </td>
 <td style="width:24%;"><asp:Label ID="TextBox2" runat="server" ></asp:Label>
 <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" NavigateUrl="" Target="_blank"></asp:HyperLink>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 <asp:Label ID="LblcardHolder1" runat="server"></asp:Label></td>
 <td><asp:Label ID="TextBox3" runat="server" ></asp:Label></td>
 <td class="contentField">
<asp:Label ID="lblcardno" runat="server">Family Card No./ Policy No.</asp:Label></td>
 <td><asp:Label ID="TextBox4" runat="server" ></asp:Label>
 <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" OnClientClick="return ShowPopup();" ></asp:LinkButton>
 </td>
 </tr>
 
<tr>
<td class="contentField">Enrolled Type</td>
<td class="content" ><asp:Label ID="lblEnrolmentTypeDesc" runat="server" /> 
<asp:HiddenField ID="hidEnrolmentType" runat="server" />
</td>
<%--Karthick Aadhar Card No on 19/01/2015--%>
<td class="contentField"><asp:Label id="lblAadharText" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
<td class="content"><asp:Label id="LblAadharCardNo" runat="server" style="width: 85%;" Visible="false"></asp:Label> </td>
</tr>
 
<tr class="contentBack">
<td class="contentField">Aadhaar Seeding</td>
<td class="content" ><asp:Label ID="lblAadhaarSeeding" runat="server" /> 
<asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
</td>
<td class="contentField">Payer Zone</td>
<td class="content">
 <asp:Label ID="LblPayerZone" runat="server" ></asp:Label></td>
</tr>

<tr style="display:none">
    <td colspan="4">
         <table style="width:100%">
            <tr>
                <td style="width: 25%;" class="contentField">Sex</td>
                <td style="width: 25%;" ><asp:Label ID="lblsex" runat="server"></asp:Label></td>
                <td style="width: 25%;" class="contentField">Date of Birth of the Member</td>
                <td style="width: 25%;" ><asp:Label ID="lblDateOfBirth" runat="server"></asp:Label></td>
            </tr>

            <tr>               
                <td style="width: 25%;" class="contentField">Age</td>
                <td style="width: 25%;"><asp:Label ID="lblage" runat="server"></asp:Label>
                    <asp:HiddenField ID="hidTotalClaimAmount" runat="server" Value="0"></asp:HiddenField>
                </td>
                <td style="width: 25%;" class="contentField">Address</td>
                <td style="width: 25%;"><asp:Label ID="lbladdr" runat="server"></asp:Label></td>
            </tr>
  
            <tr id="TR_Village" runat="server">
                <td class="contentField">Village</td>
                <td><asp:Label ID="LblVillage" runat="server"></asp:Label>
                </td>
                <td class="contentField">District</td>
                <td><asp:Label ID="LblDistrict" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">City/ Taluk</td>
                <td><asp:Label ID="LblCity" runat="server"></asp:Label></td>
                <td class="contentField">Pincode</td>
                <td><asp:Label ID="LblPostalCode" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">           
                <td class="contentField">Mobile No.</td>
                <td><asp:Label ID="lblmobile" runat="server"></asp:Label></td>
                <td class="contentField"></td>
                <td></td>
            </tr>
             
         </table>
    </td>
</tr>

 <tr>
 <td class="contentField">Patient IP No.</td>
 <td><asp:Label ID="TextBox5" runat="server" ></asp:Label></td>
 <td class="contentField">
 Hospital</td>
 <td>
 <asp:Label ID="LblHospital" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack" id="TR_employee" runat="server">
 <td class="contentField">
<asp:Label ID="lblemployer" runat="server">Employer/Corporate</asp:Label>
</td>
 <td><asp:Label ID="TextBox7" runat="server" ></asp:Label></td>
 <td class="contentField">
 <asp:Label ID="lblcardholder" runat="server">Employee/ Primary Insured/ Main Member Name</asp:Label>
 </td>
 <td>
 <asp:Label ID="lblempname" runat="server"></asp:Label></td>
 </tr>
 <tr id="TR_PolicyProduct" runat="server">
  <td class="contentField">
 <asp:Label ID="Lblempid" runat="server">Employee Id
    </asp:Label></td>
 <td><asp:Label ID="TextBox8" runat="server" ></asp:Label></td>
 
 <td class="contentField">
 <asp:Label ID="lblcardtype" runat="server">Policy Product/ Card Type</asp:Label>
 </td>
 <td>
 <asp:Label ID="lblpoltype" runat="server"> </asp:Label></td>

 </tr>
 <tr class="contentBack">
 <td class="contentField">
 PreAuth Authorization No.</td>
 <td>
 <asp:Label ID="Label9" runat="server"></asp:Label></td>
 <td class="contentField">
 <asp:Label ID="LblPayerDispensary" runat="server"></asp:Label></td>
 <td>
 <asp:Label ID="Lblcghsdisp1" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Pre-Auth Status</td>
 <td>
 <asp:Label ID="lblpreauth" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField">
 Pre-Auth Amount</td>
 <td> <asp:Label ID="lblpreauthamt" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Admission Date and Time</td>
 <td><asp:Label ID="lbladmittime" runat="server"></asp:Label></td>
 <td class="contentField">
 First Occurence Date</td>
 <td><asp:Label ID="FODateTB" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Discharge Date and Time</td>
 <td>
 <asp:Label ID="Label1" runat="server"></asp:Label></td>
 <td class="contentField">
 Patient Status</td>
 <td><asp:Label ID="TextBox9" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >FollowUp Date</td>
 <td><asp:Label ID="lblFollowupDate" runat="server" ></asp:Label></td>
 <td class="contentField" ></td>
 <td ></td>
 </tr>
 <tr>
 <td class="contentField">Treatment Type</td>
 <td><asp:Label ID="lblTreatmentType" runat="server"></asp:Label></td>
 <td class="contentField">Surgery Date and Time</td>
 <td><asp:Label ID="lblSurgeryDate" runat="server"></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 1(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor1" runat="server" ></asp:Label></td>
 <td class="contentField">Doctors Specialization 1</td>
 <td>
     <asp:Label ID="lblDocDesign1" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 1</td>
 <td>
 <asp:Label ID="lblregistrationno1" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctor&#39;s Phone No. 1</td>
 <td>
 <asp:Label ID="lbldphone1" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 2(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor2" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctors Specialization 2</td>
 <td>
     <asp:Label ID="lblDocDesign2" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 2</td>
 <td>
 <asp:Label ID="lblregistrationno2" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor&#39;s Phone No. 2</td>
 <td>
 <asp:Label ID="lbldphone2" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 3(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor3" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctors Specialization 3</td>
 <td>
     <asp:Label ID="lblDocDesign3" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 3</td>
 <td>
 <asp:Label ID="lblregistrationno3" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor&#39;s Phone No. 3</td>
 <td>
 <asp:Label ID="lbldphone3" runat="server" ></asp:Label></td>
 </tr>

 <tr class="contentBack">
 <td class="contentField">
 Principal Diagnosis</td>
 <td colspan="3"><asp:Label ID="TextBox10" runat="server" ></asp:Label></td>
 
 </tr>
 <tr id="TR_Diff1" runat="server">
 <td class="contentField">
 Differential Diagnosis</td>
 <td colspan="3">
 <asp:Label ID="TextBox11" runat="server" ></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Final Diagnosis</td>
 <td colspan="3">
 <asp:Label ID="TextBox12" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Procedure Code</td>
 <td ><asp:Label ID="TextBox13" runat="server" ></asp:Label></td>
 <td class="contentField">
 Patient Paid Amount</td>
 <td><asp:Label ID="TextBox14" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Procedure description</td>
 <td colspan="3">
 <asp:Label ID="TextBox15" runat="server" ></asp:Label></td>
 </tr>
 
 <tr>
 <td class="contentField">Implants Used</td>
 <td colspan="3"> <asp:Label ID="lblImplantsUsed" runat="server"></asp:Label></td>
</tr>

 <tr id="tr_Implants" runat="server" visible="false" class="contentBack">
<td><asp:Label ID="lblImplantsOption_hdr" runat="server" Text="Implants Option" visible="false"></asp:Label></td>
<td><asp:Label ID="lblImplantsOption" runat="server" visible="false"></asp:Label></td>
<td><asp:Label ID="lblNoOfStendUsed_hdr" runat="server" Text="No of Stend Used" visible="false"></asp:Label></td>
<td><asp:Label ID="lblNoOfStendUsed" runat="server" visible="false"></asp:Label></td>
</tr>


<tr  id="tr_ImplantsDetails" runat="server">
<td colspan="4">
    <table style="width:100%">
    <tr id="tr_implants_hdr" runat="server">
         <td style="width:15%;" class="contentField">Implants Type</td>
         <td style="width:20%;" class="contentField">Name/Brand Name/Model</td>
         <td style="width:20%;" class="contentField">Bar Code Number</td>
         <td style="width:15%;" class="contentField">Expiry Date</td>
         <td style="width:30%;" class="contentField">Upload Bar Code Image or Sticker (pdf/jpeg)</td>
    </tr>
    <tr id="tr_implants1" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants2" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants2" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants2"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants3" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants3" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants3"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants4" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants4" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants4"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants5" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants5" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants5"></asp:LinkButton></td>
    </tr>
    </table>
</td>
</tr>

     <tr>
<td class="contentField">
Highend Committee Approved Reference id</td>
<td ><asp:Label ID="lblhighendrefid" runat="server" ></asp:Label></td>
</tr>

 <tr id="TR_CommteAppFile" runat="server" visible="false" >
<td class="contentField" >Upload Commite Approved File</td>
<td colspan="3" class="bluecontentbold">
 <asp:LinkButton ID="lnkCommteAppFile" runat="server"  OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
 <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1"/>
</td>
</tr>
     <tr>
     <br />
         <td colspan="4"> <a id="a_intMessages" runat="server" target="_blank" class="headerContent">
                            <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif"
                                style="vertical-align: middle; border: 0;" />Internal Messages</a>
         </td>
     </tr>
 <tr>
 <td colspan="4">
 <asp:HiddenField ID="preauthFile1" runat="server" /><asp:HiddenField ID="preauthFile2" runat="server" />
 <asp:Button ID="LbDownloadAll" Text="Download Consolidated Claims File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="formbutton" Width="280px"></asp:Button>
     <br />
 <asp:GridView ID="GridViewShowUploadedFiles5" runat="server" AutoGenerateColumns="False" CssClass="content"
 OnSelectedIndexChanged="GridViewShowUploadedFiles5_SelectedIndexChanged" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Discharge Summary Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br /> 
 <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="content"
 OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Claim Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles2" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles2_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Investigation Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles3" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles3_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Billing Information" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles4" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles4_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="More Information Files" >
<HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
<HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
 <HeaderStyle Width="12%" />
</asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
  <br />
 <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="content" Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged" >
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 <Columns>
 <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Vedios Files" >
 <HeaderStyle Width="40%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="45%" />
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td> 
 </tr>
  <tr class="gridheader" runat="server" id="TR_fieldDoc2" visible="false">
 <td>Assigned Doctor
 </td>
 <td>Remarks
 </td>
 <td>Assigned By
 </td>
 <td> Assign Time
 </td>
 
 </tr>
 <tr runat="server" id="TR_fieldDoc3" visible="false">
 <td> <asp:Label ID="LblAssignedDoc" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignDocRem" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignedBy" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignedOn" runat="server"></asp:Label>
 </td>
 </tr> 
 <tr  class="gridheader" runat="server" id="TR_fieldDoc" visible="false">
 <td>Field Doctor Report
 </td>
 <td>Field Doctor Remarks
 </td>
 <td>Doctor Name
 </td>
 <td> Report Time
 </td>
   
 </tr>
 <tr  runat="server" id="TR_fieldDoc1" visible="false">
 <td> <asp:LinkButton ID="LBFieldReport" runat="server" OnClick="LBFieldReport_Click"></asp:LinkButton> 
 </td>
 <td><asp:Label ID="LblFieldRem" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblFieldDoctor" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblReoprtTime" runat="server"></asp:Label>
 </td>
 </tr>
 
 
 <tr id="Detailedserv" runat="server"><td colspan="4" class="headerContent">
 Detailed Services & Billing Break Up
 </td>
 </tr>
 <tr>
 <td colspan="4">
 <table style="width:100%;" class="contents">
 
 
 <tr class="headerContent2" id="Servicemain" runat="server">
 <td style="width:11%;">Service Description</td>
 <td style="width:21%;"> Details</td>
 <td style="width:9%;"> Bill Amount<sup>*</sup></td>
 <td style="width:10%;"> Is Part of Package<sup>*</sup></td>
 <td style="width:10%;">Package Confirmation<sup>*</sup></td>
 <td style="width:9%;">Amount Payable<sup>*</sup></td>
 <td style="width:9%;">Amount Not Payable</td>
 <td style="width:22%;">Payer Remarks</td>
 </tr>
 <tr id="header1" runat="server"><td colspan="8" class="headerContent">
 Hospital / Nursing Home Charges
 </td>
 </tr>
 
 <tr class="contentBack" id="TR1" runat="server">
 <td class="contentField">
 Room Rent<sup>*</sup></td>
 <td>
 <asp:Label ID="TextBox16" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox17" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList1" runat="server" >
 </asp:Label>
 </td>
 <td>
 <asp:Label ID="RadioButtonList72" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox166" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox167" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox168" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr id="TR2" runat="server">
 <td class="contentField">
 Nursing Charges<sup>*</sup></td><td>
 <asp:Label ID="TextBox18" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox19" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList2" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList73" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox169" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox170" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox171" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR3" runat="server">
 <td class="contentField">
 ICU Charges</td><td>
 <asp:Label ID="TextBox20" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox21" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList3" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList74" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox172" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox173" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox174" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR4" runat="server">
 <td class="contentField">
 ICU Nursing Charges</td><td>
 <asp:Label ID="TextBox22" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox23" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList4" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList75" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox175" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox176" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox177" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR5" runat="server">
 <td class="contentField">
 Labour Room Charges</td><td>
 <asp:Label ID="TextBox24" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox25" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList5" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList76" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox178" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox179" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox180" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR6" runat="server">
 <td class="contentField">
 Post operative Charges</td><td>
 <asp:Label ID="TextBox26" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox27" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList6" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList77" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox181" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox182" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox183" runat="server" ></asp:Label>
 </td>
 </tr>
<tr class="contentBack" id="TRow1" runat="server">
<td class="contentField">
</td>
<td></td>
<td class="contentField">
<asp:Label ID="Label2" runat="server"></asp:Label></td>
<td></td>
<td></td>
<td class="contentField"><asp:Label ID="TextBox384" runat="server" ></asp:Label></td>
<td class="contentField"><asp:Label ID="LblNonPay1" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
<tr id="header2" runat="server">
 <td colspan="8" class="headerContent2">
Consultant Charges
 </td>
 </tr>
 <tr id="TR7" runat="server" >
 <td class="contentField">
 Specialist<sup>*</sup></td><td>
 <asp:Label ID="TextBox28" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox29" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList7" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList78" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox184" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox185" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox186" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR8" runat="server">
 <td class="contentField">
 Visit Charges</td><td>
 <asp:Label ID="TextBox30" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox31" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList8" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList79" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox187" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox188" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox189" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR9" runat="server">
 <td class="contentField">
 DMO Charges</td><td>
 <asp:Label ID="TextBox32" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox33" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList9" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList80" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox190" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox191" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox192" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR10" runat="server">
 <td class="contentField">
 Medical Attendance</td><td>
 <asp:Label ID="TextBox34" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox35" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList10" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList81" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox193" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox194" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox195" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR11" runat="server">
 <td class="contentField">
 Duty Doctors</td><td>
 <asp:Label ID="TextBox36" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox37" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList11" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList82" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox196" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox197" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox198" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR12" runat="server">
 <td class="contentField">
 Surgeon Charges</td><td>
 <asp:Label ID="TextBox38" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox39" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList12" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList83" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox199" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox200" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox201" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR13" runat="server">
 <td class="contentField">
 Asistant Surgeon</td><td>
 <asp:Label ID="TextBox40" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox41" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList13" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList84" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox202" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox203" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox204" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR14" runat="server">
 <td class="contentField">
 Anaesthaetist Charges</td><td>
 <asp:Label ID="TextBox42" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox43" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList14" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList85" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox205" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox206" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox207" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR15" runat="server">
 <td class="contentField">
 Other Consultation Charges</td><td>
 <asp:Label ID="TextBox44" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox45" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList15" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList86" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox208" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox209" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox210" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TRow2" runat="server">
 <td></td>
 <td></td>
 <td class="contentField">
 <asp:Label ID="Label3" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td ><asp:Label ID="TextBox385" runat="server"></asp:Label></td>
 <td><asp:Label ID="LblNonPay2" runat="server" Width="97%" ForeColor="red" CssClass="contentField"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header3" runat="server">
 <td colspan="8" class="headerContent2">
Investigation / Lab Charges
 </td>
 </tr>
 
 <tr id="TR16" runat="server">
 <td class="contentField">
 X-Ray</td><td>
 <asp:Label ID="TextBox46" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox47" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList16" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList87" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox211" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox212" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox213" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR17" runat="server">
 <td class="contentField">
 ECG</td><td>
 <asp:Label ID="TextBox48" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox49" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList17" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList88" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox214" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox215" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox216" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR18" runat="server">
 <td class="contentField">
 USG</td><td>
 <asp:Label ID="TextBox50" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox51" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList18" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList89" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox217" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox218" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox219" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR19" runat="server">
 <td class="contentField">
 MRI/CT/PET</td><td>
 <asp:Label ID="TextBox52" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox53" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList19" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList90" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox220" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox221" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox222" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR20" runat="server">
 <td class="contentField">
 HPE</td><td>
 <asp:Label ID="TextBox54" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox55" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList20" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList91" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox223" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox224" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox225" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR21" runat="server">
 <td class="contentField">
 LAB</td><td>
 <asp:Label ID="TextBox56" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox57" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList21" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList92" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox226" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox227" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox228" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR22" runat="server">
 <td class="contentField">
 Biochemistry</td><td>
 <asp:Label ID="TextBox58" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox59" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList22" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList93" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox229" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox230" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox231" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR23" runat="server">
 <td class="contentField">
 Haematology</td><td>
 <asp:Label ID="TextBox60" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox61" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList23" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList94" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox232" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox233" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox234" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR24" runat="server">
 <td class="contentField">
 Microbiology</td><td>
 <asp:Label ID="TextBox62" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox63" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList24" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList95" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox235" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox236" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox237" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR25" runat="server">
 <td class="contentField">
 Other Diagnostic Materials</td><td>
 <asp:Label ID="TextBox64" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox65" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList25" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList96" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox238" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox239" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox240" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TRow3" runat="server" class="contentField">
 <td >
 </td>
 <td></td>
 <td class="contentField">
 <asp:Label ID="Label4" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td><asp:Label ID="TextBox386" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblNonPay3" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header4" runat="server">
 <td colspan="8" class="headerContent2">
Pharmary / Medicine Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR26" runat="server">
 <td class="contentField">
 Blood Charges</td><td>
 <asp:Label ID="TextBox66" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox67" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList26" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList97" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox241" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox242" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox243" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR27" runat="server">
 <td class="contentField">
 Medicines/Drugs<sup>*</sup></td><td>
 <asp:Label ID="TextBox68" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox69" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList27" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList98" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox244" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox245" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox246" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR28" runat="server">
 <td class="contentField">
 OT Consumables</td><td>
 <asp:Label ID="TextBox70" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox71" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList28" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList99" runat="server" >
 
 
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox247" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox248" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox249" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR29" runat="server">
 <td class="contentField">
 Consumables</td><td>
 <asp:Label ID="TextBox72" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox73" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList29" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList100" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox250" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox251" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox252" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR30" runat="server">
 <td class="contentField">
 Implants</td><td>
 <asp:Label ID="TextBox74" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox75" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList30" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList101" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox253" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox254" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox255" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR31" runat="server">
 <td class="contentField">
 Miscellaneous Pharmacy Bills</td><td>
 <asp:Label ID="TextBox76" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox77" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList31" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList102" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox256" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox257" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox258" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR32" runat="server">
 <td class="contentField">
 Artificial Limbs</td><td>
 <asp:Label ID="TextBox78" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox79" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList32" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList103" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox259" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox260" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox261" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR33" runat="server">
 <td class="contentField">
 External Durable Appliances</td><td>
 <asp:Label ID="TextBox80" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox81" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList33" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList104" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox262" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox263" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox264" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR34" runat="server">
 <td class="contentField">
 IV Fluids</td><td>
 <asp:Label ID="TextBox82" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox83" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList34" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList105" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox265" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox266" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox267" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TRow4" runat="server" class="contentField">
 <td >
 </td>
 <td></td>
 <td >
 <asp:Label ID="Label5" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td ><asp:Label ID="TextBox387" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblNonPay4" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header5" runat="server">
 <td colspan="8" class="headerContent2">
Surgery Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR35" runat="server">
 <td class="contentField">
 Operation Charges</td><td>
 <asp:Label ID="TextBox84" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox85" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList35" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList106" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox268" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox269" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox270" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR36" runat="server">
 <td class="contentField">
 Instrument Charges</td><td>
 <asp:Label ID="TextBox86" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox87" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList36" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList107" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox271" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox272" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox273" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR37" runat="server">
 <td class="contentField">
 Surgery Charges</td><td>
 <asp:Label ID="TextBox88" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox89" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList37" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList108" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox274" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox275" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox276" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR38" runat="server">
 <td class="contentField">
 OT Charges</td><td>
 <asp:Label ID="TextBox90" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox91" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList38" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList109" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox277" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox278" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox279" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR39" runat="server">
 <td class="contentField">
 Other Surgical Items</td><td>
 <asp:Label ID="TextBox92" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox93" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList39" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList110" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox280" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox281" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox282" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TRow5" runat="server" class="contentField">
 <td >
 </td>
 <td></td>
 <td>
 <asp:Label ID="Label6" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td><asp:Label ID="TextBox388" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblNonPay5" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header6" runat="server">
 <td colspan="8" class="headerContent2">
Miscellaneous Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR40" runat="server">
 <td class="contentField">
 Dialysis Charges</td><td>
 <asp:Label ID="TextBox94" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox95" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList40" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList111" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox283" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox284" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox285" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR41" runat="server">
 <td class="contentField">
 Chemotherapy</td><td>
 <asp:Label ID="TextBox96" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox97" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList41" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList112" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox286" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox287" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox288" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR42" runat="server">
 <td class="contentField">
 Radiotherapy</td><td>
 <asp:Label ID="TextBox98" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox99" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList42" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList113" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox289" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox290" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox291" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR43" runat="server">
 <td class="contentField">
 Admission</td><td>
 <asp:Label ID="TextBox100" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox101" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList43" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList114" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox292" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox293" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox294" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR44" runat="server">
 <td class="contentField">
 Administration</td><td>
 <asp:Label ID="TextBox102" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox103" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList44" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList115" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox295" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox296" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox297" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR45" runat="server">
 <td class="contentField">
 Registration</td><td>
 <asp:Label ID="TextBox104" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox105" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList45" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList116" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox298" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox299" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox300" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR46" runat="server">
 <td class="contentField">
 Service Charges</td><td>
 <asp:Label ID="TextBox106" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox107" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList46" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList117" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox301" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox302" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox303" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR47" runat="server">
 <td class="contentField">
 Telephone Charges</td><td>
 <asp:Label ID="TextBox108" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox109" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList47" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList118" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox304" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox305" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox306" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR48" runat="server">
 <td class="contentField">
 Diet Charges</td><td>
 <asp:Label ID="TextBox110" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox111" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList48" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList119" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox307" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox308" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox309" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR49" runat="server">
 <td class="contentField">
 Ambulance Charges</td><td>
 <asp:Label ID="TextBox112" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox113" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList49" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList120" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox310" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox311" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox312" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR50" runat="server">
 <td class="contentField">
 Procedure Charges</td><td>
 <asp:Label ID="TextBox114" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox115" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList50" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList121" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox313" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox314" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox315" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR51" runat="server">
 <td class="contentField">
 MLC Charges</td><td>
 <asp:Label ID="TextBox116" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox117" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList51" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList122" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox316" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox317" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox318" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR52" runat="server">
 <td class="contentField">
 Phototherapy</td><td>
 <asp:Label ID="TextBox118" runat="server" 
 ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox119" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList52" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList123" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox319" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox320" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox321" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR53" runat="server">
 <td class="contentField">
 Physiotherapy</td><td>
 <asp:Label ID="TextBox120" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox121" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList53" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList124" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox322" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox323" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox324" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR54" runat="server">
 <td class="contentField">
 Dressing</td><td>
 <asp:Label ID="TextBox122" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox123" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList54" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList125" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox325" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox326" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox327" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR55" runat="server">
 <td class="contentField">
 Nebulization</td><td>
 <asp:Label ID="TextBox124" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox125" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList55" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList126" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox328" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox329" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox330" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR56" runat="server">
 <td class="contentField">
 Oxygen Charges</td><td>
 <asp:Label ID="TextBox126" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox127" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList56" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList127" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox331" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox332" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox333" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR57" runat="server">
 <td class="contentField">
 Monitor Charges</td><td>
 <asp:Label ID="TextBox128" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox129" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList57" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList128" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox334" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox335" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox336" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR58" runat="server">
 <td class="contentField">
 Ventilator Charges</td><td>
 <asp:Label ID="TextBox130" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox131" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList58" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList129" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox337" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox338" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox339" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR59" runat="server">
 <td class="contentField">
 Miscellaneous Charges</td><td>
 <asp:Label ID="TextBox132" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox133" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList59" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList130" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox340" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox341" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox342" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR60" runat="server">
 <td class="contentField">
 Establishment Charges</td><td>
 <asp:Label ID="TextBox134" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox135" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList60" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList131" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox343" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox344" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox345" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR61" runat="server">
 <td class="contentField">
 Other Miscellaneous Charges</td><td>
 <asp:Label ID="TextBox136" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox137" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList61" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList132" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox346" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox347" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox348" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR62" runat="server">
 <td class="contentField">
 Documentation Charges</td><td>
 <asp:Label ID="TextBox138" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox139" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList62" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList133" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox349" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox350" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox351" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR63" runat="server">
 <td class="contentField">
 TPA Charges</td><td>
 <asp:Label ID="TextBox140" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox141" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList63" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList134" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox352" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox353" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox354" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR64" runat="server">
 <td class="contentField">
 Surcharges</td><td>
 <asp:Label ID="TextBox142" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox143" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList64" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList135" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox355" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox356" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox357" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR65" runat="server">
 <td class="contentField">
 Luxury Tax</td><td>
 <asp:Label ID="TextBox144" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox145" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList65" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList136" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox358" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox359" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox360" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR66" runat="server">
 <td class="contentField">
 Other Taxes Levied By Hospital</td><td>
 <asp:Label ID="TextBox146" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox147" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList66" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList137" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox361" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox362" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox363" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TRow6" runat="server" class="contentField">
 <td>
 </td>
 <td></td>
 <td >
 <asp:Label ID="Label7" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td ><asp:Label ID="TextBox389" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblNonPay6" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header7" runat="server">
 <td colspan="8" class="headerContent2">
Additional Charges, If any, 
 </td>
 </tr>
 <tr class="contentBack" id="TR67" runat="server">
 <td class="contentField">
 <asp:Label ID="TextBox158" runat="server" ></asp:Label></td><td>
 <asp:Label ID="TextBox148" runat="server" 
 ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox149" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList67" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList138" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox364" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox365" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox366" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR68" runat="server">
 <td class="contentField">
 <asp:Label ID="TextBox159" runat="server" ></asp:Label></td><td>
 <asp:Label ID="TextBox150" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox151" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList68" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList139" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox367" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox368" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox369" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR69" runat="server">
 <td class="contentField">
 <asp:Label ID="TextBox160" runat="server" ></asp:Label></td><td>
 <asp:Label ID="TextBox152" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox153" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList69" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList140" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox370" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox371" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox372" runat="server" ></asp:Label>
 </td>
 </tr>
 
 <tr id="TR70" runat="server">
 <td class="contentField">
 <asp:Label ID="TextBox161" runat="server" ></asp:Label></td><td>
 <asp:Label ID="TextBox154" runat="server" 
 ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox155" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList70" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList141" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox373" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox374" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox375" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR71" runat="server">
 <td class="contentField">
 <asp:Label ID="TextBox162" runat="server" ></asp:Label></td><td>
 <asp:Label ID="TextBox156" runat="server" 
 ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox157" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList71" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="RadioButtonList142" runat="server" >
 </asp:Label></td>
 <td>
 <asp:Label ID="TextBox376" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="TextBox377" runat="server" ></asp:Label></td>
<td>
 <asp:Label ID="TextBox378" runat="server" ></asp:Label>
 </td>
 </tr>
<tr id="TRow7" runat="server" class="contentField">
<td>
</td>
<td>
</td>
<td>
<asp:Label ID="Label8" runat="server"></asp:Label></td>
<td>
</td>
<td></td>
<td ><asp:Label ID="TextBox390" runat="server" ></asp:Label></td>
<td><asp:Label ID="LblNonPay7" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
 </table>
 </td>
 </tr>
 
 <tr>
 <td class="contentField">
 </td>
 <td></td>
 <td class="contentField"></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Total Bill Amount</td>
 <td>
 <asp:Label ID="TextBox163" runat="server" CssClass="greencontent" ></asp:Label></td>
 <td class="contentField"></td>
 <td></td>
 </tr>

 <tr style="display:none">
<td class="contentField">
Package Code : Description : Rate</td>
 <td colspan="3">
 <asp:Label ID="TextBox165" runat="server" ></asp:Label>
 <asp:Label ID="TextBox164" runat="server" Visible="false" ></asp:Label></td>
 </tr>


<tr>
    <td class="bluecontentbold"  colspan="4">
    <table style="width: 100%">
    <tr class="gridheader">
    <td class="contentField" style="width: 25%">
       Treatment/Procedure Code & Package</td>
    <td class="contentField" style="width: 10%">Package Cost</td>
    <td class="contentField" style="width: 10%">No of days</td>
    <td class="contentField" style="width: 10%">Package Sub Total</td>
    </tr>
    <tr class="contentBack">
    <td><asp:Label ID="TxtPackage" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage_NoofStay" /></td>
    <td><asp:Label runat="server" id="TxtSelrate" /></td>
    <td><asp:Label ID="txtPackage_Count" runat="server" Style="width: 00px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage_SubTotal" Text="" ></asp:Label></td>
    </tr>
    <tr id="TR_Package2" runat="server" visible="false" class="contentBack">
    <td><asp:Label ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage1_NoofStay" /></td>
    <td><asp:Label runat="server" id="TxtSelrate1" /></td>
    <td><asp:Label ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage1_SubTotal" Text="" ></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package3" runat="server" visible="false">
    <td><asp:Label ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage2_NoofStay" /></td>
    <td><asp:Label runat="server" id="TxtSelrate2" /></td>
    <td><asp:Label ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage2_SubTotal" Text="" ></asp:Label></td>
    </tr>
    <tr id="TR_Package4" runat="server" visible="false" class="contentBack">
    <td><asp:Label ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage3_NoofStay" /></td>
    <td><asp:Label runat="server" id="TxtSelrate3" /></td>
    <td><asp:Label ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage3_SubTotal" Text="" ></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package5" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage4_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate4" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package6" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage5" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage5_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate5" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage5_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package7" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage6" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage6_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate6" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage6_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package8" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage7" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage7_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate7" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage7_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package9" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage8" runat="server" Style="width: 98%"></asp:Label><input type="hidden" runat="server"  id="hidPackage8_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate8" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage8_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package10" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage9" runat="server" Style="width: 99%"></asp:Label><input type="hidden" runat="server"  id="hidPackage9_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate9" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage9_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package11" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage10" runat="server" Style="width: 1010%"></asp:Label><input type="hidden" runat="server"  id="hidPackage10_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate10" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage10_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage10_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package12" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage11" runat="server" Style="width: 1111%"></asp:Label><input type="hidden" runat="server"  id="hidPackage11_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate11" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage11_Count" runat="server" Style="width: 110px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage11_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package13" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage12" runat="server" Style="width: 1212%"></asp:Label><input type="hidden" runat="server"  id="hidPackage12_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate12" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage12_Count" runat="server" Style="width: 120px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage12_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package14" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage13" runat="server" Style="width: 1313%"></asp:Label><input type="hidden" runat="server"  id="hidPackage13_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate13" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage13_Count" runat="server" Style="width: 130px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage13_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package15" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage14" runat="server" Style="width: 1414%"></asp:Label><input type="hidden" runat="server"  id="hidPackage14_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate14" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage14_Count" runat="server" Style="width: 140px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage14_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package16" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage15" runat="server" Style="width: 1515%"></asp:Label><input type="hidden" runat="server"  id="hidPackage15_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate15" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage15_Count" runat="server" Style="width: 150px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage15_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package17" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage16" runat="server" Style="width: 1616%"></asp:Label><input type="hidden" runat="server"  id="hidPackage16_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate16" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage16_Count" runat="server" Style="width: 160px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage16_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package18" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage17" runat="server" Style="width: 1717%"></asp:Label><input type="hidden" runat="server"  id="hidPackage17_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate17" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage17_Count" runat="server" Style="width: 170px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage17_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package19" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage18" runat="server" Style="width: 1818%"></asp:Label><input type="hidden" runat="server"  id="hidPackage18_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate18" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage18_Count" runat="server" Style="width: 180px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage18_SubTotal" Text=""></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package20" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage19" runat="server" Style="width: 1919%"></asp:Label><input type="hidden" runat="server"  id="hidPackage19_NoofStay" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate19" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage19_Count" runat="server" Style="width: 190px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage19_SubTotal" Text=""></asp:Label></td>
    </tr>

     <tr>
        <td></td>
        <td></td>
        <td>Total Claims Package Cost</td>
        <td><asp:Label ID="txttcost" runat="server"></asp:Label></td>
    </tr>

    </table>
    </td>
    </tr>


 <tr>
    <td class="contentField">Highend Drug</td>
    <td><asp:Label ID="lblHighendDrug" runat="server"></asp:Label></td>
    <td class="contentField">Investigation</td>
    <td><asp:Label ID="lblInvestigation" runat="server"></asp:Label></td>
</tr>

 <tr class="contentBack">
 <td class="contentField">Discharge Type</td>
 <td colspan="3">
 <asp:Label ID="LblDischargeType" runat="server" ></asp:Label>
 </td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField">
 Provider Remarks</td>
 <td colspan="3">
 <asp:Label ID="PrRemarks" runat="server"></asp:Label></td> 
 </tr>


<tr  ID="TR_PackageApprove"  runat="server" visible="false">
    <td class="bluecontentbold"  colspan="4">
    <table style="width: 100%">
    <tr class="gridheader">
    <td class="contentField" style="width: 25%">
       Treatment/Procedure Code & Package  - Approver</td>
    <td class="contentField" style="width: 10%">Package Cost</td>
    <td class="contentField" style="width: 10%">No of days</td>
    <td class="contentField" style="width: 10%">Package Sub Total</td>
    </tr>
    <tr class="contentBack">
     <td><asp:Label ID="TxtPackageAP" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage_NoofStayAP" /></td>
    <td><asp:Label runat="server" id="TxtSelrateAP" /></td>
    <td><asp:Label ID="txtPackage_CountAP" runat="server" Style="width: 00px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage_SubTotalAP" Text="" ></asp:Label></td>
    </tr>
    <tr id="TR_Package1AP"  runat="server" visible="false" class="contentBack">
    <td><asp:Label ID="TxtPackage1AP" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage1_NoofStayAP" /></td>
    <td><asp:Label runat="server" id="TxtSelrate1AP" /></td>
    <td><asp:Label ID="txtPackage1_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage1_SubTotalAP" Text="" ></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package2AP" runat="server" visible="false">
    <td><asp:Label ID="TxtPackage2AP" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage2_NoofStayAP" /></td>
    <td><asp:Label runat="server" id="TxtSelrate2AP" /></td>
    <td><asp:Label ID="txtPackage2_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage2_SubTotalAP" Text="" ></asp:Label></td>
    </tr>
    <tr id="TR_Package3AP" runat="server" visible="false" class="contentBack">
    <td><asp:Label ID="TxtPackage3AP" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage3_NoofStayAP" /></td>
    <td><asp:Label runat="server" id="TxtSelrate3AP" /></td>
    <td><asp:Label ID="txtPackage3_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage3_SubTotalAP" Text="" ></asp:Label></td>
    </tr>
    <tr class="contentBack" id="TR_Package4AP" runat="server" visible="false" >
    <td><asp:Label ID="TxtPackage4AP" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage4_NoofStayAP" /></td>
    <td><asp:Label runat="server" ID="TxtSelrate4AP" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage4_CountAP" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage4_SubTotalAP" Text=""></asp:Label></td>
    </tr>

        <tr class="contentBack">
        <td class="contentField" >
        Highend Drug Amount</td>
        <td >
        <asp:Label ID="lblAppHighenddrugApprovalAmt" runat="server" ></asp:Label></td>
        <td class="contentField" >
         Investigation Amount
        </td>
        <td><asp:Label ID="lblAppInvestigationApprovalAmt" runat="server" ></asp:Label>
        </td>
         
        </tr>
        <tr>
        <td class="contentField" >
        Total Claim Package Amount</td>
        <td >
        <asp:Label ID="lblAppTotalClaimPackage" runat="server" ></asp:Label></td>
            </tr>
        </table>
        </td>
       </tr>


 <tr>
 <td class="gridheader" colspan="4" >
 Payer/TPA Approved CAP Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Charges/Day CAP</td>
 <td >
 <asp:Label ID="txtrrent" runat="server" ></asp:Label></td>
 <td class="contentField" >ICU Charges/Day CAP
 </td>
 <td><asp:Label ID="LblICUCap" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Medicine Charges CAP</td>
 <td >
 <asp:Label ID="LblmedicineCAP" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Investigation Charges CAP</td>
 <td >
 <asp:Label ID="LblInvestigationCAP" runat="server" ></asp:Label></td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField" >
 Surgeon Charges CAP</td>
 <td >
 <asp:Label ID="LblsurgeonCAP" runat="server" ></asp:Label>
</td>
 <td class="contentField" >
 Assistant Surgeon Charges CAP</td>
 <td>
 <asp:Label ID="LblAsstSurgeonCAP" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
Anesthesia Charges CAP</td>
 <td >
 <asp:Label ID="LblAnesthesiaCAP" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Charges CAP</td>
 <td >
 <asp:Label ID="LblOTCAP" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" >
 <td class="contentField" >Consultation Charges CAP
 </td>
 <td >
 <asp:Label ID="txtdfee" runat="server" ></asp:Label></td>

 <td class="contentField" >Other Charges CAP</td>
 <td><asp:Label ID="txtothercaps" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Stay_OT" runat="server">
 <td class="contentField" >
Duration of Stay(Days) CAP</td>
 <td >
 <asp:Label ID="lblDurationCAP" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Package  CAP</td>
 <td >
 <asp:Label ID="lblOTPackageCAP" runat="server" ></asp:Label></td>
 </tr>
<tr>
 <td colspan="4" class="gridheader">
 Payer/TPA/CGHS/ECHS Approved Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Claim No. </td>
 <td >
 <asp:Label ID="LBLauthNo" runat="server" ></asp:Label></td>
 <td class="contentField"> <asp:Label ID="Lblcopaymentifany" runat="server" Visible="false" >CO-PAYMENT, IF ANY</asp:Label>  
 </td>
 <td ><asp:Label ID="TextBox383" runat="server" Visible="false" ></asp:Label>
 </td>
 </tr>
<tr class="headerContent"  id="TR_copayment1" runat="server">
 <td>Co-Payment</td>
 <td>Co-Payment Type</td> 
 <td>Co-Payment % / Absolute</td>
 <td>Co-Payment Remarks</td>
 </tr>
 <tr  id="TR_copayment2" runat="server">
 <td>
 <asp:Label ID="LblCopayment" runat="server"></asp:Label> 
 </td>
 <td><asp:Label ID="lblCopayType" runat="server"></asp:Label>
 </td>
 <td>
 <asp:Label ID="lblCopayPercent" runat="server"></asp:Label> / <asp:Label ID="LblAbsValue" runat="server"></asp:Label>
 </td>
 <td>
 <asp:Label ID="lblCoPayRemarks" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="headerContent" runat="server" id="TR_BalanceSumAssured" visible="false">
 <td >Valid Member & Policy</td>
 <td >Remaining Sum Assured+Claim Approved Amt.</td>
 <td>Open PreAuth</td>
 <td>Open Claims</td>
 </tr>
 <tr runat="server" id="TR_BalanceSumAssured1" visible="false" class="bluecontentbold">
 <td><asp:Label ID="LblMember_PolicyValid" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblRemAmt" runat="server" ></asp:Label>
   <input type="hidden" id="TxtHidRemAmt" runat="server" />
 </td>
 <td><asp:Label ID="LblPreAuthCount" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblClaim" runat="server" ></asp:Label></td>
 </tr>
<tr class="gridheader" runat="server" id="TR_PackageBuffer">
<td >Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label><asp:Label ID="lblCHBuffer" runat="server" ></asp:Label></td>
<td >Policy Sum Assured / Max Buffer</td>
<td>Total Claimed Amount / Requested Amount</td>
<td>Remaining Sum Assured</td>
</tr>
<tr runat="server" id="TR72" class="blueContentbold">
<td><asp:Label ID="lblIsPkgBuffer" runat="server" ></asp:Label><asp:Label ID="lblIsCmoBuffer" runat="server" ></asp:Label>
    <asp:Label ID="lblIsCHBuffer" runat="server" ></asp:Label></td>
<td><asp:Label ID="lblPolicySum" runat="server"></asp:Label>
<input type="hidden" id="Hidden3" runat="server" />
</td>
<td><asp:Label ID="lblTotalClaimed" runat="server"></asp:Label><asp:HiddenField ID="hidTotalClaimed" runat="server"/><asp:HiddenField ID="hidPackageRateBuffer" runat="server" /></td>
<td><asp:Label ID="lblPkgBuffer" runat="server"></asp:Label></td>
</tr>
 
 <tr >
 <td class="contentField">
 TOTAL CLAIMED AMOUNT </td>
 <td >
 <asp:Label ID="TextBox379" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
 <td class="contentField">
 AMOUNT PAYABLE
 </td>
 <td >
 <asp:Label ID="TextBox380" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Package Code : Description : Rate
 </td>
 <td>
 <asp:Label ID="TextBox381" runat="server" ></asp:Label>
 </td>
 <td class="contentField">
 TOTAL PACKAGE RATE APPLICABLE
 </td>
 <td>
 <asp:Label ID="TextBox382" runat="server" CssClass="greencontent" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" ><asp:Label ID="lblCmmtAprAmtHosp" runat="server" Text="Committee Approved Amount"  Visible="false"></asp:Label>
 </td>
 <td  colspan="3"><asp:Label ID="lblCmmtAprAmtHospvalue" runat="server" Visible="false"></asp:Label>
 </td>
 
 </tr>
 
 <tr>
 <td class="contentField" >
 Approved Amount (INR)
 </td>
 <td >
 <asp:Label ID="txtappamount" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 <td class="contentField" >
 Approved Amount ( in words )</td>
 <td >
 <asp:Label ID="txtappinwords" runat="server" ></asp:Label>
 </td>
 </tr> 
 <tr class="contentBack">
 <td class="contentField">
     Confirm the Discharge Summary</td>
 <td>
     <asp:CheckBox ID="chkDischargeConfirm" Text="Confirm" runat="server" Enabled="False" />
     </td>
 <td class="contentField" >
     First Submission Time</td>
 <td >
     <asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label><br />
     <asp:CheckBox ID="chkFirstSubmitTime_APVR" runat="server" Text="Verified By Approver" />
     <asp:CheckBox ID="chkFirstSubmitTime_CMO" runat="server" Text="Verified By CMO" /><br />
     <asp:CheckBox ID="chkFirstSubmitTime_CH" runat="server" Text="Verified BY Claims Head" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Status<sup>*</sup></td>
 <td colspan="3" >
 <asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label> 
 <asp:Label ID="llblappname" runat="server" Visible="false"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" > Remarks </td>
 <td colspan="3" ><asp:Label ID="txtaremarks" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_CGHS_ECHS" runat="server" visible="false">
 <td class="contentField">
 Claims Validation Remarks <a id="aValidation" href="#" runat="server" target="_blank" visible="false" >Extended Audit Form</a>
 </td>
 <td colspan="3"> 
 <asp:Label id="TxtValidation" runat="server" ></asp:Label>
 <br />
 <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </td>
 </tr>
<tr id="TR_CMO" runat="server" visible="false">
 <td colspan="4">
 <table style="width:100%"> 
 <tr>
 <td colspan="4" class="gridheader" >
 Payer CMO Details</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" style="width:25%">
 Approved Amount
 </td>
 <td style="width:25%"><asp:Label ID="TxtCMOAmt" runat="server"></asp:Label>
 </td>
 <td class="contentField" style="width:25%">Approved Amount (In Words)</td>
 <td style="width:25%"><asp:Label ID="TxtCMOWords" runat="server"></asp:Label></td>
 </tr>
<tr>
 <td class="contentField">
 CMO Status<sup>*</sup></td>
 <td>
 <asp:Label ID="lblstatuscmo" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 <td class="contentField">
 CMO Difference Amount</td>
 <td>
 <asp:Label ID="LBLCMODifference" runat="server" CssClass="greencontent"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 CMO Remarks
 </td>
 <td colspan="3" >
 <asp:Label ID="TxtCMORem" runat="server" ></asp:Label>
 </td>
 </tr> 
 </table>
 </td>
 </tr>
 
 <tr id="TR_ClaimsHead" runat="server" visible="false">
 <td colspan="4">
 <table style="width:100%"> 
 <tr>
 <td colspan="4" class="gridheader" >
 Payer Claims Head Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" ><asp:Label ID="lblCmmtAprAmnt" runat="server" Text="Committee Approved Amount" ></asp:Label>
 </td>
 <td  colspan="3"><asp:Label ID="lblCmmtAprAmntvalue" runat="server" ></asp:Label>
 </td>
 
 </tr>

 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Approved Amount
 </td>
 <td style="width:25%"><asp:Label ID="TxtClaimHeadAmt" runat="server" ></asp:Label>
 </td>
 <td class="contentField" style="width:25%">Approved Amount (In Words)</td>
 <td style="width:25%"><asp:Label ID="TxtClaimHeadWords" runat="server" ></asp:Label></td>
 </tr>  
<tr>
 <td class="contentField">
 Claims Head Status<sup>*</sup></td>
 <td>
 <asp:Label ID="LBLClaimHeadStatus" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 <td class="contentField">
 Claims Head Difference Amount</td>
 <td>
 <asp:Label ID="LblCHDifference" runat="server" CssClass="greencontent"></asp:Label>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Claims Head Remarks
 </td>
 <td colspan="3" >
 <asp:Label ID="TxtClaimHeadRem" runat="server"></asp:Label>
 </td>
 </tr> 
 </table>
 </td>
 </tr>
 
 <tr id="TR_CMO_HEAD" runat="server" visible="false">
 <td colspan="4">
 <table style="width:100%"> 
 <tr>
 <td colspan="4" class="gridheader" ><asp:Label runat="server" ID="LblcmoheadH" ></asp:Label>
</td>
 </tr>
 
<tr runat="server" id="TR73" class="blueContentbold" >
<td class="contentField"><asp:Label ID="lblApprvedCommiteeAmnt" runat="server" Text="Committee Approved Amount" ></asp:Label></td>
<td colspan="3">
<asp:UpdatePanel ID ="UpdatePanel6" runat="server" UpdateMode="Conditional">
 <contenttemplate>
<asp:TextBox ID="txtApprvedCommiteeAmnt" runat="server" Text="0" MaxLength="20"></asp:TextBox>
</contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlStatus" /> 
 <asp:asyncPostBackTrigger ControlID="BtnPayerSubmit" /> 
   
 </Triggers>
 </asp:UpdatePanel>
</td>
</tr>

    <tr>
        <td class="contentField" style="width:25%">Approved Amount</td>
         <td style="width:25%">
         <asp:UpdatePanel ID ="UpdatePanel2" runat="server" UpdateMode="Conditional">
         <contenttemplate>
         <asp:TextBox ID="TxtAmount_CH" runat="server" MaxLength="12" onkeyup="return validate(this);" onblur="return validateAmt(this);" ></asp:TextBox>
         </contenttemplate>
         <Triggers>
         <asp:asyncPostBackTrigger ControlID="DdlStatus" /> 
          <asp:asyncPostBackTrigger ControlID="BtnPayerSubmit" />  
         </Triggers>
         </asp:UpdatePanel>
        </td>
        <td class="contentField" style="width:25%">
                <asp:Label runat="server" ID="lblAdditionalPercentageHead"  CssClass="bluecontentbold" Text=""></asp:Label>  
                <asp:Label runat="server" ID="lblAdditionalPercentage"  CssClass="bluecontentbold" Text=""></asp:Label>
                <asp:HiddenField runat="server" ID="lblHospOwnerType"  Value=""></asp:HiddenField>
        </td>
        <td style="width:25%">
             <asp:UpdatePanel ID ="UpdatePanel3" runat="server" UpdateMode="Conditional">
             <contenttemplate>
                     <asp:TextBox runat="server" ID="lblAdditionalAmount" Visible="false"></asp:TextBox>
            </contenttemplate>
             <Triggers>
             <asp:asyncPostBackTrigger ControlID="DdlStatus" /> 
              <asp:asyncPostBackTrigger ControlID="BtnPayerSubmit" />  
             </Triggers>
             </asp:UpdatePanel>
       </td>
    </tr>

 <tr class="contentBack"> 
 <td class="contentField" style="width:25%">
 Final Approved Amount
 </td>
 <td style="width:25%">
 <asp:UpdatePanel ID ="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:TextBox ID="TxtAmount" runat="server" MaxLength="12" ></asp:TextBox>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlStatus" /> 
  <asp:asyncPostBackTrigger ControlID="BtnPayerSubmit" /> 
 
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td class="contentField" style="width:25%">Approved Amount (In Words)</td>
 <td style="width:25%">
<asp:UpdatePanel ID ="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <input type="text" id="TxtAmtWords" runat="server" maxlength="200" style="width:100%" disabled="disabled" />
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlStatus" />  
 </Triggers>
 </asp:UpdatePanel>
<input type="hidden" id="HidTxtAmtWords" runat="server" />
 </td>
 </tr> 
<tr>
 <td class="contentField"><asp:Label runat="server" ID="LblCMOHeadStaus"  ></asp:Label>
 <sup>*</sup></td>
 <td >
 <asp:DropDownList ID="DdlStatus" runat="server" CssClass="content"  OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged" AutoPostBack="true">
 </asp:DropDownList> 
 </td>
 <td class="contentField">
  <asp:Label ID="LabeLblCHCMODiffAmount_H" runat="server" ></asp:Label>
</td>
 <td >
 <asp:Label ID="LabeLblCHCMODiffAmount" runat="server" CssClass="greencontent"></asp:Label>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField"><asp:Label runat="server" ID="LblCMOHeadRemarks" ></asp:Label> 
 </td>
 <td colspan="3" >
 <asp:UpdatePanel ID ="updPR" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:TextBox ID="TxtRemarks" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="4" Width="98%"></asp:TextBox>
 </contenttemplate>
 <Triggers>
 
 <asp:asyncPostBackTrigger ControlID="DdlStatus" /> 
  <asp:asyncPostBackTrigger ControlID="BtnPayerSubmit" /> 
  
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr> 
 </table>
 </td>
 </tr> 
 </table>
 <asp:Button id="BtnSubmit" runat="server" CssClass="formbutton" Text="Re-Submit" Visible="false" OnClick="BtnSubmit_click" Width="120px"></asp:Button>
<asp:Button id="BtnPayerSubmit" runat="server" CssClass="formbutton" Text="Submit" Visible="false"  Width="120px" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click"></asp:Button>
&nbsp; <asp:Button ID="BtnFieldVisit" Visible="false" runat="server" Text="Field Doctor Visit" CssClass="formbutton" OnClientClick="return ShowFieldVisit();" /> 
 &nbsp; <asp:Button ID="btnM_and_M" runat="server" Text="Move To M&M" CssClass="formbutton" OnClientClick="return ShowM_and_M();" Visible="false" />
 &nbsp; <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" OnClick="BtnUnlock_Click" />
 &nbsp;  <a href="#" id="a_scorecard" runat="server" onclick="return loadValidationRule();" visible="false">Auto Adjudication Assessment ScoreCard   </a>

 
 <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width:300px" CssClass="modalPopup"> 
 <div class="headerContent1"> 
 Policy Card Data 
 </div>
 <br /> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView ID="GridCardData" runat="server" Width="95%" CssClass="content"
 AutoGenerateColumns="False" >
 <HeaderStyle CssClass="gridheader" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <RowStyle HorizontalAlign="Center" />
 <Columns>
 <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank"/>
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

<asp:Panel ID="PanelFieldVisit" runat="server" Style="display: none; width:700px;" CssClass="modalPopup"> 
 <div class="headerContent1"> 
 Field Doctor Visit
 </div>
 <br />  
 <table class="content" style="width:100%">
 <tr>
 <td  class="contentField" style="width:22%">Assigned Field Doctor<sup>*</sup></td>
 <td><asp:DropDownList ID="DdlFieldDoc" runat="server"> </asp:DropDownList></td>
 </tr>
 <tr>
 <td class="contentField">Remarks<sup>*</sup></td>
 <td><asp:TextBox id="TxtFieldRemarks" runat="server" MaxLength="1000" Width="100%"></asp:TextBox> </td>
 </tr>
 </table>
 
   <br />
 <input type="hidden" id="Hidden1" runat="server" />
 <div style="text-align: center;"> 
 <asp:Button Text="Submit" runat="server" ID="BtnSubmitVisit" CssClass="formbutton" OnClientClick="return ValidateFieldDoc()"  OnClick="BtnSubmitVisit_Click" /> &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MPE2"  RepositionMode="None" 
 PopupControlID="PanelFieldVisit" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelFieldVisit" /> 

  <asp:Panel ID="PanelM_and_M" runat="server" Style="display: none; width:700px;" CssClass="modalPopup"> 
 <div class="headerContent1"> 
  M & M Details
 </div>
 <br />  
 <table class="content" style="width:100%">
 <tr>
 <td class="contentField">Remarks<sup>*</sup></td>
 <td><asp:TextBox id="txtM_and_M_Remarks" runat="server" MaxLength="2000" Width="98%" TextMode="MultiLine"></asp:TextBox> </td>
 </tr>
 </table>
 
   <br />
 <input type="hidden" id="Hidden2" runat="server" />
 <div style="text-align: center;"> 
 <asp:Button Text="Submit" runat="server" ID="btnMM_Submit" CssClass="formbutton" OnClientClick="return ValidateMoveTo_MM();" OnClick="btnMM_Submit_Click" /> &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="btnMM_Cancel" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden2" BehaviorID="MPE3"  RepositionMode="None" 
 PopupControlID="PanelM_and_M" CancelControlID="btnMM_Cancel" PopupDragHandleControlID="PanelM_and_M" /> 

        <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="contentField">Enrolment Type is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" style="display:none" />             
			<input  type="hidden" id="hidenrolled" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="hidenrolled" BehaviorID="MPE5" RepositionMode="None"
        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

     <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Aadhaar Seeding
        </div>
        <br />
        <span class="contentField">Aadhaar Seeding is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="formbutton"  OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click"/>
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="formbutton" OnClick="btnSaveNo_AadhaarSeeding_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="formbutton" style="display:none" />             
            <input type="hidden" id="Hidden5" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
        PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />

 </form>
</body>
</html>
