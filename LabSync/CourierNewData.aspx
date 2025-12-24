<%@ Page Language="C#" ValidateRequest="false" EnableSessionState="ReadOnly" AutoEventWireup="true" CodeFile="CourierNewData.aspx.cs" Inherits="LabSync_CourierNewData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server"><title>Recipient  Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles()); 
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
</script> 
<script language="javascript" type="text/javascript">
function ValidateFields(type)
{ 
if (document.getElementById("<%=DdlCourier.ClientID%>").value=="Select")
{
alert("Please Select Courier Company!!");
document.getElementById("<%=DdlCourier.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=TxtConsignNo.ClientID%>").value.length<1)
{
alert("Please Enter Consignment No!!");
document.getElementById("<%=TxtConsignNo.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=Txtrecipientname.ClientID%>").value.length<3)
{
alert("Please Enter Recipient Name !!");
document.getElementById("<%=Txtrecipientname.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=Txtmobile.ClientID%>").value.length<10)
{
alert("Please Enter Mobile No !!");
document.getElementById("<%=Txtmobile.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=Txtemail.ClientID%>").value.length>0)
{
 if(!ValidateEmail(document.getElementById('<%=Txtemail.ClientID %>')))
   {
     return false;
   }
}
if (document.getElementById("<%=TxtLoc.ClientID%>").value.length<3)
{
alert("Please Enter Address !!");
document.getElementById("<%=TxtLoc.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=TxtCity.ClientID%>").value.length<3)
{
alert("Please Enter City !!");
document.getElementById("<%=TxtCity.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=TxtPincode.ClientID%>").value.length<3)
{
alert("Please Enter Pincode !!");
document.getElementById("<%=TxtPincode.ClientID%>").focus();
return false;
}
var cdate=document.getElementById('<%=txtFromDate.ClientID %>');
if(cdate.value.length<1)
{
alert('Please Select Courier Dispatch Date !!');
cdate.focus();
return false;
}
if(cdate.value.length>0)
{
if (isDate1(cdate.value)==false)
{
cdate.focus();
return false;
}
}
if (document.getElementById("<%=TxtRemark.ClientID%>").value.length<3)
{
alert("Please Enter Remark !!");
document.getElementById("<%=TxtRemark.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=TxtCourierContent.ClientID%>").value.length<3)
{
alert("Please Enter Courier Contents !!");
document.getElementById("<%=TxtCourierContent.ClientID%>").focus();
return false;
}
if(document.getElementById("<%=FileUpload1.ClientID%>").value.length > 1)
{
var regexpr=/(.JPG|.DOC|.PDF|.doc|.jpg|.pdf)$/;
var flag=true;
if (document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr)==-1) 
 { 
   alert("Only pdf,doc and jpg File Format is Allowed !!");
   return false;
 }
else 
 {
   return true;
 }
}
if(type=='btnsave')
{
document.getElementById("<%=BtnSave.ClientID%>").style.visibility='hidden';    
setTimeout("document.getElementById('<%=BtnSave.ClientID%>').style.visibility='visible'",10000)
}
}
function ValidateMinute()
{
var Min = document.getElementById("<%=TxtMin.ClientID%>").value;
if(parseInt(Min)>59)
{
alert("Minute Field can Input Maximum 59 !!");
document.getElementById("<%=TxtMin.ClientID%>").value="59";
}   
}
function recipientValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}
else if(keyCode >= 48 && keyCode <= 57)
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if((keyCode ==46)||(keyCode ==95)||(keyCode ==38)||(keyCode ==8))
{
return true;
} 	
else
{
	return false;
}
}

