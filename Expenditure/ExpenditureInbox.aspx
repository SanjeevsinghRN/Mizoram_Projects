<%@ Page Title="" Language="C#" MasterPageFile="~/Expenditure/HS_Expenditure_User.master" AutoEventWireup="true" CodeFile="ExpenditureInbox.aspx.cs" Inherits="Expenditure_ExpenditureInbox" %>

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
	            dateFormat: 'dd/mm/yy',
	            datepicker: true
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
<td colspan="8" class="gridheader">
    Report</td>
</tr>

<tr>
    <td  class="contentbold">Report Start From</td>
    <td><asp:DropDownList ID="ddlOverReportStartFrom" runat="server"   Width="230px"  CssClass="content">
            <asp:ListItem Value="11/01/2020">11/01/2020</asp:ListItem>
            <asp:ListItem Value="11/01/2012">11/01/2012</asp:ListItem>
        </asp:DropDownList>
    </td>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
</tr>

<tr>

<td style="width:12%;" class="contentbold"><asp:Label ID="Label3" runat="server" >Report Type</asp:Label></td>
<td style="width:12%;">

     <asp:DropDownList ID="ddlreportType" runat="server"  Width="230px"   >
 <%--<asp:ListItem Value="0">Select Category</asp:ListItem>--%>
    <asp:ListItem Value="1">Overall Report</asp:ListItem>
    <asp:ListItem Value="2">Consolidated Expense Report</asp:ListItem>
    <asp:ListItem Value="3">Claims Report</asp:ListItem> 
 </asp:DropDownList>
</td>
<td style="width:12%;" class="contentbold"><asp:Label ID="lblService" runat="server" Text="Directorate"></asp:Label>
</td>
<td style="width:12%;">
    
    <asp:DropDownList ID="ddlService" runat="server"   Width="230px"  CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlService_SelectedIndexChanged">
        <asp:ListItem Value="">Select</asp:ListItem>
        <asp:ListItem Value="DME">DME</asp:ListItem>
        <asp:ListItem Value="DMS">DMS</asp:ListItem>
        <asp:ListItem Value="DPH">DPH</asp:ListItem>
	<asp:ListItem Value="OTHERS">OTHERS</asp:ListItem>
    </asp:DropDownList>
                </td>


    <td  class="contentbold" colspan="2" style="width: 400px" >
    <table cellpadding="0" cellspacing="0" style="width: 400px">
        <tr class="contentbold">
            <td><asp:Label ID="Label1" runat="server" >From Date</asp:Label></td>
            <td align="left"> 
    
    <input id="txtFromDate" type="text" maxlength="10" class="datepicker" readonly="readonly"  style="width:100px"   runat="server"  /></td>
            <td><asp:Label ID="Label2" runat="server" >To Date</asp:Label></td>
            <td>
    <input id="txtToDate" type="text" maxlength="10" class="datepicker" readonly="readonly"  style="width:100px"   runat="server"  /></td>
        </tr>
    </table>
    </td>
<td style="width:13%;"  class="contentbold">&nbsp;</td>
<td style="width:13%;">
    &nbsp;</td>
</tr>

<tr>
<td   class="contentbold">
                <asp:Label ID="lblDistrict" runat="server" Text="District"></asp:Label></td>
<td>     
    <asp:DropDownList ID="DDLtpaZone" runat="server"   Width="230px"  CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
    </asp:DropDownList>
</td>
<td   class="contentbold">
                <asp:Label ID="lblMainHospital" runat="server" Text="Hospital/Institution"></asp:Label></td>
<td  >
    <asp:DropDownList ID="ddlMainHospital" runat="server"   Width="230px"  CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlMainHospital_SelectedIndexChanged"  >
    </asp:DropDownList>
    </td>
    <td  class="contentbold" colspan="2" style="width: 400px">
    <table cellpadding="0" cellspacing="0" style="width: 400px">
        <tr class="contentbold">
            <td style="width: 100px"><asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label> </td>
             
            <td align="left" style="width: 100px"> <asp:DropDownList ID="ddlDepartment" runat="server"   Width="290px"  CssClass="content">
        <asp:ListItem Value="">All</asp:ListItem>
    </asp:DropDownList> </td>
            <td style="width: 50px" >
    &nbsp;</td>
            <td style="width: 50px" >
    &nbsp;</td>
             
        </tr>
    </table>
    </td>

 


<td  class="contentbold" ><asp:Label ID="lblTpa" runat="server" Text="Payer" Visible="False"></asp:Label> </td>
    <td><asp:DropDownList ID="ddltpa" runat="server"   Width="230px"  CssClass="content" Visible="False" >
 </asp:DropDownList></td>
