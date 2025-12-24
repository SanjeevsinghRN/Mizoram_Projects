<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMISData.aspx.cs" Inherits="Payer_PayerMISData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Information Management Platform MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>

<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 
 </script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';
 var x=400;
 var y=200;  
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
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
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 if(compareDate(date1,date2)==false)
{
    document.getElementById('<%=txtToDate.ClientID%>').value="";
    return false;
}
else
{
if(!maxdate(181))
{
return false;
}
else
{
return true;
}
}
}
}

function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 var array1=date1.split("/");
 var array2=date2.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
 var difference = to.getTime() - from.getTime();
 var daysDifference = Math.floor(difference/1000/60/60/24);
 difference -= daysDifference*1000*60*60*24;
 if(daysDifference >= parseInt(maxval,10))
 {
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
 else
 {
 return true;
 }
}

}

function ValidateDDLtpaZone()
{
    if(document.getElementById('<%=DDLtpaZone.ClientID%>').selectedIndex < 1)
    {
        alert("Please select Payer Zone.");
         return false;
    }
    else 
    {
        return true;
    }
}

function ValidateMemberMISFilter()
{
    if(ValidateDDLtpaZone() == false)
    {
        return false; 
    }
    
    if(ValidateDate())
    {
        return true;
    }
    else
    {
        return false;
    }
}

function ValidatePolicyFamilyMISFilter()
{
    if(ValidateDDLtpaZone() == false)
    {
        return false; 
    }
    
    if(ValidateDate())
    {
        return true;
    }
    else
    {
        return false;
    }
}
 
function HIDENBTN(btntype)
 {
 if(btntype=="btnexcel")
 {
 document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden';
 setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000)
 }
 }
</script>
 </head>
 
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="600"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr class="contentBack">
 <td class="contentField" style="width:24%">
