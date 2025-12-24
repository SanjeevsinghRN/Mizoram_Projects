<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MUHCS_Payment_Pdf.aspx.cs" Inherits="Payer_MUHCSCard" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Payment Details</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <%--<style>
        body {
            font-family: Arial, sans-serif;
            font-size: 14px;
            color: #333;
        }

        .header-card {
            max-width: 800px;
            margin: 40px auto 20px auto;
            padding: 20px 30px;
            background-color: #fff;
            border-radius: 0px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            border: 1px solid #eee;
        }

        .header-content {
            display: flex;
            align-items: center;
        }

        .logo-img {
            width: 60px;
            height: auto;
            margin-right: 20px;
        }

        .muhcs-title {
            font-family: Arial, Helvetica, sans-serif;
            color: #0073B7;
            font-size: 20px;
            font-weight: normal;
        }

            .muhcs-title span {
                font-weight: bold;
            }

        .success-card {
            max-width: 600px;
            margin: 0 auto 40px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 10px;
            border: 1px solid #eee;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
            text-align: center;
        }

        .check-icon {
            width: 60px;
            height: 60px;
            border: 2px solid green;
            border-radius: 50%;
            color: green;
            font-size: 32px;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 15px auto;
        }

        .success-title {
            color: green;
            font-weight: bold;
            font-size: 20px;
            margin-bottom: 10px;
            margin-left: 43%;
        }

        .success-message {
            color: #333;
            font-size: 16px;
            margin-left: 38%;
        }



        h2 {
            text-align: center;
            margin-bottom: 30px;
        }

        table {
            width: 100%;
            line-height: inherit;
            text-align: left;
            border-collapse: collapse;
        }

            table td {
                padding: 5px;
                vertical-align: top;
            }

        .info-table tr td:nth-child(1) {
            font-weight: bold;
            width: 40%;
        }

        .total {
            font-size: 16px;
            font-weight: bold;
        }

        .footer {
            margin-top: 30px;
            font-size: 12px;
            text-align: center;
            color: #777;
        }
    </style>--%>

    <style>
        body {
            font-family: Arial, sans-serif;
            font-size: 12px;
            color: #333;
        }

        .receipt-box {
            padding: 0px;
        }

        .header-card {
            max-width: 800px;
            margin: 20px auto;
            padding: 10px 15px;
            background-color: #fff;
            border: 1px solid #eee;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .header-content {
            display: flex;
            align-items: center;
        }

        .muhcs-title {
            color: #0073B7;
            font-size: 20px;
            font-weight: bold;
            margin-top: 2px;
        }

         .muhcs-title span {
                font-weight: bold;
            }

        .success-card {
            /* max-width: 600px;
            margin: 40px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 10px;
            border: 1px solid #eee;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);*/
            text-align: center;
        }

        .success-title {
            color: green;
            font-weight: bold;
            font-size: 20px;
            margin-bottom: 10px;
        }

        .success-message {
            color: #333;
            font-size: 16px;
        }

        .card-body {
            max-width: 800px;
            margin: 20px auto;
            padding: 20px 30px;
            background-color: #fff;
            border: 1px solid #eee;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .divider {
            border: none;
            border-top: 1px solid #ccc;
            margin: 10px 1px 20px 1px;
        }

        .form-label {
            margin-bottom: 2px;
            font-size: 12px !important;
        }

        .form-value {
            font-size: 11px !important;
            color: #333;
            margin-left: 5px;
            font-weight: bold;
        }

        .gridView {
            font-size: 11px;
            width: 100%;
            border-collapse: collapse;
        }

            .gridView th,
            .gridView td {
                padding: 4px;
                font-size: 11px !important;
                text-align: left;
            }

            .gridView th {
                color: #000000 !important;
                font-weight: bold;
            }

        .footer-card {
            margin-top: 30px;
            font-size: 12px;
            text-align: center;
            color: #777;
        }
    </style>

