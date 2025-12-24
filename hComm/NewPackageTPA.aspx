<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeFile="NewPackageTPA.aspx.cs" Inherits="hComm_NewPackage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>New Billing Package Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
  
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=100; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>
<script language="javascript" type="text/javascript">

function PackageValidate() 
{
if(document.getElementById('<%=DdlPackage.ClientID%>').value==0)
{
alert('Please Select Package Name !!');
document.getElementById('<%=DdlPackage.ClientID%>').focus();
return false;
}
if((document.getElementById('<%=HidTpaCode.ClientID%>').value=="") && (document.getElementById('<%=hidCorporate.ClientID%>').value==""))
{
alert('Please Select Payer/TPA OR Corporate !!');
document.getElementById('<%=txtTpa.ClientID%>').focus();
return false;
}

if(document.getElementById('<%=DdlRoomType.ClientID%>').value==0)
{
alert('Please Select Room Type !!');
document.getElementById('<%=DdlRoomType.ClientID%>').focus();
return false;
}

if(document.getElementById('<%=TxtTotalCharge.ClientID%>').value.length<1)
{
alert('Please Enter Total Package Charges !!');
document.getElementById('<%=TxtTotalCharge.ClientID%>').focus();
return false;
}

dt=document.getElementById('<%=txtFromDate.ClientID %>');
dt1=document.getElementById('<%=txtToDate.ClientID %>');
if(dt.value.length<1)
{
alert('Please Enter From Date !!');
dt.focus();
return false;
}
if(dt1.value.length<1)
{
alert('Please Enter To Date !!');
dt.focus();
return false;
}
if(UpdateValidate())
{
if(ValidateDate())
{
document.getElementById('<%=BtnNewPackage.ClientID%>').style.display='none';
setTimeout('MakeBtnSaveEditVisible()',30000); 
return true;
}
else
{
return false;
}
}
else
{
return false;
} 
return true;
} 
function MakeBtnSaveEditVisible()
{
document.getElementById('<%=BtnNewPackage.ClientID%>').style.display='';
}  
</script>
<script type="text/javascript" language="javascript">
function ConfirmPackageEnable() 
{
 document.getElementById("<%=LblBillPkg.ClientID%>").innerHTML=document.getElementById("<%=DdlPackage.ClientID%>").options[document.getElementById("<%=DdlPackage.ClientID%>").selectedIndex].text;
 var activate=document.getElementById("<%=BtnActive.ClientID%>").value;
 document.getElementById("<%=lblEnable.ClientID%>").innerHTML=activate;
 document.getElementById("<%=lblEnable1.ClientID%>").innerHTML=activate;  
 $find('MPE2').show();  
 return false;

}
</script>
 <script language="javascript" type="text/javascript">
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
    if (isDate1(dt1.value)==false)    
    {
       dt1.focus();
       return false;
    }    
    if(!date1())
    {
    return false;
    }
    else
    {
    return true;
    }
    }
    else
    {
    return true;
    }
 }
function date1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var sdate1=document.getElementById('<%=txtFromDate.ClientID%>');
 var edate2=document.getElementById('<%=txtToDate.ClientID%>');
 if(compareDate(sdate1.value,edate2.value)==false)
  {
    edate2.value="";
    edate2.focus();
    return false;
  }
   else
  {   
   return true;   
  }
 }
}
</script> 
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
</script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
</script> 

<script language="javascript" type="text/javascript">
function UpdateValidate()
{
var grid = document.getElementById("<%=GVPkgItem.ClientID %>");
var pkg;
var cellqty;
var charge;
if (grid)
{
for (i=1; i<grid.rows.length; i++)
{
cellqty = grid.rows[i].cells[3];
for (j=0; j<cellqty.childNodes.length; j++)
{
pkg=grid.rows[i].cells[0].innerHTML;
if(cellqty.childNodes[j].type == "text")
{
if(cellqty.childNodes[j].value.length<1)
{
alert('Please Enter Charge for the Package Item: '+ pkg + ' !!');
cellqty.childNodes[j].focus();
return false;
}
else if(parseInt(cellqty.childNodes[j].value)<0)
{
alert('Charge Should be Greater Than or Equal to Zero for the Package Item: '+ pkg + ' !!');
cellqty.childNodes[j].focus();
return false;
}
}
}
}
}
return true;
}

