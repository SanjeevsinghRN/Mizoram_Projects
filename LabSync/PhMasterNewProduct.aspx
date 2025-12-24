<%@ Page Language="C#" AutoEventWireup="true"  ValidateRequest="false" CodeFile="PhMasterNewProduct.aspx.cs" Inherits="LabSync_PhMasterNewProduct" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server"><title>Pharmacy Master Management Platform </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript">
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var x=450;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 </script>
<script type="text/javascript" language="javascript">

    function FormFieldValidate() {
        if (document.getElementById('<%=TxtAname.ClientID %>').value.length < 3) {
            alert("Please Enter Article Name");
            document.getElementById('<%=TxtAname.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=TxtAname.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtAname.ClientID%>").value, "Article Name")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtGname.ClientID %>').value.length < 3) {
            alert("Please Enter Generic Name");
            document.getElementById('<%=TxtGname.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%=TxtGname.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtGname.ClientID%>").value, "Generic Name")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtDrugstrength.ClientID%>').value.length > 2) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDrugstrength.ClientID%>").value, "Drug Strength")) {
                return false;
            }
        }
        if (document.getElementById('<%=TxtManufacturer.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtManufacturer.ClientID%>").value, "Manufacturer")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtDesc.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDesc.ClientID%>").value, "Description")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtPkg.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtPkg.ClientID%>").value, "Packaging")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtCave.ClientID%>').value.length > 2) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCave.ClientID%>").value, "Cave")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtCategory.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCategory.ClientID%>").value, "Category")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtMRPStrip.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=TxtMRPStrip.ClientID%>").value, "MRP (per strip)")) {
                 return false;
             }
         }
        if (document.getElementById('<%=TxtCost.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=TxtCost.ClientID%>").value, "Cost Price (per strip) ")) {
                return false;
            }
        }
        
        if (document.getElementById('<%=TxtPcsperorder.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=TxtPcsperorder.ClientID%>").value, "No. of pcs. per Order ")) {
                return false;
            }
        }

        var picsorder = document.getElementById('<%=TxtPcsperorder.ClientID %>');
        if (picsorder.value.length < 1) {
            alert("Please Enter No. of pcs. per Order");
            picsorder.focus();
            return false;
        }
        else if (parseInt(picsorder.value) < 1) {
            alert("No. of pcs. per Order Should be Greater Than 0");
            picsorder.focus();
            return false;
        }

        if (document.getElementById('<%=TxtLicno.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtLicno.ClientID%>").value, "License Number")) {
                return false;
            }
        }

        if (document.getElementById('<%=TxtIndusid.ClientID %>').value.length < 1) {
            alert("Please Enter Industrial ID");
            document.getElementById('<%=TxtIndusid.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtIndusid.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtIndusid.ClientID%>").value, "Industrial ID")) {
                return false;
            }
        }

        if (!validateInput('BtnOK_OnClick', 'OnClick')) {
            return false;
        }
        return true;
    }//end FormFieldValidate

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }
else
{ return false; }
}
else
{ return true; }
}

