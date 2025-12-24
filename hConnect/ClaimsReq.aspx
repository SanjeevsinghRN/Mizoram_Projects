<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsReq.aspx.cs" Inherits="CGHS_CGHS_AuthorizationReq" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> MSHCS : Claims Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation.js"></script>
 <script type="text/javascript" language="javascript" src="../ClaimReImbVal.js"></script>


<script type="text/javascript" language="javascript" id="jscal1x">
	document.write(getCalendarStyles());
	var cal1x = new CalendarPopup("testdiv1");
 </script>
 
 <script type="text/javascript" language="javascript">
 
 function EmailIDChk()
 {
 var emailid=document.getElementById('<%=txtmail.ClientID%>').value;
 if(emailid.length>1)
 {
 if(!echeck(emailid))
 { document.getElementById('<%=txtmail.ClientID%>').focus();
 return false;
 }
 }
 }
 
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = ''; 
 var x=400;
 var y=document.body.scrollHeight-100;
 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 

function date1()
{
if(!ValidateFromToDate(document.getElementById('<%=txtFromDate.ClientID%>').value,document.getElementById('<%=txtToDate.ClientID%>').value))
{ document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;}
else
{return true;}
}

function ValidateMinute()
{
 var Min = document.getElementById("<%=TxtMin.ClientID%>").value; 
 if(parseInt(Min)>59)
 {document.getElementById("<%=TxtMin.ClientID%>").value="59";} 
}
function ValidateDate()
 {
 var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 var dt1=document.getElementById('<%=txtToDate.ClientID %>');

 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }
 if(dt1.value.length>0)
 {
 if (isDate1(dt1.value)==false)
 {
	 dt1.focus();
	 return false;
 }
 }
 
 if(document.getElementById('<%=txtlmp.ClientID %>'))
 {
 var dt2=document.getElementById('<%=txtlmp.ClientID %>');
 if(dt2.value.length>0)
 {
 if (isDate1(dt2.value)==false)
 {
	 dt2.focus();
	 return false;
 }
 }
 }
 if(document.getElementById('<%=txtedd.ClientID %>'))
 {
var dt3=document.getElementById('<%=txtedd.ClientID %>');
if(dt3.value.length>0)
 {
 if (isDate1(dt3.value)==false)
 {
	 dt3.focus();
	 return false;
 }
 }
 }
if(document.getElementById('<%=txtinjurydate.ClientID %>'))
 {
 var dt4=document.getElementById('<%=txtinjurydate.ClientID %>');
 if(dt4.value.length>0)
 {
 if (isDate1(dt4.value)==false)
 {
	 dt4.focus();
	 return false;
 }
 }
 }
 return date1();
 }

function ICDSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var icdcode=eventArgs.get_value();
 if(icdcode.length>3)
 { 
 document.getElementById(txtid).value=icdcode; 
 }
 else
 { 
 document.getElementById(txtid).value=icdcode;
 }
}
function HospcodeSelected(source, eventArgs ) 
 {
 var hospcode=eventArgs.get_value();
 if(hospcode.length>3)
 { 
 document.getElementById("HidHospcode").value=hospcode; 
 } 
}
function ClearHospcode() 
 { 
 document.getElementById("HidHospcode").value=""; 
 }