</tr>

<tr>
<td class="contentbold"><asp:Label ID="lblHospital" runat="server" Text="Hospital" Visible="False"></asp:Label></td>
<td>  
    <asp:DropDownList ID="ddlHospital" runat="server"   Width="230px"  CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlHospital_SelectedIndexChanged" Visible="False">
    </asp:DropDownList>
                </td>
<td></td>
<td></td>
<td>
    <%--<asp:Button id="ImageButton3" runat="server" CssClass="formbutton" Width="125px"  OnClientClick="return ValidateDate();"  OnClick="btnsearch_ServerClick"  Text="Generate Report" ></asp:Button> --%>
    <asp:Button id="ImageButton3" runat="server" CssClass="formbutton" Width="125px"  OnClick="btnsearch_ServerClick"  Text="Generate Report" style="height: 26px" ></asp:Button> 
    </td>
<td><%--<asp:ImageButton ID="ImageButton2"    OnClientClick="return ValidateDate();"  OnClick="btnsearch_ServerClick"  runat="server" ImageUrl="../images/search.gif"></asp:ImageButton>--%>
    <asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px"  Text="Download Excel" OnClick="Expandmis_Click"></asp:Button> 

    </td>

<td></td>
<td></td>
</tr>

<tr>
<td colspan="8" >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
    <table cellpadding="0" cellspacing="0" style="width: 100%">
        <tr>
            <td>
                <asp:GridView ID="dgrdsearch" runat="server" AllowPaging="True" ShowFooter="false" AllowSorting="True" AutoGenerateColumns="False" CaptionAlign="Left" CssClass="content" DataKeyNames="Hosp_Name" DataSourceID="ObjectDataSource1" EnableViewState="false" HorizontalAlign="Left" OnPageIndexChanging="dgrdsearch_PageIndexChanging" OnRowCommand="dgrdsearch_OnRowCommand" OnRowDataBound="dgrdsearch_RowDataBound" PageSize="10" Width="100%">
                    <Columns>
                         <%--Starts from 0--%>   
                        <asp:TemplateField HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9">
                            <HeaderTemplate>
                                Sr.#
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="District" HeaderText="District" SortExpression="District" />
                       <%-- <asp:BoundField DataField="Hosp_Name" HeaderStyle-BackColor="#a9c5e2" HeaderText="Hospital" ItemStyle-BackColor="#dae9f9" SortExpression="Hosp_Name" />--%>
                        <asp:BoundField DataField="GROUPNAME" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9" HeaderText="Hospital/Institution" SortExpression="GROUPNAME" />
                        <asp:HyperLinkField DataTextField="Hosp_Name"   HeaderText="Entity Name"   DataNavigateUrlFields="hosp_Code"
