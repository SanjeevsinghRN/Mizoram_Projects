<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GraphicalView.aspx.cs" Inherits="Dashboard_GraphicalView" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

.content
{	font-family:tahoma;
	font-size: 11px;
	line-height:15px;
}

.headerContent2
{font-family: verdana;
 font-weight:bold;
	font-size: 11px;
	color:#333366;
	background-color:#e6e6fa;
	line-height:20px;
}
.headerContent
{font-family: verdana;
 font-weight:bold;
	font-size: 11px;
	color:#333366;
	background-image:url('../images/titleborderblue.jpg');
	line-height:20px;
}

.contentBack
{	font-family: Verdana;
	font-size: 11px;
	background-color:#f6f6ff;
}

.shadetabs{
padding: 3px 0;
margin-left: 0;
margin-top: 1px;
margin-bottom: 0;
font: bold 12px Verdana;
list-style-type: none;
text-align: left; /*set to left, center, or right to align the menu as desired*/
}

.shadetabs li{
display: inline;
margin: 0;
}

li
{	color: #9889a0;
}

.shadetabs li a{
text-decoration: none;
position: relative;
z-index: 1;
padding: 3px 7px;
margin-right: 3px;
border: 1px solid #778;
color: #2d2b2b;
background:  url('../hConnect/ajaxtabs/shade.gif') repeat-x left top;
        }

.contents
{font-family: verdana;
font-size: 11px;
	line-height:16pt;
	color:Black;
}
.tabcontent {
display:block !important;
}

.tabcontent{
display:none;
}

.contentField
{	font-family: tahoma;
	font-size: 11px;
	font-weight:bold;
	line-height:15px;
}
.gridheader
{	font-weight: bold;
	font-family: Tahoma;
	font-size: 12px;
	color:Black;	 
	background-image: url('../images/mainnavbg.png');
	line-height:20px;
}
.bluecontent
{	font-family: verdana;
	font-size: 11px;
	color:blue;	
	line-height:15px;
}
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 105px;
        }
        .auto-style3 {
            width: 236px;
        }
        .auto-style4 {
            width: 115px;
        }
        .auto-style5 {
            width: 151px;
        }
        .auto-style6 {
            width: 119px;
        }
        .auto-style7 {
            width: 134px;
        }
        .auto-style8 {
            width: 102px;
        }
        .auto-style9 {
            width: 227px;
        }
        .auto-style10 {
            width: 109px;
        }
        .auto-style12 {
            width: 155px;
        }
        .auto-style13 {
            width: 107px;
        }
    </style>
    <script type="text/javascript"  src="../jsapi.js" ></script>
    <script type="text/javascript" src="../uds_api_contents.js"></script>
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
 <div  align="center"  style="width: 950px; height: 700px;  margin:0 auto; ">
 <table style="width:90%" align="center"  class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">
 
 
 <tr  >
