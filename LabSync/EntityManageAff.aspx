<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityManageAff.aspx.cs" Inherits="LabSync_EntityManageAff" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Branch Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>--%>

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityManageAff.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="LabSync_EntityManageAff" Title="MUCHS" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
<%--<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 
 pnlPopup.style.display = 'none';
 } 
function SelectAllCheckboxes(spanChk){
 
 var oItem = spanChk.children;
 var theBox= (spanChk.type=="checkbox") ? 
 spanChk : spanChk.children.item[0];
 xState=theBox.checked;
 elm=theBox.form.elements;

 for(i=0;i<elm.length;i++)
 if(elm[i].type=="checkbox" && 
 elm[i].id!=theBox.id)
 {
 
 if(elm[i].checked!=xState)
 elm[i].click();
 
 }
 }
 
 function ValidateFields()
 {
 document.getElementById('<%=Lblmsg.ClientID%>').style.display='none';
 setTimeout("document.getElementById('<%=Updatebtn.ClientID%>').style.display=''",10000);
 document.getElementById('<%=Lblmsg.ClientID%>').style.display='none';
 setTimeout("document.getElementById('<%=Updatebtn.ClientID%>').style.display=''",10000);
 return true;
 }
 
 </script>--%>
    <script type="text/javascript" language="javascript">
        function showMessage(message) {
            //alert(message);
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            setTimeout(function () {
                $('.modal-backdrop').remove();
                var modal = new bootstrap.Modal(document.getElementById('alertModal'));
                modal.show();
            }, 200);

            return false;
        }
        function HideMessage() {
            // Hide the modal
            $('#alertModal').modal('hide');
        }
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = '';
        var x = 400;
        var y = document.body.scrollHeight - 100;

        Sys.UI.DomElement.setLocation(pnlPopup, x, y);
    }
    function onUpdated() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

    </script>
    

     </asp:Content>
<%--</head>--%>
<%--<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server" >--%>
 <asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
              <br />
<div class="container-fluid1">
     <div id="accordion1">
          <div class="card">
<%-- <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> --%>
                  <div class="card-header text-center d-flex justify-content-center align-items-center gap-2">
  <span>Entity Affiliation Management </span>
<%-- <a href="NewUser.aspx" id="a_newbranch" runat="server" class="btn btn-primary btn-sm" onclick="return openOrReuseTab('NewUser.aspx');">Add New User</a>--%>

</div>
          <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
<div class="card-body">
    <table width="100%" class="content">
 <tr>
 <td> 
     <br />
     <div class="d-flex justify-content-center align-items-center flex-wrap gap-2 my-3">
    <asp:TextBox ID="Textsearch" runat="server" CssClass="form-control small" Style="width: 300px; max-width: 100%;" MaxLength="50" ></asp:TextBox> 
    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary"  OnClick="Btnsearch_Click" />
</div>
 <%--<div style="width:100%;" class="headerContent">Entity Affiliation Management 
  </div>--%>
      
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" /> 
 <asp:GridView CssClass="custom-grid display" ID="GridAff" runat="server" Width="100%" PageSize="10"
    OnPageIndexChanging="GridAff_PageIndexChanging" EnableViewState="true"
    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Center"
    CaptionAlign="Left" AllowPaging="true" DataKeyNames="ENTITYCODE,ENTITYNAME,AFFILIATED,REASON"
    OnRowDataBound="GridAff_OnRowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
    <Columns>

       
        <asp:TemplateField Visible="false">
            <HeaderTemplate>
                <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);" type="checkbox" />
            </HeaderTemplate>
            <ItemTemplate>
                <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" />
            </ItemTemplate>
            <ItemStyle Width="0%" />
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Sr.#">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
            <ItemStyle Width="5%" />
        </asp:TemplateField>

       
        <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name">
            <ItemStyle Width="30%" />
        </asp:BoundField>

       
        <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code">
            <ItemStyle Width="20%" />
        </asp:BoundField>

       
        <asp:TemplateField HeaderText="Deaffiliation Reason">
            <ItemTemplate>
                <asp:DropDownList ID="ddlReason" runat="server" AppendDataBoundItems="true" CssClass="form-select form-select-sm">
                    <asp:ListItem Text="Select" Value="0" />
                    <asp:ListItem Text="Opt-out" Value="1" />
                    <asp:ListItem Text="De-empanelment" Value="2" />
                    <asp:ListItem Text="Suspend" Value="3" />
                </asp:DropDownList>
            </ItemTemplate>
            <ItemStyle Width="30%" />
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Update">
            <ItemTemplate>
                <asp:LinkButton runat="server" ID="UpdateView" CssClass="btn btn-primary btn-sm" OnClick="Update_Click">Update</asp:LinkButton>
            </ItemTemplate>
            <ItemStyle Width="15%" HorizontalAlign="Center" />
        </asp:TemplateField>

      
        <asp:BoundField DataField="REASON" HeaderText="Deaff_Reason" Visible="false" />

    </Columns>

   
    <PagerTemplate>
        <div class="pager">
            <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
            <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
            <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
                Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
            <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true" />
            <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
        </div>
    </PagerTemplate>
