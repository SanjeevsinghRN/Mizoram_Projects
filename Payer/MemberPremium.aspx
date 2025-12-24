<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberPremium.aspx.cs" Inherits="Payer_MemberPremium" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Member  Premium Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" src="../jquery.validate.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<%--<script type="text/javascript" language="JavaScript" src="../creditcard.js"></script>--%>

<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>

<script type="text/javascript" language="javascript">
 function ValidateFields()
 { 
 if(document.getElementById('<%=TxtPremAmt.ClientID %>').value.length < 2)
 {
     alert("Please Enter Premium Amt.(INR) !!");
     document.getElementById('<%=TxtPremAmt.ClientID %>').focus();
     return false;
 }
 
 var dt=document.getElementById('<%=txtFromDate.ClientID %>'); 
 var dt1=document.getElementById('<%=txtToDate.ClientID %>'); 
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }
 else
 {
  alert("Please Select Payment Date !!");
  document.getElementById('<%=txtFromDate.ClientID %>').focus();
  return false;
 }

 if(document.getElementById('<%=TxtCheque.ClientID %>').value.length > 2)
 {
     if(document.getElementById('<%=TxtMICR.ClientID %>').value.length < 2)
     {
      alert("Please Enter MICR/Bank IFSC Number !!");
      document.getElementById('<%=TxtMICR.ClientID %>').focus();
      return false;
     }
     if(dt1.value.length>0)
     {
     if (isDate1(dt1.value)==false)
     {
	     dt1.focus();
	     return false;
     }
     }
     else
     {
      alert("Please Select Expiry Date !!");
      document.getElementById('<%=txtToDate.ClientID %>').focus();
      return false;
     }
 }
 else 
 {
      alert("Please Enter Cheque/EFT/Card Number !!");
      document.getElementById('<%=TxtCheque.ClientID %>').focus();
      return false;
 }

  
 if(!DisableDates())
 {
 return false;
 }
 
 if(!maxdate())
 {
 return false;
 }

  if(document.getElementById('<%=TxtBank.ClientID %>').value=='Enter Bank')
     {
      alert("Please Enter Bank Name !!");
      document.getElementById('<%=TxtBank.ClientID %>').focus();
      return false;
     }
 
}
 
 function DisableDates()
 {
 var now=new Date();
 var toDate=now.format("dd/MM/yyyy");
 var fromDate = document.getElementById('<%=txtFromDate.ClientID %>').value; 
 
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
    alert("Payment Date Should be less than or equal to Today !!"); 
    document.getElementById('<%=txtFromDate.ClientID %>').value="";
    return false;
}
}

function maxdate()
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
 if(to <= from)
 {
 alert("Card Expiry Date should be greater than Payment Date !!");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
 else
 {
 return true;
 }
}
}

function BankAutoSelected(source, eventArgs ) 
{
var txtid=source.get_element().id;
var bank=eventArgs.get_value();
var bankArray=bank.split('|');
if(bankArray.length>1)
{ 
document.getElementById(txtid).value=bankArray[0];
document.getElementById('<%=hidBank.ClientID %>').value=bankArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=hidBank.ClientID %>').value='';
}
}
 </script>


<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");
 </script>
 
<%--<script type="text/javascript" language="JavaScript">
  function testCreditCard () {
  myCardNo = document.getElementById('<%=TxtCheque.ClientID%>').value;
  //myCardType = document.getElementById('<%=DdlPayment.ClientID%>').value;
//  myCardType='Debit Card';
  if (checkCreditCard (myCardNo,'Debit Card')) {
    alert ("Credit card has a valid format")
  } 
  else {alert (ccErrors[ccErrorNo])};
  return false;
}
 </script>--%>


<%--<script type="text/javascript" charset="utf-8">
     $.validator.setDefaults({success: "valid"});
     $(function() {$('form').validate({rules: {TxtCheque: {creditcard: true},}});
     $('.test1').click(function(){$('#TxtCheque').val($(this).text());
	 $('form').validate().element('#TxtCheque');
	 return false;
	 });});
	 $.validator.messages.creditcard;
		 
	 </script>--%>

 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();};">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Member Premium Payment Information 