<td style="width:20%" class="headerContent2"><img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
</td>
 <td class="headerContent2" style="width:100%"  align="center"   >
 
 TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME
 </td> 

 </tr>
  <tr  class="headerContent">
 <td colspan="2" style="background-image:url('../hConnect/ajaxtabs/shade.gif')" align="center">
     Graphical View</td>
 </tr>
  <tr  class="headerContent">
 <td colspan="2" style="background-image:url('../hConnect/ajaxtabs/shade.gif')" align="center">
     
      <asp:LinkButton ID="Population_Menu" runat="server" OnClick="Population_Menu_Click">CMCHIS Beneficiaries vs District Population</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
     
      <asp:LinkButton ID="ZonewiseHospitalSub_Menu" runat="server" OnClick="ZonewiseHospitalSub_Menu_Click" Visible="False"  >Zonewise Hospital Submitted</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:LinkButton ID="ZonewiseHospitalApp_Menu" runat="server" OnClick="ZonewiseHospitalApp_Menu_Click"  >Districtwise Hospital Performance</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:LinkButton ID="ZonewiseHospitalSubApp_Menu" runat="server" OnClick="ZonewiseHospitalSubApp_Menu_Click" Visible="False"  >Zonewise Submitted vs Approved</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
     
      <asp:LinkButton ID="ProcedureApp_Menu" runat="server" OnClick="ProcedureApp_Menu_Click"  >Procedurewise Analysis </asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;<br />
     
      <asp:LinkButton ID="Statuswise_Menu" runat="server" OnClick="Statuswise_Menu_Click" Visible="False"  >Statuswise Report </asp:LinkButton>
 &nbsp;&nbsp;<asp:LinkButton ID="Hospitalwise_Menu" runat="server" OnClick="Hospitalwise_Menu_Click"  >Hospitalwise Analysis </asp:LinkButton>
      &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;<asp:LinkButton ID="CallCentreComplaint_Menu" runat="server" OnClick="CallCentreComplaint_Menu_Click"    >CallCentre Dashboard </asp:LinkButton>
     &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; <a runat="server"  id="logout" href="../UserManagement/Logout.aspx">Logout</a>
      </td>
 </tr>
  <tr  class="headerContent">

 <td colspan="2"  runat="server" id="Graph_Menu" visible="false"  style="background-image:url('../hConnect/ajaxtabs/shade.gif')" align="center">
     
      <asp:LinkButton ID="lnk_BarGraph" runat="server" OnClick="lnk_BarGraph_Click">Bar Graph</asp:LinkButton>
     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
     <asp:LinkButton ID="lnk_ColumnGraph" runat="server" OnClick="lnk_ColumnGraph_Click">Column Graph</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
      <asp:LinkButton ID="lnk_PieChart" runat="server" OnClick="lnk_PieChart_Click">Pie Chart</asp:LinkButton>
      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
      <asp:LinkButton ID="lnk_BubbleChart" runat="server" OnClick="lnk_BubbleChart_Click" Visible="False">Bubble Chart</asp:LinkButton>
      </td>
 </tr>
<tr class="contentBack" >
 
 <td colspan="2" align="center"   runat="server" id="drp_procedurewise"  visible="false"   >

     <table cellpadding="0" cellspacing="0" class="auto-style1">
         <tr>
             <td class="auto-style2"><strong>Payer Zone</strong></td>
             <td class="auto-style3">

     <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrict_OnSelectedIndexChanged">
    </asp:DropDownList>
             </td>
             <td class="auto-style4"><strong>Gender </strong> </td>
             <td class="auto-style5"><asp:DropDownList ID="ddlGender" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlGender_OnSelectedIndexChanged">
    <asp:ListItem Value="ALL">ALL</asp:ListItem>
    <asp:ListItem Value="Male">Male</asp:ListItem>
    <asp:ListItem Value="Female">Female</asp:ListItem>
    <asp:ListItem Value="Transgender">Transgender</asp:ListItem>
</asp:DropDownList></td>
             <td class="auto-style6"><strong>Age Filter</strong></td>
             <td><asp:DropDownList ID="ddlAge" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlAge_OnSelectedIndexChanged">
    <asp:ListItem Value="ALL">ALL</asp:ListItem>
    <asp:ListItem Value="0-5">0-5</asp:ListItem>
    <asp:ListItem Value="6-13">6-13</asp:ListItem>
    <asp:ListItem Value="14-19">14-19</asp:ListItem>
    <asp:ListItem Value="20-60">20-60</asp:ListItem>
    <asp:ListItem Value="Above 60">Above 60</asp:ListItem>
</asp:DropDownList></td>
         </tr>
     </table>
    </td>
 </tr>

<tr class="contentBack" >
 
 <td colspan="2" align="center"   runat="server" id="HospitalOwnership"  visible="false"   >

     <table cellpadding="0" cellspacing="0" class="auto-style1">
         <tr>
             <td class="auto-style13"><strong>Hospital District</strong></td>
             <td class="auto-style7">

     <asp:DropDownList ID="ddlDistrictHosp" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrictHosp_SelectedIndexChanged"  >
    </asp:DropDownList>
             </td>
             <td class="auto-style8">

                 <strong>Owner Type </strong> 
             </td>
             <td class="auto-style4"><asp:DropDownList ID="ddlOwnerType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlOwnerType_SelectedIndexChanged"  >
    <asp:ListItem Value="ALL">ALL</asp:ListItem>
    <asp:ListItem Value="private limited">Private Limited</asp:ListItem>
    <asp:ListItem Value="government">Government</asp:ListItem>