</asp:GridView>

 </contenttemplate>

 </asp:UpdatePanel> 
 
 

 <br />  
 </td> </tr>
  <tr> <td>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg1" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="Updatebtn" /> 
 </Triggers>
 </asp:UpdatePanel>  
 <br />
 <asp:Button ID="Updatebtn" runat="server" Text="Update"  Width="120px" CssClass="formbutton" OnClientClick="ValidateFields();" OnClick="Updatebtn_Click" Visible="false"/>
 <br />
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
 <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100">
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
        </div>

       <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
     <ContentTemplate>
         <div class="modal fade" id="alertModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
             <div class="modal-dialog modal-dialog-centered" role="document">
                 <!-- Notice modal-dialog-centered -->
                 <div class="modal-content">
                     <div class="modal-header">
                         <h5 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">
                             <b>Message</b>
                         </h5>
                         <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                     </div>
                     <div class="modal-body">
                         <div id="Div_AlertSuccess" runat="server" class="alert alert-success"></div>
                         <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                             <strong>Info!</strong> Indicates a neutral informative change or action.
                         </div>
                         <div id="Div_AlertWarning" runat="server" class="alert alert-warning"></div>
                         <div id="Div_AlertDanger" runat="server" class="alert alert-danger"></div>
                         <div id="divmessage" runat="server" style="display: none;">
                             <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                             <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                         </div>
                     </div>
                     <div class="modal-footer">
                         <input type="hidden" id="hidPayer" runat="server" />
                     </div>
                 </div>
             </div>
         </div>
     </ContentTemplate>
     <Triggers>
     </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
 </table>
 </div>
 </div>
         </div>
         </div>
</div>
         <style>
        .custom-grid td,
.custom-grid th {
    padding: 6px 10px !important;
    vertical-align: middle;
    line-height: 1.2;
}

.custom-grid .form-select,
.custom-grid .btn {
    padding-top: 2px !important;
    padding-bottom: 2px !important;
    height: auto !important;
    font-size: 0.875rem;
    line-height: 1.2;
}
.form-select.small {
    padding: 2px 8px;
    font-size: 1.3rem; /* Slightly larger font */
    height: auto;
    line-height: 1.3;
}
.custom-grid {
    width: 100%;
    table-layout: fixed; /* important for equal width columns */
    border-collapse: collapse;
    font-size: 14px;
}

    .custom-grid th,
    .custom-grid td {
        padding: 10px;
        text-align: center;
        vertical-align: middle;
        word-wrap: break-word;
    }

    .custom-grid th {
        background-color: #f8f9fa;
        font-weight: bold;
    }

    .custom-grid tr:nth-child(even) {
        background-color: #f9f9f9;
    }

    .custom-grid .form-select-sm {
        font-size: 14px;
        padding: 4px 8px;
    }

    </style>
          </asp:Content>
 <%--</form>
</body>
</html>--%>
