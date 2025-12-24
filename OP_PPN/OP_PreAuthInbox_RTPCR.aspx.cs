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
using System.Drawing; 
using System.Threading;

public partial class OP_PPN_OP_PreAuthInbox_RTPCR : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    MemberPreAuthBAL objMemberPreAuth = new MemberPreAuthBAL();
    OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();
    PreAuthClaimsAgingMasterBAL objPreAuthClaimsAgingMaster = new PreAuthClaimsAgingMasterBAL();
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
        string userID = Convert.ToString(Session["userid"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userrole = Convert.ToString(Session["userRole"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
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
                //message.Text = "";
                LBLmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OPHospTpaInbox_RTPCR";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    statusDDL.Items.AddRange(objHelperBAL.GetAllPreAuthStatus());
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        DDLtpaZone.Visible = false;
                        lblType.Text = "Payer";
                        getaffTPA(userID);

                        dgrdsearch.Columns[0].Visible = false;
                        dgrdsearch.Columns[1].Visible = false;

                        dgrdsearch.Columns[7].Visible = false;
                        dgrdsearch.Columns[9].Visible = false;
                        dgrdsearch.Columns[10].Visible = false;
                        dgrdsearch.Columns[11].Visible = false;
                        dgrdsearch.Columns[16].Visible = false;

                        dgrdsearch.Columns[14].Visible = false;
                        dgrdsearch.Columns[15].Visible = false;

                    }
                    else if (entitytype.Equals("T"))
                    {
                        ViewState["searchQuery"] = " and a.datetime_new >getdate()-16 ";
                        //getAffHospitals();
                        getProviderDetails();
                        DDLtpaZone.Visible = true;
                        getTPAZOne();
                        lblType.Text = "Diagnostic Center";
                        dgrdsearch.Columns[6].Visible = false;
                        dgrdsearch.Columns[8].Visible = false;
                    }
                    FillPreAuthGridViewNew();
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNunprocessed_ServerClick(object sender, EventArgs e)
    {
        LBLmsg.Text = "";
        try
        {
            ViewState["PreAuth_BtnType"] = "UnProcessed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridViewNew();
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNprocessed_ServerClick(object sender, EventArgs e)
    {
        LBLmsg.Text = "";
        try
        {
            ViewState["PreAuth_BtnType"] = "Processed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridViewNew();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnall_ServerClick(object sender, EventArgs e)
    {
        LBLmsg.Text = "";
        try
        {
            ViewState["PreAuth_BtnType"] = "AllTransaction";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridViewNew();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string category = string.Empty;
        string status = string.Empty;
        string subcategory = string.Empty;
        

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (ddlTPAName.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0)))
        {
            LBLmsg.Text = "Please enter search input with minimum 3 characters or Select Hospital or Package Category or Status. !!";
            return false;
        }
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            LBLmsg.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            LBLmsg.Text = specialCharError + " in Name.";
            return false;
        }

        if (urnNo.Length > 0 && urnNo.Length != 22)
        {
            LBLmsg.Text = "URN should be 22 digit";
            return false;
        }

        if (urnNo.Length == 22 && !objHelperBAL.checkNumeric(urnNo))
        {
            LBLmsg.Text = "URN should be Integer";
            return false;
        }

        if (cardNo.Length > 0 && !objHelperBAL.checkRefNo(cardNo))
        {
            LBLmsg.Text = specialCharError + " Card No.";
            return false;
        }

        return true;
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            string userName = txtname.Value.Trim().ToUpper();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            string category = string.Empty;
            string status = string.Empty;
            string subcategory = string.Empty;
            if (FinalValidation_Search())
            {
                ViewState["PreAuth_BtnType"] = "Search";
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    string tpaZone = DDLtpaZone.SelectedItem.Text;
                    tpaZone = tpaZone.Trim();
                    int zoneIndex = DDLtpaZone.SelectedIndex;
                    Session.Add("tpaZone", tpaZone);
                    Session.Add("zoneIndex", zoneIndex);
                }
                else
                {
                    Session.Add("tpaZone", "");
                }
                string btntype = Convert.ToString(ViewState["PreAuth_BtnType"]);
                if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (ddlTPAName.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0) ))
                {
                    LBLmsg.Text = "Please enter search input with minimum 3 characters or Select Hospital. !!";
                }
                else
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

                    string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                    dgrdsearch.Columns[16].Visible = true;          // Karthick changed on flagging 15-04-2014
                    string caseType = "all";
                    string inwardType = "notinward";
                    string rtpcrType = "rtpcr";
                    string ddlTpaName = "";
                    if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
                    {
                        ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
                    }

                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        inwardType = "all";
                        rtpcrType = "all";
                        globalDataTable = objOPPreAuthBAL.GetPeratuhInboxSearch_Hospital(entitycode, refno, userName, urnNo, cardNo, ddlTpaStr, inwardType, rtpcrType, ddlTpaName);
                    }
                    else if (entitytype.Equals("T"))
                    {
                        dgrdsearch.Columns[14].Visible = true;
                        globalDataTable = objOPPreAuthBAL.GetPeratuhInboxSearch(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, subcategory, inwardType, rtpcrType, ddlTpaName);
                    }

                    string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
                    Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    dgrdsearch.AllowSorting = true;
                    txtname.Value = "";

                    if (globalDataTable.Rows.Count < 1)
                    {
                        LBLmsg.Text = "There is no Item to Show !!";
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "refno");
                    //LinkButton hplink = (LinkButton)e.Row.FindControl("lnkRefid") as LinkButton;
                    //hplink.CommandArgument = e.Row.RowIndex.ToString();

                    Object ob_status = DataBinder.Eval(e.Row.DataItem, "mailstatus");
                    string reffno = ob_reffno.ToString();
                    String status = ob_status.ToString();

                    //Added by Nithya on 7/9/2020
                    HyperLink hplink = (HyperLink)e.Row.Cells[4].Controls[0];
                    string refno = hplink.Text;
                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl);

                    //Mail Box
                    bool IsMailBox = true;
                    if (IsMailBox)
                    {
                        Object ob = DataBinder.Eval(e.Row.DataItem, "lastpostedby");
                        String lastpost = ob.ToString();
                        ImageButton btn = (ImageButton)e.Row.Cells[2].Controls[1];
                        btn.ID = "ImageButton1";
                        btn.ToolTip = "click";
                        if (Convert.IsDBNull(ob))
                        {
                            btn.ImageUrl = "~/images/Readmail.gif";
                        }
                        else
                        {
                            if (lastpost.Equals(Session["userid"].ToString()))
                            {
                                btn.ImageUrl = "~/images/RepliedMail.gif";
                            }
                            else
                            {
                                if (status.Equals("new"))
                                {
                                    btn.ImageUrl = "~/images/UnreadMail.gif";
                                }
                                else
                                {
                                    btn.ImageUrl = "~/images/ReadMail.gif";
                                }
                            }
                        }
                        btn.PostBackUrl = QueryStringModule.Encrypt("~/OP_PPN/OP_MessageBox.aspx?refno=" + reffno);
                    }
                    //Msg Box    // Karthick changed on flagging  staRT 23-05-2018
                    bool IsMsgBox = true;
                    if (IsMsgBox)
                    {
                        Object ob = DataBinder.Eval(e.Row.DataItem, "INT_MSG_LASTPOSTEDBY");
                        String lastpost = ob.ToString();
                        Object obmsgstat = DataBinder.Eval(e.Row.DataItem, "INT_MSG_STATUS");
                        String lastmsg = obmsgstat.ToString();
                        Object obhid = DataBinder.Eval(e.Row.DataItem, "HIST_TABLE_SIZE");
                        string hid = obhid.ToString();
                        Object obpn = DataBinder.Eval(e.Row.DataItem, "pr_name");
                        string patient_name = obpn.ToString();

                        ImageButton btn_msg = (ImageButton)e.Row.Cells[3].Controls[1];
                        btn_msg.ID = "imgbtn_msg";
                        btn_msg.ToolTip = "click";

                        //Added by Nithya on 8/12/2014 - trigger rules - hide flag image in viewer role
                        if (Convert.ToString(Session["userRole"]).ToLower().Contains("viewer"))
                            btn_msg.Visible = false;

                        string intmsg_lastpostedby = lastpost;
                        string intmsg_status = lastmsg;

                        if (intmsg_lastpostedby.Length > 2)
                        { 
                            btn_msg.ImageUrl = "~/images/icon-flag.png";
                            string posturl = QueryStringModule.Encrypt("../OP_CGHS/OP_TPAInternalMail.aspx?refno=" + reffno + "&patientname=" + patient_name + "&hid=" + hid + "&type=OPPREAUTH");
                            btn_msg.OnClientClick = "javascript:window.open('" + posturl.ToString() + "');";
                        }
                        else
                        {
                            btn_msg.ImageUrl = "~/images/blank.png";
                        } 
                    }
                    string preauthstatus = e.Row.Cells[12].Text.Trim();
                    //HyperLink lnkRefno = (HyperLink)e.Row.Cells[3].Controls[0];
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        //lnkRefno.NavigateUrl = "~/OP_PPN/OP_PreAuthProcessView.aspx?refno=" + reffno; ;
                        if (!(preauthstatus.Equals("APPROVED") || preauthstatus.Equals("ENHANCED") || preauthstatus.Equals("DENIED") || preauthstatus.Equals("NEED MORE INFO") || preauthstatus.Equals("CANCELLED")))
                        {
                            e.Row.Cells[8].Text = "";
                        }
                    }
                    else if (entitytype.Equals("T"))
                    {
                        //lnkRefno.NavigateUrl = "~/OP_PPN/OP_PreAuthProcessView.aspx?refno=" + reffno; ;

                        //Staus color codes
                        preauthstatus = e.Row.Cells[12].Text.Trim();
                        if (preauthstatus.Contains("APPROVED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(0, 100, 0);  //Green
                            //e.Row.Cells[15].Text = "";
                        }
                        else if (preauthstatus.Contains("ENHANCED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(35, 140, 35);  //Green1
                           // e.Row.Cells[15].Text = "";
                        }
                        else if (preauthstatus.Contains("DENIED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 0, 0);  //Red
                            //e.Row.Cells[15].Text = "";
                        }
                        else if (preauthstatus.Contains("CANCELLED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 50, 50); //Red1
                            //e.Row.Cells[15].Text = "";
                        }
                        else if (preauthstatus.Contains("NEED MORE INFO"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 165, 0);  //Orange 
                        }
                        else if (preauthstatus.Contains("SUBMITTED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 140, 0); //Orange1 
                        }
                        else if (preauthstatus.Contains("INFO SUBMITTED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 69, 0); //Orange2 
                        }
                        else if (preauthstatus.Contains("RECONSIDER"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 105, 180); //Pink
                        }
                        else if (preauthstatus.Contains("EMERGENCY"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(255, 20, 147);  //Pink1
                        }
                        else if (preauthstatus.Contains("VALIDATED"))
                        {
                            e.Row.Cells[12].ForeColor = Color.FromArgb(0, 0, 255);  //blue
                        }
                        //Staus color codes

                        //Locking
                        Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                        lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                        string userID = Convert.ToString(Session["userid"]);
                        string userrole = Convert.ToString(Session["userRole"]);
                        System.Web.UI.WebControls.ImageButton imglock = (System.Web.UI.WebControls.ImageButton)e.Row.Cells[1].Controls[1];

                        string cachkey = "PREAUTH" + reffno + userrole;
                        if (userrole.Contains("Head"))
                        {
                            cachkey = "PREAUTH" + reffno + "Claims Head";
                        }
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
                                lnkUnLock.Visible = true;
                            }
                        }
                        else
                        {
                            imglock.Visible = false;
                        }
                        //Locking

                        //Aging
                        int hr = 0;
                        int min = 0;
                        int day = 0;
                        string[] arrAgeing;
                        string[] arrTime;
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        cachkey = entitycode + "EnableAgingMaster";
                        if (Cache[cachkey] == null)
                        {
                            objPreAuthClaimsAgingMaster.GetAgingMaster(entitycode);
                        }
                        if (Convert.ToString(Cache[cachkey]) == "Y")
                        {
                            string cachekey1 = entitycode + "_AgingMaster";
                            if (Cache[cachekey1] != null)
                            {
                                ageDt = (DataTable)Cache[cachekey1];
                                if (ageDt.Rows.Count > 0)
                                {
                                    Object ob_agevalue = DataBinder.Eval(e.Row.DataItem, "AGING");
                                    double agevalue = 0;
                                    double.TryParse(Convert.ToString(ob_agevalue).Replace("&nbsp;", ""), out agevalue);
                                    arrAgeing = ob_agevalue.ToString().Split(' ');
                                    if (arrAgeing.Length > 0)
                                    {
                                        int.TryParse(Convert.ToString(arrAgeing[0]).Replace("&nbsp;", ""), out day);
                                        hr = day * 24;
                                        agevalue = hr;
                                    }
                                    if (arrAgeing.Length > 0)
                                    {
                                        arrTime = arrAgeing[1].Split(':');
                                        if (arrTime.Length > 0)
                                        {

                                            int.TryParse(Convert.ToString(arrTime[0]).Replace("&nbsp;", ""), out min);
                                            hr = hr + min;
                                            agevalue = hr;
                                        }
                                    }




                                    double greenthresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(1));
                                    double pinkhresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(2));
                                    double orangethresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(3));
                                    //double greenthresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(0));
                                    //double pinkhresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(1));
                                    //double orangethresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(2));
                                    //string a = (string)e.Row.Cells[13].Text;            //aging
                                    if (agevalue < greenthresh)
                                    {
                                        e.Row.Cells[14].ForeColor = Color.Green;
                                    }
                                    else if (agevalue < pinkhresh)
                                    {
                                        e.Row.Cells[14].ForeColor = Color.DeepPink;
                                    }
                                    else if (agevalue < orangethresh)
                                    {
                                        e.Row.Cells[14].ForeColor = Color.DarkOrange;
                                    }
                                    else if (agevalue >= orangethresh)
                                    {
                                        e.Row.Cells[14].ForeColor = Color.Red;
                                    }
                                }
                            }
                        }
                        //Aging
                    }
                }
            }
   catch (ThreadAbortException ex)
   {
   }
            catch (HttpException ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
            finally
            {
                if (ageDt != null) ageDt.Dispose();
            }
        }
    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = dgrdsearch.DataKeys[index].Values["refno"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "PREAUTH" + refno + userrole;
                Cache.Remove(cachkey);
                // Session["msg"] = "Preauth for Ref No: " + refno + " has been Unlocked !! ";
                LBLmsg.Text = "Preauth for Ref No: " + refno + " has been Unlocked.";
            }
            /*if (type.Equals("Refno"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                LinkButton lnkRef = dgrdsearch.Rows[index].FindControl("lnkRefid") as LinkButton;
                string refno = lnkRef.Text;
                Response.Redirect(QueryStringModule.Encrypt("~/OP_PPN/OP_PreAuthProcessView.aspx?refno=" + refno));
            }*/
        }
   catch (ThreadAbortException ex)
   {
   }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPreAuthGridViewNew();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
   catch (ThreadAbortException ex)
   {
   }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLtpaZone.SelectedIndex == 0)
            {
                Session.Add("tpaZone", "");
            }
            else
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }

            FillPreAuthGridViewNew();
        }
   catch (ThreadAbortException ex)
   {
   }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void getaffTPA(string userid)
    {
        string entitycode = Session["entitycode"].ToString(); //hospOdr["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_DC_AFF";
        DataTable getAffTPAdT = null;
        string selectQuery = "";
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            getAffTPAdT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode); //Helper.GetDataTableGiveSql(selectQuery);//new DataTable();
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(45));
            }
            else
            {
                getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            }
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, " All ");

            if (ddltpa.Items.Count < 3)
            {
                ddltpa.ClearSelection();
                ddltpa.Enabled = false;
                ddltpa.SelectedIndex = 1;
            }
        }
        finally
        {
            if (getAffTPAdT != null) { getAffTPAdT.Dispose(); }
            objNewEntityBAL = null;
        }
    }

    private void getAffHospitals()
    {
        DataTable getAffHospDT = null;

        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();

            if (Cache[keyEntityCodeCahe] == null)
            {
                new NewEntityBAL().getAffEntities(entitycode, entitytype);
            }

            if (Cache[keyEntityCodeCahe] != null)
            {
                getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
                ddltpa.DataSource = getAffHospDT;
                ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                ddltpa.DataBind();
            }

            ddltpa.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void getTPAZOne()
    {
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
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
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

    private void FillPreAuthGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (!objHelperBAL.checkSpecialChar(txtname.Value.Trim()) && txtname.Value.Trim().Length > 0)
            {
                LBLmsg.Text = specialCharError + " in Search.";
                return;
            }
            //dgrdsearch.Columns[14].Visible = true;            
            string provoider = ddltpa.SelectedValue.Trim();
            int ProvoiderIndex = ddltpa.SelectedIndex;
            string name = txtname.Value.Trim().ToUpper();
            string selectQuery = Convert.ToString(ViewState["selectQuery"]);
            string searchQuery = Convert.ToString(ViewState["searchQuery"]);
            string dateQuery = "";
            string sess_tpaZone = Session["tpaZone"].ToString().Trim();
            string userrole = Convert.ToString(Session["userRole"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            bool IsSeniorValidatorRoleEnable = false;
            IsSeniorValidatorRoleEnable = objEnablePayerValidatorRoleBAL.isSeniorRoleEnable(entitycode);
            bool isvalREnable = false;
            string valcachekey = "VRoleEnable_" + entitycode;
            if (Cache[valcachekey] == null)
            {
                objEnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
            }
            isvalREnable = (bool)Cache[valcachekey];
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                selectQuery = Convert.ToString(ViewState["selectQuery"]);
                dateQuery = Convert.ToString(ViewState["datequery"]);
                //dateQuery = " and  CAST(h.DATETIME1 as datetime)> GETDATE() -16";
                globalDataTable = objOPPreAuthBAL.FillHositalPreauthInbox(searchQuery, selectQuery, dateQuery, provoider, ProvoiderIndex, name, entitycode);
            }
            else if (entitytype.Equals("T"))
            {
                dgrdsearch.Columns[14].Visible = true;
                dateQuery = Convert.ToString(ViewState["datequery"]);
                globalDataTable = objOPPreAuthBAL.GetTPAHospitalPatientDetails(entitycode, sess_tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, dateQuery);
            }
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.AllowSorting = true;
            if (globalDataTable.Rows.Count < 1)
            {
                //message.Text = "\n There is no Item to Show !!";
                LBLmsg.Text = "\n There is no Item to Show.";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void FillPreAuthGridViewNew()
    {
        DataTable globalDataTable = null;
        try
        {
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (!objHelperBAL.checkSpecialChar(txtname.Value.Trim()) && txtname.Value.Trim().Length > 0)
            {
                LBLmsg.Text = specialCharError + " in Search.";
                return;
            }           
            string provoider = ddltpa.SelectedValue.Trim();
            int ProvoiderIndex = ddltpa.SelectedIndex;
            string name = txtname.Value.Trim().ToUpper();

            string sess_tpaZone = Session["tpaZone"].ToString().Trim();
            string userrole = Convert.ToString(Session["userRole"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);

            string BtnType = Convert.ToString(ViewState["PreAuth_BtnType"]);
            string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
            string status = statusDDL.SelectedIndex != 0 ? statusDDL.SelectedItem.Text : string.Empty;
            string category = string.Empty;
            string subcategory = string.Empty;
            string inwardType = "notinward";
            string rtpcrType = "rtpcr";
            string ddlTpaName = "";

            if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
            {
                ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
            }
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                inwardType = "all";
                rtpcrType = "all";
                globalDataTable = objOPPreAuthBAL.GetPeratuhInbox_Hospital(entitycode, BtnType, provoider, inwardType, rtpcrType, ddlTpaName);
            }
            else if (entitytype.Equals("T"))
            {
                dgrdsearch.Columns[14].Visible = true;
                globalDataTable = objOPPreAuthBAL.GetPeratuhInbox(entitycode, userrole, BtnType, caseType, sess_tpaZone, provoider, status, category, subcategory, inwardType, rtpcrType, ddlTpaName);
            }
            string Cachekey = "OPHospTpaInbox_RTPCR_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.AllowSorting = true;
            if (globalDataTable.Rows.Count < 1)
            {
                LBLmsg.Text = "\n There is no Item to Show.";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void getProviderDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_OP_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                NewEntityBAL objNewEntityBAL = new NewEntityBAL();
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
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    #endregion

}
