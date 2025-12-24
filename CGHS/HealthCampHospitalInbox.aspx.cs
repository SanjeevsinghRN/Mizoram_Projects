using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class CGHS_HealthCampHospitalInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    NewEntityBAL objNewEntityBAL = null;   
    HCScheduleBO objHCScheduleBO = null;
    HealthCampHospInboxBAL objHealthCampHospInboxBAL = null;
    HelperDateUI objHelperDateUI = null;
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    PackageBAL objPackageBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCHospInboxDt";
                GridEntity.DataSourceID = "ObjectDataSource1";

                ViewState["btntype"] = "pageload";
                if (!IsPostBack)
                {                    
                   
                    LoadStatus();
                    DdlPolicy.Items.Insert(0, new ListItem("Select Scheme", "0"));
                    ddlHospitalZone.Items.Insert(0, new ListItem("Select Zone", "0"));
                    FillSearchdetails();
                    if (Session["msg"].ToString().Length > 3)
                    {
                        string cachekey = "HCSCHEDULE_" + Session.SessionID;
                        if (Cache[cachekey] != null)
                        {
                            Cache.Remove(cachekey);
                        }
                        Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            ddlStatus.Visible = false;
            objNewEntityBAL = null;
            DdlPolicy.Visible = false;
        }
    }

    protected void TxtPayer_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ValidateTPAName(TxtPayer.Text.Trim()))
            {
                if (HidPayerId.Value != "")
                {
                    FillSchemeDetails(HidPayerId.Value);
                    FillZone(HidPayerId.Value);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Search";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CultureInfo cul = new CultureInfo("ru-RU");
        objHelperDateUI = new HelperDateUI();
        string refno = "";
        string Hid = "";
        string userID = Convert.ToString(Session["userid"]);
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[15].Text == "SUBMIT")
                {
                    e.Row.Cells[15].Text = "SUBMITTED";
                }
                if (e.Row.Cells[15].Text == "CANCEL")
                {
                    e.Row.Cells[15].Text = "CANCELLED";
                }

                if (e.Row.Cells[15].Text == "SUBMIT INFO")
                {
                    e.Row.Cells[15].Text = "INFO SUBMITTED";
                }
                if (e.Row.Cells[15].Text == "ACCEPT")
                {
                    e.Row.Cells[15].Text = "ACCEPTED";
                }
                if (e.Row.Cells[15].Text == "OBJECT")
                {
                    e.Row.Cells[15].Text = "OBJECTED";
                }
                HyperLink hplink = (HyperLink)e.Row.Cells[2].Controls[0];
                refno = hplink.Text;          
                Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();               

                ImageButton imglock = (ImageButton)e.Row.Cells[1].Controls[1];

                string cachkey = "HealthCamp_" + refno + userrole; 
                if (Cache[cachkey] != null)
                {
                    string lockedby = Convert.ToString(Cache[cachkey]);
                    if (lockedby != userID)
                    {
                        //  e.Row.ForeColor = Color.Red;
                        imglock.ImageUrl = "~/images/lock.jpg";
                    }
                    else
                    {
                        imglock.Visible = false;
                        lnkUnLock.Visible = false;
                    }
                }
                else
                {
                    imglock.Visible = false;
                }

                //if (ViewState["btntype"] != null)
                //{
                //    if (ViewState["btntype"] == "UnProcessed")
                //    {
                //        GridEntity.Columns[16].Visible = false;
                //    }
                //    else
                //    {
                //        GridEntity.Columns[16].Visible = true;
                //    }
                //}            
                    DateTime tym = Convert.ToDateTime(e.Row.Cells[9].Text.Trim(), cul);

                    if (Convert.ToDateTime(DateTime.Now.ToString()) >= tym)
                    {
                        HyperLink lLink = (HyperLink)e.Row.Cells[17].Controls[0];
                        if (e.Row.Cells[15].Text == "APPROVED")
                        {
                            lLink.Visible = true;
                        }
                        else
                        {
                            lLink.Visible = false;
                        }
                    }
                    else
                    {
                        HyperLink lLink = (HyperLink)e.Row.Cells[17].Controls[0];
                        lLink.Visible = false;
                    }               
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GridEntity_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GridEntity.DataKeys[index].Values["REFNO"].ToString().Trim();

                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HealthCamp_" + refno + userrole; 
                Cache.Remove(cachkey);
                Lblmsg.Text = "Schedule Ref No: " + refno + " has been Unlocked !! ";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be an exception !!";
        }
    }
    
    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "UnProcessed";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }
   
    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Processed";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void btnCancelled_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Cancelled";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }


    protected void BtnAll_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "All";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void btnApprovedSchedules_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "ApprovedSchedules";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void btnWeeklySchedules_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "WeeklySchedules";
            Textsearch.Text = "";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
      
    }

    #endregion

    #region PRIVATE FIELDS
    private void FillZone(string entitycode)
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
          //  string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            ddlHospitalZone.Items.Insert(i, "Select Zone");
            ddlHospitalZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlHospitalZone.Items.Insert(i + 1, Zonename[i]);
                        ddlHospitalZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                ddlHospitalZone.DataSource = zonedt;
                ddlHospitalZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                ddlHospitalZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                ddlHospitalZone.DataBind();
                //ddlHospitalZone.Items.Insert(0, "Select Zone");
                //ddlHospitalZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }   

    private void LoadStatus()
    {
        string userrole = Convert.ToString(Session["userrole"]);
        string workflow = "SCHEDULE";
        objHealthCampsBAL = new HealthCampsBAL();
        DataTable zonedt = null;
        try
        {
            string cachekey = "HealthCampsStatus_" + workflow;
            if (Cache[cachekey] == null)
            {
                objHealthCampsBAL.GetStatusInbox(workflow, userrole);
            }
            zonedt = (DataTable)Cache[cachekey];
            ddlStatus.DataSource = zonedt;
            ddlStatus.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlStatus.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlStatus.DataBind();

            ddlStatus.Items.Insert(0, "Select Status");
            ddlStatus.Items[0].Value = "0";
        }
        finally
        {
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }

    private void FillSchemeDetails(string EntiyCode1)
    {       
        DataTable dt = null;
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = new DataTable();
            DdlPolicy.Items.Clear();
            string cachekey = "HCPayerHealthScheme_" + EntiyCode1;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentBAL.GetPayerHealthScheme(EntiyCode1);
            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                DdlPolicy.DataSource = dt;
                DdlPolicy.DataValueField = dt.Columns["SCHEMEID"].ToString();
                DdlPolicy.DataTextField = dt.Columns["HEALTHSCHEME"].ToString();
                DdlPolicy.DataBind();
            }
            DdlPolicy.Items.Insert(0, new ListItem("Select Scheme", "0"));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }

        }
    }

    private void FillSearchdetails()
    {
        DataTable dt = null;
        objHCScheduleBO = new HCScheduleBO();
        objHealthCampHospInboxBAL = new HealthCampHospInboxBAL();
        objHelperDateUI = new HelperDateUI();
        string entitycode = Session["entitycode"].ToString();
        string type = ViewState["btntype"].ToString();
        try
        {           
            objHCScheduleBO.PAYER_CODE = HidPayerId.Value;
            if (DdlPolicy.SelectedIndex != 0)
            {
                objHCScheduleBO.Scheme = DdlPolicy.SelectedItem.Value;
            }
            if (ddlHospitalZone.SelectedIndex != 0)
            {
                objHCScheduleBO.HOSPITAL_ZONE = ddlHospitalZone.SelectedValue;
            }
            if (ddlStatus.SelectedIndex != 0)
            {
                objHCScheduleBO.SUBMIT_STATUS = ddlStatus.SelectedItem.Text;
            }
            if (!string.IsNullOrEmpty(txtFromDate.Value.Trim()))
            {
                objHCScheduleBO.HCdate = txtFromDate.Value.Trim();
            }
            if (!string.IsNullOrEmpty(txtToDate.Value.Trim()))
            {
                objHCScheduleBO.HCtodate = txtToDate.Value.Trim();
            }
            string srchStr = Textsearch.Text.ToUpper();
           
            dt = new DataTable();
            string cachekey = "HCSCHEDULE_" + Session.SessionID;
            if (ViewState["btntype"] != "pageload")
            {
                dt = objHealthCampHospInboxBAL.SearchDetails(objHCScheduleBO, srchStr, type, entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            else
            {
                dt = objHealthCampHospInboxBAL.SearchDetails(objHCScheduleBO, srchStr, "pageload", entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));            
            }
            dt = (DataTable)Cache[cachekey];
            if ((dt==null || dt.Rows.Count <1) && ViewState["btntype"] != "pageload")
            {
                Lblmsg.Text = "There Is No Item To Show !!";
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private bool ValidateTPAName(String TPAName)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            bool validate = false;
            if (TPAName != "")
            {
                string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
                string cacheKey = entitycode + "_AFF";
                if (HttpRuntime.Cache[cacheKey] == null)
                {
                    objPackageBAL.CreateHospAffPayerCache(entitycode);
                }
                DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
                string strSearchkey = "TPANAME = '" + TPAName + "'";
                DataRow[] dr1 = dt.Select(strSearchkey);
                if (dr1.Length > 0)
                {
                    validate = true;
                }
            }
            else
            {
                HidPayerId.Value = "";
                validate = true;
            }
            return validate;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    #endregion
}
