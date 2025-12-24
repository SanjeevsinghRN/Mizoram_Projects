<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AuthorizationLetter.aspx.cs" Inherits="PPN_TPA_UI_AuthorizationLetter" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>Remedinet Networks: Connecting Healthcare Ecosystem</title>
 <link rel="stylesheet" href="../../../Style.css" type="text/css" />
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
</script>

</head>

<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 
 <table style="width: 795px;" class="contentLetter">
 
 <tr>
 <td >
  <img alt="" src="" runat="server" id="hconlogo" /> 
 </td>
 <td class="contentbold" colspan="3">   
<asp:Label ID="LblPayerTPAname" runat="server" Font-Size="18px"></asp:Label> <br />
<asp:Label ID="LblTPAAddress" runat="server"></asp:Label> 
<br />

Tel. No.: <asp:Label ID="LblContactno" runat="server"></asp:Label> <br />
Fax No.: <asp:Label ID="LblFax" runat="server"></asp:Label> <br />
Email : <asp:Label ID="Lblemail" runat="server"></asp:Label> 
<br />

 </td>
 </tr>
 <tr>
 <td colspan="4" class="header" style="text-align:center">
 <asp:Label ID="LblAuthHeader" runat="server">Authorization Letter</asp:Label> 
 
 </td>
 </tr>
 <tr>
 <td colspan="4" >
 <table style="width:100%;">
 <tr>
 <td class="contentbold" style="width:13%;">
 Date</td>
 <td style="width:39%;">
 <asp:Label ID="LBLDate" runat="server"></asp:Label></td>
 <td class="contentbold" style="width:13%;">
 Fax No.</td>
 <td style="width:13%;">
 <asp:Label ID="LBLFaxNo" runat="server"></asp:Label></td>
 <td class="contentbold"  style="width:13%;">
 Reg No.</td>
 <td style="width:13%;">
 <asp:Label ID="LBLRegNo" runat="server"></asp:Label></td>
 </tr>
 </table>
 <br />
 </td>
 </tr>
 <tr>
 <td colspan="4" >
 <table width="100%">
 <tr>
 <td class="contentbold" style="width:13%;">
 To</td>
 <td rowspan="2" valign="top" style="width:39%;">
 <asp:Label ID="LBLTO" runat="server"></asp:Label></td>
 <td class="contentbold" style="width:25%;">
 Policy No./Card No.</td>
 <td style="width:25%;">
 <asp:Label ID="LBLPolicyNo" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td  >
 </td>
 <td class="contentbold" style="width:25%;">
 Payer/TPA ID Card No.</td>
 <td style="width:25%;">
 <asp:Label ID="LBLTPAID" runat="server"></asp:Label></td>
 </tr>
 </table>
 <br />
 </td>
 </tr>

 <tr>
 <td class="contentbold" style="width:25%;">
 Authorization No.</td>
 <td style="width:25%;">
 <asp:Label ID="LBLPreAuthNo" runat="server"></asp:Label></td>
 <td class="contentbold" style="width:25%;">
 Name of the
 Patient</td>
 <td style="width:25%;">
 <asp:Label ID="LBLName" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 </td>
 <td style="width:25%;">
 <asp:Label ID="LBLAuthCode" runat="server"></asp:Label></td>
 <td style="width:25%;"> 
 <span class="contentbold">Age:</span> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<asp:Label ID="LBLAge" runat="server"></asp:Label>
 </td>
 <td style="width:25%;">
 <span class="contentbold">Sex:</span> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
 <asp:Label ID="LBLSex" runat="server"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Date of Admission</td>
 <td style="width:25%;">
 <asp:Label ID="LBLAdmitDate" runat="server"></asp:Label></td>
 <td style="width:25%;">
 </td>
 <td style="width:25%;">
 </td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Provisional Diagnosis</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="LBLDiagnosis" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Authorization</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="Label14" runat="server"></asp:Label></td>
 </tr>

 <tr> 
 <td class="contentbold" style="width:25%;" >
 <asp:Label ID="lblCmtAprAmt" runat="server" Text="Committee Approved Amount"  ></asp:Label>
 </td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="lblCmmtApprAmnt" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Authorised Limit</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="LBLAppAmount" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Authorised Limit (In Words)</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="LBLAppAmountWords" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Previous Authorised Limit</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="Label17" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%;">
 Remarks</td>
 <td colspan="3" style="width:25%;">
 <asp:Label ID="LBLRemarks" runat="server"></asp:Label></td>
 </tr>

 <tr>
 <td  colspan="4">
 
 
 <span class="header">Instruction to Hospitals:</span><br />

 <ol >
 <li  style="color:Black">
This Authorization letter is issued that the information given in the pre-authorization
 is correct. Any information hidden/wrongly given regarding pre-existing disease
 will make this authorization null and void.
 </li>
 <li  style="color:Black">This Authorization is binding on the insurance policy terms, limitations and
 conditions. 
 </li>
  <li  style="color:Black">Disclaimer : The cashless access given to network hospital is merely a facility
 extended by Payer. Payer does not guarantee the&nbsp; availability, quality and out
 come of treatment.
 <br />
 * Denial is in no way to be construed as denial of treatment, only cashless access
 is denied.</li>
 
 <%-- <li style="color:Black"> Charges for the following non medical services should be collected from the patient
 before discharge: &nbsp;
 &nbsp; &nbsp; &nbsp;&nbsp;<br />
 &nbsp; &nbsp; &nbsp; 1) Telephone/Fax charges. 2) Food for the relatives/attendents.
 3) Ambulance charges. 4) Registration charges.&nbsp;<br />
 &nbsp; &nbsp; &nbsp; 5) Toiletteris. 6) Water and electricity charges. 7) Linen
 charges. 8) Irrelevant investigations and treatment not<br />
 &nbsp; &nbsp; &nbsp; pertaining to the ailment for which the patient has been admitted. 9) Crutches,
 supports, external unplants and<br />
 &nbsp; &nbsp; &nbsp; spectacles charges. 10) Barber charges.
 </li>
 --%>

  <li  style="color:Black"> If amount exceeds authorization amount Payer approvals has been obtained for enhancement.
 Payer will be pleased to confirm on Insurance policy limits and conditions.
 </li>
 </ol>
 </td>
 </tr>
 <tr>
 <td align="center" class="contentField" colspan="4">
 This is a Computer Generated Statement So No Signature is Required.<br />
 <br />
 
 Note : Please quote our Authorization Number in all the correspondence and bills.
 </td>
 </tr>
 
 </table>

 </form>
</body>
</html>
