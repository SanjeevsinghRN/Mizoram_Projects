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

public partial class LabSync_NCDCampScheduleHistory : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    HCScheduleBO objHCScheduleBO = null;
    HelperBAL objHelperBAL = null;    
    HealthCampsBAL objHealthCampsBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int maxHID = 0;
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
                        ViewState["refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string refno = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;                      
                        int Hid = Request.QueryString["HID"] != null ? Convert.ToInt32(QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString())) :0;
                        ViewState["hid"] = Convert.ToInt32(Hid.ToString());

                        lblHId.Text = Hid.ToString();
                        maxHID = objHealthCampScheduleHistoryBAL.getNCDCampMaxHid(refno);
                        if (Session["msg"].ToString().Length > 3)
                        {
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
                        //FillHistoryUploadFiles(refno, Hid);
                    }

                    //LOCK
                    string userID = Convert.ToString(Session["userid"]);

                    if (!userrole.Contains("Viewer"))
                    {
                        string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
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
            ddlStatus.Visible =false;            
            btnUnlock.Visible = false;            
            txtProviderRemarks.Visible = false;
            Label1.Visible = false;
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

    protected void btnUnlock_Click(object sender, EventArgs e)
    {
        string refid = ViewState["refno"] != null ? ViewState["refno"].ToString() : string.Empty;
        string HID = ViewState["hid"] != null ? ViewState["hid"].ToString() : string.Empty;   
        string userrole = Convert.ToString(Session["userRole"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            
            double lockval = 15;           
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

    protected void GV_Accreditation_RowCommand(object sender, GridViewCommandEventArgs e)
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

   
    #endregion

    #region PRIVATE FIELDS

    private void HistoryDetails(string refno,int Hid)
    {
        maxHID = objHealthCampScheduleHistoryBAL.getNCDCampMaxHid(refno);  
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        string entitytype = Session["entitytype"].ToString();
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.GetNCDScheduleHistory(refno, Hid);
            if (dt.Rows.Count > 0)
            {                
                HyperLinkRefNo.Text = refno;
                lblHospital.Text = dt.Rows[0]["HOSPNAME"].ToString();
                lblDistrict.Text = dt.Rows[0]["HC_DISTRICT"].ToString();
                lblTaluk.Text = dt.Rows[0]["HC_TALUK"].ToString();
                lblVillage.Text = dt.Rows[0]["HC_VILLAGE"].ToString();
                lblCampAddress.Text = dt.Rows[0]["HC_ADDRESS"].ToString();
                lblHealthCampType.Text = dt.Rows[0]["HEALTH_CAMP_TYPE"].ToString();
                lblDateFrom.Text = dt.Rows[0]["HC_FROM_DATE"].ToString();
                lblDateTo.Text = dt.Rows[0]["HC_TO_DATE"].ToString();                                
                lblDuration.Text = dt.Rows[0]["DURATION"].ToString() + " days";
                lblPayerRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();
                HdnHospcode.Value = dt.Rows[0]["HOSPITAL_CODE"].ToString();                
                hdnpayercode.Value = dt.Rows[0]["PAYER_CODE"].ToString();
                hdnschemeid.Value = dt.Rows[0]["PAYER_SCHEME_CODE"].ToString();
                HdnZone.Value = dt.Rows[0]["HOSPITAL_ZONE"].ToString();
                lblZone.Text = dt.Rows[0]["HOSPITAL_ZONE"].ToString();
                lblScheme.Text = dt.Rows[0]["POLICYNAME"].ToString();
                txtProviderRemarks.Text = dt.Rows[0]["PROVIDER_REMARKS"].ToString();
                lblProviderRemarks.Text = dt.Rows[0]["PROVIDER_REMARKS"].ToString();               
                txtPayerRemarks.Visible = false;
                lblPayerRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();                                
                lblStatus.Visible = true;
                lblStatus.Text=dt.Rows[0]["CURRENT_STATUS"].ToString();

                lblCA_CX_SCREENED.Text = dt.Rows[0]["CA_CX_SCREENED"].ToString();
                lblCA_BR_SCREENED.Text = dt.Rows[0]["CA_BR_SCREENED"].ToString();
                lblCA_CX_POSITIVE.Text = dt.Rows[0]["CA_CX_POSITIVE"].ToString();
                lblCA_BR_POSITIVE.Text = dt.Rows[0]["CA_BR_POSITIVE"].ToString();

                FillHistoryUploadFiles(dt);
            }
            HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("NCDCampScheduleHistory.aspx?refno=" + refno + "&HID=" + maxHID);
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
            dt = objHealthCampScheduleHistoryBAL.LoadNCDHistoryGv(refno);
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

    private void FillHistoryUploadFiles(DataTable dt)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL(); 
        DataTable gridDt = new DataTable();
        DataRow dr = null; 
        gridDt.Columns.Add("UPLOADEDFILES");
        gridDt.Columns.Add("REMARKS");
        try
        {            
            if (dt.Rows.Count > 0)
            {               
                    if (dt.Rows[0]["UPLOAD_PLAN_DOC"].ToString() != "")
                    {
                        dr = gridDt.NewRow();
                        dr["UPLOADEDFILES"] = dt.Rows[0]["UPLOAD_PLAN_DOC"].ToString();
                        dr["REMARKS"] = dt.Rows[0]["UPLOAD_PLAN_DOC_REMARKS"].ToString();
                        gridDt.Rows.Add(dr);
                    }
                
                GV_Accreditation.DataSource = gridDt;
                GV_Accreditation.DataBind();
                if (gridDt.Rows.Count == 0)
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
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

   #endregion
  
}
