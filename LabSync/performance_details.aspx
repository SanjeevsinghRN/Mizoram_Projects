<%@ Page Language="C#" AutoEventWireup="true" CodeFile="performance_details.aspx.cs" Inherits="LabSync_performance_details" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

        .content
{	font-family:tahoma;
	font-size: 11px;
	line-height:15px;
}
.gridheaders
{	font-weight: bold;
	font-family: Tahoma;
	font-size: 11px ;
	color:Black ;	 
/*	background-image: url('images/mainnavbg.png'); */
background-color: #e3dbea;
}
    .gridheader1
{	font-weight: bold;
	font-family: Tahoma;
	font-size: 11px;
	color:Black;	 
	background-image: url('../images/mainnavbg.png');
	line-height:20px;
}
        .auto-style1 {
            width: 800px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
 
    
        <table cellpadding="0" cellspacing="0" class="auto-style1" align="center">
            <tr>
                <td >
                     &nbsp;</td>
            </tr>
            <tr>
                <td  style="text-align: center; font-family:Arial; font-size:17px; font-weight:bold; height:30px;">
                     Chief Minister&#39;s Comprehensive Health Insurance Scheme 
                </td>
            </tr>
            <tr>
                <td style="text-align: center; font-family:Arial; font-size:17px; font-weight:bold; height:30px;"> Patient District Wise Approved Status Report From 11-01-2012 Till  
                    <asp:Label ID="lbldate" runat="server" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td  > &nbsp;</td>
            </tr>
            <tr>
                <td  > 
 
    
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="800px" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
CaptionAlign="Left" >
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr.#
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
 
 
<asp:BoundField HeaderText="Patient District" DataField="PayerZone"   />
<asp:BoundField HeaderText="Preauth Approved Count" DataField="Preauthcount" />
<asp:BoundField HeaderText="Preauth Approved Amount" DataField="PreauthAmt" /> 

</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
 
    
                </td>
            </tr>
        </table>
 
    
    </div>
    </form>
</body>
</html>