function UpdateValidate1(index)
{
var grid = document.getElementById("<%=GVPkgItem.ClientID %>");
var pkg;
var cellqty;
var charge;

cellqty = grid.rows[index].cells[3];
for (j=0; j<cellqty.childNodes.length; j++)
{
pkg=grid.rows[index].cells[0].innerHTML;
if(cellqty.childNodes[j].type == "text")
{
if(cellqty.childNodes[j].value.length<1)
{
alert('Please Enter Charge for the Package Item: '+ pkg + ' !!');
cellqty.childNodes[j].focus();
return false;
}
else if(parseInt(cellqty.childNodes[j].value)<0)
{
alert('Charge Should be Greater Than or Equal to Zero for the Package Item: '+ pkg + ' !!');
cellqty.childNodes[j].focus();
return false;
}
}
}
return true;
}

function CorporateAutoSelected(source, eventArgs ) 
{
     document.getElementById("hidCorporate").value="";
     var corporateID=eventArgs.get_value();
     
     if(corporateID.length>2)
     { 
     document.getElementById("hidCorporate").value=corporateID; 
     }
}

function TpaAutoSelected(source, eventArgs ) 
{
     document.getElementById("HidTpaCode").value="";
     var TpaID=eventArgs.get_value();
      
     if(TpaID.length>2)
     { 
      var TpaCode = TpaID.split("|");
      if(TpaCode[0] ==  document.getElementById("txtTpa").value)
      document.getElementById("HidTpaCode").value=TpaCode[1]; 
     }
}

function InsurCompAutoSelected(source, eventArgs ) 
{
     document.getElementById("HidInsCode").value="";
     var InsurID=eventArgs.get_value();
     if(InsurID.length>2)
     { 
      var InsurCode = InsurID.split("|");
      if(InsurCode[0] ==  document.getElementById("txtInsurComp").value)
      document.getElementById("HidInsCode").value=InsurCode[1]; 
     }
}

function SetMasterContextKey()
 { 
     if($find('ACBCorporate'))
     {
        $find('ACBCorporate').set_contextKey('test'); 
     }
     
     if($find('ACBTpa'))
     {
        $find('ACBTpa').set_contextKey(document.getElementById("HidEntityCode").value); 
     }
     
     if($find('ACBInsurComp'))
     {
        $find('ACBInsurComp').set_contextKey('test'); 
     }
 }

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<input id="HidPackId" runat="server" type="hidden" />
<table style="width:100%" >
<tr><td> 
<div style="width:100%;" class="headerContent">Package Information</div> 
<asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table class="content" width="100%" >
<tr class="contentBack">
 <td class="contentField" style="width:25%">
Package Name<sup>*</sup> 
 </td>
<td style="width:25%">
<asp:DropDownList ID="DdlPackage" runat="server" OnSelectedIndexChanged="OnSelectedIndexChanged_DdlPackage" CssClass="content" AutoPostBack="true"></asp:DropDownList>
<input type="hidden" id="HidPkg" runat="server" />
<input type="hidden" id="HidCorp" runat="server" />
<input type="hidden" id="HidTPA" runat="server" />
<input type="hidden" id="HidFromDate" runat="server" />
<input type="hidden" id="HidToDate" runat="server" />
<input type="hidden" id="HidEntityCode" runat="server" />
<input type="hidden" id="Hidcompcode1" runat="server" />
<input type="hidden" id="Hidroomtype" runat="server" />
</td>
<td class="contentField" style="width:25%">
Package Priority
</td>
<td style="width:25%">
<asp:DropDownList ID="DdlPkgPriority" runat="server" Width="80%" CssClass="content"></asp:DropDownList>
</td>
</tr>

<tr class="contentBack">
 <td class="contentField"  >
