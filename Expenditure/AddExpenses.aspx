<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddExpenses.aspx.cs" Inherits="Expenditure_AddExpenses" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            //if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function isNumberKey(e) {
            var charCode = (e.which) ? e.which : e.keyCode;
            if (charCode == 46)
                return true;
            if (charCode == 9)
                return true;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            if (charCode == 17 || charCode == 2)
                return false;

            return true;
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
    <%--Date end--%>    <%--<link type="text/css" href="jquery-ui-1.8.19.custom.css" rel="stylesheet" />
<script type="text/javascript" src="jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript">
    $(function () {
        $("#txtChequeDate").datepicker({ dateFormat: 'dd/mm/yy' });
        $("#txtProposalon").datepicker({ dateFormat: 'dd/mm/yy' });
        $("#txtFTDate").datepicker({ dateFormat: 'dd/mm/yy' });
        $("#txtATDate").datepicker({ dateFormat: 'dd/mm/yy' });
        $("#txtDeniedDate").datepicker({ dateFormat: 'dd/mm/yy' });
        $("#txtBankDate").datepicker({ dateFormat: 'dd/mm/yy' });
        
    });
</script>--%>
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
    <div>
     <br />
<%--<a id="a_ppnhome" href="ExpensesInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> 
        <a href="~/PPN/Hospital/UI/HospitalPreauthInbox.aspx"   id="a_Home" runat="server"  class="formbutton" ><span>Home</span></a>&nbsp;&nbsp;--%>
       <a href="AddExpenses.aspx" id="a_expense_add" runat="server"  class="formbutton" ><span>Add Expense</span></a>&nbsp;&nbsp;
<a href="ExpensesInbox.aspx" id="a_expense_inbox" runat="server" class="formbutton" ><span>Expenses Inbox</span></a>&nbsp;&nbsp;
<a href="ExpenditureInbox.aspx" id="a_expense_report" runat="server" class="formbutton"><span>Reports</span></a>
<a href="../UserManagement/Logout.aspx" id="a1" style="float:right;" runat="server" class="formbutton"><span>Logout</span></a>

        <br />
        <table cellpadding="0" cellspacing="0"  style="width:100%;">
            <tr class="contentBack">
                <td  style="width:25%;">&nbsp;</td>
                <td style="width:25%;">&nbsp;</td>
                <td  style="width:25%;">&nbsp;</td>
                <td style="width:25%;">&nbsp;</td>
            </tr>
            <tr>
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblService" runat="server" Text="Directorate"></asp:Label>
                </td>
                <td ><asp:Label ID="txtService" runat="server"  ></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblDistrict" runat="server" Text="District"></asp:Label>
                </td>
                <td ><asp:Label ID="txtDistrict" runat="server"  ></asp:Label></td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblHospital" runat="server" Text="Hospital"></asp:Label></td>
                <td ><asp:Label ID="txtHospital" runat="server"   ></asp:Label></td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label></td>
                <td ><asp:Label ID="txtDepartment" runat="server"   ></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack">
                <td >&nbsp;</td>
                <td class="contentbold">
    <asp:Label ID="LblTPAPayer" runat="server" > TPA/Payer <sup>*</sup></asp:Label></td>
                <td >
