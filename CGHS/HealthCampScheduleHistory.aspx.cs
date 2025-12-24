using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
using ICSharpCode.SharpZipLib.Zip;

public partial class LabSync_HealthCampScheduleHistory : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    HCScheduleBO objHCScheduleBO = null;
    HelperBAL objHelperBAL = null;    
    HealthCampsBAL objHealthCampsBAL = null;
    int maxHID = 0;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
       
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
                //lblManualIndentation.Text = "";
                lblmsg.Text = string.Empty;
                objHelperBAL = new HelperBAL();
                string entitytype = Session["entitytype"].ToString();

                if (!IsPostBack)
                {
                    if (Convert.ToString(Request.QueryString["REFNO"]) != null)
                    {
                        //string refno = Request.QueryString["REFNO"].ToString();
                        ViewState["refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string refno = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
                        ViewState["hid"] = Convert.ToInt32(QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()));
                        int Hid = ViewState["hid"] != null ? Convert.ToInt32(ViewState["hid"].ToString()) : 0;
                        lblHId.Text = Hid.ToString();                        
                        maxHID = objHealthCampScheduleHistoryBAL.getMaxHid(refno);  
                        if (Session["msg"].ToString().Length > 3)
                        {
                            //lblManualIndentation.Text = Session["msg"].ToString();
                            ViewState["IS_INDENT"] = true;
                            Session["msg"] = "";
                        }
                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objHelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HealthCampHospitalInbox.aspx", false);
                            }
                        }
                        if (entitytype.Contains("T"))
                        {
                            btnUnlock.Visible = false;
                        }
                       
                        HistoryDetails(refno, Hid);
                        LoadHistoryGv(refno);
                        LoadSpeaciality(refno, Hid);
                        FillHistoryUploadFiles(refno, Hid);
                        LoadPackagesGv(refno, Hid);
                        //ddlStatus.Enabled = true;
                        //LoadStatus();                         
                    }

                    if (entitytype.Contains("T") && (lblStatus.Text.Contains("SUBMITTED") || lblStatus.Text.Contains("INFO SUBMITTED") || lblStatus.Text.Contains("RECONSIDER") || lblStatus.Text.Contains("CANCELLED")))
                    {
                        int Hid = Convert.ToInt32(QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()));
                              if (ViewState["IS_INDENT"] != "1")
                              {
                                  if (maxHID == Hid)
                                  {
                                      if (lblStatus.Text.Contains("CANCELLED"))
                                      {
                                          Label1.Visible = false;
                                          btnCacel.Visible = false;
                                          btnReRequest.Visible = false;
                                          ddlStatus.Visible = false;
                                          txtProviderRemarks.Visible = false;
                                          txtPayerRemarks.Visible = false;
                                          //btnManualIndentation.Visible = false;
                                          btnPayerSubmit.Visible = false;
                                          btnResubmit.Visible = false;
                                      }
                                      if (lblStatus.Text.Equals("SUBMITTED"))
                                      {
                                          txtProviderRemarks.Visible = false;
                                          txtPayerRemarks.Visible = false;
                                          ddlStatus.Visible = false;
                                          btnCacel.Visible = true;
                                          btnResubmit.Visible = true;
                                      }
                                      if (lblStatus.Text.Equals("INFO SUBMITTED"))
                                      {
                                          txtProviderRemarks.Visible = false;
                                          txtPayerRemarks.Visible = false;
                                          ddlStatus.Visible = false;
                                          btnCacel.Visible = false;
                                          btnResubmit.Visible = false;
                                      }

                                      if (lblStatus.Text.Contains("RECONSIDER"))
                                      {
                                          txtProviderRemarks.Visible = false;
                                          txtPayerRemarks.Visible = false;
                                          ddlStatus.Visible = false;
                                          btnResubmit.Visible = false;
                                          btnCacel.Visible = false;
                                      }
                                  }
                                  else
                                  {
                                      Label1.Visible = false;
                                      btnCacel.Visible = false;
                                      btnReRequest.Visible = false;
                                      ddlStatus.Visible = false;
                                      txtProviderRemarks.Visible = false;
                                      txtPayerRemarks.Visible = false;
                                    //  btnManualIndentation.Visible = false;
                                      btnPayerSubmit.Visible = false;
                                      btnResubmit.Visible = false;
                                  }
                              }
                              else
                              {
                                  if (maxHID != Hid)
                                  {
                                      btnCacel.Visible = false;
                                      btnReRequest.Visible = false;
                                      ddlStatus.Visible = false;
                                      txtProviderRemarks.Visible = false;
                                      txtPayerRemarks.Visible = false;                                     
                                      btnPayerSubmit.Visible = false;
                                      btnResubmit.Visible = false;
                                  }                                 
                              }
                    }
                    else if (entitytype.Contains("T") && (lblStatus.Text.Contains("ACCEPTED") || lblStatus.Text.Contains("OBJECTED") || lblStatus.Text.Contains("NEED MORE INFO") || lblStatus.Text.Contains("CANCELLED")))
                    {
                        int Hid = Convert.ToInt32(QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()));
                        if (ViewState["IS_INDENT"] != "1")
                        {
                            if (maxHID == Hid)
                            {
                                if (lblStatus.Text.Contains("OBJECTED"))
                                {
                                    ddlStatus.Items.FindByText("RECONSIDER").Selected = true;
                                    btnReRequest.Visible = true;
                                    btnResubmit.Visible = false;
                                    btnCacel.Visible = true;
                                    txtProviderRemarks.Visible = false;
                                }
                                else if (lblStatus.Text.Contains("NEED MORE INFO"))
                                {
                                    LoadStatus();
                                    ddlStatus.Items.FindByText("SUBMIT INFO").Selected = true;
                                    ddlStatus.Enabled = false;
                                    btnResubmit.Visible = false;
                                    txtProviderRemarks.Visible = false;
                                }
                                if (lblStatus.Text.Contains("ACCEPTED"))
                                {
                                    btnResubmit.Visible = false;
                                    btnCacel.Visible = false;
                                    txtProviderRemarks.Visible = false;
                                    btnReRequest.Visible = false;
                                }
                            }
                            else
                            {
                                ddlStatus.Visible = false;
                                btnResubmit.Visible = false;
                                btnCacel.Visible = false;
                                txtProviderRemarks.Visible = false;
                                btnReRequest.Visible = false;
                            }
                        }
                        else
                        {
                            if (maxHID != Hid)
                            {
                                btnCacel.Visible = false;
                                btnReRequest.Visible = false;
                                ddlStatus.Visible = false;
                                txtProviderRemarks.Visible = false;
                                txtPayerRemarks.Visible = false;
                                btnPayerSubmit.Visible = false;
                                btnResubmit.Visible = false;
                            }
                        }
                    }
                    else if (entitytype.Contains("H") && (lblStatus.Text.Contains("SUBMITTED") || lblStatus.Text.Contains("INFO SUBMITTED") || lblStatus.Text.Contains("RECONSIDER")))
                    {
                        int Hid = Convert.ToInt32(QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()));
                        if (ViewState["IS_INDENT"] != "1")
                        {
                            if (maxHID == Hid)
                            {
                                btnPayerSubmit.Visible = false;
                                btnResubmit.Visible = false;
                                btnCacel.Visible = false;
                            }

                            else
                            {
                                btnPayerSubmit.Visible = false;
                                ddlStatus.Visible = false;
                                btnResubmit.Visible = false;
                                btnCacel.Visible = false;
                                txtProviderRemarks.Visible = false;
                                btnReRequest.Visible = false;
                            }
                        }
                       
                        // btnManualIndentation.Visible = true;
                                                 
                    }
                        //else if (entitytype.Contains("H") && (lblStatus.Text.Contains("APPROVED") || lblStatus.Text.Contains("OBJECTED") || lblStatus.Text.Contains("NEED MORE INFO") || lblStatus.Text.Contains("CANCELLED")))
                    else if (entitytype.Contains("H") && (lblStatus.Text.Contains("ACCEPTED") || lblStatus.Text.Contains("OBJECTED") || lblStatus.Text.Contains("NEED MORE INFO") || lblStatus.Text.Contains("CANCELLED")))
                    {
                         if (ViewState["IS_INDENT"] != "1")
                        {
                            if (lblStatus.Text.Contains("CANCELLED"))
                            {
                               // btnManualIndentation.Visible = false;
                                btnPayerSubmit.Visible = false;
                            }
                            txtProviderRemarks.Visible = false;
                            txtPayerRemarks.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                        }
                        //else if (lblStatus.Text.Contains("ACCEPTED"))
                        //{
                        //    txtProviderRemarks.Visible = false;
                        //    txtPayerRemarks.Visible = false;
                        //    btnResubmit.Visible = false;
                        //    btnCacel.Visible = false;
                        //    btnPayerSubmit.Visible = false;
                        
                        //}
                    }

                    //LOCK
                    string userID = Convert.ToString(Session["userid"]);
                    
                    if (!userrole.Contains("Viewer"))
                    {
                        //string cachkey = entitycode + "PrauthClaimLock";
                        //if (Cache[cachkey] == null)
                        //{
                        //    Payer.PreauthClaimLockCache(entitycode);
                        //}
                        //gdt = (DataTable)Cache[cachkey];
                        //if (gdt.Rows.Count > 0)
                        //{
                        //    lockval = Convert.ToDouble(gdt.Rows[0].ItemArray.GetValue(0));
                        //}

                        string refid = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()); //Request.QueryString["REFNO"].ToString();
                        string cachkey = "HealthCamp_" + refid + userrole; 
                        userID = Convert.ToString(Session["userid"]);

                        if (Cache[cachkey] == null)
                        {
                            Cache.Insert(cachkey, userID, null, DateTime.Now.AddMinutes(20), TimeSpan.Zero);
                            btnUnlock.Visible = true;
                        }
                        else
                        {
                            string lockedby = Convert.ToString(Cache[cachkey]);
                            if (lockedby != userID)
                            {
                                btnPayerSubmit.Visible = false;
                                LblLockedBy.Visible = true;
                                LblLockedBy.Text = "Locked By: " + lockedby;
                            }
                            else
                            {
                                if (entitytype.Contains("T"))
                                {
                                    btnUnlock.Visible = false;
                                }
                                else
                                {
                                    btnUnlock.Visible = true;
                                }
                            }

                            lockedby = null;
                        }
                        userID = null;
                        cachkey = null;
                    }
                    //LOCK
                   // CheckForSameUrl();
                   
                }
                //if (Convert.ToString(Session["IS_INDENT"]) != "1")
                //{
                //    Session["IS_INDENT"] = "0";
                //    indentSession.Value = Convert.ToString(Session["IS_INDENT"]);
                //}
                //else
                //{
                //    indentSession.Value = Convert.ToString(Session["IS_INDENT"]);
                //    //Session["IS_INDENT"] = "0";
                //}

                 if (entitytype.Contains("H"))
                 {                 
                   btnCacel.Visible = false;
                 }
               if (userrole.Contains("CampViewer"))
                {
                     btnReRequest.Visible = false;
                    btnCacel.Visible = false;
                    btnResubmit.Visible = false;
                    btnPayerSubmit.Visible = false;
                }
           
            }
           
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
            objHelperBAL = null;
            ViewState["Indentation"] = "";
            ddlStatus.Visible =false;
            btnResubmit.Visible = false;
            btnUnlock.Visible = false;
            btnPayerSubmit.Visible = false;
            txtProviderRemarks.Visible = false;
            Label1.Visible = false;
        }

    }

    protected void gvSpecialities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk1 = e.Row.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = e.Row.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = e.Row.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = e.Row.FindControl("chkSpeciality4") as CheckBox;
                if (e.Row.Cells[1].Text.Length < 1 || e.Row.Cells[1].Text == "&nbsp;")
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[1].Visible = false;

                }
                else
                {
                    e.Row.Cells[0].Visible = true;
                    e.Row.Cells[1].Visible = true;

                }
                if (e.Row.Cells[3].Text.Length < 1 || e.Row.Cells[3].Text == "&nbsp;")
                {
                    e.Row.Cells[2].Visible = false;
                    e.Row.Cells[3].Visible = false;

                }
                else
                {
                    e.Row.Cells[2].Visible = true;
                    e.Row.Cells[3].Visible = true;

                }
                if (e.Row.Cells[5].Text.Length < 1 || e.Row.Cells[5].Text == "&nbsp;")
                {
                    e.Row.Cells[4].Visible = false;
                    e.Row.Cells[5].Visible = false;

                }
                else
                {
                    e.Row.Cells[4].Visible = true;
                    e.Row.Cells[5].Visible = true;

                }
                if (e.Row.Cells[7].Text.Length < 1 || e.Row.Cells[7].Text == "&nbsp;")
                {
                    e.Row.Cells[6].Visible = false;
                    e.Row.Cells[7].Visible = false;

                }
                else
                {
                    e.Row.Cells[6].Visible = true;
                    e.Row.Cells[7].Visible = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void GV_Accreditation_RowCommand(object sender, GridViewCommandEventArgs  e)
    {
        try
        {
            if (e.CommandName == "Download")
            {
                ViewState["file"] = e.CommandArgument.ToString();
                Download_Click();
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[7].Text == "SUBMIT")
                {
                    e.Row.Cells[7].Text = "SUBMITTED";
                }
                if (e.Row.Cells[7].Text == "CANCEL")
                {
                    e.Row.Cells[7].Text = "CANCELLED";
                }

                if (e.Row.Cells[7].Text == "SUBMIT INFO")
                {
                    e.Row.Cells[7].Text = "INFO SUBMITTED";
                }
                if (e.Row.Cells[7].Text == "ACCEPT")
                {
                    e.Row.Cells[7].Text = "ACCEPTED";
                }
                if (e.Row.Cells[7].Text == "OBJECT")
                {
                    e.Row.Cells[7].Text = "OBJECTED";
                }

                if (e.Row.Cells[2].Text == "SUBMIT")
                {
                    e.Row.Cells[2].Text = "SUBMITTED";
                }              
                if (e.Row.Cells[2].Text == "SUBMIT INFO")
                {
                    e.Row.Cells[2].Text = "INFO SUBMITTED";
                }
                if (e.Row.Cells[2].Text == "CANCEL")
                {
                    e.Row.Cells[2].Text = "CANCELLED";
                }
                if (e.Row.Cells[3].Text == "ACCEPT")
                {
                    e.Row.Cells[3].Text = "ACCEPTED";
                }
                if (e.Row.Cells[3].Text == "OBJECT")
                {
                    e.Row.Cells[3].Text = "OBJECTED";
                }
                if (e.Row.Cells[3].Text == "SUBMIT INFO")
                {
                    e.Row.Cells[3].Text = "INFO SUBMITTED";
                }

                HyperLink hypreffno = (HyperLink)e.Row.Cells[0].Controls[0];
                hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
            }
            
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be network problem" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be network problem" + ex.ToString();
        }
    }

    protected void btnPayerSubmit_Click(object sender, EventArgs e)
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        objHCScheduleBO = new HCScheduleBO();        
        DataTable specdt = null;
        DataTable pkgdt = null;
        HelperDateUI objHelperDateUI = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;
        string msg="";
        try
        {
            if (FinalValidation())
            {
                objHelperDateUI = new HelperDateUI();
                objHCScheduleBO.REFNO = refid.Trim();
                objHCScheduleBO.HID = Convert.ToInt32(HID.Trim());
                objHCScheduleBO.HOSPITAL_ZONE = lblZone.Text.Trim();
                objHCScheduleBO.Scheme = hdnschemeid.Value.Trim();
                objHCScheduleBO.HOSPITAL_CODE = HdnHospcode.Value.Trim();
                objHCScheduleBO.HC_DISTRICT = lblDistrict.Text.Trim();
                objHCScheduleBO.HC_TALUK = lblTaluk.Text.Trim();
                objHCScheduleBO.HC_VILLAGE = lblVillage.Text.Trim();
                objHCScheduleBO.HC_ADDRESS = lblCampAddress.Text.Trim();
                objHCScheduleBO.HEALTH_CAMP_TYPE = lblHealthCampType.Text.Trim();
                objHCScheduleBO.CAMP_DR_NAME = hdnDocId.Value.Trim();
                objHCScheduleBO.CONTACT_NO = lblContactNo.Text.Trim();
                objHCScheduleBO.SUBMIT_STATUS = ddlStatus.SelectedItem.Text;
                objHCScheduleBO.PAYER_CODE = entitycode;
                objHCScheduleBO.PAYER_REMARKS = txtPayerRemarks.Text.Trim();

                objHCScheduleBO.HC_DATE_FROM = objHelperDateUI.IndiaToUS(lblDateFrom.Text);
                objHCScheduleBO.HC_DATE_TO = objHelperDateUI.IndiaToUS(lblDateTo.Text);
                objHCScheduleBO.PAYER_CODE = hdnpayercode.Value;

                string tym = lblTime.Text;
                string tym1 = lblCampEndtime.Text;
                string[] str = new string[3];
                string[] str1 = new string[3];
                str = tym.Split(':');
                str1 = tym1.Split(':');

                int hr = Convert.ToInt16(str[0].ToString());
                int mnt = Convert.ToInt16(str[1].ToString().Substring(0, 2));
                string meridian = str[1].ToString().Substring(2);
                DateTime fromtime = objHelperDateUI.TimeToUS(hr, mnt, meridian);
                objHCScheduleBO.HC_TIME = Convert.ToDateTime(fromtime);

                int hr1 = Convert.ToInt16(str1[0].ToString());
                int mnt1 = Convert.ToInt16(str1[1].ToString().Substring(0, 2));
                string meridian1 = str1[1].ToString().Substring(2);
                DateTime totime = objHelperDateUI.TimeToUS(hr1, mnt1, meridian1);
                objHCScheduleBO.HC_ENDTIME = Convert.ToDateTime(totime);


                objHCScheduleBO.PROVIDER_REMARKS = txtProviderRemarks.Text.Trim();
                objHCScheduleBO.PAYER_REMARKS = txtPayerRemarks.Text.Trim();
                objHCScheduleBO.APPROVE_STATUS = ddlStatus.SelectedItem.Text.Trim();
                objHCScheduleBO.APPROVE_TIME = System.DateTime.Now.ToString();
                pkgdt = new DataTable();
                pkgdt = SavePackageItems();
                specdt = new DataTable();
                specdt = saveSpeacilities();
                objHCScheduleBO.HCIndent = false;
                string Chkindent = "";
                bool flag = true;
                string type = "";
                if (entitytype.Contains("H"))
                {
                    //if (ddlStatus.SelectedItem.Text != "ACCEPT" || ddlStatus.SelectedItem.Text != "APPROVED")
                    //{
                    if (ddlStatus.SelectedItem.Text == "ACCEPT" || ddlStatus.SelectedItem.Text == "SUBMIT INFO")
                        {
                            objHCScheduleBO.HCIndent = true;
                        }
                        else
                        {
                            objHCScheduleBO.HCIndent = false;
                        }
                        if (gvPackages.Rows.Count == 0)
                        {
                            int cnt = CheckIndentation();
                            if (cnt != 0)
                            {
                                
                                objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();                                                            
                                objHealthCampScheduleHistoryBAL.InsertScheduleResponseDetails(objHCScheduleBO, pkgdt, userid);
                            }   
                            else
                            {
                               // objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                                // objHCScheduleBO.HCIndent = false;
                               // ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('Please Enter Manual Indentation Details.');</script>", false);
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Manual Indentation Details.')",false);
                                flag = true ;
                            }
                        }
                        else
                        {                                                  
                            objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                            objHealthCampScheduleHistoryBAL.InsertScheduleResponseDetails(objHCScheduleBO, pkgdt, userid);
                        }
                   // }
                    //else
                    //{
                        string isIndent=Convert.ToString(ViewState["IS_INDENT"]);
                        if (isIndent == "1")
                        {
                            Chkindent = Convert.ToString(ViewState["IndentFlow"]);
                            if (gvPackages.Rows.Count == 0)
                            {
                                if (Chkindent.Equals("1"))
                                {
                                    objHCScheduleBO.HCIndent = true;
                                }
                                else
                                {
                                    objHCScheduleBO.HCIndent = false;
                                }
                                objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                                objHealthCampScheduleHistoryBAL.InsertResponseDetails(objHCScheduleBO, userid);
                               // objHealthCampScheduleHistoryBAL.InsertIndentInfo(ddlStatus.SelectedItem.Text.Trim(), refid.Trim());
                            }
                            else if (ddlStatus.SelectedItem.Text == "INFO SUBMITTED" || ddlStatus.SelectedItem.Text == "RECONSIDER")
                            {                                
                                objHCScheduleBO.HCIndent = true;
                                objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                                objHealthCampScheduleHistoryBAL.InsertScheduleIndentResponseDetails(objHCScheduleBO, pkgdt, userid);
                            }
                        }
                        else
                        {
                            objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                            objHealthCampScheduleHistoryBAL.InsertScheduleResponseDetails(objHCScheduleBO, pkgdt, userid);
                        }
                    //}
                    if (flag)
                    {
                        msg = "Response for HealthCamp for the RefNo " + refid + " has been sent.";
                        Response.Redirect("HealthCampHospitalInbox.aspx", false);
                    }
                }
                if (entitytype.Contains("T"))
                {
                    
                    if (ddlStatus.SelectedItem.Text == "APPROVED")
                    {
                        //if (gvPackages.Rows.Count == 0)
                        //{
                        //    int cnt = CheckIndentation();
                        //    if (cnt != 0)
                        //    {
                        //        type = "";
                        //        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                        //        objHCScheduleBO.HCIndent = true;
                        //        objHealthCampScheduleHistoryBAL.InsertScheduleNewIndent(objHCScheduleBO, specdt, pkgdt, userid, type);
                        //        int Historyid = objHealthCampScheduleHistoryBAL.getMaxHid(refid);
                        //        SaveImages(objHCScheduleBO.REFNO, Historyid);
                        //    }
                        //}
                        //else
                        //{                          
                            objHCScheduleBO.HCIndent = true;
                            type = "PACKAGE";
                            objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                            objHealthCampScheduleHistoryBAL.InsertScheduleNewIndent(objHCScheduleBO, specdt, pkgdt, userid, type);
                            int Historyid = objHealthCampScheduleHistoryBAL.getMaxHid(refid);
                            SaveImages(objHCScheduleBO.REFNO, Historyid);
                       // }
                    }
                    else
                    {
                        if (gvPackages.Rows.Count == 0)
                        {
                            type = "";
                        }
                        else
                        {
                            type = "PACKAGE";
                        }
                        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                        objHCScheduleBO.HCIndent = true;
                        objHealthCampScheduleHistoryBAL.InsertScheduleNewIndent(objHCScheduleBO, specdt, pkgdt, userid, type);
                        int Historyid = objHealthCampScheduleHistoryBAL.getMaxHid(refid);
                        SaveImages(objHCScheduleBO.REFNO, Historyid);

                    }
                    msg = "Response for HealthCamp for the RefNo " + refid + " has been sent.";
                    Response.Redirect("HealthCamps.aspx", false);
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be network problem" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + ex.ToString();
        }  
        finally
        {
            string cachekey = "HCSCHEDULE_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            Session["msg"] = msg;
           ViewState["IndentFlow"] = "";
           ViewState["IS_INDENT"] = "";
            objHCScheduleBO = null;
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    protected void btnReRequest_Click(object sender, EventArgs e)
    {
        try
        {
            string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
            string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;
            Response.Redirect("HealthCampScheduleNew.aspx?RefNo=" + refid + "&HID=" + HID);
        }        
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void btnUnlock_Click(object sender, EventArgs e)
    {
        string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;
        string userrole = Convert.ToString(Session["userRole"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            //if (userrole.Contains("HealthCampApproverHOSP"))
            //{
            double lockval = 15;
            // string cachkey = entitycode + "PrauthClaimLock";
            // if (Cache[cachkey] == null)
            // {
            //     objPreAuthClaims.PreauthClaimLockCache(entitycode); //move this to PreAuthClaimsDAL
            // }
            // gdt = (DataTable)Cache[cachkey];
            // if (gdt.Rows.Count > 0)
            // {
            //    lockval = Convert.ToDouble(gdt.Rows[0].ItemArray.GetValue(0));
            // }
            string cachkey = "HealthCamp_" + refid + userrole;

            userid = Convert.ToString(Session["userid"]);
            if (Cache[cachkey] == null)
            {
                Cache.Insert(cachkey, userid, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                btnUnlock.Visible = true;
            }
            else
            {
                string lockedby = Convert.ToString(Cache[cachkey]);
                if (lockedby != userid)
                {
                    LblLockedBy.Visible = true;
                    LblLockedBy.Text = "Locked By: " + lockedby;
                }
                else
                {
                    btnUnlock.Visible = true;
                }

                lockedby = "";
            }
            userid = null;
            cachkey = null;
            //}
            //Locking
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }
   
    protected void gvPackages_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        string packageid = "";
        string refno = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        int Hid = ViewState["hid"] != null ? Convert.ToInt32(ViewState["hid"].ToString()) : 0;
        objHCScheduleNewBAL = new HCScheduleNewBAL();       
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {           
                if (refno.Length > 0)
                {                    
                    GridView GVSpl =e.Row.FindControl("GvPkgItems") as GridView ;
                    HiddenField hdn = e.Row.FindControl("hdnpackgid") as HiddenField;
                    
                        packageid += "'" + e.Row.Cells[0].Text + " ' ";
                        dt = new DataTable();
                        dt = objHealthCampScheduleHistoryBAL.LoadPackagesGv(refno, Hid, hdn.Value);
                        ViewState["PkgItemDt"] = dt;                    

                    GVSpl.DataSource = dt;
                    GVSpl.DataBind();
                    GVSpl.Columns[0].Visible = false;
                    GVSpl.Columns[1].Visible = false;
                    if (GVSpl.Rows.Count > 0)
                    {
                        foreach (GridViewRow gr in GVSpl.Rows)
                        {
                            TextBox txtQty = gr.FindControl("txtQty") as TextBox;
                            TextBox txtBill = gr.FindControl("txtBill") as TextBox;
                            TextBox txtRmrks = gr.FindControl("txtRemarks") as TextBox;
                            txtQty.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                            txtQty.Attributes.Add("OnPaste", "javascript:return false;");
                            txtBill.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                            txtBill.Attributes.Add("OnPaste", "javascript:return false;");
                            txtRmrks.Attributes.Add("OnPaste", "javascript:return false;");

                            txtQty.Text = dt.Rows[gr.RowIndex]["QUANTITY"].ToString();
                            txtBill.Text = dt.Rows[gr.RowIndex]["BILL_AMOUNT"].ToString();
                            txtRmrks.Text = dt.Rows[gr.RowIndex]["REMARKS"].ToString();
                            if (Convert.ToString(Request.QueryString["ST"]) != null)
                            {
                                txtQty.Enabled = false;
                                txtBill.Enabled = false;
                                txtRmrks.Enabled = false;
                            }
                        }
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            objHCScheduleNewBAL = null;
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        int filecount = GV_Accreditation.Rows.Count;
        string[] fPath = new string[filecount];
        FileInfo filetotal, tempfile;
        string fext = "";
        bool flagcreate = false;
        bool isopen = true;
        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string payer = Session["entityname"].ToString();
        string pdfFilePath = fixedpath + refno + "-" + payer + ".pdf";
        string zipFilePath = fixedpath + refno + "-" + payer + ".zip";
        GridViewRow row = null;
        string filename = "";
        for (int i = 0; i < filecount; i++)
        {
            filename = GV_Accreditation.Rows[i].Cells[0].Text;
            if (filename.Length > 3)
            {
                fPath[i] = fixedpath + filename;

                //If file doesn't exists... Check filename contains '&' then replace with '_'
                if (!File.Exists(fPath[i]))
                {
                    if (fPath[i].Contains("&"))
                    {
                        fPath[i] = fPath[i].Replace("&", "_");
                    }
                }
            }
        }

        //Check for the newly uploaded files
        filetotal = new FileInfo(zipFilePath);
        if (filetotal.Exists)
        {
            for (int i = 0; i < filecount; i++)
            {
                if (fPath[i] != null)
                {
                    tempfile = new FileInfo(fPath[i]);
                    if (tempfile.Exists)
                    {
                        if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                        {
                            flagcreate = true;
                            break;
                        }
                    }
                }
            }
        }
        else
        {
            flagcreate = true;
        }

        if (flagcreate)
        {
            try
            {
                //Create consolidated pdf file
                PdfDocument outputdoc = new PdfDocument();
                XFont font = new XFont("Verdana", 24);
                XRect rect = new XRect(100, 100, 400, 400);
                PdfDocument inputdoc;
                PdfOutline outline;
                PdfPage docpage;
                XGraphics gfx;
                XImage image;

                double ratio;
                double w0;
                double h0;
                double w1;
                double h1;

                string fname;
                bool flag = true;
                bool fileexists = false;
                int count = 0;

                for (int i = 0; i < filecount; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (File.Exists(fPath[i]))
                        {
                            fileexists = true;
                            break;
                        }
                    }
                }

                if (fileexists)
                {
                    docpage = outputdoc.AddPage();
                    gfx = XGraphics.FromPdfPage(docpage);
                    gfx.DrawString("Uploaded Reports/Files", font, XBrushes.Blue, rect, XStringFormats.Center);
                    outline = outputdoc.Outlines.Add("Uploaded Reports/Files", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                    w0 = docpage.Width - 10;
                    h0 = docpage.Height - 10;

                    for (int i = 0; i < filecount; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                filetotal = new FileInfo(fPath[i]);
                                fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                fext = filetotal.Extension.ToLower();
                                if (fext == ".pdf")
                                {
                                    inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                    count = inputdoc.PageCount;
                                    for (int idx = 0; idx < count; idx++)
                                    {
                                        docpage = inputdoc.Pages[idx];

                                        if (flag)
                                        {
                                            docpage = outputdoc.AddPage(docpage);
                                            outline.Outlines.Add(fname, docpage, true);

                                            flag = false;
                                        }
                                        else
                                        {
                                            outputdoc.AddPage(docpage);
                                        }
                                    }
                                    flag = true;
                                    inputdoc.Close();
                                }
                                else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                {
                                    docpage = outputdoc.AddPage();
                                    outline.Outlines.Add(fname, docpage, true);

                                    gfx = XGraphics.FromPdfPage(docpage);
                                    image = XImage.FromFile(fPath[i]);

                                    h1 = image.Height;
                                    w1 = image.Width;
                                    ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > h0)
                                    {
                                        h1 = h0;
                                        w1 = 1 / ratio * h0;
                                    }

                                    gfx.DrawImage(image, 5, 5, w1, h1);

                                    image.Dispose();
                                }
                            }
                        }
                    }
                }

                if (outputdoc.PageCount > 0)
                {
                    outputdoc.Save(pdfFilePath);
                }

                outputdoc.Dispose();


                if (File.Exists(pdfFilePath))
                {
                    //Zipping consolidated pdf file
                    ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                    ZipEntry entry;
                    FileStream sReader;
                    byte[] buff;

                    filetotal = new FileInfo(pdfFilePath);

                    entry = new ZipEntry(filetotal.Name);
                    sReader = File.OpenRead(pdfFilePath);
                    buff = new byte[Convert.ToInt32(sReader.Length)];
                    sReader.Read(buff, 0, (int)sReader.Length);
                    entry.DateTime = filetotal.LastWriteTime;
                    entry.Size = sReader.Length;
                    sReader.Close();
                    zipOut.PutNextEntry(entry);
                    zipOut.Write(buff, 0, buff.Length);

                    zipOut.Finish();
                    zipOut.Close();

                    //Remove consolidated pdf file
                    filetotal.Delete();
                }
            }
            catch (Exception ex)
            {
                isopen = false;
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message+ "');", true);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files.');", true);
            }
        }

        if (isopen)
        {
            //Transmit consolidated zip file
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                Response.AddHeader("Content-Length", filetotal.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(filetotal.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist');", true);
            }
        }
    }

    //protected void btnManualIndentation_Click(object sender, EventArgs e)
    //{
    //    string refid = "";
    //    int Hid = 0;
    //    try
    //    {
    //        if (ViewState["refno"] != null)
    //        {
    //             refid = ViewState["refno"].ToString();
    //        }
    //        if (ViewState["hid"] != null)
    //        {
    //             Hid = Convert.ToInt32(ViewState["hid"].ToString());
    //        }
            
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('HealthCampIndent.aspx?REFNO=" + refid + "&HID=" + Hid + "');", true);
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        lblmsg.Text = "There seems to be an Exception." + ex.Message;
    //    }
    //}

    //protected void HyperLinkRefNo_Click(object sender, EventArgs e)
    //{
    //    string refid = Request.QueryString["REFNO"].ToString();
    //  //  int Hid = Convert.ToInt32(Request.QueryString["HID"].ToString());
    //    try
    //    {
    //        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
    //        int Hid = objHealthCampScheduleHistoryBAL.getMaxHid(refid);
    //        Response.Redirect("HealthCampScheduleHistory.aspx?REFNO=" + refid + "&HID=" + Hid, false);
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        lblmsg.Text = "There seems to be an Exception." + ex.Message;
    //    }
    //}
    
    protected void btnHidden_Click(object sender, EventArgs e)
    {
       // lblManualIndentation.Text = Session["msg"].ToString();
        Session["msg"] = "";
    }

    protected void btnResubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
            string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;
            Response.Redirect("HealthCampScheduleNew.aspx?RefNo=" + refid + "&HID=" + HID+"&ST=RS");
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be network problem" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + ex.ToString();
        }
        finally
        {
            //Session["msg"] = msg;
            objHCScheduleBO = null;
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        objHCScheduleBO = new HCScheduleBO();
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable specdt = null;
        DataTable pkgdt = null;
        HelperDateUI objHelperDateUI = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;
        string msg = "";
        try
        {
            //if (FinalValidation())
            //{
                objHelperDateUI = new HelperDateUI();
                objHCScheduleBO.REFNO = refid.Trim();
                objHCScheduleBO.HID = Convert.ToInt32(HID.Trim());
                objHCScheduleBO.HOSPITAL_ZONE = lblZone.Text.Trim();
                objHCScheduleBO.Scheme = hdnschemeid.Value.Trim();
                objHCScheduleBO.HOSPITAL_CODE = HdnHospcode.Value.Trim();
                objHCScheduleBO.HC_DISTRICT = lblDistrict.Text.Trim();
                objHCScheduleBO.HC_TALUK = lblTaluk.Text.Trim();
                objHCScheduleBO.HC_VILLAGE = lblVillage.Text.Trim();
                objHCScheduleBO.HC_ADDRESS = lblCampAddress.Text.Trim();
                objHCScheduleBO.HEALTH_CAMP_TYPE = lblHealthCampType.Text.Trim();
                objHCScheduleBO.CAMP_DR_NAME = hdnDocId.Value.Trim();
                objHCScheduleBO.CONTACT_NO = lblContactNo.Text.Trim();
                objHCScheduleBO.SUBMIT_STATUS = "CANCEL";
                objHCScheduleBO.PAYER_CODE = entitycode;   
                objHCScheduleBO.HC_DATE_FROM = objHelperDateUI.IndiaToUS(lblDateFrom.Text);
                objHCScheduleBO.HC_DATE_TO = objHelperDateUI.IndiaToUS(lblDateTo.Text);
                objHCScheduleBO.PAYER_CODE = hdnpayercode.Value;

              //  objHCScheduleBO.PROVIDER_REMARKS = txtProviderRemarks.Text.Trim();
                objHCScheduleBO.PAYER_REMARKS = TxtCancelremarks.Text.Trim();
                string tym = lblTime.Text;
                string tym1 = lblCampEndtime.Text;
                string[] str = new string[3];
                string[] str1 = new string[3];
                str = tym.Split(':');
                str1 = tym1.Split(':');

                int hr = Convert.ToInt16(str[0].ToString());
                int mnt = Convert.ToInt16(str[1].ToString().Substring(0, 2));
                string meridian = str[1].ToString().Substring(2);
                DateTime fromtime = objHelperDateUI.TimeToUS(hr, mnt, meridian);
                objHCScheduleBO.HC_TIME = Convert.ToDateTime(fromtime);

                int hr1 = Convert.ToInt16(str1[0].ToString());
                int mnt1 = Convert.ToInt16(str1[1].ToString().Substring(0, 2));
                string meridian1 = str1[1].ToString().Substring(2);
                DateTime totime = objHelperDateUI.TimeToUS(hr1, mnt1, meridian1);
                objHCScheduleBO.HC_ENDTIME = Convert.ToDateTime(totime);
                DataTable spdt = new DataTable();
                spdt = saveSpeacilities();
                pkgdt = new DataTable();
                pkgdt = SavePackageItems();
                if (GV_Accreditation.Rows.Count > 0)
                {
                    foreach (GridViewRow gr in GV_Accreditation.Rows)
                    {
                        if (gr.RowIndex == 0)
                        {
                            objHCScheduleBO.UPLOAD_PLAN_DOC1 = gr.Cells[0].Text.Trim();
                            objHCScheduleBO.UPLOAD_PLAN_DOC1_REMARKS = gr.Cells[1].Text.Trim();
                        }
                        if (gr.RowIndex == 1)
                        {
                            objHCScheduleBO.UPLOAD_PLAN_DOC2 = gr.Cells[0].Text.Trim();
                            objHCScheduleBO.UPLOAD_PLAN_DOC2_REMARKS = gr.Cells[1].Text.Trim();
                        }
                    }
                }
                objHCScheduleNewBAL.InsertScheduleCancelDetails(objHCScheduleBO,spdt, pkgdt, userid);

                string CacheKey1 = "HealthCamps_" + Session.SessionID;
                if (Cache[CacheKey1] != null)
                {
                    Cache.Remove(CacheKey1);
                }
                msg = "HealthCamp for the RefNo " + refid + " has been Cancelled.";
                Response.Redirect("HealthCamps.aspx", false);
            //}
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be network problem" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team." + ex.ToString();
        }
        finally
        {
             Session["msg"] = msg;
            objHCScheduleBO = null;
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        int Hid = ViewState["hid"] != null ? Convert.ToInt32(ViewState["hid"].ToString()) : 0;
        string entitytype = Session["entitytype"].ToString();
        string refno = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        try
        {
            objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
            int maxHID = objHealthCampScheduleHistoryBAL.getMaxHid(refno);
            if (ddlStatus.SelectedIndex != null)
            {
                if (entitytype.Contains("T"))
                {
                    if (maxHID == Hid)
                    {
                        if (ddlStatus.SelectedItem.Text == "CANCEL")
                        {
                            btnPayerSubmit.Visible = true;
                            btnReRequest.Visible = false;
                            txtPayerRemarks.Visible = true;
                            txtProviderRemarks.Visible = false;
                            //Label1.Visible = false;
                        }
                        else if (ddlStatus.SelectedItem.Text == "Select Status")
                        {
                            btnReRequest.Visible = false;
                            btnPayerSubmit.Visible = false;
                            txtPayerRemarks.Visible = false;
                        }                       
                        else
                        {
                            btnReRequest.Visible = true;
                            btnPayerSubmit.Visible = false;
                            txtPayerRemarks.Visible = false;
                        }
                    }
                    else 
                    {
                        ddlStatus.Enabled = false;
                    }
                }
                if (entitytype.Contains("H"))
                {
                    if (ddlStatus.SelectedItem.Text == "ACCEPT" && gvPackages.Rows.Count==0)
                    {
                        int cnt = CheckIndentation();
                        if (cnt != 0)
                        {
                            hdnIndent.Value = "1";
                        }
                        else
                        {
                            hdnIndent.Value = "0";
                        }
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
        }
    }
    #endregion

    #region PRIVATE FIELDS

    private void HistoryDetails(string refno,int Hid)
    {
        maxHID = objHealthCampScheduleHistoryBAL.getMaxHid(refno);  
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        string entitytype = Session["entitytype"].ToString();
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.GetScheduleHistory(refno, Hid);
            if (dt.Rows.Count > 0)
            {                
                HyperLinkRefNo.Text = refno;
                lblHospital.Text = dt.Rows[0]["HOSPNAME"].ToString();
                lblDistrict.Text = dt.Rows[0]["HC_DISTRICT"].ToString();
                lblTaluk.Text = dt.Rows[0]["HC_TALUK"].ToString();
                lblVillage.Text = dt.Rows[0]["HC_VILLAGE"].ToString();
                lblCampAddress.Text = dt.Rows[0]["HC_ADDRESS"].ToString();
                lblHealthCampType.Text = dt.Rows[0]["HEALTH_CAMP_TYPE"].ToString();
                lblCampDoctorName.Text = dt.Rows[0]["DOCNAME"].ToString();
                lblContactNo.Text = dt.Rows[0]["CONTACT_NO"].ToString();
                lblDateFrom.Text = dt.Rows[0]["HC_DATE_FROM"].ToString();
                lblDateTo.Text = dt.Rows[0]["HC_DATE_TO"].ToString();
                lblTime.Text = dt.Rows[0]["HC_TIME"].ToString();
                lblCampEndtime.Text = dt.Rows[0]["HC_ENDTIME"].ToString();
                lblDuration.Text = dt.Rows[0]["DURATION"].ToString() + " days";
                lblPayerRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();
                HdnHospcode.Value = dt.Rows[0]["HOSPITAL_CODE"].ToString();
                hdnDocId.Value = dt.Rows[0]["CAMP_DR_ID"].ToString();
                hdnpayercode.Value = dt.Rows[0]["PAYER_CODE"].ToString();
                hdnschemeid.Value = dt.Rows[0]["PAYER_SCHEME_CODE"].ToString();
                HdnZone.Value = dt.Rows[0]["HOSPITAL_ZONE"].ToString();
                lblZone.Text = dt.Rows[0]["HOSPITAL_ZONE"].ToString();
                lblScheme.Text = dt.Rows[0]["POLICYNAME"].ToString();
                txtProviderRemarks.Text = dt.Rows[0]["PROVIDER_REMARKS"].ToString();
                lblProviderRemarks.Text = dt.Rows[0]["PROVIDER_REMARKS"].ToString();
               // txtPayerRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();
                txtPayerRemarks.Visible = false;
                lblPayerRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();
                //HyperLinkRefNo.NavigateUrl = "HealthCampScheduleHistory.aspx?refno=" + refno + "&HID=" + Hid;
                //ddlStatus.Enabled = false;
                // Karthick NCD Update 14/02/2015
                lblDM_MALE_SCREENED.Text = dt.Rows[0]["DM_MALE_SCREENED"].ToString();
                lblDM_FEMALE_SCREENED.Text = dt.Rows[0]["DM_FEMALE_SCREENED"].ToString();
                lblDM_MALE_POSITIVE.Text = dt.Rows[0]["DM_MALE_POSITIVE"].ToString();
                lblDM_FEMALE_POSITIVE.Text = dt.Rows[0]["DM_FEMALE_POSITIVE"].ToString();
                lblHT_MALE_SCREENED.Text = dt.Rows[0]["HT_MALE_SCREENED"].ToString();
                lblHT_FEMALE_SCREENED.Text = dt.Rows[0]["HT_FEMALE_SCREENED"].ToString();
                lblHT_MALE_POSITIVE.Text = dt.Rows[0]["HT_MALE_POSITIVE"].ToString();
                lblHT_FEMALE_POSITIVE.Text = dt.Rows[0]["HT_FEMALE_POSITIVE"].ToString();

                lblStatus.Visible = true;
                lblStatus.Text=dt.Rows[0]["CURRENT_STATUS"].ToString();
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "SUBMIT")
                {
                    lblStatus.Text = "SUBMITTED";
                }
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "SUBMIT INFO")
                {
                    lblStatus.Text = "INFO SUBMITTED";
                }
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "ACCEPT")
                {
                    lblStatus.Text = "ACCEPTED";
                }
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "OBJECT")
                {
                    lblStatus.Text = "OBJECTED";
                }
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "CANCEL")
                {
                    lblStatus.Text = "CANCELLED";
                }

                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "NEED MORE INFO")
                {
                    if (entitytype.Contains("H"))
                    {
                        ddlStatus.Visible = false;
                    }
                    else if (entitytype.Contains("T"))
                    {
                        ddlStatus.Visible = true;
                    }
                    else
                    {
                        ddlStatus.ClearSelection();
                        LoadStatus();
                        ddlStatus.Items.FindByText("SUBMIT INFO").Selected = true;
                        ddlStatus.Enabled = false;
                    }
                }
                else if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "OBJECT")
                {
                    if (entitytype.Contains("H"))
                    {
                        ddlStatus.Visible = false;
                    }
                    else
                    {
                        ddlStatus.ClearSelection();
                        LoadStatus();
                        ddlStatus.Items.FindByText("RECONSIDER").Selected = true;
                        ddlStatus.Enabled = false;
                    }
                }
                else if ((dt.Rows[0]["CURRENT_STATUS"].ToString() == "CANCEL") || (dt.Rows[0]["CURRENT_STATUS"].ToString() == "ACCEPT"))
                {
                    ddlStatus.Visible = false;
                }
                else
                {
                    LoadStatus();
                }
                if (dt.Rows[0]["APPROVE_TIME"].ToString() != "")
                {
                    //ddlStatus.Visible = false;
                    btnPayerSubmit.Visible = false;
                }
                else
                {
                    btnPayerSubmit.Visible = true;
                }
                string userrole = Convert.ToString(Session["userrole"]);
                if (dt.Rows[0]["APPROVE_STATUS"].ToString() == "NEED MORE INFO" || dt.Rows[0]["APPROVE_STATUS"].ToString() == "OBJECT")
                {
                    if (userrole != "CampCoordinator")
                    {
                        btnReRequest.Visible = true;
                    }
                }
                else if (dt.Rows[0]["APPROVE_STATUS"].ToString() == "ACCEPT")
                {
                    btnReRequest.Visible = false;
                    btnPayerSubmit.Visible = false;
                }
                else if (dt.Rows[0]["APPROVE_STATUS"].ToString() != "")
                {
                    btnPayerSubmit.Visible = false;
                }
                else
                {
                    if (userrole == "CampManager")
                    {
                        btnPayerSubmit.Visible = false;
                    }
                }
                if (entitytype.Contains("T") && (lblStatus.Text.Contains("SUBMITTED")))
                {
                    Label1.Visible = false;
                }

                if (dt.Rows[0]["IS_INDENT"].ToString() == "True")
                {
                    ViewState["IS_INDENT"]="1";
                    ViewState["IndentStatus"] = "INDENT";
                    if (entitytype.Contains("T") )
                    {
                        ddlStatus.Visible = true;
                        ddlStatus.Enabled = true;
                        LoadStatus();
                        if (lblStatus.Text.Contains("ACCEPTED"))
                        {
                            ViewState["IndentFlow"] = "1";
                            btnPayerSubmit.Visible = true;
                            btnReRequest.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            txtPayerRemarks.Visible = true;
                            txtProviderRemarks.Visible = false;
                        }
                                if (maxHID == Hid)
                                {
                                     if (lblStatus.Text.Contains("DENIED") )
                                     {
                                         ViewState["IndentFlow"] = "1";
                                         ddlStatus.Visible = false;
                                         txtProviderRemarks.Visible = false;
                                         btnCacel.Visible = false;
                                         btnResubmit.Visible = false;                                     
                                     }
                                     if (lblStatus.Text.Contains("RECONSIDER"))
                                     {
                                         btnCacel.Visible = false;
                                         btnResubmit.Visible = false;
                                         btnPayerSubmit.Visible = true;
                                         txtProviderRemarks.Visible = false;
                                         txtPayerRemarks.Visible = true;
                                     }
                                     if (lblStatus.Text.Contains("APPROVED"))
                                     {
                                         ddlStatus.Visible = false;
                                         btnCacel.Visible = false;
                                         btnResubmit.Visible = false;
                                         btnPayerSubmit.Visible = false;
                                         txtProviderRemarks.Visible = false;
                                         txtPayerRemarks.Visible = false;
                                         Label1.Visible = false;
                                     }
                                     if (lblStatus.Text.Contains("INFO SUBMITTED"))
                                     {
                                         ViewState["IndentFlow"] = "1";
                                         Label1.Visible = true;
                                         btnCacel.Visible = false;
                                         btnResubmit.Visible = false;
                                         btnPayerSubmit.Visible = true;
                                         txtProviderRemarks.Visible = false;
                                         txtPayerRemarks.Visible = true;
                                     }
                                     if (lblStatus.Text.Contains("NEED MORE INFO"))
                                     {
                                         ddlStatus.Visible = false;
                                         btnCacel.Visible = false;
                                         btnResubmit.Visible = false;
                                         btnPayerSubmit.Visible = false;
                                         txtProviderRemarks.Visible = false;
                                         txtPayerRemarks.Visible = false;
                                     }
                                } 
                    }
                    if (entitytype.Contains("H"))
                    {
                        ddlStatus.Visible = true;
                        ddlStatus.Enabled = true;
                        LoadStatus();
                        if (lblStatus.Text.Contains("ACCEPTED"))
                        {
                            ddlStatus.Visible = false;
                            btnReRequest.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            txtProviderRemarks.Visible = false;
                            btnPayerSubmit.Visible = false;                          
                        }
                        // if (lblStatus.Text.Contains("APPROVED"))
                        //{
                        //    ddlStatus.Items.FindByText("APPROVED").Selected = true;
                        //    ddlStatus.Enabled = false;
                        //    btnReRequest.Visible = false;
                        //    btnResubmit.Visible = false;
                        //    btnCacel.Visible = false;
                        //    txtProviderRemarks.Visible = true;
                        //    btnPayerSubmit.Visible = true; 
                        //}                       
                         if (lblStatus.Text.Contains("DENIED"))
                        {
                            ddlStatus.Visible = false;                         
                            btnPayerSubmit.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            Label1.Visible = false;
                            txtProviderRemarks.Visible = false;
                        }
                         if (lblStatus.Text.Contains("NEED MORE INFO"))
                         {
                             ViewState["IndentFlow"] = "1";
                             ddlStatus.Items.FindByText("SUBMIT INFO").Selected = true;
                            ddlStatus.Enabled = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            btnPayerSubmit.Visible = true;
                        }
                        if (lblStatus.Text.Contains("INFO SUBMITTED"))
                        {
                            ddlStatus.Visible = false;
                            btnReRequest.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            txtProviderRemarks.Visible = false;
                            btnPayerSubmit.Visible = false;
                        }
                        // if (lblStatus.Text.Contains("RECONSIDER"))
                        //{
                        //    ViewState["IndentFlow"] = "1";
                        //    ddlStatus.Visible = false;
                        //    txtProviderRemarks.Visible = false;
                        //    btnCacel.Visible = false;
                        //    btnResubmit.Visible = false;
                        //}
                        if (lblStatus.Text.Contains("APPROVED") && dt.Rows[0]["SUBMIT_STATUS"].ToString() == "APPROVED" )
                        {
                            ddlStatus.Visible = false;
                            btnReRequest.Visible = false;
                            btnResubmit.Visible = false;
                            btnCacel.Visible = false;
                            txtProviderRemarks.Visible = false;
                            Label1.Visible = false;
                            btnPayerSubmit.Visible = false;
                        }
                    }
                }

            }
            HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("HealthCampScheduleHistory.aspx?refno=" + refno + "&HID=" + objHealthCampScheduleHistoryBAL.getMaxHid(refno));
        }
        finally
        { 
          objHealthCampScheduleHistoryBAL = null;
            if( dt!= null)
            {
                dt.Dispose();
            }
        }
    }

    private void LoadHistoryGv(string refno)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        try
        {            
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.LoadHistoryGv(refno);
            if (dt.Rows.Count > 0)
            {
                HistoryGridView.DataSource = dt;
                HistoryGridView.DataBind();
            }
            else
            {
                lblmsg.Text = "There is no Item to Show";
            }
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }    
    }

    private void LoadSpeaciality(string refno, int Hid)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();        
        DataTable Dtbl = null;
        try
        {
            Dtbl = new DataTable();
            Dtbl = objHealthCampScheduleHistoryBAL.LoadSpecialiyGv(refno,Hid);

            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITYID1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY1", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY2", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY3", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITYID4", typeof(string)));
            dt.Columns.Add(new DataColumn("SPECIALITY4", typeof(string)));
            if (Dtbl.Rows.Count > 0)
            {
                int k = 0;
                for (int i = 0; i <= 7; i++)
                {
                    dr = dt.NewRow();
                    dr["SPECIALITYID1"] = "";
                    dr["SPECIALITY1"] = "";
                    dr["SPECIALITYID2"] = "";
                    dr["SPECIALITY2"] = "";
                    dr["SPECIALITYID3"] = "";
                    dr["SPECIALITY3"] = "";
                    dr["SPECIALITYID4"] = "";
                    dr["SPECIALITY4"] = "";
                    dt.Rows.Add(dr);
                    int indx = 0;
                    int s = 0;
                    for (int j = 0; j < 8; j++)
                    {
                        if (k >= Dtbl.Rows.Count)
                        {
                            break;
                        }
                        if (s == 4)
                        {
                            break;
                        }
                        else
                        {
                            dt.Rows[i][indx] = Dtbl.Rows[k]["SPECIALITY_ID"].ToString().Replace("&amp;", "");
                            dt.Rows[i][indx + 1] = Dtbl.Rows[k]["SPECIALITYNAME"].ToString().Replace("&amp;", "");
                            indx = indx + 2;
                            k++;
                            s++;
                        }
                    }
                    if (k >= Dtbl.Rows.Count)
                    {
                        break;
                    }
                }
            }
            gvSpecialities.Columns[0].Visible = true;
            gvSpecialities.Columns[1].Visible = true;
            gvSpecialities.Columns[2].Visible = true;
            gvSpecialities.Columns[3].Visible = true;
            gvSpecialities.Columns[4].Visible = true;
            gvSpecialities.Columns[5].Visible = true;
            gvSpecialities.Columns[6].Visible = true;
            gvSpecialities.Columns[7].Visible = true;

            gvSpecialities.DataSource = dt;
            gvSpecialities.DataBind();

            foreach (GridViewRow Gr in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;
                chk1.Checked = true;
                chk2.Checked = true;
                chk3.Checked = true;
                chk4.Checked = true;
                //int Gc = gvSpecialities.Rows.Count;
                for (int d = 0; d < gvSpecialities.Rows.Count; d++)
                {
                    for (int h = 1; h < 8; h++)
                    {
                        if (Gr.Cells[h].Text.Length < 0)
                        {
                            Gr.Cells[h].Visible = false;
                        }
                        h++;
                    }
                    d++;
                }
            }
        }
        catch (HttpException ex)
        {
           // lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team.";
        }
        finally
        {
            if (Dtbl != null)
            {
                Dtbl.Dispose();
            }
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    private void FillHistoryUploadFiles(string refno, int Hid)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL(); 
        DataTable gridDt = new DataTable();
        DataTable dt = new DataTable();
        DataRow dr = null; 
        gridDt.Columns.Add("UPLOADEDFILES");
        gridDt.Columns.Add("REMARKS");
        try
        {
            dt = objHealthCampScheduleHistoryBAL.LoadUploadFilesGv(refno, Hid);
            if (dt.Rows.Count > 0)
            {
                for (int i = 2; i < 4; i++)
                {
                    if (dt.Rows[0][i].ToString() != "")
                    {
                        dr = gridDt.NewRow();
                        dr["UPLOADEDFILES"] = dt.Rows[0][i].ToString();
                        dr["REMARKS"] = dt.Rows[0][i + 2].ToString();
                        gridDt.Rows.Add(dr);
                    }
                }
                GV_Accreditation.DataSource = gridDt;
                GV_Accreditation.DataBind();
                if (gridDt.Rows.Count > 0)
                {
                    if (gridDt.Rows.Count > 1)
                    {
                        LbDownloadAll.Visible = true;
                    }
                }
                else
                {
                    lblUPLOADEDFILES.Text = "There Is No upload Docs to show.";
                }
            }
           
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;         
        }
    }

    private void Download_Click()
    {
        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string buff = ViewState["file"].ToString();
        int buff1 = GV_Accreditation.SelectedIndex;
        string path = fixedpath + buff;
        System.IO.FileInfo file = new System.IO.FileInfo(path);

        if (file.Exists)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            Response.AddHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(file.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    private void LoadPackagesGv(string refno, int Hid)
    {
        string entitytype = Session["entitytype"].ToString();
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;        
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.LoadPackageName(refno, Hid);
            if (dt.Rows.Count > 0)
            {
                gvPackages.DataSource = dt;
                gvPackages.DataBind();
               // btnManualIndentation.Visible = false;
                hdnIndent.Value = "1";
                
                    foreach (GridViewRow Gv in gvPackages.Rows)
                    {
                        GridView GvPkgItems = gvPackages.Rows[Gv.RowIndex].FindControl("GvPkgItems") as GridView;
                        foreach (GridViewRow Gr in GvPkgItems.Rows)
                        {
                            TextBox txtQty1 = Gr.FindControl("txtQty") as TextBox;
                            TextBox TxtBill1 = Gr.FindControl("txtBill") as TextBox;
                            TextBox txtRmrks1 = Gr.FindControl("txtRemarks") as TextBox;
                            if (entitytype.Contains("T"))
                            {
                                txtQty1.Enabled = false;
                                TxtBill1.Enabled = false;
                                txtRmrks1.Enabled = false;
                            }
                            else if ((entitytype.Contains("H")))
                            {
                                if (lblStatus.Text.Contains("APPROVED"))
                                {
                                    txtQty1.Enabled = false;
                                    TxtBill1.Enabled = false;
                                    txtRmrks1.Enabled = false;
                                }
                                else
                                {
                                    txtQty1.Enabled = true;
                                    TxtBill1.Enabled = true;
                                    txtRmrks1.Enabled = true;
                                }
                            }
                        }
                    }
            }
            else
            {
               // btnManualIndentation.Visible = true;
                hdnIndent.Value = "0";
                lblPackage.Text = "There is No Package Items to Show";
            }
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    private void LoadStatus()
    {
        string workflow = "";
        string entitytype = Session["entitytype"].ToString();
        string userrole = Convert.ToString(Session["userrole"]);
        if (ViewState["IndentStatus"] == "INDENT")
        {
            workflow = "INDENT";
        }
        else
        {
             workflow = "SCHEDULE";
        }
        objHealthCampsBAL = new HealthCampsBAL();       

        DataTable zonedt = null;
        try
        {
            zonedt = objHealthCampsBAL.GetStatus(userrole, workflow);
            ddlStatus.DataSource = zonedt;
            ddlStatus.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlStatus.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlStatus.DataBind();

            ddlStatus.Items.Insert(0, "Select Status");
            ddlStatus.Items[0].Value = "0";
        }
        finally
        {
            ViewState["IndentStatus"] = "";
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }

    private DataTable saveSpeacilities()
    {
        DataTable dt = new DataTable();
        try
        {

            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITY_ID", typeof(string)));

            foreach (GridViewRow Gr in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;
                if (chk1.Checked == true)
                {
                    if (Gr.Cells[1].Text.Length > 0)
                    {
                        if (Gr.Cells[1].Text != "&nbsp;")
                        {
                            dr = dt.NewRow();
                            dr["SPECIALITY_ID"] = chk1.ToolTip;
                            dt.Rows.Add(dr);
                        }
                    }
                }
                if (chk2.Checked == true)
                {
                    if (Gr.Cells[3].Text.Length > 0)
                    {
                        if (Gr.Cells[3].Text != "&nbsp;")
                        {
                            dr = dt.NewRow();
                            dr["SPECIALITY_ID"] = chk2.ToolTip;
                            dt.Rows.Add(dr);
                        }
                    }
                }
                if (chk3.Checked == true)
                {
                    if (Gr.Cells[5].Text.Length > 0)
                    {
                        if (Gr.Cells[5].Text != "&nbsp;")
                        {
                            dr = dt.NewRow();
                            dr["SPECIALITY_ID"] = chk3.ToolTip;
                            dt.Rows.Add(dr);
                        }
                    }
                }
                if (chk4.Checked == true)
                {
                    if (Gr.Cells[7].Text.Length > 0)
                    {
                        if (Gr.Cells[7].Text != "&nbsp;")
                        {
                            dr = dt.NewRow();
                            dr["SPECIALITY_ID"] = chk4.ToolTip;
                            dt.Rows.Add(dr);
                        }
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool FinalValidation()
    {
        bool flag = true;
        long num;
        //if (ddlStatus.SelectedIndex < 1)
        //{
        //    lblmsg.Text = "Please Select Status";
        //    return false;
        //}

        //if (ddlStatus.SelectedItem.Text == "ACCEPT")
        //{
            
        //    foreach (GridViewRow Gv in gvPackages.Rows)
        //    {
        //        GridView GvPkgItems = gvPackages.Rows[Gv.RowIndex].FindControl("GvPkgItems") as GridView;
        //        if (GvPkgItems.Rows.Count > 0)
        //        {
        //            foreach (GridViewRow Gr in GvPkgItems.Rows)
        //            {
        //                TextBox txtQty = Gr.FindControl("txtQty") as TextBox;
        //                TextBox TxtBill = Gr.FindControl("txtBill") as TextBox;
        //                TextBox txtRmrks = Gr.FindControl("txtRemarks") as TextBox;
        //                //if (!Int64.TryParse(txtQty.Text.Trim(), out num))
        //                //{
        //                if (txtQty.Text == "" ||  txtQty.Text == "0")
        //                {
        //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Quantity')", true);
        //                    txtQty.Focus();
        //                    flag = false;
        //                    break;
        //                }
        //                //}
        //                //if (!Int64.TryParse(TxtBill.Text.Trim(), out num))
        //                //{
        //                if (TxtBill.Text == "" || TxtBill.Text == "0")
        //                {
        //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Bill')", true);
        //                    TxtBill.Focus();
        //                    flag = false;
        //                    break;
        //                }
        //                //}

        //                if (txtRmrks.Text == "" || txtRmrks.Text == "0")
        //                {
        //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Remarks')", true);
        //                    txtRmrks.Focus();
        //                    flag = false;
        //                    break;
        //                }
        //            }
        //        }
        //    }
        //} 
        return flag;  
    }

    private DataTable SavePackageItems()
    {
        HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        DataTable dtitems = new DataTable();
        string refno = Request.QueryString["REFNO"].ToString();
        int index = 0;
        try
        {
            dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("PKGID", typeof(string)));
            dt.Columns.Add(new DataColumn("PKGITEMID", typeof(string)));
            dt.Columns.Add(new DataColumn("AMOUNT", typeof(string)));
            dt.Columns.Add(new DataColumn("QTY", typeof(string)));
            dt.Columns.Add(new DataColumn("BILL", typeof(string)));
            dt.Columns.Add(new DataColumn("Remarks", typeof(string)));
            dt.Columns.Add(new DataColumn("TOTALPACKAGERATE", typeof(string)));
            dt.Columns.Add(new DataColumn("PACKAGE_AFFILIATE_ID", typeof(string)));

            foreach (GridViewRow Gv in gvPackages.Rows)
            {
                GridView GvPkgItems = gvPackages.Rows[Gv.RowIndex].FindControl("GvPkgItems") as GridView;

                if (GvPkgItems.Rows.Count > 0)
                {
                    foreach (GridViewRow Gr in GvPkgItems.Rows)
                    {
                        HiddenField hdnPkgId = Gr.FindControl("hdnpkgid") as HiddenField;
                        HiddenField hdnPkgItemId = Gr.FindControl("hdnpkgItemsid") as HiddenField;
                        TextBox txtQty = Gr.FindControl("txtQty") as TextBox;
                        TextBox TxtBill = Gr.FindControl("txtBill") as TextBox;
                        TextBox txtRmrks = Gr.FindControl("txtRemarks") as TextBox;
                        dr = dt.NewRow();
                        dr["PKGID"] = "";
                        dr["PKGITEMID"] = "";
                        dr["AMOUNT"] = "";
                        dr["QTY"] = "";
                        dr["BILL"] = "";
                        dr["Remarks"] = "";
                        dr["TOTALPACKAGERATE"] = "";
                        dr["PACKAGE_AFFILIATE_ID"] = "";
                       // if (GvPkgItems.Rows.Count != dt.Rows.Count)
                       // {
                            dt.Rows.Add(dr);
                       // }
                        long qty = 0;
                        long Bill = 0;
                        if (txtQty.Text != "")
                        {
                            qty = Convert.ToInt64(txtQty.Text);
                        }

                        if (TxtBill.Text != "")
                        {
                            Bill = Convert.ToInt64(TxtBill.Text);
                        }

                        dt.Rows[index][0] = hdnPkgId.Value;
                        dt.Rows[index][1] = hdnPkgItemId.Value;
                        dt.Rows[index][2] = Gr.Cells[3].Text;
                        dt.Rows[index][3] = qty;
                        dt.Rows[index][4] = Bill;
                        dt.Rows[index][5] = txtRmrks.Text;
                        dt.Rows[index][6] = Gv.Cells[2].Text;
                        dt.Rows[index][7] = GvPkgItems.DataKeys[Gr.RowIndex].Value;
                        index++;
                    }
                    ViewState["pkgDt"] = dt;

                    if (ViewState["pkgDt"] != null)
                    {
                        // dtitems = (DataTable)ViewState["pkgDt"];
                        dtitems.Merge(dt);
                    }
                }
            }

            //This is just to pass blank values to stored procedure.
            if (gvPackages.Rows.Count == 0)
            {
                dtitems.Merge(dt);
            }
        }
        finally
        {
            
        }
        return dtitems;
    }

    private int CheckIndentation()
    {
        string refno = Request.QueryString["REFNO"].ToString();
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        int cnt = 0;
        try
        {
            cnt = objHealthCampScheduleHistoryBAL.CheckIndentation(refno); 
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
         
        }
        return cnt;
    }

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    private DataTable saveHistPackages()
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
        string packageid = "";
        try
        {
            if (gvPackages.Rows.Count > 0)
            {
                foreach (GridViewRow Gr in gvPackages.Rows)
                {
                    packageid += "'" + Gr.Cells[0].Text.ToString() + " ' " + ",";

                }

                dt = new DataTable();
                dt = objHCScheduleNewBAL.GetPackagesID(packageid.Trim(','));

            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHCScheduleNewBAL = null;
        }
        return dt;
    }

    private void SaveImages(string refid, int hid)
    {
        string SaveLocationDir = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        DirectoryInfo Dir = new DirectoryInfo(SaveLocationDir);
        string img1 = "";
        string img2 = "";
        string Remarks1 = "";
        string Remarks2 = "";

        string SaveLocation = "";

        if (GV_Accreditation.Rows.Count > 0)
        {
            foreach (GridViewRow gr in GV_Accreditation.Rows)
            {
                if (gr.RowIndex == 0)
                {
                    FileInfo[] Finfo = Dir.GetFiles(gr.Cells[0].Text);
                    if (Finfo.Length > 0)
                    {
                        File.Move(SaveLocationDir + Finfo[0].Name, SaveLocationDir + refid + "-" + hid + "-" + gr.Cells[0].Text);
                    }
                    img1 = refid + "-" + hid + "-" + gr.Cells[0].Text;
                    Remarks1 = gr.Cells[1].Text;
                }
                else if (gr.RowIndex == 1)
                {
                    FileInfo[] Finfo = Dir.GetFiles(gr.Cells[0].Text);
                    if (Finfo.Length > 0)
                    {
                        File.Move(SaveLocationDir + Finfo[0].Name, SaveLocationDir + refid + "-" + hid + "-" + gr.Cells[0].Text);
                    }
                     img2 = refid + "-" + hid + "-" + gr.Cells[0].Text;
                    Remarks2 = gr.Cells[1].Text;
                }
            }
        }
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        objHCScheduleNewBAL.InsertImages(img1, Remarks1, img2, Remarks2, refid, hid);
    }

     #endregion
  
}
