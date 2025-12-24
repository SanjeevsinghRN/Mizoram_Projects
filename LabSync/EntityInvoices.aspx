<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityInvoices.aspx.cs" Inherits="LabSync_EntityInvoices" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> User Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../InvoiceDateValidation.js"></script>
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript">
function ValidateInvoiceData()
{
 if(document.getElementById('<%=ddlplatform1.ClientID %>').value=="0")
 {
  alert("Please select Platform");
  document.getElementById('<%=ddlplatform1.ClientID %>').focus();
  return false;
 }
 if(document.getElementById('<%=ddlbusiness1.ClientID %>').value=="0")
 {
  alert("Please select Buisiness Model");
  document.getElementById('<%=ddlbusiness1.ClientID %>').focus();
  return false;
 }
 var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 if(dt.value.length<5)
 {
  alert("Please Enter Service Start Date");
  dt.focus();
  return false;
 }
 else
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }
 dt=document.getElementById('<%=txtToDate.ClientID %>');
 if(dt.value.length<5)
 {
  alert("Please Enter Service End  Date");
  dt.focus();
  return false;
 }else
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }
 var IsValid = true;
 if (IsValid && document.getElementById('<%=TxtAgent.ClientID%>').value.length > 0) {
      IsValid  = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAgent.ClientID%>").value, "Marketing Partner/Agent");
  }

    if (IsValid && document.getElementById('<%=TxtBusinessRemark.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtBusinessRemark.ClientID%>").value, "Remarks");
    }
    if (!IsValid) {
        return false;
    }
 dt=document.getElementById('<%= TxtInvSDate.ClientID %>');
 if(dt.value.length>5)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }
   
if(!InvoiceDateValidate())
{
return false;
}   
var date1=document.getElementById('<%=txtFromDate.ClientID%>');
var date2=document.getElementById('<%=txtToDate.ClientID%>');
if(!maxdatecalc(30,date1,date2))
{
return false;
}
 
 if(document.getElementById('<%=GVPlatformModel.ClientID%>'))
 { 
 if(document.getElementById('<%=BtnUpdateInvData.ClientID%>').value=="Update Invoice Management Data")
 {
 var gridViewCtl = document.getElementById('<%=GVPlatformModel.ClientID%>');
 var ddl = document.getElementById('<%=ddlplatform1.ClientID%>');
 var platform=ddl.options[ddl.options.selectedIndex].text; 

 for(var i=1;i<gridViewCtl.rows.length;i++)
 {
  if((platform==gridViewCtl.rows[i].cells[0].innerHTML))
  {
  alert("Platform "+platform+" Already Registered");  
  return false;
  }
  }
 } 
 }
 
}


function InvoiceDateValidate()
{
if(document.getElementById('<%=TxtInvSDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=TxtInvSDate.ClientID%>').value;
 if(date2.length>3)
 {
if(compareDate(date1,date2)==false)
{
 document.getElementById('<%=TxtInvSDate.ClientID%>').value="";
 return false;
}
else
{
 return true;
}
}
else
{
return true;
}
}
else
{
return true;
}
}



