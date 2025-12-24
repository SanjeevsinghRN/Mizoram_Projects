<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityManageUsers.aspx.cs" Inherits="LabSync_EntityManageUsers" %>--%>
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityManageUsers.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="LabSync_EntityManageUsers" Title="MSHCS" %>


<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>

<%--<html xmlns="http://www.w3.org/1999/xhtml" >--%>
<%--<head id="Head1" runat="server">
<title> User Management </title>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

<%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />--%>

<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
var x=400;
var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
    function Validatesearch() {
        if (document.getElementById('<%=Textsearch.ClientID%>').value.length < 3) {
            alert("Please enter search input of atleast 3 characters");
            return false;
        }
        if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
            return chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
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
     <script type="text/javascript">
         //let openedWindow = null;

         //function openOrReuseTab(url) {
         //    if (openedWindow == null || openedWindow.closed) {
         //        openedWindow = window.open(url, '_blank');
         //    } else {
         //        openedWindow.location.href = url;
         //        openedWindow.focus();
         //    }

         //    return false; // Prevent default hyperlink behavior
         //}
         function openOrReuseTab(url) {
             const windowName = "SharedTab"; // consistent window name across pages
             // const windowFeatures = "width=1200,height=800,resizable=yes,scrollbars=yes";

             const newWindow = window.open(url, windowName);

             if (newWindow) {
                 newWindow.focus();
             } else {
                 alert("Popup blocked. Please allow popups for this site.");
             }

             return false;
         }
     </script>


  
<%--    <style>
.custom-grid {
    width: 100%;
    border-collapse: collapse;
    font-family: 'Segoe UI', sans-serif;
    font-size: 8px;
    background-color: white;
    color: black;
}

.custom-grid th {
    color: #8b58c1 !important;
    background-color: #f9f9f9;
    padding: 12px 10px;
    text-align: left;
    position: relative;
    cursor: pointer;
}

.custom-grid th a {
    color: #8b58c1 !important;
}

.custom-grid th:after {
    content: "▲▼";
    font-size: 8px;
    position: absolute;
    right: 10px;
    top: 50%;
    transform: translateY(-50%);
    color: #8b58c1 !important;
}

.custom-grid td {
    padding: 10px;
    border-bottom: 1px solid #eee;
}

.custom-grid tr:nth-child(even) {
    background-color: #e0e0e0;
}

/* Pager Styling */
.pager {
    display: flex;
    justify-content: flex-end;
    flex-wrap: wrap;
    width: 100%;
    padding: 10px;
    gap: 4px;
    box-sizing: border-box;
}

.pager a,
.pager span,
.pager label {
    display: inline-block;
    padding: 4px 8px;
    border-radius: 12px;
    background-color: #f1f1f1;
    color: #000;
    text-decoration: none;
    font-size: 13px;
}

.pager span {
    background-color: #00b386;
    color: white;
    font-weight: bold;
}
/* Make pager container tighter */
.custom-grid .pager {
    margin-top: 0;
    margin-bottom: 0;
    padding: 0;
}
/* Style individual pager items */
.custom-grid .pager a,
.custom-grid .pager span {
    padding: 2px 6px !important;
    margin: 0;
    font-size: 10px;
    height: 24px;
    line-height: 20px;
    border-radius: 12px;
    background-color: #f1f1f1;
    color: #000;
    text-decoration: none;
    display: flex;
    align-items: center;
    justify-content: center;
}

/* Active pager span */
.custom-grid .pager span {
    background-color: #00b386;
    color: white;
    font-weight: bold;
}

/* Reduce padding on td that contains pager */
.custom-grid tr td[colspan] {
    padding-top: 0 !important;
    padding-bottom: 0 !important;
    height: 32px !important;
}

.custom-grid tr td[colspan] {
    padding-top: 0 !important;
    padding-bottom: 0 !important;
}
.custom-grid tbody tr:hover {
    background-color: #d6eaf8 !important;
}
.custom-grid tbody tr:nth-child(even) {
    background-color: #e0e0e0;
}

.custom-grid tbody tr:hover {
    background-color: #d6eaf8 !important;
}
/*.custom-grid td a {
    color: inherit;
    text-decoration: none;
}*/

/* Match hyperlink color on hover */
/*.custom-grid tbody tr:hover a {
    color: white !important;*/ /* Same as the hovered row text color */
    /*text-decoration: underline;
}*/

</style>--%>


<%--</head>--%>
      </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
        <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
   <%--  <script type="text/javascript">
         window.addEventListener('load', function () {
             var header = document.getElementById('mainHeader');
             if (header) {
                 header.className = 'child-header'; // Replaces ALL existing classes
             }
         });
     </script>--%>

<%--<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">--%>
<%-- <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch"  autocomplete="off" oncontextmenu="return false">--%>
<%-- <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%> 
 <br />
 <div class="container-fluid1">
      <div id="accordion1">
         <div class="card">
            
                 <div class="card-header text-center d-flex justify-content-center align-items-center gap-2">
    <span>Payer User Management :</span>
    <a href="NewUser.aspx" id="a_newbranch" class="btn btn-primary btn-sm" style="color: white;">
        Add New User
    </a>
</div>


          
<div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
    <div class="card-body">
      <table width="100%" class="content">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 
<div class="d-flex justify-content-center align-items-center flex-wrap gap-2 my-3">
    <asp:TextBox ID="Textsearch" runat="server" CssClass="form-control small" Style="width: 300px; max-width: 100%;" MaxLength="50" ></asp:TextBox> 
    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary"  OnClick="Btnsearch_Click" />
</div>

 
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
    <asp:GridView ID="GridBranch" runat="server" CssClass="custom-grid display"
    Width="100%" AutoGenerateColumns="False" AllowSorting="True"
    AllowPaging="True" PageSize="10" DataSourceID="ObjectDataSource1"
    OnPageIndexChanging="Gridbranch_PageIndexChanging"
    OnRowDataBound="GridBranch_RowDataBound"
    HeaderStyle-HorizontalAlign="Left" RowStyle-HorizontalAlign="Left"
    AlternatingRowStyle-BackColor="GhostWhite" >
    
    <Columns>
        <asp:HyperLinkField 
            DataTextField="username" 
            HeaderText="User Name" 
            DataNavigateUrlFields="userid"
            SortExpression="username" 
        />

        <asp:BoundField DataField="userid" HeaderText="User ID" SortExpression="userid"/>
        <asp:BoundField HeaderText="Role" DataField="MUHCS_ROLE" SortExpression="userrole" />
        <asp:BoundField HeaderText="Contact Mobile" DataField="Mobile" SortExpression="Mobile" />
        <asp:BoundField HeaderText="Email Id" DataField="EMAIL" SortExpression="EMAIL" />
        <asp:BoundField DataField="ACTIVE" HeaderText="Active" />
        <asp:BoundField DataField="LastLogin" HeaderText="Last Login Time" SortExpression="lastlogindate" />
        <asp:HyperLinkField HeaderText="Trail" Text="View" DataNavigateUrlFields="userid,username" DataNavigateUrlFormatString="UserLoginTrail.aspx?userid={0}&amp;username={1}" Visible="false" />
    </Columns>

    <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />

   <PagerTemplate>
    <div class="pager">
        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
        <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
        Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true"  />
        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
    </div>
</PagerTemplate>

</asp:GridView>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 <asp:asyncPostBackTrigger ControlID="GridBranch" /> 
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
  <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100">
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
        <div class="modal-fullscreen">
            <div class="d-flex justify-content-center align-items-center vh-100">
                <div class="container-wrapper ">
                    <div class="body">
                        <span style="color: white;">Loading...</span>
                        <br />
                        <img src="../imagesNew/loader.gif" height="25" width="25" alt="" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
                        </div>
 </td>
 </tr>
 </table>
 </div>
    </div>
              </div>
 </div>
 </div>
<%-- </form>--%>
          </asp:Content>
<%--</body>
</html>--%>
