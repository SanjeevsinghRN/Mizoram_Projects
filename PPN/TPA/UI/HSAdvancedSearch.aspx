<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/HS/HS_Admin_User.master" ValidateRequest="false"
 AutoEventWireup="true" CodeFile="HSAdvancedSearch.aspx.cs" Inherits="PPN_TPA_UI_AdvancedSearchTPA"
 Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
 function ValidateDate()
 {
 if((document.getElementById('<%=TxtPname.ClientID%>').value.length < 3) && (document.getElementById('<%=RefNoTB.ClientID%>').value.length < 3))
{
alert("Please Enter Patient Name or Ref Id !!!");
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

<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
<script language="JavaScript" type="text/javascript">
			document.write(getCalendarStyles());
	</script>
<script language="JavaScript" type="text/javascript" id="jscal1x">
		var cal1x = new CalendarPopup("testdiv1");
 </script> 
 <table style="width: 100%;" class="content">
 <tr>
 <td class="gridheader" colspan="4">
 Advanced Search</td>
 </tr>
 
 <tr>
 <td style="width:25%"  class="contentField">
 Patient Name</td>
 <td  style="width:25%" >
 <asp:TextBox ID="TxtPname" runat="server" Width="100%"></asp:TextBox></td>
 <td  style="width:25%" class="contentField">
 Hospital</td>
 <td  style="width:25%"  >
 <asp:DropDownList ID="HospitalDDL" runat="server" Width="100%" CssClass="content">
 </asp:DropDownList></td>
 
 </tr>
 <tr>
 <td class="contentField">
 Ref Id</td>
 <td >
 <asp:TextBox ID="RefNoTB" runat="server" Width="100%" ></asp:TextBox></td>
 <td class="contentField">
 TPA</td>
 <td ><asp:DropDownList ID="ddlTPA" runat="server" Width="100%" CssClass="content">
 </asp:DropDownList></td>

 </tr>
 <tr>
 <td class="contentField" >
 Request type</td>
 <td ><asp:DropDownList ID="RequestTypeDDL" runat="server" Width="100%" CssClass="content">
 <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
 <asp:ListItem Value="Claims">Claims</asp:ListItem>
 </asp:DropDownList></td>
 <td class="contentField" >
 Status</td>
 <td >
 <asp:DropDownList ID="statusDDL" runat="server" Width="100%" CssClass="content">
 </asp:DropDownList></td>
 
 </tr>

 <tr >
 <td class="contentField">
 Time Period: From</td>
 <td >
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"  />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../../../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
 </td>
 <td class="contentField">
 To</td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../../../images/calendar.jpg"/></a> 
 </td> 

 </tr>
 
 <tr>
 <td colspan="4">
  <asp:Button ID="AdvSearchBTN" runat="server" Text="Search" CssClass="formbutton" Width="98px" OnClick="AdvSearchBTN_Click" OnClientClick="return ValidateDate()"  /> 

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView ID="dgrdsearch" CssClass="content" runat="server" AutoGenerateColumns="False" Width="100%" EnableViewState="false" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
 AllowPaging="True" PageSize="20" OnRowDataBound="RowDataBound" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" >
 <Columns>
 <asp:HyperLinkField  DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
 SortExpression="refno" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" >

 </asp:BoundField>
 <asp:BoundField DataField="pr_tpa" HeaderText="TPA" SortExpression="pr_tpa" >

 </asp:BoundField>
 <asp:BoundField DataField="DATETIME3" HeaderText="Submitted Time" SortExpression="dateorder" />
 <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Status" SortExpression="PREAUTHSTATUS" />
 
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App Amt" SortExpression="TOTALAPPAMOUNT" />
 </Columns> 
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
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