<asp:DropDownList ID="DdlProvider" runat="server" Width="230px" AutoPostBack="True" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" >
</asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblCategory" runat="server" Text="Select Expense Category"></asp:Label>
                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >

     <asp:DropDownList ID="ddlCategory" runat="server"  Width="230px" AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"  >
 
         
 </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="SubCategory">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblSubCategory" runat="server" Text="Select Sub Category"></asp:Label>
                    <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >

     <asp:DropDownList ID="ddlSubCategory" runat="server"  Width="230px" AutoPostBack="True" OnSelectedIndexChanged="ddlSubCategory_SelectedIndexChanged"  >
 
 </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
             
            
            <tr class="contentBack" runat="server" visible="false" id="TransferDistrict">
                <td >&nbsp;</td>
                <td class="contentbold">
                    Transfer District<asp:Label ID="Label15" runat="server" ForeColor="Red" Text="*"></asp:Label>
                    </td>
                <td >

    <asp:DropDownList ID="DDLtpaZone" runat="server"   Width="230px"  CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
    </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="Hospital">
                <td >&nbsp;</td>
                <td class="contentbold">
                    <asp:Label ID="lblHospital0" runat="server" Text="Hospital" ></asp:Label>
                    <asp:Label ID="Label16" runat="server" ForeColor="Red" Text="*"></asp:Label>
                    </td>
                <td >

    <asp:DropDownList ID="ddlHospital" runat="server"   Width="230px"  CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlHospital_SelectedIndexChanged"  >
    </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="Department">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblDepartment0" runat="server" Text="Department"></asp:Label> 
                    <asp:Label ID="Label17" runat="server" ForeColor="Red" Text="*"></asp:Label>
                    </td>
                <td >

                    <asp:DropDownList ID="ddlDepartment" runat="server"   Width="230px"  CssClass="content" Height="16px">  
    </asp:DropDownList> 
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="BedsPrev">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblBedsPrev" runat="server" Text="Number of beds till previous entry"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtBedsPrev" runat="server" MaxLength="5" ReadOnly="True"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="BedsCount">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblBedsCount" runat="server" Text="Number of Bed"></asp:Label></td>
                
                <td >
                    <asp:TextBox ID="txtBedsCount" runat="server" MaxLength="5" AutoPostBack="True" OnTextChanged="txtBedsCount_TextChanged"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="BedsAfter">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblBedsAfter" runat="server" Text="Number of beds after current entry"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtBedsAfter" runat="server" MaxLength="5" ReadOnly="True"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Paymentmode">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblPaymentmode" runat="server" Text="Payment Mode"></asp:Label>
                    <asp:Label ID="Label13" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <asp:DropDownList ID="ddlChequeType" runat="server"  Width="150px" OnSelectedIndexChanged="ddlChequeType_SelectedIndexChanged"  AutoPostBack="true"   >
                    <asp:ListItem Value="">Select</asp:ListItem>
                    <asp:ListItem Value="Cheque">Cheque</asp:ListItem>
                    <asp:ListItem Value="NEFT">NEFT</asp:ListItem>
                    </asp:DropDownList>
                    </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="ChequeDate">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblChequeDate" runat="server" Text="Select Cheque / NEFT Issue Date"></asp:Label>
                    <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <%--<asp:TextBox ID="txtChequeDate" readonly="true"  MaxLength="10"  CssClass="datepicker"   runat="server"></asp:TextBox>--%>
                    <input id="txtChequeDate" type="text" maxlength="10" class="datepicker"   readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="BankDate">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblBankDate" runat="server" Text="Date "></asp:Label>
                    <asp:Label ID="Label5" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <%--<asp:TextBox ID="txtBankDate" readonly="true"  MaxLength="10"  CssClass="datepicker"   runat="server"></asp:TextBox>--%>
                    <input id="txtBankDate" type="text" maxlength="10" class="datepicker"   readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Proposedon">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblProposalon" runat="server" Text="Proposal Submitted on "></asp:Label>
                    <asp:Label ID="Label6" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <%--<asp:TextBox ID="txtProposalon"  readonly="true" MaxLength="10"  CssClass="datepicker" runat="server"></asp:TextBox>--%>
                    <input id="txtProposalon" type="text" maxlength="10" class="datepicker"    readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            
            <tr class="contentBack" runat="server" visible="false" id="ChequeNo">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblChequeNo" runat="server" Text="Cheque No / NEFT Transaction No"></asp:Label>
                    <asp:Label ID="Label7" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td colspan="2" >
                    <asp:TextBox ID="txtChequeNo" runat="server"  MaxLength="6" Visible="False"   ></asp:TextBox>
                    <asp:TextBox ID="txtNeft" runat="server"  MaxLength="20" Visible="False"   ></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" visible="false" id="Amount">
                <td >&nbsp;</td>
                <td class="contentbold" ><asp:Label ID="lblAmount" runat="server" Text="Amount (in Rs.)"></asp:Label>
                    <asp:Label ID="Label8" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <asp:TextBox ID="txtAmount" runat="server"  MaxLength="10"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="Issued">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblIssued" runat="server" Text="Issued To Whom"></asp:Label>
                    <asp:Label ID="Label9" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <asp:TextBox ID="txtIssued" runat="server"  MaxLength="150"></asp:TextBox>

     <asp:TextBox ID="ddlIssuedType" runat="server"  Width="230px"   >
 
 </asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Item">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtItem" runat="server"  MaxLength="500"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
             <tr class="contentBack" runat="server" visible="false" id="Status">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblStatus" runat="server" Text="Status "></asp:Label>
                    <asp:Label ID="Label10" runat="server" ForeColor="Red" Text="*"></asp:Label>
                 </td>
                <td >

     <asp:DropDownList ID="ddlStatus" runat="server"  Width="230px" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"  >
 <asp:ListItem Value="0">Select Status</asp:ListItem>
    <asp:ListItem Value="1">Approved</asp:ListItem>
    <asp:ListItem Value="2">Denied</asp:ListItem>
 </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="FundsTransfer">
                <td >&nbsp;</td>
                <td class="contentbold" ><asp:Label ID="lblFundsTransfer" runat="server" Text="Funds transferred (in Rs.) "></asp:Label>
                    <asp:Label ID="Label11" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <asp:TextBox ID="txtFundsTransfer" runat="server"  MaxLength="13"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="FTDate">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblFTDate" runat="server" Text="Date "></asp:Label>
                    <asp:Label ID="Label12" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td >
                    <%--<asp:TextBox ID="txtFTDate" readonly="true" MaxLength="10"  CssClass="datepicker"  runat="server"></asp:TextBox>--%>
                    <input id="txtFTDate" type="text" maxlength="10" class="datepicker"   readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Purpose">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblPurpose" runat="server" Text="Purpose"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtPurpose" runat="server" TextMode="MultiLine"  MaxLength="500"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="AmountTransfer">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblAmountTransfer" runat="server" Text="Amount transferred back , if any (in Rs.)"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtAmountTransfer" runat="server"  MaxLength="13"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="ATDate">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblATDate" runat="server" Text="Date"></asp:Label></td>
                <td >
                    <%--<asp:TextBox ID="txtATDate" readonly="true" MaxLength="10"  CssClass="datepicker"  runat="server"></asp:TextBox>--%>
                    <input id="txtATDate" type="text" maxlength="10" class="datepicker"   readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" runat="server" visible="false" id="DeniedDate">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblDeniedDate" runat="server" Text="Denied Date"></asp:Label></td>
                <td >
                    <%--<asp:TextBox ID="txtDeniedDate" readonly="true" MaxLength="10"  CssClass="datepicker"  runat="server"></asp:TextBox>--%>
                    <input id="txtDeniedDate" type="text" maxlength="10" class="datepicker"  style="width:70%" readonly="readonly"   runat="server"  />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Remarks">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblRemarks" runat="server" Text="Remarks"></asp:Label></td>
                <td >
                    <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine"  MaxLength="500"></asp:TextBox>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" visible="false" id="Upload">
                <td >&nbsp;</td>
                <td class="contentbold"><asp:Label ID="lblUpload" runat="server" Text="Upload Resolution file"></asp:Label>&nbsp;<asp:Label ID="lblUploads" runat="server" ForeColor="Red" Text="*"></asp:Label>
                </td>
                <td colspan="2" >

     <asp:FileUpload ID="ftpUploadFiles1" runat="server" />
     <asp:LinkButton ID="LBFile1" runat="server" OnClick="LBFile1_Click"></asp:LinkButton>
                </td>
            </tr>
            <tr class="contentBack" >
                <td >&nbsp;</td>
                <td >&nbsp;</td>
                <td >
                    <asp:Button ID="btnSave" runat="server" Text="   Save   " OnClick="btnSave_Click" Enabled="False" style="height: 26px" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr class="contentBack" >
                <td  colspan="4"><span  class="contentbold"  style="color:red " > 
                  Note: </span> <span  class="contentbold"  style="color:blue " > <br />Consumables : 45% of approved amount up to 5H and 40% after 6H.<br />
                  Infrastructure : 20% of approved amount up to 5H and 17% after 6H. </span></td>
                
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
