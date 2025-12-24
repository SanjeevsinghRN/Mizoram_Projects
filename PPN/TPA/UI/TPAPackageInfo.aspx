<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPAPackageInfo.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">
function validate_checkbox(rdo)
{
 all=document.getElementsByTagName("input");
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 { 
 if(all[i].checked==true)
 {
 count++;
 }
 }
 }
 if(count>1)
 {
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 all[i].checked=false; 
 } 
 }
 }
 if(count!=0)
 {
 rdo.checked=true;
 } 
} 
var rowindex=0;
function PkgSelectedOrNot()
{
 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 { 
 count++;
 if(all[i].checked==true)
 { 
 flag=true;
 break;
 }
 }
 } 
 if(!flag)
 { 
 alert("Please Select a Provider/Package");
 return false;
 }
 else
 {rowindex=count;
    return true;
 }
}

function PkgRemoveConfirm()
{
    if(PkgSelectedOrNot())
    {    
        if(confirm('Are You Sure to Remove Package?'))
        {
            return true;
        }
        else
        {
        return false;
        }
    }
    else
    {
        return false;
    }
}

function ShowPopup()
 {
 if(PkgSelectedOrNot())
    {
   var gridViewId = '<%=GridViewUploadPaymentFileListing.ClientID%>';
   var gridViewCtl = document.getElementById(gridViewId);   
   if(gridViewCtl.rows[rowindex].cells[1].innerText)
   {
   document.getElementById('<%=LblProvider.ClientID%>').innerHTML=gridViewCtl.rows[rowindex].cells[1].innerText;
   }
   else
   {
   document.getElementById('<%=LblProvider.ClientID%>').innerHTML=gridViewCtl.rows[rowindex].cells[1].textContent;
   }    
 
   document.getElementById('<%=DDLGrade.ClientID%>').value=gridViewCtl.rows[rowindex].cells[3].innerHTML;
  
   $find('MPE1').show(); 
   return false;
   }
 else
    {
        return false;
    }
 }
 function Validatesearch()
{
     //return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));

     var IsValid = true;
     if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
         alert("Please Enter min 3 characters");
         document.getElementById('<%=Textsearch.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
    }
    return IsValid;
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
<table  style="width:100%" autocomplete="off" oncontextmenu="return false">
<tr>
 <td class="gridheader">
 Package Rates</td>
 </tr> 
 <tr id="tr_search" runat="server">
 <td align="center"> <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click"  OnClientClick="return Validatesearch();"/>
 <br /> 
  <br /> 
</td>
 </tr>
 <tr>
 <td class="content" align="center">
 
 <asp:Button id="BTNunPaid" runat="server" CssClass="formbutton" Text="View Package Rate" OnClick="BTNunPaid_ServerClick"/> &nbsp;
 <asp:Button id="BTNRemove" runat="server" CssClass="formbutton" Text="Remove Package" OnClick="BTNRemove_ServerClick"/> &nbsp;
<%-- <asp:Button id="BtnGrade" runat="server" CssClass="formbutton" Text="Update Grade" OnClientClick="return ShowPopup();" />--%>
  <br /> 
  </td>
  </tr> 
<tr>
<td >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" AllowPaging="True" AllowSorting="True"
 AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left" OnRowDataBound="GridViewUploadPaymentFileListing_RowDataBound"
 CssClass="content" HorizontalAlign="Left"  Width="100%" PageSize="20" DataKeyNames="hospcode,HOSPNAME,GRADE" OnPageIndexChanging="GridViewUploadPaymentFileListing_OnPageIndexChanging">
 <Columns>
 <asp:TemplateField HeaderText="select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
 
 </ItemTemplate>
 <HeaderTemplate>
 </HeaderTemplate>
 <ItemStyle HorizontalAlign="Center"/>
 <HeaderStyle HorizontalAlign="Center" Width="25px"/>
 </asp:TemplateField>
 <asp:HyperLinkField DataNavigateUrlFields="HOSPCODE,HOSPNAME,GRADE" DataTextField="HOSPNAME" HeaderText="Provider Name/Package" DataNavigateUrlFormatString="TPAPackageFileData.aspx?Providercode={0}&amp;Providername={1}&amp;Grade={2}" SortExpression="HOSPNAME"/> 
 <asp:BoundField HeaderText="HospCode" DataField="hospcode" SortExpression="hospcode"/>
 <asp:BoundField HeaderText="Payer Grade" DataField="GRADE" SortExpression="GRADE"/>
 <asp:BoundField HeaderText="Location" DataField="LOC" SortExpression="LOC"/> 
 </Columns>
 
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite"  />
 </asp:GridView>
 </contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="BTNunPaid" /> 
 <asp:AsyncPostBackTrigger ControlID="BTNRemove" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnUpdateGrade" />   
</Triggers> 
 </asp:UpdatePanel> 
</td></tr>
</table>

<asp:Panel ID="PanelGrade" runat="server" Style="display: none; width:600px;" CssClass="modalPopup"> 
 <div class="headerContent1"> 
 Update Grade
 </div> 
 <table class="content" style="width:100%">
 <tr>
 <td class="contentField" style="width:20%">Provider Name</td>
 <td style="width:40%">
 <asp:Label runat="server" ID="LblProvider"></asp:Label>
 </td> 
 <td class="contentField" style="width:20%">Grade</td>
 <td style="width:20%"><asp:DropDownList ID="DDLGrade" runat="server">
<%-- <asp:ListItem>A</asp:ListItem>
 <asp:ListItem>B</asp:ListItem>
 <asp:ListItem>C</asp:ListItem>
 <asp:ListItem>D</asp:ListItem>--%>
 </asp:DropDownList></td>
 </tr>
 </table> 
 <br />
 <input type="hidden" id="Hidden1" runat="server" />
<div style="text-align: center;"> 
 <asp:Button Text="Update" runat="server" ID="BtnUpdateGrade" CssClass="formbutton" OnClientClick="return ValidateFieldDoc();" OnClick="BtnUpdateGrade_Click"  /> &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MPE1" RepositionMode="None" X="250" Y="250"
 PopupControlID="PanelGrade" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelGrade" /> 

</asp:Content>

