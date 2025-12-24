<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="TaxMaster.aspx.cs" Inherits="LabSync_TaxMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Tax Rate Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
 <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=50;
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>

<script language="javascript" type="text/javascript">
function HideTaxInput()
{
document.getElementById('<%=TblTax.ClientID%>').style.display='none'; 
}

function HideTDSInput()
{
document.getElementById('<%=TblTDS.ClientID%>').style.display='none'; 
}

function HideCardInput()
{
document.getElementById('<%=TblCard.ClientID%>').style.display='none'; 
}

    function TaxSaveValidation() {
        var IsValid = true;
        var rate1 = document.getElementById('<%=TxtTax1.ClientID%>');
        if (IsValid && rate1.value.length < 1) {
            alert('Please Enter Rate 1 (%)');
            rate1.focus();
            return false;
        }
        if (IsValid && parseFloat(rate1.value) > 100) {
            alert('Rate 1 Should Not Be Greater Than 100 (%)');
            rate1.focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtTax1.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTax1.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTax1.ClientID%>"), "Please Enter Rate 1 in Numbers");
            }
        }
        if (IsValid && document.getElementById('<%=TxtTax2.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTax2.ClientID%>').value) > 100) {
                alert('Rate 2 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTax2.ClientID%>').focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtTax2.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTax2.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTax2.ClientID%>"), "Please Enter Rate 2 in Numbers");
            }
        }

        if (IsValid && document.getElementById('<%=TxtTax3.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTax3.ClientID%>').value) > 100) {
                alert('Rate 3 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTax3.ClientID%>').focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtTax3.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTax3.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTax3.ClientID%>"), "Please Enter Rate 3 in Numbers");
            }
        }

        if (IsValid && document.getElementById('<%=TxtTax4.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTax4.ClientID%>').value) > 100) {
                alert('Rate 4 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTax4.ClientID%>').focus();
                return false;
            }
        }

         if (IsValid && document.getElementById('<%=TxtTax4.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTax4.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTax4.ClientID%>"), "Please Enter Rate 4 in Numbers");
            }
         }
        if (!IsValid) {
            return false;
        }
    }

    function TDSSaveValidation() {
        var IsValid = true;
        var rate1 = document.getElementById('<%=TxtTDS1.ClientID%>');
        if (IsValid && rate1.value.length < 1) {
            alert('Please Enter Rate 1 (%)');
            rate1.focus();
            return false;
        }
        if (IsValid && parseFloat(rate1.value) > 100) {
            alert('Rate 1 Should Not Be Greater Than 100 (%)');
            rate1.focus();
            return false;
        }
         if (IsValid && document.getElementById('<%=TxtTDS1.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTDS1.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTDS1.ClientID%>"), "Please Enter Rate 1 in Numbers");
            }
        }

        if (IsValid && document.getElementById('<%=TxtTDS2.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTDS2.ClientID%>').value) > 100) {
                alert('Rate 2 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTDS2.ClientID%>').focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtTDS2.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTDS2.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTDS2.ClientID%>"), "Please Enter Rate 2 in Numbers");
            }
        }

        if (IsValid && document.getElementById('<%=TxtTDS3.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTDS3.ClientID%>').value) > 100) {
                alert('Rate 3 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTDS3.ClientID%>').focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtTDS3.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTDS3.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTDS3.ClientID%>"), "Please Enter Rate 3 in Numbers");
            }
        }

        if (IsValid && document.getElementById('<%=TxtTDS4.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtTDS4.ClientID%>').value) > 100) {
                alert('Rate 4 Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtTDS4.ClientID%>').focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtTDS4.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtTDS4.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtTDS4.ClientID%>"), "Please Enter Rate 4 in Numbers");
            }
        }
        if (!IsValid) {
            return false;
        }
    }

    function CardSaveValidation() {
        var IsValid = true;
        var rate1 = document.getElementById('<%=TxtCredit.ClientID%>');
        if (IsValid && rate1.value.length < 1) {
            alert('Please Enter Credit Card Charges (%)');
            rate1.focus();
            return false;
        }
        if (IsValid && parseFloat(rate1.value) > 100) {
            alert('Credit Card Charges Should Not Be Greater Than 100 (%)');
            rate1.focus();
            return false;
        }
         if (IsValid && document.getElementById('<%=TxtCredit.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtCredit.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtCredit.ClientID%>"), "Please Enter Credit Card Charges in Numbers");
            }
        }
        if (IsValid && document.getElementById('<%=TxtDebit.ClientID%>').value.length > 0) {
            if (parseFloat(document.getElementById('<%=TxtDebit.ClientID%>').value) > 100) {
                alert('Debit Card Charges Should Not Be Greater Than 100 (%)');
                document.getElementById('<%=TxtDebit.ClientID%>').focus();
                return false;
            }
        }
         if (IsValid && document.getElementById('<%=TxtDebit.ClientID%>')) {
            if (IsValid && document.getElementById('<%=TxtDebit.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtDebit.ClientID%>"), "Please Enter Debit Card Charge in Numbers");
            }
        }

        if (!IsValid) {
            return false;
        }
    }
</script>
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false"> 
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:Label ID="Lblmsg" runat="server" ></asp:Label>
 <table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
<td> 
<ul id="searchtab" class="shadetabs" style="text-align:center">
<li ><a href="#" rel="searchtab1" >Manage Tax Rates</a></li>
<li ><a href="#" rel="searchtab2" >Manage TDS</a></li>
<li ><a href="#" rel="searchtab3" >Credit/Debit Card Charges</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px" class="contents">

<div id="searchtab1" class="tabcontent" >

 <table style="width:100%" class="content">
 <tr>
 <td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table width="100%" id="TblTax" runat="server" visible="false">
 <tr class="headerContent"> 
 <td style="width:20%">
 Tax Type</td>
 <td style="width:20%">
 Rate 1 (%)<sup>*</sup>
 </td>
 <td style="width:20%">
 Rate 2 (%) 
 </td>
 <td style="width:20%" >
 Rate 3 (%) 
 </td> 
 <td style="width:20%" >
 Rate 4 (%)
 </td>
 </tr>
 <tr> 
 <td>
 <asp:Label ID="LblTaxtype" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 <td>
 <asp:TextBox ID="TxtTax1" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTax2" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTax3" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTax4" runat="server" MaxLength="6"></asp:TextBox> 
 </td> 
 </tr>
 
 <tr>
 <td colspan="5">
 <asp:Button ID="BtnTaxUpdate" runat="server" Text="Update" Width="80px" CssClass="formbutton" OnClick="BtnTaxUpdate_OnClick" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnTaxReset" style="width:80px;" class="formbutton" onclick="HideTaxInput();" />
 </td>
 </tr>
 </table>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GVTax" />
 </Triggers> 
 </asp:UpdatePanel>
 
 </td>
 </tr>
 <tr>
 <td>
 <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblTax" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView ID="GVTax" runat="server" Width="100%" AllowPaging="false" CssClass="content" AlternatingRowStyle-BackColor="GhostWhite" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnSelectedIndexChanged="GVTax_OnSelectedIndexChanged"
 CaptionAlign="Left" DataKeyNames="TAXTYPE,ENTITYCODE">
 <Columns> 
 <asp:BoundField DataField="TAXDESC" HeaderText="Tax Type"/>
 <asp:BoundField DataField="RATE1" HeaderText="Rate 1 (%)"/>
 <asp:BoundField DataField="RATE2" HeaderText="Rate 2 (%)"/>
 <asp:BoundField DataField="RATE3" HeaderText="Rate 3 (%)"/>
 <asp:BoundField DataField="RATE4" HeaderText="Rate 4 (%)"/>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"/>
 <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnTaxUpdate" />
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel2">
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

 </td>
 </tr>
 </table>
 </div>
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <div id="searchtab2" class="tabcontent" >

 <table style="width:100%" class="content" >
 <tr>
 <td>

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table width="100%" id="TblTDS" runat="server" visible="false" >
 <tr class="headerContent"> 
 <td style="width:20%">
 TDS Type</td>
 <td style="width:20%">
 Rate 1 (%)<sup>*</sup>
 </td>
 <td style="width:20%">
 Rate 2 (%) 
 </td>
 <td style="width:20%">
 Rate 3 (%) 
 </td> 
 <td style="width:20%">
 Rate 4 (%)
 </td>

 </tr>
 <tr> 
 <td>
 <asp:Label ID="LblTDStype" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 <td>
 <asp:TextBox ID="TxtTDS1" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTDS2" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTDS3" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtTDS4" runat="server" MaxLength="6"></asp:TextBox> 
 </td> 
 </tr>
 
 <tr>
 <td colspan="5" >
 <asp:Button ID="BtnTDSUpdate" runat="server" Text="Update" Width="80px" CssClass="formbutton" OnClick="BtnTDSUpdate_OnClick" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnTDSReset" style="width:80px;" class="formbutton" onclick="HideTDSInput();" /> 
 </td>
 </tr>
 </table>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GVTDS"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
 </td>
 </tr>
 <tr>
 <td>
 <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblTDS" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVTDS" runat="server" Width="100%" AllowPaging="false" AlternatingRowStyle-BackColor="GhostWhite" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnSelectedIndexChanged="GVTDS_OnSelectedIndexChanged"
 CaptionAlign="Left" DataKeyNames="TDSTYPE,ENTITYCODE">
 <Columns> 
 <asp:BoundField DataField="TDSDESC" HeaderText="TDS Type"/>
 <asp:BoundField DataField="RATE1" HeaderText="Rate 1 (%)"/>
 <asp:BoundField DataField="RATE2" HeaderText="Rate 2 (%)"/>
 <asp:BoundField DataField="RATE3" HeaderText="Rate 3 (%)"/>
 <asp:BoundField DataField="RATE4" HeaderText="Rate 4 (%)"/>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"/>
 <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnTDSUpdate" />
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel4">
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
 </td>
 </tr>
 </table>
 </div>
 
 <div id="searchtab3" class="tabcontent">

 <table style="width:100%" class="content">
 <tr>
 <td>
 <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table width="100%" id="TblCard" runat="server" visible="false">
 <tr class="headerContent"> 
 <td style="width:20%">
 Entity Name</td>
 <td style="width:20%">
 Credit Card Charges (%)<sup>*</sup>
 </td>
 <td style="width:20%">
 Debit Card Charges (%) 
 </td>
 </tr>
 <tr> 
 <td>
 <asp:Label ID="LblEntity" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 <td>
 <asp:TextBox ID="TxtCredit" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtDebit" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
 </tr>
 <tr>
 <td colspan="3">
 <asp:Button ID="BtnCard" runat="server" Text="Update" Width="80px" CssClass="formbutton" OnClick="BtnCard_OnClick" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnCardReset" style="width:80px;" class="formbutton" onclick="HideCardInput();" /> 
 </td>
 </tr>
 </table>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GVCard"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
 </td>
 </tr>
 <tr>
 <td>
 <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblCard" runat="server" CssClass="bluecontentbold" ></asp:Label>
  
 <asp:GridView CssClass="content" ID="GVCard" runat="server" Width="100%" AllowPaging="false" AlternatingRowStyle-BackColor="GhostWhite" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnSelectedIndexChanged="GVCard_OnSelectedIndexChanged"
 CaptionAlign="Left" DataKeyNames="ENTITYCODE">
 <Columns> 
 <asp:BoundField DataField="CREDITCARD" HeaderText="Credit Card Charges (%)"/>
 <asp:BoundField DataField="DEBITCARD" HeaderText="Debit Card Charges (%)"/>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"/>
 <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnCard" />
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel6">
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
 </td>
 </tr>
 </table>
 </div>
 
 </div>
</td>
</tr></table>
<script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()

</script>
</form>
</body>
</html>
