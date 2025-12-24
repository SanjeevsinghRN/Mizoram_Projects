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
using System.Globalization;

public partial class CGHS_HealthCampHospBillInbox : System.Web.UI.Page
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
    HealthCampBillRequestBAL objHealthCampBillRequestBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    PackageBAL objPackageBAL = null;
    int CacheExp = 5;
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

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "HealthCampHospitalUnsumbitBillInbox";
                GVUnsumbtted.DataSourceID = "ObjectDataSource2";

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HealthCampHospitalBillInbox";
                GridEntity.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    ViewState["BtnType"] = "PageLoad";
                    string userrole = Convert.ToString(Session["userrole"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (userrole.Contains("CampCoordinator"))
                    {
                        ViewState["BtnType"] = "PageLoad";
                        FillZone();
                        GetStatusInbox();
                        objNewEntityBAL = new NewEntityBAL();
                        DdlPolicy.Items.Insert(0, new ListItem("Select Scheme", "0"));
                        FillSearchdetails();
                        if (Session["msg"] != null)
                        {
                            if (Session["msg"].ToString().Length > 3)
                            {
                                Lblmsg.Text = Session["msg"].ToString();
                                Session["msg"] = "";
                            }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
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
            objNewEntityBAL = null;
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Search";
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

    protected void BtnUnsubmitted_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "PageLoad";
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

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["BtnType"] = "unprocessed";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCU.APPROVE_TIME is null";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["BtnType"] = "processed";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCU.SUBMIT_TIME is not null and HCU.APPROVE_TIME is not null ";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void BtnAll_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["BtnType"] = "all";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCU.SUBMIT_TIME is not null";
            FillSearchdetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string cachkey = "HealthCampLockBill_" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
            Response.Redirect("~/CGHS/HealthCampHospBillInbox.aspx");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void GridEntity_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GridEntity.DataKeys[index].Values["REFNO"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HealthCampLockBill_" + refno + userrole;
                Cache.Remove(cachkey);
                Lblmsg.Text = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
                FillSearchdetails();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void GVUnsumbtted_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;
         CultureInfo cul = new CultureInfo("ru-RU");
         objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            string type = e.CommandName.ToString().Trim();
           
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GVUnsumbtted.DataKeys[index].Values["refno"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HealthCampLockHospBill_" + refno + userrole;
                Cache.Remove(cachkey);
                Lblmsg.Text = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
                FillSearchdetails();
            }
            if (type.Equals("cmdname"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                LinkButton LBreffno = (LinkButton)GVUnsumbtted.Rows[index].FindControl("LBreffno");
                 string REFNO = LBreffno.Text.Trim();
                DateTime todate = Convert.ToDateTime(GVUnsumbtted.Rows[index].Cells[9].Text.Trim(), cul);
                if (todate > DateTime.Now)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('Please Enter Bill Request After Camp End date !!');</script>", false);
                }
                else
                {
                    if (!objHealthCampBillRequestBAL.CountAttendes(REFNO))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('There Are No Attendess Information!!');</script>", false);
                    }
                    else
                    {
                     Response.Redirect("HealthCampBillRequest.aspx?REFNO=" + REFNO);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            string refno = "";
            string Hid = "";
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    HyperLink hplink = (HyperLink)e.Row.Cells[1].Controls[0];
                    refno = hplink.Text;
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                    string cachkey = "HealthCampLockBill_" + refno + userrole;
                    if (Cache[cachkey] != null)
                    {
                        string lockedby = Convert.ToString(Cache[cachkey]);
                        if (lockedby != userID)
                        {
                            imglock.ImageUrl = "~/images/lock.jpg";
                        }
                        else
                        {
                            imglock.Visible = false;
                            lnkUnLock.Visible = true;
                        }
                    }
                    else
                    {
                        imglock.Visible = false;
                    }
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
            }
        }
    }

    protected void GVUnsumbtted_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string refno = "";
        string Hid = "";

       
        try
        {
           // string date = Convert.ToString(DateTime.Now);
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                LinkButton LBreffno = (LinkButton)e.Row.FindControl("LBreffno");
                lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                LBreffno.CommandArgument = e.Row.RowIndex.ToString();
                refno = LBreffno.Text;
                string userID = Convert.ToString(Session["userid"]);
                string userrole = Convert.ToString(Session["userRole"]);
                System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                string cachkey = "HealthCampLockHospBill_" + refno + userrole;
                if (Cache[cachkey] != null)
                {
                    string lockedby = Convert.ToString(Cache[cachkey]);
                    if (lockedby != userID)
                    {
                        imglock.ImageUrl = "~/images/lock.jpg";
                    }
                    else
                    {
                        imglock.Visible = false;
                        lnkUnLock.Visible = true;
                    }
                }
                else
                {
                    imglock.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }
    protected void GVUnsumbtted_SelectedIndexChanged(object sender, EventArgs e)
    {
       CultureInfo cul = new CultureInfo("ru-RU");
        try
        {
            GridViewRow row = GVUnsumbtted.SelectedRow;
            DateTime todate = Convert.ToDateTime(row.Cells[9].Text.Trim(), cul);
            if (todate > DateTime.Now)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('Please Enter Bill Request After Camp Schedule date !!');</script>", false);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void TxtPayer_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ValidateTPAName(TxtPayer.Text.Trim()))
            {

                FillSchemeDetails();
            }
            else
            {
                DdlPolicy.DataSource = null;
                DdlPolicy.DataBind();
                Lblmsg.Text = "Please Enter Valid Payer/TPA";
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
    #endregion

    #region PRIVATE FIELDS
    private void FillZone()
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
                ddlHospitalZone.Items.Insert(0, "Select Zone");
                ddlHospitalZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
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

    private void GetStatusInbox()
    {
        DataTable statusdt = null;
        try
        {
            statusdt = new DataTable();
            objHealthCampsBAL = new HealthCampsBAL();
            string userrole = Convert.ToString(Session["userrole"]);
            string workflow = "BILL";
            string cachekey = "HealthCampsStatus_" + workflow;
            if (Cache[cachekey] == null)
            {
                objHealthCampsBAL.GetStatusInbox(workflow, userrole);
            }
            statusdt = (DataTable)Cache[cachekey];
            ddlStatus.DataSource = statusdt;
            ddlStatus.DataTextField = Convert.ToString(statusdt.Columns["STATUS_DETAIL"]);
            ddlStatus.DataValueField = Convert.ToString(statusdt.Columns["STATUS_CODE"]);
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, new ListItem("Select status", "0"));
        }
        finally
        {
            if (statusdt != null) { statusdt.Dispose(); }
            objHealthCampsBAL = null;
        }
    }

    private void FillSchemeDetails()
    {
        DataTable dt = null;
        //string entitycode = DdlPayer.SelectedValue.ToString();
        string entitycode = HidPayerId.Value.Trim();
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = new DataTable();
            DdlPolicy.Items.Clear();
            string cachekey = "HCPayerHealthScheme_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentBAL.GetPayerHealthScheme(entitycode);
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
        string Scheme = "";
        string zone = "";
        string billDate = "";
        string Status = "";
        string PayerCode = "";
        string SerachQuries = "";
        string condition1 = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["BtnType"]);
        string userRole = Session["userrole"].ToString().Trim();
        objHealthCampHospInboxBAL = new HealthCampHospInboxBAL();
        objHelperDateUI = new HelperDateUI();
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        if (btntype != "Search")
        {
            condition1 = Convert.ToString(ViewState["selectQuery"]).Trim();
        }
        try
        {
            if (HidPayerId.Value.Trim().Length > 3)
            {
                PayerCode = HidPayerId.Value.Trim();
            }
            if (DdlPolicy.SelectedIndex > 0)
            {
                Scheme = DdlPolicy.SelectedItem.Value;
            }
            if (ddlHospitalZone.SelectedIndex > 0)
            {
                zone = ddlHospitalZone.SelectedValue;
            }
            if (ddlStatus.SelectedIndex > 0)
            {
                Status = ddlStatus.SelectedItem.Text;
            }
            if (!string.IsNullOrEmpty(txtFromDate.Value.Trim()))
            {
                billDate = txtFromDate.Value.Trim();
            }
            if (btntype == "Search")
            {
                if (Textsearch.Text.Length > 3)
                {
                    SerachQuries = Textsearch.Text.Trim();
                }
            }
            dt = new DataTable();
            dt = objHealthCampBillRequestBAL.FillHealthCampHospitalBillInboxGV(PayerCode, Scheme, zone, Status, SerachQuries, entitycode, billDate, condition1, btntype);
            if (btntype != "PageLoad")
            {
                GVUnsumbtted.Visible = false;
                GridEntity.Visible = true;
                string Cachekey = Session.SessionID + "_HealthCampHospitalBillInbox";
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            else
            {
                GVUnsumbtted.Visible = true;
                GridEntity.Visible = false;
                string Cachekey = Session.SessionID + "_HealthCampHospitalUnsumbitBillInbox";
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Item To Show !!";
            }
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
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

    private bool CountAttendes(string refno)
    {
        bool count = false;
        objHealthCampBillRequestBAL =new HealthCampBillRequestBAL();
        try
        {
            if (objHealthCampBillRequestBAL.CountAttendes(refno))
            {
                count = true;
            }
            else
            {
                count = false;
            }
        }
        finally
        {
            objHealthCampBillRequestBAL = null;
        }
        return count;
    }
    #endregion

}
