using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Configuration;
using System.Threading;
using System.Text;

public partial class UI_GenTPAinbox : BasePage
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
    PreAuthBAL ObjPreAuthBAL = null;
    //Added by nithya Hiding error log from user on 01/02/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string specialCharError = "";

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

          
            Session["entitycode"] = "DEMOTPA";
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
                //ObjectDataSource1.SelectMethod = "Select";
                //ObjectDataSource1.TypeName = "TPAInbox";
                //dgrdsearch.DataSourceID = "ObjectDataSource1";
                ViewState["searchQuery"] = " and datetime_new >getdate()-16 ";
                string Cachekey = "TPAInbox_" + Session.SessionID;
                if (!IsPostBack)
                {
                    //Added by nithya Hiding error log from user on 01/02/2016
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");
                    objHelperBAL = new HelperBAL();
                    objPackageBAL = new PackageBAL();
                    DataTable dtCategory = new DataTable();
                   // Page.Form.DefaultButton = ImageButton2.UniqueID;
                    getAffHospitals();
                    getTPAZOne();
                    string entitycode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);
                    dgrdsearch.Columns[2].Visible = true;
                    statusDDL.Items.AddRange(objHelperBAL.GetAllPreAuthStatus());
                    dtCategory = objPackageBAL.FillPackageCategory(entitycode);
                    DdlPkgCategory.DataSource = dtCategory;
                    if (dtCategory.Rows.Count > 0)
                    {
                        DdlPkgCategory.DataTextField = Convert.ToString(dtCategory.Columns["CategoryName"]);
                        DdlPkgCategory.DataValueField = Convert.ToString(dtCategory.Columns["CategoryId"]);
                        DdlPkgCategory.DataBind();
                        DdlPkgCategory.Items.Insert(0, "Select Category");
                        DdlPkgCategory.Items[0].Value = "0";
                    }
                    else
                    {
                        LabelPkgCategory.Visible = false;
                        DdlPkgCategory.Visible = false;
                    }
                    FillPackageSpeciality();

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    HidEntitytype.Value = entitytype.ToString();
                    Hidentitycode.Value = entitycode.ToString();
                    ddltpa.Attributes.Add("onkeyup", "javascript:ClearHospCode1(event);");
                    ddltpa.Attributes.Add("onfocus", "javascript:SetMasterContextKey('onload');");                                      

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        ShowMessage(Session["msg"].ToString(),"", "", "");
                    }
                    Session["msg"] = "";
                    //if (Session["tpaZone"].ToString().Length > 0)
                    //{
                    //    DDLtpaZone.SelectedIndex = Convert.ToInt32(Session["zoneIndex"]);
                    //}
                    //Cache.Remove(Cachekey);  // Karthick changed on flagging updation 21-04-2014
                    FillPreAuthGridView();
                   // string userrole = Convert.ToString(Session["userRole"]);
                    if (userrole.ToLower() == "admin")
                    {
                        BTNunprocessed.Visible = false;
                        BtnSuspicious.Visible = false;
                        BTNprocessed.Value = "Revoked Cases";
                        BTNRejected.Value = "Double Reject";
                    }

                }
                dgrdsearch.Columns[17].Visible = false;    // Karthick changed on flagging on 15-04-2014 

                //int pageIndex = 0;
                //if (Session["PreAuth_PageIndex"] != null)
                //{
                //    pageIndex = Convert.ToInt32(Session["PreAuth_PageIndex"]);
                //}
                //else
                //{
                //    pageIndex = 0;
                //}
                //dgrdsearch.PageIndex = pageIndex;
                //FillPreAuthGridView();


            }
        }
       
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : " + Err_Text);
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
            string Cachekey = "TPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
        }       
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
            ShowMessage("","","", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team!!");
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
            //string Cachekey = "TPAInbox_" + Session.SessionID;
            //Cache.Remove(Cachekey);
            FillPreAuthGridView();
           
        }       
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : " + Err_Text);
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
            string Cachekey = "TPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
        }       
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    
    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string category = string.Empty;
        string status = string.Empty;
        string subcategory = string.Empty;

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2)))
        {
            //ShowMessage("", "", "Please enter search input with minimum 3 characters or Select payer. "," ");
            ShowMessage_DOM("", "", "Please enter search input with minimum 3 characters or Select payer. ", " ");
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            ShowMessage_DOM("", "", "", specialCharError + " in RefNo.");
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            ShowMessage_DOM("", "", "", specialCharError + " in Name.");
            return false;
        }

        if (urnNo.Length > 0 && urnNo.Length < 10)
        {
            ShowMessage_DOM("", "", "", "MUHCS ID should be 10 digit minimum.");
            return false;
        }
       
        if (cardNo.Length > 0 && !objHelperBAL.checkRefNo(cardNo))
        {
            ShowMessage_DOM("", "", "", specialCharError + " in Card No.");
            return false;
        }
        return true;
    }
    protected void btnsearch_ServerClick(object sender, EventArgs e)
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
                if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.MaxLength > 0) || (statusDDL.SelectedIndex > 0) || (DdlPkgCategory.SelectedIndex > 0) || (Ddlpkgsubcategory.SelectedIndex > 0)))
                {
                    ShowMessage("","","","Please enter search input with minimum 3 characters or Select Hospital. !!");
                }
                else
                {
                    string entitycode = Session["entitycode"].ToString();
                    string tpaZone = Convert.ToString(Session["tpaZone"]);
                    string ddlTpaZoneStr = "";
                    string ddlTpaStr = "";
                    string ddlTpaName = "";
                    if (DDLtpaZone.SelectedIndex > 0)
                    {
                        ddlTpaZoneStr = DDLtpaZone.SelectedItem.Text.Trim();
                    }
                    if (ddltpa.MaxLength > 0)
                    {
                        ddlTpaStr = ddltpa.Text.Trim();
                    }
                    if (statusDDL.SelectedIndex != 0)
                    {
                        status = statusDDL.SelectedItem.Text;
                    }
                    if (DdlPkgCategory.SelectedIndex != 0)
                    {
                        category = DdlPkgCategory.SelectedItem.Text;
                    }
                    if (Ddlpkgsubcategory.SelectedIndex != 0)
                    {
                        subcategory = Ddlpkgsubcategory.SelectedItem.Text;
                    }
                    string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                    dgrdsearch.Columns[16].Visible = true;          // Karthick changed on flagging 15-04-2014
                    //globalDataTable = objMemberPreAuth.SearchPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, status,category, subcategory);
                    string caseType = "all";

                    string noofStay = "notnoofstay";      
                    
                    if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
                    {
                        ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
                    }

                    globalDataTable = objMemberPreAuth.GetPeratuhInboxSearch(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, subcategory, noofStay, ddlTpaName);
                    string Cachekey = "TPAInbox_" + Session.SessionID;
                    Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    dgrdsearch.AllowSorting = true;
                    dgrdsearch.DataSource = globalDataTable;
                    dgrdsearch.DataBind();
                    ViewState["gridData"] = globalDataTable;
                    txtname.Value = "";

                    if (globalDataTable.Rows.Count < 1)
                    {
                        ShowMessage_DOM("", "", "No records found...", "");
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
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
                string posturl = QueryStringModule.Encrypt("~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno);
                Server.Transfer(posturl);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
            appErr.Err_Log_Write("Imagebutton_command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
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

                    HyperLink hypreffno = (HyperLink)e.Row.Cells[3].Controls[0];
                    hypreffno.NavigateUrl = "TPADetails.aspx?refno=" + reffno;
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    //Added by Nithya on 8/12/2014 - urn flag
                    ImageButton btn_msgCount = (ImageButton)e.Row.FindControl("imgbtn_msgU");
                    btn_msgCount.ToolTip = "URN";
                    btn_msgCount.ImageUrl = "~/images/blank.png";

                    Object obCnt = DataBinder.Eval(e.Row.DataItem, "urnCount");
                    int urnCount = Convert.ToInt32(obCnt.ToString());
                    if (urnCount > 1)
                    {
                        btn_msgCount.ImageUrl = "~/images/icon-flag_gn.png";
                    }
                    //END

                    ObjPreAuthBAL = new PreAuthBAL();
                    System.Web.UI.WebControls.Image imgY = (System.Web.UI.WebControls.Image)e.Row.FindControl("ImgYes");
                    System.Web.UI.WebControls.Image imgN = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgNo");
                    System.Web.UI.WebControls.Image imgY1 = (System.Web.UI.WebControls.Image)e.Row.FindControl("ImgYes1");
                    System.Web.UI.WebControls.Image imgN1 = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgNo1");

                    DataTable dt = ObjPreAuthBAL.GetHISPatientDetails(reffno);
                    DataTable dt1 = ObjPreAuthBAL.HISINFOSUBMITTEDDATA(reffno);

                    DataTable dt2 = ObjPreAuthBAL.GetTPAOwnerTypeBAL(reffno);

                    if (dt2.Rows.Count > 0)
                    {
                        if (dt2.Rows[0]["OWNERTYPE"].ToString().ToUpper() == "GOVERNMENT")
                        {
                            if (dt.Rows.Count > 0)
                            {
                                imgY.ImageUrl = "~/images/icon-flag_gn.png";
                            }
                            else
                            {
                                imgN.ImageUrl = "~/images/icon-flag.png";
                            }

                            if (dt1.Rows.Count > 0)
                            {
                                imgY1.ImageUrl = "~/images/icon-flag_gn.png";
                            }
                            else
                            {
                                imgN1.ImageUrl = "~/images/icon-flag.png";
                            }
                        }
                    }

                    //Mail Box
                    //bool IsMailBox = true;
                    //if (IsMailBox)
                    //{
                    //    Object ob = DataBinder.Eval(e.Row.DataItem, "lastpostedby");
                    //    String lastpost = ob.ToString();
                    //    ImageButton btn = (ImageButton)e.Row.Cells[2].Controls[1];
                    //    btn.ID = "ImageButton1";
                    //    btn.ToolTip = "click";
                    //    if (Convert.IsDBNull(ob))
                    //    {
                    //        btn.ImageUrl = "~/images/ReadMail.gif";
                    //    }
                    //    else
                    //    {
                    //        if (lastpost.Equals(Session["userid"].ToString()))
                    //        {
                    //            btn.ImageUrl = "~/images/RepliedMail.gif";
                    //        }
                    //        else
                    //        {
                    //            if (status.Equals("new"))
                    //            {
                    //                btn.ImageUrl = "~/images/UnreadMail.gif";
                    //            }
                    //            else
                    //            {
                    //                btn.ImageUrl = "~/images/ReadMail.gif";
                    //            }
                    //        }
                    //    }
                    //    string posturl = QueryStringModule.Encrypt("~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno);
                    //    btn.PostBackUrl = posturl;
                    //}

                    //Msg Box    // Karthick changed on flagging  staRT 15-04-2014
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

                        ImageButton btn_msg = (ImageButton)e.Row.Cells[2].Controls[1];
                        btn_msg.ID = "imgbtn_msg";
                        btn_msg.ToolTip = "click";
                        
                        //Added by Nithya on 8/12/2014 - trigger rules - hide flag image in viewer role
                        if (Convert.ToString(Session["userRole"]).ToLower().Contains("viewer"))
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
                            string posturl = QueryStringModule.Encrypt("../../../CGHS/TPAInternalMail.aspx?refno=" + reffno + "&patientname=" + patient_name + "&hid=" + hid + "&type=PREAUTH");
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

                    //Staus color codes
                    string preauthstatus = e.Row.Cells[8].Text.Trim();    // Karthick changed on flagging 15-04-2014
                    if (preauthstatus.Contains("APPROVED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(0, 100, 0);  //Green
                        e.Row.Cells[15].Text = "";                                      
                    }
                    else if (preauthstatus.Contains("ENHANCED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(35, 140, 35);  //Green1
                        e.Row.Cells[15].Text = "";
                    }
                    else if (preauthstatus.Contains("DENIED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 0, 0);  //Red
                        e.Row.Cells[15].Text = "";
                    }
                    else if (preauthstatus.Contains("CANCELLED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 50, 50); //Red1
                        e.Row.Cells[15].Text = "";
                    }
                    else if (preauthstatus.Contains("NEED MORE INFO"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 165, 0);  //Orange 
                    }
                    else if (preauthstatus.Contains("SUBMITTED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 140, 0); //Orange1 
                    }
                    else if (preauthstatus.Contains("INFO SUBMITTED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 69, 0); //Orange2 
                    }
                    else if (preauthstatus.Contains("RECONSIDER"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 105, 180); //Pinks
                    }
                    else if (preauthstatus.Contains("EMERGENCY"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(255, 20, 147);  //Pink1
                    }
                    else if (preauthstatus.Contains("VALIDATED"))
                    {
                        e.Row.Cells[8].ForeColor = Color.FromArgb(0, 0, 255);  //blue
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
                            try
                            {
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
                                        e.Row.Cells[13].ForeColor = Color.Green;
                                    }
                                    else if (agevalue < pinkhresh)
                                    {
                                        e.Row.Cells[13].ForeColor = Color.DeepPink;
                                    }
                                    else if (agevalue < orangethresh)
                                    {
                                        e.Row.Cells[13].ForeColor = Color.DarkOrange;
                                    }
                                    else if (agevalue >= orangethresh)
                                    {
                                        e.Row.Cells[13].ForeColor = Color.Red;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                //appErr.Err_Log_Write("dgrdsearch_RowDataBound -> Aging Calculation -> " + ex.ToString());
                            }
                        }
                    }
                    //Aging
                }
            }           
            catch (Exception ex)
            {
                //Added by nithya Hiding error log from user on 01/02/2016
                //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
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
                ShowMessage("Preauth for Reference No: " + refno + " has been Unlocked !! ","","","");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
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
                //ddltpa.DataSource = getAffHospDT;
                //ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                //ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                //ddltpa.DataBind();
            }

           // ddltpa.Items.Insert(0, "  All ");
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
            dgrdsearch.Columns[14].Visible = true;        // Karthick changed on flagging 15-04-2014
            string category = "";
            string status = "";

			string subcategory = "";
            string hospcode = Convert.ToString(Session["PPN_HospCode"]);
            string package = Convert.ToString(Session["PPN_PkgCategory"]);
            string ddlstauts = Convert.ToString(Session["PPN_Status"]);
            string BtnType =  ViewState["PreAuth_BtnType"] != null ? Convert.ToString(ViewState["PreAuth_BtnType"]) : "UnProcessed";  //Convert.ToString(ViewState["PreAuth_BtnType"]);
			if (Ddlpkgsubcategory.SelectedIndex != 0)
            {
                subcategory = Convert.ToString(Session["PPN_PkgSubCategory"]);
            }
            if (ddltpa.MaxLength > 3)
            {
               // ddltpa.Text = hospcode;
                hospcode = ddltpa.Text;
            }
            if ((package.Length > 0) && (package != "0"))
            {
                DdlPkgCategory.SelectedValue = package;
            }
            if ((ddlstauts != "0") && (ddlstauts.Length > 0))
            {
                statusDDL.SelectedIndex = Convert.ToInt32(ddlstauts);
            }

            if (statusDDL.SelectedIndex != 0)
            {
                status = statusDDL.SelectedItem.Text;
            }
            if (DdlPkgCategory.SelectedIndex != 0)
            {
                category = DdlPkgCategory.SelectedItem.Text;
            }
            if (Ddlpkgsubcategory.SelectedIndex != 0)
            {
                subcategory = Ddlpkgsubcategory.SelectedItem.Text;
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

            string ddlTpaName = "";

            if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
            {
                ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
            }
            string Cachekey = "TPAInbox_" + Session.SessionID;
            ////if (Cache[Cachekey] != null)
            //{
            //    //globalDataTable = objMemberPreAuth.GetTPAHospitalPatientDetails(entitycode, sess_tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, status, category,subcategory);

            //    string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
            //    //string noofStay = "notnoofstay";  // commented by Raju at 21Feb2024
            //    string noofStay = "all";

            //    //globalDataTable = objMemberPreAuth.GetPeratuhInbox(entitycode, userrole, BtnType, caseType, sess_tpaZone, hospcode, status, category, subcategory, noofStay);
            //    globalDataTable = objMemberPreAuth.GetPeratuhInbox(entitycode, userrole, BtnType, caseType, sess_tpaZone, hospcode, status, category, subcategory, noofStay, ddlTpaName);
            //    Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            //    dgrdsearch.AllowSorting = true;
            //    dgrdsearch.DataSource = globalDataTable;
            //    dgrdsearch.DataBind();
            //    if (globalDataTable.Rows.Count < 1)
            //    {
            //        ShowMessage("","","","\n There is no Item to Show !!";
            //    }
            //}
            // DataTable globalDataTable = null;
          
            //if (Cache[Cachekey] != null)
            //{
            //    globalDataTable = (DataTable)Cache[Cachekey];
            //}
            //else
            {
                string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                string noofStay = "all";
                // Fetch new data from the database if no cache exists
                globalDataTable = objMemberPreAuth.GetPeratuhInbox(entitycode, userrole, BtnType, caseType, sess_tpaZone, hospcode, status, category, subcategory, noofStay, ddlTpaName);
                //Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dgrdsearch.DataSource = globalDataTable;
            dgrdsearch.DataBind();
            ViewState["gridData"] = globalDataTable;
            if (globalDataTable.Rows.Count < 1)
            {
                ShowMessage_DOM("", "", "No records found...", "");
            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
	private void FillPackageSpeciality()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPackageBAL = new PackageBAL();
            string entitycode = Session["entitycode"].ToString();
            dt = objPackageBAL.FillPackageSpecialityCategory(entitycode);
            if (dt.Rows.Count > 0)
            {
                Ddlpkgsubcategory.DataSource = dt;
                Ddlpkgsubcategory.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                Ddlpkgsubcategory.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                Ddlpkgsubcategory.DataBind();
            }
            Ddlpkgsubcategory.Items.Insert(0, "Select Sub-Category");
            Ddlpkgsubcategory.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }


    #endregion

    protected void btnDenied_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["PreAuth_BtnType"] = "Denied";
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
            string Cachekey = "TPAInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillPreAuthGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
            appErr.Err_Log_Write("btnDenied_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //ShowMessage("","","", ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
            ShowMessage("","","", "Error while process the request. Error : "+Err_Text);
            appErr.Err_Log_Write("btnDenied_ServerClick ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team!!");
        }
    }
    //private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    //{
    //    if (strSuccess != "")
    //    {
    //        Div_AlertSuccess.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strSuccess.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertSuccess.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertSuccess.Visible = false;
    //    }

    //    if (strInfo != "")
    //    {
    //        Div_AlertInfo.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strInfo.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertInfo.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertInfo.Visible = false;
    //    }

    //    if (strWarning != "")
    //    {
    //        Div_AlertWarning.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strWarning.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertWarning.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertWarning.Visible = false;
    //    }

    //    if (strDanger != "")
    //    {
    //        Div_AlertDanger.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strDanger.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertDanger.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertDanger.Visible = false;
    //    }
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
    //    Upl_Message.Update();
    //}

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (e.NewPageIndex >= 0 && e.NewPageIndex < dgrdsearch.PageCount)
            {
                dgrdsearch.PageIndex = e.NewPageIndex;
                FillPreAuthGridView();
            }
        }

        catch (Exception ex)
        {
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void dgrdsearch_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)ViewState["gridData"];

            if (dt != null)
            {
                string direction = ViewState["SortDirection"] as string ?? "ASC";
                direction = (direction == "ASC") ? "DESC" : "ASC";
                dt.DefaultView.Sort = e.SortExpression + " " + direction;

                dgrdsearch.DataSource = dt;
                dgrdsearch.DataBind();

                ViewState["SortDirection"] = direction;
                ViewState["SortColumn"] = e.SortExpression;
                ViewState["gridData"] = dt;
                if (dt.Rows.Count < 1)
                {
                    ShowMessage_DOM("", "", "No records found...", "");
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_Sorting ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_Sorting ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team!!");
        }
    }


    protected void BTNRejected_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["PreAuth_BtnType"] = "Rejected";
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
            FillPreAuthGridView();

        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("BTNRejected_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
}

