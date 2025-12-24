<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingApproveLetterPrint.aspx.cs" Inherits="HighEnd_MeetingApproveLetterPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> MSHCS : HighEnd </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" id="hConStyle"/>
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server"> 

<table class="content"  width="795px" cellpadding="5">
<tr>
<td><img alt="" src="" runat="server" id="payerlogo" /></td>
<td></td>
</tr>

<tr><td colspan="2" ><asp:Label ID="LblMsg" runat="server" ></asp:Label></td></tr>

<tr><td colspan="2" align="center" ><b><asp:Label ID="lblGovtName" runat="server" /></b></td></tr>
<tr><td colspan="2"  align="center"><b><asp:Label ID="lblSchemeName" runat="server" /></b></td></tr>

    
<tr >
<td style="width:50%"><b><asp:Label ID="lblFromAddress" runat="server" Text="From" ></asp:Label></b><br /><asp:Label ID="txtFromAddress" runat="server" ></asp:Label></td>
<td style="width:50%"><b><asp:Label ID="lblToAddress" runat="server" Text="To" ></asp:Label></b><br /><asp:Label ID="txtToAddress" runat="server" ></asp:Label></td>
</tr>


<tr>
<td colspan="2" align="center" ><b>Roc.No.<asp:Label ID="txtRocNo" runat="server" ></asp:Label></b></td>
</tr>

<tr>
<td colspan="2"><b><asp:Label ID="lblSir" runat="server" Text="Sir," ></asp:Label></b></td>
</tr>

<tr>
<td colspan="2" align="justify"><b><asp:Label ID="lblSubject" runat="server" Text="Sub:" ></asp:Label></b><asp:Label ID="txtSubject" runat="server" ></asp:Label></td>
</tr>

<tr>
<td colspan="2" align="justify"><b><asp:Label ID="lblRef" runat="server" Text="Ref:" ></asp:Label></b><asp:Label ID="txtRef" runat="server" ></asp:Label></td>
</tr>

<tr>
<td colspan="2" align="center"><b>*****</b></td>
</tr>
    
<tr>
<td  colspan="2" align="justify"><asp:Label ID="txtContent" runat="server"  ></asp:Label></td>
</tr>
  
    
  
<tr>
<td colspan="2">  
     <asp:GridView CssClass="content" ID="GV_Hospital" runat="server" Width="100%"
     AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
     CaptionAlign="Left" AllowPaging="false" DataKeyNames="COMMITTEE_MEETING_ID" >
     <HeaderStyle CssClass="gridheader1" />
     <AlternatingRowStyle BackColor="GhostWhite" />
     <Columns>

    <asp:BoundField DataField="HOSPNAME" HeaderText="Name of the Hospitals"></asp:BoundField>          
    <asp:BoundField DataField="NoOfPatient" HeaderText="Total No of cases approved by the Technical Committee Meeting"></asp:BoundField>
    <asp:BoundField DataField="PACKAGE_RATE" HeaderText="Package Cost/Case (including with one year follow up)" ></asp:BoundField>

     </Columns>
     </asp:GridView>
</td>
</tr>




<%--<tr id="TR_uiic_header" runat="server" visible="false">
<td colspan="2" align="center"><b>LI - Committee Approved <asp:Label ID="lblPackage" runat="server" ></asp:Label> Cases <asp:Label ID="lblMeetingDate" runat="server" ></asp:Label></b></td>
</tr>--%>

<tr>
    <td colspan="2">
         <asp:Panel ID="pnlHospital" runat="server" />
    </td>
</tr>


<tr style="display:none">
    <td colspan="2">
        <img runat="server" src="" style="width: 65px; float:left; height:60px;"  alt=""  id="Img_QrCode"/>
    </td>
</tr>

<tr align="center">
<td colspan="2"> <br /><br /><br /><br /> <b>
    **Since its a system generated approval letter, signature not needed.
    </b>
    <br /><br />
</td>
</tr>

</table>
       

</form>
</body>
</html>