</asp:DropDownList> </td>
             <td class="auto-style10"><strong>Hospitl Name</strong></td>
             <td class="auto-style9"><asp:DropDownList ID="ddltpa" runat="server" Width="100%"  AutoPostBack="true"  OnSelectedIndexChanged="ddltpa_SelectedIndexChanged" ></asp:DropDownList></td>
         </tr>
     </table>
    </td>
 </tr>


<tr class="contentBack" >
 
 <td colspan="2" align="center"   runat="server" id="CallCenterModule"  visible="false"   >

     <table cellpadding="0" cellspacing="0" class="auto-style1">
         <tr>
             <td class="auto-style12"><strong>Source of Complaint</strong></td>
             <td class="auto-style3">

     <asp:DropDownList ID="ddlSourceComplaint" runat="server" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlSourceComplaint_SelectedIndexChanged" >
 <asp:ListItem Value="">ALL</asp:ListItem>
    <asp:ListItem Value="Amma Call Centre">Amma Call Centre</asp:ListItem>
    <asp:ListItem Value="CM Cell">CM Cell</asp:ListItem>
    <asp:ListItem Value="RTI">RTI</asp:ListItem>
    <asp:ListItem Value="Public">Public</asp:ListItem>
    <asp:ListItem Value="Others">Others</asp:ListItem>
 </asp:DropDownList>
             </td>
             <td class="auto-style4"><strong>Call Regarding </strong> </td>
             <td class="auto-style5"><asp:DropDownList ID="ddlCallRegarding" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCallRegarding_SelectedIndexChanged" style="height: 22px" >
    <asp:ListItem Value="ALL">ALL</asp:ListItem>
    <asp:ListItem Value="Enquiry">Enquiry</asp:ListItem>
    <asp:ListItem Value="Complaint">Complaint</asp:ListItem>
</asp:DropDownList></td>
             <td class="auto-style6"><strong>Status</strong></td>
             <td>
  
     <asp:DropDownList ID="ddlStatus" runat="server"  Width="70px" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="True">
 <asp:ListItem Value="">ALL</asp:ListItem>
        <asp:ListItem Value="Open">Open</asp:ListItem>
        <asp:ListItem Value="Closed">Closed</asp:ListItem>
         <asp:ListItem Value="Open">ReOpen</asp:ListItem>
        <asp:ListItem Value="Closed">PreClosed</asp:ListItem>
 </asp:DropDownList>
     
             </td>
         </tr>
     </table>
    </td>
 </tr>

<%--     <tr class="contentBack" > 
 <td colspan="2" align="center"   runat="server" id="Td1"     >    
     <asp:Label ID="lblDate" runat="server"  ></asp:Label>    
    </td>
 </tr>--%>

<tr class="contentBack" >
 
 <td colspan="2" align="center"  height ="450px" runat="server" id="Main_Chart"   >
     <asp:Literal ID="bar_lt" runat="server" Visible="false"></asp:Literal>
     <div id="bar_div"></div> 
     <asp:Literal ID="column_lt" runat="server" Visible="false"></asp:Literal>
     <div id="column_div"></div> 
     
     <%--<div id="pie_div"></div>--%>     
     <%--<div id="pie_lt2"></div>--%>   
     <asp:Literal ID="bubble_lt" runat="server" Visible="false"></asp:Literal>
     <div id="bubble_div"></div>   
       
     
 </td>


 

 </tr>
<tr class="contentBack">
 
 <td colspan="2" align="center">
     &nbsp;</td>
 </tr>
     <tr class="contentBack"  runat="server" id="Pie_Chart" visible="false" >
         <td><asp:Literal ID="pie_lt" runat="server" Visible="false"></asp:Literal> 
             <div id="piechart_3d"  style="width: 500px; height: 500px;">  
        </div> </td>
         <td>
             <asp:Literal ID="pie_lt1" runat="server" Visible="false"></asp:Literal> 
             <div id="piechart_3d1" style="width: 500px; height: 500px;">  
        </div> </td>
         </tr>
 
   <tr style="border-top-color:#7e9fff">
 <td colspan="2" align="right" class="bluecontent" style="background-image:url('../hConnect/ajaxtabs/shade.gif')">
 Powered By d By <a href="http://www.remedinet.com/" target="hConnectLogin"> remedinet.com <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </td>
 </tr>
 </table>
 </div>

    <div>
    
    </div>
    </form>
</body>
</html>
