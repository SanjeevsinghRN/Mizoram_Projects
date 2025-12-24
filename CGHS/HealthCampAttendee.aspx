<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampAttendee.aspx.cs" Inherits="CGHS_HealthCampAttendee" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Health Camp Attendees</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function Validatesearch()
{
    var txtid =document.getElementById("<%=txtCampId.ClientID%>");
    var searchtxt = document.getElementById("<%=Textsearch.ClientID%>").value;
    if((txtid.value=='Enter Camp Id') && searchtxt.length<3)
    {
    alert("Please Enter Health Camp Id Or Search Input of atleast 3 Character !!");
    return false;
    }
}

function CampIdSelected(source, eventArgs ) 
 {
  var payerid=document.getElementById('<%=HidPayerId.ClientID %>'); 
     var txtid=source.get_element().id;
     document.getElementById(txtid).value=""; 
     var camprefno=eventArgs.get_value();
     if(camprefno.length>3)
     { 
        document.getElementById(txtid).value=camprefno; 
        payerid.value=camprefno;
     }
}

function modifyLinkHref()
{
 var newattendeelink = document.getElementById("a_newattendee");
 var myTextBox = document.getElementById("<%=txtCampId.ClientID%>");
 newattendeelink.href = "HealthCampNewAttendee.aspx?refno="+myTextBox.value;
}

function chkSpecialChars(txtbx)
{
    var input=document.getElementById(txtbx).value;
    var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
    for (var i = 0; i < input.length; i++)
    {
        if (iChars.indexOf(input.charAt(i)) != -1)
        {
            alert ("Please Remove Special characters And Try Again.!!");
            document.getElementById(txtbx).value="";
            document.getElementById(txtbx).focus();
            return false;
        }
    }
return true;
} 
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<div style="width:100%; text-align:center" class="headerContent">Health Camp Attendees for Camp Id:<asp:Label ID="lblAttendeeHeader" runat="server"></asp:Label>
<a runat="server" id="a_newattendee" class="formbutton">Add New Attendee</a>
<a runat="server" id="a_bulkupload" class="formbutton" href="HC_AttendeeBulkUpload.aspx">Attendee Bulk Upload</a>
 <input type="hidden" id="HidPayerId" runat="server" />
</div>
</ContentTemplate>
</asp:UpdatePanel>
<table class="content" width="100%">
<tr>
<td class="contentField" style="width:10%">Health Camp Id</td>
<td class="contentField" style="width:20%"><asp:TextBox ID="txtCampId" runat="server" MaxLength="12" Width="98%" AutoPostBack="true" OnTextChanged="txtCampId_OnTextChanged" onkeyup="modifyLinkHref();" onblur=" return chkSpecialChars('txtCampId');"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetRefNo" ServicePath="~/CGHS/GetHealthCampIdAuto.asmx" TargetControlID="txtCampId" OnClientItemSelected ="CampIdSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtCampId" WatermarkText="Enter Camp Id" WatermarkCssClass="watermarked" />
</td>
<td class="contentField" style="width:5%"></td>
<td class="contentField" style="width:64%;text-align:left">
<asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50" onblur=" return chkSpecialChars('Textsearch');"></asp:TextBox>
<asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
</td> 
 </tr>
 <tr>
 <td style="vertical-align:top; text-align:center" colspan="4">
 <br />
 <br /> 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="gdAttendees" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" DataKeyNames="refno,ATTENDEE_ID" 
 OnRowDataBound="gdAttendees_OnRowDataBound" OnRowCommand="gdAttendees_RowCommand">
 <Columns>
 <asp:HyperLinkField DataTextField="ATTENDEE_ID" HeaderText="ATTENDEE ID" DataNavigateUrlFields="refno,ATTENDEE_ID" 
 DataNavigateUrlFormatString="HealthCampNewAttendee.aspx?refno={0}&attendeeid={1}" SortExpression="ATTENDEE_ID" />
<asp:BoundField DataField="ATTENDEE" HeaderText="NAME" SortExpression="ATTENDEE" />
<asp:BoundField HeaderText="PATIENT TYPE" DataField="PATIENT_TYPE" SortExpression="PATIENT_TYPE"/>
<asp:BoundField HeaderText="CARD NO" DataField="CARD_NO" SortExpression="CARD_NO"/>
<asp:BoundField HeaderText="SMART CARD NO" DataField="SMART_CARD_NO" SortExpression="SMART_CARD_NO" />
<asp:BoundField HeaderText="CONTACT NO" DataField="CONTACT_NO" SortExpression="CONTACT_NO"/>
<asp:BoundField HeaderText="REFFERAL HOSPITAL" DataField="REFFERED_HOSP_NAME" SortExpression="REFFERED_HOSP_NAME"/>
<%--<asp:HyperLinkField DataTextField="refno" HeaderText="REFFERAL CARD" DataNavigateUrlFields="refno,ATTENDEE_ID" 
 DataNavigateUrlFormatString="HealthCampNewAttendee.aspx?refno={0}&attendeeid={1}" SortExpression="refno" />--%>
 <asp:TemplateField HeaderText="REFFERAL CARD"> 
 <ItemTemplate>
  <asp:LinkButton ID="LBRefferalCard" runat="server" CommandName="Download" Text='<%# Eval("refno") %>' ></asp:LinkButton>
</ItemTemplate>
 </asp:TemplateField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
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
 </form>
</body>
</html>
