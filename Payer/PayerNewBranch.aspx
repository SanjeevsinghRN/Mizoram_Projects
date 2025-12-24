<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerNewBranch.aspx.cs" Inherits="Payer_PayerNewBranch" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Payer Branch Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function ValidateDate()
 {
 var dt=document.getElementById('<%=txtFromDate.ClientID %>'); 
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }  
 return true
 }
 return true
 }
 
 function ValidateFields()
 {
     if(document.getElementById('<%=TxtBranchName.ClientID %>').value<3)
     {
     alert("Please Enter Branch Name !!");
     document.getElementById('<%=TxtBranchName.ClientID %>').focus();
     return false;
     } 
     if(document.getElementById('<%=DDLBranchZone.ClientID %>').value=="0")
     {
     alert("Please Select Branch Zone !!");
     document.getElementById('<%=DDLBranchZone.ClientID %>').focus();
     return false;
     }
     if(document.getElementById('<%=TxtBranchMgr.ClientID %>').value<3)
     {
     alert("Please Enter Branch Manager !!");
     document.getElementById('<%=TxtBranchMgr.ClientID %>').focus();
     return false;
     }
      if(document.getElementById('<%=TxtMgrMob.ClientID %>').value<3)
     {
     alert("Please Enter Manager Mob No. !!");
     document.getElementById('<%=TxtMgrMob.ClientID %>').focus();
     return false;
     }
     if(document.getElementById('<%=Txtaddress.ClientID %>').value<3)
     {
     alert("Please Enter Branch Address !!");
     document.getElementById('<%=Txtaddress.ClientID %>').focus();
     return false;
     }
     
     if(document.getElementById('<%=Txtcity.ClientID %>').value<3)
     {
     alert("Please Enter City !!");
     document.getElementById('<%=Txtcity.ClientID %>').focus();
     return false;
     }
 
     if(document.getElementById('<%=Txtemail.ClientID %>').value<3)
     {
     alert("Please Enter Branch Email !!");
     document.getElementById('<%=Txtemail.ClientID %>').focus();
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
     if(!validateInput('BtnSaveEdit','OnClick'))
      {
      return false;
      }
         
 }
 
 function ConfirmChange()
 {
 var btntext=document.getElementById('<%=BtnActivate.ClientID %>').value; 
 if(confirm("Are You sure to "+btntext+" the Branch ?"))
 {return true;
 }
 else
 {
 return false; 
 }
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
 
 </script>

<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");


function ValidateInput(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode == 60 )
	{
	return false;
	alert('Please Enter Valid Branch Input')
	}
}

function validateInput(txtbx,eventname)
{
    var BranchMgr=document.getElementById('<%=TxtBranchMgr.ClientID %>').value;
    var address=document.getElementById('<%=Txtaddress.ClientID %>').value;
    var city=document.getElementById('<%=Txtcity.ClientID %>').value;
    var state=document.getElementById('<%=Txtstate.ClientID %>').value;
    var country=document.getElementById('<%=Txtcountry.ClientID %>').value;
    var fax=document.getElementById('<%=Txtfax.ClientID %>').value;
    var email=document.getElementById('<%=Txtemail.ClientID %>').value;
    var website=document.getElementById('<%=Txtwebsite.ClientID %>').value;
    var FromDate=document.getElementById('<%=txtFromDate.ClientID %>').value;
    var startby=document.getElementById('<%=Txtstartby.ClientID %>').value;
    var bankname=document.getElementById('<%=Txtbankname.ClientID %>').value;
    var bankmicr=document.getElementById('<%=Txtbankmicr.ClientID %>').value;
    var bankac=document.getElementById('<%=Txtbankac.ClientID %>').value;
    var bankcity=document.getElementById('<%=Txtbankcity.ClientID %>').value;
     var remarks=document.getElementById('<%=Txtremarks.ClientID %>').value;      
    var str="<";
    var str1="/>";
    var str2="--";
    var str3=";";
    if((BranchMgr.indexOf(str)>=0)||(BranchMgr.indexOf(str1)>=0)||(BranchMgr.indexOf(str2)>=0)||(BranchMgr.indexOf(str3)>=0))
   {
        alert("Please Enter valid Branch manager Input !!");
        document.getElementById('<%=TxtBranchMgr.ClientID %>').value="";
         document.getElementById('<%=TxtBranchMgr.ClientID %>').focus();
        return false;
   }
     if((address.indexOf(str)>=0)||(address.indexOf(str1)>=0)||(address.indexOf(str2)>=0)||(address.indexOf(str3)>=0))
   {
        alert("Please Enter valid Address  Input !!");
        document.getElementById('<%=Txtaddress.ClientID %>').value="";
         document.getElementById('<%=Txtaddress.ClientID %>').focus();
        return false;
   }
     if((city.indexOf(str)>=0)||(city.indexOf(str1)>=0)||(city.indexOf(str2)>=0)||(city.indexOf(str3)>=0))
   {
        alert("Please Enter valid city Input !!");
        document.getElementById('<%=Txtcity.ClientID %>').value="";
         document.getElementById('<%=Txtcity.ClientID %>').focus();
        return false;
   }
     if((state.indexOf(str)>=0)||(state.indexOf(str1)>=0)||(state.indexOf(str2)>=0)||(state.indexOf(str3)>=0))
   {
        alert("Please Enter valid state Input !!");
        document.getElementById('<%=Txtstate.ClientID %>').value="";
         document.getElementById('<%=Txtstate.ClientID %>').focus();
        return false;
   }
     if((country.indexOf(str)>=0)||(country.indexOf(str1)>=0)||(country.indexOf(str2)>=0)||(country.indexOf(str3)>=0))
   {
        alert("Please Enter valid country Input !!");
        document.getElementById('<%=Txtcountry.ClientID %>').value="";
         document.getElementById('<%=Txtcountry.ClientID %>').focus();
        return false;
   }
     if((fax.indexOf(str)>=0)||(fax.indexOf(str1)>=0)||(fax.indexOf(str2)>=0)||(fax.indexOf(str3)>=0))
   {
        alert("Please Enter valid Fax Input !!");
        document.getElementById('<%=Txtfax.ClientID %>').value="";
         document.getElementById('<%=Txtfax.ClientID %>').focus();
        return false;
   }
       if((email.indexOf(str)>=0)||(email.indexOf(str1)>=0)||(email.indexOf(str2)>=0)||(email.indexOf(str3)>=0))
   {
        alert("Please Enter valid Email Input !!");
        document.getElementById('<%=Txtemail.ClientID %>').value="";
         document.getElementById('<%=Txtemail.ClientID %>').focus();
        return false;
        
   }
   
       if((website.indexOf(str)>=0)||(website.indexOf(str1)>=0)||(website.indexOf(str2)>=0)||(website.indexOf(str3)>=0))
   {
        alert("Please Enter valid Website Input !!");
        document.getElementById('<%=Txtwebsite.ClientID %>').value="";
         document.getElementById('<%=Txtwebsite.ClientID %>').focus();
        return false;
   }
   
       if((FromDate.indexOf(str)>=0)||(FromDate.indexOf(str1)>=0)||(FromDate.indexOf(str2)>=0)||(FromDate.indexOf(str3)>=0))
   {
        alert("Please Enter valid FromDate Input !!");
        document.getElementById('<%=txtFromDate.ClientID %>').value="";
         document.getElementById('<%=txtFromDate.ClientID %>').focus();
        return false;
   }
   
       if((startby.indexOf(str)>=0)||(startby.indexOf(str1)>=0)||(startby.indexOf(str2)>=0)||(startby.indexOf(str3)>=0))
   {
        alert("Please Enter valid startby Input !!");
        document.getElementById('<%=Txtstartby.ClientID %>').value="";
         document.getElementById('<%=Txtstartby.ClientID %>').focus();
        return false;
   }
   
       if((bankname.indexOf(str)>=0)||(bankname.indexOf(str1)>=0)||(bankname.indexOf(str2)>=0)||(bankname.indexOf(str3)>=0))
   {
        alert("Please Enter valid Bankname Input !!");
        document.getElementById('<%=Txtbankname.ClientID %>').value="";
         document.getElementById('<%=Txtbankname.ClientID %>').focus();
        return false;
   }
   
       if((bankmicr.indexOf(str)>=0)||(bankmicr.indexOf(str1)>=0)||(bankmicr.indexOf(str2)>=0)||(bankmicr.indexOf(str3)>=0))
   {
        alert("Please Enter valid Bank MICR Input !!");
        document.getElementById('<%=Txtbankmicr.ClientID %>').value="";
         document.getElementById('<%=Txtbankmicr.ClientID %>').focus();
        return false;
   }
         if((bankac.indexOf(str)>=0)||(bankac.indexOf(str1)>=0)||(bankac.indexOf(str2)>=0)||(bankac.indexOf(str3)>=0))
   {
        alert("Please Enter valid Branch manager Input !!");
        document.getElementById('<%=Txtbankac.ClientID %>').value="";
         document.getElementById('<%=Txtbankac.ClientID %>').focus();
        return false;
   }
         if((bankcity.indexOf(str)>=0)||(bankcity.indexOf(str1)>=0)||(bankcity.indexOf(str2)>=0)||(bankcity.indexOf(str3)>=0))
   {
        alert("Please Enter valid Bankcity Input !!");
        document.getElementById('<%=Txtbankcity.ClientID %>').value="";
         document.getElementById('<%=Txtbankcity.ClientID %>').focus();
        return false;
   }
         if((remarks.indexOf(str)>=0)||(remarks.indexOf(str1)>=0)||(remarks.indexOf(str2)>=0)||(remarks.indexOf(str3)>=0))
   {
        alert("Please Enter valid Remarks Input !!");
        document.getElementById('<%=Txtremarks.ClientID %>').value="";
         document.getElementById('<%=Txtremarks.ClientID %>').focus();
        return false;
   }
   return true;
}
</script>
 
 
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
<form id="form1" runat="server" >
<div style="width:100%; text-align:center" class="headerContent">Add/Update Branch Information</div>
 <table style="width:100%" class="content">
 <tr>
 <td class="contentField" style="width:25%">Branch Name<sup>*</sup></td>
 <td style="width:25%">
 <asp:TextBox ID="TxtBranchName" runat="server" MaxLength="50" Width="98%" onkeypress="return ValidateInput(event);" onblur="return chkSpecialChars('TxtBranchName');"></asp:TextBox></td>
 <td class="contentField" style="width:25%"> Branch Zone<sup>*</sup></td>
 <td style="width:25%"><asp:DropDownList ID="DDLBranchZone" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList></td>
 </tr>
 <tr class="contentBack">
<td class="contentField">
    Branch Manager<sup>*</sup></td>
 <td> <asp:TextBox ID="TxtBranchMgr" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtBranchMgr');"></asp:TextBox></td>
 <td class="contentField">Manager Mobile<sup>*</sup></td>
 <td><asp:TextBox ID="TxtMgrMob" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
</tr>
 <tr>
 <td class="contentField">Branch Address<sup>*</sup></td>
 <td colspan="3"> <asp:TextBox ID="Txtaddress" runat="server" MaxLength="100" Width="98%" ></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Branch City<sup>*</sup> </td>
 <td><asp:TextBox ID="Txtcity" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtcity');"></asp:TextBox></td>
 <td class="contentField">PinCode</td>
 <td><asp:TextBox ID="Txtpincode" runat="server" MaxLength="7" Width="98%" onblur="return chkSpecialChars('Txtpincode');"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Branch State</td>
 <td><asp:TextBox ID="Txtstate" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtstate');"></asp:TextBox></td>
 <td class="contentField">
     Branch Country</td>
 <td><asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtcountry');"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Branch Telephone No.</td>
 <td><asp:TextBox ID="Txtphone" runat="server" MaxLength="15" Width="98%" onblur="return chkSpecialChars('Txtphone');"></asp:TextBox></td>
 <td class="contentField">
 Branch Fax No.</td>
 <td><asp:TextBox ID="Txtfax" runat="server" MaxLength="15" Width="98%" onblur="return chkSpecialChars('Txtfax');"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Branch Email<sup>*</sup></td>
 <td><asp:TextBox ID="Txtemail" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 <td class="contentField">
 Branch Website</td>
 <td><asp:TextBox ID="Txtwebsite" runat="server" MaxLength="100" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Branch Employee Size</td>
 <td><asp:TextBox ID="Txtempsize" runat="server" MaxLength="5" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 Branch Agent Size</td>
 <td><asp:TextBox ID="Txtagentsize" runat="server" MaxLength="5" Width="98%"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Branch Customer Size</td>
 <td><asp:TextBox ID="Txtcussize" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 <td class="contentField"></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Branch Start Date</td>
 <td><input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> 
</td>
 <td class="contentField">
 Branch Started By</td>
 <td><asp:TextBox ID="Txtstartby" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('Txtstartby');"></asp:TextBox></td>
 </tr>
 <tr >
<td class="contentField" >
 Branch's Bank Name</td>
<td >
<asp:TextBox ID="Txtbankname" runat="server" Width="98%" MaxLength="50" onblur="return chkSpecialChars('Txtbankname');"></asp:TextBox></td>
<td class="contentField" >
 Bank MICR Code </td>
 <td > <asp:TextBox ID="Txtbankmicr" runat="server" Width="98%" MaxLength="10" onblur="return chkSpecialChars('Txtbankmicr');"></asp:TextBox>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Branch Bank A/C No.</td>
 <td>
 <asp:TextBox ID="Txtbankac" runat="server" Width="98%" MaxLength="20" onblur="return chkSpecialChars('Txtbankac');"></asp:TextBox>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:TextBox ID="Txtbankcity" runat="server" Width="98%" MaxLength="50" onblur="return chkSpecialChars('Txtbankcity');"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Remarks</td>
 <td colspan="3"><asp:TextBox ID="Txtremarks" runat="server" MaxLength="200" Width="98%" onblur="return chkSpecialChars('Txtremarks');"></asp:TextBox></td>
 </tr>
 </table>
 <br /> 
 <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" Width="110px"  OnClick="BtnSaveEdit_Click" OnClientClick="return ValidateFields();"/>
  &nbsp;
 <asp:Button ID="BtnActivate" runat="server" Text="Enable" CssClass="formbutton" Width="110px" Visible="false" OnClick="BtnActivate_Click" OnClientClick="return ConfirmChange();" />
 <br />
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label> 
   <div style="height:100px"></div>
 </form>
</body>
</html>
