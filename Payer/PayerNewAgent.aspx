<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerNewAgent.aspx.cs" Inherits="Payer_PayerNewAgent"  ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Agent Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function Email_validation(Ctrl)
{
    var exp = new RegExp("\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*");
    if(Ctrl !="")
    { 
          var x = Ctrl.match(exp);            
          if (x == null)
          {
              return false;
          }
          else
          {
             return true;
          }
    }
}
 function ValidateDate()
 {
	var dt=document.getElementById('<%=txtFromDate.ClientID %>');
    var	dt1=document.getElementById('<%=txtToDate.ClientID %>');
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
    return true
    }
    return true
 }
function AccountValidate(eventRef)
{        
       var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
       if(keyCode >= 48 && keyCode <= 57 ||keyCode >= 65 && keyCode <= 90 ||keyCode >= 97 && keyCode <= 122)
       {
       return true;
       }
       if(keyCode == 8 || keyCode == -1 ||keyCode == 45 ||keyCode ==32)
       {
       return true;
       }
       else
       {
               return false;
       }
}
 
 
 
 </script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
 <script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 
 </script>
 <script language="javascript" type="text/javascript">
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
  return maxdate(36600); 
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
 alert("Difference between From Date and To Date should be  less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
 else
 {
 return true;
 }
}
} 

