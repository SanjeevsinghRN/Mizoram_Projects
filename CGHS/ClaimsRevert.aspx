<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsRevert.aspx.cs" Inherits="CGHS_ClaimsRevert" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>Revert Claims Status</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" src="../HISClientValidate.js"> </script>
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
 </script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
     function ValidateDate() {

         if (document.getElementById('<%=txtRemarks.ClientID %>').value.length < 5) {
             alert("Please Enter the remarks minimum 5 characters");
             document.getElementById('<%=txtRemarks.ClientID %>').focus();
             return false;
         }

         if (document.getElementById('<%=txtRemarks.ClientID %>').value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById('<%=txtRemarks.ClientID %>').value, "Remarks")) {
                 return false;
             }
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
<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" cellspacing="0">
 <tr>
 <td colspan="2" class="headerContent1">Ref ID: <asp:Label ID="LBLRefId" runat="server" ></asp:Label></td>
 <td colspan="2" class="headerContent1">Patient Name: <asp:Label ID="LBLPatientName" runat="server"></asp:Label></td>
 </tr>
 <tr id="tr_DDate" runat="server">
     <td colspan="4">
         <table>
             <tr>
                 <td class="contentField" style="width:10%" >Remarks<sup>*</sup></td>
                 <td style="width:90%"><asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Rows="3" Columns="80" Width="98%"></asp:TextBox></td>
             </tr>
             <tr>
                 <td class="contentField">Document</td>
                 <td><asp:FileUpload ID="fupUploadFiles1" runat="server" /><asp:LinkButton ID="LBFile1" runat="server"  Visible="false" OnClick="LBFile1_Click" ></asp:LinkButton></td>
             </tr>
             <tr>
                 <td colspan="2"><asp:Button ID="BtnUpdateDate" style="width:140px;" runat="server" Text="Update" CssClass="formbutton" OnClick="BtnUpdateDate_update" /></td>
             </tr>
         </table>
     </td>
</tr>
 <tr>
 <td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="GV_Updatedate" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
<Columns> 
<asp:BoundField DataField="HISTORYID" HeaderText="HistoryId"/>
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
<asp:BoundField DataField="CREATED_BY" HeaderText="Created By" />
<asp:BoundField DataField="CREATED_ON" HeaderText="Created On" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="BtnUpdateDate" /> 
 <asp:AsyncPostBackTrigger ControlID="GV_Updatedate" /> 
 </Triggers>
 </asp:UpdatePanel>
 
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
 </td>
 </tr>
 </table>
 </form>
</body>
</html>