function validateInput(txtbx,eventname)
{
    var Aname=document.getElementById('<%=TxtAname.ClientID %>').value;
    var Gname=document.getElementById('<%=TxtGname.ClientID %>').value;
     var Drugstrength=document.getElementById('<%=TxtDrugstrength.ClientID %>').value;
     var Manufacturer=document.getElementById('<%=TxtManufacturer.ClientID %>').value;
     var Desc=document.getElementById('<%=TxtDesc.ClientID %>').value;
     var Pkg=document.getElementById('<%=TxtPkg.ClientID %>').value;
     var Cave=document.getElementById('<%=TxtCave.ClientID %>').value;
     var Category=document.getElementById('<%=TxtCategory.ClientID %>').value;
     var Licno=document.getElementById('<%=TxtLicno.ClientID %>').value;
     var Indusid=document.getElementById('<%=TxtIndusid.ClientID %>').value;
   
    var str="<";
    var str1="/>";
    var str2="--";
    var str3=";";
    if((Aname.indexOf(str)>=0)||(Aname.indexOf(str1)>=0)||(Aname.indexOf(str2)>=0)||(Aname.indexOf(str3)>=0))
   {
        alert("Please Enter valid Aname Input");
        document.getElementById('<%=TxtAname.ClientID %>').value="";
         document.getElementById('<%=TxtAname.ClientID %>').focus();
        return false;
   }
    if((Gname.indexOf(str)>=0)||(Gname.indexOf(str1)>=0)||(Gname.indexOf(str2)>=0)||(Gname.indexOf(str3)>=0))
   {
        alert("Please Enter valid GName Input");
        document.getElementById('<%=TxtGname.ClientID %>').value="";
         document.getElementById('<%=TxtGname.ClientID %>').focus();
        return false;
   }
   
    if((Drugstrength.indexOf(str)>=0)||(Drugstrength.indexOf(str1)>=0)||(Drugstrength.indexOf(str2)>=0)||(Drugstrength.indexOf(str3)>=0))
   {
        alert("Please Enter valid Drug Strength Input");
        document.getElementById('<%=TxtDrugstrength.ClientID %>').value="";
         document.getElementById('<%=TxtDrugstrength.ClientID %>').focus();
        return false;
   }
   
    if((Manufacturer.indexOf(str)>=0)||(Manufacturer.indexOf(str1)>=0)||(Manufacturer.indexOf(str2)>=0)||(Manufacturer.indexOf(str3)>=0))
   {
        alert("Please Enter valid Manufacturer Input");
        document.getElementById('<%=TxtManufacturer.ClientID %>').value="";
         document.getElementById('<%=TxtManufacturer.ClientID %>').focus();
        return false;
   }
   
    if((Desc.indexOf(str)>=0)||(Desc.indexOf(str1)>=0)||(Desc.indexOf(str2)>=0)||(Desc.indexOf(str3)>=0))
   {
        alert("Please Enter valid Description Input");
        document.getElementById('<%=TxtDesc.ClientID %>').value="";
         document.getElementById('<%=TxtDesc.ClientID %>').focus();
        return false;
   }
   
    if((Pkg.indexOf(str)>=0)||(Pkg.indexOf(str1)>=0)||(Pkg.indexOf(str2)>=0)||(Pkg.indexOf(str3)>=0))
   {
        alert("Please Enter valid Package Input");
        document.getElementById('<%=TxtPkg.ClientID %>').value="";
         document.getElementById('<%=TxtPkg.ClientID %>').focus();
        return false;
   }
   
    if((Cave.indexOf(str)>=0)||(Cave.indexOf(str1)>=0)||(Cave.indexOf(str2)>=0)||(Cave.indexOf(str3)>=0))
   {
        alert("Please Enter valid Cave Input");
        document.getElementById('<%=TxtCave.ClientID %>').value="";
         document.getElementById('<%=TxtCave.ClientID %>').focus();
        return false;
   }
   
    if((Category.indexOf(str)>=0)||(Category.indexOf(str1)>=0)||(Category.indexOf(str2)>=0)||(Category.indexOf(str3)>=0))
   {
        alert("Please Enter valid Category Input");
        document.getElementById('<%=TxtCategory.ClientID %>').value="";
         document.getElementById('<%=TxtCategory.ClientID %>').focus();
        return false;
   }
   
    if((Licno.indexOf(str)>=0)||(Licno.indexOf(str1)>=0)||(Licno.indexOf(str2)>=0)||(Licno.indexOf(str3)>=0))
   {
        alert("Please Enter valid Licence No Input");
        document.getElementById('<%=TxtLicno.ClientID %>').value="";
         document.getElementById('<%=TxtLicno.ClientID %>').focus();
        return false;
   }
   
    if((Indusid.indexOf(str)>=0)||(Indusid.indexOf(str1)>=0)||(Indusid.indexOf(str2)>=0)||(Indusid.indexOf(str3)>=0))
   {
        alert("Please Enter valid BIndustry Id Input");
        document.getElementById('<%=TxtIndusid.ClientID %>').value="";
         document.getElementById('<%=TxtIndusid.ClientID %>').focus();
        return false;
   }
   return true;
}   
    

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <div class="headerContent1" style="width:100%;">
 Add/Update Product/Article Information</div>
 <table class="content" style="width:100%;">
 <tr class="contentBack">
 <td class="contentField" style="width:25%;">
 Article name<sup>*</sup></td>
 <td   style="width:25%;">
 <asp:TextBox ID="TxtAname" runat="server" MaxLength="50" style="width:95%;" onblur="return chkSpecialChars('TxtAname')" ></asp:TextBox></td>
 <td class="contentField" style="width:25%;">
 Generic name<sup>*</sup></td>
 <td style="width:25%;">
 <asp:TextBox ID="TxtGname" runat="server" MaxLength="50" style="width:95%;" onblur="return chkSpecialChars('TxtGname')"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField" style="height: 26px">
 Drug Strength</td>
 <td style="height: 26px">
 <asp:TextBox ID="TxtDrugstrength" runat="server" MaxLength="100" style="width:95%;" onblur="return chkSpecialChars('TxtDrugstrength')"></asp:TextBox></td>
 <td class="contentField" style="height: 26px">
 Manufacturer</td>
 <td style="height: 26px">
 <asp:TextBox ID="TxtManufacturer" runat="server" MaxLength="200" style="width:95%;" onblur="return chkSpecialChars('TxtManufacturer')"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Description</td>
 <td colspan="3">
 <asp:TextBox ID="TxtDesc" runat="server" style="width:98%;" MaxLength="500"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Packaging</td>
 <td colspan="3">
 <asp:TextBox ID="TxtPkg" runat="server" MaxLength="100" style="width:98%;" onblur="return chkSpecialChars('TxtPkg')"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 CAVE</td>
 <td >
 <asp:TextBox ID="TxtCave" runat="server" MaxLength="100"  style="width:95%;" onblur="return chkSpecialChars('TxtCave')"></asp:TextBox></td>
 <td class="contentField">
 Category</td>
 <td>
 <asp:TextBox ID="TxtCategory" runat="server" MaxLength="500" style="width:95%;" onblur="return chkSpecialChars('TxtCategory')"></asp:TextBox>
 </td>
 </tr> 
 <tr>
 <td class="contentField">MRP (per strip)</td>
 <td>
 <asp:TextBox ID="TxtMRPStrip" runat="server" MaxLength="10" style="width:95%;"></asp:TextBox>
 </td> 
 <td class="contentField">
 Cost Price (per strip)
 </td>
 <td><asp:TextBox ID="TxtCost" runat="server" MaxLength="10" style="width:95%;"></asp:TextBox></td>
  </tr>
 <tr class="contentBack">
 <td class="contentField">
 No. of pcs. per Order<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TxtPcsperorder" runat="server" MaxLength="10"  style="width:95%;" ></asp:TextBox></td>
 <td class="contentField">
 License Number</td>
 <td>
 <asp:TextBox ID="TxtLicno" runat="server" MaxLength="50" style="width:95%;" onblur="return chkSpecialChars('TxtLicno')"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
 Article-Industrial ID<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TxtIndusid" runat="server" MaxLength="50"   style="width:95%;" onblur="return chkSpecialChars('TxtIndusid')"></asp:TextBox></td> 
 </tr> 
 <tr>
 <td colspan="4" align="center">
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSave" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <br />  
 <asp:Button ID="BtnSave" runat="server" Text="Save" Width="100px" OnClick="BtnSave_OnClick" CssClass="formbutton"/> &nbsp;
 <asp:Button ID="BtnEnable" runat="server" Text="Save" Width="100px" OnClick="BtnEnable_OnClick" Visible="false" CssClass="formbutton"/>  
 <input id="BtnReset" type="reset" value="Reset" style="width:100px;" class="formbutton" runat="server" />
 <br /><br /><br /><br /><br /><br /><br /><br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelDisable" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="PanelDisable1" runat="server" CssClass="headerContent">
 <asp:Label ID="LblDisMsg" runat="server" ></asp:Label> 
 </asp:Panel> 
 <asp:Label ID="LblDisRemark" runat="server" ></asp:Label> 
 <asp:TextBox ID="TxtDisRemarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnOK" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnOK_OnClick" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel" Width="80" OnClientClick="$find('MPED').hide();" CssClass="formbutton"/> 
 <input id="HidTarget" type="hidden" runat="server" />
 </div> 
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="MPEDisable" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidTarget" 
  BehaviorID="MPED" PopupControlID="PanelDisable" PopupDragHandleControlID="PanelDisable1" />  
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnEnable" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 </div>
 </form>
</body>
</html>