function ShowHideMaternity()
{
 var sex=document.getElementById('<%=ddlsex.ClientID %>').value;

if(sex=="Female")
{
 document.getElementById('TRMAT0').style.display = '';
 document.getElementById('TRMAT1').style.display = '';
 document.getElementById('TRMAT2').style.display = ''; 
 document.getElementById('TRMAT3').style.display = ''; 
}
else
{
 document.getElementById('TRMAT0').style.display = 'none';
 document.getElementById('TRMAT1').style.display = 'none';
 document.getElementById('TRMAT2').style.display = 'none'; 
 document.getElementById('TRMAT3').style.display = 'none'; 
}

} 

 function FinalValidation()
 { 
 
 if(document.getElementById('<%=txtpname.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient Name !!");
 document.getElementById('<%=txtpname.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtage.ClientID %>').value.length<1)
 {
 alert("Please Enter Age !!");
 document.getElementById('<%=txtage.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=DdlPayer.ClientID %>'))
 {
 if(document.getElementById('<%=DdlPayer.ClientID %>').value=="0")
 {
 alert("Please Select Payer/Tpa !!");
 document.getElementById('<%=DdlPayer.ClientID %>').focus();
 return false;
 }
 } 
 if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="0")
 {
 alert("Please Select Zone !!");
 document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
 return false;
 }
 
 if(document.getElementById('<%=txttpaid.ClientID %>').value.length<3)
 {
 alert("Please Enter Payer/TPA ID !!");
 document.getElementById('<%=txttpaid.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtmobile.ClientID %>').value.length<3)
 {
 alert("Please Enter a Valid Mobile No. !!");
 document.getElementById('<%=txtmobile.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtpolno.ClientID %>').value.length<3)
 {
 alert("Please Enter Policy No !!");
 document.getElementById('<%=txtpolno.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtaddr.ClientID %>').value.length<3)
 {
 alert("Please Enter Address !!");
 document.getElementById('<%=txtaddr.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=CityTB.ClientID %>').value.length<3)
 {
 alert("Please Enter City !!");
 document.getElementById('<%=CityTB.ClientID %>').focus();
 return false;
 } 
 
 if(document.getElementById('<%=PostalCodeTB.ClientID %>').value.length<3)
 {
 alert("Please Enter Pincode !!");
 document.getElementById('<%=PostalCodeTB.ClientID %>').focus();
 return false;
 } 
 if((document.getElementById('<%=TxtHospName.ClientID %>').value=="Enter Hospital/Lab/Clinic Name")||(document.getElementById('<%=TxtHospName.ClientID %>').value.length<3))
 {
 alert("Please Enter Hospital/Lab/Clinic Name !!");
 document.getElementById('<%=TxtHospName.ClientID %>').focus();
 return false;
 } 

 if(document.getElementById('<%=txthospcity.ClientID %>').value.length<3)
 {
 alert("Please Enter Hospital/Lab/Clinic Location !!");
 document.getElementById('<%=txthospcity.ClientID %>').focus();
 return false;
 } 
 
 if(document.getElementById('<%=txtailment.ClientID %>').value.length<3)
 {
 alert("Please Enter Admission Ailment !!");
 document.getElementById('<%=txtailment.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtpdiagnosis1.ClientID %>'))
 {
 if(document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length<3)
 {
 alert("Please Enter Provisional Diagnosis !!");
 document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
 return false;
 }
 }
 if(document.getElementById('<%=txtinvest.ClientID %>'))
 {
 if(document.getElementById('<%=txtinvest.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtintensive.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtmedical.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtsmanage.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtprothers.ClientID %>').value.length<3)
 {
 alert("Please Enter Atleast One Proposed Line of Treatment !!"); 
 
 return false;
 }
 }
 } 
 }
 }
 }
 if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<3)
 {
 alert("Please Select Admission/Visit Date/Time!!");
 document.getElementById('<%=txtFromDate.ClientID %>').focus();
 return false;
 }
 
 if(document.getElementById('<%=TxtRoomType.ClientID %>'))
  {
    if(document.getElementById('<%=txtToDate.ClientID %>').value.length<3)
     {
     alert("Please Select Discharge Date !!");
     document.getElementById('<%=txtToDate.ClientID %>').focus();
     return false;
     }
  }
 
 if(document.getElementById('<%=TxtRoomType.ClientID %>'))
 {
 if(document.getElementById('<%=txtToDate.ClientID %>').value.length<3)
 {
 alert("Please Select Discharge Date !!");
 document.getElementById('<%=txtToDate.ClientID %>').focus();
 return false;
 }
 }
 
if(document.getElementById('<%=TxtRoomType.ClientID %>'))
{
 if(document.getElementById('<%=TxtRoomType.ClientID %>').value.length<1)
 {
 alert("Please Enter Room Type !!");
 document.getElementById('<%=TxtRoomType.ClientID %>').focus();
 return false;
 } 
}
 if(document.getElementById('<%=TxtDocName.ClientID %>').value.length<3)
 {
 alert("Please Enter Doctor Name !!");
 document.getElementById('<%=TxtDocName.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtrrent.ClientID %>'))
 {
 if(document.getElementById('<%=txtrrent.ClientID %>').value.length<3)
 {
 alert("Please Enter Room Rent !!");
 document.getElementById('<%=txtrrent.ClientID %>').focus();
 return false;
 }
 }
 if(document.getElementById('<%=txttcost.ClientID %>').value.length<3)
 {
 alert("Please Enter Treatment Cost !!");
 document.getElementById('<%=txttcost.ClientID %>').focus();
 return false;
 } 
 
 if(!FileExtValidate())
 {
 return false;
 }
 if(!ValidateDate())
 { 
 return false;
 } 
 
 var chklist=document.getElementById('<%=ChkBoxCheckList.ClientID%>').getElementsByTagName('input');
