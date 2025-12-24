<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_EmergencyPreauthAuditrial.aspx.cs" Inherits="OP_CGHS_OP_EmergencyPreauthAuditrial" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Emergency Preauth Auditrial</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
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
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<div style="width:100%;" class="headerContent">
Emergency Preauth Information: Ref ID: <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink> 
<asp:Label ID="LBLHistoryId" runat="server" ></asp:Label>
</div>
<asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
<HeaderStyle CssClass="gridheader1" />
<AlternatingRowStyle BackColor="GhostWhite" />
<Columns>
<asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
DataNavigateUrlFormatString="OP_EmergencyPreauthAuditrial.aspx?refno={1}&amp;historyid={0}"
HeaderText="History Id" />
<asp:BoundField DataField="SUBMIT_DATE" HeaderText="CREATION Time" />
<asp:BoundField DataField="CREATED_BY" HeaderText="CREATED BY" />
</Columns>
</asp:GridView>
<table width="100%" style="text-align:left;" class="content">
<tr style="width:100%">
<td colspan="4" class="gridheader" >
Patient/Member Information </td>
</tr>
<tr>
<td class="contentField" style="width: 25%">URN No</td>
<td style="width: 25%">
<asp:Label id="lblTPAID" runat="server"   style="width: 85%;"></asp:Label>
</td>
<td class="contentField" style="width: 25%">Ration Card No./Family Card No.</td>
<td style="width: 25%">
<asp:Label id="LblFamilyCardNo" runat="server" style="width: 85%;"></asp:Label>
</td>
</tr>
<%--Karthick Aadhar Card No on 19/01/2015--%>
<tr class="contentBack">
<td style="width:25%" class="contentField">&nbsp;</td>
<td style="width:25%">
    &nbsp;</td>
<td style="width:25%" class="contentField"> <asp:Label id="lblAadharText" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
<td style="width:25%">
<asp:Label id="LblAadharCardNo" runat="server" style="width: 85%;" Visible="false"></asp:Label>
    </td>
</tr>
<tr class="contentBack">
<td style="width:25%" class="contentField">Provider/Hospital <sup>*</sup></td>
<td style="width:25%">
<asp:Label id="lblempdiagnocenter" runat="server" Width="98%"></asp:Label></td>
<td style="width:25%" class="contentField">Payer Zone / Patient District</td>
<td style="width:25%">
<asp:Label ID="lbltpazone" runat="server" Width="98%"></asp:Label>
</td>
</tr>
<tr >
<td id="TR_card" runat="server" colspan="4" style="width:100%">
<table width="100%">
<tr>
<td style="width:25%" class="contentField"><asp:Label ID="Label2" runat="server">Card Type</asp:Label></td>
<td style="width:25%" ><asp:Label ID="LblFamilyCardType" runat="server"></asp:Label></td>
<td style="width:25%" class="contentField" id="TR_family" runat="server"><asp:Label ID="lblFamilyType" runat="server">Family Type</asp:Label></td>
<td style="width:25%" ><asp:Label ID="LblFamilyType1" runat="server"></asp:Label></td>
</tr>
</table>
</td>
</tr>

<tr class="contentBack">
<td class="contentField">Family Head Name
</td>
<td>
<asp:Label ID="LblFamilyHeadName" runat="server"></asp:Label>
</td>
<td class="contentField">Relationship with Family Head</td>
<td><asp:Label ID="LblRelationWithHead" runat="server"></asp:Label></td>
</tr>
<tr>
<td class="contentField">Patient Name<sup>*</sup>
</td>
<td>
<asp:Label ID="LblPatientName" runat="server"></asp:Label>
</td>
<td class="contentField"> Member Caste/Category</td>
<td><asp:Label ID="Lblmastercast" runat="server"></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentField">Date of Birth<sup>*</sup> or</td>
<td><asp:Label ID="LblDateOfBirth" runat="server"></asp:Label>
</td>
<td class="contentField">Age<sup>*</sup></td>
<td ><asp:Label ID="Lblage" runat="server"></asp:Label>
&nbsp;<asp:Label ID="Lblgender1" runat="server" Text="Gender"></asp:Label>
 <asp:Label ID="Lblgender" runat="server"></asp:Label>
