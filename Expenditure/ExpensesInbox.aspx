<%@ Page Title="" Language="C#" MasterPageFile="~/Expenditure/HS_Expenditure_User.master" AutoEventWireup="true" CodeFile="ExpensesInbox.aspx.cs" Inherits="Expenditure_ExpensesInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
    function onUpdating() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
    pnlPopup.style.display = '';
    var x = 400;
    var y = 140;
    Sys.UI.DomElement.setLocation(pnlPopup, x, y);
}
function onUpdated() {
    var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
    pnlPopup.style.display = 'none';
}
 
</script>
    <script type="text/javascript" language="javascript">
        function ValidateDate() {
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                return date1();
            }
            return true
        }

        function expmisValidate() {
            if (!ValidateDate()) {
                return false;
            }
        }
 </script>
 <script language="javascript" type="text/javascript">
     function date1() {
         if (document.getElementById('<%=txtToDate.ClientID%>').value) {
             var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
             var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
             if (compareDate(date1, date2) == false) {
                 document.getElementById('<%=txtToDate.ClientID%>').value = "";
                 return false;
             }
             else {
                 return maxdate(181);
             }
         }
     }
     function maxdate(maxval) {
         if (document.getElementById('<%=txtToDate.ClientID%>').value) {
        var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
        var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
        var array1 = date1.split("/");
        var array2 = date2.split("/");
        var month1 = array1[1];
        var day1 = array1[0];
        var year1 = array1[2];
        var month2 = array2[1];
        var day2 = array2[0];
        var year2 = array2[2];
        var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
        var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
        var difference = to.getTime() - from.getTime();
        var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
        difference -= daysDifference * 1000 * 60 * 60 * 24;
        if (daysDifference >= parseInt(maxval, 10)) {
            alert("Difference between From Date and To Date should be  less than " + maxval + " Days ");
            document.getElementById('<%=txtToDate.ClientID%>').value = "";
            return false;
        }
        else {
            return true;
        }
    }
}

</script>
<%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />	 
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"   ></script>
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
	<script type="text/javascript" language="JavaScript">
	    $(function () {
	        $(".datepicker").datepicker({
	            changeMonth: true,
	            changeYear: true,
	            yearRange: "-100:+0",
	            dateFormat: 'dd/mm/yy'
	        });
	    });

	    function allownumbers(e) {
	        var a = e.charCode;
	        if (a == 0) { return; }
	        return ((a >= 48 && a <= 57));
	    }

	</script> 
    <%--Date end--%>

<table width="100%" class="content">
<tr>
<td colspan="4" class="gridheader">
Expenses Inbox
</td>
</tr>
<tr>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label3" runat="server" >Category</asp:Label></td>
<td style="width:25%;">

     <asp:DropDownList ID="ddlCategory" runat="server"  Width="230px" AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"  >
 <asp:ListItem Value="0">Select Category</asp:ListItem>
    <asp:ListItem Value="1">Incentive</asp:ListItem>
    <asp:ListItem Value="2">Consumables</asp:ListItem>
         <asp:ListItem Value="3">Infrastructure</asp:ListItem>
    <asp:ListItem Value="4">Bank Charges</asp:ListItem>
         <asp:ListItem Value="5">Bank Interests</asp:ListItem>
         <asp:ListItem Value="6">Others</asp:ListItem>
 </asp:DropDownList>
                </td>
<td style=" width:25%;" class="contentbold"><asp:Label ID="LblSubCategory" runat="server" >Sub Category</asp:Label></td>
<td style="width:25%;">

     <asp:DropDownList ID="ddlSubCategory" runat="server"  Width="230px"  Enabled="false"  >
 <asp:ListItem Value="0">Select Sub Category</asp:ListItem>
    <asp:ListItem Value="1">Drugs</asp:ListItem>
    <asp:ListItem Value="2">Implants</asp:ListItem>
         <asp:ListItem Value="3">Proposals-TNMSC</asp:ListItem>
    <asp:ListItem Value="4">Others</asp:ListItem>
 </asp:DropDownList>

     <asp:DropDownList ID="ddlSubCategory1" runat="server"  Width="230px" Visible="False"    >
 <asp:ListItem Value="0">Select Sub Category</asp:ListItem>
    <asp:ListItem Value="1">Manpower</asp:ListItem>
    <asp:ListItem Value="2">Beds</asp:ListItem>
         <asp:ListItem Value="3">Proposals-PWD</asp:ListItem>
    <asp:ListItem Value="4">Proposals-TNMSC</asp:ListItem>
         <asp:ListItem Value="5">Others</asp:ListItem>
 </asp:DropDownList>
                </td>
</tr>

