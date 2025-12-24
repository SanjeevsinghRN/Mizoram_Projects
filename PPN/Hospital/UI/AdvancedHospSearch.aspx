<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master" 
 AutoEventWireup="true" CodeFile="AdvancedHospSearch.aspx.cs" Inherits="PPN_Hospital_UI_AdvancedHospSearch"
 Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
 function ValidateDate()
 {
if((document.getElementById('<%=TxtPname.ClientID%>').value.length < 3) && (document.getElementById('<%=RefNoTB.ClientID%>').value.length < 3))
{
alert("Please Enter Patient Name or Ref Id !!!");
return false;
}
if((document.getElementById('<%=txtFromDate.ClientID%>').value.length >3) && (document.getElementById('<%=txtToDate.ClientID%>').value.length > 3)&& (document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value.length > 3))
{
alert("Please select either from date and to date or expected date of surgery!!!");
return false;
}

var dt=document.getElementById('<%=txtFromDate.ClientID %>');
var	dt1=document.getElementById('<%=txtToDate.ClientID %>');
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
 return date1();
 }

 return true
 }
 
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=140; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 

function date1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 if(compareDate(date1,date2)==false)
{
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
}
else
{
 return true;
}
}
}
</script>
<script type="text/javascript" language="javascript">

function SetContextKey(flag)
{ 
var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;
 a='H|'+a;
if($find('PackageBehavior1'))
{
$find('PackageBehavior1').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPackage.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval()
{
if(document.getElementById('<%=TxtPackage.ClientID %>').value.length<1)
{
isvalid=false;
}
}
function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
//alert(rates);
document.getElementById('<%=HidPkg.ClientID %>').value=rates;
if(rates.length>3)
{
isvalid=true;
}
else
{
//document.getElementById('<%=TxtPackage.ClientID %>').value="";
}
}

function ValidatePackagename()
{
if(document.getElementById('<%=TxtPackage.ClientID %>').value.length>0)
{
if(!isvalid)
{
//alert('Please Enter valid Package Name !!');
document.getElementById('<%=TxtPackage.ClientID %>').value="";
document.getElementById('<%=HidPkg.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=HidPkg.ClientID%>').value.length<3)
{
alert('Invalid Package Name');
document.getElementById('<%=TxtPackage.ClientID %>').value="";
return false;
}
}
}
</script>
 <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>

	<script type="text/javascript" language="JavaScript">
			document.write(getCalendarStyles());
	</script>
	<script type="text/javascript" language="JavaScript" id="jscal1x">
		var cal1x = new CalendarPopup("testdiv1");
 </script>
 
 <table width="100%" class="content">
 <tr>
 <input type="hidden" id="hospcodetxt" runat="server" />
 <td class="gridheader"  colspan="4">
 Advanced Search</td>
 </tr>
 
 <tr>
 <td class="contentField" style="width:25%">Patient Name
 </td>
 <td style="width:25%">
 <asp:TextBox ID="TxtPname" runat="server"  Width="98%" MaxLength="30"></asp:TextBox></td>
 <td class="contentField" style="width:25%">Payer/TPA</td>
 <td style="width:25%">
 <asp:DropDownList ID="TpaDDL" runat="server" CssClass="content"  Width="98%">
 </asp:DropDownList></td>
 
 </tr>
 <tr>
 <td class="contentField" > Ref Id</td>
 <td >
 <asp:TextBox ID="RefNoTB" runat="server" CssClass="content" MaxLength="20" Width="98%"></asp:TextBox></td>
 <td class="contentField" >Status</td>
 <td >
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content"  Width="98%">
 </asp:DropDownList></td>

 </tr>
 <tr>
 <td class="contentField" >Request type</td>
 <td ><asp:DropDownList ID="RequestTypeDDL" runat="server" CssClass="content">
 <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
 <asp:ListItem Value="Claims">Claims</asp:ListItem>
 </asp:DropDownList></td>
 <td>
 </td>
 <td>
 </td>
 </tr>

 <tr>
 <td class="contentField" >Duration: From
 </td>
 <td > 
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" maxlength="10" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Choose Date" src="../../../images/calendar.jpg"/></a>
 <DIV id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></DIV> 
 </td>
 <td class="contentField"> To</td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" maxlength="10" enableviewstate="true" />
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Choose Date" src="../../../images/calendar.jpg"/></a> 
 </td>
 </tr> 
 <tr>
  <td class="contentField">Date of Procedure/Surgery
  </td>
  <td><input id="txtExpectedDateSurgery" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor6x" onclick="cal1x.select(document.getElementById('<%=txtExpectedDateSurgery.ClientID%>'),'anchor6x','dd/MM/yyyy'); return false;"><img alt="" src="../../../images/calendar.jpg"/></a>
 <div id="Div4" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"/></td>
  <td class="contentField">Type of Procedure/Surgery
  </td>
  <td>
   <asp:TextBox ID="TxtPackage" runat="server" style="width:96%"></asp:TextBox>
  <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../../../PPN/TPA/UI/AdvancePackageSearch.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidPkg" />
 </td>
  </tr>
 <tr>
 <td  colspan="4">
  <asp:Button ID="AdvSearchBTN" runat="server" Text="Search" CssClass="formbutton" Width="120px" OnClick="AdvSearchBTN_Click" OnClientClick="return ValidateDate()" />
 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="msgLB" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataSourceID="ObjectDataSource1" 
 AllowPaging="True" OnRowDataBound="RowDataBound" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="20" >
 <Columns>
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="../UI/HospitalTPAResponse.aspx?refno={0}" SortExpression="refno" />
 <asp:BoundField HeaderText="Patient Name" DataField="pr_name" SortExpression="pr_name" />
 <asp:BoundField HeaderText="Paer/TPA" DataField="tpaname" SortExpression="tpaname" />
 <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="dateorder" />
 <asp:BoundField HeaderText="Status" DataField="status" SortExpression="status" />
 <asp:BoundField HeaderText="App Amount" DataField="APPAMOUNT" SortExpression="APPAMOUNT" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" /> 
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="AdvSearchBTN" /> 


 </Triggers> 

 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <%-- place the update progress div over the gridview control --%>
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <%--find the update progress div and place it over the gridview control--%>
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 
 </td>
 </tr>

 </table>
 
</asp:Content>