DataNavigateUrlFormatString="ExpensesInbox.aspx?REF={0}" SortExpression="hosp_Code" Target="_blank" />                        
                        <asp:BoundField DataField="Department" HeaderText="Department" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9" SortExpression="Department" />
                        <asp:BoundField DataField="Directorate"   HeaderText="Directorate" SortExpression="Directorate" />  
                        <%--6 starts down--%>                      
                        <asp:BoundField DataField="PreAuthCNT" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9" HeaderText="Count" SortExpression="PreAuthCNT" />
                        <asp:BoundField DataField="PreAuthAMT" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9" HeaderText="Amt"   SortExpression="PreAuthAMT" />
                        <asp:BoundField DataField="ClaimCNT"   HeaderText="Count" SortExpression="ClaimCNT" />
                        <asp:BoundField DataField="ClaimAMT"  HeaderText="Amt" SortExpression="ClaimAMT" />
                        <asp:BoundField DataField="TotalAppClaimsCnt"   HeaderText="Count" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9"  SortExpression="TotalAppClaimsCnt" />
                        
                        <asp:BoundField DataField="FundToBank"   HeaderText="Amt" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9"  SortExpression="FundToBank" />
                        <asp:BoundField DataField="CorpusFUND"   HeaderText="Corpus Fund - 28% of approved amount" SortExpression="CorpusFUND" />                        
                        <asp:BoundField DataField="AmountReceived" HeaderStyle-BackColor="#a9c5e2" ItemStyle-BackColor="#dae9f9"  HeaderText="Actual Fund to Hospital (X)"  SortExpression="AmountReceived" />
                        <%--13 starts down--%>
                        <asp:BoundField DataField="15_approved_amount_Incentive" HeaderText="Amt" SortExpression="15_approved_amount_Incentive" />
                        <asp:BoundField DataField="45_Manpower" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="45_Manpower" />
                        <asp:BoundField DataField="45_Drugs" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="45_Drugs" />
                        <asp:BoundField DataField="45_Implants" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="45_Implants" />
                        <asp:BoundField DataField="45_Proposals_TNMSC" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="45_Proposals_TNMSC" />
                        <asp:BoundField DataField="45_Others" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="45_Others" />
                        <asp:BoundField DataField="Total45" HeaderStyle-BackColor="#a9c5e2" HeaderText=" " ItemStyle-BackColor="#dae9f9" SortExpression="Total45" />
                        <%--20 starts down--%>   
                        <asp:BoundField DataField="20_Manpower" HeaderText="Amt" SortExpression="20_Manpower" />
                        <asp:BoundField DataField="20_Beds" HeaderText="Amt" SortExpression="20_Beds" />
                        <asp:BoundField DataField="20_Proposals_PWD" HeaderText="Amt" SortExpression="20_Proposals_PWD" />
                        <asp:BoundField DataField="20_Proposals_TNMSC" HeaderText="Amt" SortExpression="20_Proposals_TNMSC" />
                        <asp:BoundField DataField="20_Others" HeaderText="Amt" SortExpression="20_Others" />
                        <asp:BoundField DataField="Total20" HeaderText=" " SortExpression="Total20" />
                        <asp:BoundField DataField="Others_Income" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="Others_Income" />
                        <asp:BoundField DataField="Others_Expense" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="Others_Expense" />
                        <%--28 starts down--%>
                        <asp:BoundField DataField="BankCharges"   HeaderText="Amt"  SortExpression="BankCharges" />
                        <asp:BoundField DataField="FundAmtTransfered" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="FundAmtTransfered" />

                        <asp:BoundField DataField="FundAmtReceived" HeaderStyle-BackColor="#a9c5e2" HeaderText="Amt" ItemStyle-BackColor="#dae9f9" SortExpression="FundAmtReceived" />
                        <asp:BoundField DataField="BankInterests_Hospital" HeaderText="Amt" SortExpression="BankInterests_Hospital" />
                        <asp:BoundField DataField="BankInterests_TNHSP"  HeaderText="Amt" SortExpression="BankInterests_TNHSP" />
                        <asp:BoundField DataField="balanceinterest" HeaderText="Amt" SortExpression="balanceinterest" />

                        <%--34 starts down--%>
                        <%--<asp:BoundField DataField="AmountReceived" HeaderText="ClaimsreportAmountReceived" SortExpression="ClaimsreportAmountReceived" />--%>
                        <asp:BoundField DataField="expenditure" HeaderStyle-BackColor="#a9c5e2" HeaderStyle-HorizontalAlign="Center" ItemStyle-BackColor="#dae9f9" HeaderText="(a+b+c+ e+f+g)" SortExpression="expenditure" />
                        <asp:BoundField DataField="balance"  HeaderText="((x+d+h)-y)"    SortExpression="balance" />
                        <asp:BoundField DataField="OverallBalance"   HeaderStyle-BackColor="#a9c5e2" HeaderStyle-HorizontalAlign="Center" ItemStyle-BackColor="#dae9f9"   HeaderText="((x+d+h) - (a+b+c+e+f+g))"    SortExpression="OverallBalance" />
                        <asp:BoundField DataField="CREATEDDATE" HeaderStyle-BackColor="#a9c5e2" HeaderStyle-HorizontalAlign="Center" ItemStyle-BackColor="#dae9f9"   HeaderText="Last Modified date" SortExpression="CREATEDDATE" /> 
                    </Columns>
                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                    <AlternatingRowStyle BackColor="GhostWhite" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                <%--<asp:Label ID="lblNote" runat="server" ForeColor="Red" Text="Note: 45% of approved amount up to 5H and 40% after 6H.  20% of approved amount up to 5H and 17% after 6H." ></asp:Label>--%>
              <span  class="contentbold"  style="color:red " > 
                  Note: </span> <span  class="contentbold"  style="color:blue " > <br />Consumables : 45% of approved amount up to 5H and 40% after 6H.<br />
                  Infrastructure : 20% of approved amount up to 5H and 17% after 6H. </span>
            </td>
        </tr>
        <tr>
            <td >&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
    </table>

<br />

</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ImageButton3" />
</Triggers> 
</asp:UpdatePanel>
<ajaxtoolkit:updatepanelanimationextender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
</ajaxtoolkit:updatepanelanimationextender> 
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
</table>
</asp:Content>