</head>
<body class="bg-white p-2">

    <%-- <form id="form1" runat="server" style="width: 500px">
        <div class="receipt-box">
            <h3>Mizoram Universal Healthcare Scheme (MUHCS)</h3>
            <h5>Payment Receipt</h5>
            <table class="info-table">
                <tr>
                    <td>Receipt No:</td>
                    <td>
                        <asp:Label ID="Lbl_InvoiceNo" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Date:</td>
                    <td>
                        <asp:Label ID="Lbl_InvoiceDate" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Payment Reference No:</td>
                    <td>
                        <asp:Label ID="Lbl_PaymentRefNo" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Policy:</td>
                    <td>
                        <asp:Label ID="Lbl_PolicyName" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Plan / Category:</td>
                    <td>
                        <asp:Label ID="Lbl_PolicyPlan" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Premium Year:</td>
                    <td>
                        <asp:Label ID="Lbl_PremiumYear" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Amount Paid:</td>
                    <td>
                        <asp:Label ID="Lbl_PaymentAmount" runat="server"></asp:Label></td>
                </tr>
                <%--<tr>
                    <td>Payment Mode:</td>
                    <td>
                        <asp:Label ID="Lbl_PaymentMode" runat="server"></asp:Label></td>
                </tr>--%>
    <%-- </table>
            <br />
            <table>
                <tr>
                    <td class="total">Total:</td>
                    <td class="total">
                        <asp:Label ID="Lbl_TotalAmount" runat="server"></asp:Label></td>
                </tr>
            </table>
            <div class="footer-doc">
                This is a computer-generated receipt and does not require a physical signature.<br />
                For any queries, contact MUHCS admin.
            </div>
        </div>
    </form>--%>

    <form id="form1" runat="server" style="width: 500px; margin: auto;">
        <div class="receipt-box">

            <div class="d-flex mb-1 gap-2 header-card">
                <div class="header-content">
                    <div class="flex-grow-1 small-text pe-2">
                        <div class="info-row d-flex justify-content-between align-items-center muhcs-title">
                            <table>
                                <tr>
                                    <td>
                                        <img alt="Mizoram Logo" src="" runat="server" id="hconlogo" class="logo-img" style="height: 60px;" />
                                    </td>
                                    <td>
                                        <div class="muhcs-title">
                                            Mizoram Universal<br />
                                            HealthCare Scheme <span>(MUHCS)</span>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
            <div class="success-card">
                <img alt="checkicon" src="" runat="server" id="img_check_icon" class="logo-img" style="height: 60px;" />
                <h3 class="success-title">Payment Successful</h3>
                <p class="success-message">Your payment was processed successfully.</p>
            </div>
            <div class="card-body">

                <table class="table" style="table-layout: fixed; width: 100%;">
                    <tr>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="reference_no" class="form-label small">Reference No.</label><br />
                            <asp:Label ID="lbl_ref_no" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="paid_amt" class="form-label">Paid Amount</label><br />
                            <asp:Label ID="lbl_paid_amt" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="payemnt_mode" class="form-label">Payment Mode</label><br />
                            <asp:Label ID="lbl_payment_mode" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="payment_status" class="form-label small">Payment Status</label><br />
                            <asp:Label ID="lbl_payment_status" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="payment_id" class="form-label small">Payment ID</label><br />
                            <asp:Label ID="lbl_paymentid" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="transaction_id" class="form-label small">Bank Transaction ID</label><br />
                            <asp:Label ID="lbl_trans_id" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="upi_id" class="form-label small">UPI Transaction ID</label><br />
                            <asp:Label ID="lbl_upi_trans_id" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="trans_desc" class="form-label small">Transaction Description</label><br />
                            <asp:Label ID="lbl_trans_desc" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                        <td style="width: 33.33%; padding: 10px;">
                            <label for="trans_date" class="form-label small">Transaction Date</label><br />
                            <asp:Label ID="lbl_trans_date" runat="server" CssClass="form-value"></asp:Label>
                        </td>
                    </tr>
                </table>

                <hr class="divider" />
                <div class="form-label">
                    <a style="margin-left: 10px; font-weight: bold;">Beneficiary Information</a>
                </div>
                <div class="row" style="margin-top: 10px;">
                    <div class="col-sm-4">
                        <label for="mobile_no" class="form-label small">Mobile Number</label><br />
                        <asp:Label ID="lbl_mobile_no" runat="server" CssClass="form-value"></asp:Label>
                    </div>
                </div>
                <div class="row" style="margin-top: 10px;">
                    <div class="col-sm-4">
                        <label for="district" class="form-label small">District</label><br />
                         <asp:DropDownList ID="DdlDistrict" runat="server"  CssClass="form-select small" Visible="false">
 </asp:DropDownList>
                        <asp:Label ID="lbl_district" runat="server" CssClass="form-value"></asp:Label>
                    </div>
                </div>

                <br />
                <br />
                <div class="form-label">
                    <a style="margin-left: 10px; font-weight: bold;">List of Registered Beneficiaries</a>
                </div>
                <div class="row">
                    <asp:GridView ID="GV_MemberDetails" runat="server" AutoGenerateColumns="False" CssClass="gridView" ShowHeader="true" OnRowDataBound="GV_MemberDetails_RowDataBound">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    SL.No.
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>
                            <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                            <asp:BoundField DataField="GENDER" HeaderText="Gender"></asp:BoundField>
                            <asp:BoundField DataField="DOB" HeaderText="Date of Birth"></asp:BoundField>
                            <asp:TemplateField HeaderText="Aadhaar Number">
    <ItemTemplate>
        <asp:Label ID="lblAadhaar" runat="server" Text='<%# Eval("AADHAAR_NO") %>'></asp:Label>
    </ItemTemplate>
</asp:TemplateField>
                            <%--<asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>--%>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="form-label" style="margin-top: 10px; margin-left: 10px;">
                    <p>
                        <span style="color: #3f2be2;">Note:</span> To generate the MUHCS card please visit the BIS portal. 
                        <a id="anh_click" runat="server" href="null" target="_blank" style="color: #0073b7;">Click here</a>
                    </p>
                </div>

            </div>
            <div class="footer-card">
                © 2025 Mizoram State Health Care Society. All rights reserved.
            </div>
        </div>
    </form>

</body>
</html>
