<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ComplaintHistory.aspx.cs" Inherits="CallCenter_ComplaintHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min-custom.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");


        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div class="container-fluid card">
        <asp:Label ID="lblUser" runat="server" Visible="false" Font-Bold="False"></asp:Label>
        <div class="card-header">
            <div class="col-sm-12"><a>Register Grievance History</a></div>
        </div>
        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
            <div class="card-body">
                <div class="row">
                    <div class="col-sm-12">
                        <asp:GridView ID="HistoryGridView" runat="server" CssClass="gridView" AutoGenerateColumns="False">
                            <Columns>
                                <asp:HyperLinkField DataTextField="HISTORYID" DataNavigateUrlFields="HISTORYID,REFNO"
                                    DataNavigateUrlFormatString="ComplaintHistory.aspx?REFNO={1}&amp;historyid={0}"
                                    HeaderText="History Id" ControlStyle-CssClass="center">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:HyperLinkField>
                                <asp:BoundField ControlStyle-CssClass="form-label small" DataField="COMPLAIN_STATUS" HeaderText="Status" />
                              <asp:BoundField ControlStyle-CssClass="form-label small" DataField="ESCALATED_TO" HeaderText="Escalated To" />
                                <asp:TemplateField HeaderText="Processed Time">
                                    <ItemTemplate>
                                        <%# Convert.ToDateTime(Eval("COMPLAINT_DATE")).ToString("dd/MM/yyyy") %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="card-header">
                    <div class="col-sm-12"><a>User Details</a></div>
                </div>
                <div class="row">
                    <div class="col-sm-3">
                        <label for="txtName" class="form-label small">Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small"></asp:TextBox>
                    </div>

                    <div class="col-sm-3">
                        <label for="txtEmailid" class="form-label small">Email</label>
                        <asp:TextBox ID="txtEmailid" TextMode="Email" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label for="txtMob" class="form-label small">Mobile</label>
                        <asp:TextBox ID="txtMob" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label runat="server" for="txtugn" class="form-label small">UGN</label>
                        <asp:TextBox ID="txtugn" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>

                    </div>
                </div>

                <div class="row">
                    <div class="col-sm-3">
                        <label for="txtGrievanceAgainst" class="form-label small">Grievance Against</label>
                        <asp:TextBox ID="txtGrievanceAgainst" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label for="txtGender" class="form-label small">Gender</label>
                        <asp:TextBox ID="txtGender" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                    </div>

                    <div class="col-sm-3">
                        <label for="txtState" class="form-label small">State</label>
                        <asp:TextBox ID="txtState" runat="server" CssClass="form-control small"></asp:TextBox>
                        <%-- <label for="txtComplainant" class="form-label small">Complainant Name</label>
                        <asp:TextBox ID="txtComplainant" runat="server" CssClass="form-control small"></asp:TextBox>--%>
                    </div>
                    <div class="col-sm-3">
                        <label for="txtDOB" class="form-label small">D.O.B</label>
                        <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control small" Width="90%"></asp:TextBox>
                    </div>
                </div>


                <div class="row">

                    <div class="col-sm-3">
                        <label for="ddlNature" class="form-label small">Nature of Complaint</label>
                         <asp:DropDownList ID="ddlNature" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label for="ddlDistrict" class="form-label small">District</label>
                         <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label for="ddlGrievanceby" class="form-label small me-2">Grievance By</label>
                        <asp:TextBox ID="txtGrievanceby" runat="server" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label for="ddlPriority" class="form-label small">Priority</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" Enabled="false" CssClass="form-select small">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="HIGH">HIGH</asp:ListItem>
                            <asp:ListItem Value="MEDIAM">MEDIAM</asp:ListItem>
                            <asp:ListItem Value="LOW">LOW</asp:ListItem>

                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">

                    <div class="col-sm-3">
                        <label for="txtMuchspmjay" class="form-label small">MUCHS_PMJAY</label>
                        <asp:TextBox ID="txtMuchspmjay" runat="server" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label for="txtHospital" class="form-label small">Hospital</label>
                        <asp:TextBox ID="txtHospital" runat="server" CssClass="form-control small"></asp:TextBox>
                    </div>
                    <div class="col-sm-6">
                        <label for="txtIssuedetails" class="form-label small">Complaint Discription <sup style="color: red">*</sup></label>
                        <asp:TextBox ID="txtIssuedetails" runat="server" TextMode="MultiLine" MaxLength="2000" Rows="3" CssClass="form-control small"></asp:TextBox>
                    </div>
                </div>

                
                 <div class="card-header">
                    <div class="col-sm-12"><a>Action Taken</a></div>
                </div>
                <div class="row">                    
                    <div class="col-sm-6" runat="server" visible="false" id="divsgnotaken">
                         <label for="txtsgnoaction" class="form-label small">SGNO Remark</label>
                        <asp:TextBox ID="txtsgnoaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                    </div>
                     <div class="col-sm-6" runat="server" visible="false" id="divdgnotaken">
                         <label for="txtdgnoaction" class="form-label small">DGNO Remark</label>
                        <asp:TextBox ID="txtdgnoaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                    </div>
                     <div class="col-sm-6" runat="server" visible="false" id="divsaataken">
                         <label for="txtsaaaction" class="form-label small">SAA Remark</label>
                        <asp:TextBox ID="txtsaaaction" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control small" MaxLength="2000"></asp:TextBox>
                    </div>
                    <div class="col-sm-3" runat="server" id="divEscalated">

                        <label for="ddlEscalated" class="form-label small">Escalated To</label>
                        <asp:DropDownList ID="ddlEscalated" runat="server" CssClass="form-select small">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="SAA">SAA</asp:ListItem>
                            <asp:ListItem Value="SGNO">SGNO</asp:ListItem>
                            <asp:ListItem Value="DGNO">DGNO</asp:ListItem>
                         </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">

                        <label for="txtStatus" class="form-label small">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select small">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="Escalated">Escalated</asp:ListItem>
                            <asp:ListItem Value="Resolved">Resolved</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-3">
                        <label for="LBFile1" class="form-label small">Upload File1</label>
                       <asp:LinkButton ID="LBFile1" runat="server" CssClass="form-label-value small" OnClick="LBFile1_Click"></asp:LinkButton>
                    </div>
                    <div class="col-sm-3">
                        <label for="LBFile2" class="form-label small">Upload File2</label>
                        <asp:LinkButton ID="LBFile2" runat="server" CssClass="form-label-value small" OnClick="LBFile2_Click"></asp:LinkButton>
                    </div>
                    <div class="col-sm-3">
                        <label for="LBFile3" class="form-label small">Upload File3</label>
                        <asp:LinkButton ID="LBFile3" runat="server" CssClass="form-label-value small" OnClick="LBFile3_Click"></asp:LinkButton>
                    </div>
                </div>


                <div class="row mb-xl-4">
                    <div class="col-sm-12">
                        <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ForeColor="Red"></asp:Label>
                    </div>
                </div>
                <div class="row mb-xl-4" style="overflow-y: hidden;">
                    <div class="col-sm-12 text-center">
                        <asp:Button ID="BtnSave" runat="server" Text="Submit" OnClientClick="return FinalValidation();" CssClass="btn btn-primary btn-sm" OnClick="BtnSave_Click" />
                        <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="btn btn-primary btn-sm" OnClick="BtnClear_Click" />
                        <asp:HiddenField ID="hidRefno" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

