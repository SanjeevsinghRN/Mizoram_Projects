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
using System.Threading;

public partial class OP_CGHS_OP_DraftInbox : System.Web.UI.Page
{
    #region PUBLIC FIELDS
    int cacheExp = 5;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    OPPreauthDraftBAL objOPPreauthDraftBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OPPreauthDraftIbx";
                GridDraft.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    userID = Convert.ToString(Session["userid"]);
                    entitycode = Convert.ToString(Session["entitycode"]);
                    entitytype = Convert.ToString(Session["entitytype"]);
                    userrole = Convert.ToString(Session["userrole"]);
                    ViewState["btn_type"] = "unprocessed";
                    ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null ";

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }

                    string userRole = Convert.ToString(Session["userRole"]);
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        getaffTPA(entitycode);
                        string payercode = ddltpa.SelectedValue.Trim();
                        FillPreauthDraft();
                        if (!userRole.Equals("OP PayerCoordinator"))
                        {
                            BtnEmergency.Visible = false;
                            BtnEditDraft.Visible = false;
                            BtnCancel.Visible = false;
                            GridDraft.Columns[1].Visible = false;
                            Div_note.Visible = false;
                        }
                        GridDraft.Columns[0].Visible = false;

                        DataTable dt = new DataTable();
                        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
                        dt = objOPPreauthDraftBAL.GetPreatuhDraftInbox(entitycode, userrole, "emergency", payercode, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
                        if (dt.Rows.Count > 0)
                        {
                            BtnEmergency.CssClass = "";
                            BtnEmergency.BackColor = System.Drawing.Color.Red;
                            BtnEmergency.ForeColor = System.Drawing.Color.Black;
                            BtnEmergency.Font.Bold = true;
                        }
                        else
                        {
                            BtnEmergency.CssClass = "formbutton";
                        }
                    }
                    
                    else if (entitytype.Equals("T"))
                    {
                        
                        if (userRole.Equals("OP PayerCoordinatorViewer"))
                        {
                            LoadDCDetails();
                            FillPreauthDraftViewerGrid();
                            DDLtpaZone.Visible = true;
                            fillZone(entitycode);
                            DDLtpaZone.Visible = true;
                            BtnCancel.Visible = false;
                            BtnEditDraft.Visible = false;
                            GridDraft.Columns[1].Visible = false;
                            GridDraft.Columns[0].Visible = false;
                            Div_note.Visible = true;
                        }
                        else
                        {
                            DDLtpaZone.Visible = false;
                        }
                    }

                    //Added by Nithya on 07/12/2016
                    string freeze_setting = string.Empty;
                    string mastertypeEntitycode = "HSPRINT";
                    string mastertypecode = "FZREF";
                    MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
                    DataTable dt1 = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
                    if (dt1.Rows.Count > 0)
                    {
                        ViewState["freeze_cases"] = dt1.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";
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
        string Status = "";
        string refno = "";
        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        try
        {
            refno = IfDraftChecked();
            Status = objOPPreauthDraftBAL.DraftCurrentstatus(refno);
            if (refno.Length > 3)
            {
                if (Status.Equals("CANCELLED"))
                {
                    Response.Redirect(QueryStringModule.Encrypt("OP_PreAuthRequest.aspx?refno=" + refno + "&CancelledDraftStatus=" + Status));
                }
                else if (Status.Equals("EMERGENCY"))
                {
                    Response.Redirect(QueryStringModule.Encrypt("OP_PreAuthRequest.aspx?refno=" + refno + "&DraftStatus=EMERGENCY"));
                }
                else
                {
                    //Response.Redirect("OP_PreAuthRequest.aspx?refno=" + refno + "&DraftStatus=" + Status);
                    Response.Redirect(QueryStringModule.Encrypt("OP_PreAuthRequest.aspx?refno=" + refno));
                }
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
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userrole = Convert.ToString(Session["userrole"]);
        try
        {
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                GridDraft.Columns[1].Visible = false;
                Lblmsg.Text = "";
                ViewState["btn_type"] = "processed";

                ViewState["selectQuery"] = @" and PD.PROCESSED_TIME is not null and PD.CURRENT_STATUS in('SENT','CANCELLED') ";
                FillPreauthDraft();
            }
            else if (entitytype.Equals("T"))
            {
                if (userrole.Equals("OP PayerCoordinatorViewer"))
                {
                    GridDraft.Columns[0].Visible = false;
                    Lblmsg.Text = "";
                    ViewState["btn_type"] = "processed";

                    ViewState["selectQuery"] = @" and PD.PROCESSED_TIME is not null and PD.CURRENT_STATUS in('SENT','CANCELLED') ";
                    FillPreauthDraftViewerGrid();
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

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userrole = Convert.ToString(Session["userrole"]);

        
        Lblmsg.Text = "";
        ViewState["btn_type"] = "unprocessed";
       
        try
        {
            ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null and PD.CURRENT_STATUS='UNSENT'";
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                FillPreauthDraft();
                GridDraft.Columns[1].Visible = true;
            }
            else if (entitytype.Equals("T"))
            {
                if (userrole.Equals("OP PayerCoordinatorViewer"))
                {
                    FillPreauthDraftViewerGrid();
                    GridDraft.Columns[0].Visible = false;
                    GridDraft.Columns[1].Visible = false;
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

    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();

        if (userName.Contains("'"))
        {
            userName = userName.Replace("'", "''");
        }

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0)))
        {
            Lblmsg.Text = "Please enter search input with minimum 3 characters or Select Status. !!";
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            Lblmsg.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            Lblmsg.Text = specialCharError + " in Name.";
            return false;
        }

        if (urnNo.Length > 0 && !objHelperBAL.checkSpecialChar(urnNo))
        {
            Lblmsg.Text = specialCharError + " in urnNo.";
            return false;
        }

        if (cardNo.Length > 0 && !objHelperBAL.checkSpecialChar(cardNo))
        {
            Lblmsg.Text = specialCharError + " in CardNo.";
            return false;
        }

        return true;
    }
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userrole = Convert.ToString(Session["userrole"]);
        Lblmsg.Text = "";
        ViewState["btn_type"] = "search";
        try
        {
            string searchstr = Textsearch.Text.Trim();

            if (FinalValidation_Search())
            {
                if (entitytype.Equals("D") || entitytype.Equals("H"))
                {
                    FillPreauthDraft();
                }
                else if (entitytype.Equals("T"))
                {
                    FillPreauthDraftViewerGrid();
                }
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
        string userrole = Convert.ToString(Session["userrole"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                FillPreauthDraft();
            }
            else if (entitytype.Equals("T"))
            {
                FillPreauthDraftViewerGrid();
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
        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        if (refno.Length > 3)
        {
            string remarks = TxtCancelremarks.Text.Trim();
            string userid = Convert.ToString(Session["userid"]);
            try
            {
                string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (remarks.Length < 3)
                {
                    Lblmsg.Text = "Please enter cancellation remarks with minimum 3 characters.";
                    return;
                }
                if (!objHelperBAL.checkSpecialChar(remarks) && remarks.Length > 0)
                {
                    Lblmsg.Text = specialCharError + " in cancellation remarks.";
                    return;
                }

                objOPPreauthDraftBAL.CanclePreauthDraft(remarks, refno, userid);
                Lblmsg.Text = "Draft for " + refno + " has been Cancelled.";
                FillPreauthDraft();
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
            Lblmsg.Text = "Please Select a Draft.";
        }
    }

    protected void GridDraft_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            string refno = "";
            string Status = "";
            string mastertypecode = "DCPRE";
            string mastertypeentitycode = "HSPRINT";
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userRole = Convert.ToString(Session["userRole"]);
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[2].Controls[0];
                    refno = hypreffno.Text.Trim();
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                    string cachkey = "OP_PREAUTHDRAFT" + refno + userrole;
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

                    Status = e.Row.Cells[7].Text.ToString();
                    if (Status.Equals("SENT") || Status.Equals("CANCELLED"))
                    {
                        ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    }
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        hypreffno.NavigateUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimSubmit.aspx?refno=" + refno + "&DraftStatus=" + Status);
                        if (e.Row.Cells[7].Text.Equals("CANCELLED"))
                        {
                            ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("OP_ClaimSubmit.aspx?refno=" + refno + "&DraftStatus=" + Status);
                        }
                        else if (!userRole.Equals("OP PayerCoordinator"))
                        {
                            ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                        }
                    }
                    else
                    {
                        if (e.Row.Cells[7].Text.Equals("CANCELLED"))
                        {
                            ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("OP_PreAuthRequest.aspx?refno=" + refno + "&DraftStatus=" + Status);
                        }
                        else if (!userRole.Equals("OP PayerCoordinator"))
                        {
                            ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                        }
                    }
                    if (userrole.Equals("OP PayerCoordinatorViewer"))
                    {
                        string hospcode = GridDraft.DataKeys[e.Row.RowIndex].Values[1].ToString();
                        ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("OP_ClaimSubmit.aspx?refno=" + refno + "&DraftStatus=" + Status + "&Hospcode=" + hospcode);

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

    protected void GridDraft_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = GridDraft.DataKeys[index].Values["REFNO"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "OP_PREAUTHDRAFT" + refno + userrole;
                Cache.Remove(cachkey);
                Lblmsg.Text = "Preauth Draft for Ref No: " + refno + " has been Unlocked.";
               // FillPreauthDraft();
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

    protected void DDLentity_SelectedIndexChanged(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userrole"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                FillPreauthDraft();
            }
            else if(entitytype.Equals("T"))
            {
                FillPreauthDraftViewerGrid();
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
    #endregion

    #region PRIVATE METHODS
    private void fillZone(string Payercode)
    {

        objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {

                    Application["TPAZONE"] = (DataTable)Cache["AffZone"];
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    public void getaffTPA(string userID)
    {
         string entitycode = userID;
        string keyEntityCodeCahe = entitycode + "_DC_AFF";
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, " All ");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private void FillPreauthDraft()
    {
        DataTable dt = null;
        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        /*string SerachQuries = "";
        string TpaCode = "";
        string zone = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["btn_type"]);
        string userRole = Convert.ToString(Session["userrole"]);
        string condition1 = "";*/

        try
        {
            /*if (btntype != "search")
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
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (!objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()) && Textsearch.Text.Trim().Length > 0)
            {
                Lblmsg.Text = specialCharError + " in Search.";
                return;
            }
            dt = objOPPreauthDraftBAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
            */

            string btnType = ViewState["btn_type"].ToString();
            string hospCode = Session["entitycode"].ToString();
            string tpaCode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
            string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Value : string.Empty;
            string userrole = Session["userrole"].ToString();
            string name = txtname.Value.Trim();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            dt = objOPPreauthDraftBAL.GetPreatuhDraftInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnNo, cardNo);
            
            string cacheKey = "OP_PPNPreauthDraft_" + Session.SessionID;
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show.";
                Cache.Remove(cacheKey);
            }
            else
            {
                Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            }

            if (btnType.ToLower().Equals("emergency"))
            {
                if (dt.Rows.Count > 0)
                {
                    BtnEmergency.CssClass = "";
                    BtnEmergency.BackColor = System.Drawing.Color.Red;
                    BtnEmergency.ForeColor = System.Drawing.Color.Black;
                    BtnEmergency.Font.Bold = true;
                }
                else
                {
                    BtnEmergency.CssClass = "formbutton";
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

    private void LoadDCDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_OP_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.GetDiagnosticCenterDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            ddltpa.DataSource = getAffHospDT;
            ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "All Hospitals");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private void FillPreauthDraftViewerGrid()
    {
        DataTable dt = null;
        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        string SerachQuries = "";
        string hospcode = "";
        string zone = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["btn_type"]);
        string userRole = Convert.ToString(Session["userrole"]);
        string condition1 = "";
        try
        {
            if (btntype != "search")
            {
                condition1 = Convert.ToString(ViewState["selectQuery"]).Trim();
            }
            if (ddltpa.SelectedIndex > 0)
            {
                hospcode = ddltpa.SelectedValue.Trim();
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
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (!objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()) && Textsearch.Text.Trim().Length > 0)
            {
                Lblmsg.Text =  specialCharError + " in Search.";
                return;
            }
            dt = objOPPreauthDraftBAL.FillPreauthDraftViewerGrid(hospcode, zone, SerachQuries, entitycode, condition1, btntype);
            string cacheKey = "OP_PPNPreauthDraft_" + Session.SessionID;
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show.";
                Cache.Remove(cacheKey);
            }
            else
            {
                Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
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
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void BtnEmergency_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btn_type"] = "emergency";
            FillPreauthDraft();
        }
        catch (ThreadAbortException ex)
        {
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

    protected void UpdateTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            ViewState["btn_type"] = "emergency";
            FillPreauthDraft();
        }
        catch (ThreadAbortException ex)
        {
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

    #endregion
}
