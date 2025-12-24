<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerPolicyInfo.aspx.cs" Inherits="Payer_PayerPolicyInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>


</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

<table style="width:100%;">
<tr >
<td style="height:300px; vertical-align:top">
<div style="width:100%; text-align:center" class="headerContent">Policy/Family Members Information</div><br />
 
<ul id="searchtab" class="shadetabs" style="text-align:center; font-size:10px; ">
<li><a href="#" rel="searchtab1">Policy Members</a></li>
<li><a href="#" rel="searchtab2">Preauth</a></li>
<li><a href="#" rel="searchtab3">Claims</a></li>
 <%--<li visible="false"><a href="#" rel="searchtab4">Re-Imbursement</a></li>--%>
<li><a href="#" rel="searchtab5">Family & Card Type, Group, &nbsp;Insurance & TPA</a></li>
<li><a href="#" rel="searchtab6">Family Photo</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px;" class="contents">
 <table style="width:100%" > 
 <tr><td>  
 <div id="searchtab1" class="tabcontent" >
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
 <asp:GridView CssClass="content" ID="GVPolicyMember" runat="server" Width="100%" AutoGenerateColumns="False" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Member Id" DataNavigateUrlFields="MEMBERID" DataNavigateUrlFormatString="PayerMemberInfo.aspx?memberid={0}" SortExpression="MEMBERID" Target="_top" /> 
 <asp:BoundField DataField="MEMBERNAME" HeaderText="Member" />
 <asp:BoundField DataField="MEMB_MOB" HeaderText="Mobile"  />
 <asp:BoundField DataField="RELATION_EMP" HeaderText="Relation" />
 <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone"/>
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Payer Branch"  />
 <asp:BoundField DataField="CLAIMAMT" HeaderText="Claimed Amt." />
 <asp:BoundField DataField="STATUS" HeaderText="Status">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>    
 </div>
 
 <div id="searchtab2" class="tabcontent" >
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVPreAuth" runat="server" Width="100%" AutoGenerateColumns="False" 
 AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref Id" DataNavigateUrlFields="REFNO" 
 DataNavigateUrlFormatString="../PPN/TPA/UI/TPADetails.aspx?refno={0}" Target="_top"/>
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="DATETIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div>
 
 <div id="searchtab3" class="tabcontent" > 
 <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVClaim" runat="server" Width="100%" DataKeyNames="REFNO"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="REFNO"
 DataNavigateUrlFormatString="../CGHS/ClaimTPA.aspx?refno={0}" Target="_top" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="CLAIMAPPROVER" HeaderText="Processed By" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div>
 
 <div id="searchtab4" class="tabcontent"  visible="false">
 
 <asp:Label ID="Label3" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVReimburse" runat="server" Width="100%" AutoGenerateColumns="False" 
 AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="CLAIMTYPE,REFNO"
 DataNavigateUrlFormatString="../hConnect/ClaimsReqPayer.aspx?ctype={0}&refno={1}" Target="_top" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." />
 <asp:BoundField DataField="APPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div> 
 
 <div id="searchtab5" class="tabcontent" >
 <table style="width:100%">
 <tr class="headerContent">
 <td style="width:25%">Family Type</td>
 <td style="width:25%">Family Card Type </td>
 <td style="width:25%">Card No.</td>
 <td style="width:25%">Group/Division</td>
 
 </tr>
 <tr>
 <td>   <asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" >
     </asp:DropDownList>
 </td>
 <td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content"  Width="98%">
 </asp:DropDownList> 
 </td>
 <td> 
     <asp:TextBox ID="TxtRationCardNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
 </td>
 <td>   <asp:DropDownList ID="DdlGroupDivision" runat="server" CssClass="content" >
     </asp:DropDownList>
 </td>
 
 </tr>
 
 <tr class="headerContent">
 <td >Insurance</td>
 <td >TPA</td>
 <td> Nominee Name</td>
 <td> Relation with Member</td>
  
 </tr>
 <tr>
  <td><asp:DropDownList ID="DdlInsurance" runat="server" CssClass="content">
 </asp:DropDownList></td>
 <td><asp:DropDownList ID="DdlTpa" runat="server" CssClass="content">
 </asp:DropDownList></td>
 <td><asp:TextBox ID="TxtName" runat="server" MaxLength="50" Width="95%"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlRelation" runat="server" CssClass="content" Width="98%" ></asp:DropDownList></td>

 </tr>
 <tr class="headerContent" visible ="false" style="display:none">
 <td >Employee Grade</td>
 <td colspan="2" >Main Member/ Employee National Pension Scheme No./ID</td>

 <td></td>
  
 </tr>
 <tr  visible ="false" style="display:none">
  <td><asp:DropDownList ID="DdlEmpGrade" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 <td colspan="2"><asp:TextBox ID="TxtNPSNo" runat="server" MaxLength="50" Width="95%"></asp:TextBox></td>
 <td> </td>
 </tr>
 </table>
<asp:Button ID="BtnUpdate" Text="Update" runat="server" CssClass="formbutton" OnClick="BtnUpdate_OnClick" />
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Label5" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 </div>
 
<div id="searchtab6" class="tabcontent" >
  <iframe src="" id="a_Photo" runat="server">
 </iframe>
 </div>
  </td></tr> 
  </table>
 
 </div>
 
 
 </td>
</tr>
</table>

<script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(false)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()

</script>
</form>
</body>
</html>
