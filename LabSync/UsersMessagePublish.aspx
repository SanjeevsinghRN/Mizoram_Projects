<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UsersMessagePublish.aspx.cs" Inherits="LabSync_UsersMessagePublish" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>News Publishing</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link type="text/css" href="../dhtmlwindow/dhtmlwindow.css" rel="stylesheet" />
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow_1.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
</head>
<script language="javascript" type="text/javascript">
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
 
function ShowFieldVisit()
 { 
 $find('MPE2').show(); 
 return false;
 }


 
</script>
 <script type="text/javascript" language="javascript">
  document.write(getCalendarStyles());
 </script>

<script type="text/javascript" language="javascript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
 </script>
 
 <script type="text/javascript" language="javascript">
 function loadOTNotePreauth(newsid,pubTo)
{
   dhtmlwindow.open("googlebox", "iframe", "../LabSync/EntityNewsPublication.aspx?newsid="+newsid+"&pubTo="+pubTo+"","Roles", "width=900px,height=350px,resize=1,scrolling=1,center=1", "recal")
}
 
 function closepopup()
 {
  var window = dhtmlwindow.open("googlebox", "iframe", "../LabSync/EntityNewsPublication.aspx?newsid="+newsid+"&pubTo="+pubTo+"","Roles", "width=900px,height=350px,resize=1,scrolling=1,center=1")
  window.close();
  return false;
 }
 
 function FormFieldValidate() {

     if (document.getElementById('<%=ddlMessage.ClientID%>').value == "Select Type") {
         alert('Please Select News Type');
         return false;
     }
     var atLeast = 1;
     var CHK = document.getElementById("<%=ChboxNewsPublishTo.ClientID%>");
     var checkbox = CHK.getElementsByTagName("input");
     var counter = 0;
     for (var i = 0; i < checkbox.length; i++) {
         if (checkbox[i].checked) {
             counter++;
         }
     }
     if (atLeast > counter) {
         alert("Please select One Item From News Published To");
         return false;
     }

     var date1 = document.getElementById('<%=TxtStartDate.ClientID %>').value;
     if (date1.length < 10) {
         alert('Please Enter News Start Date');
         document.getElementById('<%=TxtStartDate.ClientID %>').value = "";
         document.getElementById('<%=TxtStartDate.ClientID %>').focus();
         return false;
     }
     if (isDate1(date1) == false) {
         document.getElementById('<%=TxtStartDate.ClientID %>').focus();
         return false;
     }
     var now = new Date();
     now.setDate(now.getDate() - 1);
     var date2 = now.format("dd/MM/yyyy");
     var date1 = document.getElementById('<%=TxtStartDate.ClientID%>').value;
     if (date1.length > 0 && compareDate(date1, date2)) {
         alert("news start date should be greater than or equal to todays Date");
         document.getElementById("<%=TxtStartDate.ClientID%>").focus();
         return false;
     }
     if (document.getElementById('<%=TxtNewsDuration.ClientID %>').value.length < 1) {
         alert('Please Enter News Duration');
         return false;
     }
     if (parseInt(document.getElementById('<%=TxtNewsDuration.ClientID %>').value) < 1) {
         alert('News Duration should be greater than 0');
         document.getElementById('<%=TxtNewsDuration.ClientID %>').focus();
         return false;
     }
     var IsValid = true;
     if (IsValid && document.getElementById('<%=TxtNewsDuration.ClientID %>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=TxtNewsDuration.ClientID%>").value, "News Duration");
     }

     if (document.getElementById('<%=TxtNewsHeading.ClientID %>').value.length < 1) {
         alert('Please Enter News Headings');
         return false;
     }

     if (document.getElementById('<%=TxtNewsHeading.ClientID %>').value.length > 100) {
         alert('Cannot Enter More than 100 Characters');
         return false;
     }
     if (IsValid && document.getElementById('<%=TxtNewsHeading.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtNewsHeading.ClientID%>").value, "News Headings");
     }
     if (document.getElementById('<%=TxtNewsDetails.ClientID %>').value.length < 1) {
         alert('Please Enter News Details');
         return false;
     }
     if (document.getElementById('<%=TxtNewsDetails.ClientID %>').value.length > 1000) {
         alert('Cannot Enter More than 1000 Characters');
         return false;
     }
     if (IsValid && document.getElementById('<%=TxtNewsDetails.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtNewsDetails.ClientID%>").value, "News Details");
     }
     if (!IsValid) {
         return false;
     }
     document.getElementById("<%=btnSave.ClientID%>").style.visibility = 'hidden';
     setTimeout("document.getElementById('<%=btnSave.ClientID%>').style.visibility='visible'", 10000)
 }

function isNumberKey(evt)
{
var charCode = (evt.which) ? evt.which : event.keyCode
if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
 return false;

return true;
}

function validate_checkbox(rdo)
{
 all=document.getElementsByTagName("input");
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 
 if(all[i].checked==true)
 {
 count++;
 }
 }
 }
 if(count>1)
 {
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 all[i].checked=false;
 }
 }
 }
 if(count!=0)
 {
 rdo.checked=true;
 }
}
function AppmtSelectedOrNot()
{
 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 count++;
 if(all[i].checked==true)
 {
 flag=true;
 break;
 }
 }
 }
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a news to publish");
 return false;
 }
}


