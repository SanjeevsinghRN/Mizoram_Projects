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

public partial class CGHS_PatientVisit : System.Web.UI.Page
{
    PatientVisitBAL objPatientVisitBAL = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "PatientVisit";
            GridPatientVisit.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                string userID = Convert.ToString(Session["userid"]);
                string entitycode = Session["entitycode"].ToString();
                FillPatintVisitInbox(entitycode, "");
                fillZone();
                getProviderDetails();
            }
        }
    }
    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
        ViewState["Status"] = "1";
        FillPatintVisitInbox(entitycode, "1");
    }
    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
        FillPatintVisitInbox(entitycode, "0");
        ViewState["Status"] = "0";
    }

    private void FillPatintVisitInbox(string entitycode, string Status)
    {
        try
        {
            objPatientVisitBAL = new PatientVisitBAL();
            DataTable dt = objPatientVisitBAL.FillPatintVisitInbox(entitycode, Status);
            string Cachekey = entitycode + "_PatientVisitInbox";
            //if (dt.Rows.Count > 0)
            //{
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            //GridPatientVisit.DataSource = dt;
            //GridPatientVisit.DataBind();
            //}
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


    protected void GridPatientVisit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridPatientVisit.PageIndex = e.NewPageIndex;
        string entitycode = Session["entitycode"].ToString();
        string Cachekey = entitycode + "_PatientVisitInbox";
        DataTable dt = (DataTable)Cache[Cachekey];
        string Status = Convert.ToString(ViewState["Status"]);
        if (dt == null)
        {
            FillPatintVisitInbox(entitycode, Status);
        }
    }


    protected void GridPatientVisit_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Object obLatitude = DataBinder.Eval(e.Row.DataItem, "Latitude");
            Object obLongitude = DataBinder.Eval(e.Row.DataItem, "Longitude");
            string strLatitude = Convert.ToString(obLatitude);
            string strLongitude = Convert.ToString(obLongitude);
            ImageButton btn = (ImageButton)e.Row.Cells[11].Controls[1];
            btn.Attributes.Add("onclick", "openPopup(" + strLatitude + ", " + strLongitude + ");");
            //btn.Attributes.Add("onclick", "openPopup(12.9094032, 77.599774);");
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string visitId = txtVisitId.Value.Trim();
            string cmchisRefId = txtCmchisRefId.Value.Trim();
            string patientName = txtPatientName.Value.Trim();
            string submittedBy = txtSubmittedBy.Value.Trim();
            string district = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Text.Trim() : string.Empty;
            string hospName = ddlHospital.SelectedIndex > 0 ? ddlHospital.SelectedItem.Text.Trim() : string.Empty;
            string status = ddlStatus.SelectedIndex > 0 ? ddlStatus.SelectedItem.Text.Trim() : string.Empty;
            string visitDateFrom = txtVisitDate_From.Value.Trim();
            string visitDateTo = txtVisitDate_To.Value.Trim();
            string submitDateFrom = txtSubmittedDate_From.Value.Trim();
            string submitDateTo = txtSubmittedDate_To.Value.Trim();

            string entitycode = Session["entitycode"].ToString();
            objPatientVisitBAL = new PatientVisitBAL();
            DataTable dt = objPatientVisitBAL.FillPatintVisitInboxSearch(entitycode, visitId, cmchisRefId, patientName, submittedBy, district, hospName, status, visitDateFrom, visitDateTo, submitDateFrom, submitDateTo);
            string Cachekey = entitycode + "_PatientVisitInbox";
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            DDLtpaZone.Items.Clear();
            string payercode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }          
        }
        finally
        {
            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }
    private void getProviderDetails()
    {
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] != null)
                Cache.Remove(keyEntityCodeCahe);

            if (Cache[keyEntityCodeCahe] == null)
            {                
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.getProviderDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            ddlHospital.DataSource = getAffHospDT;
            ddlHospital.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddlHospital.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddlHospital.DataBind();
            ddlHospital.Items.Insert(0, "All");
            ddlHospital.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
            objNewEntityBAL = null;
        }
    }
}
