<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_ClaimReRequest.aspx.cs" Inherits="OP_CGHS_OP_ClaimReRequest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Payer OPClaims Penalty Management Platform </title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");
 </script>
<script type="text/javascript" language="javascript">

function compareDate1(fromDate,toDate)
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
function ValidateFileExtAndUpload()
{
    var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
    var regexpr1 = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
    var flag=true;
    var control=new Array("<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>");
    var isupload=false;
    // added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);

// added by karthi 28/04/2014
var vid_upload_size = '<%=ViewState["vid_upload_size"]%>';
var vid_upload_size_mb = Math.floor(vid_upload_size/1024);
vid_upload_size_mb = Math.floor(vid_upload_size_mb/1024);

//var path = document.getElementById(control[i]).value;
//var ext=path.substring(path.lastIndexOf(".")+1,path.length).toLowerCase();
    //alert(ext);
var upload_filelength = '<%=ViewState["upload_filelength"]%>';
for (x = 0; x < 4; x++) {
    if (parseInt(document.getElementById(control[x]).value.length) > upload_filelength) {
        alert('The fileName ' + document.getElementById(control[x]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
        return false;
    }
}

var x = 0;
var y = 0;
for (x = 0; x < 4; x++) {
    for (y = 0; y < 4; y++) {
        if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
            if (x != y) {
                if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                    y++;
                    alert("Uploaded File Name " + document.getElementById(control[y]).value + " is Duplicated, Please check the File ");
                    return false;
                }
            }
        }
    }
}

     for(i=0;i<4;i++)
     { 
         if(document.getElementById(control[i]).value.length>3)
         {     
             if(document.getElementById(control[i]).value.search(regexpr)==-1)  
             {
                 if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                     alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                     return false;
                 }
                 isupload = true;               
             }            
             else if (document.getElementById(control[i]).value.search(regexpr1) == -1) {
                 if (parseInt(document.getElementById(control[i]).files[0].size) > vid_upload_size) {
                     alert('Upload Video File With Size More Than ' + vid_upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                     return false;
                 }
                 isupload = true;
             }
             else {               
                 alert('Only pdf, jpg, and jpeg for normal file and for video file .AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg File Format is Allowed !!');
                 return false;
             }
           
         }
     }

     var j=0;    
     for(i=0;i<4;i++)
     {          
         if(document.getElementById(control[i]).disabled == true)
         {
         j++; 
         }
     }
     if(j==4)
     {
     return true;
     }
     //if(!flag)
     //{ 
     //    alert("Only pdf, jpeg, jpg, gif for normal file and for video file avi, flv and 3gp  File Format is Allowed "); 
     //    return false;
     //} 
     //else if (!isupload)
     //{
     //    alert("Please select a File to Upload "); 
     //    return false;
     //} 
}

function Confirmation(btn_name)
{    
    var etype=document.getElementById('<%=hidEnrolmentType.ClientID %>').value;     
    if(btn_name=="confirm" && (etype == "0" || etype == "6"))
    { 
        $find('MPsave').show(); 
        return false;
    }
    //return true;
}

function finalValidation()
{
//$find('MPsave').hide(); 
 var now=new Date(); 
 now.setDate(now.getDate());
 var date2=now.format("dd/MM/yyyy");
 
if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<10 )
{
alert("Please Enter Admission Date in DD/MM/YYYY format");
document.getElementById('<%=txtFromDate.ClientID %>').focus();
return false;
}
if (document.getElementById('<%=txtFromDate.ClientID %>').value.length >0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value)==false)
{
document.getElementById('<%=txtFromDate.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=txtFromDate.ClientID%>').value.length>0 && !compareDate1(document.getElementById('<%=txtFromDate.ClientID%>').value,date2)) 
{
alert("Admission Date Should Be Less than or equal to Today Date "); 
document.getElementById("<%=txtFromDate.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TextFinalDiag.ClientID %>').value.length<3)
{
alert("Please Enter Final Diagnosis");
document.getElementById('<%=TextFinalDiag.ClientID %>').focus();
return false;
}

    if (document.getElementById('<%=TextFinalDiag.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TextFinalDiag.ClientID%>").value, "Final Diagnosis")) {
            return false;
        }
    }

    if (document.getElementById('<%=TxtClaimBillAmt.ClientID %>').value.length > 0) {
        if (!isNumeric(document.getElementById('<%=TxtClaimBillAmt.ClientID %>').value, "Total Claimed Bill Amount")) {
            return false;
        }
    }

    var spRemarks = new Array("<%=txtremark16.ClientID%>", "<%=txtremark17.ClientID%>", "<%=txtremark17.ClientID%>", "<%=txtremark17.ClientID%>");
    var spRemarksText = new Array("Upload Claim Remarks 1", "Upload Claim Remarks 2", "Upload Claim Remarks 3", "Upload Claim Remarks 4");
    for (var i = 0; i < 4; i++) {
        if (document.getElementById(spRemarks[i])) {
            if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                    return false;
                }
            }
        }
    }


if (ValidateFileExtAndUpload() == false)
{
    return false;
}

//show popup
if (Confirmation('confirm') == false) {
    return false;
}

