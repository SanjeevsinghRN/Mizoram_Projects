<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Claim_MandM.aspx.cs"  ValidateRequest="false" EnableEventValidation="false"
Inherits="CGHS_Claim_MandM" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Claim Death Details</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

<script type="text/javascript" src="../HISClientValidate.js"> </script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>

    <script type="text/javascript" language="javascript" id="jscal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
</script>


<style type="text/css">
body {font-family: verdana, arial, helvetica, sans-serif;font-size: 12px;}
 h1 {color: #C7D92C;	font-size: 18px; font-weight: 400;}
a {	color: white;}
#text {	margin: 25px; }
ul { list-style: none; }

.example {	
	padding: 0 20px;
	float: left;		
	width: 230px;
}

.wrapper {
	width: 133px;
	margin: 0 auto;
}

div.button {
	height: 20px;	
	width: 133px;
	
	
	font-size: 14px;
	color: #C7D92C;
	text-align: center;
	padding-top: 15px;
}
div.button.hover {
	background: url(button.png) 0 56px;
	color: #95A226;	
}
</style>    
</head>
<body ondragstart="return false" draggable="false">
<form id="formDeath" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<div>
<table class="content" width="100%">
<tr>
<td class="headerContent1" colspan="2">Ref No: <asp:Label ID="LBLRefId" runat="server" Width="30%"></asp:Label>
Patient Name: <asp:Label ID="LBLPatientName" runat="server"></asp:Label></td>
</tr>

<tr>
<td colspan="2">

<asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" >
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
<Columns>
<%--<asp:BoundField DataField="HISTORYID" HeaderText="HID" />--%>

                <asp:TemplateField HeaderText="HID"> 
                <ItemTemplate> 
                <asp:LinkButton ID="lnkRefNo" runat="server" Width="98%" MaxLength="100" CssClass="bluecontentbold" Text='<%# Eval("HISTORYID") %>'  OnClick="lnkRefNo_Click"/>
                </ItemTemplate> 
                </asp:TemplateField> 

<asp:BoundField DataField="SCREENING_STATUS" HeaderText="Screening Status" />
<asp:BoundField DataField="CASESHEET_DATE" HeaderText="CaseSheet Received On" />
<asp:BoundField DataField="M_AND_M_STATUS" HeaderText="M&M Status" />
<asp:BoundField DataField="M_AND_M_REASON" HeaderText="M&M Reason" />
<asp:BoundField DataField="M_AND_M_MEMBERS" HeaderText="M&M Members" />
<asp:BoundField DataField="MM_SUBMITTED_BY" HeaderText="Submitted By" />
<asp:BoundField DataField="MM_SUBMITTED_DATE" HeaderText="Submitted On" />
</Columns>
</asp:GridView>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
</ContentTemplate>
<Triggers>
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
    
<tr>
<td colspan="2">
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold" Width="49%"></asp:Label>
</td>
</tr>

<tr>
    <td style="width:25%" class="contentField">Screening Committee Status<sup>*</sup></td>
    <td  style="width:75%">
        <asp:RadioButtonList ID="optScreeningStatus" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="optScreeningStatus_SelectedIndexChanged">
            <asp:ListItem Value="Accepted">Accepted</asp:ListItem>
            <asp:ListItem Value="Placed under M & M" >Placed under M & M</asp:ListItem>
        </asp:RadioButtonList>

    </td>
</tr>

<tr>
    <td style="width:25%" class="contentField">Case Sheet Received Date<sup>*</sup></td>
    <td><input id="txtCaseSheetDate" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
    <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtCaseSheetDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
    <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff;" ></div>
    </td>
</tr>

<tr>
    <td style="width:25%" class="contentField">Screening Committee Remarks<sup>*</sup></td>
    <td style="width:75%"><textarea id="txtScreeningRemarks" runat="server"  rows="2" style="width: 98%;" cols="2"></textarea></td>
</tr>

<tr>
    <td style="width:25%" class="contentField"></td>
    <td style="width:75%"></td>
</tr>

<tr>
    <td colspan="2">
    <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Conditional" runat="server">
    <ContentTemplate> 
        <table width="100%"  id="tbl_M_and_M" runat="server" visible="false">
            <tr>
                <td style="width:25%" class="contentField">M&M Committee Status</td>
                <td  style="width:75%">
                    <asp:RadioButtonList ID="optM_and_M_Status" runat="server" RepeatDirection="Horizontal"
                         AutoPostBack="true" OnSelectedIndexChanged="optM_and_M_Status_SelectedIndexChanged">
                        <asp:ListItem Text="Accepted" Value="Accepted" />
                        <asp:ListItem Text="Not Accepted" Value="Not Accepted" />
						<asp:ListItem Text="Query/Pending" Value="Query/Pending" />
                    </asp:RadioButtonList>
                </td>
            </tr>

            <tr id="TR_M_and_M_Reason" runat="server" visible="false">
                <td class="contentField">M&M Commitee Reason<asp:Label ID="lbl_mmReason" runat="server" Text="*" ForeColor="Red" Visible="False"></asp:Label>
                </td>
                <td><asp:DropDownList ID="ddlM_and_M_Reason" runat="server" Width="25%"></asp:DropDownList>
                </td>
            </tr>
            <tr    >
                <td class="contentField">M&M Committee Members<asp:Label ID="lbl_mmMembers" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                </td>
                <td><textarea id="txtM_and_M_Members" runat="server"  rows="2" style="width: 98%;" cols="2" name="S1"></textarea>
                </td>
            </tr>
            <tr>
                <td style="width:25%" class="contentField">M&M Commitee Remarks<asp:Label ID="lbl_mmRemarks" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                </td>
                <td style="width:75%"><textarea id="txtM_and_M_Remarks" runat="server"  rows="2" style="width: 98%;" cols="2"></textarea></td>
            </tr>
        </table>
     </ContentTemplate>
      <%--<Triggers>
            <asp:AsyncPostBackTrigger ControlID="optScreeningStatus" />
      </Triggers>--%>
      </asp:UpdatePanel>
    </td>
</tr>   

<tr>
    <td></td>
    <td><asp:Button ID="BtnUpload" Style="width: 140px;" runat="server" Text="Update" CssClass="formbutton" OnClick="BtnUpload_Click" /></td>
</tr>



</table>
</div>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
TargetControlID="UpdatePanel1">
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
<div class="container">
<div class="header">
Loading...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
