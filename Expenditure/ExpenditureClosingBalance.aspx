<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ExpenditureClosingBalance.aspx.cs" Inherits="Expenditure_ExpenditureClosingBalance" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MSHCS.  remedinet.com</title>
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

      <script language="javascript" type="text/javascript">
          function allownumbers(e) {
              var a = e.charCode;
              //if (a == 0) { return; }
              return ((a >= 48 && a <= 57));
          }

          function isNumberKey(e) {
              var charCode = (e.which) ? e.which : e.keyCode;
              if (charCode == 46)
                  return true;
              if (charCode == 9)
                  return true;
              if (charCode > 31 && (charCode < 48 || charCode > 57))
                  return false;
              if (charCode == 17 || charCode == 2)
                  return false;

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
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        
        <table class="content" width="100%" cellspacing="0">
            <tr>
                <td>
                    <a href="ExpenditureInbox.aspx" id="a_expense_report" runat="server" class="formbutton"><span>Home</span></a>
                </td>
            </tr>
        </table>
        <br />
        <table class="content" width="100%" cellspacing="0" runat="server" id="tblEntry">    
            <tr style="display:none">                
                <td class="contentbold">RefNo : <asp:Label ID="lblRefno" runat="server" Text=""></asp:Label></td>
                <td>HistoryId : <asp:Label ID="lblHistoryId" runat="server"></asp:Label></td>                
                <td></td>
                <td></td>
            </tr>
            <tr class="contentBack">
                <td class="contentbold"><asp:Label ID="LblTPAPayer" runat="server" > TPA/Payer <sup>*</sup></asp:Label></td>
                <td ><asp:DropDownList ID="DdlProvider" runat="server" Width="230px" AutoPostBack="True" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" ></asp:DropDownList></td>
                <td>&nbsp;</td>
                <td >&nbsp;</td>
            </tr>
            <tr>                
                <td class="contentbold"><asp:Label ID="lblService" runat="server" Text="Directorate"></asp:Label></td>
                <td><asp:Label ID="txtService" runat="server"></asp:Label></td>                
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold"><asp:Label ID="lblHospital" runat="server" Text="Hospital"></asp:Label></td>
                <td><asp:Label ID="txtHospital" runat="server"></asp:Label></td>
                <td></td>
                <td></td>
            </tr>
            <tr class="contentBack">  
                <td class="contentbold"><asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label></td>
                <td><asp:Label ID="txtDepartment" runat="server"></asp:Label></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold"><asp:Label ID="lblDistrict" runat="server" Text="District"></asp:Label></td>
                <td><asp:Label ID="txtDistrict" runat="server"></asp:Label></td>
                <td></td>
                <td></td>
            </tr>

            <tr>  
                <td class="contentbold">Closing Balance As On:<sup>*</sup></td>
                <td>
                    <input style="width: 100px" id="txtClosingBalanceDate" type="text" maxlength="10" runat="server" enableviewstate="true" value="" readonly="readonly" />
                    <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtClosingBalanceDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" style="display:none" /></a>
                    <div style="visibility: hidden; position: absolute; background-color: #f8f8ff" id="testdiv2" ondeactivate="date1()"></div>
                </td>                    
                 <td></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold">Total Closing Balance in Rs:<sup>*</sup></td>
                <td><asp:TextBox ID="txtClosingBalanceAmount" runat="server" Width="100px"></asp:TextBox></td> 
                <td></td>
                <td></td>
            </tr>

            <tr style="display:none">
                <td class="contentField" style="width: 25%">Remarks:</td>
                <td colspan="3">
                    <asp:TextBox ID="txtClosingBalanceRemarks" runat="server" MaxLength="1000" TextMode="MultiLine" Rows="4" Columns="80"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td class="contentField" style="width: 25%">Total Number of Account :</td>
                <td>
                    <asp:DropDownList ID="ddlNoofAccounts" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlNoofAccounts_SelectedIndexChanged">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="1">1</asp:ListItem>
                        <asp:ListItem Value="2">2</asp:ListItem>
                        <asp:ListItem Value="3">3</asp:ListItem>
                        <asp:ListItem Value="4">4</asp:ListItem>
                        <asp:ListItem Value="5">5</asp:ListItem>
                     </asp:DropDownList>
                </td>
                <td></td>
                <td></td>
            </tr>

            <tr>
                <td colspan="4" align="center">
                    <table style="width:100%" class="content">
                        <tr class="headerContent1">
                            <td style="width:4%"> S.No<sup>*</sup></td>
                            <td style="width:11%"> Bank Name<sup>*</sup></td>
                            <td style="width:11%"> IFSC Code<sup>*</sup></td>
                            <td style="width:11%"> Account Type<sup>*</sup></td>
                            <td style="width:11%"> Account No.<sup>*</sup></td>
                            <td style="width:11%"> Account Holder Name<sup>*</sup></td>
                            <td style="width:11%"> Purpose<sup>*</sup></td>
                            <td style="width:11%"> Bank Balance<sup>*</sup></td>
                            <td style="width:11%"> Upload option for Bank passbook front page and account balance<sup>*</sup></td>
                        </tr>
                        <tr id="tr_account1" runat="server">
                            <td><asp:Label ID="lblRowNo1" runat="server" Text="1"></asp:Label></td>
                            <td><asp:DropDownList ID="DdlBank1" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtIFSC1" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:DropDownList ID="DdlAcctype1" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtAcNo1" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:TextBox ID="TxtBeneficiary1" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
                            <td><asp:DropDownList ID="ddlAccPurpose1" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtAccBalance1" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:FileUpload ID="FileUpload1" runat="server" />
                                <asp:LinkButton ID="linkButton1" runat="server" CssClass="bluecontentbold" OnClick="LbDocumentDownload_Click" />
                            </td>
                            <td></td>
                        </tr>
                        <tr id="tr_account2" runat="server">
                            <td><asp:Label ID="lblRowNo2" runat="server" Text="2"></asp:Label></td>
                            <td><asp:DropDownList ID="DdlBank2" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtIFSC2" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:DropDownList ID="DdlAcctype2" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtAcNo2" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:TextBox ID="TxtBeneficiary2" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
                            <td><asp:DropDownList ID="ddlAccPurpose2" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtAccBalance2" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:FileUpload ID="FileUpload2" runat="server" />
                                <asp:LinkButton ID="linkButton2" runat="server" CssClass="bluecontentbold" OnClick="LbDocumentDownload_Click" />
                            </td>
                            <td></td>
                        </tr>
                        <tr id="tr_account3" runat="server">
                            <td><asp:Label ID="lblRowNo3" runat="server" Text="3"></asp:Label></td>
                            <td><asp:DropDownList ID="DdlBank3" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtIFSC3" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:DropDownList ID="DdlAcctype3" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtAcNo3" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:TextBox ID="TxtBeneficiary3" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
                            <td><asp:DropDownList ID="ddlAccPurpose3" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtAccBalance3" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:FileUpload ID="FileUpload3" runat="server" />
                                <asp:LinkButton ID="linkButton3" runat="server" CssClass="bluecontentbold" />
                            </td>
                            <td></td>
                        </tr>
                        <tr id="tr_account4" runat="server">
                            <td><asp:Label ID="lblRowNo4" runat="server" Text="4"></asp:Label></td>
                            <td><asp:DropDownList ID="DdlBank4" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtIFSC4" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:DropDownList ID="DdlAcctype4" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtAcNo4" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:TextBox ID="TxtBeneficiary4" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
                            <td><asp:DropDownList ID="ddlAccPurpose4" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtAccBalance4" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:FileUpload ID="FileUpload4" runat="server" />
                                <asp:LinkButton ID="linkButton4" runat="server" CssClass="bluecontentbold" />
                            </td>
                            <td></td>
                        </tr>
                        <tr id="tr_account5" runat="server">
                            <td><asp:Label ID="lblRowNo5" runat="server" Text="5"></asp:Label></td>
                            <td><asp:DropDownList ID="DdlBank5" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtIFSC5" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:DropDownList ID="DdlAcctype5" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="TxtAcNo5" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:TextBox ID="TxtBeneficiary5" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
                            <td><asp:DropDownList ID="ddlAccPurpose5" runat="server" CssClass="content" Width="97%"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtAccBalance5" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
                            <td><asp:FileUpload ID="FileUpload5" runat="server" />
                                <asp:LinkButton ID="linkButton5" runat="server" CssClass="bluecontentbold" />
                            </td>
                            <td></td>
                        </tr>
                    </table>
                    </td>
            </tr>


            <tr  class="contentBack">
                 <td class="contentbold" style="width: 25%" colspan="4">
                     Note: If more than one account maintained for CMCHIS fund, passbook balance page and front page of all passbooks joined in one pdf should be uploaded. Also closing balance is sum of all CMCHIS bank account balances.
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
                </td>
            </tr>
            </table>

            <table class="content" width="100%" cellspacing="0" runat="server" id="tblGrid">  
            <tr>
                <td colspan="4" class="headerContent1">    
                    Closing Balance Account Details
                </td>
            </tr>
            <tr>
                <td colspan="4">                    

                    <asp:GridView CssClass="content" ID="GV_Updatedate" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left"
                        AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnRowCommand="GV_Updatedate_RowCommand"
                        OnRowDataBound="GV_Updatedate_RowDataBound" DataKeyNames="REFNO,HID">
                        <Columns>

                            <asp:HyperLinkField DataTextField="ClosingBalance_DATE1" HeaderText="Closing Balance Date" DataNavigateUrlFields="REFNO"
                                DataNavigateUrlFormatString="ExpenditureClosingBalance.aspx?refno={0}" SortExpression="ClosingBalance_DATE" />

                           <%-- <asp:BoundField DataField="ClosingBalance_Amount" HeaderText="Total Closing Balance" />
                            <asp:BoundField DataField="CLOSINGBALANCE_NO_OF_ACCOUNT" HeaderText="Total No of Accounts" />--%>

                            <asp:BoundField DataField="ACCNO" HeaderText="Account No" />
                            <asp:BoundField DataField="ACCHOLDERNAME" HeaderText="Account Holder Name" />
                            <asp:BoundField DataField="BANKBALANCE" HeaderText="Bank Balance" />


                            <asp:BoundField DataField="CREATED_BY" HeaderText="Updated By" />
                            <asp:BoundField DataField="CREATED_DATE1" HeaderText="Updated On" />
                        </Columns>
                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                    </asp:GridView>
             </td>
            </tr>
         </table>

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
                
    </form>
</body>
</html>
