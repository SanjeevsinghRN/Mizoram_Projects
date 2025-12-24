using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class OP_CGHS_OP_EmergencyDraftInbox : System.Web.UI.Page
{
    #region PUBLIC FIELDS
    int cacheExp = 5;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    OPEmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = new HelperBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string userID = "";
        string userrole = "";
        string entitycode = "";
        string entitytype = "";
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
                Btnsearch.Attributes.Add("OnClick", "javascript:return Validatesearch();");
                Textsearch.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('Textsearch');");
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "EmergencyPreauthDraftIbxOP";
                GridDraft.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    userID = Convert.ToString(Session["userid"]);
                    entitycode = Session["entitycode"].ToString();
                    entitytype = Session["entitytype"].ToString();
                    userrole = Convert.ToString(Session["userrole"]);
                    ViewState["btn_type"] = "unprocessed";
                    ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null ";

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }
                    getaffTPA(entitycode);
                    string payercode = ddltpa.SelectedValue.Trim();
                    //fillZone(userID);
                    FillEmergencyPreauthDraft();

                    string userRole = Session["userRole"].ToString();
                    if (entitytype.Equals("T"))
                    {
                        DDLtpaZone.Visible = false;
                    }
                    if (userRole.Equals("Payer Viewer"))//change the role
                    {
                        BtnEditDraft.Visible = true;
                        BtnCancel.Visible = true;
                        //GridDraft.Columns[1].Visible = true;
                        //GridDraft.Columns[0].Visible = true;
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

    protected void BtnEditDraft_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = IfDraftChecked();
            if (refno.Length > 3)
            {
                string urlencode = QueryStringModule.Encrypt("OP_Emergency_PreauthDraft.aspx?refno=" + refno);
                Response.Redirect(urlencode);
            }
            else
            {
                Lblmsg.Text = "Please Select a Draft.";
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

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        GridDraft.Columns[1].Visible = false;
        Lblmsg.Text = "";
        ViewState["btn_type"] = "processed";
        //string userRole = Session["userrole"].ToString().Trim();
        try
        {
            ViewState["selectQuery"] = @" and PD.PROCESSED_TIME is not null and PD.CURRENT_STATUS in('UNSENT','CANCELLED') ";
            FillEmergencyPreauthDraft();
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

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        GridDraft.Columns[1].Visible = true;
        Lblmsg.Text = "";
        ViewState["btn_type"] = "unprocessed";
        try
        {
            ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null and PD.CURRENT_STATUS='EMERGENCY'";
            FillEmergencyPreauthDraft();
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

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btn_type"] = "search";
        try
        {
            string searchstr = Textsearch.Text.Trim();
            
            if (searchstr.Length > 2)
            {
                FillEmergencyPreauthDraft();
            }
            else
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters.";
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

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillEmergencyPreauthDraft();
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
    }

    protected void GridDraft_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        string refno = IfDraftChecked();
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        if (refno.Length > 3)
        {
            string remarks = TxtCancelremarks.Text.Trim();
            string userid = Convert.ToString(Session["userid"]);
            try
            {
                string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (TxtCancelremarks.Text.Trim().Length < 2)
                {
                    Lblmsg.Text = "Please enter the Cancellation Remarks.";
                    return;
                }
                if (TxtCancelremarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCancelremarks.Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in Cancellation Remarks.";
                    return;
                }
                objEmergencyPreauthDraftBAL.CancleEmergencyPreauthDraft(remarks, refno, userid);
                Lblmsg.Text = "Emergency Preauth Draft for " + refno + " has been Cancelled.";
                FillEmergencyPreauthDraft();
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
        else
        {
            Lblmsg.Text = "Please Select a Draft.!";
        }
    }

    protected void GridDraft_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            string refno = "";
            string Status = "";
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userRole = Session["userRole"].ToString();
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[2].Controls[0];
                    refno = hypreffno.Text.Trim();
                    Status = e.Row.Cells[7].Text.Replace("&nbsp;", "");
                    hypreffno.NavigateUrl = "~/OP_CGHS/OP_Emergency_PreauthDraft.aspx?refno=" + refno + "&DraftStatus=" + Status;
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    HyperLink auditTrials = (HyperLink)e.Row.Cells[13].Controls[0];
                    auditTrials.NavigateUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_EmergencyPreauthAuditrial.aspx?refno=" + refno);

                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                    string cachkey = "PREAUTHDRAFT" + refno + userrole;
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

                    //Status = e.Row.Cells[7].Text.ToString();
                    if (e.Row.Cells[7].Text.Equals("CANCELLED"))
                    {
                        ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("OP_Emergency_PreauthDraft.aspx?refno=" + refno + "&Status=" + Status);
                         ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    }
                    //else if (!userRole.Equals("PayerCoordinator"))//CHANGE
                    //{
                    //    ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    //}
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

    protected void GridDraft_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        //DataTable dt = null;
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GridDraft.DataKeys[index].Values["REFNO"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "PREAUTHDRAFT" + refno + userrole;
                Cache.Remove(cachkey);
                Lblmsg.Text = "Emergency Preauth Draft for Ref No: " + refno + " has been Unlocked. ";
                FillEmergencyPreauthDraft();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void DDLentity_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillEmergencyPreauthDraft();
    }
    #endregion

    #region PRIVATE METHODS
    private void fillZone(string Payercode)
    {
        objZoneBAL = new ZoneBAL();
        bool isfound = false;
        DataTable zonedt = null;
        try
        {
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Contains(Payercode))//TPA SHOULD COME FROM DDL
                {
                    isfound = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (int j = 0; j < Zonename.Length; j++)
                    {
                        DDLtpaZone.Items.Insert(j, Zonename[j]);
                        DDLtpaZone.Items[j].Value = Zonename[j];
                    }
                    break;
                }
            }

            if (!isfound)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = zonedt.Columns[0].ToString();
                DDLtpaZone.DataValueField = zonedt.Columns[0].ToString();
                DDLtpaZone.DataBind();
            }
            DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            DDLtpaZone.Items[0].Value = "0";
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }

    public void getaffTPA(string userID)
    {
        //hospOdr["entitycode"].ToString();
        string entitycode = userID;
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, " All ");
            if (ddltpa.Items.Count < 3)
            {
                //ddltpa.SelectedItem.Text = "SAST";
                ddltpa.ClearSelection();
                ddltpa.SelectedIndex = 1;
                ddltpa.Enabled = false;
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private void FillEmergencyPreauthDraft()
    {
        DataTable dt = null;
        objEmergencyPreauthDraftBAL = new OPEmergencyPreauthDraftBAL();
        string SerachQuries = "";
        string TpaCode = "";
        string zone = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["btn_type"]);
        string userRole = Session["userrole"].ToString().Trim();
        string condition1 = "";
        try
        {
            if (btntype != "search")
            {
                condition1 = Convert.ToString(ViewState["selectQuery"]).Trim();
            }
            if (ddltpa.SelectedIndex > 0)
            {
                TpaCode = ddltpa.SelectedValue.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                zone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (btntype == "search")
            {
                if (Textsearch.Text.Length > 2)
                {
                    SerachQuries = Textsearch.Text.Trim();
                }
            }
            if (!objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()) && Textsearch.Text.Trim().Length > 0)
            {
                Lblmsg.Text = "Please Remove Special characters in Search.";
                return;
            }

            dt = objEmergencyPreauthDraftBAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show";
            }
            string cacheKey = "EmergencyPreauthDraftOP_" + Session.SessionID;
            Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private string IfDraftChecked()
    {
        string refno = "";
        bool isChecked = false;
        GridViewRow row = null;

        for (int i = 0; i < GridDraft.Rows.Count; i++)
        {
            row = GridDraft.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                Control c = row.Cells[2].Controls[0];
                HyperLink hl = new HyperLink();
                hl = (HyperLink)c;
                refno = hl.Text;
                break;
            }
        }

        return refno;
    }
    #endregion
}
