<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthMemberDataUpdate.aspx.cs" Inherits="LabSync_PreAuthMemberDataUpdate" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS : PreAuth Request</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">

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
 
 </script>  
 
 <script type="text/javascript" language="javascript">
function ValidateFileUpload()
{
if(ValidateFileExt()==false)
{
return false;
}
else
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.visibility='hidden';
}
}
 
function ValidateFileExt()
{
 var filename = document.getElementById('<%=FileUpload1.ClientID%>').value; 
if(filename.length>1)
{
 var regexpr=/(.xls|.csv|.XLS|.CSV)$/; 

 if (filename.search(regexpr)==-1) 
 { 
 alert("Only xls or csv Files are Allowed...!!"); 
 return false;
 } 
}
else
{
alert("Please Select an Excel File !!");
return false;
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
 if(document.getElementById('<%=DdlPayer.ClientID %>').value=="0")
 {
 alert("Please Select Payer !!");
 document.getElementById('<%=DdlPayer.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="0")
 {
 alert("Please Select Zone !!");
 document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
 return false;
 }
  
var isempid=false; 
 if(document.getElementById('<%=txttpaid.ClientID %>').value.length<1)
 { 
 if(document.getElementById('<%=txtpolno.ClientID %>').value.length<1)
 { 
 alert("Please Enter Payer Id or Policy/Card No. !!"); 
 document.getElementById('<%=txttpaid.ClientID %>').focus();
 return false;
 }
 else
 {
 if(document.getElementById('<%=txtpolno.ClientID %>').value.length<1)
 { 
 isempid=true;
 } 
 } 
 }
 
 if(isempid)
 {
 if(document.getElementById('<%=txtcorporate.ClientID %>').value.length<1)
 {
 alert("Please Enter Corporate !!");
 document.getElementById('<%=txtcorporate.ClientID %>').focus();
 return false;
 }  
 if(document.getElementById('<%=DdlRelation.ClientID %>').value=="0")
 {
 alert("Please Select Relation !!");
 document.getElementById('<%=DdlRelation.ClientID %>').focus();
 return false;
 } 
 }
 
 if(document.getElementById('<%=DdlWelfareboard.ClientID %>').value=="0")
 {
 alert("Please Select Welfare Board !!");
 document.getElementById('<%=DdlWelfareboard.ClientID %>').focus();
 return false;
 }
 
 if(document.getElementById('<%=DdlDistrict.ClientID %>').value=="0")
 {
 alert("Please Select District !!");
 document.getElementById('<%=DdlDistrict.ClientID %>').focus();
 return false;
 }
   
 document.getElementById('<%=BtnSubmit.ClientID%>').style.visibility='hidden'; 
 onUpdating(); 
 }   
 
function ValidateSearch()
{
if((document.getElementById('<%=Textsearch.ClientID%>').value.length<3)||(document.getElementById('<%=Textsearch.ClientID%>').value=="Enter Ref No."))
 {
  alert("Please Enter a Valid Ref No. !!");
  document.getElementById('<%=Textsearch.ClientID%>').focus();
  return false;
 } 
 else
 {
  return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
 }
}
 
 </script>
</head>

<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <div style="width:100%;" class="headerContent">Preauth Member Data Management Through Excel File
 </div>
 <table style="width:100%" class="content">
 <tr>
 <td style="height:200px" valign="top"> 
 
<br />
<asp:FileUpload ID="FileUpload1" runat="server" onchange="return ValidateFileExt();" /> <asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Upload Member Excel File" OnClientClick="return ValidateFileUpload();" OnClick="BTNUpdate_Click" ></asp:Button>
<br />
<br />
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label>
<br />
<asp:GridView CssClass="content" ID="GridInvalid" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="REFNO" HeaderText="Ref ID"  />
 <asp:BoundField DataField="PNAME" HeaderText="Patient Name" />
 <asp:BoundField DataField="AGE" HeaderText="Age" />
 <asp:BoundField DataField="SEX" HeaderText="Sex" />
 <asp:BoundField DataField="ADDRESS" HeaderText="Address" /> 
 <asp:BoundField DataField="DISTRICT" HeaderText="District" /> 
 </Columns>
 <HeaderStyle CssClass="gridheader" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
</td>
 </tr>
<tr>
<td style="height:200px" valign="top">
 <div style="width:100%;" class="headerContent">Preauth Member Data Management  
 </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return ValidateSearch();" OnClick="Btnsearch_Click"/>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="Textsearch" WatermarkText="Enter Ref No." WatermarkCssClass="watermarked" />
 <br />
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <table width="100%" style="text-align:left" class="content" id="Tab_MemData" visible="false" runat="server">
<tr >
 <td colspan="4" align="center"> 
 <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <asp:Panel ID="Panel1" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please Wait...Your Request is Submitting...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td>
 </tr>
<tr  class="gridheader">
<td colspan="4" >
Patient/Member Information 
</td>
</tr>
<tr class="contentBack">
<td class="contentField" style="width:25%" >
Patient Name<sup>*</sup></td>
<td style="width:25%">
<input id="txtpname" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
<td class="contentField" >
Main Member/Employee Name
</td>
<td >
<input id="txtEmpName" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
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
</asp:DropDownList>&nbsp; &nbsp;&nbsp; 
<span class="contentField">Sex</span><sup>*</sup>&nbsp;
<asp:DropDownList ID="ddlsex" runat="server" Width="69px">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList></td>
<td class="contentField">
Relation
</td>
<td >
<asp:DropDownList ID="DdlRelation" runat="server" Width="98%" ></asp:DropDownList>
</td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Payer<sup>*</sup></td>
<td >
<asp:DropDownList ID="DdlPayer" runat="server" Width="98%"  >
</asp:DropDownList>
</td>
<td class="contentField">
 Payer Zone<sup>*</sup></td>
<td >
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" >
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
 Payer Member Id
</td>
<td>
<input id="txttpaid" style="width: 50%;" type="text" runat="server" maxlength="30" />

</td>
<td class="contentField" >
 Policy/Card No. </td>
<td >
<input id="txtpolno" runat="server" type="text" style="width: 50%;" maxlength="30" />
</td>
</tr>
<tr class="contentBack">
<td class="contentField"><asp:Label ID="LblTokenVal" runat="server"></asp:Label> Card Validity
 </td>
<td >
 <asp:TextBox ID="TxtCGHSCardValidity" runat="server" style="width: 98%;" maxlength="50"></asp:TextBox>
</td>
<td class="contentField" >
 Welfare Board Name/Policy/Card Type<sup>*</sup></td>
<td > 
 <asp:DropDownList ID="DdlWelfareboard" runat="server" Width="98%" CssClass="content" >
</asp:DropDownList>
 </td>

</tr>
<tr>
<td class="contentField" >
Mobile No.</td>
<td >
<input id="txtmobile" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>
<td class="contentField" style="width:25%">
 Employer/Corporate</td>
<td style="width:25%">
<input id="txtcorporate" type="text" runat="server" maxlength="50" style="width: 98%;" /></td>

</tr>
<tr class="contentBack" id="TR_empid" runat="server">
<td></td>
<td></td>
<td class="contentField" >
Employee ID
</td>
<td >
<input id="txtEmpID" runat="server" type="text" style="width: 98%;" maxlength="20" /></td>
</tr>
<tr>
<td class="contentField" >
Member (Caste) Category</td>
<td >
    <asp:DropDownList ID="DdlMembCategory" runat="server"></asp:DropDownList>
</td>
<td class="contentField" style="width:25%">
    Member/Employee Occupation
</td>
<td style="width:25%">
<input id="TxtEmpcategory" type="text" runat="server" maxlength="50" style="width: 98%;" /></td>
</tr>
<tr>
<td class="contentField" >
Address</td>
<td>
<textarea id="txtaddr" runat="server" rows="2" cols="1" style="width: 98%; height: 48px"></textarea></td>
<td class="contentField" >
<asp:Label ID="LblEmail" runat="server" Text="E-Mail"></asp:Label></td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 98%;" maxlength="45" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
    City</td>
<td>
<asp:TextBox ID="CityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
<td class="contentField" >
Postal Code</td>
<td>
<asp:TextBox ID="PostalCodeTB" runat="server" Width="98%" MaxLength="10"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField" >
District<sup>*</sup></td>
<td>
<asp:DropDownList ID="DdlDistrict" runat="server" Width="98%" CssClass="content" >
</asp:DropDownList>
</td>
<td class="contentField" >
State</td>
<td>
<asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
</tr>
<tr id="TR_Country" runat="server" visible="false">
<td class="contentField" >
 Country</td>
<td>
<asp:TextBox ID="CountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
<td class="contentField"  id ="TD_Ins" runat="server" visible="false" >
Insurance Company </td>
 <td>
 <asp:DropDownList ID="DdlInsComp" runat="server" Width="98%" Visible="false">
 </asp:DropDownList>
 </td> 
</tr>
<tr  class="gridheader">
 <td colspan="2">
 Referrer Details
 </td>
 <td colspan="2">
Remarks 
 </td>
</tr>
<tr>
 <td colspan="2">
 <asp:RadioButtonList ID="RadRef" runat="server" CssClass="content" RepeatDirection="horizontal">
 <asp:ListItem Selected="True">Direct</asp:ListItem>
 <asp:ListItem>Government Hospital</asp:ListItem>
 <asp:ListItem>Private Hospital/Clinic</asp:ListItem>
 <asp:ListItem>Other</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
<input id="TxtRefRem" runat="server" style="width: 98%;" type="text" maxlength="500" />
 </td>
</tr>

 <tr>
 <td colspan="4" align="center"> 
 <asp:Button ID="BtnSubmit" runat="server" Text="Update !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click"  />
 </td>
 </tr>
 
</table>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
  <asp:asyncPostBackTrigger ControlID="BtnSubmit" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </td>
 </tr>
 </table>
 
 </div>
 </form>
</body>
</html>
