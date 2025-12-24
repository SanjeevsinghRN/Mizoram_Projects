using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampTpaBillInbox : System.Web.UI.Page
{
    #region PRIVATE DATA
    ZoneBAL objZoneBAL = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    HealthCampBillRequestBAL objHealthCampBillRequestBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    int CacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objHelperBAL = new HelperBAL();
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HealthCampTpaBillInbox";
                GridEntity.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (userrole.Contains("Manager"))
                    {
                        hidTpacode.Value = entitycode;
                        Page.Form.DefaultButton = Btnsearch.UniqueID;
                        ViewState["BtnType"] = "PageLoad";
                        FillZone(entitycode);
                        GetHealthCampScheme(entitycode);
                        GetStatusInbox();
                        ViewState["selectQuery"] = @" and HCBF.APPROVE_TIME is null";
                        FillHealthCampBillGrid();
                        if (Session["msg"] != null)
                        {
                            if (Session["msg"].ToString().Length > 3)
                            {
                                Lblmsg.Text = Session["msg"].ToString();
                                Session["msg"] = "";
                            }
                        }
                        TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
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
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "search";
        try
        {
                string searchstr = Textsearch.Text.Trim();
                if (searchstr.Length > 3)
                {
                    FillHealthCampBillGrid();
                }
                else
                {
                    Lblmsg.Text = "Please enter search input with minimum 3 characters. !!";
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

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "unprocessed";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCBF.APPROVE_TIME is null";
            FillHealthCampBillGrid();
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
        ViewState["btntype"] = "processed";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCBF.SUBMIT_TIME  is not null and HCBF.APPROVE_TIME is not null ";
            FillHealthCampBillGrid();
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
        ViewState["btntype"] = "all";
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and HCBF.SUBMIT_TIME is not null";
            FillHealthCampBillGrid();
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

    protected void GridEntity_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GridEntity.DataKeys[index].Values["refno"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HealthCampLockBill_" + refno + userrole;
                Cache.Remove(cachkey);
                Lblmsg.Text = "Health Camp for Ref No: " + refno + " has been Unlocked !! ";
                FillHealthCampBillGrid();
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

    #endregion

    #region PRIVATE METHODS

    private void FillZone(string entitycode)
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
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
                DdlZone.Items.Insert(0, "Select Branch Zone");
                DdlZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void GetHealthCampScheme(string entitycode)
    {
        DataTable dt = null;
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampschemeInfo_" + entitycode;
            if (Cache[cachkey] == null)
            {
                objHealthCampBillRequestBAL.GetHealthCampScheme(entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            DdlScheme.DataSource = dt;
            if (dt != null)
            {
                DdlScheme.DataSource = dt;
                DdlScheme.DataValueField = dt.Columns["SCHEMEID"].ToString();
                DdlScheme.DataTextField = dt.Columns["HEALTHSCHEME"].ToString();
                DdlScheme.DataBind();
            }
            DdlScheme.Items.Insert(0, new ListItem("Select Scheme", "0"));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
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
   
    private void FillHealthCampBillGrid()
    {
        DataTable dt = null;
        string Scheme = "";
        string zone = "";
        string Hospital = "";
        string Status = "";
        string SerachQuries = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["btntype"]);
        string userRole = Session["userrole"].ToString().Trim();
        string condition1 = "";
        string FromDate = "";
        string Todate = "";
        if (btntype != "search")
        {
            condition1 = Convert.ToString(ViewState["selectQuery"]).Trim();
        }
        objHealthCampBillRequestBAL = new HealthCampBillRequestBAL();
        try
        {
            if (SearchAutovalidation())
            {
                if (DdlScheme.SelectedIndex > 0)
                {
                    Scheme = DdlScheme.SelectedItem.Text.Trim();
                }
                if (DdlZone.SelectedIndex > 0)
                {
                    zone = DdlZone.SelectedItem.Text.Trim();
                }
                if (HidHospcode.Value.Trim().Length > 3)
                {
                    Hospital = HidHospcode.Value.Trim();
                }
                //if (DdlHospital.SelectedIndex > 0)
                //{
                //    Hospital = DdlHospital.SelectedItem.Text.Trim();
                //}
                if (DdlStatus.SelectedIndex > 0)
                {
                    Status = DdlStatus.SelectedItem.Text.Trim();
                }
                if (btntype == "search")
                {
                    if (Textsearch.Text.Length > 3)
                    {
                        SerachQuries = Textsearch.Text.Trim();
                    }
                }
                if (txtToDate.Value.Length > 9 && txtFromDate.Value.Length > 9)
                {
                    FromDate = txtFromDate.Value.Trim();
                    Todate = txtToDate.Value.Trim();

                }
                dt = objHealthCampBillRequestBAL.FillHealthCampTpaInboxGrid(Scheme, zone, Hospital, Status, SerachQuries, entitycode, FromDate, Todate, condition1);
                if (dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There Is no Item To Show";
                }
                //GridEntity.DataSource = dt;
                //GridEntity.DataBind();
                string Cachekey = Session.SessionID + "_HealthCampBillTpaInboxInbox";
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHealthCampBillRequestBAL = null;
        }
    }

    private bool SearchAutovalidation()
    {
        try
        {
            string Hospital = TxtHospital.Text;
            string Hvalue = HidHospcode.Value;
            if (Hospital.Length > 3 &&Convert.ToInt64(Hvalue.Length)<1)
            {
                string cachkey = Session.SessionID + "_HealthCampBillTpaInboxInbox";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
                Lblmsg.Text = "Please Enter Proper Hospital Name !!";
                return false;
            }
            else
            {
                return true;
            }
        }
        finally
        {
        }
    }
    #endregion
}
