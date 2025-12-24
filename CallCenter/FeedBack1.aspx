<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="FeedBack1.aspx.cs" Inherits="CallCenter_FeedBack" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" href="../Content/Feedback.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphFilterSideBar" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPB" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="CPF" runat="Server">
    <h2>Feedback Rating</h2>
    <div class="row">
        <div class="col-sm-3">
            <label for="lblUrnNo" class="form-label small">URN Number</label>
            <asp:Label ID="lblUrnNo" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <label for="lblaadhaartext" class="form-label small">AADHAAR No</label>
            <asp:Label ID="lblaadhaartext" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <label for="lblMobileNo" class="form-label small">Mobile No</label>
            <asp:Label ID="Label1" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <asp:Label ID="lblBeneficiary" runat="server" Text="Beneficiary Name" CssClass="form-label small"></asp:Label>

        </div>
    </div>
    <div class="row">
        <div class="col-sm-3">
            <label for="lblMobileNo" class="form-label small">Mobile No</label>
            <asp:Label ID="lblMobileNo" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <label for="lblLandlineNo" class="form-label small">Landline No</label>
            <asp:Label ID="lblLandlineNo" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <label for="lblComplaintDate" class="form-label small">Complaint Date</label>
            <asp:Label ID="lblComplaintDate" runat="server" CssClass="form-label-value small"></asp:Label>
        </div>
        <div class="col-sm-3">
            <label for="lblHospDistrict lblHospDistrictOthers" class="form-label small">Hospital District</label>
            <div class="input-group-row">
                <asp:Label ID="lblHospDistrict" runat="server" CssClass="form-label-value small"></asp:Label>
                <asp:Label ID="lblHospDistrictOthers" runat="server" CssClass="form-label-value small"></asp:Label>
            </div>
        </div>
    </div>
    <div class="star-rating">
        <input type="radio" id="star5" name="rating" value="5" />
        <label for="star5" title="5 stars">&#9733;</label>
        <input type="radio" id="star4" name="rating" value="4" />
        <label for="star4" title="4 stars">&#9733;</label>
        <input type="radio" id="star3" name="rating" value="3" />
        <label for="star3" title="3 stars">&#9733;</label>
        <input type="radio" id="star2" name="rating" value="2" />
        <label for="star2" title="2 stars">&#9733;</label>
        <input type="radio" id="star1" name="rating" value="1" />
        <label for="star1" title="1 star">&#9733;</label>
        <input type="radio" id="star0" name="rating" value="0" />
        <label for="star0" title="No stars">&#9734;</label>
    </div>

    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn-submit" />

</asp:Content>