Payer/TPA<sup>*</sup>  
 </td>
<td  >
<asp:TextBox ID="txtTpa" runat="server" style="width: 98%;" ></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACETpa" BehaviorID="ACBTpa" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="txtTpa" OnClientItemSelected ="TpaAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACETpa" runat="server"  TargetControlID="txtTpa" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="HidTpaCode" />
</td>
<td class="contentField"  >
Insurance Company  
 </td>
<td  >
<asp:TextBox ID="txtInsurComp" runat="server" style="width: 98%;"  ></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server" MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx" TargetControlID="txtInsurComp" OnClientItemSelected ="InsurCompAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server"  TargetControlID="txtInsurComp" WatermarkText="Enter Insurance Company" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="HidInsCode" />

</td>
</tr>
<tr class="contentBack">
<td class="contentField"  >
     Corporate
 </td>
<td  >
<asp:TextBox ID="txtCorporate"  runat="server" maxlength="50" style="width: 98%;" AutoPostBack="true" OnTextChanged="txtCorporate_TextChanged"  />
<ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="../CGHS/CorpIDAuto.asmx" TargetControlID="txtCorporate" OnClientItemSelected ="CorporateAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server"  TargetControlID="txtCorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="hidCorporate" />
</td>
<td class="contentField"  >
Employment Status
</td>
<td  >
<asp:DropDownList ID="DdlEmpStatus" runat="server" Width="80%" CssClass="content"></asp:DropDownList>
</td>
 </tr>

<tr class="contentBack">
<td class="contentField"  >
Room Type<sup>*</sup> </td>
<td  >
<asp:DropDownList ID="DdlRoomType" runat="server" Width="80%" CssClass="content"></asp:DropDownList>
</td>
 
<td class="contentField"  >
Employment Grade
</td>
<td  >
<asp:DropDownList ID="DdlEmpGrade" runat="server" Width="80%" CssClass="content"></asp:DropDownList>
</td>
</tr>
<tr class="contentBack">
 <td class="contentField"  >
Total Package Charges<sup>*</sup>
 </td>
<td  >
<asp:TextBox ID="TxtTotalCharge" runat="server" MaxLength="12"></asp:TextBox></td>
<td class="contentField"  >
Relation
</td>
<td  >
<asp:DropDownList ID="DdlRelation" runat="server" Width="80%" CssClass="content"></asp:DropDownList>
</td>
</tr>
<tr class="contentBack">
 <td class="contentField"  >
Valid: From Date<sup>*</sup>
 </td>
<td  >
<input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
</td>
<td class="contentField"  >
To Date<sup>*</sup>
</td>
<td  >
<input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
</td>
</tr>

</table>

</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlPackage" />
<asp:AsyncPostBackTrigger ControlID="txtCorporate" />
<asp:AsyncPostBackTrigger ControlID="BtnEnable" />
<asp:asyncPostBackTrigger ControlID="BtnNewPackage" /> 
</Triggers>
</asp:UpdatePanel>

<table style="width:100%;">
<tr>
<td>

<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> <br />
 <asp:GridView CssClass="content" ID="GVPkgItem" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" DataKeyNames="ITEMID,ITEMNAME1" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" OnSelectedIndexChanged="GVPkgItem_OnSelectedIndexChanged" CaptionAlign="Left" AllowPaging="false" OnRowDataBound="GVPkgItem_OnRowDataBound" >
 <Columns>
 <asp:BoundField DataField="ITEMNAME1" HeaderText="Package Item" /> 
 <asp:BoundField DataField="DESCRIPTION1" HeaderText="Description" />
 <asp:BoundField DataField="ITEMCHARGE" HeaderText="Item Charges" />
 <asp:TemplateField HeaderText="Item Charges">  
  <ItemTemplate>   
  <asp:TextBox ID="TxtItemCharge" runat="server" Text='<%# Eval("ITEMCHARGE") %>' Width="80" MaxLength="10" /> 
 </ItemTemplate> 
