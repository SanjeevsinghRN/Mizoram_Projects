using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.Threading; 

public partial class OP_PPN_OP_ClaimInbox_RTPCR : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    OPClaimsBAL objClaimBAL = null;
    PreAuthClaimsAgingMasterBAL objPreAuthClaimsAgingMasterB = null;
    MasterTypeBAL objMasterTypeBAL = null;
    public string userID = "";
    int CacheExp = 10;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OPClaimInbox_RTPCR";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        message.Text = Session["msg"].ToString();
                    }
                    userID = Session["userid"].ToString();
                    string mastertypecode = "DCPRE";
                    string masterentitycode = "HSPRINT";
                    objMasterTypeBAL = new MasterTypeBAL();
                    string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, masterentitycode);
HelperBAL objHelperBAL = new HelperBAL();                    
statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    ViewState["BtnType"] = "PageLoad";
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        getaffTPA(userID);
                        dgrdsearch.Columns[0].Visible = false;  //Lock Unlock
                        dgrdsearch.Columns[4].Visible = false; //Zone
                        dgrdsearch.Columns[5].Visible = false;  //DC
                        //   dgrdsearch.Columns[10].Visible = false; //Aging
                        if (IsDcPreauthEnable.Equals("NO"))
                        {
                            btnUnSubmitted.Visible = false;
                        }
                        else
                        {
                            btnUnSubmitted.Visible = true;
                        }
                        btnSubmitted.Visible = true;
                        lblEntityTypeLabel.Text = "Payer/TPA";
                    }
                    else if (entitytype.Equals("T"))
                    {
                        DDLtpaZone.Visible = true;
                        getTPAZOne();
                        LoadDCDetails();
                    }

                    string userrole = Session["userrole"].ToString();
                    if (userrole.ToLower().Equals("payer financemanager") || userrole.ToLower().Equals("payer master manager"))
                    {
                        dgrdsearch.Columns[18].Visible = true;
                    }
                    else
                    {
                        dgrdsearch.Columns[18].Visible = false;
                    }
                    FillClaimsGridView();
                }
            }
        }
        finally
        {
            Session["msg"] = null;
        }       
    }

    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("T"))
            {
                dgrdsearch.Columns[11].Visible = true;
            }
            
            // ViewState["BtnType"] = "claimunsubmitted";         
            ViewState["BtnType"] = "UnProcessed";           
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNProcessed_Click(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("T"))
            {
                dgrdsearch.Columns[11].Visible = false;
            }
            ViewState["BtnType"] = "Processed";
            FillClaimsGridView();
            dgrdsearch.Columns[13].Visible = false;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