</td>
</tr>
<tr>
<td class="contentField">Marital Status</td>
<td><asp:Label ID="LblMaritalStatus" runat="server"></asp:Label> </td>
<td class="contentField">If Patient Has Child </td>
<td><asp:Label ID="LblIsChild" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td colspan="4">
<table style="width:100%"><tr  id="TR_Village_lable" runat="server"  style="width:100%">
<td class="contentField" style="width:25%">Patient Village</td>
<td style="width:25%"><asp:Label ID="LblVillage" runat="server"></asp:Label>
</td>
<td class="contentField" style="width:25%">Patient City/Taluk</td>
<td style="width:25%"><asp:Label ID="LblCityTB" runat="server"></asp:Label>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td class="contentField">Patient District</td>
<td><asp:Label ID="LblDistrict" runat="server"></asp:Label>
</td>
<td class="contentField">Postal Code</td>
<td><asp:Label ID="LblPostalCodeTB" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentField">State</td>
<td><asp:Label ID="LblState" runat="server"></asp:Label>
</td>
<td class="contentField">Country</td>
<td><asp:Label ID="LblCountryTB" runat="server"></asp:Label>
</td>
</tr>
<tr>
<td class="contentField"><asp:Label ID="lblAddress" runat="server" >Address</asp:Label></td>
<td><asp:Label ID="LblAddress1" runat="server"></asp:Label></td>
<td><asp:Label ID="lblAddressLocal" runat="server" CssClass="contentField" Visible="false">Address(Local)</asp:Label></td>
<td><textarea id="txtAddressLocal" runat="server"  rows="2" cols="2" style="font-family:LT-ET-Ramya;width: 98%;"  visible="false"></textarea></td>
</tr>
<tr class="contentBack">
<td class="contentField">Mobile No.</td>
<td><asp:Label ID="LblMobileNo" runat="server"></asp:Label></td>
<td class="contentField">E-Mail</td>
<td><asp:Label ID="LblMail" runat="server"></asp:Label></td>
</tr>
<tr>
<td class="contentField">Card Issue Date</td>
<td>
<asp:Label ID="LblCardIssueDate" runat="server"></asp:Label></td>
<td class="contentField">Insurance Company</td>
<td><asp:Label ID="LblInsurComp" runat="server"></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentField">Reporting Date to Hospital</td>
<td><asp:Label ID="LblDateReportingNWH" runat="server"></asp:Label></td>
<td class="contentField">Patient IP No.</td>
<td><asp:Label ID="LblPatientIPNo" runat="server"></asp:Label></td>
</tr>
<tr>
<td colspan="4" class="gridheader" >Referrer Details</td>
</tr>
<tr>
<td class="contentField">Referrer Type</td>
<td><asp:Label ID="LblReferrer" runat="server"></asp:Label></td>
<td class="contentField">Date of Referal</td>
<td><asp:Label ID="Lblreferaldate" runat="server"></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentField">Referal ID</td>
<td><asp:Label ID="LblReferalId" runat="server"></asp:Label></td>
<td class="contentField">Referal Remarks</td>
<td><asp:Label ID="LblReferrerRemarks" runat="server"></asp:Label></td>
</tr>
<tr>
<td class="gridheader" colspan="4" >
Patient Medical Details 
</td>
</tr>
<tr>
<td class="contentField">
Admission Date/Time<sup>*</sup>
</td>
<td><asp:Label ID="LblFromDate" runat="server"></asp:Label></td>
<td></td>
<td></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
Diagnosis<sup>*</sup>
</td>
<td colspan="3" >
<asp:Label ID="Lblpdiagnosis1" runat="server"></asp:Label></td>
</tr>
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
</table>
</form>
</body>
</html>