var ischkd=false;
for (var x = 0; x < chklist.length; x++) 
{          
if (chklist[x].checked) 
{ ischkd=true;
 break;
}
} 
if(!ischkd)
 {
    alert("Please Select Enclosed Documents  !!");
    return false;
 }
 
 
 if(document.getElementById('<%=GVUploadedFiles.ClientID %>'))
 { 
 if(!confirm("Have You Upload New Files for Claims Processing?If Yes Click Ok else Cancel"))
 {
 return false
 } 
 }
 else
 {
 var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>");
 isfile=false;
 for(i=0;i<5;i++)
 {
 if(document.getElementById(control[i]))
 {
 if(document.getElementById(control[i]).value.length>3)
 {
 isfile=true;
 break;
 }
 }
 }
 if(!isfile)
 {
 alert("Please Upload Bill/Discharge Summary/Reports/ID details Files for Claims Processing !!");
 return false; 
 }
 }

 document.getElementById('<%=BtnSubmit.ClientID%>').style.display='none';
 onUpdating(); 
 } 
 
 function BtnUploadValidate()
 { 
 if(document.getElementById('<%=File0.ClientID%>').value.length>3)
 {
 if(!FileExtValidate())
 {
 return false;
 }
 }
 else
 {
 alert("Please choose one File !!");
 return false;
 }
 }
function FileExtValidate()
{
 var control=new Array("<%=File0.ClientID%>","<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>");
 return FileExtVal(control);
}
function validate(thisObject) 
{
 var input = thisObject.value;	 
 if(input.length > 0) 
 {
 document.getElementById('<%=Txttcostwords.ClientID%>').value=convert(input);	 
 }
 else
 {
 document.getElementById('<%=Txttcostwords.ClientID%>').value ="";
 }
}

 </script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();ShowHideMaternity();">
<center>
<form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="830px" style="text-align:left" class="content" onmouseover="parent.resizeCaller();">
<tr >
 <td colspan="4" align="center"> <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please Wait...Your Request is Submitting...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" >
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns> 
 <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,refno,claimtype"
 DataNavigateUrlFormatString="ClaimsHistory.aspx?ctype={2}&refno={1}&HID={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="CUS_REQUEST" HeaderText="Request" />
 <asp:BoundField DataField="TPARESPONSE" HeaderText="Payer Response" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
 <asp:BoundField DataField="DATETIME" HeaderText="Submission Time" />
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="approvedby" HeaderText="Processed By" />
 </Columns>
 </asp:GridView>
 </td>
 </tr>
<tr>
<td colspan="4" class="gridheader" >
Patient/Member Information
</td>
</tr>
<tr class="contentBack">
<td class="contentField" style="width:25%" >
Patient Name<sup>*</sup></td>
<td style="width:25%">
<input id="txtpname" style="width: 216px;" type="text" runat="server" maxlength="30" /></td>
<td class="contentField" style="width:25%">
 Employer/Corporate 
</td>
<td style="width:25%">
<input id="txtcorporate" type="text" runat="server" maxlength="50" style="width: 216px;" /></td>
</tr>
<tr>
<td class="contentField" >
Age<sup>*</sup></td>
<td >
<input id="txtage" type="text" runat="server" maxlength="3" style="width: 31px" />
&nbsp;&nbsp;<asp:DropDownList ID="DDlage" runat="server" Width="59px">
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList>&nbsp; &nbsp;&nbsp; <span class="contentField">Sex</span><sup>*</sup>&nbsp;<asp:DropDownList ID="ddlsex" runat="server"
Width="69px">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList></td>
<td class="contentField" >
Employee Name
</td>
<td >
<input id="txtEmpName" style="width: 216px;" type="text" runat="server" maxlength="30" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Payer/TPA/CGHS/ECHS<sup>*</sup></td>
<td >
<asp:DropDownList ID="DdlPayer" runat="server" Width="216px" OnSelectedIndexChanged="DdlPayer_SelectedIndexChanged" AutoPostBack="true" >
</asp:DropDownList> 
 <asp:Label ID="LblPayer" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label>
</td>
<td class="contentField">
 Payer/TPA/ECHS/CGHS Zone<sup>*</sup></td>
<td >
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="216px" >
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlPayer" />
</Triggers>
 </asp:UpdatePanel> 
</td>
</tr>
<tr>
<td class="contentField">
 Payer/TPA/CGHS/ECHS Id <sup>*</sup>
