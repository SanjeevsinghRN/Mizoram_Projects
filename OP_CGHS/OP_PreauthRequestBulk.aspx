<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_PreauthRequestBulk.aspx.cs" Inherits="OP_CGHS_OP_PreauthRequestBulk" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DC Draft Upload</title>
    <link rel="stylesheet" href="../Style.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" src="../HISClientValidate.js"> </script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

    <script language="javascript" type="text/javascript">
        function Validateinfo() {

            if (document.getElementById('<%=FileUpload1.ClientID %>').value.length < 5) {
                alert("Please Select an Excel File");
                return false;
            }
            var regexpr = /(.xlsx|.XLSX)$/;
            if (document.getElementById("<%=FileUpload1.ClientID%>").value.length > 3) {
                if (document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr) == -1) {
                    alert("Only xlsx Files are Allowed to Upload");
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
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>

        <a id="a_ppnhome" href="OP_DraftInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> 

        <table style="width: 100%">
            <tr class="headerContent">
                <td style="width: 35%">DC Draft Cases Excel Template</td>
                <td style="width: 65%">
                    <asp:Button ID="btnDownloadTemp" runat="server"  Visible="false" Text="Download template" OnClick="btnDownloadTemp_Click" CssClass="formbutton" />
                </td>
            </tr>

            <tr>
                <td style="width: 35%" class="contentField">TPA/Payer<sup>*</sup></td>
                <td style="width: 65%">
                   <asp:DropDownList ID="DdlProvider" runat="server"></asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td class="contentField" style="width: 35%">Upload DC Draft Cases Excel File<br />
                </td>
                <td class="content">
                    <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;&nbsp;<br />
                </td>
            </tr>

             <tr>
                <td class="bluecontentbold" style="width: 35%"></td>
                <td class="content">
                    <asp:Button ID="UploadBTN" runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return Validateinfo();" />
                    <asp:Button ID="btnImportToLO" runat="server" Text="Import To LO Draft" OnClick="btnImportToLO_Click" CssClass="formbutton" visible="false" />
                </td>
            </tr>

            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                    <br />
                </td>
            </tr>
        </table>

    </form>
</body>
</html>
