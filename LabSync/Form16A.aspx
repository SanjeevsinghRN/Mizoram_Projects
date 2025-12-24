<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Form16A.aspx.cs" Inherits="LabSync_Form16A" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>TDS Form 16A </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server">
 <div style="width:800px" class="contents">
 <div class="contentbold" style="text-align:center" > FORM NO. 16A 
 <br />
 [See rule 31(1)(b)] <br />
 Certificate of deduction of tax at source under section 203 of the Income-tax Act, 1961 												

 </div>
 <div class="content">
 For interest on securities; dividends; interest other than “interest on securities”; winnings from lottery or crossword puzzle ; winnings from horse race; payments to contractors and sub-contractors; insurance commission; payments to non-resident sportsmen/sports associations; payments in respect of deposits under National Savings Scheme; payments on account of repurchase of units by Mutual Fund or Unit Trust of India; commission, remuneration or prize on sale of lottery tickets; commission or brokerage; rent; fees for professional or technical services; royalty and any sum under section 28(va); income in respect of units; payment of compensation on acquisition of certain immovable property; other sums under section 195; income in respect of units of non-residents referred to in section 196A; income from units referred to in section 196B; income from foreign currency bonds or shares of an Indian company referred to in section 196C; income of Foreign Institutional Investors from securities referred to in section 196D.										

 </div>
 <table style="width:100%; text-align:center">
 <tr class="contentbold">
 <td style="width:31%">Name and Address of the Person Deducting Tax		
</td>
 <td style="width:38%">Acknowledgement Nos. of all Quarterly Statements of TDS under sub-section (3) of section 200 as provided by TIN or NSDL web-site Facilitation Centre 			
</td>
 <td style="width:31%">Name and address of the person to whom payment made or in whose account it is credited			
</td>
 </tr>
 <tr>
 <td>
  <asp:Label ID="LblNameAddressPayer" runat="server"></asp:Label></td>
 <td>
 <table style="width:100%;">
 <tr> 
 <td>Quarter	
 </td>
 <td>Acknowledgement No.	

 </td>
 </tr>
 <tr> 
 <td>1
 </td>
 <td><asp:Label ID="LblAck1" runat="server"></asp:Label>
 </td>
 </tr>
 <tr> 
 <td>2
 </td>
 <td><asp:Label ID="LblAck2" runat="server"></asp:Label>
 </td>
 </tr>
 <tr> 
 <td>3
 </td>
 <td><asp:Label ID="LblAck3" runat="server"></asp:Label>
 </td>
 </tr>
 <tr> 
 <td>4
 </td>
 <td><asp:Label ID="LblAck4" runat="server"></asp:Label>
 </td>
 </tr>
 </table> 
 </td>
 <td><asp:Label ID="LblNameAddressPayee" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td colspan="3"> 
 </td>
 </tr>
 <tr class="contentbold">
 <td>TAX DECDUCTION A/C NO. OF THE DEDUCTOR			
</td>
  <td>NATURE OF PAYMENT		
</td>
   <td>PAN NO. OF THE PAYEE		
</td>
 </tr>
 <tr>
 <td> <asp:Label ID="LblTANDeductor" runat="server"></asp:Label></td>
  <td> <asp:Label ID="LblNaturePayment" runat="server"></asp:Label></td>
   <td> <asp:Label ID="LblPANPayee" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentbold">
   <td>PAN NO. OF THE DEDUCTOR			
</td>
 <td></td>
 <td>FOR THE PERIOD		

 </td>
 </tr>
 <tr>
 <td><asp:Label ID="LblPANDeductor" runat="server"></asp:Label></td>
 <td></td>
 <td><asp:Label ID="LblTimePeriod" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentbold">
 <td colspan="3"> 
 <br /> 
 
 DETAILS OF PAYMENT, TAX DEDUCTION AND DEPOSIT OF TAX INTO CENTRAL GOVERNMENT ACCOUNT										
<br />
(The Deductor is to provide transaction-wise details of tax deducted and deposited)										

 </td>
 </tr>
 <tr>
 <td  colspan="3">
 <asp:GridView CssClass="content" ID="GridProviderAcc" runat="server" Width="100%"
  AutoGenerateColumns="False" HorizontalAlign="Center">
  <Columns>  
  <asp:BoundField DataField="HOSPNAME" HeaderText="S.No."/>
  <asp:BoundField DataField="BANKNAME" HeaderText="Amount paid / credited"/>
  <asp:BoundField DataField="IFSCCODE" HeaderText="Date of Payment / Credited"/>
  <asp:BoundField DataField="ACCTYPE" HeaderText="TDS   Amt." />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Surcharge Amt."/>
  <asp:BoundField DataField="BANKNAME" HeaderText="Education Cess Amt."/>
  <asp:BoundField DataField="IFSCCODE" HeaderText="Total Tax Deposited"/>
  <asp:BoundField DataField="ACCTYPE" HeaderText="Cheque / DD No. (if any)" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="BSR Code of Bank Branch"/>
  <asp:BoundField DataField="BANKNAME" HeaderText="Date on which Tax deposited (dd/mm/yy)"/>
  <asp:BoundField DataField="IFSCCODE" HeaderText="Transfer Voucher / Challan Identification No."/>
  </Columns>
  <HeaderStyle CssClass="contentbold"   />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td colspan="3" align="left">
  <br />
  This is to certify that a sum of Rs   <asp:Label ID="LblTotalAmt" runat="server"></asp:Label>   
  ( Rupees <asp:Label ID="LblTotalAmtWords" runat="server"></asp:Label>( in words))  
  <br />
  has been Deducted at Source and Paid to the Credit of the Central Government. I further certify that the information given  
 above is true and correct based on the books of account, documents and other available records.

  </td>
 </tr>
 <tr style="height:160px; font-style:italic; vertical-align:bottom; text-align:left">
 <td>
 Place: <asp:Label ID="LblPlace" runat="server"></asp:Label>
 <br />
 Date: <asp:Label ID="LblDate" runat="server"></asp:Label>
 <br />
 <br />
 </td>
 <td> </td>
 <td>Signature of the person responsible for deduction of Tax.
<br />
Full Name:&nbsp; &nbsp;<asp:Label ID="Label1" runat="server"></asp:Label> <br />
Designation: <asp:Label ID="Label2" runat="server"></asp:Label>
 </td>
 </tr>
 </table>
 </div>
 </form>
</body>
</html>