</td>
<td>
<input id="txttpaid" style="width: 216px;" type="text" runat="server" maxlength="30" /></td>
<td class="contentField">
Relation
</td>
<td >
<input id="txtrelation" runat="server" type="text" style="width: 216px;" maxlength="20" /></td>
</tr>
<tr class="contentBack">
<td class="contentField"><asp:Label ID="LblTokenVal" runat="server"></asp:Label> Card Validity
 </td>
<td >
 <asp:TextBox ID="TxtCGHSCardValidity" runat="server" style="width: 216px;" MaxLength="50"></asp:TextBox>
</td>
<td class="contentField" >
Employee ID
</td>
<td >
<input id="txtEmpID" runat="server" type="text" style="width: 216px;" maxlength="20" /></td>
</tr>
<tr>
<td class="contentField" >
Mobile No.<sup>*</sup></td>
<td>
<input id="txtmobile" type="text" runat="server" style="width: 216px;" maxlength="15" /></td>
<td class="contentField" >
</td>
<td ></td>
</tr>
<tr>
<td class="contentField" >
LandLine Phone No.<sup>*</sup></td>
<td>
<input id="TxtPhone" type="text" runat="server" style="width: 216px;" maxlength="15" /></td>
<td class="contentField" >
 Policy/Card Type 
</td>
<td >
 <asp:TextBox ID="txtcardtype" runat="server" Width="216px" MaxLength="30"></asp:TextBox></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Patient IP No.</td>
 <td >
 <input id="TXTIPNum" style="width: 216px;" type="text" runat="server" maxlength="30" /></td>
<td class="contentField" >
 Policy/Card No. <sup>*</sup> </td>
<td >
<input id="txtpolno" runat="server" type="text" style="width: 216px;" maxlength="30" /></td>
</tr>
 
<tr>
<td class="contentField">
Address<sup>*</sup></td>
<td>
<textarea id="txtaddr" runat="server" rows="2" style="width: 216px; height: 48px"></textarea></td>
<td class="contentField" >
E-Mail</td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 216px;" maxlength="50" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
City<sup>*</sup></td>
<td >
<asp:TextBox ID="CityTB" runat="server" Width="216px" MaxLength="30"></asp:TextBox></td>
<td class="contentField" >
Postal Code<sup>*</sup></td>
<td >
<asp:TextBox ID="PostalCodeTB" runat="server" Width="216px" MaxLength="10"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField" >
Country</td>
<td >
<asp:TextBox ID="CountryTB" runat="server" Width="216px" MaxLength="30"></asp:TextBox></td>
<td class="contentField" >
 Insurance Company </td>
 <td >
 <asp:DropDownList ID="DdlInsComp" runat="server" Width="216px">
 </asp:DropDownList>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Hospital/Lab/Clinic Name<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TxtHospName" runat="server" style="width:216px;" MaxLength="50"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtHospName" WatermarkText="Enter Hospital/Lab/Clinic Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListHospital" ServicePath="Hospdc.asmx" TargetControlID="TxtHospName" OnClientItemSelected ="HospcodeSelected"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
 </td>
 <td class="contentField">
 Hospital/Lab/Clinic Phone No.
 </td>
 <td>
 <asp:TextBox ID="TxtProviderPhone" runat="server" style="width:216px;" MaxLength="15"></asp:TextBox>
 </td>
 </tr>
<tr>
<td class="contentField" >
 Hospital/Lab/Clinic Address</td>
<td >
<asp:TextBox ID="txthospadd" runat="server" Width="216px" MaxLength="100"></asp:TextBox></td>
<td class="contentField" >
 Hospital/Lab/Clinic City<sup>*</sup> </td>
 <td > <asp:TextBox ID="txthospcity" runat="server" Width="216px" MaxLength="30"></asp:TextBox>
 </td> 
</tr>

<tr class="contentBack">
<td class="contentField" >
 Hospital/Lab/Clinic Reg. No.</td>
<td >
<asp:TextBox ID="TxtHospRegno" runat="server" Width="216px" MaxLength="50"></asp:TextBox></td>
<td class="contentField" >
 Hospital/Lab/Clinic Size (No. of Beds)</td>
 <td > <asp:TextBox ID="TxtHospSize" runat="server" Width="216px" MaxLength="50"></asp:TextBox>
 </td> 
</tr>
<tr >
<td class="contentField" >
 Customer's Bank Name</td>
