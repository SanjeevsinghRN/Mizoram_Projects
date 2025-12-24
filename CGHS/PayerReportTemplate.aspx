<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerReportTemplate.aspx.cs" Inherits="CGHS_PayerReportTemplate" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PayerReportTemplate.aspx.cs" Inherits="CGHS_PayerReportTemplate" Title="Case WithHeld" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Payer Report Templates</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <script language="javascript" type="text/javascript">
        function ValidateFields() {
            var regexpr = /(.PDF|.pdf|.DOC|.doc|.xls|.XLS|.XLSX|.xlsx)$/;
            var flag = true;
            var isFile = false;
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>");
            for (i = 0; i < 4; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    isFile = true;
                    if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                        flag = false;
                        break;
                    }
                }
            }
            if (!isFile) {
                alert("Please Select at least One File !!");
                return false;
            }
            if (!flag) {
                alert("Only pdf,doc and excel File Format is Allowed !!");
                return false;
            }
            document.getElementById('<%=BtnSave.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnSave.ClientID%>').style.visibility='visible';", 10000);
            onUpdated();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false">
        <div class="form-header" id="myHeader">
            <h6>Payer Report Templates</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body" id="Tab_PayerReport" runat="server">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Satisfaction Letter</label>
                                    <asp:FileUpload ID="File1" runat="server" CssClass="form-control small" />
                                    <asp:LinkButton ID="LBPatSatLetter" runat="server" CssClass="btn-link small" OnClick="LBDownload_Click"></asp:LinkButton>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Discharge Summary</label>
                                    <asp:FileUpload ID="File2" runat="server" CssClass="form-control small" />
                                    <asp:LinkButton ID="LBDisSummary" runat="server" CssClass="btn-link small" OnClick="LBDownload_Click"></asp:LinkButton>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Panel Doctor Field Visit Report</label>
                                    <asp:FileUpload ID="File3" runat="server" CssClass="form-control small" />
                                    <asp:LinkButton ID="LBFieldReport" runat="server" CssClass="btn-link small" OnClick="LBDownload_Click"></asp:LinkButton>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Death Details</label>
                                    <asp:FileUpload ID="File4" runat="server" CssClass="form-control small" />
                                    <asp:LinkButton ID="LBDeathDetails" runat="server" CssClass="btn-link small" OnClick="LBDownload_Click"></asp:LinkButton>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnSave" runat="server" Text="Upload" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <br />
                                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                                    <asp:GridView ID="GridTemplate" runat="server" AutoGenerateColumns="False" CssClass="gridView"
                                        DataKeyNames="PAT_SAT_LETTER,DIS_SUMMARY,FIELD_REPORT,DEATH_DETAILS" OnRowDataBound="GridTemplate_OnRowDataBound"
                                        Width="100%" OnRowCommand="GridTemplate_OnRowCommand">
                                        <AlternatingRowStyle BackColor="GhostWhite" />
                                        <Columns>
                                            <asp:BoundField DataField="ENTITYNAME" HeaderText="Payer"></asp:BoundField>
                                            <asp:ButtonField CommandName="PatSatLetter" ButtonType="Link" HeaderText="Patient Satisfaction Letter" Text="Patient Satisfaction Letter" />
                                            <asp:ButtonField CommandName="DisSummary" ButtonType="Link" HeaderText="Discharge Summary" Text="Discharge Summary" />
                                            <asp:ButtonField CommandName="Fieldreport" ButtonType="Link" HeaderText="Panel Doctor Field Visit Report" Text="Panel Doctor Field Visit Report" />
                                            <asp:ButtonField CommandName="DeathDetails" ButtonType="Link" HeaderText="Patient Death Details" Text="Patient Death Details" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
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