private bool FinalValidation_Search()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string category = string.Empty;
        string status = string.Empty;
        string subcategory = string.Empty;

        if (!(userName.Length > 2 || refno.Length > 2 || urnNo.Length > 2 || cardNo.Length > 2 || ddltpa.SelectedIndex > 0 || ddlTPAName.SelectedIndex > 0 || statusDDL.SelectedIndex > 0))
        {
            message.Text = "Please enter search input with minimum 3 characters or Select Hospital/Tpa or Status. !!";
            return false;
        }
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            message.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            message.Text = specialCharError + " in Name.";
            return false;
        }

        if (urnNo.Length > 0 && urnNo.Length != 22)
        {
            message.Text = "URN should be 22 digit";
            return false;
        }

        if (urnNo.Length == 22 && !objHelperBAL.checkNumeric(urnNo))
        {
            message.Text = "URN should be Integer";
            return false;
        }

        if (cardNo.Length > 0 && !objHelperBAL.checkRefNo(cardNo))
        {
            message.Text = specialCharError + " Card No.";
            return false;
        }

        return true;
    }

    protected void BTNsearch_Click1(object sender, ImageClickEventArgs e)
    {
       objClaimBAL = new OPClaimsBAL();
        DataTable globalDataTable=null;
        message.Text = "";
        ViewState["BtnType"] = "Search";
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string userName = txtname.Value.Trim().ToUpper();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            string category = string.Empty;
            string status = string.Empty;
            string subcategory = string.Empty;
            string btntype = Convert.ToString(ViewState["BtnType"]);
            if (DDLtpaZone.SelectedIndex > 0)
            {
                Session["tpaZone"] = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (FinalValidation_Search())
            {
                string entitytype = Session["entitytype"].ToString();
                string entitycode = Session["entitycode"].ToString();
                string tpaZone = Convert.ToString(Session["tpaZone"]);
                string ddlTpaZoneStr = "";
                string ddlTpaStr = "";
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    ddlTpaZoneStr = DDLtpaZone.SelectedItem.Text.Trim();
                }
                if (ddltpa.SelectedIndex > 0)
                {
                    ddlTpaStr = ddltpa.SelectedValue.Trim();
                }
                if (statusDDL.SelectedIndex != 0)
                {
                    status = statusDDL.SelectedItem.Text;
                }

                string caseType = "";
                string inwardType = "notinward";
                string rtpcrType = "rtpcr";

                string ddlTpaName = "";
                if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
                {
                    ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
                }
                if (entitytype.Equals("H"))
                {
                    inwardType = "all";
                    rtpcrType = "all";
                    globalDataTable = objClaimBAL.GetClaimsInbox_Hospital(entitycode, userrole, btntype, ddlTpaStr, refno, userName, urnNo, cardNo, status, inwardType, rtpcrType, ddlTpaName);
                }
                else
                {
                    globalDataTable = objClaimBAL.GetClaimsInboxSearch(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, subcategory,inwardType,rtpcrType, ddlTpaName);
                }

                string Cachekey = "OPClaimIbx_RTPCR_" + Session.SessionID;
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                dgrdsearch.AllowSorting = true;
                //txtname.Value = "";

                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "There is no Item to Show.";
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnUnSubmitted_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "UnSubmitted";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnUnSubmitted_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnUnSubmitted_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSubmitted_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Submitted";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmitted_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmitted_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLtpaZone.SelectedIndex > 0)
            {
                Session["tpaZone"] = DDLtpaZone.SelectedItem.Text;
            }
            else
            {
                Session["tpaZone"] = "";
            }
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "OPClaimIbx_RTPCR_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable ageDt = null;
        string entitytype = Convert.ToString(Session["entitytype"]);
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    //Added by Nithya on 7/9/2020
                    HyperLink hplink = (HyperLink)e.Row.Cells[2].Controls[0];
                    string refno = hplink.Text;                  
                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl);


                    string authtime = e.Row.Cells[8].Text.Replace("&nbsp;", "");
                    //hplink.CommandArgument = e.Row.RowIndex.ToString();
                    //if (authtime.Length > 5)
                    //{
                    //    hplink.NavigateUrl = "~/CGHS/ClaimHistory.aspx?refno=" + refno;
                    //}
                    //Msg Box    // Karthick changed on flagging  staRT 15-04-2014
                    bool IsMsgBox = true;
                    if (IsMsgBox)
                    {
                        Object ob = DataBinder.Eval(e.Row.DataItem, "INT_MSG_LASTPOSTEDBY");
                        String lastpost = ob.ToString();
                        Object obmsgstat = DataBinder.Eval(e.Row.DataItem, "INT_MSG_STATUS");
                        String lastmsg = obmsgstat.ToString();
                        Object obhid = DataBinder.Eval(e.Row.DataItem, "CLAIM_HIST_TABLE_SZ");
                        string hid = obhid.ToString();
                        Object obpn = DataBinder.Eval(e.Row.DataItem, "pr_name");
                        string patient_name = obpn.ToString();

                        ImageButton btn_msg = (ImageButton)e.Row.Cells[1].Controls[1];
                        btn_msg.ID = "imgbtn_msg";
                        btn_msg.ToolTip = "click";

                        //Added by Nithya on 8/12/2014 - trigger rules - hide flag image in viewer role
                        if (Convert.ToString(Session["userRole"]).ToLower() == "viewer")
                            btn_msg.Visible = false;

                        string intmsg_lastpostedby = lastpost;
                        string intmsg_status = lastmsg;

                        if (intmsg_lastpostedby.Length > 2)
                        {
                            ////if (intmsg_lastpostedby == Convert.ToString(Session["userid"]))
                            ////{
                            ////    btn_msg.ImageUrl = "~/images/RepliedMail.gif";
                            ////}
                            ////else
                            ////{
                            ////    if (intmsg_status.Equals("Y"))
                            ////    {
                            ////        btn_msg.ImageUrl = "~/images/UnreadMail.gif";
                            ////    }
                            ////    else
                            ////    {
                            ////        btn_msg.ImageUrl = "~/images/ReadMail.gif";
                            ////    }
                            ////}
                            btn_msg.ImageUrl = "~/images/icon-flag.png";
                            string posturl = QueryStringModule.Encrypt("../OP_CGHS/OP_TPAInternalMail.aspx?refno=" + refno + "&patientname=" + patient_name + "&hid=" + hid + "&type=CLAIMS");
                            btn_msg.OnClientClick = "javascript:window.open('" + posturl.ToString() + "');";
                        }
                        else
                        {
                            btn_msg.ImageUrl = "~/images/blank.png";
                        }

                        ////string posturl = "../../../CGHS/TPAInternalMail.aspx?refno=" + reffno + "&patientname=" + patient_name + "&hid=" + hid;
                        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + ff.ToString() + "');", true);
                        ////btn_msg.OnClientClick = "javascript:window.open('" + posturl.ToString() + "');";         
                        //btn_msg.PostBackUrl = "~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno;
                    }   //  // Karthick changed on flagging end 15-04-2014

                    string preauthstatus = e.Row.Cells[10].Text.Trim();
                    if (preauthstatus.Contains("APPROVED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(0, 100, 0);  //Green
                    }
                    else if (preauthstatus.Contains("ENHANCED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(35, 140, 35);  //Green1
                    }
                    else if (preauthstatus.Contains("DENIED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 0, 0);  //Red
                        //e.Row.Cells[14].Text = "";
                    }
                    else if (preauthstatus.Contains("CANCELLED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 50, 50); //Red1
                        //e.Row.Cells[14].Text = "";
                    }
                    else if (preauthstatus.Contains("NEED MORE INFO"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 165, 0);  //Orange 
                    }
                    else if (preauthstatus.Contains("SUBMITTED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 140, 0); //Orange1 
                    }
                    else if (preauthstatus.Contains("INFO SUBMITTED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 69, 0); //Orange2 
                    }
                    else if (preauthstatus.Contains("RECONSIDER"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 105, 180); //Pink
                    }
                    else if (preauthstatus.Contains("EMERGENCY"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 20, 147);  //Pink1
                    }
                    else if (preauthstatus.Contains("VALIDATED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(0, 0, 255);  //blue
                    }
                    if (preauthstatus.Equals("APPROVED-CLAIMS HEAD"))
                    {
                        //e.Row.Cells[14].Text = "";
                    }

                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                    string cachkey = "CLAIM" + refno + userrole;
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

                    //Aging
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    cachkey = entitycode + "EnableAgingMaster";
                    if (Cache[cachkey] == null)
                    {
                        //Payer.GetAgingMaster(entitycode);
                        objPreAuthClaimsAgingMasterB = new PreAuthClaimsAgingMasterBAL();
                        objPreAuthClaimsAgingMasterB.GetAgingMaster(entitycode);
                    }
                    if (Convert.ToString(Cache[cachkey]) == "Y")
                    {
                        string cachekey1 = entitycode + "_AgingMaster";
                        if (Cache[cachekey1] != null)
                        {
                            ageDt = new DataTable();
                            ageDt = (DataTable)Cache[cachekey1];
                            if (ageDt.Rows.Count > 0)
                            {
                                Object ob_agevalue = DataBinder.Eval(e.Row.DataItem, "AGING");
                                double agevalue = 0;
                                double.TryParse(Convert.ToString(ob_agevalue).Replace("&nbsp;", ""), out agevalue);

                                double greenthresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(5));
                                double pinkhresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(6));
                                double orangethresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(7));

                                if (agevalue < greenthresh)
                                {
                                    //e.Row.Cells[13].ForeColor = Color.Green;
                                    e.Row.Cells[12].ForeColor = Color.Green;
                                }
                                else if (agevalue < pinkhresh)
                                {
                                    e.Row.Cells[12].ForeColor = Color.DeepPink;
                                }
                                else if (agevalue < orangethresh)
                                {
                                    e.Row.Cells[12].ForeColor = Color.DarkOrange;
                                }
                                else if (agevalue >= orangethresh)
                                {
                                    e.Row.Cells[12].ForeColor = Color.Red;
                                }
                            }
                        }
                    }
                    //Aging

                    if (entitytype.Equals("T"))
                    { 
                       // dgrdsearch.Columns[""].Visible=false;
                    }
                    else if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                       dgrdsearch.Columns[1].Visible = false;
                       dgrdsearch.Columns[12].Visible = false;
                       dgrdsearch.Columns[13].Visible = false;
                       dgrdsearch.Columns[14].Visible = false;
                    }

                    HyperLink HlinkRevert = (HyperLink)e.Row.FindControl("lnkRevert");
                    HlinkRevert.Visible = false;
                    string patientname = e.Row.Cells[3].Text;
                    if (preauthstatus.ToLower().Contains("head"))
                    {
                        HlinkRevert.Visible = true;
                        HlinkRevert.NavigateUrl = "javascript:loadRevertClaimsStatus('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("reqtype", "OP"))  + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patientname)) + "')";
                    }
                }
                catch (HttpException ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    message.Text = Err_Text;
                    appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                }
                catch (Exception ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    message.Text = Err_Text;
                    appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                }
                finally
                {
                    objPreAuthClaimsAgingMasterB = null;
                    if (ageDt != null) { ageDt.Dispose(); }

                }
            }
        }
    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string refno = "";
        string type = e.CommandName.ToString().Trim();
        objClaimBAL = new OPClaimsBAL();
        int hid = 0;
        try
        {
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                refno = dgrdsearch.DataKeys[index].Values["refno"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "CLAIM" + refno + userrole;
                Cache.Remove(cachkey);
                message.Text = "OP CLAIM for Ref No: " + refno + " has been Unlocked.";
            }
            /*if (type.Equals("Refno"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                LinkButton lnkRef = dgrdsearch.Rows[index].FindControl("lnkRefid") as LinkButton;
                refno = lnkRef.Text;
                hid = objClaimBAL.GetOPClaimsMaxHID(refno);  
                string AppAmt =dgrdsearch.Rows[index].Cells[10].Text.Trim();

                if (entitytype.Equals("D") || entitytype.Equals("H"))
                {
                    //if (AppAmt.Length < 1 || AppAmt == "&nbsp;" || AppAmt.Equals("0"))
                    //{
                        //if (dgrdsearch.Rows[index].Cells[9].Text.Equals("UNSUBMITTED"))
                        //{
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('You can not submit claim request as total preauth approved amount is not more than zero');", true);
                        //}
                    //}
                    if (dgrdsearch.Rows[index].Cells[9].Text.Equals("UNSUBMITTED"))
                    {
                        string encUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno);
                        Response.Redirect(encUrl);
                    }
                    else if (dgrdsearch.Rows[index].Cells[9].Text != "UNSUBMITTED")
                    {
                        //Response.Redirect("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno + "&HID=" + hid);
                        string encUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno);
                        Response.Redirect(encUrl);
                    }
                }
                else
                {
                    //Response.Redirect("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno + "&HID=" + hid);
                    string encUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno);
                    Response.Redirect(encUrl);
                }
            }*/
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

  
    #endregion

    #region PRIVATE METHODS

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
            ddltpa.Items.Insert(0, "All");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("LoadDCDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private void getTPAZOne()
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

    private void getaffTPA(string userid)
    {
        DataTable getAffTPAdT = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_DC_AFF";

            objNewEntityBAL = new NewEntityBAL();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
                objNewEntityBAL.getaffTPA(entitycode);
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "  All ");

            if (ddltpa.Items.Count < 3)
            {
                ddltpa.ClearSelection();
                ddltpa.Enabled = false;
                ddltpa.SelectedIndex = 1;
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    private void FillClaimsGridView()
    {
        DataTable globalDataTable = null;
        objClaimBAL = new OPClaimsBAL();
         string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            globalDataTable = new DataTable();
            dgrdsearch.Columns[13].Visible = true;
            string entitycode = Session["entitycode"].ToString();
            string userrole = Convert.ToString(Session["userRole"]);
            string btnType = ViewState["BtnType"].ToString();
            string userName = txtname.Value.Trim();
            string tpazone = "";
            string tpaname = "";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (ddltpa.SelectedIndex > 0)
            {
                tpaname = ddltpa.SelectedValue.Trim();
            }
            string ddlTpaName = "";
            if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
            {
                ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
            }
            string inwardType = "notinward";
            string rtpcrType = "rtpcr";
            string Cachekey = "OPClaimIbx_RTPCR_" + Session.SessionID;
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                inwardType = "all";
                rtpcrType = "all";
                //globalDataTable = objClaimBAL.FillClaimsDCGridView(btnType, tpaname, userName, entitycode);
                globalDataTable = objClaimBAL.GetClaimsInbox_Hospital(entitycode, userrole, btnType, tpaname, "", "", "", "", "", inwardType, rtpcrType, ddlTpaName);
            }
            else
            {
                //globalDataTable = objClaimBAL.FillTPAClaimsGridView(btnType, userrole, entitycode, tpazone, tpaname, userName);
                globalDataTable = objClaimBAL.GetClaimsInbox(entitycode, userrole, btnType, "", tpazone, tpaname, "", "", "",inwardType,rtpcrType, ddlTpaName);
            }


            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show ";
            }
        }
        finally
        {
            objClaimBAL = null;

            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }
    #endregion
    
}