document.getElementById("<%=BTNsubmit.ClientID %>").style.display='none'; 
setTimeout("ShowSubmit1Button();",30000); 
return true;
}
</script>
 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
   <form id="form1" runat="server" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%;" class="headerContent"> OP Claim Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label> 
<input type="hidden" id="hospcodetxt" runat="server" />
</div>
 <table style="width:100%;" class="content">
 <tr>
 <td class="headerContent" colspan="4">
 Patient Information
 </td>
 </tr>
 <tr>
 <td class="contentField" style="width:25%" >
 Patient Name</td>
 <td style="width:25%">
 <asp:Label ID="lblpname" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%">
 Age</td>
 <td style="width:293px">
 <asp:Label ID="lblage" runat="server" ></asp:Label>/
  <asp:Label ID="lblsex" runat="server" ></asp:Label>
 </td>
 </tr>

 <tr>
 <td class="contentField" >
TPA/Payer</td>
 <td>
 <asp:Label ID="lbltpa" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblrelation" runat="server" ></asp:Label></td>
 </tr>
 
<tr>
    <td class="contentField">Enrolled Type</td>
    <td><asp:HiddenField ID="hidEnrolmentType" runat="server" Value="0"></asp:HiddenField>            
    <asp:Label ID="lblEnrolmentTypeDesc" runat="server"></asp:Label>
    </td>
    <%--Karthick Aadhar Card No on 19/01/2015--%>
    <td class="contentField"><asp:Label id="lblAadharText" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
    <td><asp:Label id="LblAadharCardNo" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
</tr>
 
 <tr>
 <td class="contentField" >
 URN Number</td>
 <td >
 <asp:Label ID="lbltpaid" runat="server" ></asp:Label></td>
 <td class="contentField" id="Td_FamCardno" runat="server">
 Policy/Family Card No.</td>
 <td >
 <asp:Label ID="lblpolno" runat="server" ></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <asp:Label ID="LBLIPNo" runat="server"></asp:Label></td>
 <td class="contentField" >
 Preauth Ref No.</td>
 <td >
 <asp:Label ID="lblpreqno" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Address</td>
 <td >
 <asp:Label ID="lbladdr" runat="server" ></asp:Label></td>
 <td class="contentField" id="Td_cardType" runat="server">
 Policy/Card Type</td>
 <td >
 <asp:Label ID="lblpoltype" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 E-Mail ID</td>
 <td >
 <asp:Label ID="lblmail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Phone No.</td>
 <td >
 <asp:Label ID="lblmobile" runat="server" ></asp:Label></td>
 </tr> 
 <tr>
 <td colspan="4">
 <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded File Information " >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
<td class="contentField">
 Admission Date<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" type="text" enableviewstate="true" maxlength="10"/>
<a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
<div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div>
 </td>
<td class="contentField">First Submission Time
</td>
<td ><asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label>
</td>
</tr>
 <tr class="contentBack">
 <td class="contentField">
 Final Diagnosis<sup>*</sup></td>
 <td colspan="3">
 <asp:TextBox ID="TextFinalDiag" runat="server" Width="98%"  Rows="3"></asp:TextBox>
 </td>
 </tr>
  <tr>
 <td class="contentField">Procedure description</td>
 <td colspan="3">
 <asp:TextBox ID="TextProcedureDesc" runat="server" Width="98%" MaxLength="1000"></asp:TextBox>
 </td> 
 </tr>
 <tr class="contentBack">
 <td class="contentField">Total Claimed Bill Amount</td>
 <td ><asp:TextBox ID="TxtClaimBillAmt" runat="server" MaxLength="14"></asp:TextBox></td>
  <td class="contentField"></td>
 <td> </td>
 </tr>
 <tr class="headerContent">
 <td colspan="2" >
 More Information Files<sup>*</sup> (Upload
     <asp:Label ID="lblupl_1" runat="server"></asp:Label>
     )</td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr_file1" runat="server">
 <td colspan="2" >
 1. 
 <asp:FileUpload id="File16" runat="server"  />
 </td>
 <td colspan="2" >
 <input id="txtremark16" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
 2. 
 <asp:FileUpload id="File17" runat="server"  />
 </td>
 <td colspan="2">
 <input id="txtremark17" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
 3. 
 <asp:FileUpload id="File18" runat="server"  />
 </td>
 <td colspan="2">
 <input id="txtremark18" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
 4. 
 <asp:FileUpload id="File19" runat="server"  />
 </td>
 <td colspan="2">
 <input id="txtremark19" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr id="Tr_Upload5" runat="server" visible="false">
 <td colspan="2">
 5. 
 <asp:FileUpload id="File20" runat="server" 
  />
 </td>
 <td colspan="2">
 <input id="txtremark20" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
</table>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:Button ID="BTNsubmit" runat="server" Text="Submit" CssClass="formbutton" Width="100px" OnClick="BtnSaveYes_Click" OnClientClick="return finalValidation();"/>
 <div style="height:50px"> 
 </div>
 
     <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="contentField">Enrolment Type is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" style="display:none" />             
        	<input type="hidden" id="Hidden1" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden1" BehaviorID="MPsave" RepositionMode="None"
        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

 
    </form>
</body>
</html>
