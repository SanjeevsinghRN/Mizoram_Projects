<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPAClaimsDetails.aspx.cs" Inherits="PPN_TPA_UI_TPAclaimsDetails" Title=" " EnableEventValidation="false"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script language="javascript" type="text/javascript">
 function validate(thisObject) 
 {
 var input = thisObject.value;
 
 if (input.length == 0) 
 {
 alert ('Please Enter Approved amount');
 document.myform.textver.value = "";
 return true;
 }
 else
 {
 convert(input); 
 }
 }

 function d1(x) 
 { 
 switch(x) 
 {
 case '0': n= ""; break;
 case '1': n= " One "; break;
 case '2': n= " Two "; break;
 case '3': n= " Three "; break;
 case '4': n= " Four "; break;
 case '5': n= " Five "; break;
 case '6': n= " Six "; break;
 case '7': n= " Seven "; break;
 case '8': n= " Eight "; break;
 case '9': n= " Nine "; break;
 default: n = "Not a Number";
 }
 return n;
 }

 function d2(x) 
 { 
 switch(x) 
 {
 case '0': n= ""; break;
 case '1': n= ""; break;
 case '2': n= " Twenty "; break;
 case '3': n= " Thirty "; break;
 case '4': n= " Forty "; break;
 case '5': n= " Fifty "; break;
 case '6': n= " Sixty "; break;
 case '7': n= " Seventy "; break;
 case '8': n= " Eighty "; break;
 case '9': n= " Ninety "; break;
 default: n = "Not a Number";
 }
 return n;
 }

 function d3(x) 
 { 
 switch(x) 
 {
 case '0': n= " Ten "; break;
 case '1': n= " Eleven "; break;
 case '2': n= " Twelve "; break;
 case '3': n= " Thirteen "; break;
 case '4': n= " Fourteen "; break;
 case '5': n= " Fifteen "; break;
 case '6': n= " Sixteen "; break;
 case '7': n= " Seventeen "; break;
 case '8': n= " Eighteen "; break;
 case '9': n= " Nineteen "; break;
 default: n= "Not a Number";
 }
 return n;
 }

 function convert(input) 
 {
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
 
 for (i = 0; i < inputlength; i++) 
 {
 
 digit[inputlength - i] = input.charAt(i)
 };
 
 store = new Array(9); // store output
 
 for (i = 0; i < inputlength; i++) 
 {
 x= inputlength - i;
 switch (x) 
 { 
 case x=9: d1(digit[x]); store[x] = n; break;
 case x=8: if (digit[x] == "1") {teen3 = "yes"}
 else {teen3 = ""}; d2(digit[x]); store[x] = n; break;
 case x=7: if (teen3 == "yes") {teen3 = ""; d3(digit[x])}
 else {d1(digit[x])}; store[x] = n; break;
 case x=6: d1(digit[x]); store[x] = n; break;
 case x=5: if (digit[x] == "1") {teen2 = "yes"}
 else {teen2 = ""}; d2(digit[x]); store[x] = n; break;
 case x=4: if (teen2 == "yes") {teen2 = ""; d3(digit[x])} 
 else {d1(digit[x])}; store[x] = n; break;
 case x=3: d1(digit[x]); store[x] = n; break;
 case x=2: if (digit[x] == "1") {teen1 = "yes"}
 else {teen1 = ""}; d2(digit[x]); store[x] = n; break;
 case x=1: if (teen1 == "yes") {teen1 = "";d3(digit[x])} 
 else {d1(digit[x])}; store[x] = n; break;
 }
 
 if (store[x] == "Not a Number"){invalidNum = "yes"};
 
 switch (inputlength)
 {
 case 1: store[2] = "";
 case 2: store[3] = "";
 case 3: store[4] = "";
 case 4: store[5] = "";
 case 5: store[6] = "";
 case 6: store[7] = "";
 case 7: store[8] = "";
 case 8: store[9] = "";
 }
 
 if (store[9] != "") { a1 =" Hundred, "} else {a1 = ""};
 if ((store[9] != "")||(store[8] != "")||(store[7] != ""))
 { a2 =" Million, "} else {a2 = ""};
 if (store[6] != "") { a3 =" Hundred "} else {a3 = ""};
 if ((store[6] != "")||(store[5] != "")||(store[4] != ""))
 { a4 =" Thousand, "} else {a4 = ""};
 if (store[3] != "") { a5 =" Hundred "} else {a5 = ""};
 }

 if (invalidNum == "yes"){numName = "Invalid Input"}
 else 
 {
 numName = store[9] + a1 + store[8] + store[7] 
 + a2 + store[6] + a3 + store[5] + store[4] 
 + a4 + store[3] + a5 + store[2] + store[1];
 }
 
 store[1] = ""; store[2] = ""; store[3] = ""; 
 store[4] = ""; store[5] = ""; store[6] = "";
 store[7] = ""; store[8] = ""; store[9] = "";
 if (numName == ""){numName = "Zero"};
 //document.myform.textver.value = numName+" Only";
 document.getElementById('<%=txtappinwords.ClientID%>').value = numName + " Only";
 //document.getElementById('textver').value = numName + " Only";
 //alert(numName);
 return true;
 }