function ValidateEmail(Obj)
{
if(!echeck(Obj.value))
{
Obj.focus();
return false;
}
else
{
return true;
}
}
function LoginIdValidate1(eventRef)
{
  var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
     if(keyCode ==32)
     {
        return true; 
     }
    else if(!LoginIdValidate(eventRef))
      {
             return false;
      }
      else
      {
          return true; 
      }
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">
 Add/Update Courier Information</div>
 <table class="content" style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr >
 <td class="contentField" style="width:25%; height: 21px;">Courier<sup>*</sup></td>
 <td style="height: 21px" > <asp:DropDownList ID="DdlCourier" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td>
 </tr>
 <tr >
 <td class="contentField"> Consignment#<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="TxtConsignNo" runat="server" MaxLength="50" ></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentField"> Recipient (Sent To)<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="Txtrecipientname" runat="server" MaxLength="50" Width="90%"></asp:TextBox>
 </td>
 </tr>
 <tr >
 <td class="contentField"> Recipient Mobile/Phone<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="Txtmobile" runat="server" MaxLength="15"></asp:TextBox> 
 </td>
 </tr>
 <tr >
 <td class="contentField"> Recipient Email</td>
 <td >  
  <asp:TextBox ID="Txtemail" runat="server" MaxLength="50" Width="90%"></asp:TextBox>
 </td>
 </tr> 
<tr >
 <td class="contentField">Recipient Address<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="TxtLoc" runat="server" MaxLength="100" Width="90%"></asp:TextBox>
 </td>
 </tr>
<tr >
 <td class="contentField"> City<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="TxtCity" runat="server" MaxLength="50"></asp:TextBox>
 </td>
 </tr>
 <tr >
 <td class="contentField"> Pincode<sup>*</sup></td>
 <td >  
  <asp:TextBox ID="TxtPincode" runat="server" MaxLength="7"></asp:TextBox> 
 </td>
 </tr>
 <tr >
 <td class="contentField"> Courier Dispatch Date-Time<sup>*</sup></td>
 <td > <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
  <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../yui/assets/calbtn.gif"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION:absolute; background-color:#f8f8ff" ></div> 
 <asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
 <asp:ListItem>01</asp:ListItem>
 <asp:ListItem>02</asp:ListItem>
 <asp:ListItem>03</asp:ListItem>
 <asp:ListItem>04</asp:ListItem>
 <asp:ListItem>05</asp:ListItem>
 <asp:ListItem>06</asp:ListItem>
 <asp:ListItem>07</asp:ListItem>
 <asp:ListItem>08</asp:ListItem>
 <asp:ListItem>09</asp:ListItem>
 <asp:ListItem>10</asp:ListItem>
 <asp:ListItem>11</asp:ListItem>
 <asp:ListItem>12</asp:ListItem>
 </asp:DropDownList>
 <asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
 </tr>
 <tr >
 <td class="contentField"> Courier Cost</td>
 <td > 
 <asp:TextBox ID="TxtCourierCost" runat="server" MaxLength="10"></asp:TextBox>
 </td>
 </tr>
 <tr >
 <td class="contentField"> Remarks To Courier<sup>*</sup></td>
 <td > <asp:TextBox ID="TxtRemark" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="5" Width="90%"></asp:TextBox>
</td>
 </tr>
 <tr >
 <td class="contentField"> Courier Content<sup>*</sup></td>
 <td > <asp:TextBox ID="TxtCourierContent" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="5" Width="90%"></asp:TextBox>
 </td>
 </tr>
 <tr >
 <td class="contentField" style="height: 32px"> Upload Doc (PDF,JPG or DOC file < 300 KB)</td>
 <td style="height: 32px"> 
 <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;
  <asp:LinkButton ID="LBDownload" OnClick="LBDownload_OnClick" Font-Size="Small" runat="server"></asp:LinkButton>
 </td>
 </tr>
 </table>
  <asp:Button ID="BtnSave" runat="server" Text="SAVE" CssClass="formbutton"  Width="110px" OnClientClick="return ValidateFields('btnsave');" OnClick="BtnSave_Click"  /> 
  &nbsp;
 <asp:Button ID="BtnActivate" runat="server" Text="Cancel" CssClass="formbutton" Width="110px" Visible="false" OnClientClick="return EnableCourierCompany();"/>
 <br />
  <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="BtnSave" /> 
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
 <br />
 <br />
 </form>
</body>
</html>