<td >
<asp:TextBox ID="txtbankname" runat="server" Width="216px" MaxLength="50"></asp:TextBox></td>
<td class="contentField" >
 Bank MICR Code </td>
 <td > <asp:TextBox ID="txtbankmicr" runat="server" Width="216px" MaxLength="10"></asp:TextBox>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Customer Bank A/C No.</td>
 <td>
 <asp:TextBox ID="txtbankac" runat="server" style="width:216px;" MaxLength="30"></asp:TextBox>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:TextBox ID="txtbankcity" runat="server" style="width:216px;" MaxLength="30"></asp:TextBox>
 </td>
 </tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission Ailment/Visit Purpose<sup>*</sup>
</td>
<td colspan="3">
<input id="txtailment" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
</tr>
<tr  id="TRVisitType" runat="server" visible="false">
<td class="contentField">
 Visit Type<sup>*</sup>
</td>
<td colspan="3">
    <asp:RadioButtonList ID="RdoVisitType" runat="server" RepeatDirection="Horizontal">
    <asp:ListItem  Value="0" Text="Pre-Hospitalization" Selected="true"></asp:ListItem>
    <asp:ListItem  Value="1" Text="Post-Hospitalization"></asp:ListItem>
    </asp:RadioButtonList>
</td>
</tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical History
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
Duration of Present Ailment
</td>
<td colspan="3">
 <input id="txtdofpail" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr>
<td class="contentField">
Earlier History of Present Ailment
</td>
<td colspan="3">
 <input id="txtehistory" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr class="contentBack">
<td class="contentField">
Relevant Clinical Findings
</td>
<td colspan="3">
 <input id="txtcfinding" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr>
 <td class="contentField">
 Whether Present Ailment is a Complication of any Chronic/
 Pre-Existing Disease/
 Operation
 </td>
 <td colspan="3">
 <asp:RadioButtonList ID="rbPredis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True" >Not Mentioned</asp:ListItem>
 </asp:RadioButtonList> 
 <asp:TextBox ID="TxtComplication" runat="server" MaxLength="300" Width="60%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
 TargetControlID="TxtComplication"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
<tr class="gridheader" id="TR_provdiag" runat="server">
 <td colspan="3" >
 Provisional Diagnosis<sup>*</sup>
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag1" runat="server">
<td colspan="3" >
 <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="500"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD1" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
 TargetControlID="TxtICD1" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="gridheader" id="TR_provdiag2" runat="server">
 <td colspan="3" >
 Differential Diagnosis
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag3" runat="server">
<td colspan="3">
<asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="500"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD2" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
 TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>

<tr class="gridheader" id="TR_TreatmentLine" runat="server">
 <td colspan="3" >
Line of Treatment<sup>*</sup>
 </td>
 <td>CPT Code</td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine1" runat="server">
<td class="contentField">
 Investigations
</td>
<td colspan="2">
<input id="txtinvest" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT1" runat="server" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
 TargetControlID="TxtCPT1" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_TreatmentLine2" runat="server">
<td class="contentField">
 Intensive Care
</td>
<td colspan="2">
<input id="txtintensive" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT2" runat="server" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
 TargetControlID="TxtCPT2" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine3" runat="server">
<td class="contentField">
 Medical Management
</td>
<td colspan="2">
<input id="txtmedical" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT3" runat="server" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
 TargetControlID="TxtCPT3" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_TreatmentLine4" runat="server">
<td class="contentField">
 Surgical Management
</td>
<td colspan="2">
<input id="txtsmanage" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td> <asp:TextBox ID="TxtCPT4" runat="server" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
 TargetControlID="TxtCPT4" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine5" runat="server">
<td class="contentField">
 Other Treatments
