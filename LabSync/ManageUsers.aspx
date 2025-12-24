<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageUsers.aspx.cs" Inherits="LabSync_ManageUsers"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> User Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageUsers.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="LabSync_ManageUsers" Title="MSHCS" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
 
function Validatesearch()
{
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length < 3) {
        alert("Please enter search input of atleast 3 characters");
        return false;
    }
    //return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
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
   <script type="text/javascript">
       window.onload = function () {
           var textbox = document.getElementById('<%= Textsearch.ClientID %>');
           if (textbox) {
               textbox.setAttribute("type", "search");
               textbox.setAttribute("autocomplete", "off");
           }
       };
   </script>

     </asp:Content>
<%--</head>--%>
     <asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
<%--<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}"">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> --%>
 
          <br />
 <div class="container-fluid1">
      <div id="accordion1">
         <div class="card">
            
                 <div class="card-header text-center d-flex justify-content-center align-items-center gap-2">
  <span>Provider User Management :</span>
  <a href="NewUser.aspx" id="a_newbranch" class="btn btn-primary btn-sm" style="color: white;" runat="server">
     Add New User
 </a>

</div>
             <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
    <div class="card-body">
        <table width="100%" class="content">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 
<div class="d-flex justify-content-center align-items-center flex-wrap gap-2 my-3">
    <asp:TextBox ID="Textsearch" runat="server" CssClass="form-control small"
    Style="width: 300px; max-width: 100%;" MaxLength="50" 
    autocomplete="off"       ></asp:TextBox>

    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
<asp:Button ID="btnDownload" runat="server" Text="Download" CssClass="btn btn-outline-success" OnClick="btnDownload_Click"/>
</div>

 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="custom-grid display" ID="GridUser" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" OnRowDataBound="GridUser_RowDataBound"
     AlternatingRowStyle-BackColor="GhostWhite" >
 <Columns>
  <asp:HyperLinkField DataTextField="username" HeaderText="User Name" DataNavigateUrlFields="userid"
  SortExpression="username" />
  <asp:BoundField DataField="userid" HeaderText="User ID" SortExpression="userid"/>
  <asp:BoundField HeaderText="Role" DataField="MUHCS_ROLE" SortExpression="userrole" />
  <asp:BoundField HeaderText="Entity Name" DataField="ENTITYNAME" SortExpression="ENTITYNAME" />
  <asp:BoundField DataField="ENTITYTYPE_DISPLAY" HeaderText="Entity Type" SortExpression="ENTITYTYPE_DISPLAY" />
   <asp:BoundField HeaderText="Contact Mobile" DataField="PHONE2" SortExpression="PHONE2" />
    <asp:BoundField HeaderText="Email Id" DataField="EMAIL" SortExpression="EMAIL" />
  <asp:BoundField DataField="ACTIVE" HeaderText="Active"> </asp:BoundField>
   <asp:BoundField DataField="LASTLOGINDATE" HeaderText="Last Login Time" SortExpression="LASTLOGINDATE1" />
  <asp:HyperLinkField HeaderText="Trail"  Text="View" DataNavigateUrlFields="userid,username" DataNavigateUrlFormatString="UserLoginTrail.aspx?userid={0}&amp;username={1}" visible="false" />
 
  </Columns>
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
                        <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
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
          </asp:Content>
 <%--</form>
</body>
</html>--%>
