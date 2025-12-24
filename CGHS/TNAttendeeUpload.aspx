<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TNAttendeeUpload.aspx.cs" Inherits="CGHS_TNAttendeeUpload" EnableEventValidation="false"  ValidateRequest="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
   <title>Attendee Bulk Upload</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
function validateFields() 
{ 
if(document.getElementById('<%=txtgreen.ClientID%>').value.length < 1)
{
alert("Please Enter Total No Of Attendees");
document.getElementById("<%=txtgreen.ClientID%>").focus();
return false;
}
    if (document.getElementById('<%=txtgreen.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtgreen.ClientID%>").value, "Total No Of Attendees")) {
            return false;
        }
    }

if(document.getElementById('<%=txtpink.ClientID%>').value.length < 1)
{
alert("Please Enter Total No Of Referred Attendees");
document.getElementById("<%=txtpink.ClientID%>").focus();
return false;
}
    if (document.getElementById('<%=txtpink.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtpink.ClientID%>").value, "Total No Of Referred Attendees")) {
            return false;
        }
    }

if(document.getElementById('<%=txtorange.ClientID%>').value.length < 1)
{
alert("Please Enter Total No Of Non Referred Attendees");
document.getElementById("<%=txtorange.ClientID%>").focus();
return false;
} 
    if (document.getElementById('<%=txtorange.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtorange.ClientID%>").value, "Total No Of Non Referred Attendees")) {
            return false;
        }
    }

if(document.getElementById("<%=FileUpload1.ClientID%>").value.length<3)      
{
alert("Please SelectUpload File");
document.getElementById("<%=FileUpload1.ClientID%>").focus();
return false;
}

var regexpr=/(.xls|.XLS|.xlsx)$/;
 var control=new Array("<%=FileUpload1.ClientID%>");
 var flag=true; 
   for(i=0;i<2;i++)
   { 
     if(document.getElementById(control[i]))
      {
        if(document.getElementById(control[i]).value.length>3)
         {
          if (document.getElementById(control[i]).value.search(regexpr)==-1) 
           {
             flag=false;
             break;
           }
         }
      } 
    } 
     if(!flag)
     {
         alert("Only .XLS,.xlsx File Format is Allowed");
         return false;
     }

  
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
setTimeout('ShowButton()',10000);
}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 46 || keyCode == 45 || keyCode==95 )
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

function chkSpecialChars(cntrl)
{
   var input=document.getElementById(cntrl).value;
   var iChars = "!@#$%^&*()+=[]\\\',{}|\":<>?;-_.";
       for (var i = 0; i < input.length; i++)
       {
           if (iChars.indexOf(input.charAt(i)) != -1)
           {
           alert ("Please Remove Special characters And Try Again.");
           document.getElementById(cntrl).value="";
           document.getElementById(cntrl).focus();
           return false;
           }
       }
   return true;
  
}
 
   function Calcilate()
   {    
    var total= document.getElementById('<%=txtgreen.ClientID%>');
    var totalRefattendees= parseInt(document.getElementById('<%=txtorange.ClientID%>').value);
    if(document.getElementById('<%=txtorange.ClientID%>').value.length >0)
     {
       total.value=totalRefattendees ;
     }
      var totalNonRefattendees= parseInt(document.getElementById('<%=txtpink.ClientID%>').value);
    if(document.getElementById('<%=txtpink.ClientID%>').value.length >0 )
     {
       total.value=totalNonRefattendees ;
     }
       if(document.getElementById('<%=txtpink.ClientID%>').value.length >0 && document.getElementById('<%=txtorange.ClientID%>').value.length >0) 
       {       
         total.value= totalRefattendees+totalNonRefattendees;
      }
   }

    function allownumbers(e) {
        var a = e.charCode;
        if (a == 0) { return; }
        return ((a >= 48 && a <= 57));
    }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" >
 <tr class="headerContent" >
 <td colspan="4" >
<table  cellspacing="0" style="width:100%;">
<tr >
<td style="width:40%">Attendee Bulk Upload </td>

<td align="left" style="width:40%">
<asp:Button ID="btnReferredAttendeeBulkUpload" runat="server" Text="Referred Attendee Bulk Upload" OnClick="Onclick_btnReferredAttendeeBulkUpload" CssClass="formbutton"/>
 </td>
</tr>
</table>

 </td> 
 </tr>
 <tr class="headerContent">
 <td style="width:20%">Total Referred Attendees <sup>*</sup></td>
 <td style="width:20%">Total Non Referred Attendees<sup>*</sup></td>
 <td style="width:20%">Total Attendees<sup>*</sup></td>
<td style="width:40%">Upload Excel<sup>*</sup></td>
 </tr>
 <tr>
 <td>
  <asp:TextBox ID="txtorange" runat="server" MaxLength="12" onblur="return chkSpecialChars('txtorange')" onchange='return Calcilate();' OnKeyPress="javascript:return allownumbers(event);"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtpink" runat="server" MaxLength="12" onblur="return chkSpecialChars('txtpink')"  onchange='return Calcilate();' OnKeyPress="javascript:return allownumbers(event);"></asp:TextBox> 
 
 </td>
 <td>

 <asp:TextBox ID="txtgreen" runat="server" MaxLength="12" onblur="return chkSpecialChars('txtgreen')"  OnKeyPress="javascript:return allownumbers(event);"></asp:TextBox> 
 </td>
 <td> 
 <asp:FileUpload ID="FileUpload1" runat="server" />
 </td>
 </tr>
 <tr>
<td  colspan="4">
<asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Update" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_CLick"    />
<br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 
  </contenttemplate>
 <Triggers> 
<asp:PostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView ID="GVAttendee" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" OnRowCommand="GVAttendee_RowCommand">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns> 
 <asp:BoundField DataField="TOTOALATTENDESSREF" HeaderText="Total No Of Referred Attendees" />
 <asp:BoundField DataField="TOTOALATTENDESSNONREF" HeaderText="Total No Of Non Referred Attendees"  />
 <asp:BoundField DataField="TOTOALATTENDESS" HeaderText="Total No Of Attendees" />
 <asp:BoundField DataField="ATTENDEEUPLOADEXCEL" HeaderText="Uploaded Excel" />
 <asp:BoundField DataField="ATTENDEEUPLOADBY" HeaderText="Uploaded By" />
 <asp:BoundField DataField="ATTENDEEUPLOADTIME" HeaderText="Uploaded Time" />
<%--<asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
 <HeaderStyle Width="12%" />
</asp:CommandField>--%>
<asp:TemplateField HeaderText="Download" HeaderStyle-Width="25%"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("ATTENDEEUPLOADEXCEL")%>' Text="Download" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView>

 </td>
 </tr>
 </table>
 <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
 </ajaxToolkit:UpdatePanelAnimationExtender>--%> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
    </form>
</body>
</html>
