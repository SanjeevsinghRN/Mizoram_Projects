<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SuspiciousUpate.aspx.cs" Inherits="CGHS_SuspiciousUpate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Suspicious Date</title>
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
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
    </script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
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
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <table class="content" width="100%" cellspacing="0">
            <tr>
                <td colspan="2" class="headerContent1">Ref ID:
                    <asp:Label ID="LBLRefId" runat="server"></asp:Label></td>
                <td colspan="2" class="headerContent1">Patient Name:
                    <asp:Label ID="LBLPatientName" runat="server"></asp:Label></td>
            </tr>

            <tr>          
                <td class="headerContent1">Suspicious Type:<sup>*</sup></td>
                <td>
                    <asp:DropDownList ID="ddlSuspiciousType" runat="server" >
                        <asp:ListItem Value="Select">Select</asp:ListItem>
                        <asp:ListItem Value="Others">Others</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td class="headerContent1">Suspicious Found Date:<sup>*</sup></td>
                <td>
                    <input style="width: 100px" id="txtSuspiciousDate" type="text" readonly="readonly" maxlength="10" runat="server" enableviewstate="true" />
                    <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtSuspiciousDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div style="visibility: hidden; position: absolute; background-color: #f8f8ff" id="testdiv2" ondeactivate="date1()"></div>
                </td>
               
            </tr>
            <tr>
                <td class="contentField">Document:</td>
                <td>
                    <asp:FileUpload ID="fupUploadFiles1" runat="server" /></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentField" style="width: 25%">Remarks:<sup>*</sup></td>
                <td colspan="3">
                    <asp:TextBox ID="txtSuspiciousRemarks" runat="server" MaxLength="1000" TextMode="MultiLine" Rows="4" Columns="80"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td colspan="4" align="center">
                    <asp:Button ID="BtnUpdateDate" Style="width: 140px;" runat="server" Text="Update" CssClass="formbutton" OnClick="BtnUpdateDate_update" /></td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="BtnUpdateDate" />
                        </Triggers>
                    </asp:UpdatePanel>

                    <asp:GridView CssClass="content" ID="GV_Updatedate" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left"
                        AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnRowCommand="GV_Updatedate_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="HID" HeaderText="HID" />
                            <asp:BoundField DataField="Suspicious_DATE1" HeaderText="Suspicious Date" />
                            <asp:BoundField DataField="Suspicious_TYPE" HeaderText="Type" />
                            <asp:BoundField DataField="Suspicious_REMARKS" HeaderText="Remarks" />

                            <asp:TemplateField HeaderText="Document">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkSuspicious_File1" runat="server" CommandName="Download" CommandArgument='<%# Eval("Suspicious_File1")%>'
                                        Text='<%# Eval("Suspicious_File1")%>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="CREATED_BY" HeaderText="Created By" />
                            <asp:BoundField DataField="CREATED_DATE1" HeaderText="Created On" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>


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
                    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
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