function ValidateCreateInvoice()
{ 
 if(!document.getElementById('<%=GVPlatformModel.ClientID %>'))
 {
  alert("Please Register One Platform for Invoice Creation");  
  return false;
 }
 if(document.getElementById('<%=ddlplatform.ClientID %>').value=="0")
 {
  alert("Please select Platform");
  document.getElementById('<%=ddlplatform.ClientID %>').focus();
  return false;
 }
 if(document.getElementById('<%=TxtInvoice.ClientID %>').value.length<1)
 {
  alert("Please Enter Invoice Amount");
  document.getElementById('<%=TxtInvoice.ClientID %>').focus();
  return false;
 }
    var IsValid = true;
    if (IsValid && document.getElementById('<%=TxtInvoice.ClientID%>').value.length > 0) {
        IsValid = isDouble(document.getElementById("<%=TxtInvoice.ClientID%>"), "Invoice Amount");
        }
 if (IsValid && document.getElementById('<%=TxtInvRemark.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtInvRemark.ClientID%>").value, "Remarks");
 }
    if ((document.getElementById('<%=TxtInvoiceDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=TxtInvoiceDate.ClientID%>').value) == false)) {
        document.getElementById("<%=TxtInvoiceDate.ClientID%>").focus();
        return false;
    }
    if (!IsValid) {
        return false;
    }
 if(document.getElementById('<%=DdlTax.ClientID %>'))
 {
 if(document.getElementById('<%=DdlTax.ClientID %>').value!="0")
 { 
  if(document.getElementById('<%=DdlTaxRate.ClientID %>').value=="Select Rate")
  {
  alert("Please Select Tax%");
  document.getElementById('<%=DdlTaxRate.ClientID %>').focus();
  return false;
  }
 }
 }

if(document.getElementById('<%=DdlTax2.ClientID %>'))
 {
 if(document.getElementById('<%=DdlTax2.ClientID %>').value!="0")
 { 
  if(document.getElementById('<%=DdlTaxRate2.ClientID %>').value=="Select Rate")
  {
  alert("Please Select Tax%");
  document.getElementById('<%=DdlTaxRate2.ClientID %>').focus();
  return false;
  }
  else
 {
    if(document.getElementById('<%=DdlTax.ClientID %>').value==document.getElementById('<%=DdlTax2.ClientID %>').value)
    {
    alert("You are already select the "+document.getElementById('<%=DdlTax.ClientID %>').value+" in Tax1");
    document.getElementById('<%=DdlTax2.ClientID %>').focus();
    return false;
    }
 
 }
 } 
 }
 
 if(document.getElementById('<%=DdlTax3.ClientID %>'))
 {
 if(document.getElementById('<%=DdlTax3.ClientID %>').value!="0")
 { 
  if(document.getElementById('<%=DdlTaxRate3.ClientID %>').value=="Select Rate")
  {
  alert("Please Select Tax%");
  document.getElementById('<%=DdlTaxRate3.ClientID %>').focus();
  return false;
  }
  else
 {
    if(document.getElementById('<%=DdlTax.ClientID %>').value==document.getElementById('<%=DdlTax3.ClientID %>').value)
    {
    alert("You are already select the "+document.getElementById('<%=DdlTax.ClientID %>').value+" in Tax1");
    document.getElementById('<%=DdlTax2.ClientID %>').focus();
    return false;
    }
    else if(document.getElementById('<%=DdlTax2.ClientID %>').value==document.getElementById('<%=DdlTax3.ClientID %>').value)
    {
    alert("You are already select the "+document.getElementById('<%=DdlTax2.ClientID %>').value+" in Tax2");
    document.getElementById('<%=DdlTax3.ClientID %>').focus();
    return false;
    }
 }
 } 
 }
 
 
 var dt=document.getElementById('<%=TxtInvoiceDate.ClientID %>');
 if(dt.value.length<5)
 {
  alert("Please Enter Invoice Date");
  dt.focus();
  return false;
 }
 else
 {
     if (isDate1(dt.value)==false)
     {
	     dt.focus();
	     return false;
     }
 }   
 


 if(document.getElementById('<%=GVInvPayment.ClientID%>'))
 {
 var gridViewCtl = document.getElementById('<%=GVInvPayment.ClientID%>');
 var invmonthyear=document.getElementById('<%=TxtInvoiceDate.ClientID%>').value; 
 invmonthyear=invmonthyear.substr(invmonthyear.indexOf("/")+1,invmonthyear.length);
 
 var busmodel=document.getElementById('<%=Lblbusiness.ClientID%>').innerHTML; 
 var ddl = document.getElementById('<%=ddlplatform.ClientID%>');
 var platform=ddl.options[ddl.options.selectedIndex].text; 
for(var i=1;i<gridViewCtl.rows.length;i++)
{
 if(platform==gridViewCtl.rows[i].cells[1].innerHTML)
 {
      if(invmonthyear==gridViewCtl.rows[i].cells[0].innerHTML)
      {
      alert("Invoice is Already Created for Platform "+platform+" on "+invmonthyear+"");
      document.getElementById('<%=TxtInvoiceDate.ClientID%>').focus();
      return false;
      }      
  }
 }//loop
} 

}