</td>
<td colspan="2">
<input id="txtprothers" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT5" runat="server" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
 TargetControlID="TxtCPT5" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_ClinicalFind" runat="server">
 <td class="gridheader" colspan="4" >
 Clinical Findings</td>
 </tr>
 <tr class="contentBack" id="TR_BP" runat="server">
 <td class="contentField" >
 B.P.<asp:TextBox ID="txtBP" runat="server" MaxLength="15"></asp:TextBox></td>
 <td class="contentField" style="width: 200px" >
 C.V.S.<asp:TextBox ID="txtCVS" runat="server" MaxLength="15"></asp:TextBox></td>
 <td class="contentField" >
 P.A.<asp:TextBox ID="txtPA" runat="server" MaxLength="15"></asp:TextBox></td>
 <td class="contentField" >
 R.S.
 <asp:TextBox ID="txtRS" runat="server" MaxLength="15"></asp:TextBox></td>
 </tr>
 <tr class="gridheader" id="TR_Pre" runat="server">
 <td colspan="2" >
 Pre-Existing Diseases</td>
 <td colspan="2"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack" id="TR_Pre1" runat="server">
 <td class="contentField" >
 Hyper Tension</td>
 <td >
 <asp:RadioButtonList ID="rbHT" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtHT" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="txtHT"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre2" runat="server">
 <td class="contentField" >
 Diabetic</td>
 <td >
 <asp:RadioButtonList ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre3" runat="server">
 <td class="contentField" >
 Heart</td>
 <td >
 <asp:RadioButtonList ID="rbHeart" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtHeart" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre4" runat="server">
 <td class="contentField" >
 COPD</td>
 <td >
 <asp:RadioButtonList ID="rbCOPD" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtcopd" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre5" runat="server">
 <td class="contentField" >
 S.T.D.</td>
 <td >
 <asp:RadioButtonList ID="rbSTD" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtstd" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre6" runat="server">
 <td class="contentField" >
 Bronchail Asthama</td>
 <td >
 <asp:RadioButtonList ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtAsthama" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre7" runat="server">
 <td class="contentField" >
 Other Diseases</td>
 <td >
 <asp:RadioButtonList ID="rbDiseases" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiseases" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader">&nbsp;</td>
 </tr>
 <tr>
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 <td >
 <asp:RadioButtonList ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="300" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TRMAT0">
 <td class="gridheader" colspan="4">
 Maternity Details</td>
 </tr> 
 <tr class="contentBack" id="TRMAT1">
 <td class="contentField">
G&nbsp;
 <input id="txtg" runat="server" maxlength="10" style="width: 69px" type="text" />
 </td>
 <td class="contentField" >
 P
 <input id="txtp" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 <td class="contentField" >
 L
 <input id="txtl" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 <td class="contentField" >
 A
 <input id="txta" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 </tr>
 <tr id="TRMAT2">
 <td class="contentField" >
 LMP(Last Menstrual Period)</td>
 <td >
 <input id="txtlmp" runat="server" maxlength="10" type="text"  /> <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=txtlmp.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>
 <td class="contentField" >
EDD (Expected Delivery Date)</td>
 <td >
 <input id="txtedd" runat="server" maxlength="10" type="text" /> <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtedd.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>
 </tr>
 <tr class="contentBack" id="TRMAT3">
 <td class="contentField" >
Expected</td>
 <td >
 <asp:DropDownList ID="ddlexpected" runat="server" EnableViewState="true" >
 <asp:ListItem></asp:ListItem>
 <asp:ListItem Value="02">Normal</asp:ListItem>
 <asp:ListItem Value="01">LCS</asp:ListItem>
 </asp:DropDownList></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 In case of Accident</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Cause of Injury</td>
 <td >
 <textarea id="txtinjuri" runat="server" rows="4" style="width: 96%"></textarea></td>
 <td class="contentField" >
 Date of Accident 
 </td>
 <td >
 <asp:TextBox ID="txtinjurydate" MaxLength="10" runat="server"></asp:TextBox>
 <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 F.I.R/M.L.C/ Doc Certificate </td>
 <td >
<asp:RadioButtonList ID="rbDocCer" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td></td>
 <td></td>
 </tr>
<tr>
 <td class="gridheader" colspan="4" >
 Hospital/Lab/Clinic Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission/Visit Date/Time<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a><DIV id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></DIV> 
<asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
 <asp:ListItem>1</asp:ListItem>
 <asp:ListItem>2</asp:ListItem>
 <asp:ListItem>3</asp:ListItem>
 <asp:ListItem>4</asp:ListItem>
 <asp:ListItem>5</asp:ListItem>
 <asp:ListItem>6</asp:ListItem>
 <asp:ListItem>7</asp:ListItem>
 <asp:ListItem>8</asp:ListItem>
 <asp:ListItem>9</asp:ListItem>
 <asp:ListItem>10</asp:ListItem>
 <asp:ListItem>11</asp:ListItem>
 <asp:ListItem>12</asp:ListItem>
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
<td class="contentField">
Discharge Date/Time<sup>*</sup>
</td>
<td>
<input id="txtToDate" runat="server" style="width:65px" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
<a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
<asp:DropDownList id="DdlHour1" runat="server" CssClass="content" >
 <asp:ListItem>1</asp:ListItem>
 <asp:ListItem>2</asp:ListItem>
 <asp:ListItem>3</asp:ListItem>
 <asp:ListItem>4</asp:ListItem>
 <asp:ListItem>5</asp:ListItem>
 <asp:ListItem>6</asp:ListItem>
 <asp:ListItem>7</asp:ListItem>
 <asp:ListItem>8</asp:ListItem>
 <asp:ListItem>9</asp:ListItem>
 <asp:ListItem>10</asp:ListItem>
 <asp:ListItem>11</asp:ListItem>
 <asp:ListItem>12</asp:ListItem>
 </asp:DropDownList><asp:TextBox ID="TxtMin1" MaxLength="2" Text="0" runat="server" CssClass="content" ></asp:TextBox><asp:DropDownList id="DdlAMPM1" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1" runat="server" Step="1" TargetControlID="TxtMin1" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 
