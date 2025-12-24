<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberDemographic.aspx.cs" Inherits="Payer_MemberDemographic" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
     <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
    <script language="javascript" type="text/javascript">


        var quality = 60; //(1 to 100) (recommanded minimum 55)Aadhar card no
        var timeout = 10; // seconds (minimum=10(recommanded), maximum=60, unlimited=0 )

       function Capture() {
            try {
                document.getElementById('txtStatus').value = "";
                document.getElementById('imgFinger').src = "data:image/bmp;base64,";
                document.getElementById('txtIsoTemplate').value = "";

                var res = CaptureFinger(quality, timeout);
                if (res.httpStaus) {

                    document.getElementById('txtStatus').value = "ErrorCode: " + res.data.ErrorCode + " ErrorDescription: " + res.data.ErrorDescription;

                    if (res.data.ErrorCode == "0") {
                        document.getElementById('imgFinger').src = "data:image/bmp;base64," + res.data.BitmapData;
                        document.getElementById('txtIsoTemplate').value = res.data.IsoTemplate;

                    }
                }
                else {
                    alert(res.err);
                }
            }
            catch (e) {
                alert(e);
            }
            return false;
        }

function ValidateAadhaar()
{
if(document.getElementById('<%=txtAadharNo.ClientID%>').value.length<3)
{
 alert('Please Enter Member Aadhaar No !!');
 document.getElementById("<%=txtAadharNo.ClientID%>").focus();
 return false;
}
return true;
}
    </script>
<script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 cal1x.showNavigationDropdowns();
 </script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
 
 function ValidateDate()
 {
	var dt=document.getElementById('<%=txtdob.ClientID %>');    
    if(dt.value.length>0)
    {
    if (isDate1(dt.value)==false)
    {
	    dt.focus();
	    return false;
    }   
    }
    return true
 }
 function GetAgentMobile()
{   
var agentid=document.getElementById("<%=ddlagent.ClientID%>").value;
var agentidArr = agentid.split("|");
if(agentidArr.length==2)
{
document.getElementById("<%=TxtagentMob.ClientID%>").value=agentidArr[1];
}
else
{
document.getElementById("<%=TxtagentMob.ClientID%>").value="";
}
}
</script>
<script language="javascript" type="text/javascript">
  
