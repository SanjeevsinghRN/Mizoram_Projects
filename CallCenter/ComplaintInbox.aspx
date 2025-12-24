<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ComplaintInbox.aspx.cs" Inherits="CallCenter_ComplaintInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <link href="../Content/Custom.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.2/css/all.min.css">

    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");


        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }


        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        function FinalValidation() {





            if (document.getElementById('<%=txtComplainNo.ClientID%>').value.length > 0 && document.getElementById('<%=txtComplainNo.ClientID%>').value.length < 3) {
                alert('Please Enter Complaint No. Minimum 3 Characters !!');
                document.getElementById('<%=txtComplainNo.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtComplainName.ClientID%>').value.length > 0 && document.getElementById('<%=txtComplainName.ClientID%>').value.length < 3) {
                alert('Please Enter Complaint Name Minimum 3 Characters !!');
                document.getElementById('<%=txtComplainName.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtMobile.ClientID%>').value.length > 0 && document.getElementById('<%=txtMobile.ClientID%>').value.length < 3) {
                alert('Please Enter Mobile No. in 10 digits !!');
                document.getElementById('<%=txtMobile.ClientID %>').focus();
                return false;
            }
           <%-- if (document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0 && document.getElementById('<%=txtPatientName.ClientID%>').value.length < 3) {
                alert('Please Enter Patient Name Minimum 3 Characters !!');
                document.getElementById('<%=txtPatientName.ClientID %>').focus();
                return false;
            }--%>

            if (document.getElementById('<%=txtMobile.ClientID %>').value.length > 3) {
                var numbers = /^[0-9]+$/;
                if (document.getElementById('<%=txtMobile.ClientID%>').value.match(numbers)) { }
                else {
                    alert('Please Enter Mobile No. in Numbers !!');
                    document.getElementById('<%=txtMobile.ClientID %>').focus();
                    return false;
                }
            }

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">

    <div class="card">

        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
            <div class="card-body">
                <asp:Label ID="lblUser" Visible="false" runat="server" Font-Bold="False"></asp:Label>
                <div class="row">
                   
                    <div class="col-sm-3">
                        <label for="txtComplainNo" class="form-label small">UGN</label>
                        <asp:TextBox ID="txtComplainNo" MaxLength="30" runat="server" CssClass="form-control small"></asp:TextBox>

                    </div>
                    <div class="col-sm-3">
                        <label for="txtComplainName" class="form-label small">Name</label>
                        <asp:TextBox ID="txtComplainName" MaxLength="150" runat="server" CssClass="form-control small"></asp:TextBox>

                    </div>
                    <div class="col-sm-3">
                        <label for="txtMobile" class="form-label small">Mobile No</label>
                        <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>

                    </div>
                    <div class="col-sm-3">

                        <asp:LinkButton ID="BtnSearch" runat="server" CssClass="btn btn-primary btn-sm"
                            OnClientClick="return FinalValidation('Submit');" Text="Search"
                            OnClick="BtnSearch_Click" Style="margin-top: 23px;">
                        </asp:LinkButton>

                    </div>
                  
                </div>

            </div>

            <div class="row">
                <div class="col-sm-12">
                    <asp:Button runat="server" Text="Pending" CssClass="btn btn-primary btn-sm" ID="btnUnprocessed" OnClick="btnUnprocessed_Click" />
                    <asp:Button runat="server" Text="Closed" CssClass="btn btn-primary btn-sm" ID="btnProcessed" OnClick="btnProcessed_Click" />
                    <asp:Button runat="server" Text="All" CssClass="btn btn-primary btn-sm" ID="btnAll" OnClick="btnAll_Click" />
                </div>
            </div>

            <div class="row">


                <asp:GridView ID="dgrdsearch" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                    AutoGenerateColumns="False" AllowPaging="true" PageSize="8"
                    OnPageIndexChanging="dgrdsearch_PageIndexChanging"
                    DataKeyNames="TPA,userrole,HOSPNAME,ESCALATED_TO,COMPLAIN_STATUS,MOBILENO ,
                 Last_COMPLAINT_DATE,FIRST_COMPLAINT_DATE, SOURCECOMPLAINT,COMPLAINT_TYPE,CALL_REGARDING,
                 COMPLAINANT_NAME,REFNO,DISTRICT"
                    GridLines="Horizontal" CssClass="gridView">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>Sr No.</HeaderTemplate>
                            <ItemTemplate><%# (Container.DataItemIndex + 1) + "." %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="UGN" SortExpression="REFNO">
                            <ItemTemplate>
                                <a href='ComplaintHistory.aspx?REFNO=<%# Eval("REFNO") %>' target="_blank">
                                    <%# Eval("REFNO") %>
                                </a>
                            </ItemTemplate>
                            <ItemStyle Font-Size="16px" />
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Name">
                            <ItemTemplate>
                                <asp:Label ID="lblComplainantName" runat="server" Text='<%# Eval("COMPLAINANT_NAME") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Type">
                            <ItemTemplate>
                                <asp:Label ID="lblCallRegarding" runat="server" Text='<%# Eval("CALL_REGARDING") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Registration">
                            <ItemTemplate>
                                <asp:Label ID="lblFirstComplaintDate" runat="server"
                                    Text='<%# Eval("FIRST_COMPLAINT_DATE") != DBNull.Value && Eval("FIRST_COMPLAINT_DATE") != null 
                     ? Convert.ToDateTime(Eval("FIRST_COMPLAINT_DATE")).ToString("dd/MM/yyyy") 
                     : "" %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Closure date ">
                            <ItemTemplate>
                                <asp:Label ID="lblClosedComplaintDate" runat="server"
                                    Text='<%# Eval("FIRST_COMPLAINT_DATE") != DBNull.Value && Eval("Last_COMPLAINT_DATE") != null 
                     ? Convert.ToDateTime(Eval("Last_COMPLAINT_DATE")).ToString("dd/MM/yyyy") 
                     : "" %>'> </asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mobile No">
                            <ItemTemplate>
                                <asp:Label ID="lblMobileNo" runat="server" Text='<%# Eval("MOBILENO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lblComplaintStatus" runat="server" Text='<%# Eval("COMPLAIN_STATUS") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="District">
                            <ItemTemplate>
                                <asp:Label ID="lblComplaintStatus" runat="server" Text='<%# Eval("DISTRICT") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Escalated To">
                            <ItemTemplate>
                                <asp:Label ID="lblEscalatedTo" runat="server" Text='<%# Eval("ESCALATED_TO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <HeaderStyle CssClass="form-label small" />
                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                </asp:GridView>


                <asp:Label ID="LblMsg" runat="server" CssClass="form-label small"></asp:Label>

            </div>
        </div>
    </div>

    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">
                Checking...
            </div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