</td>
</tr>
<tr id="TR_Roomtype" runat="server">
<td class="contentField">
Room/Ward Type<sup>*</sup>
</td>
<td>
<input id="TxtRoomType" runat="server" style="width: 96%" type="text" maxlength="20" />
</td>
<td class="contentField">
Room No./Bed No.
</td>
<td>
 <asp:TextBox ID="TxtRoomNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox>/<asp:TextBox ID="TxtBedNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox> 
</td>
</tr>

<tr class="contentBack">
 <td class="contentField">
 Treating Doctor (Dr.)<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TxtDocName" runat="server" Width="96%" MaxLength="30"></asp:TextBox></td>
 <td class="contentField" >
 Doctor fees</td>
 <td >
 <input id="txtdfee" type="text" runat="server" style="width: 96%" maxlength="10" />
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Doctor's Phone No.</td>
 <td >
 <input id="txtdphone" type="text" runat="server" style="width: 96%" maxlength="15" /></td>
 <td class="contentField" >
 Doctor Registration No.</td>
 <td >
 <input id="txtregno" type="text" runat="server" style="width: 96%" maxlength="20" /></td>
 </tr> 
 <tr class="contentBack"  id="TR_SurgeonFee" runat="server">
 <td class="contentField" >
 Surgeon Fees</td>
 <td >
 <asp:TextBox ID="TxtSurgeonFees" runat="server" MaxLength="10" Width="96%" ></asp:TextBox></td>
 <td class="contentField" >
 Nursing Charges</td>
 <td >
 <asp:TextBox ID="TxtNursCharge" runat="server" MaxLength="10" Width="96%" ></asp:TextBox></td>
 </tr> 
 <tr id="TR_Implant" runat="server">
 <td class="contentField" >
 Implant Name</td>
 <td >
 <asp:TextBox ID="TxtImplantName" runat="server" MaxLength="50" Width="96%" ></asp:TextBox></td>
 <td class="contentField" >Implant Charges
 </td>
 <td ><asp:TextBox ID="TxtImplantCharge" runat="server" MaxLength="100" Width="96%" ></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR_Roomrent" runat="server">
 <td class="contentField" >
 Room Rent<sup>*</sup>
 </td>
 <td >
 <input id="txtrrent" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 <td class="contentField" >
 Duration of Stay (in Days)</td>
 <td >
 <input id="txtdurstay" type="text" runat="server" style="width: 96%" maxlength="20" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Medicine &amp; Consumables Cost</td>
 <td >
 <input id="txtmedicine" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td >
 <input id="txticharge" type="text" runat="server" style="width: 96%" maxlength="10" />
 </td>
 </tr>
 <tr id="TR_OTCharge" runat="server">
 <td class="contentField" >
 OT Charges</td>
 <td >
 <input id="TxtOTcharge" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 <td class="contentField" >
 ICU Charges</td>
 <td >
 <input id="TxtICUCharge" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 </tr>
 
 <tr >
 <td class="contentField" >
 Surgical Expenses</td>
 <td >
 <input id="txtexpen" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 <td class="contentField" >
 Other Charges</td>
 <td >
 <input id="txtothers" type="text" runat="server" style="width: 96%" maxlength="10" /></td>
 </tr>
<tr id="TR_Packagerate" runat="server" visible="false" >
<td class="contentField" >
 Package and Rate</td>
