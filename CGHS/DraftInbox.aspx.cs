using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Threading; 

public partial class CGHS_DraftInbox : System.Web.UI.Page
{
    #region PUBLIC FIELDS
    //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    //string userID = "";
    int cacheExp = 5;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    PreauthDraftBAL objPreauthDraftBAL = null;
    EmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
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
                txtRefNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                txtUrnNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtCardNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");

                Btnsearch.Attributes.Add("OnClick", "javascript:return Validatesearch();");
                Textsearch.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('Textsearch');");
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PreauthDraftIbx";
                GridDraft.DataSourceID = "ObjectDataSource1";
                divmessage.Attributes.Remove("class"); Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    userID = Convert.ToString(Session["userid"]);
                    entitycode = Session["entitycode"].ToString();
                    entitytype = Session["entitytype"].ToString();
                    userrole = Convert.ToString(Session["userrole"]);

                    //Notifiable Disease
                    if (!Request.Url.AbsoluteUri.ToString().Contains("NotifiableDisease.aspx") && entitytype.Equals("H"))
                    {
                        string hospCode = Session["entitycode"].ToString();
                        if (userrole.ToLower().Equals("preauthorizer"))
                        {
                            PreAuthBAL objpreAuth = new PreAuthBAL();
                            string triggerMsg = objpreAuth.Trigger_Validation("masterpageload", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);

                            if (!String.IsNullOrEmpty(triggerMsg))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');window.location ='../PPN/Hospital/UI/NotifiableDisease.aspx';", true);
                            }
                        }
                    }

                    ViewState["BtnType"] = "UnProcessed";
                    //ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null ";

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }
                    getaffTPA(entitycode);
                    string payercode = ddltpa.SelectedValue.Trim();
                    //fillZone(userID);
                    FillPreauthDraft();

                    string userRole = Session["userRole"].ToString();
                    if (entitytype.Equals("H"))
                    {
                        DDLtpaZone.Visible = false;
                    }
                    if (!userRole.Equals("PayerCoordinator"))//change the role
                    {
                        BtnEmergency.Visible = false;
                        BtnEditDraft.Visible = false;
                        BtnCancel.Visible = false;
                        GridDraft.Columns[1].Visible = false;
                        GridDraft.Columns[0].Visible = false;
                    }

                    DataTable dt = new DataTable();
                    dt = objPreauthDraftBAL.GetPreatuhDraftInbox(entitycode, userrole, "emergency", payercode, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
                    if (dt.Rows.Count > 0)
                    {
                        BtnEmergency.CssClass = "";
                        BtnEmergency.BackColor = System.Drawing.Color.Red;
                        BtnEmergency.ForeColor = System.Drawing.Color.Black;
                        BtnEmergency.Font.Bold = true;
                    }
                    else
                    {
                        BtnEmergency.CssClass = "btn btn-primary btn-sm";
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
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

        if(Session["msg"] !=null)
        {
            Session.Remove("msg");
            Response.Redirect(Request.RawUrl);
        }
    }

    protected void BtnEditDraft_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = IfDraftChecked();
            if (refno.Length > 3)
            {
                //Response.Redirect("PreAuthDraftReq.aspx?refno=" + refno);
                //Response.Redirect(QueryStringModule.Encrypt("PreAuthDraftReq.aspx?refno=" + refno));
                string encryptedUrl = QueryStringModule.Encrypt("PreAuthDraftReq.aspx?refno=" + refno);
                string script = "window.open('"+encryptedUrl+"', 'blank');";
                ClientScript.RegisterStartupScript(this.GetType(), "openWindow", script, true);
            }
            else
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please Select a Draft.";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnEditDraft_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnEditDraft_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        GridDraft.Columns[1].Visible = false;
        divmessage.Attributes.Remove("class"); Lblmsg.Text = "";
        try
        {
            //ViewState["selectQuery"] = @" and PD.PROCESSED_TIME is not null and PD.CURRENT_STATUS in('SENT','CANCELLED') ";
            ViewState["BtnType"] = "Processed";
            FillPreauthDraft();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        GridDraft.Columns[1].Visible = true;
        divmessage.Attributes.Remove("class"); Lblmsg.Text = "";        
        try
        {
            //ViewState["selectQuery"] = @" and PD.PROCESSED_TIME  is null and PD.CURRENT_STATUS='UNSENT'";
            ViewState["BtnType"] = "UnProcessed";
            FillPreauthDraft();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Search";
            if (FinalValidation_Search())
            {
                FillPreauthDraft();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();

        if (userName.Contains("'"))
        {
            userName = userName.Replace("'", "''");
        }

        if (!((userName.Length > 2) || (refno.Length > 2) || (ddltpa.SelectedIndex > 0)))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please enter search input with minimum 3 characters. !!";
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = specialCharError + " in Name.";
            return false;
        }

        return true;
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        // FillPreauthDraft("UP");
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
        objPreauthDraftBAL = new PreauthDraftBAL();
        if (refno.Length > 3)
        {
            string remarks = TxtCancelremarks.Text.Trim();
            string userid = Convert.ToString(Session["userid"]);
            string CancelationType = ddCancelationType.SelectedItem.Value.Trim();
            try
            {
                string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (TxtCancelremarks.Text.Trim().Length < 2)
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please enter the Cancellation Remarks.";
                    return;
                }
                if (TxtCancelremarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCancelremarks.Text.Trim()))
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = specialCharError + " in Cancellation Remarks.";
                    return;
                }
                if (ddCancelationType.SelectedItem.Value == "select")
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please choose Cancellation Type";
                    return;
                }
                objPreauthDraftBAL.CanclePreauthDraft(remarks, refno, userid, CancelationType);
                divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = "Draft for " + refno + " has been Cancelled.";
                ModalPopupExtender2.Hide();
                FillPreauthDraft();
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("BtnCancelYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
        else
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please Select a Draft.";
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
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];

                    //hypreffno.NavigateUrl = "PreAuthReqY.aspx?refno=" + refno + "&DraftStatus=" + Status + "&IsEmergency=" + emergency;
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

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

                    Status = e.Row.Cells[7].Text.ToString();
                    if (e.Row.Cells[7].Text.Equals("CANCELLED"))
                    {
                        ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("PreAuthDraftReq.aspx?refno=" + refno + "&Status=" + Status);
                        // ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    }
                    else if (!userRole.Equals("PayerCoordinator"))//CHANGE
                    {
                        ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    }
                    if (e.Row.Cells[7].Text.Equals("EMERGENCY"))
                    {
                        ((HyperLink)e.Row.Cells[2].Controls[0]).NavigateUrl = QueryStringModule.Encrypt("PreAuthDraftReq.aspx?refno=" + refno + "&Status=" + Status);
                        ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                        //e.Row.Cells[12].Visible = false;
                    }
                    if (e.Row.Cells[7].Text.Equals("CANCELLED") || e.Row.Cells[7].Text.Equals("SENT"))
                    {
                        ((CheckBox)e.Row.Cells[1].Controls[1]).Visible = false;
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
                string cachkey = "PREAUTHDRAFT" + refno + userrole;
                Cache.Remove(cachkey);
                divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = "Preauth Draft for Ref No: " + refno + " has been Unlocked. ";
                FillPreauthDraft();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DDLentity_SelectedIndexChanged(object sender, EventArgs e)
    {
        //FillPreauthDraft("NS");
    }

    protected void BtnEmergency_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "emergency";
            FillPreauthDraft();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnEmergency_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnEmergency_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void UpdateTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "emergency";
            FillPreauthDraft();            
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("UpdateTimer_Tick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("UpdateTimer_Tick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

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

    private void FillPreauthDraft()
    {
        DataTable dt = null;
        objPreauthDraftBAL = new PreauthDraftBAL();
        try
        {
            string btnType = ViewState["BtnType"].ToString();
            string hospCode = Session["entitycode"].ToString();
            string tpaCode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
            string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Value : string.Empty;
            string userrole = Session["userrole"].ToString();
            string name = txtname.Value.Trim();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();

            dt = objPreauthDraftBAL.GetPreatuhDraftInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnNo, cardNo);

            if (dt.Rows.Count < 1)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There is No Item to Show.";
            }
            string cacheKey = "PPNPreauthDraft_" + Session.SessionID;
            Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));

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
                    BtnEmergency.CssClass = "btn btn-success btn-sm";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillPreauthDraft ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillPreauthDraft ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
