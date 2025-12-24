<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DataCollectionPrint.aspx.cs" Inherits="Payer_DataCollectionPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Additional Data Collection Drive </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" id="hConStyle"/>
<%--<style type="text/css" media="print">
        @page 
        {
            size: auto;   /* auto is the current printer page size */
            margin: 0mm;  /* this affects the margin in the printer settings */
        }
 
        body 
        {
            background-color:#FFFFFF; 
            border: solid 1px black ;
            margin: 0px;  /* the margin on the content before printing */
       }
    </style>--%>
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server"> 

<table class="content"  width="795px">   

    <tr align="center" style="font-size:15px;font-weight:bold">
        <td colspan="4"><asp:Label ID="Label1" runat="server" Text="Additional Data Collection Drive"></asp:Label></td>
    </tr>

     <tr>
        <td colspan="4"><asp:Label ID="Lblmsg" runat="server"></asp:Label></td>
    </tr>

<tr>
    <td colspan="4">
         <table border="1" cellpadding="0" cellspacing="0" width="100%">  
            <tr>
                <th style="width:15%">State:<br /><asp:Label ID="lblState" runat="server"></asp:Label></th>
                <th style="width:15%">District:<br /><asp:Label ID="lblDistrict" runat="server"></asp:Label></th>
                <th style="width:15%">Block:<br /><asp:Label ID="lblBlock" runat="server"></asp:Label></th>
                <th style="width:15%">Gram Panchayat:<br /><asp:Label ID="lblGramPanchayat" runat="server"></asp:Label></th>
                <th style="width:15%">Village:<br /><asp:Label ID="lblVillage" runat="server"></asp:Label></th>
                <th style="width:20%">Activation toll free :<br />1800-212-4684<br />Helpline number: 1097</th>
            </tr>
             <tr>
                 <th>Family status:</th>
                 <td colspan="5">1-Family found, 2-Family migrated, 3-Family could not be contacted, 4-Family does not exist</td>
             </tr>
             <tr>
                 <th>குடும்ப நிலை</th>
                 <td colspan="5">1.கண்டுபிடிக்கப்பட்ட குடும்பம் 2.இடம் பெயர்ந்த குடும்பம் 3.தொடர்பு கொள்ள முடியாத குடும்பம் 4.கிராமத்தில் குடும்பம் இல்லை</td>
             </tr>
        </table>
    </td>
</tr>

<tr>
    <td colspan="4">
         <table border="1" cellpadding="0" cellspacing="0" width="100%">  
             <tr>
                 <th colspan="2" style="width:20%"></th>
                 <th style="width:15%">Head of HH / Father Name <br />குடும்பத் தலைவர் / தந்தையின் பெயர்</th>
                 <th>Family Members <br />குடும்ப உறுப்பினர்கள்</th>
             </tr>
         </table>
    </td>
</tr>

<tr>
    <td colspan="4">
    <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound">  
            <ItemTemplate>  
                <div style="padding-bottom:3px">  
                    <table border="1" cellpadding="0" cellspacing="0" width="100%">  
                        <tr>  
                            <th style="width:15%">SHH No. <br />எஸ் எச் எச் எண்.</th>
                            <td align="center" style="width:5%"><%# Container.ItemIndex + 1 %></td> 
                            <td style="width:15%;font-family:LT-ET-Ramya;">&nbsp;<%#Eval("MEMBERNAME")%></td> 
                            <td colspan="13" style="width:65%;font-family:LT-ET-Ramya;">&nbsp;<%#Eval("DependentName")%></td> 
                        </tr>                        
                        
                        <tr>  
                            <th>Family Status <br />குடும்ப நிலை</th>
                            <td></td> 
                            <td style="font-family:LT-ET-Ramya;">&nbsp;<%#Eval("APPLICANTNAME_V")%></td>
                            <td colspan="13" style="font-family:LT-ET-Ramya;">&nbsp;<%#Eval("DependentName_T")%></td> 
                        </tr>  

                        <tr>
                            <th  colspan="2">Mobile : <br />அலைபேசி எண்.</th>
                            <td>&nbsp;<%#Eval("MEMB_MOB")%></td> 
                            <td colspan="13"><b>&nbsp;Ration Card / குடும்ப அட்டை : </b><%#Eval("IDCARD_NO_Clean")%></td> 
                        </tr>  

                        <tr>  
                            <th  colspan="2">Alternate Mobile :<br />அலைபேசி எண்.</th>
                            <td>&nbsp;</td> 
                            <td style="width:25%"><b>&nbsp;Aadhaar No / ஆதார் எண்: </b> <%#Eval("AadhaarSeeding")%> </td> 
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>
                            <td><b>&nbsp;  </td>

                             
                        </tr> 
                        <tr>
                            <th colspan="4" style="font-size:10px;"" >&nbsp;I Agree to share my Aadhaar number for CMCHIS Scheme/Ayushman Bharat Scheme 
				<br /> முதலமைச்சரின் விரிவான மருத்துவ காப்பீட்டுத் திட்டம்/ஆயுஷ்மான் பாரத் திட்டத்தில் எனது ஆதார் எண்ணை இணைக்க சம்மதிக்கிறேன்</th>
                            <td colspan="12">&nbsp; </td>
                        </tr>
                        <tr>
                            <th colspan="2">Name of New Members</th>
                            <td colspan="14"> &nbsp;</td>
                        </tr>
                        
                    </table>  
                </div>  
            </ItemTemplate>  
        </asp:Repeater>  
    </td>
</tr>

</table>       

</form>
</body>
</html>
