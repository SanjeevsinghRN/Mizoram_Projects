<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndApproverSlipPrint.aspx.cs" Inherits="HighEnd_HighEndApproverSlipPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>MSHCS : HighEnd</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server" autocomplete="off">

        <table class="content" width="795px">
            <tr>
                <td colspan="2">
                    <img alt="" src="" runat="server" id="payerlogo" />
                </td>
                <td colspan="2">
                    <asp:Label CssClass="form-label small" ID="Label1" runat="server" Font-Size="16px" Text="Date:"></asp:Label>
                    <asp:Label CssClass="form-label small" ID="lblMeetingDate" runat="server" Font-Size="16px" Text=""></asp:Label><br />
                </td>
            </tr>

            <tr>
                <td colspan="4" class="card-header">
                    <asp:Label CssClass="form-label small" ID="LblMsg" runat="server"></asp:Label></td>
            </tr>

            <tr>
                <td colspan="4" class="form-header">Chief Minister Comprehensive Health Insurance Scheme</td>
            </tr>
            <tr>
                <td colspan="4" class="card-header"><a>COMMITTEE – CMCHIS APPROVAL SLIP</a></td>
            </tr>


            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">PATIENT NAME: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblPatientName" runat="server"></asp:Label></td>
                <td class="form-label small" style="width: 25%">SENIORTY NO IN HOSPITAL REGISTER: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblHospNo" runat="server"></asp:Label></td>
            </tr>


            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">DONER NAME: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblDonorName" runat="server"></asp:Label></td>
                <td class="form-label small" style="width: 25%">AGE / SEX:</td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblAge" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">HOSPITAL NAME: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblHospName" runat="server"></asp:Label></td>
                <td class="form-label small" style="width: 25%">DEPARTMENT: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblDepartment" runat="server" tex="HEART AND / OR LUNG TRANSPLANT"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">DISTRICT: </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblDistrict" runat="server"></asp:Label></td>
                <td class="form-label small" style="width: 25%">CARD NO (NEW/OLD/VAO+RATION CARD XEROX): </td>
                <td style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblCardNo" runat="server" tex="HEART AND / OR LUNG TRANSPLANT"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">CM CELL PETITION  NO(IF APPLIED THROUGH CM CELL): </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtCmCellPettionNo" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">PRESENTING COMPLAINT: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtPresentingComplaint" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">SIGNIFICANT PAST ILLNESS: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtSignficantPastIllness" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">POSITIVE CLINICAL FINDINGS: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtPositiveClinicalFindings" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">PROVISIONAL DIAGNOSIS: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtProvisionalDiagnosis" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">INVESTIGATION IN SUPPORT OF DIAGNOSIS: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtInvestigationDiagnosis" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">DECLARTION BY TREATING CONSULTANT: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtDeclartionBy" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">BENEFICIARY FINANCIAL ASSESSMENT REPORT: </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="txtBenificiaryFinancialReport" runat="server"></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%">DME APPROVAL (APPROVED/PENDING/DENIED): </td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblStatus" runat="server" Text=""></asp:Label></td>
            </tr>

            <tr class="contentBack">
                <td class="form-label small" style="width: 25%"></td>
                <td colspan="3" style="width: 25%">
                    <asp:Label CssClass="form-label small" ID="lblPackage" runat="server" Text=""></asp:Label></td>
            </tr>

            <tr align="center">
                <td colspan="4">
                    <br />
                    <br />
                    <br />
                    <br />
                    <h6>CONSULTANT-1&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    CONSULTANT-2&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    CONSULTANT-3&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    UIIC PM&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;/&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    MO&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </h6>
                    <br />
                    <br />
                </td>
            </tr>

        </table>


    </form>
</body>
</html>