<asp:Label ID="LblBranchZoneH" runat="server" >Payer Zone</asp:Label><sup>*</sup> </td>
 <td style="width:26%">
 <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DDLtpaZone_OnSelectedIndexChanged">  
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
<asp:Label ID="LblBranchNameH" runat="server" >Branch</asp:Label> </td>
 <td style="width:27%"><asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> <asp:DropDownList ID="DropDownList1" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Policy Type
 </td>
 <td >
 <asp:DropDownList ID="DropDownList3" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 <td class="contentField" style="display:none">
 Corporate
 </td>
 <td style="display:none">
 <asp:DropDownList ID="DropDownList4" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width:24%">
 Member type</td>
 <td style="width:26%">
 <asp:DropDownList ID="MemberTypeDDL" runat="server" CssClass="content"> 
 <asp:ListItem Value="0">Select Member type</asp:ListItem> 
 <asp:ListItem Value="1">Retail</asp:ListItem>
 <%--<asp:ListItem Value="2">Corporate</asp:ListItem>--%>
 <asp:ListItem Value="3">Government</asp:ListItem>
 </asp:DropDownList>
 
 </td >
 <td class="contentField" style="width:23%">
 Member Status</td>
 <td style="width:27%">
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%">
 <asp:ListItem Value="0">Select Member Status</asp:ListItem> 
 <asp:ListItem Value="1">Active</asp:ListItem>
 <asp:ListItem Value="2">Inactive</asp:ListItem>
 </asp:DropDownList>
 </td>
 </tr>
 
 <tr  runat="server" id="TR_DistVillage" Visible="false">
 <td class="contentField">
 <asp:Label runat="server" ID="lblVillage" Visible="false">Village</asp:Label>
 </td>
 <td><asp:DropDownList id="DdlVillage" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList>
 </td>
 <td class="contentField">
   <asp:Label runat="server" ID="LblDistrict" Visible="false">District</asp:Label>
 </td>
 <td><asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList>
 </td>
 </tr>
 
 <tr runat="server" class="contentBack" id="TR_FamilyCardType" Visible="false">
  <td class="contentField">
 <asp:Label runat="server" ID="lblFamilyType" Visible="false"> Family Type </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" Visible="false"></asp:DropDownList></td>
   <td class="contentField">
 <asp:Label runat="server" ID="lblcardType" Visible="false"> Card Type </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content" Visible="false"></asp:DropDownList></td>
 </tr>
  <tr >
 <td class="contentField" style="width:24%">
 Gender</td>
 <td style="width:26%">
 <asp:DropDownList ID="DDLGender" runat="server" CssClass="content"> 
  <asp:ListItem Value="0">Select Gender</asp:ListItem>
 <asp:ListItem Value="1">Male</asp:ListItem>
 <asp:ListItem Value="2">Female</asp:ListItem>
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
 Age group</td>
 <td style="width:27%">
 <asp:DropDownList ID="DDLAgeGroup" runat="server" CssClass="content" Width="50%">
 </asp:DropDownList>
 </td>
 </tr>
 <tr class="contentBack">
   <td class="contentField">
 <asp:Label runat="server" ID="lbltpa" >TPA</asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlTpa" runat="server" CssClass="content">
 </asp:DropDownList></td>
  <td class="contentField">
 <asp:Label runat="server" ID="lblInsurance" >Insurance</asp:Label>
 </td>
  <td><asp:DropDownList ID="DdlInsurance" runat="server" CssClass="content">
 </asp:DropDownList></td>

 </tr>
 
  <tr id="Tr_GroupDiv" visible="false" runat="server" >
  <td class="contentField">
 <asp:Label runat="server" ID="LblAgent" Visible="false">Agent</asp:Label>
 </td>
 <td><asp:DropDownList id="DDLAgent" runat="server" CssClass="content"  Visible="false">
 </asp:DropDownList>
 </td>
  
   <td class="contentField">
 <asp:Label runat="server" ID="lblgroupdiv" Visible="false" >Group/Division</asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlGroupDivision" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList></td>
 </tr>
 
 
 <tr class="contentBack">
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
 
 </td>
 <td class="contentbold" >To
 </td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 
 </td>
 </tr>
 <tr><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Member MIS" CssClass="formbutton" Width="140px" OnClientClick="return ValidateMemberMISFilter()" OnClick="BTNGenerateMIS_Click"  />
  <asp:Button ID="BtnPolicyFamilyMIS" runat="server" Text="Policy / Family MIS" OnClientClick="return ValidatePolicyFamilyMISFilter()"  CssClass="formbutton" Width="140px" OnClick="BtnPolicyFamilyMIS_Click"  /> 
 
 &nbsp;<asp:Button id="BtnRelationMIS" runat="server" CssClass="formbutton" Width="140px" OnClientClick="return ValidateDate()" Text="Relation MIS" OnClick="BtnRelationMIS_Click"  ></asp:Button>
 &nbsp;<asp:Button id="BtnCaseVolume" runat="server" CssClass="formbutton" Width="140px" OnClientClick="return ValidateDate()" Text="Branch MIS" OnClick="BtnCaseVolume_Click" ></asp:Button>
 &nbsp;<asp:Button id="Btnbillmis" runat="server" CssClass="formbutton" Width="140px" Text="Agent MIS" OnClientClick="return ValidateDate()" OnClick="Btnbillmis_Click" ></asp:Button>
 &nbsp;<br />
 <asp:Button id="Btnpolicy" runat="server" CssClass="formbutton" Width="140px" Text="Policy MIS" OnClientClick="return ValidateDate()" OnClick="Btnpolicy_Click" ></asp:Button>
 
 <asp:Button id="btncorporate" runat="server" CssClass="formbutton" Width="140px" Text="Corporate MIS" OnClientClick="return ValidateDate()" OnClick="btncorporate_Click" Visible="false" ></asp:Button>
 &nbsp;<asp:Button id="BtnRetail" runat="server" CssClass="formbutton" Width="140px" Text="Retail MIS" OnClientClick="return ValidateDate()" OnClick="BtnRetail_Click" ></asp:Button>
  &nbsp;<asp:Button ID="BtnStatistics" runat="server" Text="Claims Statistics" CssClass="formbutton" Width="140px" OnClick="BtnStatistics_Click"    /> 
  &nbsp;<asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="140px" OnClientClick="HIDENBTN('btnexcel');" OnClick="ExcelImageBtn_Click"  /> 
  <br />
 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<table id="TabStats" runat="server" style="width:100%" class="contents" visible="false">
