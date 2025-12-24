<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ICDPCSRateStayDocICUPharmaValidation.aspx.cs" Inherits="LabSync_ICDPCSRateStayDocICUPharmaValidation" ValidateRequest="false" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>remedinet.com: Claims Validation Rules </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>

<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=document.body.scrollHeight-150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
    function validateFields() {
        if (document.getElementById('<%=ddlTPA.ClientID%>').value == "0") {
            alert("Please Select Payer");
            document.getElementById("<%=ddlTPA.ClientID%>").focus();
            return false;
        }
        if (document.getElementById('<%=TxtHidRebind.ClientID%>').value.length < 1) {
            alert("Please Enter a Valid ICD PCS or Package Name");
            document.getElementById("<%=TxtCPT1.ClientID%>").focus();
            return false;
        }

        if (document.getElementById('<%=TxtMinDays.ClientID%>').value.length < 1) {
            alert("Please Enter Stay Duration Min  Days");
            document.getElementById("<%=TxtMinDays.ClientID%>").focus();
            return false;
        }
        if (document.getElementById('<%=TextBox9.ClientID%>').value.length < 1) {
            alert("Please Enter Stay Duration Max Days");
            document.getElementById("<%=TextBox9.ClientID%>").focus();
            return false;
        }
        if (parseFloat(document.getElementById('<%=TextBox9.ClientID %>').value, 10) < parseFloat(document.getElementById('<%=TxtMinDays.ClientID %>').value, 10)) {
            alert("Please Enter Max Days greater than Min  Days");
            document.getElementById('<%=TxtMinDays.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlCity.ClientID%>').value == "Select Your City") {
            alert("Please Select Your City");
            document.getElementById("<%=DdlCity.ClientID%>").focus();
            return false;
        }
        if (!validateInput('BTNUpdate', 'OnClick')) {
            return false;
        }


        var Package = new Array("<%=TextBox1.ClientID %>", "<%=TextBox5.ClientID %>");
        var controlflot = new Array("<%=TextBox90.ClientID %>", "<%=TextBox91.ClientID %>");
        var control = new Array("<%=TextBox14.ClientID %>", "<%=TextBox15.ClientID %>");
        var Doctorflot = new Array("<%=TextBox96.ClientID %>", "<%=TextBox97.ClientID %>");
        var control1 = new Array("<%=TextBox50.ClientID %>", "<%=TextBox51.ClientID %>");
        var Nursingfloat = new Array("<%=TextBox98.ClientID %>", "<%=TextBox99.ClientID %>");
        var control2 = new Array("<%=TextBox34.ClientID %>", "<%=TextBox35.ClientID %>");
        var Pharmacyfloat = new Array("<%=TextBox100.ClientID %>", "<%=TextBox101.ClientID %>");
        var control3 = new Array("<%=TextBox42.ClientID %>", "<%=TextBox43.ClientID %>");
        var Labfloat = new Array("<%=TextBox102.ClientID %>", "<%=TextBox103.ClientID %>");
        var control4 = new Array("<%=TextBox58.ClientID %>", "<%=TextBox59.ClientID %>");

        for (var i = 0; i < Package.length; i = i + 2) {
            if ((document.getElementById(Package[i]).value.length < 1) || (document.getElementById(Package[i + 1]).value.length < 1)) {
                alert("Please Enter Package Grade Value");
                document.getElementById(Package[i]).focus();
                return false;
            } else {
                if (parseInt(document.getElementById(Package[i]).value, 10) > parseInt(document.getElementById(Package[i + 1]).value, 10)) {
                    alert("Please Enter  Package Grade Upper value should be greater than  Package Grade Lower value");
                    document.getElementById(Package[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < controlflot.length; i = i + 2) {
            if ((document.getElementById(controlflot[i]).value.length < 1) || (document.getElementById(controlflot[i + 1]).value.length < 1)) {
                alert("Please Enter Room Rent Charges/Day");
                document.getElementById(controlflot[i]).focus();
                return false;
            }
            else {
                if (parseFloat(document.getElementById(controlflot[i]).value, 10) > parseFloat(document.getElementById(controlflot[i + 1]).value, 10)) {
                    alert("Please Enter  RoomRent Upper value should be greater than  RoomRent Lower value");
                    document.getElementById(controlflot[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < control.length; i = i + 2) {
            if ((document.getElementById(control[i]).value.length < 1) || (document.getElementById(control[i + 1]).value.length < 1)) {
                alert("Please Enter Room Rent Grade Value");
                document.getElementById(control[i]).focus();
                return false;
            }
            else {
                if (parseInt(document.getElementById(control[i]).value, 10) > parseInt(document.getElementById(control[i + 1]).value, 10)) {
                    alert("Please Enter  RoomRent Grade Upper value should be greater than  RoomRent Grade Lower value");
                    document.getElementById(control[i]).focus();
                    return false;
                }
            }
        }


        for (var i = 0; i < Doctorflot.length; i = i + 2) {
            if ((document.getElementById(Doctorflot[i]).value.length < 1) || (document.getElementById(Doctorflot[i + 1]).value.length < 1)) {
                alert("Please Enter Doctor Fees");
                document.getElementById(Doctorflot[i]).focus();
                return false;
            }
            else {
                if (parseFloat(document.getElementById(Doctorflot[i]).value, 10) > parseFloat(document.getElementById(Doctorflot[i + 1]).value, 10)) {
                    alert("Please Enter  Doctor Fees Upper value should be greater than  Doctor Fees Lower value");
                    document.getElementById(Doctorflot[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < control1.length; i = i + 2) {
            if ((document.getElementById(control1[i]).value.length < 1) || (document.getElementById(control1[i + 1]).value.length < 1)) {
                alert("Please Enter Doctor Fees Grade Value");
                document.getElementById(control1[i]).focus();
                return false;
            }
            else {
                if (parseInt(document.getElementById(control1[i]).value, 10) > parseInt(document.getElementById(control1[i + 1]).value, 10)) {
                    alert("Please Enter  Doctor Fees Grade Upper value should be greater than  Doctor Fees Grade Lower value");
                    document.getElementById(control1[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < Nursingfloat.length; i = i + 2) {
            if ((document.getElementById(Nursingfloat[i]).value.length < 1) || (document.getElementById(Nursingfloat[i + 1]).value.length < 1)) {
                alert("Please Enter Nursing Charges/Day");
                document.getElementById(Nursingfloat[i]).focus();
                return false;
            }
            else {
                if (parseFloat(document.getElementById(Nursingfloat[i]).value, 10) > parseFloat(document.getElementById(Nursingfloat[i + 1]).value, 10)) {
                    alert("Please Enter  Nursing Charges/Day  Upper value should be greater than  Nursing Charges/Day  Lower value");
                    document.getElementById(Nursingfloat[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < control2.length; i = i + 2) {
            if ((document.getElementById(control2[i]).value.length < 1) || (document.getElementById(control2[i + 1]).value.length < 1)) {
                alert("Please Enter Nursing Charges Grade Value");
                document.getElementById(control2[i]).focus();
                return false;
            }
            else {
                if (parseInt(document.getElementById(control2[i]).value, 10) > parseInt(document.getElementById(control2[i + 1]).value, 10)) {
                    alert("Please Enter  Nursing Charges Grade Value  Upper value should be greater than  Nursing Charges Grade Value  Lower value");
                    document.getElementById(control2[i]).focus();
                    return false;
                }
            }
        }


        for (var i = 0; i < Pharmacyfloat.length; i = i + 2) {
            if ((document.getElementById(Pharmacyfloat[i]).value.length < 1) || (document.getElementById(Pharmacyfloat[i + 1]).value.length < 1)) {
                alert("Please Enter Pharmacy Charge");
                document.getElementById(Pharmacyfloat[i]).focus();
                return false;
            }
            else {
                if (parseFloat(document.getElementById(Pharmacyfloat[i]).value, 10) > parseFloat(document.getElementById(Pharmacyfloat[i + 1]).value, 10)) {
                    alert("Please Enter  Pharmacy Charges Upper value should be greater than  Pharmacy Charges  Lower value");
                    document.getElementById(Pharmacyfloat[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < control3.length; i = i + 2) {
            if ((document.getElementById(control3[i]).value.length < 1) || (document.getElementById(control3[i + 1]).value.length < 1)) {
                alert("Please Enter Pharmacy Charges Grade Value");
                document.getElementById(control3[i]).focus();
                return false;
            } else {
                if (parseInt(document.getElementById(control3[i]).value, 10) > parseInt(document.getElementById(control3[i + 1]).value, 10)) {
                    alert("Please Enter Pharmacy Charges Grade Upper value should be greater than  Pharmacy Charges Grade Lower value");
                    document.getElementById(control3[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < Labfloat.length; i = i + 2) {
            if ((document.getElementById(Labfloat[i]).value.length < 1) || (document.getElementById(Labfloat[i + 1]).value.length < 1)) {
                alert("Please Enter Investigation/Lab Charges");
                document.getElementById(Labfloat[i]).focus();
                return false;
            }
            else {
                if (parseFloat(document.getElementById(Labfloat[i]).value, 10) > parseFloat(document.getElementById(Labfloat[i + 1]).value, 10)) {
                    alert("Please Enter Investigation/Lab  Upper value should be greater than  Investigation/Lab Lower value");
                    document.getElementById(Labfloat[i]).focus();
                    return false;
                }
            }
        }

        for (var i = 0; i < control4.length; i = i + 2) {
            if ((document.getElementById(control4[i]).value.length < 1) || (document.getElementById(control4[i + 1]).value.length < 1)) {
                alert("Please Enter Investigation/Lab Grade Value");
                document.getElementById(control4[i]).focus();
                return false;
            }
            else {
                if (parseInt(document.getElementById(control4[i]).value, 10) > parseInt(document.getElementById(control4[i + 1]).value, 10)) {
                    alert("Please Enter Investigation/Lab Grade  Upper value should be greater than  Investigation/Lab Grade Lower value");
                    document.getElementById(control4[i]).focus();
                    return false;
                }
            }
        }

        if (document.getElementById('<%=BTNUpdate.ClientID%>').value == "Save") {
            if (document.getElementById('<%=GV1.ClientID%>')) {
                var gridViewCtl = document.getElementById('<%=GV1.ClientID%>');
                var tpaname = document.getElementById('<%=ddlTPA.ClientID%>').value;
                var cptcode = document.getElementById('<%=TxtCPT1.ClientID%>').value;
                var city = document.getElementById('<%=DdlCity.ClientID%>').value;
                var gender = document.getElementById('<%=ddlsex.ClientID%>').value;
                var group = document.getElementById('<%=DdlAgeGroup.ClientID%>').value;

                for (var i = 1; i < gridViewCtl.rows.length; i++) {
                    if ((cptcode == gridViewCtl.rows[i].cells[0].innerHTML) && (city == gridViewCtl.rows[i].cells[1].innerHTML) && (gender == gridViewCtl.rows[i].cells[2].innerHTML) && (group == gridViewCtl.rows[i].cells[3].innerHTML)) {
                        alert("Treatment Package Validation/Alerts Rules all ready Added");
                        return false;
                    }
                }
            }
        }
        document.getElementById('<%=BTNUpdate.ClientID%>').style.display = 'none';
        setTimeout('ShowButton()', 10000);
    }

function ShowButton() 
{document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}function setFocustoTxt()
{document.getElementById('<%=TxtMinDays.ClientID%>').focus();  }

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}
</script>
<script type="text/javascript" language="javascript">
var isvalid=false;
function SetContextKey(flag)
{ 
var a=document.getElementById('<%=ddlTPA.ClientID %>').value;
if($find('AutoCompleteBehavior5'))
{
$find('AutoCompleteBehavior5').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
}
}

function ValidatePackageAval()
{
if(document.getElementById('<%=ddlTPA.ClientID %>').value=="0")
{
alert("Please Select Payer");
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
document.getElementById('<%=ddlTPA.ClientID %>').focus();
return false;
}
else
{ 
if(document.getElementById('<%=TxtCPT1.ClientID %>').value.length<1)
{
isvalid=false;
}
} 
}
function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
document.getElementById('<%=TxtHidRebind.ClientID %>').value=rates;
if(rates.length>3)
{
isvalid=true;
}
else
{
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
}
}

function ValidatePackagename()
{
if(document.getElementById('<%=TxtCPT1.ClientID %>').value.length>3)
{
if(!isvalid)
{
alert('Please Enter valid ICD PCS or Package Name');
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
return false;
}
}
}

</script>
<script type="text/javascript" language="JavaScript">
 function validateInput(txtbx,eventname)
{
     var CPT=document.getElementById('<%=TxtCPT1.ClientID %>').value;
    var str="<";
    var str1="/>";
    var str2="--";
    var str3=";";
    if((CPT.indexOf(str)>=0)||(CPT.indexOf(str1)>=0)||(CPT.indexOf(str2)>=0)||(CPT.indexOf(str3)>=0))
   {
        alert("Please Enter valid CPT Input");
        document.getElementById('<%=TxtCPT1.ClientID %>').value="";
         document.getElementById('<%=TxtCPT1.ClientID %>').focus();
        return false;
   }
   return true;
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

<body ondragstart="return false" draggable="false" onload="SetContextKey('onload');if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Treatment Package Validation/Alerts Rules
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <table style="width:100%;"  class="contents"> 
 <tr id="TR_payer" runat="server">
 <td style="width:20%" class="contentbold">
 Payer<sup>*</sup></td>
 <td style="width:80%" colspan="4" >
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content"  AutoPostBack="true" onchange="return validateInput('ddlTPA','onchange')" >
</asp:DropDownList>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 ICD PCS or Package<sup>*</sup></td>
 <td  colspan="4">
<asp:TextBox ID="TxtCPT1" runat="server" Width="70%" MaxLength="300"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPTandpackageAuto" ServicePath="CPTandpackage.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="PackageSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS or Package Name" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="TxtHidRebind" />
  </td>
 </tr>
 <tr class="headerContent2">
 <td>Gender<sup>*</sup>
 </td>
 <td>
 Age-Group (Years)<sup>*</sup>
 </td>
 <td colspan="1">
 Stay Duration ( Min- Max Days)<sup>*</sup></td>
 <td  colspan="2"  >
 Total Bill -Package Rate (%)
 </td>
 
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="ddlsex" runat="server">
 <asp:ListItem Value="All">All</asp:ListItem>
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList>
 </td>
 <td>
 <asp:DropDownList ID="DdlAgeGroup" runat="server">
</asp:DropDownList>
 </td>
 <td >
   <asp:TextBox ID="TxtMinDays" runat="server" MaxLength="4" Width="65px"></asp:TextBox> - 
 <asp:TextBox ID="TextBox9" runat="server" MaxLength="4" Width="65px"></asp:TextBox>
 </td>
 <td colspan="2">
  <asp:TextBox ID="TextBox110" runat="server" MaxLength="4" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td>Provider City<sup>*</sup></td>
 <td>
  Package: Grade A ( Min- Max)<sup>*</sup></td>
 <td>Grade B ( Min- Max)</td>
 <td>Grade C ( Min- Max)</td>
 <td>Grade D ( Min- Max)</td>
 </tr>
 <tr>
 <td>
  <asp:DropDownList ID="DdlCity" runat="server" CssClass="content" >
</asp:DropDownList>
 </td>
 <td >
  <asp:TextBox ID="TextBox1" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  <asp:TextBox ID="TextBox5" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox2" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  <asp:TextBox ID="TextBox6" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox3" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  <asp:TextBox ID="TextBox7" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox4" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  <asp:TextBox ID="TextBox8" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 
 
 <tr  class="headerContent2">
 <td >
 Room Rent Charges/Day<sup>*</sup></td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
  <asp:TextBox ID="TextBox90" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox91" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox14" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox15" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox16" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox17" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox18" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox19" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox20" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox21" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 ICU Charges/Day </td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox92" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox93" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox10" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox11" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox22" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox23" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox24" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox25" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox26" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox27" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 Surgeon Fees</td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox94" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox95" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox12" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox13" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox28" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox29" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox30" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox31" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox32" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox33" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 
 <tr  class="headerContent2">
 <td >
 Doctor Fees <sup>*</sup></td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox96" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox97" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox50" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox51" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox52" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox53" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox54" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox55" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox56" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox57" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
<tr  class="headerContent2">
 <td >
 Nursing Charges/Day <sup>*</sup></td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox98" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox99" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox34" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox35" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox36" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox37" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox38" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox39" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox40" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox41" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 Pharmacy Charges  <sup>*</sup></td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox100" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox101" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox42" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox43" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox44" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox45" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox46" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox47" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox48" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox49" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 Investigation/Lab Charges<sup>*</sup></td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox102" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox103" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox58" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox59" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox60" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox61" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox62" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox63" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox64" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox65" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 Implant Charges</td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox104" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox105" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox66" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox67" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox68" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox69" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox70" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox71" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox72" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox73" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 OT Charges</td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox106" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox107" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox74" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox83" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox84" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox85" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox86" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox87" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox88" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox89" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td >
 Dialysis Charges</td>
 <td>Grade A</td>
 <td>Grade B</td>
 <td>Grade C</td>
 <td>Grade D</td>
 </tr>
 <tr>
 <td>
   <asp:TextBox ID="TextBox108" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% - 
 <asp:TextBox ID="TextBox109" runat="server" MaxLength="4" Width="65px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TextBox75" runat="server" MaxLength="10" Width="65px"></asp:TextBox> -  
  <asp:TextBox ID="TextBox76" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox77" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox78" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox79" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox80" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TextBox81" runat="server" MaxLength="10" Width="65px"></asp:TextBox>  -  
  <asp:TextBox ID="TextBox82" runat="server" MaxLength="10" Width="65px"></asp:TextBox>
 </td>
 </tr>
 </table> 
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Save" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click" />

 </contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GV1"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>

 
</td>
</tr>
<tr>
<td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GV1" runat="server" Width="100%" AutoGenerateColumns="False"  
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"
 AllowPaging="true" PageSize="25" OnSelectedIndexChanged="GV1_SelectedIndexChanged" DataKeyNames="ENTITYCODE,ROWNUM,PKGICDCODE" OnPageIndexChanging="GV1_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="PKGICDDESC" HeaderText="ICD PCS/ Package" />
 <asp:BoundField DataField="PROVIDERCITY" HeaderText="City" />
<asp:BoundField DataField="GENDER" HeaderText="Gender" />
<asp:BoundField DataField="AGEGROUP" HeaderText="Age Group" />
 <asp:BoundField DataField="duration" HeaderText="Stay Duration" />
 <asp:TemplateField >
 <HeaderTemplate >Package Rate: Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("TAXMALE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
<asp:TemplateField >
 <HeaderTemplate >Room Rent: % : Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("roomrent") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >ICU Charges: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("ICUrent") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Surgeon: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("SURGEONFEE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Doctor: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("DOCRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Nursing: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("NURSRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Pharmacy: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("PHARMARATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 
  <asp:TemplateField >
 <HeaderTemplate >Investigation: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("LABRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Implant: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("IMPLANTRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >OT: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("OTRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <HeaderTemplate >Dialysis: % :  Grade A : B : C : D</HeaderTemplate>
 <ItemTemplate>
 <asp:Label ID="LblSlab1" Text='<%# Eval("DIALYSISRATE") %>' runat="server"></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
   <asp:BoundField DataField="ENTITYNAME"  HeaderText="Entity" />
   <asp:BoundField DataField="ENTITYCODE" HeaderText="code" Visible="false" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" Font-Size="10px" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </form>
</body>
</html>
