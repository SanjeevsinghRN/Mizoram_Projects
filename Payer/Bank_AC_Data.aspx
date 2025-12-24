<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bank_AC_Data.aspx.cs" Inherits="Payer_Bank_AC_Data" EnableSessionState="ReadOnly" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="Bank_AC_Data.aspx.cs" Inherits="Payer_Bank_AC_Data" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Claims Payment Management Platform</title>
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%=this.pnlPopup.ClientID%>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">

        function showHideContent(id, show) {
            if (document.getElementById(id)) {
                var elem = document.getElementById(id);
                if (show) {
                    elem.style.display = 'block';
                    elem.style.visibility = 'visible';
                }
                else {
                    elem.style.display = 'none';
                    elem.style.visibility = 'hidden';
                }
                document.getElementById('Lblmsg').innerText = "";

            }
        }
        function ValidateFields() {
            if (document.getElementById('<%=DdlBank1.ClientID%>').value.length < 3) {
                alert("Please Select Bank");
                document.getElementById("<%=DdlBank1.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtIFSC1.ClientID%>').value.length < 3) {
                alert("Please Enter IFSC Code");
                document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=TxtIFSC1.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtIFSC1.ClientID%>").value, "IFSC Code")) {
                    return false;
                }
            }

//if(isNaN(parseInt(document.getElementById('<%=TxtIFSC1.ClientID%>').value)))
//{
//alert("Please Enter IFSC Code in Numbers");
//document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
            //return false;
            //}
            if (document.getElementById('<%=DdlAccType1.ClientID%>').value == "0") {
                alert("Please Select Account Type");
                document.getElementById("<%=DdlAccType1.ClientID%>").focus();
                return false;
            }
<%--if(document.getElementById('<%=TxtAccNo.ClientID%>').value.length<3)
{
alert("Please Enter Account No");
document.getElementById("<%=TxtAccNo.ClientID%>").focus();
return false;
}--%>
            if (document.getElementById('<%=TxtAccNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtAccNo.ClientID%>").value, "Account No")) {
                    return false;
                }
            }
//if(isNaN(parseInt(document.getElementById('<%=TxtAccNo.ClientID%>').value)))
//{
//alert("Please Enter Account No.in Numbers");
//document.getElementById("<%=TxtAccNo.ClientID%>").focus();
            //return false;
            //}
            if (document.getElementById('<%=TxtBeneHospital.ClientID%>').value.length < 3) {
                alert("Please Enter Beneficiary Name");
                document.getElementById("<%=TxtBeneHospital.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtBeneHospital.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtBeneHospital.ClientID%>").value, "Beneficiary Name")) {
                    return false;
                }
            }

            if (!chkSpecialChars1('TxtIFSC1')) {
                document.getElementById("<%=TxtIFSC1.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtAccNo')) {
                document.getElementById("<%=TxtAccNo.ClientID%>").focus();
                return false;
            }
            if (!chkSpecialChars1('TxtBeneHospital')) {
                document.getElementById("<%=TxtBeneHospital.ClientID%>").focus();
                return false;
            }
            return true;
        }
    </script>

    <script language="javascript" type="text/javascript">

        function Validatesearch() {
            if (document.getElementById("<%=txtSearch.ClientID%>").value.length < 3) {
                alert("Please Enter Search Text and proceed");
                return false;
            }

            if (document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search Text")) {
                    return false;
                }
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <div class="form-header" id="myHeader">
            <h6>Manage Provider Bank Account Details</h6>
        </div>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Bank Account Details</a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label id="Label1" for="txtSearch" class="form-label small" runat="server">Hospital : </label>
                                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-6 mt-auto">
                                        <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
                                        <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="btn btn-primary btn-sm" OnClick="ExcelImageBtn_Click" />
                                    </div>
                                </div>
                                <div class="row">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="container-fluid" id="TabProviderAcc" runat="server" visible="false">
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <label for="LblHospital" class="form-label small">Provider</label>
                                                        <asp:Label ID="LblHospital" CssClass="form-label-value small" runat="server"></asp:Label>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <label for="DdlBank1" class="form-label small">Bank<sup>*</sup></label>
                                                        <asp:DropDownList ID="DdlBank1" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <label for="TxtIFSC1" class="form-label small">IFSC Code<sup>*</sup></label>
                                                        <asp:TextBox ID="TxtIFSC1" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox><asp:HiddenField ID="hidIfscCode" runat="server" />
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <label for="DdlAccType1" class="form-label small">Account Type<sup>*</sup></label>
                                                        <asp:DropDownList ID="DdlAccType1" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <label for="" class="form-label small">Account No.<sup>*</sup></label>
                                                        <asp:TextBox ID="TxtAccNo" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox><asp:HiddenField ID="hidAccNo" runat="server" />
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <label for="" class="form-label small">Beneficiary Name<sup>*</sup></label>
                                                        <asp:TextBox ID="TxtBeneHospital" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox><asp:HiddenField ID="hidBeneficiary" runat="server" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12">
                                                        <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields();" OnClick="BtnUpdate_Click" />
                                                        <input type="button" value="Cancel" id="BtnReset" class="btn btn-primary btn-sm" onclick="showHideContent('TabProviderAcc', false)" />
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="GridProviderAcc"></asp:AsyncPostBackTrigger>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container-fluid ms-auto">
                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                        <asp:GridView CssClass="gridView" ID="GridProviderAcc" runat="server" AllowPaging="true" PageSize="20" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                            CaptionAlign="Left" OnSelectedIndexChanged="GridProviderAcc_SelectedIndexChanged" OnPageIndexChanging="GridPageIndexChanging" DataKeyNames="HOSPCODE,BANKCODE,ACCTYPEID">
                            <Columns>
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="HOSPNAME" HeaderText="Provider" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="BANKNAME" HeaderText="Bank" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="IFSCCODE" HeaderText="IFSC Code" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ACCTYPE" HeaderText="Account Type" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ACCNO" HeaderText="Account Number" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="BENEFICIARY" HeaderText="Beneficiary Name" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="Updatedby" HeaderText="Updated By" />
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="updatedtime1" HeaderText="Updated Time" />
                                <asp:CommandField ControlStyle-CssClass="btn-link" ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
                            </Columns>
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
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
                <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                    <div class="container">
                        <div class="header">Updating...</div>
                        <div class="body">
                            <img src="../imagesNew/activity.gif" alt="" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