function ValidateInvoicePayment()
{   
 if(document.getElementById('<%=TxtPremAmt.ClientID %>').value.length<1)
 {
  alert("Please Enter Payment Amt");
  document.getElementById('<%=TxtPremAmt.ClientID %>').focus();
  return false;
 }
 var dt=document.getElementById('<%=txtPayDate.ClientID %>');
 if(dt.value.length<5)
 {
  alert("Please Enter Payment Date");
  dt.focus();
  return false;
 }else
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 }

    
    var IsValid = true;
    if (IsValid && document.getElementById('<%=TxtPremAmt.ClientID%>').value.length > 0) {
        IsValid = isDouble(document.getElementById("<%=TxtPremAmt.ClientID%>"), "Please Enter Payment Amt");
    }
    if (IsValid && (document.getElementById('<%=txtPayDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtPayDate.ClientID%>').value) == false)) {
        document.getElementById("<%=txtPayDate.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtCheque.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtCheque.ClientID%>").value, "Cheque/EFT No");         
    }
    if (IsValid && document.getElementById('<%=TxtMICR.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtMICR.ClientID%>").value, "Cheque MICR Code");         
    }
 if (IsValid && document.getElementById('<%=TxtBank.ClientID%>').value.length > 0) {
     IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtBank.ClientID%>").value, "Bank Name");
 }
    
    if (!IsValid) {
        return false;
    }
 
}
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
 }
 else
 {
 alert("Please Select a Date");
 dt.focus();
 return false;
 }
 return true
 }
 
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GVInvPayment.ClientID %>');  
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup); 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }  
 
 var tr2visible=false;
 var tr3visible=false;
 function showpre(eId, state)
 {
 if (e = document.getElementById(eId)) 
 {
 if (state == null) 
 {
 e.style.display = (state ? 'none' : '');
 state = e.style.display == 'none';
 }
 }
 
 if(eId=='TR_Tax2')
 {
 tr2visible=true;
 }
 else if(eId=='TR_Tax3')
 {
 tr3visible=true;
 } 
 }
 
 
 function hidecell(type)
 {
 if(type=='onload')
 {
 if(document.getElementById('TR_Tax2'))
 { 
 document.getElementById('TR_Tax2').style.display = 'none';
 }
 if(document.getElementById('TR_Tax3'))
 { 
 document.getElementById('TR_Tax3').style.display = 'none';
 }
 }
 else
 {     
 if(document.getElementById('TR_Tax2'))
 {
  if(!tr2visible)
  {
  document.getElementById('TR_Tax2').style.display = 'none';
  }
 }
 if(document.getElementById('TR_Tax3'))
 { 
 if(!tr3visible)
  {
  document.getElementById('TR_Tax3').style.display = 'none';
  }
 }
 }
 }
 </script>
<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
var cal1x = new CalendarPopup("testdiv1");
var cal2x = new CalendarPopup("testdiv2");
cal2x.showNavigationDropdowns();
 </script>

