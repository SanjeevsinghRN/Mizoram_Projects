using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;
public partial class CGHS_HealthCampInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneBAL objZoneBAL = null;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    MISBAL objMISBAL = null;
    HelperDateUI objHelperDateUI = new HelperDateUI();
    int CacheExp = 5;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string msgMailSent = "";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region PRIVATE PROPERTIES
    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                ViewState["btntype"] = "pageload";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    //ModalPopupExtender1.Enabled = true;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    hidTpacode.Value = entitycode;
                    TxtHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
                    TxtHospital.Attributes.Add("OnPaste", "javascript:return false;");
                    string userrole = Convert.ToString(Session["userrole"]);
                   
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance"))|| (userrole.Contains("CampViewer")))
                    {                        
                        GetZones();
                        GetDistrict(entitycode);                        
                        GetStatus();
                        FillHealthCamps();
                        if (Session["msg"] != null && Convert.ToString(Session["msg"]).Length > 3)
                        {
                            Lblmsg.Text = Convert.ToString(Session["msg"]);                          
                            string CacheKey1 = "HealthCamps_" + Session.SessionID;
                            if (Cache[CacheKey1] != null)
                            {
                                Cache.Remove(CacheKey1);
                                GridEntity.DataSource = null;
                                GridEntity.DataBind(); 

                            }
                            Session["msg"] = "";
                        }
                    }
                    else
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    } 
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }        
    }


    protected bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (Textsearch.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            return false;
        }
        if (Textsearch.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search Text.";
                return false;
            }
        }

        return true;
    }
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "search";
        try
        {
            string searchstr = Textsearch.Text.Trim();

            if (FinalValidation())
            {
                if ((!string.IsNullOrEmpty(txtToDate.Value.Trim()) || txtToDate.Value.Length == 10) && (!string.IsNullOrEmpty(txtFromDate.Value.Trim()) || txtFromDate.Value.Length == 10))
                {
                    if (DdlZone.SelectedIndex > 0 || DdlDistrict.SelectedIndex > 0 || DdlStatus.SelectedIndex > 0)
                    {
                        FillHealthCamps();
                    }
                    else
                    {
                        Lblmsg.Text = "Please Select Either Zone or District or Speciality or Status.";
                    }
                }
                else
                {
                    FillHealthCamps();
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void dgrdsearch_onRowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }

    protected void BtnAll_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "alltransactions";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void btnApprovedSchedules_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "ApprovedSchedules";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void btnCancelled_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "Cancelled";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }
    protected void GridEntity_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string CacheKey = "HealthCamps_" + Session.SessionID;
            if (Cache[CacheKey] == null)
            {
                FillHealthCamps();
            }
            DataTable dt = (DataTable)Cache[CacheKey];
            GridEntity.PageIndex = e.NewPageIndex;
            GridEntity.DataSource = dt;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GridEntity_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnExcel_OnClick(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string Cachekey = "";
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            InsertMIS_DownoloadTrail();

            switch (entitytype)
            {
                case "T":
                    Cachekey = "HealthCamps_" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        FillHealthCamps();
                    }
                    break;
            }
            soDt = new DataTable();
            oDt = new DataTable();
            soDt = (DataTable)Cache[Cachekey];
            if (soDt != null)
            {
                oDt = soDt.Copy();
                if (oDt.Columns.Contains("REFNO"))
                {
                    oDt.Columns["REFNO"].ColumnName = " Camp Ref No.";
                }
                if (oDt.Columns.Contains("HID"))
                {
                    oDt.Columns.Remove("HID");
                }               
                if (oDt.Columns.Contains("HC_TALUK"))
                {
                    oDt.Columns["HC_TALUK"].ColumnName = " TALUK ";
                }
                if (oDt.Columns.Contains("HC_DISTRICT"))
                {
                    oDt.Columns["HC_DISTRICT"].ColumnName = "DISTRICT ";
                }
                if (oDt.Columns.Contains("HC_VILLAGE"))
                {
                    oDt.Columns["HC_VILLAGE"].ColumnName = "VILLAGE ";
                }
                if (oDt.Columns.Contains("HC_CAMP_TYPE"))
                {
                    oDt.Columns["HC_CAMP_TYPE"].ColumnName = "HC Purpose ";
                }
                if (oDt.Columns.Contains("HC_DATE_FROM"))
                {
                    oDt.Columns["HC_DATE_FROM"].ColumnName = "Camp From Date";
                }
                if (oDt.Columns.Contains("HC_DATE_TO"))
                {
                    oDt.Columns["HC_DATE_TO"].ColumnName = "Camp To Date";
                }               
                if (oDt.Columns.Contains("HOSPITAL_ZONE"))
                {
                    oDt.Columns["HOSPITAL_ZONE"].ColumnName = "ZONE";
                }
                if (oDt.Columns.Contains("DM_MALE_SCREENED"))
                {
                    oDt.Columns["DM_MALE_SCREENED"].ColumnName = "DM MALE SCREENED";
                }
                if (oDt.Columns.Contains("DM_FEMALE_SCREENED"))
                {
                    oDt.Columns["DM_FEMALE_SCREENED"].ColumnName = "DM FEMALE SCREENED";
                }
                if (oDt.Columns.Contains("DM_MALE_POSITIVE"))
                {
                    oDt.Columns["DM_MALE_POSITIVE"].ColumnName = "DM MALE POSITIVE";
                }
                if (oDt.Columns.Contains("DM_FEMALE_POSITIVE"))
                {
                    oDt.Columns["DM_FEMALE_POSITIVE"].ColumnName = "DM FEMALE POSITIVE";
                }
                if (oDt.Columns.Contains("HT_MALE_SCREENED"))
                {
                    oDt.Columns["HT_MALE_SCREENED"].ColumnName = "HT MALE SCREENED";
                }
                if (oDt.Columns.Contains("HT_FEMALE_SCREENED"))
                {
                    oDt.Columns["HT_FEMALE_SCREENED"].ColumnName = "HT FEMALE SCREENED";
                }
                if (oDt.Columns.Contains("HT_MALE_POSITIVE"))
                {
                    oDt.Columns["HT_MALE_POSITIVE"].ColumnName = "HT MALE POSITIVE";
                }
                if (oDt.Columns.Contains("HT_FEMALE_POSITIVE"))
                {
                    oDt.Columns["HT_FEMALE_POSITIVE"].ColumnName = "HT FEMALE POSITIVE";
                }
                if (oDt.Columns.Contains("CA_CX_SCREENED"))
                {
                    oDt.Columns["CA_CX_SCREENED"].ColumnName = "CA CX SCREENED";
                }
                if (oDt.Columns.Contains("CA_BR_SCREENED"))
                {
                    oDt.Columns["CA_BR_SCREENED"].ColumnName = "CA BR SCREENED";
                }
                if (oDt.Columns.Contains("CA_CX_POSITIVE"))
                {
                    oDt.Columns["CA_CX_POSITIVE"].ColumnName = "CA CX POSITIVE";
                }
                if (oDt.Columns.Contains("CA_BR_POSITIVE"))
                {
                    oDt.Columns["CA_BR_POSITIVE"].ColumnName = "CA BR POSITIVE";
                }
                //Remove columns           
                if (oDt.Columns.Contains("HID"))
                {
                    oDt.Columns.Remove("HID");
                }
                if (oDt.Columns.Contains("SUBMIT_STATUS"))
                {
                    oDt.Columns.Remove("SUBMIT_STATUS");
                }
                if (oDt.Columns.Contains("APPROVE_STATUS"))
                {
                    oDt.Columns.Remove("APPROVE_STATUS");
                }
                if (oDt.Columns.Contains("APPROVE_TIME"))
                {
                    oDt.Columns.Remove("APPROVE_TIME");
                }
                if (oDt.Columns.Contains("APPROVE_BY"))
                {
                    oDt.Columns.Remove("APPROVE_BY");
                }
                if (oDt.Columns.Contains("CURRENT_STATUS"))
                {
                    oDt.Columns.Remove("CURRENT_STATUS");
                }
                if (oDt.Columns.Contains("PAYER_CODE"))
                {
                    oDt.Columns.Remove("PAYER_CODE");
                }
                if (oDt.Columns.Contains("PAYER_SCHEME_CODE"))
                {
                    oDt.Columns.Remove("PAYER_SCHEME_CODE");
                }
                if (oDt.Columns.Contains("HOSPITAL_CODE"))
                {
                    oDt.Columns.Remove("HOSPITAL_CODE");
                }
                if (oDt.Columns.Contains("UPLOAD_PLAN_DOC"))
                {
                    oDt.Columns.Remove("UPLOAD_PLAN_DOC");
                }
                if (oDt.Columns.Contains("UPLOAD_PLAN_DOC_REMARKS"))
                {
                    oDt.Columns.Remove("UPLOAD_PLAN_DOC_REMARKS");
                }
                if (oDt.Columns.Contains("PROVIDER_REMARKS"))
                {
                    oDt.Columns.Remove("PROVIDER_REMARKS");
                }
                if (oDt.Columns.Contains("HC_FROM_DATE"))
                {
                    oDt.Columns.Remove("HC_FROM_DATE");
                }
                if (oDt.Columns.Contains("HC_TO_DATE"))
                {
                    oDt.Columns.Remove("HC_TO_DATE");
                }
            }
                objHelperBAL = new HelperBAL();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=NCDCampReport.xls");
                Response.Write(strBody);
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }
    #endregion

    #region PRIVATE METHODS
  
    private void GetZones()
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DdlZone.Items.Insert(i, "Select Zone");
            DdlZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DdlZone.Items.Insert(i + 1, Zonename[i]);
                        DdlZone.Items[i + 1].Value = Zonename[i];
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
                DdlZone.DataSource = zonedt;
                DdlZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DdlZone.DataBind();
                DdlZone.Items.Insert(0, "Select Zone");
                DdlZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    } 

    private void GetDistrict(string EntityCode)
    {
        DataTable DistrictDt = null;
        try
        {
            objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
            DistrictDt = new DataTable();
            DistrictDt = objEntityMemberDistrictBAL.GetEntityDistrict(EntityCode);
            DdlDistrict.DataSource = DistrictDt;
            DdlDistrict.DataTextField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataValueField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataBind();
            DdlDistrict.Items.Insert(0, new ListItem("Select District", "0"));
        }
        finally
        {
            if (DistrictDt != null)
            {
                DistrictDt.Dispose();
            }
            objEntityMemberDistrictBAL = null;
        }
    }

    private void GetStatus()
    {
        DataTable statusdt = null;
        try
        {
            statusdt = new DataTable(); 
            objHealthCampsBAL = new HealthCampsBAL();
            string userrole = Convert.ToString(Session["userrole"]);
            string workflow = "SCHEDULE";
            string cachekey = "HealthCampsStatus_" + workflow;
            if (Cache[cachekey] == null)
            {
                objHealthCampsBAL.GetStatusInbox(workflow, userrole);
            }
            statusdt = (DataTable)Cache[cachekey];
            DdlStatus.DataSource = statusdt;
            DdlStatus.DataTextField = Convert.ToString(statusdt.Columns["STATUS_DETAIL"]);
            DdlStatus.DataValueField = Convert.ToString(statusdt.Columns["STATUS_CODE"]);
            DdlStatus.DataBind();
            DdlStatus.Items.Insert(0, new ListItem("Select status", "0"));            
        }
        finally
        {
            if (statusdt != null) { statusdt.Dispose(); }
        }
    }

    private void FillHealthCamps()
    {
        DataTable dt=null;
        string HospCode = "";
        string zone = "";
        string district = "";
        string speciality = "";
        string status = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string searchQuries = "";        
        string btntype = Convert.ToString(ViewState["btntype"]);
        string fromdate = "";
        string todate = "";
        string userrole = Convert.ToString(Session["userrole"]).Trim();        
        objHealthCampsBAL = new HealthCampsBAL();        
        try
        {
            if (TxtHospital.Text != "Enter Hospital Name" && TxtHospital.Text.Length > 3)
            {
                HospCode = HidHospcode.Value;
            }

            if (DdlZone.SelectedIndex > 0)
            {
                zone = DdlZone.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                district = DdlDistrict.SelectedItem.Text.Trim();
            }            
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.SelectedItem.Text.Trim();
            }
            if (!string.IsNullOrEmpty(txtFromDate.Value.Trim()))
            {
                fromdate = txtFromDate.Value.Trim();                
            }
            if(!string.IsNullOrEmpty(txtToDate.Value.Trim()))
            {
                todate=txtToDate.Value.Trim();                
            }
            if (btntype == "search")
            {
                if (Textsearch.Text.Length > 2)
                {
                    searchQuries = Textsearch.Text.Trim();
                }
            }
            dt = new DataTable();
            string CacheKey = "HealthCamps_" + Session.SessionID;
            dt = objHealthCampsBAL.GetNCDCamp(btntype, HospCode, zone, district, speciality, status, searchQuries, fromdate, todate, entitycode, userrole);
            Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));

            dt = (DataTable)Cache[CacheKey];
            GridEntity.DataSource = dt;
            GridEntity.DataBind();            
            if ((dt == null || dt.Rows.Count < 1) && ViewState["btntype"].ToString() != "pageload")
            {            
                Lblmsg.Text = "There is no item to show.";
            }           
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }
       
    private bool validatesearch()
    {
        if (DdlZone.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select zone.";
            return false;
        }

        if (DdlDistrict.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select district.";
            return false;
        }
    
        if (DdlStatus.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select status.";
            return false;
        }
        if (string.IsNullOrEmpty(txtFromDate.Value.Trim()) || txtFromDate.Value.Length!=10)
        {
            
            Lblmsg.Text = "Please select date from.";
            return false;
        }
        if (string.IsNullOrEmpty(txtToDate.Value.Trim()) || txtToDate.Value.Length!=10)
        {
            Lblmsg.Text = "Please select date to.";
            return false;
        }
        //if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        //{
        //    Lblmsg.Text = "Please Enter Valid Sale Date[ Format: DD/MM/YYYY ].";
        //    return false;
        //}
        //if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        //{
        //    Lblmsg.Text = "Please Enter Valid Sale Date[ Format: DD/MM/YYYY ].";
        //    return false;
        //}
        return true;
    }
    
    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null;
        DataView dv = null; 
        try
        {
            string Cachekey = "HealthCamps_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillHealthCamps();
            }
            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridEntity.DataSource = dv;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }

    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        try
        {
            string payer = "";
            string provider = "";
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            switch (entitytype)
            {
                case "H":
                    //payer = ddlTPA.SelectedItem.Text;
                    //provider = Session["entityname"].ToString();
                    break;
                case "T":
                    //payer = Session["entityname"].ToString();
                    //provider = HospitalDDL.SelectedItem.Text;
                    break;
            }

            BO.PAYER = "";
            BO.PROVIDER = "";
            BO.ENTITYCODE = entitycode;
            BO.USERID = Convert.ToString(Session["userid"]);
            BO.USERNAME = Convert.ToString(Session["username"]);
            BO.USERROLE = Convert.ToString(Session["userrole"]);
            BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                BO.TIMEFROM = txtFromDate.Value.Trim().ToString();
                BO.TIMETO = txtToDate.Value.Trim().ToString();
            }
            else
            {
                BO.TIMETO = DateTime.Now.ToString("dd/MM/yyyy");
                BO.TIMEFROM = DateTime.Now.AddDays(-15).ToString("dd/MM/yyyy");
            }
            objMISBAL = new MISBAL();
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    }
    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[0].Controls[0];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            }
        }
    }
    #endregion
}