</asp:TemplateField>
 <asp:CommandField  ShowSelectButton="True" SelectText="Update"/>
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>

 </contenttemplate>

 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlPackage" />
 </Triggers>
 </asp:UpdatePanel>
 
</td>
</tr>
<tr><td style="height:400px; vertical-align:top">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate> 
 <asp:Button ID="BtnNewPackage" runat="server" Text="Add New TPA Package Rate" CssClass="formbuttonb" OnClientClick="return PackageValidate();"  OnClick="BtnNewPackage_OnClick" /> &nbsp; 
 <asp:Button ID="BtnActive" runat="server" Text="De-Activate" OnClientClick="return ConfirmPackageEnable();" Width="120px" CssClass="formbuttonb" Visible="false" /> 
 <br /><br />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 
 <asp:GridView CssClass="content" ID="GVPkgTPA" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" DataKeyNames="PACKAGEID,HID" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>  
 <asp:TemplateField HeaderText="Package">
 <ItemTemplate>
 <asp:LinkButton ID="LBPkg" Text='<%# Eval("PACKAGENAME") %>' OnCommand="LBPkg_OnCommand" CommandArgument='<%# Eval("HID") %>' runat="server"></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer/TPA" /> 
 <asp:BoundField DataField="CORPNAME" HeaderText="Corporate" />
 <asp:BoundField DataField="TOTALCHARGE" HeaderText="Package Charges" />
 <asp:BoundField DataField="SDATE1" HeaderText="Valid: From Date" SortExpression="TOTALCHARGE"/>
 <asp:BoundField DataField="EDATE1" HeaderText="To Date" SortExpression="TOTALCHARGE"/>
  </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="BtnNewPackage" /> 
<asp:asyncPostBackTrigger ControlID="BtnEnable" /> 
</Triggers>
</asp:UpdatePanel> 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel2">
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </td></tr></table>
 <asp:Panel ID="PanelEnable" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents"> 
 <asp:Panel ID="PanelEnable1" runat="server" CssClass="headerContent">
 Are You Sure to <label id="lblEnable" runat="server" ></label> &nbsp;the Bill Package 
 <label id="LblBillPkg" runat="server" ></label> ? 
 </asp:Panel> 
 Please Enter Bill Package <label id="lblEnable1" runat="server"></label> &nbsp;Remarks: <br />
 <asp:TextBox ID="TxtEnableRem" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnEnable" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnEnable_OnClick" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancel" runat="server" Width="80" Text="Clear" CssClass="formbutton"/> 
 <input type="hidden" id="HidEnable" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidEnable" 
 BehaviorID="MPE2" PopupControlID="PanelEnable" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelEnable1" />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelHistory" runat="server" Style="display: none; width:600px;" CssClass="modalPopup">
 <div class="contents" style="background-color:White;"> 
 <asp:Panel ID="PanelHist" runat="server" CssClass="headerContent">
 Package Item History Data
 </asp:Panel>
 <table style="width:100%"><tr>
 <td>
 <asp:Label ID="LblPopup" runat="server" CssClass="bluecontentbold"></asp:Label><br />
 <asp:GridView CssClass="content" ID="GVPopUp" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  CaptionAlign="Left" AllowPaging="false"  >
 <Columns>
 <asp:BoundField DataField="ITEMNAME1" HeaderText="Package Item" /> 
 <asp:BoundField DataField="DESCRIPTION1" HeaderText="Description" />
 <asp:BoundField DataField="ITEMCHARGE" HeaderText="Item Charges" />  
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td align="center">
 <asp:Button ID="BtnHistCancel" runat="server" Width="80" Text="CLOSE" CssClass="formbutton"/>
 <input type="hidden" id="HidHist" runat="server" />
 </td>
 </tr>
 </table>  
 </div>
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender5" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidHist" 
 BehaviorID="MPE3" PopupControlID="PanelHistory" CancelControlID="BtnHistCancel" PopupDragHandleControlID="PanelHist" /> 
 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVPkgTPA" />
 </Triggers>
 </asp:UpdatePanel>
 
    
</td></tr>
</table>
</form>
</body>
</html>