<tr>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label1" runat="server" >From Date</asp:Label></td>
<td style="width:25%;"> 
  <%--  <asp:TextBox ID="txtFromDate" MaxLength="10"  CssClass="datepicker" ReadOnly="true" style="width:70%" runat="server"></asp:TextBox>--%>
        
    <input id="txtFromDate" type="text" maxlength="10" class="datepicker"  style="width:70%" readonly="readonly"   runat="server"  />
</td>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label2" runat="server" >To Date</asp:Label></td>
<td style="width:25%;">
   <%-- <asp:TextBox ID="txtToDate" MaxLength="10"  CssClass="datepicker" ReadOnly="true" style="width:70%" runat="server"></asp:TextBox>--%>
        <input id="txtToDate" type="text" maxlength="10" class="datepicker"  style="width:70%" readonly="readonly"  runat="server"  />
</td>
</tr>

<tr>
<td style="width:25%;" class="contentbold">Payer </td>
<td>
 <asp:DropDownList ID="ddltpa" runat="server"   Width="230px"  CssClass="content"  >
 </asp:DropDownList></td>
<td></td>
<td><%--<asp:ImageButton ID="ImageButton2"  OnClientClick="return ValidateDate();"  OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../images/search.gif"></asp:ImageButton>--%>
    <asp:Button id="ImageButton2" runat="server" CssClass="formbutton" Width="125px"  OnClientClick="return ValidateDate();"  OnClick="btnsearch_ServerClick"  Text="Search" ></asp:Button> 
    &nbsp;&nbsp;&nbsp;&nbsp; 
    <asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px"  Text="Download Excel" OnClick="Expandmis_Click"></asp:Button> 

</td>
</tr>

<tr>
<td colspan="4" >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" 
    OnRowDataBound="dgrdsearch_RowDataBound" DataKeyNames="REFNO" EnableModelValidation="True" 
    OnRowCommand="dgrdsearch_RowCommand" OnRowCreated="dgrdsearch_RowCreated" >
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr.#
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
    <%--<asp:HyperLinkField DataTextField="REFNO" HeaderText="Complaint No" DataNavigateUrlFields="REFNO"
DataNavigateUrlFormatString="ComplaintHistory.aspx?REFNO={0}" SortExpression="REFNO" />--%>
<asp:BoundField HeaderText="Date" DataField="DATES" SortExpression="DATES1" ></asp:BoundField>
<asp:BoundField HeaderText="Expense Category" DataField="EXPENSECATEGORY" SortExpression="EXPENSECATEGORY" />
<asp:BoundField HeaderText="Expense Sub Category" DataField="SUBCATEGORY" SortExpression="SUBCATEGORY" />
<asp:BoundField HeaderText="Amount (in Rs.)" DataField="EXPENSEAMOUNT" SortExpression="EXPENSEAMOUNT" ></asp:BoundField>
<asp:BoundField HeaderText="Remarks" DataField="Remarks" SortExpression="Remarks" ></asp:BoundField>
<asp:BoundField HeaderText="REFNO" DataField="REFNO" SortExpression="REFNO" Visible="false" ></asp:BoundField>
<asp:BoundField HeaderText="createdDATE" DataField="createdDATE" SortExpression="createdDATE" ></asp:BoundField>
<%--<asp:BoundField HeaderText="Uploaded File" DataField="EXPENSES_FILE" SortExpression="EXPENSES_FILE" ></asp:BoundField>--%>

    <asp:TemplateField HeaderText="Resolution File">  
                                    <ItemTemplate>  
                                        <asp:LinkButton ID="lnkDownload" runat="server" CausesValidation="False" OnClick="LblDownload_Click"
                                             Text='<%# Eval("EXPENSES_FILE") %>' />  
                                    </ItemTemplate>  
                                </asp:TemplateField> 


<asp:HyperLinkField DataNavigateUrlFields="REFNO"
DataNavigateUrlFormatString="AddExpenses.aspx?REFNO={0}" Text="Edit" />
    <%--<asp:CommandField ButtonType="Link"  ShowDeleteButton="True" />--%>


<asp:TemplateField ShowHeader="False">
    <ItemTemplate>
        <asp:Button ID="DeleteButton" runat="server" Text="Delete" CommandArgument='<%# Eval("REFNO") %>'
                    CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this event?');"
                    AlternateText="Delete" />               
    </ItemTemplate>
</asp:TemplateField> 

</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ImageButton2" />
<%--<asp:AsyncPostBackTrigger ControlID="Link" />--%>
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
<div class="header">Loading...</div>
<div class="body">
<img src="../../../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel> 
</td>
</tr>
<tr>
<td colspan="4" >
    <span  class="contentbold"  style="color:red " > 
                  Note: </span> <span  class="contentbold"  style="color:blue " > <br />Consumables : 45% of approved amount up to 5H and 40% after 6H.<br />
                  Infrastructure : 20% of approved amount up to 5H and 17% after 6H. </span>
</td>
</tr>
</table>
</asp:Content>