<td colspan="3" >
<asp:TextBox ID="TxtPackage" runat="server" style="width:63%" MaxLength="100"></asp:TextBox>
<asp:TextBox ID="TxtPackageRate" runat="server" MaxLength="10"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtPackageRate" WatermarkText="Enter Rate(INR)" WatermarkCssClass="watermarked" />
<asp:DropDownList ID="DdlPackageRate" runat="server" Width="100px" EnableViewState="true" />
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoCompleteBehavior" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate" />
<input type="hidden" runat="server" id="TxtHidRebind" />
 </td>
 </tr>
 <tr class="contentBack" valign="top" >
 <td class="contentField" >
 Treatment Cost<sup>*</sup></td>
 <td >
 <input id="txttcost" onkeyup="return validate(this)" type="text" runat="server" style="width: 96%" maxlength="15" /></td>
 <td class="contentField" >
 Cost (In Words)</td>
 <td >
 <asp:TextBox ID="Txttcostwords" runat="server" Width="200px" EnableViewState="true" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Case Sheet/Remarks</td>
 <td colspan="3">
 <textarea id="txtcasheet" style="width: 96%;" runat="server" rows="5"></textarea></td>
 </tr>
<tr class="gridheader1" id="TR_FileHeaderRow" runat="server">
 <td colspan="2" >
 Upload Bills/Discharge Summary/Reports/Policy/ID (Scanned PDF files)
 </td>
 <td colspan="2">
 Remarks
</td>
</tr>
<tr class="contentBack" id="TR_File1" runat="server">
<td colspan="2" >
 <asp:FileUpload ID="File1" runat="server" />
</td>
<td colspan="2">
 <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr id="TR_File2" runat="server">
<td colspan="2">
<asp:FileUpload ID="File2" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr class="contentBack" id="TR_File3" runat="server">
<td colspan="2">
<asp:FileUpload ID="File3" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr id="TR_File4" runat="server">
<td colspan="2">
<asp:FileUpload ID="File4" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr class="contentBack" id="TR_File5" runat="server">
<td colspan="2">
<asp:FileUpload ID="File5" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr id="TR_AddNewFile" runat="server" visible="false">
 <td colspan="4">
 <asp:GridView ID="GVUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%" OnSelectedIndexChanged="GridViewFiles_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>

 <br />
&nbsp;
 <asp:FileUpload ID="File0" runat="server" />
 &nbsp;
 <asp:TextBox ID="txtremark0" runat="server" MaxLength="150" Width="60%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtremark0" WatermarkText="Enter File Related Remarks" WatermarkCssClass="watermarked" />
<br />
 &nbsp; <asp:Button ID="BtnUpload" runat="server" Text="Upload New File" CssClass="formbutton" Width="120px" OnClick="BtnUpload_Click"/>
  

 </td>
 </tr>
 
 <tr class="gridheader1">
 <td colspan="4" >
 Enclosed Documents
 </td> 
</tr>
<tr>
 <td colspan="4" class="contentField">
     <asp:CheckBoxList ID="ChkBoxCheckList" runat="server"  RepeatDirection="Horizontal">
     <asp:ListItem Text="Bills" Selected="True"/> 
     <asp:ListItem Text="Discharge Summary"/>
     <asp:ListItem Text="Investigation Reports"/>     
     <asp:ListItem Text="Policy/ID"/>
     <asp:ListItem Text="Implants Bill"/>
     <asp:ListItem Text="Pharmacy Bills"/>
     <asp:ListItem Text="FIR/MLC"/>
     </asp:CheckBoxList>
 </td> 
</tr>
 
 <tr id="TR_BtnSubmit" runat="server">
 <td colspan="4" align="center"> 
  <asp:Label ID="LblCancelRem" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <div id="DivTPARes" runat="server" style="width:100%" visible="false">
 <table style="width:100%; text-align:left"  class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Payer Approved Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Claims No.</td>
 <td >
 <asp:Label ID="lblClaimNum" runat="server" ></asp:Label></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Approved Amount</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblClaimappamt" runat="server" ></asp:Label></td>
 <td class="contentField">Amount In Words</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblClaimamtinwords" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent CAP</td>
 <td >
 <asp:Label ID="lblClaimroomrent" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor's Fee CAP</td>
 <td >
 <asp:Label ID="lbldoctorsfee" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Other CAPs</td>
 <td colspan="3">
 <asp:Label ID="lblclaimothers" runat="server" ></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Claim Status</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblClaimStatus" runat="server" ></asp:Label></td>
 <td class="contentField" >Approved By</td>
 <td >
 <asp:Label ID="lblClaimapprovedBy" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Payer Remarks</td>
 <td colspan="3" style="height: 60px" >
 <asp:Label ID="lblClaimremarks" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </div>
 <br />
 <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click" />
 &nbsp; &nbsp; &nbsp; &nbsp; 
 <input id="Reset1" type="reset" value="Reset" style="width:120px" class="formbutton" />
 </td>
 </tr>
 
</table>
 </form>
 </center>
</body>
</html>
