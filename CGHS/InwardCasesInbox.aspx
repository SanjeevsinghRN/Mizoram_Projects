<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InwardCasesInbox.aspx.cs" Inherits="CGHS_InwardCasesInbox" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>hConnect: Claims  Management Platform </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

     <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
     function ValidateDate() {
         var dt = document.getElementById('<%=txtFromDate.ClientID %>');
     var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
         if (dt.value.length > 0) {
             if (isDate1(dt.value) == false) {
                 dt.focus();
                 return false;
             }
             if (isDate1(dt1.value) == false) {
                 dt1.focus();
                 return false;
             }
             return date1();
         }
         return true
     }

     function expmisValidate() {
         if (!ValidateDate()) {
             return false;
         }
     }
 </script>
 <script language="javascript" type="text/javascript">
     function date1() {
         if (document.getElementById('<%=txtToDate.ClientID%>').value) {
        var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
    var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
    if (compareDate(date1, date2) == false) {
        document.getElementById('<%=txtToDate.ClientID%>').value="";
    return false;
}
else
{
     return maxdate(181); 
}
}
}
function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 var array1=date1.split("/");
 var array2=date2.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
 var difference = to.getTime() - from.getTime();
 var daysDifference = Math.floor(difference/1000/60/60/24);
 difference -= daysDifference*1000*60*60*24;
 if(daysDifference >= parseInt(maxval,10))
 {
 alert("Difference between From Date and To Date should be  less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
 else
 {
 return true;
 }
}
} 

 </script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
 <script type="text/javascript" language="javascript" id="jscal1x">
     var cal1x = new CalendarPopup("testdiv1");

 </script> 


    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GridDraft.ClientID %>');

            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 50;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function Validatesearch() {
            var IsValid = false;
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }

            if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
            }
            if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
            }
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
            }

            return IsValid;
        }

    </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <table style="width: 100%;">
                <tr>
                    <td colspan="4">
                        <a id="a_ppnhome" href="../PPN/TPA/UI/TPAInbox.aspx" runat="server" class="formbutton" > &nbsp; Home &nbsp; </a> 
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div style="width: 100%;" class="headerContent">Inward Cases</div>
                    </td>
                </tr>
                <tr>
                    <td style="width: 25%;" class="contentbold">
                        <asp:Label ID="Label3" runat="server">Ref No.</asp:Label></td>
                    <td style="width: 25%;">
                        <input id="txtRefNo" type="text" runat="server" style="width: 98%" maxlength="30" /></td>
                    <td style="width: 25%;" class="contentbold">
                        <asp:Label ID="LblSearchH" runat="server">Name</asp:Label></td>
                    <td style="width: 25%;">
                        <input id="txtname" type="text" runat="server" style="width: 98%" maxlength="30" /></td>
                </tr>

                <tr>
                    <td style="width: 25%;" class="contentbold">
                        <asp:Label ID="Label1" runat="server">URN No.</asp:Label></td>
                    <td style="width: 25%;">
                        <input id="txtUrnNo" type="text" runat="server" style="width: 98%" maxlength="22" /></td>
                    <td style="width: 25%;" class="contentbold">
                        <asp:Label ID="Label2" runat="server">Card No.</asp:Label></td>
                    <td style="width: 25%;">
                        <input id="txtCardNo" type="text" runat="server" style="width: 98%" maxlength="30" /></td>
                </tr>

                <tr>
                    <td style="width: 25%;" class="contentbold">Payer Zone</td>
                    <td><asp:DropDownList ID="DDLtpaZone" runat="server" Width="120px" CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged"></asp:DropDownList></td>
                    <td style="width: 25%;" class="contentbold">Hospital</td>
                    <td>
                        <asp:DropDownList ID="ddltpa" runat="server" Width="120px" CssClass="content"></asp:DropDownList>
                    </td>
                </tr>

               <tr>
                 <td class="contentbold" > Duration: From</td>
                 <td>
                 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
                 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ></div>   
                 </td>
                 <td class="contentbold" >To</td>
                 <td>
                 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
                 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>  
                 </td> 
               </tr>


                <tr style="text-align: center">
                    <td colspan="4">
                         <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();" />
                    </td>
                </tr>

                <tr>
                    <td colspan="4">
                        <br />

                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:GridView CssClass="content" ID="GridDraft" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                    CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="REFNO" OnPageIndexChanging="GridDraft_PageIndexChanging">
                                    <Columns>

                                        <asp:BoundField DataField="REFNO" HeaderText="Ref No" SortExpression="REFNO" />
                                        <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient" SortExpression="PATIENT_NAME" />
                                        <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
                                        <asp:BoundField DataField="PAYER_ZONE" HeaderText="Zone" SortExpression="PAYER_ZONE" />
                                        <asp:BoundField DataField="pr_tpaid" HeaderText="Payer Member ID" SortExpression="pr_tpaid" />
                                        <asp:BoundField DataField="CURRENT_STATUS" HeaderText="Status" SortExpression="CURRENT_STATUS">
                                            <ItemStyle ForeColor="RoyalBlue" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CREATEDON1" HeaderText="Inward On" SortExpression="CREATEDON" />
                                        <asp:BoundField DataField="CREATEDBY" HeaderText="Inward By" />                                       
                                    </Columns>
                                    <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" />
                                </asp:GridView>

                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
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
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <br />
    </form>

    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">Searching...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
</body>
</html>