</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();hidecell('onload');">
 <form id="form1" runat="server" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%" onmouseover="parent.resizeCaller();">
 <tr>
 <td > 
 <div style="width:100%;" class="headerContent">Entity: <asp:Label ID="LblEntity" runat="server"></asp:Label> Invoice Management  </div>
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contentTemplate>
 
 <table style="width:100%;">
 <tr>
 <td> 
 <asp:GridView CssClass="content" ID="GVPlatformModel" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"  AllowPaging="false" DataKeyNames="ENTITYCODE" OnSelectedIndexChanged="GVPlatformModel_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="PLATFORM" HeaderText="Platform"/>
 <asp:BoundField DataField="BUS_MODEL" HeaderText="Business Model"/>
 <asp:BoundField DataField="SERV_SDATE" HeaderText="Service Start date">
 </asp:BoundField>
 <asp:BoundField DataField="SERV_EDATE"  HeaderText="End Date" />
 <asp:BoundField DataField="INVOICE_FREQUENCY"  HeaderText="Invoice Frequency" />
 <asp:BoundField DataField="INVOICE_SDATE"  HeaderText="Invoice Start Date" />
 <asp:BoundField DataField="AGENT" HeaderText="Marketing Partner"  />
 <asp:ButtonField CommandName="View" Text="View" ButtonType="Link" Visible="false" />
  <asp:CommandField ShowSelectButton="True"  SelectText="Renew"  />
 <asp:TemplateField Visible="false">
 <ItemTemplate>
 <asp:Label ID="lblentity" runat="server" Text='<%# Eval("ENTITYTYPE") %>' ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
 </table> 
  
 <table style="width:100%" class="content" id="TabPlatform" runat="server" >
 <tr class="headerContent">
  <td style="width:25%">
  Platform<sup>*</sup></td>
 <td style="width:25%">
  Business Model<sup>*</sup></td>
 <td style="width:25%">
  Service Start Date<sup>*</sup></td>
 <td style="width:25%">
  End Date<sup>*</sup></td>

 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="ddlplatform1" runat="server" CssClass="content" >
  </asp:DropDownList>
 </td>
 <td>
 <asp:DropDownList ID="ddlbusiness1" runat="server" CssClass="content" >
  </asp:DropDownList>
 </td>
 <td><input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" readonly="readonly" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div>
 </td>
 <td>
 <input id="txtToDate" runat="server" style="width: 121px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" />
 <a id="anchor3x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 </td>
 
 </tr>
 <tr class="headerContent">
 <td>
  Invoice Start Date</td>
 <td>
  Invoice Frequency<sup>*</sup></td>
 <td>
  Marketing Partner/Agent</td>
 <td>
  Remarks</td>
  
 </tr>
 <tr>
 <td>
 <input id="TxtInvSDate" runat="server" style="width: 121px" maxlength="10" type="text" readonly="readonly" enableviewstate="true"/>
 <a id="anchor5x" onclick="cal2x.select(document.getElementById('<%=TxtInvSDate.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 </td>
 <td>
 <asp:DropDownList ID="DdlFrequency" runat="server">
 <asp:ListItem>Monthly</asp:ListItem>
 <asp:ListItem>Quarterly</asp:ListItem>
 <asp:ListItem>Half Yearly</asp:ListItem>
 <asp:ListItem>Yearly</asp:ListItem>
 <asp:ListItem>One Time</asp:ListItem>
 </asp:DropDownList>
 </td>
 <td>
 <asp:TextBox ID="TxtAgent" runat="server" Width="96%" MaxLength="50"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtBusinessRemark" runat="server" Width="96%" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
 </td>
 
 </tr>
 </table>
  <asp:Button ID="BtnUpdateInvData" runat="server" Text="Update Invoice Management Data" CssClass="formbuttonb" OnClientClick="return ValidateInvoiceData()" OnClick="BtnUpdateInvData_Click"  /> &nbsp;   
  <asp:Button ID="BtnCancelrenewal" runat="server" Text="Cancel" CssClass="formbuttonb" OnClick="BtnCancelrenewal_Click"  />
     <asp:Label ID="Lblmsg1" runat="server" CssClass="bluecontentbold"></asp:Label>
<br />

</contentTemplate> 
 </asp:UpdatePanel>  
