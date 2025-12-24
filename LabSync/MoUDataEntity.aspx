<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MoUDataEntity.aspx.cs" Inherits="LabSync_MoUDataEntity" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity MoU Management </title>
    <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.6" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../InvoiceDateValidation.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript">
        function ValidateInvoiceData() {
            var IsValid = true;
            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            if (IsValid && dt.value.length < 10) {
                alert("Please Enter MoU Start Date");
                dt.focus();
                IsValid = false;
            }
            if (IsValid && dt1.value.length < 10) {
                alert("Please Enter MoU End Date");
                dt1.focus();
                IsValid = false;
            }
            //  if(!validateInput('BtnUpdateInvData','OnClick'))
            //{
            //      IsValid = false;
            //} 
            if (IsValid && document.getElementById('<%=TxtAgent.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAgent.ClientID%>").value, "Marketing Partner/Agent");
            }
            if (IsValid && document.getElementById('<%=TxtMarketEmail.ClientID%>').value.length > 0) {
                IsValid = echeck(document.getElementById('<%=TxtMarketEmail.ClientID%>').value);
            }
            if (IsValid && document.getElementById('<%=TxtBusinessRemark.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtBusinessRemark.ClientID%>").value, "Remarks");
            }


            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=fileReport.ClientID%>");
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);
            var flag = true;
            for (i = 0; i < 1; i++) {
                if (IsValid && document.getElementById(control[i])) {
                    if (IsValid && document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            return false;
                        }
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            return false;
                        }
                    }
                    //else {
                    //    alert("Please upload file");
                    //    return false;
                    //}
                }
            }
            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                return false;
            }
            if (!IsValid) {
                return false;
            }


            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                if (!date1()) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
        }
        function date1() {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }
            }
        }
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = '';

            Sys.UI.DomElement.setLocation(pnlPopup, 400, 50);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script type="text/javascript" language="JavaScript">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal2x.showNavigationDropdowns();
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv2' || id == 'anchor1x' || id == 'anchor3x')
                document.getElementById('testdiv2').style.display = 'block';
            else
                document.getElementById('testdiv2').style.display = 'none';
        });

    </script>

    <script type="text/javascript" language="JavaScript">
        function validateInput(txtbx, eventname) {
            var FromDate = document.getElementById('<%=txtFromDate.ClientID %>').value;
            var ToDate = document.getElementById('<%=txtToDate.ClientID %>').value;
            var Agent = document.getElementById('<%=TxtAgent.ClientID %>').value;
            var MarketEmail = document.getElementById('<%=TxtMarketEmail.ClientID %>').value;
            var BusinessRemark = document.getElementById('<%=TxtBusinessRemark.ClientID %>').value;
            var str = "<";
            var str1 = "/>";
            var str2 = "--";
            var str3 = ";";
            if ((FromDate.indexOf(str) >= 0) || (FromDate.indexOf(str1) >= 0) || (FromDate.indexOf(str2) >= 0) || (FromDate.indexOf(str3) >= 0)) {
                alert("Please Enter valid From Date Input !!");
                document.getElementById('<%=txtFromDate.ClientID %>').value = "";
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }
            if ((ToDate.indexOf(str) >= 0) || (ToDate.indexOf(str1) >= 0) || (ToDate.indexOf(str2) >= 0) || (ToDate.indexOf(str3) >= 0)) {
                alert("Please Enter valid To Date Input !!");
                document.getElementById('<%=txtToDate.ClientID %>').value = "";
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                return false;
            }
            if ((Agent.indexOf(str) >= 0) || (Agent.indexOf(str1) >= 0) || (Agent.indexOf(str2) >= 0) || (Agent.indexOf(str3) >= 0)) {
                alert("Please Enter valid Agent Input !!");
                document.getElementById('<%=TxtAgent.ClientID %>').value = "";
                document.getElementById('<%=TxtAgent.ClientID %>').focus();
                return false;
            }
            if ((MarketEmail.indexOf(str) >= 0) || (MarketEmail.indexOf(str1) >= 0) || (MarketEmail.indexOf(str2) >= 0) || (MarketEmail.indexOf(str3) >= 0)) {
                alert("Please Enter valid Email Input !!");
                document.getElementById('<%=TxtMarketEmail.ClientID %>').value = "";
                document.getElementById('<%=TxtMarketEmail.ClientID %>').focus();
                return false;
            }

            if ((BusinessRemark.indexOf(str) >= 0) || (BusinessRemark.indexOf(str1) >= 0) || (BusinessRemark.indexOf(str2) >= 0) || (BusinessRemark.indexOf(str3) >= 0)) {
                alert("Please Enter valid Remark Input !!");
                document.getElementById('<%=TxtBusinessRemark.ClientID %>').value = "";
                document.getElementById('<%=TxtBusinessRemark.ClientID %>').focus();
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="form-header" id="myHeader">
            <h6>Entity:<asp:Label ID="LblEntity" runat="server"></asp:Label>
                MoU Management</h6>
        </div>
        <div class="container-fluid" style="overflow: hidden; min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Detail</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <table style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
                                <tr>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table style="width: 100%" class="content" id="TabPlatform" runat="server">
                                                    <tr>
                                                        <td class="form-label small" style="width: 25%">MoU Start Date<sup>*</sup></td>
                                                        <td class="form-label small" style="width: 25%">End Date<sup>*</sup></td>
                                                        <td class="form-label small">Marketing Partner/Agent</td>
                                                        <td class="form-label small">Email Id</td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div class="input-group-row">
                                                                <input id="txtFromDate" runat="server" class="form-control small" style="width: 138px" readonly="readonly" maxlength="10" type="text" enableviewstate="true" />
                                                                <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                            <div id="testdiv2" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                                        </td>
                                                        <td>
                                                            <div class="input-group-row">
                                                                <input id="txtToDate" runat="server" class="form-control small" style="width: 121px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" />
                                                                <a id="anchor3x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                                                <div class="input-group-row">
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="TxtAgent" runat="server" class="form-control small" Width="96%" MaxLength="50"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="form-label small" colspan="2">MoU File Upload <asp:Label ID="lblupl_1" runat="server"></asp:Label>                                                        </td>
                                                        <td class="form-label small" colspan="2">Remarks</td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:FileUpload ID="fileReport" runat="server" CssClass="form-control small" />&nbsp;
                                        <asp:LinkButton ID="LBDownload" OnClick="LBDownload_Click" runat="server" CssClass="btn-link small"></asp:LinkButton>
                                                        </td>
                                                        <td colspan="2">
                                                            <asp:TextBox ID="TxtBusinessRemark" runat="server"  CssClass="form-control small" Width="96%" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="LBLMessage" runat="server" CssClass="form-label small" Width="100%"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <asp:Button ID="BtnUpdateInvData" runat="server" Text="Insert MoU Data" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateInvoiceData()" OnClick="BtnUpdateInvData_Click" />
                                                &nbsp;   
  <asp:Button ID="BtnCancelrenewal" runat="server" Text="Cancel" CssClass="btn btn-primary btn-sm" OnClick="BtnCancelrenewal_Click" />

                                                <br />
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td>

                                                            <asp:GridView CssClass="gridview" ID="GVMOUdata" runat="server" Width="100%" DataKeyNames="MOUFILE,MOUREMARKS1"
                                                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" OnRowDataBound="GVMOUdata_OnRowDataBound"
                                                                CaptionAlign="Left" AllowPaging="false" OnSelectedIndexChanged="GVMOUdata_SelectedIndexChanged" OnRowDeleting="GVMOUdata_OnRowDeleting">
                                                                <Columns>
                                                                    <asp:BoundField DataField="MOU_SDATE" HeaderText="MoU Start date"></asp:BoundField>
                                                                    <asp:BoundField DataField="MOU_ENDDATE" HeaderText="End Date" />
                                                                    <asp:BoundField DataField="PARTNER" HeaderText="Marketing Manager" />
                                                                    <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                                                                    <asp:BoundField DataField="MOUREMARKS" HeaderText="Remarks" />
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lbReport" Text="MoU" OnCommand="lbReport_OnCommand" CommandName='<%# Eval("MOUFILE") %>' runat="server"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowSelectButton="True" SelectText="Update" />
                                                                    <asp:CommandField ShowDeleteButton="True" SelectText="Delete" />
                                                                </Columns>
                                                                <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                            </asp:GridView>

                                                        </td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="BtnUpdateInvData" />
                                                <asp:PostBackTrigger ControlID="LBDownload" />
                                            </Triggers>
                                        </asp:UpdatePanel>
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
                                        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                                            <div class="container">
                                                <div class="header">Checking...</div>
                                                <div class="body">
                                                    <img src="../imagesNew/activity.gif" alt="" />
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <div style="height: 120px;"></div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>


    </form>
</body>
</html>