function ValidateFileExt()
{
 var filename = document.getElementById('<%=FileUpload1.ClientID%>').value; 
if(filename.length>1)
{
 var regexpr=/(.jpg|.bmp|.png|.JPG|.BMP|.PNG)$/; 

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
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=Txtname.ClientID%>').value.length<3)
{
 alert('Please Enter Member Name !!');
 document.getElementById("<%=Txtname.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=Txtmob.ClientID%>').value.length<10)
{
 alert('Please Enter Member Mobile Number !!');
 document.getElementById("<%=Txtmob.ClientID%>").focus();
 return false;
}
//if(document.getElementById('<%=DDLtpaZone.ClientID%>').value=="0")                  
//{
// alert('Please Select Branch Zone !!');
// document.getElementById("<%=DDLtpaZone.ClientID%>").focus();
// return false;
//}
//if(document.getElementById('<%=DdlBranch.ClientID%>').value=="0")
//{
// alert('Please Select Branch !!');
// document.getElementById("<%=DdlBranch.ClientID%>").focus();
// return false;
//}
if(document.getElementById('<%=ddlagent.ClientID%>').value!="DIRECT" && document.getElementById('<%=TxtagentMob.ClientID%>').value.length<10)
{
 alert('Please Enter Agent Mobile Number !!');
 document.getElementById("<%=TxtagentMob.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=TxtAge.ClientID%>').value.length<1)
{
 alert('Please Enter Member Age !!');
 document.getElementById("<%=TxtAge.ClientID%>").focus();     
 return false;
}
var dobdt=document.getElementById('<%=txtdob.ClientID %>');
//if(dobdt.value.length<1)
//{
// alert('Please Select Member DOB !!');
// dobdt.focus();
// return false;
//}
if(dobdt.value.length>0)
{
if (isDate1(dobdt.value)==false)
{
dobdt.focus();
return false;
}
}
if(document.getElementById('<%=TxtIdcardno.ClientID%>').value.length<1)
{
 alert('Please Enter Member Photo ID Card Number !!');
 document.getElementById("<%=TxtIdcardno.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=Txtaddress.ClientID%>').value.length<3)
{
 alert('Please Enter Member Address !!');
 document.getElementById("<%=Txtaddress.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=Txtcity.ClientID%>').value.length<1)    
{
 alert('Please Enter Member City !!');
 document.getElementById("<%=Txtcity.ClientID%>").focus();
 return false;
}
//if(document.getElementById('<%=Txtemail.ClientID%>').value.length<5)
//{
// alert('Please Enter Member Email !!');
// document.getElementById("<%=Txtemail.ClientID%>").focus();
// return false;
//}

if(document.getElementById('<%=Txtemail.ClientID%>').value.length>3)
{
if(EmailValidCheck()==false)
{
return false;
}
}
} 

function EmailValidCheck()
{
 if(document.getElementById("<%=Txtemail.ClientID%>").value.length>0)
 {
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 var email = document.getElementById("<%=Txtemail.ClientID%>").value;
 var returnval=emailfilter.test(email);
 
 if (returnval==false)
 {
 alert("Please Enter Valid Member Email ID !!")
 document.getElementById("<%=Txtemail.ClientID%>").focus();
 return false;
 }
 } 
}        
</script>

     <script type="text/javascript" language="javascript">
 function SetMasterContextKey()
 { 

 if($find('ACBVillage'))
 {
 var Payer = document.getElementById('hidPayer').value;
 $find('ACBVillage').set_contextKey(Payer); 
 }
 }
 
 function VillageAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var villagename=eventArgs.get_text();
 var villageCode=eventArgs.get_value();
 if(villagename.length>3)
 { 
 document.getElementById(txtid).value=villagename;
 document.getElementById('TxtVillageCode').value  = villageCode;
 }
 else
 { 
 document.getElementById(txtid).value=villagename;
 document.getElementById('TxtVillageCode').value  = villageCode;
 }
}
 
     </script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Member Demographic Information</div>
 <table style="width:100%" class="content" onmouseover="parent.resizeCaller();">
 <tr class="contentBack">
<td class="contentField"> Member Name<sup>*</sup></td>
 <td> <asp:TextBox ID="Txtname" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField">Member Mobile<sup>*</sup></td>
 <td><asp:TextBox ID="Txtmob" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
</tr>
 <tr style="display:none">
 <td class="contentField" style="width:25%"><asp:Label ID="LblBranchZoneH" runat="server" >Branch Zone/Project Office</asp:Label><sup>*</sup></td>
 <td style="width:25%"><asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged" >
 </asp:DropDownList> </td>
 <td class="contentField" style="width:25%; display:none"><asp:Label ID="LblBranchNameH" runat="server" >Branch Name/Circle</asp:Label><sup>*</sup></td>
 <td style="width:25%; display:none"> <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> <asp:DropDownList ID="DdlBranch" runat="server" Width="98%" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlBranch_SelectedIndexChanged">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr class="contentBack" style="display:none">
<td class="contentField">Agent Name<sup>*</sup></td>
 <td> <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate> <asp:DropDownList ID="ddlagent" runat="server" Width="98%" CssClass="content" onchange="GetAgentMobile();">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlBranch" /> 
 </Triggers>
 </asp:UpdatePanel> </td>
 <td class="contentField">Agent Mobile<sup>*</sup></td>
 <td><asp:TextBox ID="TxtagentMob" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
</tr>
<tr>
 <td class="contentField">
 Member Age(At Application Time)<sup>*</sup></td>
 <td><input id="TxtAge" type="text" runat="server" maxlength="3" style="width: 31px" />&nbsp;<asp:DropDownList ID="DDlage" runat="server">
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList></td>
 <td class="contentField">
 Member Date of Birth</td>
 <td><input id="txtdob" runat="server" enableviewstate="true" maxlength="10" style="width: 121px"
 type="text" />
 <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtdob.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img src="../images/calendar5.jpg" id="IMG1" alt=""/></a>
  <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Aadhar card no</td>
<td><asp:TextBox ID="txtAadharNo" runat="server" MaxLength="50" Width="98%" TextMode="Password" ReadOnly="true" onfocus="this.removeAttribute('readonly');"></asp:TextBox></td>
 <td class="contentField">
 Member Photo ID Card<sup>*</sup></td>
<td><asp:DropDownList id="DDlphotoID" Width="40%" runat="server" CssClass="content">
</asp:DropDownList>  <asp:TextBox ID="TxtIdcardno" runat="server" MaxLength="30" Width="55%"></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentField">
 Member Photo:  
 </td>
 <td>
 <img alt="" src="" id="userimage" runat="server" />&nbsp;
 <asp:FileUpload ID="FileUpload1" runat="server" onchange="return ValidateFileExt();" /> 
 <asp:Button ID="BtnUpload" runat="server" Text="Upload" CssClass="formbuttonb" OnClick="BtnUpload_Click" OnClientClick="return ValidateFileExt();" />
 </td> 
 <td class="contentField" colspan="2">
 <table>
 <tr>
 <td><asp:Label ID="lblFinger" runat="server" Text = "Select Finger" CssClass="contentField"></asp:Label>
 <asp:DropDownList ID="ddlFingure" runat="server" CssClass="content">
 <asp:ListItem Value="0">UNKNOWN</asp:ListItem>
<asp:ListItem Value="1">LEFT_INDEX</asp:ListItem>
<asp:ListItem Value="2">LEFT_LITTLE</asp:ListItem>
<asp:ListItem Value="3">LEFT_MIDDLE</asp:ListItem>
<asp:ListItem Value="4">LEFT_RING</asp:ListItem>
<asp:ListItem Value="5">LEFT_THUMB</asp:ListItem>
<asp:ListItem Value="6">RIGHT_INDEX</asp:ListItem>
<asp:ListItem Value="7">RIGHT_LITTLE</asp:ListItem>
<asp:ListItem Value="8">RIGHT_MIDDLE</asp:ListItem>
<asp:ListItem Value="9">RIGHT_RING</asp:ListItem>
<asp:ListItem Value="10">RIGHT_THUMB</asp:ListItem>
</asp:DropDownList></td>
 <td><img id="imgFinger" width="100px" height="80px" alt="" /></td>
 <td> <input id="btnCapture" type="submit" value="Capture Biometric" style="width:120px" onclick="return Capture()" class="formbutton"/> <br /><br />
 <asp:Button ID="BtnValidateAadhaar" runat="server" OnClick="BtnValidateAadhaar_Click" OnClientClick= "return ValidateAadhaar()" Text="Validate Aadhaar" CssClass="formbutton" style="width:120px"/>
 <%--<input type="TEXT" runat="server" id="txtIsoTemplate" />--%>
 <%--<asp:TextBox runat="server" id="txtIsoTemplate" TextMode="MultiLine" style="width: 100%; height:50px;" Visible="false"></asp:TextBox>--%>
 <input runat="server" id="txtIsoTemplate"  type="hidden" />
 <input id="txtStatus" type="hidden" runat="server" style="width: 100%" />
 <input id="hidIsAadhaarValidated" type="hidden" runat="server" value="2" />
 </td>
 </tr></table>
 </td>
 </tr>
 <tr>

 <td class="contentField">
 Member Gender/Member Marital Status<sup>*</sup></td>
 <td><asp:DropDownList ID="ddlsex" runat="server">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
<asp:ListItem Text="Transgender" Value="T"></asp:ListItem>
</asp:DropDownList> / <asp:DropDownList id="ddlmarital" runat="server" CssClass="content">
 </asp:DropDownList> 
</td>
<td class="contentField">Father Name/Husband</td>
<td><asp:TextBox ID="TxtFather" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack" style="display:none">
 <td class="contentField">
 </td>
 <td></td>
 <td class="contentField" >Mother Name</td>
 <td  style="display:none"><asp:TextBox ID="TxtMother" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentField"  style="display:none">
 Husband/Wife</td>
 <td  style="display:none"><asp:TextBox ID="Txthusband" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField"  style="display:none">Guardian</td>
 <td  style="display:none"><asp:TextBox ID="TxtGuardian" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr> 
 <tr class="contentBack">
 <td class="contentField">
 Member Address<sup>*</sup></td>
 <td> <asp:TextBox ID="Txtaddress" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine"></asp:TextBox></td>
  <td class="contentField">
 Member Address(in Tamil)<sup>*</sup></td>
 <td> <asp:TextBox ID="TxtaddressTamil" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine" Font-Names="LT-ET-Ramya" Font-Size="x-Small"></asp:TextBox></td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_DistVillage" visible="true">
 <td class="contentField">
 <asp:Label runat="server" ID="lblVillage" >Village</asp:Label>
 </td>
 <td>
 <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="100" CssClass="content" ></asp:TextBox> 
 <input id="TxtVillageCode" runat="server"  type="hidden"/>
<ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="../CGHS/VillageAutoWithCode.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
 
<%-- <asp:DropDownList id="DdlVillage" runat="server" CssClass="content" Visible="false"></asp:DropDownList>
     <asp:Label ID="lblVillage_V" runat="server" Visible="false"></asp:Label>--%>
     
     </td>
 <td class="contentField">
   <asp:Label runat="server" ID="LblDistrict">District</asp:Label>
 </td>
 <td><asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" Visible="false"></asp:DropDownList>
     <asp:Label ID="LblDistrict_V" runat="server"></asp:Label></td>
 </tr>
  <tr class="contentBack">
 <td class="contentField">
 <asp:Label runat="server" ID="Label1" >Taluk</asp:Label>
 </td>
 <td>
 <asp:DropDownList id="ddlTaluk" runat="server" CssClass="content"></asp:DropDownList>
 </td>
 <td class="contentField">
   <asp:Label runat="server" ID="Label3">Board Name </asp:Label>
 </td>
 <td>
     <asp:DropDownList id="ddlBoardName" runat="server" CssClass="content"></asp:DropDownList>
     </td>
 </tr>
 <tr>
 <td class="contentField">
 City<sup>*</sup></td>
 <td><asp:TextBox ID="Txtcity" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField">PinCode</td>
 <td><asp:TextBox ID="Txtpincode" runat="server" MaxLength="7" Width="98%"></asp:TextBox></td>
 </tr>
 <tr  class="contentBack">
 <td class="contentField">
 State</td>
 <td><asp:TextBox ID="Txtstate" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 Country</td>
 <td><asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentField">
 Member Telephone No.</td>
 <td><asp:TextBox ID="Txtphone" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 Member Fax No.</td>
 <td><asp:TextBox ID="Txtfax" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Member Email</td>
 <td><asp:TextBox ID="Txtemail" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 Alternate Email</td>
 <td><asp:TextBox ID="Txtwebsite" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 </tr>
 <tr style="display:none">
<td class="contentField" >
 Member's Bank Name</td>
<td >
<asp:TextBox ID="Txtbankname" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
<td class="contentField" >
 Bank IFSC Code </td>
 <td > <asp:TextBox ID="Txtbankmicr" runat="server" Width="98%" MaxLength="10"></asp:TextBox>
 </td> 
</tr>
<tr  class="contentBack" style="display:none">
 <td class="contentField">
 Member Bank A/C No.</td>
 <td>
 <asp:TextBox ID="Txtbankac" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:TextBox ID="Txtbankcity" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
 </td>
 </tr>
 </table>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="formbuttonb" Width="120px" OnClick="BtnUpdate_Click"/>
 <input type="hidden" id="hidPayer" runat="server" />
</form>
</body>
</html>
