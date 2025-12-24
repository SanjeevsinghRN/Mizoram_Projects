<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierreceiveNewData.aspx.cs"  ValidateRequest="false"
    Inherits="LabSync_CourierreceiveNewData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Recipient Management</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />

    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>

 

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
if (document.getElementById("<%=TxtSendername.ClientID%>").value.length<3)
{
alert("Please Enter Sender Name !!");
document.getElementById("<%=TxtSendername.ClientID%>").focus();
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
if(EmailValidCheck()==false)
{
return false;
}
return true;
var cdate=document.getElementById('<%=txtFromDate.ClientID %>');
if(cdate.value.length<1)
{
alert('Please Select Courier Sended Date !!');
cdate.focus();
return false;
}
function EmailValidCheck()
{
 var email1=document.getElementById("<%=Txtemail.ClientID%>").value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Email ID !!")
 document.getElementById("<%=Txtemail.ClientID%>").focus();
 return false;
 }
 } 
}
if (document.getElementById("<%=Txtreceive.ClientID%>").value.length<3)
{
alert("Please Enter Reciever Name !!");
document.getElementById("<%=Txtreceive.ClientID%>").focus();
return false;
}
var Rdate=document.getElementById('<%=Txtgetdate.ClientID %>');
if(Rdate.value.length<1)
{
alert('Please Select Courier Recieve Date !!');
sdate.focus();
return false;
}
if(Rdate.value.length>0)
{
if (isDate1(Rdate.value)==false)
{
sdate.focus();
return false;
}

}
//var sdate=document.getElementById('<%=txtFromDate.ClientID %>');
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
function SenderValidate(eventRef)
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

function ValidateMinute()
{
var Min = document.getElementById("<%=TxtMin.ClientID%>").value;
if(parseInt(Min)>59)
{
alert("Minute Field can Input Maximum 59 !!");
document.getElementById("<%=TxtMin.ClientID%>").value="59";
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
function date1()
{
if(document.getElementById('<%=Txtgetdate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=Txtgetdate.ClientID%>').value;
 if(compareDate(date1,date2)==false)
{
    document.getElementById('<%=Txtgetdate.ClientID%>').value="";
      return false;
}
else
{
if(!maxdate(181))
{
return false;
}
else
{
return true;
}
}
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
    alert("Receive Date should be greater than or equal to Send Date"); 
    return false;
}

}
    </script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <div style="width: 100%; text-align: center" class="headerContent">
            Add/Update Receive Courier Information</div>
        <table class="content" style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <tr>
                <td class="contentField" style="width: 25%; height: 21px;">
                    Courier<sup>*</sup></td>
                <td style="height: 21px">
                    <asp:DropDownList ID="DdlCourier" runat="server" CssClass="content">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Consignment#<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtConsignNo" runat="server" MaxLength="50"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="contentField">
                    Sender<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtSendername" runat="server" MaxLength="50" Width="90%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Sender Mobile/Phone<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="Txtmobile" runat="server" MaxLength="15"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField" style="height: 26px">
                    Sender Email</td>
                <td style="height: 26px">
                    <asp:TextBox ID="Txtemail" runat="server" MaxLength="50" Width="90%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Sender Address<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtLoc" runat="server" MaxLength="100" Width="90%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    City<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtCity" runat="server" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Pincode<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtPincode" runat="server" MaxLength="7"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Courier Send Date-Time<sup></sup></td>
                <td>
                   <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  

                    <asp:DropDownList ID="ddlhour" runat="server" CssClass="content">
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
                    <asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content"></asp:TextBox><asp:DropDownList
                        ID="ddlampm" runat="server" CssClass="content">
                        <asp:ListItem>AM</asp:ListItem>
                        <asp:ListItem>PM</asp:ListItem>
                    </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1"
                        TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Receive By<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="Txtreceive" runat="server" MaxLength="25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Courier Receive Date-Time<sup>*</sup></td>
                <td>
                    <input id="Txtgetdate" runat="server" style="width: 121px" type="text" enableviewstate="true"
                        maxlength="10" />
                    <a id="a1" onclick="cal1x.select(document.getElementById('<%=Txtgetdate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                        <img alt="Calendar" src="../yui/assets/calbtn.gif" /></a>
                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff">
                    </div>
                    <asp:DropDownList ID="ddlhour1" runat="server" CssClass="content">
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
                    <asp:TextBox ID="TxtMin1" MaxLength="2" Text="0" runat="server" CssClass="content"></asp:TextBox><asp:DropDownList
                        ID="ddlampm1" runat="server" CssClass="content">
                        <asp:ListItem>AM</asp:ListItem>
                        <asp:ListItem>PM</asp:ListItem>
                    </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1"
                        runat="server" Step="1" TargetControlID="TxtMin1" Minimum="0" Maximum="59" Width="39"
                        Tag="1" />
                </td>
            </tr>
            <%--<tr >
 <td class="contentField"> Courier Cost</td>
 <td > 
 <asp:TextBox ID="TxtCourierCost" runat="server" MaxLength="10"></asp:TextBox>
 </td>
 </tr>--%>
            <tr>
                <td class="contentField">
                    Remarks To Courier<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtRemark" runat="server" MaxLength="2000" TextMode="MultiLine"
                        Rows="5" Width="90%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Courier Content<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtCourierContent" runat="server" MaxLength="2000" TextMode="MultiLine"
                        Rows="5" Width="90%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="contentField" style="height: 32px">
                    Upload Doc (PDF,JPG or DOC file < 300 KB)</td>
                <td style="height: 32px">
                    <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;
                    <asp:LinkButton ID="LBDownload" OnClick="LBDownload_OnClick" Font-Size="Small" runat="server"></asp:LinkButton>
                </td>
            </tr>
        </table>
        <asp:Button ID="BtnSave" runat="server" Text="SAVE" CssClass="formbutton" Width="110px"
            OnClientClick="return ValidateFields('btnsave');" OnClick="BtnSave_Click" />
        &nbsp;
        <asp:Button ID="BtnActivate" runat="server" Text="Cancel" CssClass="formbutton" Width="110px"
            Visible="false" OnClientClick="return EnableCourierCompany();" />
        <br />
        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="BtnSave" />
            </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
            TargetControlID="UpdatePanel3">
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
