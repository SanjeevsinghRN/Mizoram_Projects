<%@ Page AutoEventWireup="true" CodeFile="~/PPN/Hospital/UI/MessageBox.aspx.cs" EnableEventValidation="false"
    EnableViewStateMac="false" Inherits="Chatroom" Language="C#" MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master"
    ViewStateEncryptionMode="Never" %>

<asp:Content ID="preenhance" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <link type="text/css" href="../../../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../../../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" language="javascript" src="../../../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>

    <div class="form-header" id="myHeader">
        <h6>Message Box</h6>
    </div>
    <div class="container-fluid">
        <div id="accordion1">
            <div class="card">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1"></a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Label ID="lblmsg" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="PatientNameLBL" class="form-label small">Patient Name</label>
                                <asp:Label ID="PatientNameLBL" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="HospnameLBL" class="form-label small">Hospital</label>
                                <asp:Label ID="HospnameLBL" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="TPAnameLBL" class="form-label small">TPA</label>
                                <asp:Label ID="TPAnameLBL" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="TPAidLBL" class="form-label small">Patient TPA ID</label>
                                <asp:Label ID="TPAidLBL" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="GridView1" runat="server" CssClass="gridview" AutoGenerateColumns="False" CellPadding="2">
                                            <Columns>
                                                <asp:BoundField DataField="postedby" HeaderText="Posted By">
                                                    <ItemStyle Width="100px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="postedon" HeaderText="Posted On">
                                                    <ItemStyle Width="130px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="message" HeaderText="Message">
                                                    <ItemStyle Width="580px" />
                                                </asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="submitbutton" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <fieldset>
                                    <legend class="card-header"><a>Post Message</a></legend>
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="bluecontentbold"><label for="Message_entry" class="form-label small">Message:</label>
                                                <asp:TextBox ID="Message_entry" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control" Rows="3"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="text-center"><asp:ImageButton ID="submitbutton" runat="server" ImageUrl="~/images/submit.gif" 
                                                OnClick="submitbutton_Click" />
                                                
                                <asp:ImageButton ID="cancelbutton" runat="server" ImageUrl="~/images/back.gif" OnClick="cancelbutton_Click" /></td>
                                        </tr>
                                    </table>
                                </fieldset>
                                <asp:Label ID="refnoLBL" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