function validateRemarks()
{
 if(document.getElementById('<%=TxtValidation.ClientID %>').value.length<5)
 {
 alert("Please Enter Claims Validation Remarks !!");
 document.getElementById('<%=TxtValidation.ClientID %>').focus(); 
 return false;
 } 
}
function ValidateClaimSub()
{
 var status=document.getElementById('<%=ddlstatus.ClientID %>').value;
 if(status=="Select Status")
 {
 alert("Please Select Status !!");
 document.getElementById('<%=ddlstatus.ClientID %>').focus();
 return false;
 } 
 
 if ((status == "2")||(status == "13"))
 { 
 var appamt=document.getElementById('<%=txtappamount.ClientID %>').value;
 if(appamt.length<1)
 {
 alert('Please enter Approved amount !!'); 
 document.getElementById('<%=txtappamount.ClientID %>').focus(); 
 return false; 
 }
 else
 {
 if(parseInt(appamt)<1)
 {
 alert('Approved Amount should be greater than 0 !!'); 
 document.getElementById('<%=txtappamount.ClientID %>').focus(); 
 return false;
 } 
 }
 }
}
function NumValidate(eventRef)
{
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 var returnValue = false;
 if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
   returnValue = true;
 if ( navigator.appName.indexOf('Microsoft') != -1 )
  window.event.returnValue = returnValue;
 return returnValue;
}
 </script>

 <table width="800" oncontextmenu="return false">
 <tr>
 <td abbr="RefID" class="gridheader" >
 <asp:HyperLink ID="HyperLinkRefId" runat="server"  Text="PreAuth Information"></asp:HyperLink>: 
 <asp:Label ID="LBLrefid2" runat="server" ></asp:Label></td>
 </tr>
 
 <tr>
 <td id="RefID" abbr="RefID" class="gridheader" >
 Ref ID:
 <asp:Label ID="LBLRefId" runat="server" Text="RefId"></asp:Label></td>
 </tr>
 <tr>
 <td >
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False">
 <HeaderStyle CssClass="gridheader" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
 DataNavigateUrlFormatString="TPAClaimsHistory.aspx?refno={1}&amp;historyid={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="HOSPCLAIMREQ" HeaderText="Hospital Request" />
 <asp:BoundField DataField="CLAIMRESPSTATUS" HeaderText="Payer Response" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submission Time" />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Approved Amount" />
 </Columns>
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td >
 <table class="content" width="100%" >
 <tr>
 <td class="gridheader" colspan="4">
 Claims Information</td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader" >
 Patient Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="201px">
 Patient Name</td>
 <td width="201px">
 <asp:Label ID="lblpname" runat="server" ></asp:Label></td>
 <td class="contentField" width="201px">
 Age</td>
 <td width="201px">
 <asp:Label ID="lblage" runat="server"></asp:Label>
 
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 <asp:Label ID="lblemployer" runat="server"></asp:Label>
</td>
 <td >
 <asp:Label ID="lblcorporate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Sex</td>
 <td >
 <asp:Label ID="lblsex" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 <asp:Label ID="lblcardholder" runat="server"></asp:Label> 
 </td>
 <td ><asp:Label ID="lblempname" runat="server" ></asp:Label>
 </td>
 <td class="contentField" runat="server" id="TDempId">
 Employee ID</td>
 <td ><asp:Label ID="lblcid" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Payer/CGHS/ECHS</td>
 <td >
 <asp:Label ID="lbltpa" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblrelation" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
  <asp:Label ID="lblcardno" runat="server"></asp:Label>
 </td>
 <td >
 <asp:Label ID="lblpolno" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Patient Payer/CGHS/ECHS ID</td>
 <td >
 <asp:Label ID="lbltpaid" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <asp:Label ID="LBLIPNo" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Preauth Ref No.</td>
 <td >
 <asp:Label ID="lblpreqno" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="lbladdr" runat="server" ></asp:Label></td>
 <td class="contentField" >
 <asp:Label ID="lblcardtype" runat="server"></asp:Label>
 </td>
 <td >
 <asp:Label ID="lblpoltype" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 City</td>
 <td >
 <asp:Label ID="LBLPatientCity" runat="server"></asp:Label></td>
 <td class="contentField" id="TDuhid" runat="server">
 Individual Id No. (UHID)</td>
 <td >
 <asp:Label ID="PatientUHID" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 E-Mail ID</td>
 <td >
 <asp:Label ID="lblmail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Mobile No./Telephone</td>
 <td >
 <asp:Label ID="lblmobile" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Authorization Number</td>
 <td class="bluecontent" >
 <asp:Label ID="LblPreAuth" runat="server"></asp:Label></td>
 <td class="contentField" >
 <asp:Label ID="LblPayerDispensary" runat="server" ></asp:Label>
 </td>
 <td class="bluecontent">
 <asp:Label ID="Lblcghsdisp1" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Card Holder/CGHS/ECHS Member Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Card Holder/Member Name</td>
 <td >
 <asp:Label ID="ConfirmPhNameLB" runat="server"></asp:Label></td>
 <td class="contentField" id="TDuhid1" runat="server">
 Individual Id No. (UHID)</td>
 <td >
 <asp:Label ID="ConfirmUHIDLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="ConfirmPH_AddLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Telephone</td>
 <td >
 <asp:Label ID="ConfirmPhoneLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 City</td>
 <td >
 <asp:Label ID="ConfirmCityLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Email</td>
 <td >
 <asp:Label ID="ConfirmEmailLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Provider Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Provider Name</td>
 <td>
 <asp:Label ID="ConfirmPronameLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Provider Id No. (UPIN / MCI No.):</td>
 <td >
 <asp:Label ID="ConfirmProUhidLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="ConfirmProAddLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Telephone</td>
 <td >
 <asp:Label ID="ConfirmProPhoneLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 City</td>
 <td >
 <asp:Label ID="ConfirmProCityLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Email</td>
 <td >
 <asp:Label ID="ConfirmProEmailLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 State</td>
 <td >
 <asp:Label ID="ConfirmProStateLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Pin Code</td>
 <td >
 <asp:Label ID="ConfirmProPinLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Claims Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Admission Date and Time</td>
 <td >
 <asp:Label ID="ConfirmAddmDateLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Notes</td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Patient Status</td>
 <td >
 <asp:Label ID="ConfirmPatientStatusLB" runat="server" ></asp:Label></td>
 <td colspan="2" rowspan="2">
 <asp:Label ID="ConfirmNotesLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 First Occurence Date</td>
 <td >
 <asp:Label ID="ConfirmFODLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Discharge Date and Time</td>
 <td >
 <asp:Label ID="ConfirmDischargeDate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 </td>
 <td >
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Patient Paid Amount:</td>
 <td >
 <asp:Label ID="ConfirmPaidAmtLB" runat="server" ></asp:Label></td>
 <td class="contentField" >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Principal Diagnosis:</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmPrincipleDiagnoLB" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Other Diagnosis Information:</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmOthDiagnoLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Procedure Code</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmProcedureCodeLB" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="height: 56px" >
 Procedure description</td>
 <td colspan="3" style="height: 56px">
 <asp:Label ID="ConfirmProcDescLB" runat="server" ></asp:Label></td>
 </tr> 
 <tr>
 <td class="contentField" colspan="4">
 <asp:GridView ID="ServiceLineInfoGridView" runat="server" AutoGenerateColumns="False" RowStyle-HorizontalAlign="Left"
 CellPadding="1" Width="100%" CssClass="content" >
 
 <Columns>
 <asp:BoundField DataField="rowcount" HeaderText="S. No." SortExpression="SERVICEDESC" Visible="False" />
 <asp:BoundField DataField="SERVICEDESC" HeaderText="Service Description" SortExpression="SERVICEDESC" >
 <HeaderStyle Width="220px" />
 </asp:BoundField>
 <asp:BoundField DataField="SER_AMOUNT" HeaderText="Amount" SortExpression="SER_AMOUNT" />
 <asp:BoundField DataField="DISCOUNT" HeaderText="Discount" SortExpression="DISCOUNT" />
 <asp:BoundField DataField="NETAMOUNT" HeaderText="Net Amt." SortExpression="NETAMOUNT" />
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Patient Paid Amt." SortExpression="PAIDAMOUNT" />
 <asp:BoundField DataField="BALANCEDUE" HeaderText="Balance Due" SortExpression="BALANCEDUE" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" SortExpression="REMARKS" >
 <HeaderStyle Width="200px" />
 </asp:BoundField> 
 </Columns> 
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 </td>
 </tr> 
 </table>
 </td>
 </tr>
 <tr>
 <td>
 <table width="100%" class="content">
 <tr>
 <td>
 <asp:Button ID="LbDownloadAll" Text="Download Consolidated Claims File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="formbutton" Width="280px"></asp:Button>
     &nbsp; &nbsp; &nbsp; <asp:Button ID="BtnPrintClaims" runat="server" Text="Print Audit and Consolidated Claims File" CssClass="formbutton" Width="280px" OnClick="BtnPrintClaims_OnClick"/>
   <br /> 
 <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="content"
 OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Discharge Summary and Reports" >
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
 </td>
 </tr>
 
 <tr>
 <td >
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
 </td>
 </tr>

 <tr>
 <td >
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
 </td>
 </tr>
 </table>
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
 </td>
 </tr>
 <tr>
 <td colspan="4" >
 <table class="content" style="width:100%">
 <tr>
 <td class="gridheader" colspan="2" >
 Provider Representative</td>
 <td class="gridheader" colspan="2" >
 Policy Holder/Patient/CGHS/ECHS Member</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width: 201px">
 Name</td>
 <td width="201px">
 <asp:Label ID="ConfirmProviderNameLB" runat="server" ></asp:Label></td>
 <td class="contentField" style="width: 201px">
 Name</td>
 <td width="201px">
 <asp:Label ID="ConfirmPhOrPtNameLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" style="width: 100px">
 Date</td>
 <td >
 <asp:Label ID="ConfirmProviderSignLB" runat="server"></asp:Label></td>
 <td class="contentField" style="width: 100px">
 Date</td>
 <td >
 <asp:Label ID="ConfirmHolderSignLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Signature</td>
 <td >
 </td>
 <td class="contentField" >
 Signature</td>
 <td >
 </td>
 </tr>
 </table>
 </td>
 </tr>
 
 <tr>
 <td >
 <table width="100%" class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Processing Time Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" width="201px" >
 Submission Time: 
 </td>
 <td width="201px" >
 <asp:Label ID="lblSubtime" runat="server" ></asp:Label>
 </td> 
 <td class="contentField" width="201px">
 Authorized Time:</td>
 <td width="201px" >
 <asp:Label ID="lblauthtime" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader">
 Payer/CGHS/ECHS Approved Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Claim No. </td>
 <td >
 <asp:TextBox ID="LBLauthNo" runat="server" MaxLength="25" Width="160px"></asp:TextBox></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Approved Amount (INR)
 </td>
 <td >
 <asp:TextBox ID="txtappamount" onkeypress="return NumValidate(event);" onkeyup="return validate(this)" runat="server" BackColor="GhostWhite" Width="160px" MaxLength="14"></asp:TextBox>

 </td>
 <td class="contentField" >
 Approved Amount ( in words )</td>
 <td >
 <input id="txtappinwords" runat="server" type="text" style="width: 200px; background-color:#f8f8ff" maxlength="200" /></td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader">
 CAP Details    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtappamount"
 ErrorMessage="Enter No" ValidationExpression="^[0-9]*$" Font-Size="Smaller">Enter Approved Amount Numbers</asp:RegularExpressionValidator></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent CAP</td>
 <td >
 <input id="txtrrent" runat="server" type="text" maxlength="50" /></td>
 <td class="contentField" >
 Doctor's Fee CAP<br />
 <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
 ControlToValidate="txtdfee" ErrorMessage="Enter No" Font-Size="Smaller" ValidationExpression="^[0-9]*$">Enter Doctor's Fee in Numbers</asp:RegularExpressionValidator></td>
 <td >
 <input id="txtdfee" runat="server" type="text" maxlength="20"/></td>
 </tr>
 <tr>
 <td class="contentField">
 Other CAPs</td>
 <td colspan="3" >
 <input id="txtothers" runat="server" style="width: 100%;" type="text" maxlength="100" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Status<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="ddlstatus" runat="server" CssClass="content">
 </asp:DropDownList><asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField" >
 Approved By</td>
 <td >
 <asp:Label ID="llblappname" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" > Remarks </td>
 <td colspan="3" >
 <textarea id="txtaremarks" runat="server" rows="5" style="width: 100%; background-color:#f8f8ff;"></textarea></td>
 
 </tr>
 <tr id="TR_CGHS_ECHS" runat="server" visible="false">
 <td class="contentField">
 Claims Validation Remarks <a id="aValidation" href="#" runat="server" target="_blank" >Extended Audit Form</a>
 </td>
 <td colspan="3">
 <asp:TextBox id="TxtValidation" runat="server" TextMode="MultiLine" Width="100%" Rows="7" MaxLength="1000" ReadOnly="true"></asp:TextBox>
 <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td align="center" colspan="4" >
 <asp:Button ID="BtnClaimRem" runat="server" Text="Update Validation Remarks" CssClass="formbutton" Visible="false" OnClick="BtnClaimRem_Click" OnClientClick="return validateRemarks();"/>

 <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../../../images/submit.jpg" OnClick="ImageButton1_Click" OnClientClick="return ValidateClaimSub();" /></td>
 
 </tr>
 </table>
 </td>
 </tr>
 </table>
 
 
</asp:Content>