function ValidateFields()
 {
 var str="<";
var str1="/>";
var str2="--";
var str3=";"; 
var agent=document.getElementById('<%=Txtagentname.ClientID %>').value;
 if((agent.indexOf(str)>=0)||(agent.indexOf(str1)>=0)||(agent.indexOf(str2)>=0)||(agent.indexOf(str3)>=0))
 {
  alert("Please Remove Special Char('<','/>',';','--') From Agent Name !!");
  document.getElementById('<%=Txtagentname.ClientID %>').focus();
  return false;
 }
 if(document.getElementById('<%=Txtagentname.ClientID %>').value<3)
 {
 alert("Please Enter Agent Name !!");
 document.getElementById('<%=Txtagentname.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=TxtagentMob.ClientID %>').value.length<10)
 {
 alert("Please Enter Agent Mobile No(min 10 Dig.) !!");
 document.getElementById('<%=TxtagentMob.ClientID %>').focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=TxtagentMob.ClientID%>').value)))
 {
 alert("Please Enter Agent Mobile No. in Numbers !!");
 document.getElementById("<%=TxtagentMob.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=DDLBranchZone.ClientID %>').value=="0")
 {
 alert("Please Select Branch Zone !!");
 document.getElementById('<%=DDLBranchZone.ClientID %>').focus();
 return false;
 }
 if((document.getElementById('<%=DdlBranch.ClientID %>').value=="0")||(document.getElementById('<%=DdlBranch.ClientID %>').value==""))
 {
 alert("Please Select Branch !!");
 document.getElementById('<%=DdlBranch.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=Txtagentmgr.ClientID %>').value<3)
 {
 alert("Please Enter Agent Manager !!");
 document.getElementById('<%=Txtagentmgr.ClientID %>').focus();
 return false;
 }
 if((document.getElementById('<%=TxtMgrMob.ClientID%>').value.length >0) && document.getElementById('<%=TxtMgrMob.ClientID%>').value.length <10)
 {
 alert("Please Enter Manager Mobile No.(min 10 Dig.) !!");
 document.getElementById("<%=TxtMgrMob.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=TxtMgrMob.ClientID%>').value)) && document.getElementById('<%=TxtMgrMob.ClientID%>').value.length >0)
 {
 alert("Please Enter Manager Mobile No. in Numbers !!");
 document.getElementById("<%=TxtMgrMob.ClientID%>").focus();
 return false;
 }
  if(document.getElementById('<%=TxtIdcardno.ClientID%>').value.length<3)
{
 alert('Please Enter Agent Photo ID Card Number !!');
 document.getElementById("<%=TxtIdcardno.ClientID%>").focus();
 return false;
}
 if(document.getElementById('<%=Txtaddress.ClientID %>').value<3)
 {
 alert("Please Enter Address !!");
 document.getElementById('<%=Txtaddress.ClientID %>').focus();
 return false;
 }
 
 if(document.getElementById('<%=Txtcity.ClientID %>').value<3)
 {
 alert("Please Enter City !!");
 document.getElementById('<%=Txtcity.ClientID %>').focus();
 return false;
 }
 if((document.getElementById('<%=Txtpincode.ClientID%>').value.length >0) && document.getElementById('<%=Txtpincode.ClientID%>').value.length <3)
 {
 alert("Please Enter PinCode(min 3 Dig.) !!");
 document.getElementById("<%=Txtpincode.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=Txtpincode.ClientID%>').value)) && document.getElementById('<%=Txtpincode.ClientID%>').value.length >0)
 {
 alert("Please Enter pincode in Numbers !!");
 document.getElementById("<%=Txtpincode.ClientID%>").focus();
 return false;
 }
 if((document.getElementById('<%=Txtphone.ClientID%>').value.length >0) && document.getElementById('<%=Txtphone.ClientID%>').value.length <8)
 {
 alert("Please Enter Telephon No.(min 8 Dig.) !!");
 document.getElementById("<%=Txtphone.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=Txtphone.ClientID%>').value)) && document.getElementById('<%=Txtphone.ClientID%>').value.length >0)
 {
 alert("Please Enter Telephon No. in Numbers !!");
 document.getElementById("<%=Txtphone.ClientID%>").focus();
 return false;
 }
  if(isNaN(parseInt(document.getElementById('<%=Txtfax.ClientID%>').value)) && document.getElementById('<%=Txtfax.ClientID%>').value.length >0)
 {
 alert("Please Enter Fax No. in Numbers !!");
 document.getElementById("<%=Txtfax.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=Txtemail.ClientID %>').value<3)
 {
 alert("Please Enter Email !!");
 document.getElementById('<%=Txtemail.ClientID %>').focus();
 return false;
 } 
 if(! chkSpecialChars1('Txtagentname'))
 {
 return false; 
 }
 if(!Email_validation(document.getElementById('<%=Txtemail.ClientID %>').value))
 {
  alert ("Enter Valid Email address");
  document.getElementById('<%=Txtemail.ClientID %>').focus();
  return false; 
 }
 if(!ValidateDate())
 {
 return false; 
 }
 }

function ConfirmChange()
 {
 var btntext=document.getElementById('<%=BtnActivate.ClientID %>').value; 
 if(confirm("Are You sure to "+btntext+" the Agent ?"))
 {return true;
 }
 else
 {return false; 
 }
 }

function ValidateFileExt()
{
 var filename = document.getElementById('<%=FileUpload1.ClientID%>').value; 
if(filename.length>1)
{
 var regexpr=/(.gif|.jpg|.bmp|.png|.GIF|.JPG|.BMP|.PNG)$/; 

 if (filename.search(regexpr)==-1) 
 { 
 var dot = filename.lastIndexOf("."); 
 var extension = filename.substr(dot,filename.length); 
 alert(extension+" File Not Allowed... Please Upload an Image File !!"); 
 return false;
 } 
}
else
{
alert("Please Select One Image File !!");
return false;
}
}

</script> 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">
    <asp:Label ID="LblAgentHeader" runat="server" >Add New Agent</asp:Label></div>
 <table style="width:100%" class="content">
 <tr class="contentBack">
<td class="contentField">Agent Name<sup>*</sup></td>
 <td> <asp:TextBox ID="Txtagentname" runat="server" MaxLength="25" Width="98%"></asp:TextBox></td>
 <td class="contentField">Agent Mobile<sup>*</sup></td>
 <td><asp:TextBox ID="TxtagentMob" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
</tr>
 <tr>
 <td class="contentField" style="width:25%">Branch Zone<sup>*</sup></td>
 <td style="width:25%"><asp:DropDownList ID="DDLBranchZone" runat="server" Width="98%" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DDLBranchZone_SelectedIndexChanged">
 </asp:DropDownList> </td>
 <td class="contentField" style="width:25%"> Branch Name<sup>*</sup></td>
 <td style="width:25%">  <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> <asp:DropDownList ID="DdlBranch" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>   
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DDLBranchZone" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr class="contentBack">
<td class="contentField">Agent Manager<sup>*</sup></td>
 <td> <asp:TextBox ID="Txtagentmgr" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtagentmgr')"></asp:TextBox></td>
 <td class="contentField">Manager Mobile</td>
 <td><asp:TextBox ID="TxtMgrMob" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
</tr>
<tr>
 <td class="contentField">
 Agent Gender<sup>*</sup></td>
 <td><asp:DropDownList ID="ddlsex" runat="server">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList>
</td>
 <td class="contentField">
 Agent Photo ID Card<sup>*</sup></td>
<td><asp:DropDownList id="DDlphotoID" Width="40%" runat="server" CssClass="content">
</asp:DropDownList>  <asp:TextBox ID="TxtIdcardno" runat="server" MaxLength="30" Width="55%" onblur="return chkSpecialChars('TxtIdcardno')"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Agent Marital Status</td>
 <td><asp:DropDownList id="ddlmarital" runat="server" CssClass="content">
 
 </asp:DropDownList> 
 </td>
 <td class="contentField" colspan="2">
     Agent Photo:  <img alt="" src="" id="userimage" runat="server" />&nbsp;
     <asp:FileUpload ID="FileUpload1" runat="server" onchange="return ValidateFileExt();" /> 
     <asp:Button ID="BtnUpload" runat="server" Text="Upload" CssClass="formbuttonb" OnClientClick="return ValidateFileExt();" OnClick="BtnUpload_Click" />
 </td> 
 </tr>
 <tr >
 <td class="contentField">
 Father Name</td>
 <td><asp:TextBox ID="TxtFather" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtFather')"></asp:TextBox></td>
 <td class="contentField">Mother Name</td>
 <td><asp:TextBox ID="TxtMother" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtMother')"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Husband/Wife</td>
 <td><asp:TextBox ID="Txthusband" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txthusband')"></asp:TextBox></td>
 <td class="contentField"></td>
 <td></td>
 </tr> 
 <tr>
 <td class="contentField">Agent Address<sup>*</sup></td>
 <td colspan="3"> <asp:TextBox ID="Txtaddress" runat="server" MaxLength="100" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Agent City<sup>*</sup> </td>
 <td><asp:TextBox ID="Txtcity" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtcity')"></asp:TextBox></td>
 <td class="contentField">PinCode</td>
 <td><asp:TextBox ID="Txtpincode" runat="server" MaxLength="7" Width="98%"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Agent State</td>
 <td><asp:TextBox ID="Txtstate" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtstate')"></asp:TextBox></td>
 <td class="contentField">
  Agent Country</td>
 <td><asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtcountry')"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Agent Telephone No.</td>
 <td><asp:TextBox ID="Txtphone" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 Agent Fax No.</td>
 <td><asp:TextBox ID="Txtfax" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Agent Email<sup>*</sup></td>
 <td><asp:TextBox ID="Txtemail" runat="server" MaxLength="50" Width="98%"></asp:TextBox>
 </td>
 <td class="contentField">
 Agent Website</td>
 <td><asp:TextBox ID="Txtwebsite" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField">
 Agent Start Date</td>
 <td><input id="txtFromDate" runat="server" style="width: 121px"  maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> 
</td>
 <td class="contentField">
 Agent Closure Date</td>
 <td><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a> 
 </td>
 </tr>
 <tr >
<td class="contentField" >
 Agent's Bank Name</td>
<td >
<asp:TextBox ID="txtbankname" runat="server" Width="98%" MaxLength="50" onblur="return chkSpecialChars('txtbankname')"></asp:TextBox></td>
<td class="contentField" >
     <asp:Label ID="LabelBankIFSCCode" runat="server">Bank Branch IFSC Code/ Bank Branch Code</asp:Label>
  </td>
 <td >
 <asp:TextBox ID="Txtbankmicr" runat="server" Width="98%" MaxLength="10" onblur="return chkSpecialChars('Txtbankmicr')"></asp:TextBox>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Agent Bank A/C No.</td>
 <td>
 <asp:TextBox ID="Txtbankac" runat="server" style="width:98%;" MaxLength="20" onblur="return chkSpecialChars('Txtbankac')"></asp:TextBox>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:TextBox ID="txtbankcity" runat="server" style="width:98%;" MaxLength="50" onblur="return chkSpecialChars('txtbankcity')"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Agent Type</td>
 <td>
 <asp:DropDownList id="DdlAgentType" Width="98%" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 <td class="contentField">
 Agent ID No.
 </td>
 <td><asp:TextBox ID="TxtAgentIDNo" runat="server" style="width:98%;" MaxLength="50" onblur="return chkSpecialChars('TxtAgentIDNo')"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Remarks</td>
 <td colspan="3"><asp:TextBox ID="Txtremarks" runat="server" MaxLength="200" Width="98%"></asp:TextBox></td>
 </tr>
 </table>
 <br /> 
 <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" Width="110px" Visible="false" OnClick="BtnSaveEdit_Click" OnClientClick="return ValidateFields();"/> &nbsp;
 <asp:Button ID="BtnActivate" runat="server" Text="Enable" CssClass="formbutton" Width="110px" Visible="false" OnClick="BtnActivate_Click" OnClientClick="return ConfirmChange();"/>
 <br />
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label> 
    <div style="height:100px"></div>
    
 </form>
</body>
</html>