function btnpublishvalidate()
{
if(validatecheckboxlist())
{
CheckSelectedOrNot();
}
}

function CheckSelectedOrNot()
{

 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 count++;
 if(all[i].checked==true)
 {
 flag=true;
 break;
 }
 }
 }
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a role");
 return false;
 }
}


function compareDate(fromDate,toDate)
{
 var array1=fromDate.split("/");
 var array2=toDate.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var flag=false;
 if(parseInt(year1,10)<parseInt(year2,10))
 {
    return true;
 }
 else if(parseInt(year1,10)==parseInt(year2,10))
 {
    if(parseInt(month1,10)<parseInt(month2,10))
    {
        return true;
    }
    else if(parseInt(month1,10)==parseInt(month2,10))
    {
        if(parseInt(day1,10)<=parseInt(day2,10))
        {
            return true;
        }
        else
        {
            flag=true;
        }
    }
    else
    {
          flag=true;
    }
}
else
{
    flag=true;
}
if(flag)
{
    return false;
}
}

 </script>
<script type="text/javascript">
    if (document.layers) {
        //Capture the MouseDown event.
        document.captureEvents(Event.MOUSEDOWN);

        //Disable the OnMouseDown event handler.
        document.onmousedown = function () {
            return false;
        };
    }
    else {
        //Disable the OnMouseUp event handler.
        document.onmouseup = function (e) {
            if (e != null && e.type == "mouseup") {
                //Check the Mouse Button which is clicked.
                if (e.which == 2 || e.which == 3) {
                    //If the Button is middle or right then disable.
                    return false;
                }
            }
        };
    }

    //Disable the Context Menu event.
    document.oncontextmenu = function () {
        return false;
    };
</script>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<table style="width:100%">
<tr> 
<td colspan="4"> 
<div style="width:100%; " class="headerContent">Users News Publishing </div>
</td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:98%">
<tr>
<td style="width:20%" ><asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">News Type<sup>*</sup></asp:Label></td>
<td style="width:20%"> <asp:DropDownList ID="ddlMessage" runat="server" CssClass="content">
<asp:ListItem Text="Select Type" Selected="True"></asp:ListItem>
<asp:ListItem Text="Regular" ></asp:ListItem>
<asp:ListItem Text="Important"></asp:ListItem>
</asp:DropDownList></td>
<td style="width:25%" ><asp:Label ID="Label2" runat="server" CssClass="contentbold">Acknowledgement Required<sup>*</sup></asp:Label></td>
<td> 
 <asp:RadioButtonList ID="RdAcknowledg" runat="server" RepeatDirection="Horizontal" 
 AutoPostBack="True" RepeatLayout="Flow">
 <asp:ListItem Selected="True" Value="Y">Yes</asp:ListItem>
 <asp:ListItem  Value="N">No</asp:ListItem>
 </asp:RadioButtonList>
 </td>
</tr>
<tr>
<td> <asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="150px">News Publishing To<sup>*</sup></asp:Label>
</td>
<td>
<asp:CheckBoxList ID="ChboxNewsPublishTo" runat="server" RepeatDirection="Horizontal"  CssClass="content">
<asp:ListItem Text="Hospital" Value="H"></asp:ListItem>
<asp:ListItem Text="TPA" Value="T"></asp:ListItem>
</asp:CheckBoxList>
</td>
</tr>
<tr>
 <td> <asp:Label ID="Label7" runat="server" CssClass="contentbold" Width="150px">Start Date<sup>*</sup></asp:Label></td>