<tr class="headerContent2">
<td style="width:33%">Incidence Ratio: Total</td>
<td style="width:33%">Cashless</td>
<td style="width:34%">ReImbursements</td>
</tr>
<tr>
<td><asp:Label ID="LblIncRatioTot" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblIncRatioCashless" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblIncRatioReImb" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
</tr>
<tr class="headerContent2">
<td>Claim Ratio: Total</td>
<td>Cashless</td>
<td>ReImbursements</td>
</tr>
<tr>
<td><asp:Label ID="LblClaimRatioTot" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblClaimRatioCashless" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblClaimRatioReImb" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
</tr>
<tr class="headerContent2">
<td>
    Average Claim Value: Total</td>
<td>
    Cashless</td>
<td>
    ReImbursements</td>
</tr>
<tr>
<td><asp:Label ID="LblAvgClaimValTot" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblAvgClaimValCashless" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblAvgClaimValReImb" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
</tr>
<tr class="headerContent2">
<td>Average Premium</td>
<td>Average Sum Assured</td>
<td>Average Premium/Lakh</td>
</tr>
<tr>
<td><asp:Label ID="LblAvgPremium" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblAvgSumAssured" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
<td><asp:Label ID="LblAvgPremiumPerLakh" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
</tr>

</table>
 <asp:GridView id="GridView1" runat="server" CssClass="content" Width="100%"  OnPageIndexChanging="GridView1_PageIndexChanging1" 
 RowHeaderColumn="HOSPITAL" AllowSorting="True" DataSourceID="ObjectDataSource1" PageSize="20"  AllowPaging="True" AutoGenerateColumns="False">
 <Columns>
 <asp:BoundField DataField="MEMBERID" HeaderText="Member Id" SortExpression="MEMBERID"  />
 <asp:BoundField DataField="MEMBERNAME" HeaderText="Member" SortExpression="MEMBERNAME"  />
  <asp:BoundField DataField="GENDER" HeaderText="Gender" SortExpression="GENDER"  />
  <asp:BoundField DataField="AGE" HeaderText="Age" SortExpression="AGE"  />
 <asp:BoundField DataField="MEMBTYPE" HeaderText="Member Type" SortExpression="MEMBTYPE"   />
 <asp:BoundField DataField="MEMB_MOB" HeaderText="Mobile" SortExpression="MEMB_MOB"   />
 <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone" SortExpression="BRANCHZONE"   />
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Payer Branch" SortExpression="BRANCHNAME"   />
 <asp:BoundField DataField="AGENTNAME" HeaderText="Agent" SortExpression="AGENTNAME"  />
 <asp:BoundField DataField="POLICYTYPE" HeaderText="Policy Type" SortExpression="POLICYTYPE"   />
 <asp:BoundField DataField="POLICYPREMIUM" HeaderText="Premium Amt." SortExpression="POLICYPREMIUM"  />
 <asp:BoundField DataField="CASHLESSCOUNT" HeaderText="#Cashless" SortExpression="CASHLESSCOUNT"  />
 <asp:BoundField DataField="IPCOUNT" HeaderText="#IP" SortExpression="IPCOUNT" /> 
 <asp:BoundField DataField="OPCOUNT" HeaderText="#OP" SortExpression="OPCOUNT" /> 
 <asp:BoundField DataField="SPCOUNT" HeaderText="#SP" SortExpression="SPCOUNT" />
 <asp:BoundField DataField="TOTALCLAIMS" HeaderText="Total Claims" SortExpression="TOTALCLAIMS" /> 
 <asp:BoundField DataField="CASHLESSAMOUNT" HeaderText="Cashless Amt." SortExpression="CASHLESSAMOUNT" />
 <asp:BoundField DataField="IPAMOUNT" HeaderText="IP Amt." SortExpression="IPAMOUNT" /> 
 <asp:BoundField DataField="OPAMOUNT" HeaderText="OP Amt." SortExpression="OPAMOUNT" /> 
 <asp:BoundField DataField="SPAMOUNT" HeaderText="SP Amt." SortExpression="SPAMOUNT" />
 <asp:BoundField DataField="claimamount" HeaderText="Total Claimed Amt." SortExpression="claimamount" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="POLICY_CLOSEDATE" HeaderText="Last Premium Date" SortExpression="dateorder1"  />
 <asp:BoundField DataField="NEXTPREMDATE" HeaderText="Next Premium Date" />
 <asp:BoundField DataField="MEMB_DISTRICT" HeaderText="District"  Visible="false" SortExpression="MEMB_DISTRICT"/>
 <asp:BoundField DataField="MEMB_VILLAGE" HeaderText="Village" Visible="false" SortExpression="MEMB_VILLAGE"/>
 <asp:BoundField DataField="familytype" HeaderText="Family Type" Visible="false" SortExpression="familytype"/>
 <asp:BoundField DataField="cardtype" HeaderText="Card Type" Visible="false" SortExpression="cardtype"/>
 <asp:BoundField DataField="groupname" HeaderText="Group/Division" Visible="false" SortExpression="groupname"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 
 <asp:GridView CssClass="content" ID="GridView3" runat="server" EnableViewState="false" AutoGenerateColumns="False" 
 Width="100%" >
 <Columns>
  <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone" /> 
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Branch" > 
 </asp:BoundField>
 <asp:BoundField DataField="COUNT" HeaderText="#Members" />
 <asp:BoundField DataField="ActiveMembers" HeaderText="#Active Members" />
 <asp:BoundField DataField="Agents" HeaderText="#Agents" /> 
 <asp:BoundField DataField="ActiveAgents" HeaderText="#Active Agents" >
 </asp:BoundField>
 <asp:BoundField DataField="policypremium" HeaderText="Total Premium  Amt." />
 <asp:BoundField DataField="claimamt" HeaderText="Total Claim Amt."/>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
 
 <asp:GridView id="GridView2" runat="server" CssClass="content" Width="100%"  AutoGenerateColumns="False" EnableViewState="false" >
 <Columns>
 <asp:BoundField DataField="policytype" HeaderText="Policy" /> 
 <asp:BoundField DataField="Branchzone" HeaderText="Zone" /> 
 <asp:BoundField DataField="COUNT" HeaderText="#Members" />
 <asp:BoundField DataField="active" HeaderText="#Active Members" />
 <asp:BoundField DataField="inactive" HeaderText="#InActive Members" />
 <asp:BoundField DataField="policypremium" HeaderText="Total Premium  Amt." />
 <asp:BoundField DataField="claimamt" HeaderText="Total Claim Amt." />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
  
  <asp:GridView CssClass="content" ID="GridView4" runat="server" EnableViewState="false" AutoGenerateColumns="False" 
 Width="100%" >
 <Columns>
 <asp:BoundField DataField="AGENTNAME" HeaderText="Agent" />
 <asp:BoundField DataField="COUNT" HeaderText="#Members" />
 <asp:BoundField DataField="active" HeaderText="#Active Members" />
 <asp:BoundField DataField="inactive" HeaderText="#InActive Members" />
 <asp:BoundField DataField="policypremium" HeaderText="Total Premium  Amt." />
 <asp:BoundField DataField="claimamt" HeaderText="Total Claim Amt." />
 <asp:BoundField DataField="agentStatus" HeaderText="Status" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 

