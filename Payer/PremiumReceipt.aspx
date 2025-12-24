<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PremiumReceipt.aspx.cs" Inherits="Payer_PremiumReceipt" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>Payer Premium Receipt Management Platform </title>
</head>
<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server">
 <table style="width:790px; font-family:Sans-Serif; font-size:11px; line-height:20px">
 <tr><td align="center" colspan="7">
 <br /> 
 <img id="ImgPayer" src="" runat="server" alt="" />
 <br />
  
 <h3>
  Premium Receipt for Policy Issued by <asp:Label ID="LblPayer" runat="server" ></asp:Label>
 </h3>
 <p>
  &nbsp;</p>
 </td></tr>
 <tr><td colspan="7">This is to certify that the following payments have been made under Insurance policies held by <b><asp:Label ID="LblMember" runat="server" ></asp:Label>.<br />
 </b></td></tr>
 <tr style=" font-weight:bold; background-color:#f4f4ff">
 <td>Member</td>
 <td>Policy No.</td>
 <td>Policy Plan</td>
 <td>Term</td>
 <td>Prem. Paying Term</td>
 <td>Prem. Amt.</td>
 <td>Frequency</td>
 </tr>
 <tr><td><asp:Label ID="LblMember1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPolno" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPolType" runat="server" ></asp:Label></td>
 <td><asp:Label ID="Lblterm" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPayTerm" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPremAmt" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblFrequency" runat="server" ></asp:Label> </td>
 </tr>
 <tr><td colspan="7" style="height:50px"> </td></tr>
 <tr style=" font-weight:bold; background-color:#f4f4ff"><td>
 Premium Due Date</td>
 <td>
 Paid Prem. Amt.</td>
 <td>
 Payment Date</td>
 <td>
 Payment Method</td>
 <td>
 Cheque/EFT No.</td>
 <td>Cheque MICR Code</td>
 <td>Bank Name</td>
 </tr>
 <tr><td><asp:Label ID="LblDuedate" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPaidAmt" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPaiddate" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPayMethod" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblChqno" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblMicrno" runat="server" ></asp:Label></td>
 <td><asp:Label ID="Lblbank" runat="server" ></asp:Label></td>
 </tr>
 <tr><td colspan="7" style="height:60px"> Total amount paid towards premium of 
 Policy Plan <asp:Label ID="Lblpolicytype" runat="server" ></asp:Label> is 
 Rs. <asp:Label ID="LblPremAmt1" runat="server" ></asp:Label> 
 for the financial year <asp:Label ID="Lblfinanceyear" runat="server" ></asp:Label>.
 </td></tr>
 </table>
 </form>
</body>
</html>