<asp:Label ID="LblStatusNextPremiumDate" runat="server" ></asp:Label>

 </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();};" >
<tr class="headerContent">
 <td style="width:25%"> Premium Amt. <sup>*</sup></td>
 <td style="width:25%"> Payment Date<sup>*</sup></td>
 <td style="width:25%"> Payment Method</td>
 <td style="width:25%"></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtPremAmt" runat="server" MaxLength="10" Width="98%"></asp:TextBox>
<input type="hidden" runat="server" id="HidTraID" /> 
 </td>
 <td><input id="txtFromDate" runat="server" style="width: 80px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy');return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate="DisableDates();"></div> 
 </td>
 <td><asp:DropDownList ID="DdlPayment" runat="server" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="DdlPayment_OnSelectedIndexChanged" ></asp:DropDownList></td>
 <td></td>
 </tr>
 <tr class="headerContent" id="TR_ChequeCardData" visible="false" runat="server">
 <td > Cheque/ EFT/ Card No.</td>
 <td > Cheque MICR/ Bank IFSC Code</td>
 <td > Card Expiry Date</td>
 <td> Bank Name</td>
 
 </tr>
 <tr  id="TR_ChequeCardData1" visible="false" runat="server">
 <td><asp:TextBox ID="TxtCheque" runat="server" MaxLength="25" Width="98%" ></asp:TextBox></td>
 
 <td><asp:TextBox ID="TxtMICR" runat="server" MaxLength="10" Width="98%"   ></asp:TextBox></td>
 <td>
  <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 
 </td>
 <td>
 <asp:TextBox ID="TxtBank" runat="server" MaxLength="50" Width="98%" ></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="ACEBank" BehaviorID="ACBBank" runat="server" MinimumPrefixLength="3" ServiceMethod="GetBank" ServicePath="../Payer/BankIDAuto.asmx" TargetControlID="TxtBank" OnClientItemSelected ="BankAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEBank" runat="server"  TargetControlID="TxtBank" WatermarkText="Enter Bank" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="hidBank" />
 </td>
 
 </tr>
 <tr>
 <td colspan="4">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px"  OnClick="BtnSaveUpdate_Click"/>
  &nbsp; <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="formbuttonb" Width="120px" OnClick="BtnCancel_Click" />
 </td>
 </tr>
 <tr>
 <td colspan="4" style=" height:300px; vertical-align:top;"> 
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVPremium" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" OnSelectedIndexChanged="GVPremium_OnSelectedIndexChanged" OnRowDeleting="GVPremium_OnRowDeleting" OnRowDataBound="GVPremium_OnRowDataBound" OnRowCommand="GVPremium_OnRowCommand" DataKeyNames="TRANSACTIONID,BANKCODE">
 <Columns>
 <asp:BoundField DataField="PREM_AMT" HeaderText="Premium Amt."  />
 <asp:BoundField DataField="PREM_DATE" HeaderText="Payment Date"  />
 <asp:BoundField DataField="PAY_METHOD" HeaderText="Payment Method"  />
 <asp:BoundField DataField="CHEQUENO" HeaderText="Cheque/EFT/ Card No."  />
 <asp:BoundField DataField="MICR" HeaderText="MICR/ Bank Code" />
 <asp:BoundField DataField="CARDEXPIRY" HeaderText="Card Expiry Date"  />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Bank"  />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 <asp:CommandField ShowDeleteButton="True"  SelectText="Delete" />
 
 <asp:TemplateField HeaderText="Receipt"> 
 <ItemTemplate>
 <asp:LinkButton ID="LBReceipt" runat="server" Text="Receipt" CommandName="Receipt" CommandArgument='<%# Eval("TRANSACTIONID")%>'></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCancel" /> 
 <asp:asyncPostBackTrigger ControlID="GVPremium" />
 <asp:AsyncPostBackTrigger ControlID="DdlPayment" />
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

</form>
</body>
</html>
