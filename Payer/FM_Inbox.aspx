<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_Inbox.aspx.cs" Inherits="Payer_FM_Inbox"  EnableSessionState="ReadOnly" %>--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FM_Inbox.aspx.cs" Inherits="Payer_FM_Inbox" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Payer Management Platform </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
    <script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
    <script type="text/javascript">

        var iframeids = ["_ddajaxtabsiframe-countrydivcontainer"]

        var iframehide = "no"

        function resizeCaller() {
            var dyniframe = new Array()
            for (i = 0; i < iframeids.length; i++) {
                if (document.getElementById)
                    resizeIframe(iframeids[i])
                //reveal iframe for lower end browsers? (see var above):
                if ((document.all || document.getElementById) && iframehide == "no") {
                    var tempobj = document.all ? document.all[iframeids[i]] : document.getElementById(iframeids[i])
                    tempobj.style.display = "block"
                }
            }
        }

        function resizeIframe(frameid) {

            var currentfr = document.getElementById(frameid)
            var FFextraHeight = "1";
            if (currentfr && !window.opera) {
                currentfr.style.display = "block"

                if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
                {
                    currentfr.height = currentfr.contentDocument.body.offsetHeight + FFextraHeight;
                }
                else if (currentfr.Document && currentfr.Document.body.scrollHeight) {
                    currentfr.height = currentfr.Document.body.scrollHeight;
                }

            }
            else {
                var ffheight = document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
                ffheight = ffheight + 'px';
                document.getElementsByTagName("iframe").item(0).style.height = ffheight;
            }
        }

        function readjustIframe(loadevt) {
            var crossevt = (window.event) ? event : loadevt
            var iframeroot = (crossevt.currentTarget) ? crossevt.currentTarget : crossevt.srcElement
            if (iframeroot)
                resizeIframe(iframeroot.id);
        }

        function loadintoIframe(iframeid, url) {
            if (document.getElementById)
                document.getElementById(iframeid).src = url

        }

        if (window.addEventListener) {
            window.addEventListener("load", resizeCaller, false)
        }
        else if (window.attachEvent) {
            window.attachEvent("onload", resizeCaller)
        }
        else {
            window.onload = resizeCaller
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false">
        <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0" >
            <tr style="display:none;">
                <td align="right">Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent"></asp:Label>
                    &nbsp; &nbsp; <a href="../UserManagement/Logout.aspx">Log-Out</a></td>
            </tr>
            <tr style="background-color: #f8f8ff; font-size: 10px;display:none;">
                <td class="glowingtabs">
                    <ul id="ddtabs2">
                        <li><a href="FM_ClaimPayment.aspx" rel="#iframe" class="selected"><span>Cashless Claims</span></a></li>
                        <li><a href="ResettlementClaimsPayment.aspx" rel="#iframe" runat="server" visible="true" id="a_reclaims"><span>Resettlement Claims Payment</span></a></li>
                        <li><a href="FM_MultiplePayment.aspx" runat="server" rel="#iframe" id="a_multiple" visible="false"><span>Multiple Payment</span></a></li>
                        <li><a href="FM_AdvancePayment.aspx" runat="server" rel="#iframe" id="a_advance" visible="false"><span>Advance Payment</span></a></li>
                        <li><a href="FM_Refund.aspx" runat="server" rel="#iframe" id="a_refund" visible="false"><span>Refund</span></a></li>
                        <li><a href="FM_PaymentFailure.aspx" runat="server" rel="#iframe" id="a_failure"><span>Payment Failure</span></a></li>
                        <li><a class="selected" href="../OP_Payer/OP_FM_Inbox.aspx" target="OPe-Payment" id="a_opEpayment" runat="server"><span>DC e-Payment</span></a></li>
                        <li><a href="FM_OtherPayment.aspx" runat="server" rel="#iframe" id="a2"><span>Deductions Payments</span></a></li>
                        <li><a href="FM_DeductionPaymentFailure.aspx" runat="server" rel="#iframe" id="a3"><span>Deductions Payment Failure</span></a></li>
                        <li><a href="Bank_AC_Data.aspx" rel="#iframe" runat="server" id="a_bank"><span>Provider Bank Account</span></a></li>
                        <li><a href="Bank_AC_Data_Payer.aspx" rel="#iframe" runat="server" id="a_bankpayer"><span>Payer Bank Account</span></a></li>
                        <li><a href="PAN_TAN_ServiceTaxHospital.aspx" rel="#iframe" runat="server" id="a_panprovider"><span>Provider PAN</span></a></li>
                        <li><a href="PAN_TAN_ServiceTaxHospitalBulk.aspx" rel="#iframe" runat="server" id="a_panprovider_bulk" visible="false"><span>Provider PAN Bulk Insert</span></a></li>
                        <li><a href="PAN_TAN_ServiceTax_Payer.aspx" rel="#iframe" runat="server" id="a_panpayer"><span>Payer PAN</span></a></li>
                        <li><a href="../LabSync/TaxServiceTDS_Insurance.aspx" runat="server" rel="#iframe" id="a_tds"><span>TDS</span></a></li>
                        <%--<li><a href="EpaymentBank_Aff_code.aspx" runat="server" rel="#iframe" id="a1" ><span>EFT Template</span></a></li>--%>
                        <li><a href="FM_MIS.aspx" runat="server" id="a_mis" rel="#iframe"><span>MIS</span></a></li>
                        <li><a href="FM_MIS_Resettlement.aspx" runat="server" id="a_Resettlement" rel="#iframe"><span>Resettlement MIS</span></a></li>
                        <li><a href="epaymentbulkupdate.aspx" runat="server" rel="#iframe" id="a_epaybulk"><span>E-Payement Bulk Confirmation</span></a></li>

                        <li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe" id="a_profile" runat="server"><span>Profile</span></a></li>
                    </ul>
                </td>
            </tr>
            <tr>
                <td>
                    <div id="countrydivcontainer" style="width: 100%; border-bottom: 1px solid #7e9fff; height: auto; margin-top: 5px;">
                    </div>
                </td>
            </tr>

            <script type="text/javascript">
                var countries = new ddajaxtabs("ddtabs2", "countrydivcontainer")
                countries.setpersist(false)
                countries.setselectedClassTarget("link")
                countries.init()

            </script>
        </table>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
</asp:Content>
