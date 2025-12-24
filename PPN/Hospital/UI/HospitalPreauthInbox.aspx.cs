/*'**************************************************************************************************
'   File Name			: PreauthInbox.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PreauthInbox  Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 04/02/2011           Shilpa                  Changes made in time span to 40 days,added a new field 
'                                               that is datetime_new and authorizedtime_new  in the query.
 * **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Threading;
using System.Drawing;
using System.Text;
using RN.CLAIM_MODEL;
using Newtonsoft.Json;
using RN.CLAIM_COMMON;

public partial class UI_Preauthinbox : BasePage
{
    #region PRIVATE FIELD
    public string userID;
    string selectQuery = "";
    string searchQuery = "";
    string datequery = "";
    int CacheExp = 10;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    NewEntityBAL objNewEntityBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    HelperDateUI objHelperDateUI = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string specialCharError = "";
    TMS_Preauth_Model objTMS_Member = new TMS_Preauth_Model();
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
                //txtDischargeDate.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                txtRefNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                //txtname.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //txtUrnNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtCardNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HOSPInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                ViewState["datequery"] = " and  CAST(DATETIME1 as datetime)> GETDATE() -16";

                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();

                    if (userRole.Contains("PayerCoordinator") && (1 == 0))
                    {
                        ((System.Web.UI.HtmlControls.HtmlTable)this.Master.FindControl("tblLinks")).Visible = false;
                        ((System.Web.UI.HtmlControls.HtmlImage)this.Master.FindControl("hconlogo")).Visible = false;
                    }

                    Page.Form.DefaultButton = BTNSearch.UniqueID;
                    userID = Session["userid"].ToString();
                    ViewState["selectQuery"] = @" and tparesponse is not null ";
                    ViewState["searchQuery"] = "";
                    ViewState["refno"] = "";
                    getaffTPA(userID);
                    FillPreAuthGridView();
                    if (Session["msg"] != null)
                    {
                        if (Session["msg"].ToString() != "")
                        {
                            ShowMessage(Session["msg"].ToString(), "", "", "");
                        }
                    }
                   
                }
                
                Session["msg"] = "";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "","Error while process the request. Error : "+ Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["PreAuth_BtnType"] = "UnProcessed";
            ViewState["selectQuery"] = @"  and tparesponse is Null ";
            FillPreAuthGridView();
            dgrdsearch.Columns[13].Visible = true;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnreceived_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["PreAuth_BtnType"] = "Processed";
            ViewState["selectQuery"] = @"  and  tparesponse is Not Null ";
            FillPreAuthGridView();
            dgrdsearch.Columns[13].Visible = false;
          
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnreceived_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnreceived_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnall_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["PreAuth_BtnType"] = "AllTransaction";
            ViewState["selectQuery"] = @" order by dateorder desc ";
            ViewState["selectQuery"] = @"";
            FillPreAuthGridView();
            dgrdsearch.Columns[13].Visible = true;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HOSPInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPreAuthGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    private bool FinalValidation_Search()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string category = string.Empty;
        string status = string.Empty;
        string subcategory = string.Empty;

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0) || (ddltpa.SelectedIndex > 0)))
        {
            ShowMessage("","","","Please enter search input with minimum 3 characters or Select payer. ");
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            ShowMessage("","","",specialCharError + " in RefNo.");
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            ShowMessage("","","",specialCharError + " in Name.");
            return false;
        }

        if (urnNo.Length > 0 && urnNo.Length < 10)
        {
            ShowMessage("","","","MUHCS ID should be 10 digit minimum.");
            return false;
        }
        //if (urnNo.Length == 22 && !objHelperBAL.checkNumeric(urnNo))
        //{
        //    ShowMessage("","","","URN should be Integer.");
        //    return false;
        //}
        if (cardNo.Length > 0 && !objHelperBAL.checkRefNo(cardNo))
        {
            ShowMessage("","","",specialCharError + " in Card No.");
            return false;
        }

        return true;
    }
    protected void btnsearch_ServerClick(object sender, EventArgs e)
    {
        //string user = txtname.Value.Trim().ToUpper();

        //if (user.Length < 2)
        //{
        //    ShowMessage("","","", "Please enter search input with minimum 3 characters.";
        //}
        //else
        //{
        //    string tpaName = ddltpa.SelectedValue.Trim();
        //    try
        //    {
        //        SearchResult(user, tpaName);
        //    }
        //    catch (HttpException ex)
        //    {
        //        ShowMessage("","","", "There seems to be an Network exception. Please inform the IT Team. ";
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowMessage("","","", "There seems to be an exception. ";
        //    }
        //}

        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            if (FinalValidation_Search())
            {
                string userName = txtname.Value.Trim().ToUpper();
                string refno = txtRefNo.Value.Trim();
                string cardNo = txtCardNo.Value.Trim();
                string urnNo = txtUrnNo.Value.Trim();

                ViewState["PreAuth_BtnType"] = "Search";
                string btntype = Convert.ToString(ViewState["PreAuth_BtnType"]);

                if (!((userName.Length > 2) || (refno.Length > 6) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddltpa.SelectedIndex > 0)))
                {
                    ShowMessage("","","","Please enter search input with minimum 7 characters or Select Payer.");
                }
                else
                {
                    string ddlTpaStr = "";
                    if (ddltpa.SelectedIndex > 0)
                    {
                        ddlTpaStr = ddltpa.SelectedValue.Trim();
                    }

                    string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                    string hospCode = Convert.ToString(Session["entitycode"]);
                    globalDataTable = new DataTable();
                    objPreAuthBAL = new PreAuthBAL();
                    globalDataTable = objPreAuthBAL.GetPeratuhInboxSearch(hospCode, refno, userName, urnNo, cardNo, ddlTpaStr);

                    string Cachekey = "HOSPInbox_" + Session.SessionID;
                    Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    dgrdsearch.AllowSorting = true;
                    txtname.Value = "";

                    //if (globalDataTable.Rows.Count < 1)
                    //{
                    //    ShowMessage("","","","There is no Item to Show.");
                    //}
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void OnRowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
        {
            string BtnType = string.IsNullOrEmpty(Convert.ToString(ViewState["PreAuth_BtnType"])) ? "processed" : Convert.ToString(ViewState["PreAuth_BtnType"]);

            if (BtnType == "processed")
            {
                e.Row.Cells[13].Visible = false;
            }
        }
    }


    protected void Imagebutton_command(object sender, CommandEventArgs e)
    {
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            objHelperDateUI = new HelperDateUI();
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[1].Controls[0];
                    string rrefno = hypreffno.Text.Trim();
                    ImageButton lnkDelete = (ImageButton)e.Row.FindControl("lnkDelete");

                    if (DataBinder.Eval(e.Row.DataItem, "status").ToString() == "UNSENT")
                    {
                        lnkDelete.Visible = true; lnkDelete.ToolTip = "Delete Records";
                        hypreffno.NavigateUrl = "~/CGHS/PreAuthReqY.aspx?refno=" + rrefno + "&DraftStatus=UNSENT&IsEmergency=";
                        hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                    }
                    else
                    {
                        lnkDelete.Visible = false;
                        hypreffno.NavigateUrl = "../UI/HospitalTPAResponse.aspx?refno=" + rrefno;
                        hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                    }

                   // hypreffno.Target = "SingleTab";

                    string BtnType = string.IsNullOrEmpty(Convert.ToString(ViewState["PreAuth_BtnType"])) ? "processed" : Convert.ToString(ViewState["PreAuth_BtnType"]);

                    if (BtnType == "processed")
                    {
                        // Hide the "Actions" column (assuming it's the 14th column, index 13)
                        e.Row.Cells[13].Visible = false;
                    }

                    Object ob = DataBinder.Eval(e.Row.DataItem, "lastpostedby");
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "refno");
                    Object ob_status = DataBinder.Eval(e.Row.DataItem, "mailstatus");
                    Object ob_prestatus = DataBinder.Eval(e.Row.DataItem, "status");
                    string reffno = ob_reffno.ToString();
                    String lastpost = ob.ToString();
                    String status = ob_status.ToString();
                    String prestatus = ob_prestatus.ToString();
                    ImageButton btn = (ImageButton)e.Row.Cells[0].Controls[1];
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
                    btn.PostBackUrl = QueryStringModule.Encrypt("~/PPN/Hospital/UI/MessageBox.aspx?refno=" + reffno);

                    string claimstatus = dgrdsearch.DataKeys[e.Row.RowIndex].Values[1].ToString();
                    string tratmenttype = dgrdsearch.DataKeys[e.Row.RowIndex].Values[3].ToString();
                    string SurgeryDate = dgrdsearch.DataKeys[e.Row.RowIndex].Values[2].ToString();
                    //string DischgSummary = dgrdsearch.DataKeys[e.Row.RowIndex].Values[4].ToString();

                    DateTime currentDate = DateTime.Today;

                    HyperLink Hlink0 = (HyperLink)e.Row.Cells[1].Controls[0];
                    HyperLink Hlink1 = (HyperLink)e.Row.FindControl("lnkUploadFiles");
                    HyperLink Hlink2 = (HyperLink)e.Row.FindControl("lnkUpdateDischargeDate");

                    string refno = Hlink0.Text;
                    string patientname = e.Row.Cells[2].Text;
                    //string url1 = "../../../CGHS/OTNotes_Preauth.aspx?refno=" + refno + "&Patientname=" + patientname;
                    //ViewState["Url1View"] = url1;
                    //string url2 = "../../../CGHS/DischargeDateUpdate.aspx?refno=" + refno + "&Patientname=" + patientname;
                    ////ViewState["Url2View"] = url2;
                    Hlink1.NavigateUrl = "javascript:loadOTNotePreauth('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patientname)) + "')";
                    Hlink2.NavigateUrl = "javascript:loadPreauthDischargdate('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patientname)) + "')";
                    //Hlink1.NavigateUrl = "javascript:loadOTNotePreauth('" + url1 + "')";
                    //Hlink2.NavigateUrl = "javascript:loadPreauthDischargdate('" + url2 + "')";

                    if (Hlink1.Text.Trim().Length < 4)
                    {
                        Hlink1.Text = "Upload Files";
                    }

                    System.Web.UI.WebControls.Image imgY = (System.Web.UI.WebControls.Image)e.Row.FindControl("ImgYes");
                    System.Web.UI.WebControls.Image imgN = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgNo");
                    System.Web.UI.WebControls.Image imgY1 = (System.Web.UI.WebControls.Image)e.Row.FindControl("ImgYes1");
                    System.Web.UI.WebControls.Image imgN1 = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgNo1");
                    PreAuthBAL objpreAuth = new PreAuthBAL();
                    EmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
                    int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(Session["entitycode"]));
                    int count = objpreAuth.GetUpdateRefNoHISCount(refno);
                    //if (refno != string.Empty)
                    //        {	

                    //DataTable dt2 = new DataTable();
                    //string hospCode = Convert.ToString(Session["entitycode"]);
                    //if (!string.IsNullOrEmpty(hospCode))
                    //{
                    //    dt2 = objPreAuthBAL.GetOwnerTypeBAL(hospCode);
                    //}
                    //if (dt != null && dt1 != null)
                    //{
                    //if (dt2.Rows.Count > 0)
                    //{
                    if (govhosp > 0 && count > 0)
                    {
                        DataTable dt = objPreAuthBAL.GetHISPatientDetails(refno);
                        DataTable dt1 = objPreAuthBAL.HISINFOSUBMITTEDDATA(refno);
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
                    //else
                    //{
                    //    dgrdsearch.Columns[10].Visible = false;
                    //}
                    //}
                    //}
                    //if (DischgSummary.Length > 4)
                    //{
                    //    Hlink1.Text = "Discharged";
                    //}


                    //DateTime SurgeryDate = objHelperDateUI.IndiaToUS(ExpSurgeryDate);

                    //LinkButton lnkUploadFile = (LinkButton)e.Row.Cells[8].FindControl("lnkUploadFiles");
                    //LinkButton lnkUpdateDischargeDates = (LinkButton)e.Row.Cells[8].FindControl("lnkUpdateDischargeDate");


                    //if (!claimstatus.Equals("UNSUBMITTED"))
                    //{
                    //    lnkUploadFile.Visible = false;
                    //    lnkUpdateDischargeDates.Visible = false;
                    //}
                    //if (!tratmenttype.Equals("Surgical Management"))
                    //{
                    //    lnkUploadFile.Visible = false;
                    //}

                    //if (SurgeryDate.Trim().Length > 8)
                    //{
                    //    TimeSpan ts = currentDate -  Convert.ToDateTime(SurgeryDate) ;
                    //    int days = ts.Days;
                    //    if (days > 0 && days <= 3)
                    //    {
                    //        lnkUploadFile.Visible = true;
                    //    }
                    //}


                    // added by Nithya on 17/05/2017 - tat color
                    if (prestatus.ToLower().Contains("need more info"))
                    {
                        Object ob_agevalue = DataBinder.Eval(e.Row.DataItem, "PROTIME_AGING");
                        double agevalue = 0;
                        double.TryParse(Convert.ToString(ob_agevalue).Replace("&nbsp;", ""), out agevalue);
                        string[] arrAgeing = ob_agevalue.ToString().Split(' ');
                        if (arrAgeing.Length > 0)
                        {
                            int day;
                            int.TryParse(Convert.ToString(arrAgeing[0]).Replace("&nbsp;", ""), out day);
                            if (day > 3)
                            {
                                e.Row.Cells[9].ForeColor = Color.FromArgb(255, 0, 0); //Red
                            }
                        }
                    }
                  
                    object isRevokeObj = DataBinder.Eval(e.Row.DataItem, "ISREVOKE");
                    string isRevoke = isRevokeObj != null ? isRevokeObj.ToString() : string.Empty;
                    if (isRevoke == "1")
                    {
                        e.Row.Cells[5].ForeColor = System.Drawing.Color.Red;
                    }
                    else if (isRevoke == "2")
                    {
                        e.Row.Cells[5].ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_RowDataBound -> " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void dgrdsearch_onRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type == "DeleteRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                if (index > -1)
                {
                    string DELETEDBY = Convert.ToString(Session["userid"]);
                    string refId = dgrdsearch.DataKeys[index].Values["refno"].ToString();
                    string hospCode = Convert.ToString(Session["entitycode"]);
                    string msg = string.Empty;
                    string ip = hidipadd.Value;

                    DeletePreauthDraftRequest objPreAuth = new DeletePreauthDraftRequest();
                    objPreAuth.RefNo = refId;
                    objPreAuth.DeletedBy = DELETEDBY;
                    objPreAuth.IPAddress = ip;


                    string json = JsonConvert.SerializeObject(objPreAuth);
                    string jsonResponse = objTMS_Member.DeletePreauthDraft(json);
                    ApiResponse responseObj = JsonConvert.DeserializeObject<ApiResponse>(jsonResponse);

                    string message = responseObj.Message;
                    if (message == "Record deleted successfully.")
                    {
                        ShowMessage("", "", "", "Record deleted successfully for : " + refId );
                        FillPreAuthGridView();
                    }
                    else
                    {
                        ShowMessage("", "", "", "Failed to delete the record for : " + refId);
                    }

                }
            }
        }
         catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("dgrdsearch_onRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        //    try
        //    {
        //        //string commandname = e.CommandName.ToString();
        //        //int index = 0;
        //        //String refno = "";
        //        //if (commandname.Equals("UploadFiles"))
        //        //{
        //        //    refno = e.CommandArgument.ToString();
        //        //    ViewState["refno"] = refno;
        //        //    ModalPopupExtender2.Show();
        //        //}
        //        //else 
        //        //if (commandname.Equals("UpdateDischargeDate"))
        //        //{
        //        //    refno = e.CommandArgument.ToString();
        //        //    ViewState["refno"] = refno;
        //        //    ModalPopupExtender1.Show();
        //        //}
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
    }

    //protected void btnUpdateDischargeDate_Click(object sender, EventArgs e)
    //{
    //    //try
    //    //{
    //    //    objPreAuthBAL = new PreAuthBAL();
    //    //    objHelperDateUI = new HelperDateUI();
    //    //    string refno = Convert.ToString(ViewState["refno"]);
    //    //    DateTime ExpdateSurgery = objHelperDateUI.IndiaToUS(txtDischargeDate.Value);
    //    //    objPreAuthBAL.UpdateDischargeDate(refno, ExpdateSurgery);
    //    //    ShowMessage("","","", "Discharge date update for Refno: " + refno;
    //    //}
    //    //catch (Exception Ex)
    //    //{
    //    //    throw Ex;
    //    //}
    //}



    #endregion

    #region PRIVATE METHODS
    private void FillPreAuthGridView()
    {
        DataTable globalDataTable = null;
        string provoider = ddltpa.SelectedValue.Trim();
        int ProvoiderIndex = ddltpa.SelectedIndex;
        string name = txtname.Value.Trim().ToUpper();

        try
        {
            string getview = Session["getview"].ToString();
            selectQuery = Convert.ToString(ViewState["selectQuery"]);
            searchQuery = Convert.ToString(ViewState["searchQuery"]);
            datequery = Convert.ToString(ViewState["datequery"]);
            globalDataTable = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            //globalDataTable = objPreAuthBAL.FillPreAuthGridView(getview, datequery, searchQuery, selectQuery, provoider, ProvoiderIndex, name);

            string hospCode = Convert.ToString(Session["entitycode"]);
            string BtnType = Convert.ToString(ViewState["PreAuth_BtnType"]).Length == 0 ? "processed" : Convert.ToString(ViewState["PreAuth_BtnType"]);
            globalDataTable = objPreAuthBAL.GetPeratuhInbox(hospCode, BtnType, provoider);

            string Cachekey = "HOSPInbox_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.AllowSorting = true;
            //if (globalDataTable.Rows.Count < 1)
            //{
            //    ShowMessage("","","","There is no Item to Show.");
            //}
            //else
            //{
            //    ShowMessage("","","","");
            //}
        }

        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
    }

    private void getaffTPA(string userid)
    {
        string entitycode = Session["entitycode"].ToString(); //hospOdr["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT = null;
        string selectQuery = "";
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            getAffTPAdT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode); //Helper.GetDataTableGiveSql(selectQuery);//new DataTable();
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
        }
        finally
        {
            if (getAffTPAdT != null) { getAffTPAdT.Dispose(); }
            objNewEntityBAL = null;
        }
    }

    private void SearchResult(string userName, string tpaName)
    {
        ViewState["datequery"] = "";
        string condquery = "";
        userName = txtname.Value.Trim().ToUpper();
        try
        {
            if (ddltpa.SelectedIndex > 0)
            {
                condquery = @" and TPACODE=?";
            }
            if (userName.Trim().Length > 2)
            {
                condquery = condquery + " and(pr_name LIKE '%'+?+'%' OR V.refno LIKE '%'+?+'%' OR V.PR_POLNO LIKE '%'+?+'%'  ) ";
            }
            ViewState["PreAuth_BtnType"] = "Search";
            ViewState["searchQuery"] = condquery;
            FillPreAuthGridView();
            ViewState["searchQuery"] = "";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ShowMessage("", "", "", "Error while process the request. Error : " + Err_Text);
            appErr.Err_Log_Write("SearchResult ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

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

}
