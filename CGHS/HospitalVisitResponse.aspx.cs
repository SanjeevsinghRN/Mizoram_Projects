using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class CGHS_HospitalVisitResponse : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            if (!IsPostBack)
            {
                hidVisitId.Value = Convert.ToString(Request.QueryString["HospVisitId"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                FillHospitalVisit(entitycode, hidVisitId.Value);
            }
        }
    }
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string status = ddlStatus.SelectedItem.Text;
            string Remarks = txtRemarks.Text;
            string userid = Convert.ToString(Session["userid"]);
            HospitalVisitBAL objHospitalVisitBAL = new HospitalVisitBAL();
            objHospitalVisitBAL.InsertHospitavVisitProcess(status, Remarks, userid, hidVisitId.Value);
            Response.Redirect("HospitalVisit.aspx");
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
    }

    private void FillHospitalVisit(string entitycode, string VisitId)
    {
        try
        {
            HospitalVisitBAL objHospitalVisitBAL = new HospitalVisitBAL();
            DataTable dt = objHospitalVisitBAL.FillHospitalVisitData(entitycode, VisitId);
            if (dt.Rows.Count > 0)
            {
                DataRow dRow = dt.Rows[0];
                lblHospitalName.Text = Convert.ToString(dRow["HospitalName"]);
                lblMdName.Text = Convert.ToString(dRow["Hospitalofficial"]);
                lblRemarksMD.Text = Convert.ToString(dRow["Remarksofofficial"]);
                lblDisplayScheme.Text = Convert.ToString(dRow["DisplaySchemeBoard"]) == "1" ? "Yes" : "No";

                lblInsCoordinator.Text = Convert.ToString(dRow["insCoordinatorName"]);
                lblInsCoordMobile.Text = Convert.ToString(dRow["insCoordinatorMOBNO"]);
                lblCoordinatorPresent.Text = Convert.ToString(dRow["IsCoordinatorRegular"]) == "1" ? "Yes" : "No";
                txtCoordinatorRemarks.Text = Convert.ToString(dRow["CoordinatorRemarks"]);

                lblfaciltiesCoord.Text = Convert.ToString(dRow["IsfacilitiesProvided"]) == "1" ? "Yes" : "No";
                txtFaciltyCoordRemark.Text = Convert.ToString(dRow["FacilitiesRemarks"]);
                lblDpoVisit.Text = Convert.ToString(dRow["DPOorDCvisits"]) == "1" ? "Yes" : "No";
                if (lblDpoVisit.Text.Equals("No"))
                {
                    lblDpoVisitDate.Text = Convert.ToString(dRow["DateofDPOorDCvisits1"]).Contains("01/01/1900") ? "" : " ( " + Convert.ToString(dRow["DateofDPOorDCvisits1"]) + ")";
                }

                lblNoOfInPatient.Text = Convert.ToString(dRow["NoOfInpatients"]);
                lblNoOfMediacalMang.Text = Convert.ToString(dRow["NoOfMedicalpatients"]);
                lblNoOfSurgical.Text = Convert.ToString(dRow["NoOfSurgicalpatients"]);
                lblNoOfAwaitingSurgery.Text = Convert.ToString(dRow["NoOfawaitingpatients"]);
                if (Convert.ToString(dRow["Longitude"]).Contains("Longitude:"))
                    lblLongitude.Text = Convert.ToString(dRow["Longitude"]).Replace("Longitude:", "");
                else
                    lblLongitude.Text = Convert.ToString(dRow["Longitude"]);

                if (Convert.ToString(dRow["Latitude"]).Contains("Latitude:"))
                {
                    lblLatitude.Text = Convert.ToString(dRow["Latitude"]).Replace("Latitude:", "");
                }
                else
                    lblLatitude.Text = Convert.ToString(dRow["Latitude"]);

                lblDvoRemarks.Text = Convert.ToString(dRow["DvoRemarks"]);
                if (dRow["PO_STATUS"].ToString() != "Submitted")
                {
                    if (ddlStatus.Items.FindByText(dRow["PO_STATUS"].ToString()) != null)
                    {
                        ddlStatus.Items.FindByText(dRow["PO_STATUS"].ToString()).Selected = true;
                        ddlStatus.Enabled = false;
                    }
                    txtRemarks.Text = dRow["PO_REMARKS"].ToString();
                    txtRemarks.Enabled = false;

                    lblProcessedBy.Visible = true;
                    lblProcessedBy.Text = "Processed by " + dRow["PO_UPDATEDBY"].ToString() + " On " + dRow["PO_UPDATEDTIME1"].ToString();
                    BtnUpdate.Visible = false;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
