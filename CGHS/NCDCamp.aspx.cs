using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;

public partial class CGHS_NCDCamp : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    ScheduleReminderTimeGapBAL objScheduleReminderTimeGapBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;    
    ZoneBAL objZoneBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    NCDScheduleBO objHCScheduleBO = null;  
    HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = null;
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    //EmpanelMentMasterBAL objEmpanelMentMasterBAL = null;
    //HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = null;
    HealthCampsBAL objHealthCampsBAL =null;
    UnZipFile objUnZipFile = new UnZipFile();
    string img1 = "";
    string img2 = "";
    string Remarks1 = "";
    string Remarks2 = "";
    string refid = "";
    int HID = 0;
    private int[] monthDay = new int[12] { 31, -1, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    private DateTime fromDate;
    private DateTime toDate;
    private int year;
    private int month;
    private int day;
    int increment = 0;
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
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
                ViewState["Dur"] = hdnDays.Value;
                lblMessage.Text = "";                
                TxtHospital.Attributes.Add("onfocus", "javascript:SetContextKey1('onload');");
                TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");               
                TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

               
                txtCA_CX_SCREENED.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                txtCA_CX_POSITIVE.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                txtCA_BR_SCREENED.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                txtCA_BR_POSITIVE.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                hospcodetxt.Value = Convert.ToString(Session["entitycode"]);
                hdnMandatory.Value = "0";                
                if (!IsPostBack)
                {
                    FillZone();                     
                    FillSchemeDetails();
                }
                lblDuration.Text = ViewState["Dur"].ToString();
            }           
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        objHCScheduleBO = new NCDScheduleBO();
        HelperDateUI objHelperDateUI = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string refid = "";
        string msg = "";
        string type = "";
        int historyId = 0;
        try
        {
            if (FinalValidation())
            {
                objHelperDateUI = new HelperDateUI();
                objHCScheduleBO.REFNO = "";
                objHCScheduleBO.HID = 0;

                objHCScheduleBO.SUBMIT_STATUS = "SUBMITED";
                objHCScheduleBO.SUBMIT_BY = userid;
                objHCScheduleBO.PAYER_REMARKS = txtRemarks.Text.Trim();

                objHCScheduleBO.CURRENT_STATUS = "APPROVED";

                objHCScheduleBO.APPROVE_STATUS = "APPROVED";
                objHCScheduleBO.APPROVE_BY = userid;

                objHCScheduleBO.PAYER_CODE = entitycode;
                objHCScheduleBO.PAYER_SCHEME_CODE = hidPolicy.Value;
                objHCScheduleBO.HOSPITAL_ZONE = ddlHospitalZone.SelectedValue.ToString().Trim();
                objHCScheduleBO.HOSPITAL_CODE = HidHospcode.Value;
                
                objHCScheduleBO.HC_DISTRICT = TxtDistrict.Text.Trim();
                objHCScheduleBO.HC_TALUK = TxtCityTB.Text.Trim();
                objHCScheduleBO.HC_VILLAGE = TxtVillage.Text.Trim();
                objHCScheduleBO.HC_ADDRESS = txtHCAddress.Text.Trim();

                objHCScheduleBO.HEALTH_CAMP_TYPE = txtHCType.Text;
                objHCScheduleBO.HC_DATE_FROM = objHelperDateUI.IndiaToUS(txtFromDate.Value);
                objHCScheduleBO.HC_DATE_TO = objHelperDateUI.IndiaToUS(txtToDate.Value);
                

                objHCScheduleBO.CA_CX_SCREENED = Convert.ToInt32(txtCA_CX_SCREENED.Text);
                objHCScheduleBO.CA_BR_SCREENED = Convert.ToInt32(txtCA_BR_SCREENED.Text);
                objHCScheduleBO.CA_CX_POSITIVE = Convert.ToInt32(txtCA_CX_POSITIVE.Text);
                objHCScheduleBO.CA_BR_POSITIVE = Convert.ToInt32(txtCA_BR_POSITIVE.Text);

                    objHCScheduleNewBAL = new HCScheduleNewBAL();
                    if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                    {
                        refid = Convert.ToString(Request.QueryString["RefNo"]).Trim();                        
                        HID = Convert.ToInt32(Request.QueryString["HID"].ToString());
                        objHCScheduleBO.REFNO = refid;
                        objHCScheduleBO.HID = HID;
                        objHCScheduleBO.APPROVE_BY = userid;
                        objHCScheduleBO.APPROVE_STATUS = "APPROVED";
                        objHCScheduleBO.CURRENT_STATUS = "APPROVED";
                        
                        refid = objHCScheduleNewBAL.InsertNCDCamp(objHCScheduleBO);                        
                                                
                        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                        historyId = objHealthCampScheduleHistoryBAL.getNCDCampMaxHid(refid);                                                
                    }
                    else
                    {
                        refid = objHCScheduleNewBAL.InsertNCDCamp(objHCScheduleBO);
                        historyId = 1;
                    }

                    if (!String.IsNullOrEmpty(refid))
                    {
                        FileUpload[] FileUploadDoc = new FileUpload[1] { filScheduleUploadPlan };
                        string[] ArrFileNames = UploadDocuement(FileUploadDoc, refid, historyId);
                        if (Convert.ToString(ArrFileNames[0]) != null)
                        {
                            objHCScheduleNewBAL.UploadNCDCampFile(refid, historyId, ArrFileNames[0], txtScheduleUploadPlanRemarks.Text);
                        }    
                        
                        //TODO : insert file details here

                        msg = "HealthCamp Schedule Request on " + txtFromDate.Value + " to " + txtToDate.Value + " for the RefNo " + refid + " has been submitted to " + TxtHospital.Text;
                    }
                    else
                    {
                        msg = "Request for HealthCamp has not been submitted. please check the data.";
                    }                    
                    Session["msg"] = msg;

                    Response.Redirect("NCDCampInbox.aspx", false);
            }
        }
        catch (HttpException ex)
        {
            msg = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            msg = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            objHCScheduleNewBAL = null;
        }
    }

    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno, int hid)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[2];
        string strFilename = string.Empty;
        
        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {                
                string SaveLocation = ConfigurationManager.AppSettings["HCLocation"] + "\\";
                strFilename = "NCDCamp_" + DateTime.Now.ToString("dd-MM-yyyy hh-mm-ss tt");
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);

                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
             
                strFilename = reffno + "_" + hid.ToString() + "_" + strFilename + ext;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }


    protected void TxtHospital_TextChanged(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);    
        try
        {            
            if (HidHospcode.Value.Length > 3)
            {
                hdnFieldDoc.Value = HidHospcode.Value;
                string cachkey = "HCCampDoc_" + entitycode;
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
            }          
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }      
    }
     
    #endregion

    #region PRIVATE FIELDS
    private void FillZone()
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            ddlHospitalZone.Items.Insert(i, "Select Zone");
            ddlHospitalZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlHospitalZone.Items.Insert(i + 1, Zonename[i]);
                        ddlHospitalZone.Items[i + 1].Value = Zonename[i];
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
                ddlHospitalZone.DataSource = zonedt;
                ddlHospitalZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                ddlHospitalZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                ddlHospitalZone.DataBind();
                ddlHospitalZone.Items.Insert(0, "Select Zone");
                ddlHospitalZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    } 
        
    public bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        DateTime dt;
        long num;
        CultureInfo culture = new CultureInfo("ru-RU");

         
        if (txtCA_CX_SCREENED.Text.Trim().Length == 0) txtCA_CX_SCREENED.Text = "0";
        if (txtCA_CX_POSITIVE.Text.Trim().Length == 0) txtCA_CX_POSITIVE.Text = "0";
        if (txtCA_BR_SCREENED.Text.Trim().Length == 0) txtCA_BR_SCREENED.Text = "0";
        if (txtCA_BR_POSITIVE.Text.Trim().Length == 0) txtCA_BR_POSITIVE.Text = "0";

        if (hidPolicy.Value == "0")
        {
            lblMessage.Text = "Please Select NCD Camp Scheme.";
            return false;
        }
        if (ddlHospitalZone.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Hospital Zone.";
            return false;
        }
        if (HidHospcode.Value.Length <3 )
        {
            lblMessage.Text = "Please Select Hospital.";
            return false;
        }
        if (TxtDistrict.Text.Length < 3)
        {
            lblMessage.Text = "Please Select District.";
            return false;
        }
        if (TxtDistrict.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtDistrict.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in District.";
                return false;
            }
        }
        if (TxtCityTB.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtCityTB.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Taluk.";
                return false;
            }
        }
        if (TxtVillage.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtVillage.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Village.";
                return false;
            }
        }
        if (txtHCAddress.Text.Length < 3)
        {
            lblMessage.Text = "Please Enter NCD Camp Address.";
            return false;
        }
        if (txtHCAddress.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtHCAddress.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Health Camp Address.";
                return false;
            }
        }

        if (txtFromDate.Value.Length < 3)
        {
            lblMessage.Text = "Please Enter From Date.";
            return false;
        }
        if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            lblMessage.Text = "Please Enter Valid From Date[ Format: DD/MM/YYYY ].";
            return false;
        }
        if (txtToDate.Value.Length < 3)
        {
            lblMessage.Text = "Please Enter To Date.";
            return false;
        }
        if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        {
            lblMessage.Text = "Please Enter Valid To Date[ Format: DD/MM/YYYY ].";
            return false;
        }

        if (txtCA_CX_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtCA_CX_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Disease Cx (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtCA_BR_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtCA_BR_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Disease Br (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtCA_CX_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtCA_CX_POSITIVE.Text.Trim()))
            {
                lblMessage.Text = "Disease Cx (POSITIVE) should be numeric.";
                return false;
            }
        }
        if (txtCA_BR_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtCA_BR_POSITIVE.Text.Trim()))
            {
                lblMessage.Text = "Disease Br (POSITIVE) should be numeric.";
                return false;
            }
        }

        if (Convert.ToInt32(txtCA_CX_POSITIVE.Text) > Convert.ToInt32(txtCA_CX_SCREENED.Text))
        {
            lblMessage.Text = "CA-CX Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        if (Convert.ToInt32(txtCA_BR_POSITIVE.Text) > Convert.ToInt32(txtCA_BR_SCREENED.Text))
        {
            lblMessage.Text = "CA-BR Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        //else if (filScheduleUploadPlan.PostedFile != null)
        //{
        //    string chkname = System.IO.Path.GetFileName(filScheduleUploadPlan.PostedFile.FileName);
        //    if (chkname != "")
        //    {
        //        if ((filScheduleUploadPlan.PostedFile.ContentLength > 0) && (filScheduleUploadPlan.PostedFile.ContentLength < UploadFileMaxSize))
        //        {
        //            string fileExt = System.IO.Path.GetExtension(filScheduleUploadPlan.PostedFile.FileName);
        //            if (!(fileExt.ToLower() == ".xls" || fileExt.ToLower() == ".xlsx"))
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only xls File Format is Allowed');", true);
        //                return false;
        //            }
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB');", true);
        //            return false;
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Kindly upload file and proceed');", true);
        //        return false;
        //    }
        //}

        if (txtRemarks.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtRemarks.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Payer Remarks.";
                return false;
            }
        }

        if (txtScheduleUploadPlanRemarks.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtScheduleUploadPlanRemarks.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Upload Remarks.";
                return false;
            }
        }

        return true;
    }

    private void FillSchemeDetails()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = new DataTable();
            //DdlPolicy.Items.Clear();
            string cachekey = "HCPayerHealthScheme_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentBAL.GetPayerHealthScheme(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                txtPolicy.Text = dt.Rows[0]["HEALTHSCHEME"].ToString();
                hidPolicy.Value = dt.Rows[0]["SCHEMEID"].ToString();

                //DdlPolicy.DataSource = dt;
                //DdlPolicy.DataValueField = dt.Columns["SCHEMEID"].ToString();
                //DdlPolicy.DataTextField = dt.Columns["HEALTHSCHEME"].ToString();
                //DdlPolicy.DataBind();
            }
            //DdlPolicy.Items.Insert(0, new ListItem("Select HealthCamp Scheme", "0"));
        }
        finally
        {          
            if (dt != null)
            {
                dt.Dispose();
            }

        }
    }

    #endregion  
}
