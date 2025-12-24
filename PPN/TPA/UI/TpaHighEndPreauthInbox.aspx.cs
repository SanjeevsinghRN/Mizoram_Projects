using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Configuration;

public partial class PPN_TPA_UI_TpaHighEndPreauthInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    MemberPreAuthBAL objMemberPreAuth = new MemberPreAuthBAL();
    PreAuthClaimsAgingMasterBAL objPreAuthClaimsAgingMaster = new PreAuthClaimsAgingMasterBAL();
    HelperBAL objHelperBAL = null;
    PackageBAL objPackageBAL = null;
    //Added by nithya Hiding error log from user on 01/02/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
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
                ObjectDataSource1.TypeName = "HighEndTpaInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                ViewState["searchQuery"] = " and datetime_new >getdate()-16 ";
                string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
                Cache.Remove(Cachekey);
                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");
                    objHelperBAL = new HelperBAL();
                    objPackageBAL = new PackageBAL();
                    DataTable dtCategory = new DataTable();
                    dgrdsearch.Columns[2].Visible = true;
                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                    getAffHospitals();
                    getTPAZOne();
                    string entitycode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);
                    statusDDL.Items.AddRange(objHelperBAL.GetAllPreAuthStatus());
                    dtCategory = objPackageBAL.FillPackageCategory(entitycode);
                    DdlPkgCategory.DataSource = dtCategory;
                    if (dtCategory.Rows.Count > 0)
                    {
                        DdlPkgCategory.DataTextField = Convert.ToString(dtCategory.Columns["CategoryName"]);
                        DdlPkgCategory.DataValueField = Convert.ToString(dtCategory.Columns["CategoryId"]);
                        DdlPkgCategory.DataBind();
                        //ViewState["selectQuery"] = @" and tparesponse is  Null Order By dateorder asc";
                        DdlPkgCategory.Items.Insert(0, "Select Category");
                        DdlPkgCategory.Items[0].Value = "0";
                    }
                    else
                    {
                        LabelPkgCategory.Visible = false;
                        DdlPkgCategory.Visible = false;
                    }
                    if (Convert.ToString(Session["msg"]).Length < 3)
                    {
                        LBLmsg.Text = "";
                    }
                    else
                    {
                        LBLmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                        Cache.Remove(Cachekey);
                    }
                    if (Session["tpaZone"].ToString().Length > 0)
                    {
                        DDLtpaZone.SelectedIndex = Convert.ToInt32(Session["zoneIndex"]);
                    }
                    FillPreAuthGridView();
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }
                dgrdsearch.Columns[16].Visible = false;


                if (Cache[Cachekey] == null)
                {
                    FillPreAuthGridView();
                }


                int pageIndex = 0;
                if (Session["PreAuth_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["PreAuth_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNunprocessed_ServerClick(object sender, EventArgs e)
    {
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
            string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNprocessed_ServerClick(object sender, EventArgs e)
    {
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
            string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
            dgrdsearch.Columns[15].Visible = false;
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnall_ServerClick(object sender, EventArgs e)
    {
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
            string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
        }

        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HighEndTPAInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillPreAuthGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["PreAuth_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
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

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0) || (DdlPkgCategory.SelectedIndex > 0)))
        {
            message.Text = "Please enter search input with minimum 3 characters or Select Hospital or Package Category or Status. !!";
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
    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            string userName = txtname.Value.Trim().ToUpper();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            string category = "";
            string status = "";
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
                if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0) || (DdlPkgCategory.SelectedIndex > 0)))
                {
                    message.Text = "Please enter search input with minimum 3 characters or Select Hospital. !!";
                }
                else
                {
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
                    if (DdlPkgCategory.SelectedIndex != 0)
                    {
                        category = DdlPkgCategory.SelectedItem.Text;
                    }
                    string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                    dgrdsearch.Columns[15].Visible = true;
                    //globalDataTable = objMemberPreAuth.SearchPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, status, category);
                    //globalDataTable = objMemberPreAuth.SearchHighEndPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, status, category);
                    string caseType = userrole.ToLower() == "viewer" ? "highend" : "all";
                    string noofStay = "notnoofstay";
                    string tpaname = "";
                    globalDataTable = objMemberPreAuth.GetPeratuhInboxSearch(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, string.Empty, noofStay, tpaname);
                    string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
                    Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    dgrdsearch.AllowSorting = true;
                    txtname.Value = "";

                    if (globalDataTable.Rows.Count < 1)
                    {
                        message.Text = "There is no Item to Show !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void Imagebutton_command(object sender, CommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "reply")
            {
                String reffno = Convert.ToString(e.CommandArgument);
                Server.Transfer(QueryStringModule.Encrypt("~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno));
            }
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Imagebutton_command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Imagebutton_command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "refno");
                    Object ob_status = DataBinder.Eval(e.Row.DataItem, "mailstatus");
                    string reffno = ob_reffno.ToString();
                    String status = ob_status.ToString();

                    HyperLink hyper = (HyperLink)e.Row.Cells[3].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);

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
                            btn.ImageUrl = "~/images/ReadMail.gif";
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
                        btn.PostBackUrl = QueryStringModule.Encrypt("~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno);
                    }

                    //Staus color codes
                    string preauthstatus = e.Row.Cells[9].Text.Trim();
                    if (preauthstatus.Contains("APPROVED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(0, 100, 0);  //Green
                        e.Row.Cells[16].Text = "";
                    }
                    else if (preauthstatus.Contains("ENHANCED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(35, 140, 35);  //Green1
                        e.Row.Cells[16].Text = "";
                    }
                    else if (preauthstatus.Contains("DENIED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 0, 0);  //Red
                        e.Row.Cells[16].Text = "";
                    }
                    else if (preauthstatus.Contains("CANCELLED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 50, 50); //Red1
                        e.Row.Cells[16].Text = "";
                    }
                    else if (preauthstatus.Contains("NEED MORE INFO"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 165, 0);  //Orange 
                    }
                    else if (preauthstatus.Contains("SUBMITTED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 140, 0); //Orange1 
                    }
                    else if (preauthstatus.Contains("INFO SUBMITTED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 69, 0); //Orange2 
                    }
                    else if (preauthstatus.Contains("RECONSIDER"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 105, 180); //Pink
                    }
                    else if (preauthstatus.Contains("EMERGENCY"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(255, 20, 147);  //Pink1
                    }
                    else if (preauthstatus.Contains("VALIDATED"))
                    {
                        e.Row.Cells[9].ForeColor = Color.FromArgb(0, 0, 255);  //blue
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
            catch (HttpException ex)
            {
                //Added by nithya Hiding error log from user on 01/02/2016
                //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                //Added by nithya Hiding error log from user on 01/02/2016
                //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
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
                LBLmsg.Text = "Preauth for Ref No: " + refno + " has been Unlocked !! ";
            }
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
 #endregion

    #region PRIVATE METHODS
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
            dgrdsearch.Columns[15].Visible = true;
            string category = string.Empty;
            string status = string.Empty;
            string hospcode = string.Empty;
            string package = string.Empty;
            string ddlstauts = string.Empty;
            string BtnType = Convert.ToString(ViewState["PreAuth_BtnType"]);
            if (ddltpa.SelectedIndex > 0)
            {
                hospcode = ddltpa.SelectedValue.Trim();
            }
            if (statusDDL.SelectedIndex != 0)
            {
                status = statusDDL.SelectedItem.Text;
            }
            if (DdlPkgCategory.SelectedIndex != 0)
            {
                category = DdlPkgCategory.SelectedItem.Text;
            }
            string sess_tpaZone = "";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                sess_tpaZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            string userrole = Convert.ToString(Session["userRole"]);
            string entitycode = Session["entitycode"].ToString();
            //bool IsSeniorValidatorRoleEnable = false;
            //IsSeniorValidatorRoleEnable = objEnablePayerValidatorRoleBAL.isSeniorRoleEnable(entitycode);
            //bool isvalREnable = false;
            //string valcachekey = "VRoleEnable_" + entitycode;
            //if (Cache[valcachekey] == null)
            //{
            //    objEnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
            //}
            //isvalREnable = (bool)Cache[valcachekey];
            string Cachekey = "HighEndTPAInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                //globalDataTable = objMemberPreAuth.GetTpaViewerHighEndCases(entitycode, sess_tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, status, category);
                string caseType = userrole.ToLower() == "viewer" ? "highend" : "all";
                string noofStay = "notnoofstay";
                string tpaname = "";
                globalDataTable = objMemberPreAuth.GetPeratuhInbox(entitycode, userrole, BtnType, caseType,  sess_tpaZone, hospcode, status, category, string.Empty,noofStay, tpaname);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "\n There is no Item to Show !!";
                }
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    #endregion

}