<td> <input id="TxtStartDate" runat="server" style="width: 80px" type="text" enableviewstate="true"
 maxlength="10" /><a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=TxtStartDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img
 alt="" src="../images/calendar.jpg" /></a>
 <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  onmouseout='date1()'/>
 </td>
<td> <asp:Label ID="Label8" runat="server" CssClass="contentbold" Width="150px">News Duration(Days)<sup>*</sup></asp:Label></td>
<td><asp:TextBox ID="TxtNewsDuration" runat="server"  MaxLength="3" Width="76%"/></td>
</tr>
<tr>
<td ><asp:Label ID="Label5" runat="server" CssClass="contentbold" Width="150px">News Headings<sup>*</sup></asp:Label></td>
<td colspan="3"> <asp:TextBox ID="TxtNewsHeading" runat="server" MaxLength="100" Width="90%"/></td>
</tr>
<tr>
<td ><asp:Label ID="Label6" runat="server" CssClass="contentbold" Width="150px">News Details<sup>*</sup></asp:Label></td>
<td colspan="3"> <asp:TextBox ID="TxtNewsDetails" runat="server" MaxLength="1000" Width="90%" TextMode="MultiLine"/></td>
</tr>
<tr>
<td><asp:Button ID="btnSave" runat="server" Text="Submit" OnClick="btnSave_Click" OnClientClick="return FormFieldValidate();" CssClass="formbutton"/> 
&nbsp;&nbsp;<asp:Button ID="BtnClear" runat="server" Text="Clear" OnClick="BtnClear_Click" CssClass="formbutton"/>
</td>
<td colspan="3"></td>
</tr>
<tr>
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GV_Message" />
</Triggers>
</asp:UpdatePanel> 
</td>
</tr>
<tr align="left">
<td colspan="4">
<br/>
 <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <ContentTemplate>
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold" Width="150px"/>
 <asp:GridView CssClass="content" ID="GV_Message" runat="server" Width="100%" PageSize="20" CaptionAlign="Left" DataSourceID="ObjectDataSource1" AllowPaging="true"
 AutoGenerateColumns="False" AllowSorting="True" OnRowCommand="GV_Message_RowCommand"  AlternatingRowStyle-BackColor="GhostWhite" 
 OnSelectedIndexChanged="GV_Message_SelectedIndexChanged" DataKeyNames="NEWS_ID,ISACTIVE" OnRowDataBound="GV_Message_OnRowDataBound" OnPageIndexChanging="GV_Message_PageIndexChanging" >
 <Columns>
<asp:BoundField DataField="News_Type" HeaderText="News Type" SortExpression="News_Type" />
<asp:BoundField DataField="News_Heading" HeaderText="News Heading"></asp:BoundField>
<asp:BoundField DataField="Start_Date" HeaderText="Start Date" SortExpression="Start_Date"></asp:BoundField>
<asp:BoundField DataField="End_Date" HeaderText="End Date" SortExpression="End_Date"></asp:BoundField>
<asp:BoundField DataField="PUBLISHED_BY" HeaderText="Published By" SortExpression="PUBLISHED_BY"></asp:BoundField>
<asp:BoundField DataField="Created_Date" HeaderText="Created Date" SortExpression="Created_Date"></asp:BoundField>
<asp:BoundField DataField="PUBLISHEDTO" HeaderText="Publising To"></asp:BoundField>
<asp:CommandField ShowSelectButton="True" SelectText="Edit/View" />
<asp:TemplateField HeaderText="Status">
<ItemTemplate>
<asp:LinkButton ID="lnkBtnEnable" runat="server" CommandName="Enable" ToolTip='<%#Eval("ISACTIVE")%>'></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Publish">
<ItemTemplate>
<asp:HyperLink id="lnkBtnpublish" NavigateUrl="" runat="server" Text="Publish"></asp:HyperLink>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnSave" />
<asp:AsyncPostBackTrigger ControlID="BtnClear" />
<asp:AsyncPostBackTrigger ControlID="GV_Message" />
<asp:AsyncPostBackTrigger ControlID="RdAcknowledg" />
</Triggers>
</asp:UpdatePanel> 
</td>
</tr>
</table>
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </form>
</body>
</html>