<br />
<br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <div id="DivDate" runat="server">
 <table class="contents" style="width:100%">
 <tr>
 <td style="width:20%" class="contentbold">Platform<sup>*</sup></span> </td>
 <td style="width:15%">
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="ddlplatform" runat="server" CssClass="content" Width="97%"  AutoPostBack="true" OnSelectedIndexChanged="ddlplatform_SelectedIndexChanged">
  </asp:DropDownList>
  </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnUpdateInvData" />   
 </Triggers>
 </asp:UpdatePanel></td>
 <td style="width:10%"> </td>
 <td style="width:50%"> </td>
 </tr> 
 <tr>
 <td class="contentbold">Business Model<sup>*</sup> </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:Label ID="Lblbusiness" runat="server" CssClass="bluecontentbold"></asp:Label>
  </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="ddlplatform" />   
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td> </td>
 <td> </td>
 </tr>
 
 <tr>
 <td class="contentbold">Invoice Amt. (INR)<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TxtInvoice" runat="server" Width="97%" MaxLength="15"></asp:TextBox>
 </td>
 <td> </td>
 <td> </td>
 </tr>
 
 <tr>
 <td class="contentbold">Tax1</td>
 <td>
 <asp:DropDownList ID="DdlTax" runat="server" OnSelectedIndexChanged="DdlTax_OnSelectedIndexChanged" AutoPostBack="true" CssClass="content" Width="98%"></asp:DropDownList>
 </td>
 <td class="contentbold">Tax % </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="DdlTaxRate" runat="server" CssClass="content" Width="80px"></asp:DropDownList>
 <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Tax2'); return false;" Text="Add"></asp:LinkButton>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlTax" />
 </Triggers>
 </asp:UpdatePanel> 
  </td>
 </tr> 
 <tr id="TR_Tax2">
 <td class="contentbold">Tax2</td>
 <td>
 <asp:DropDownList ID="DdlTax2" runat="server" OnSelectedIndexChanged="DdlTax2_OnSelectedIndexChanged" AutoPostBack="true" CssClass="content" Width="98%"></asp:DropDownList>
 </td>
 <td class="contentbold">Tax % </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel6" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="DdlTaxRate2" runat="server" CssClass="content" Width="80px"></asp:DropDownList>
 <asp:LinkButton ID="Lb2" runat="server" OnClientClick="showpre('TR_Tax3'); return false;" Text="Add"></asp:LinkButton>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlTax2" />
 </Triggers>
 </asp:UpdatePanel>
 
  </td>
 </tr>
 <tr id="TR_Tax3">
 <td class="contentbold">Tax3</td>
 <td>
 <asp:DropDownList ID="DdlTax3" runat="server" OnSelectedIndexChanged="DdlTax3_OnSelectedIndexChanged" AutoPostBack="true" CssClass="content" Width="98%"></asp:DropDownList>
 </td>
 <td class="contentbold">Tax % </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel7" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="DdlTaxRate3" runat="server" CssClass="content" Width="80px"></asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlTax3" />
 </Triggers>
 </asp:UpdatePanel>
 
  </td>
 </tr>
 <tr>
 <td class="contentbold">Remarks</td>
 <td>
  <asp:TextBox ID="TxtInvRemark" runat="server" Width="97%" MaxLength="1000"></asp:TextBox>
 </td>
 <td></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentbold"> Date(Month/Year)<sup>*</sup></td>
 <td> <input id="TxtInvoiceDate" runat="server" style="width: 100px" readonly="readonly" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor4x" onclick="cal2x.select(document.getElementById('<%=TxtInvoiceDate.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> &nbsp;
 </td>
 <td colspan="2"><asp:Button id="BtnCreateInvoice" runat="server" CssClass="formbutton" OnClientClick="return ValidateCreateInvoice()" Text="Create Invoice and Email" OnClick="BtnCreateInvoice_Click" ></asp:Button>
     <asp:Label ID="Lblmsg2" runat="server" CssClass="bluecontentbold"></asp:Label>
     </td> 
 </tr>
 </table>
 </div>
 <br /> 
 
 <table style="width:100%" class="content" id="TablePayment" runat="server">
<tr class="headerContent">
 <td style="width:16%"> Payment Amt. (INR)<sup>*</sup></td>
 <td style="width:16%"> Payment Date<sup>*</sup></td>
 <td style="width:16%"> Payment Method</td>
 <td style="width:16%"> Cheque/EFT No.</td>
 <td style="width:16%"> Cheque MICR Code</td>
 <td style="width:20%"> Bank Name</td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtPremAmt" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td><input id="txtPayDate" readonly="readonly" runat="server" style="width: 110px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor2x" onclick="cal2x.select(document.getElementById('<%=txtPayDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a>
 <div id="Div1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> 
 </td>
 <td><asp:DropDownList ID="DdlPayment" runat="server" Width="98%" ></asp:DropDownList></td>
 <td><asp:TextBox ID="TxtCheque" runat="server" MaxLength="25" Width="98%"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtMICR" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TxtBank" runat="server" MaxLength="50" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="6">
 <asp:Button ID="BtnUpdatePayment" runat="server" Text="Update Payment Data" CssClass="formbuttonb" Width="160px"  OnClientClick="return ValidateInvoicePayment()" OnClick="BtnUpdatePayment_Click" />
  &nbsp; <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="formbuttonb" Width="120px" OnClick="BtnCancel_Click1"  />
 </td>
 </tr>
 </table>
 

  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVInvPayment" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="20"   RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GVInvPayment_PageIndexChanging" OnSelectedIndexChanged="GVInvPayment_SelectedIndexChanged" OnRowCommand="GVInvPayment_OnRowCommand" OnRowDataBound="GVInvPayment_OnRowDataBound" >
 <Columns>
 <asp:BoundField DataField="INV_MONTHYEAR" HeaderText="Invoice Date"/>
 <asp:BoundField DataField="PLATFORM" HeaderText="Platform"/>
 <asp:BoundField DataField="BUS_MODEL" HeaderText="Business Model"/>
 <asp:BoundField DataField="INVOICEAMT" HeaderText="Invoice Amt.">
 </asp:BoundField>
 <asp:BoundField DataField="TAXAMT" HeaderText="Tax Amt." />
  <asp:BoundField DataField="TOTALAMT" HeaderText="Total Bill Amt." />
 <asp:BoundField DataField="PAY_DATE1"  HeaderText="Payment Date" />
 <asp:BoundField DataField="PAY_AMT" HeaderText="Payment Amt."/>
 
 <asp:BoundField DataField="PAY_METHOD" HeaderText="Payment Method"  />
 <asp:BoundField DataField="CHEQUENO" HeaderText="Cheque/EFT No."  />
 <asp:BoundField DataField="MICRCODE" HeaderText="Cheque MICR Code" />
 <asp:BoundField DataField="BANKNAME" HeaderText="Bank"  />
 <asp:TemplateField>
 <ItemTemplate>
    <asp:LinkButton ID="BtnView" runat="Server" Text="View Invoice" OnClick="BtnView_OnClick" OnLoad="BtnView_OnLoad">
    </asp:LinkButton>
 </ItemTemplate>
</asp:TemplateField>
 
 
  <asp:CommandField ShowSelectButton="True"  SelectText="Update"  />
  
 <asp:TemplateField Visible="false">
 <ItemTemplate>
 <asp:Label ID="lblentity" runat="server" Text='<%# Eval("ENTITYTYPE") %>' ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnUpdatePayment" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCreateInvoice" />
 <asp:asyncPostBackTrigger ControlID="BtnCancel" /> 
 <asp:asyncPostBackTrigger ControlID="GVInvPayment" />  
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
 <div class="header">Checking...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <div style="height:120px;"></div>
 </td>
 </tr>
 </table>

 </form>
</body>
</html>