<asp:GridView CssClass="content" ID="GridView5" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  
 Width="100%" >
 <Columns>
 <asp:BoundField DataField="inscompname" HeaderText="Corporate"  />
 <asp:BoundField DataField="COUNT" HeaderText="#Members" />
 <asp:BoundField DataField="Active" HeaderText="#Active Members" />
 <asp:BoundField DataField="Inactive" HeaderText="#InActive Members" />
 <asp:BoundField DataField="POLICYPREMIUM" HeaderText="Total Premium  Amt." />
 <asp:BoundField DataField="CLAIMAMT" HeaderText="Total Claim Amt." />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 

<asp:GridView CssClass="content" ID="GridView6" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  
 Width="100%" >
 <Columns>
 <asp:BoundField DataField="CORPORATE" HeaderText="Zone"  />
 <asp:BoundField DataField="COUNT" HeaderText="#Retail Members" />
 <asp:BoundField DataField="active" HeaderText="#Active Members" />
 <asp:BoundField DataField="inactive" HeaderText="#InActive Members" />
 <asp:BoundField DataField="policypremium" HeaderText="Total Premium  Amt." />
 <asp:BoundField DataField="claimamt" HeaderText="Total Claim Amt." />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
 
 <asp:GridView CssClass="content" ID="GVRelation" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  
 Width="100%" >
 <Columns>
 <asp:BoundField DataField="RELATION" HeaderText="Relation"  />
 <asp:BoundField DataField="TOTAL" HeaderText="#Total Members" />
 <asp:BoundField DataField="ActiveMEM" HeaderText="#Active Members" />
 <asp:BoundField DataField="InActiveMEM" HeaderText="#InActive Members" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
 
  <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
 <asp:GridView id="GVPolicyFamilyMIS" runat="server" CssClass="content" Width="100%"   OnPageIndexChanging="GVPolicyFamilyMIS_PageIndexChanging" 
 RowHeaderColumn="HOSPITAL" AllowSorting="True"  PageSize="10"  AllowPaging="True" AutoGenerateColumns="False">
 <Columns>
 <asp:BoundField DataField="POLICYNO" HeaderText="Policy/Family Card No." SortExpression="POLICYNO"  />
 <asp:BoundField DataField="POLICYTYPE" HeaderText="Policy Type" SortExpression="POLICYTYPE"  />
  <asp:BoundField DataField="MEMBTYPE" HeaderText="Member Type" SortExpression="MEMBTYPE"  />
  <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone" SortExpression="BRANCHZONE"  />
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Payer Branch" SortExpression="BRANCHNAME"   />
 <asp:BoundField DataField="AGENTNAME" HeaderText="Agent" SortExpression="AGENTNAME"   />
 <asp:BoundField DataField="POLICYPREMIUM" HeaderText="Premium Amt." SortExpression="POLICYPREMIUM"   />
 <asp:BoundField DataField="claimamount" HeaderText="Claimed Amt." SortExpression="claimamount"   />
 <asp:BoundField DataField="POLICY_SDATE" HeaderText="Policy Start Date" SortExpression=""  />
 <asp:BoundField DataField="POLICY_CLOSEDATE" HeaderText="Policy Close Date" SortExpression=""  />
  <asp:BoundField DataField="NEXTPREMDATE" HeaderText="Next Premium Date" SortExpression=""   />
  <asp:BoundField DataField="MEMB_DISTRICT" HeaderText="District" SortExpression="MEMB_DISTRICT" />
 <asp:BoundField DataField="MEMB_VILLAGE" HeaderText="Village" SortExpression="MEMB_VILLAGE" />
 <asp:BoundField DataField="familytype" HeaderText="Family Type" SortExpression="familytype" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="cardtype" HeaderText="Card Type" SortExpression="cardtype"  />
 <asp:BoundField DataField="groupname" HeaderText="Group/Division"   SortExpression="groupname"/>
  <asp:BoundField DataField="POLNOMINEE" HeaderText="Nominee" SortExpression="POLNOMINEE"  />
 <asp:BoundField DataField="NOMINEERELATION" HeaderText="Relation"   SortExpression="NOMINEERELATION"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BTNGenerateMIS" />
 <asp:asyncPostBackTrigger ControlID="BtnCaseVolume"/>
<asp:asyncPostBackTrigger ControlID="Btnbillmis"/>
<asp:asyncPostBackTrigger ControlID="Btnpolicy"/>
<asp:asyncPostBackTrigger ControlID="btncorporate"/>
<asp:asyncPostBackTrigger ControlID="BtnRetail"/>
<asp:asyncPostBackTrigger ControlID="BtnStatistics"/>
<asp:asyncPostBackTrigger ControlID="BtnRelationMIS"/>
<asp:asyncPostBackTrigger ControlID="BtnPolicyFamilyMIS"/>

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
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td></tr>
 </table>
 </form>
</body>
</html>
