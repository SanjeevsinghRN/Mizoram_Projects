<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DashboardTN.aspx.cs" Inherits="hConnect_DashboardTN" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Dashboards:TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="ajaxtabs/tabcontent.js"></script>

<link type="text/css" href="../Progress.css" rel="stylesheet" />

</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >


 <form id="form1" runat="server" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width: 950px; height: 700px; overflow: auto;">
 <table style="width:90%" align="center"  class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">
 
 
 <tr  >
<td style="width:20%" class="headerContent2"><img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
</td>
 <td class="headerContent2" style="width:100%"  >
 
 TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME
 </td> 

 </tr>
  <tr  class="headerContent">
 <td colspan="2" style="background-image:url('ajaxtabs/shade.gif')" align="center">
 Dashboard</td>
 </tr>
<tr class="contentBack">
 
 <td colspan="2" align="center">
 <br />

 <table style="width:99%"  class="content">
  
  <tr align="center" >
  <td style="height:500px; vertical-align:top;width:99%"  > 
 <ul id="stab1" class="shadetabs" style="width:99%; text-align:center" >
<li ><a href="#" rel="searchtab1" >Consolidated</a></li>
<li ><a href="#" rel="searchtab2" > Payer Zone/District </a></li>
<li ><a href="#" rel="searchtab3" > Procedure </a></li>
<li ><a href="#" rel="searchtab4" >Gender</a></li>
<%--<li ><a href="#" rel="searchtab5" > Age </a></li>--%>


</ul>

<div style="border:1px solid gray; width:90%; margin-bottom: 1em; padding: 1px" class="contents">

<div id="searchtab1" class="tabcontent" >
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblUpdatedOn" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label1" runat="server"  ></asp:Label></strong>
</div>
<strong style="font-size:larger"> Preauth</strong>  
    
 <asp:GridView CssClass="content" ID="GV_Preauth" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>

<strong style="font-size:larger">Claims</strong>  
    
 <asp:GridView CssClass="content" ID="GV_Claims" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
       
       
</div>

<div id="searchtab2" class="tabcontent">
<asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblDist" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label6" runat="server"  ></asp:Label></strong>
</div>
<table class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr>
<td class="contentField" style="width:15%" align="center">
<asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrict_OnSelectedIndexChanged">
    </asp:DropDownList>
</td>  
</td>
</tr>

<tr>
    <td style="width:85%" align ="center"><strong style="font-size:larger"> Preauth</strong></td>
</tr>


<tr>
<td>
 <asp:GridView CssClass="content" ID="GV_Zone_Preauth" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>
</tr>


<tr>
 <td style="width:85%" align ="center"> <strong style="font-size:larger"> Claims</strong>
</td></tr>

<tr>
  <td>
  <asp:GridView CssClass="content" ID="GV_Zone_Claims" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>
 </tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />

</Triggers>
</asp:UpdatePanel>
</div>
    

<div id="searchtab3" class="tabcontent">
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="Label2" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label3" runat="server"  ></asp:Label></strong>
</div>
<table class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr>
    <td style="width:85%" align ="center"><strong style="font-size:larger"> Preauth</strong></td>
</tr>

<tr>
<td>
 <asp:GridView CssClass="content" ID="GV_Proc_Preauth" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="package_pro" HeaderText="Package"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Cases"></asp:BoundField>
 <asp:BoundField DataField="AppTotalCount" HeaderText="Total Approved Cases"></asp:BoundField>
 <asp:BoundField DataField="YAppAmount" HeaderText="Last 24 Hrs Approved Cases"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>
</tr>


<tr>
 <td style="width:85%" align ="center"> <strong style="font-size:larger"> Claims</strong>
</td></tr>

<tr>
  <td>
  <asp:GridView CssClass="content" ID="GV_Proc_Claims" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="package_pro" HeaderText="Package"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Cases"></asp:BoundField>
 <asp:BoundField DataField="AppTotalCount" HeaderText="Total Approved Cases"></asp:BoundField>
 <asp:BoundField DataField="YAppAmount" HeaderText="Last 24 Hrs Approved Cases"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>

</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />

</Triggers>
</asp:UpdatePanel>
</div>
    

<div id="searchtab4" class="tabcontent">
<asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblGender" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label5" runat="server"  ></asp:Label></strong>
</div>
<table class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">


<tr>
<td class="contentField" style="width:15%" align="center">
<asp:DropDownList ID="ddlGender" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlGender_OnSelectedIndexChanged">
    <asp:ListItem Value="Male">Male</asp:ListItem>
    <asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList>
</td>  
</td>
</tr>

<tr>
    <td style="width:85%" align ="center"><strong style="font-size:larger"> Preauth</strong></td>
</tr>

<tr>
<td>
 <asp:GridView CssClass="content" ID="GV_Gender_Preauth" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>
</tr>


<tr>
 <td style="width:85%" align ="center"> <strong style="font-size:larger"> Claims</strong>
</td></tr>

<tr>
  <td>
  <asp:GridView CssClass="content" ID="GV_Gender_Claims" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"  CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
 <asp:BoundField DataField="TotalNoOfCases" HeaderText="Total No Of Cases"></asp:BoundField>
 <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"></asp:BoundField>
 <asp:BoundField DataField="YCount" HeaderText="Last 24 Hrs Count"></asp:BoundField>
 <asp:BoundField DataField="YAmount" HeaderText="Last 24 Hrs Amount"></asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
    </td>

</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />

</Triggers>
</asp:UpdatePanel>
</div>
    

</div>

</td>
</tr>
</table>
 </td>
 </tr>
 
   <tr style="border-top-color:#7e9fff">
 <td colspan="2" align="right" class="bluecontent" style="background-image:url('ajaxtabs/shade.gif')">
 Powered By <a href="http://www.remedinet.com" target="hConnectLogin"> Remedinet <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </td>
 </tr>
 </table>
 </div>

 <script type="text/javascript">

var myprofile=new ddtabcontent("stab1")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>


 <script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>

 <script type="text/javascript">

var myprofile=new ddtabcontent("ePaytab1")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>

 
</form>
</body>
</html>
