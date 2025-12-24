using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;

public partial class CGHS_HealthCampScheduleNew : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    ScheduleReminderTimeGapBAL objScheduleReminderTimeGapBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;    
    ZoneBAL objZoneBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    HCScheduleBO objHCScheduleBO = null;  
    HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = null;
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    EmpanelMentMasterBAL objEmpanelMentMasterBAL = null;
    HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = null;
    HealthCampsBAL objHealthCampsBAL =null;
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
                txtHCPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                txtHCPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                txtHCPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtHospital.Attributes.Add("onfocus", "javascript:SetContextKey1('onload');");
                TxtHospital.Attributes.Add("onkeyup", "javascript:ValidatePackageAval1();");
                TxtHospital.Attributes.Add("onBlur", "javascript:ValidatePackagename1();");
                TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
               
                TxtDocName.Attributes.Add("onfocus", "javascript:SetContextKey2('onload');");
                TxtDocName.Attributes.Add("onkeyup", "javascript:ValidatePackageAval2();");
                TxtDocName.Attributes.Add("onBlur", "javascript:ValidatePackagename2();");
              
                TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                txtContactNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtContactNo.Attributes.Add("OnPaste", "javascript:return false;");
                hospcodetxt.Value = Convert.ToString(Session["entitycode"]);
                hdnMandatory.Value = "0";
                if (!IsPostBack)
                {
                    FillZone(); 
                    GetHCType();
                  //  GetHCDoc();             
                    LoadStatus();
                    FillScheduleTimeGap();
                    FillSchemeDetails();
                    if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                    {
                        refid = Convert.ToString(Request.QueryString["RefNo"]);
                        HID = Convert.ToInt32(Request.QueryString["HID"].ToString());                      
                        HistoryDetails(refid, HID);
                        LoadPackagesGv(refid, HID);
                        FillHistoryUploadFiles(refid, HID);
                    }
                    else
                    {
                        ddlStatus.Items.Insert(1, "APPROVED");
                        ddlStatus.Items[0].Value = "1";
                        ddlStatus.SelectedIndex = 1;
                        ddlStatus.Enabled = false;
                    }
                  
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

    //protected void btnAdd_Click(object sender, EventArgs e)
    //{
    //    try
    //    {           
    //        if (txtHCPackage.Text.Length >3)
    //        {
    //            bool isValid = CheckPackage(txtHCPackage.Text);
    //            if (isValid)
    //            {
    //                lblPackage.Text = "Package " + txtHCPackage.Text + " has been already added.";
    //            }
    //            else
    //            {
    //                LoadSaveHCPackages("");
    //            }
    //        }
    //         lblDuration.Text = ViewState["Dur"].ToString();
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
    //    }
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        
        objHCScheduleBO = new HCScheduleBO();
        DataTable specdt=null;
        DataTable pkgdt=null;
        HelperDateUI objHelperDateUI = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string refid = "";
        string msg = "";
        string type = "";
        try
        {
            if (FinalValidation())
            {
                objHCScheduleBO.REFNO = "";
                objHCScheduleBO.HID = 0;
                objHelperDateUI = new HelperDateUI();
                objHCScheduleBO.HOSPITAL_ZONE = ddlHospitalZone.SelectedValue.ToString().Trim(); ;
                objHCScheduleBO.Scheme = DdlPolicy.SelectedItem.Value.ToString();
                objHCScheduleBO.HOSPITAL_CODE = HidHospcode.Value;
                objHCScheduleBO.HC_DISTRICT = TxtDistrict.Text.Trim();
                objHCScheduleBO.HC_TALUK = TxtCityTB.Text.Trim(); ;
                objHCScheduleBO.HC_VILLAGE = TxtVillage.Text.Trim(); ;
                objHCScheduleBO.HC_ADDRESS = txtHCAddress.Text.Trim();
                objHCScheduleBO.HEALTH_CAMP_TYPE = ddlHealthCampType.SelectedItem.Text.Trim(); ;
                objHCScheduleBO.CAMP_DR_NAME = HidDocCode.Value;
                objHCScheduleBO.CONTACT_NO = txtContactNo.Text.Trim();
                objHCScheduleBO.HC_DATE_FROM = objHelperDateUI.IndiaToUS(txtFromDate.Value);
                objHCScheduleBO.HC_DATE_TO = objHelperDateUI.IndiaToUS(txtToDate.Value);


                objHCScheduleBO.DM_MALE_SCREENED = Convert.ToInt32(txtDM_MALE_SCREENED.Text);
                objHCScheduleBO.DM_FEMALE_SCREENED = Convert.ToInt32(txtDM_FEMALE_SCREENED.Text);
                objHCScheduleBO.DM_MALE_POSITIVE = Convert.ToInt32(txtDM_MALE_POSITIVE.Text);
                objHCScheduleBO.DM_FEMALE_POSITIVE = Convert.ToInt32(txtDM_FEMALE_POSITIVE.Text);

                objHCScheduleBO.HT_MALE_SCREENED = Convert.ToInt32(txtHT_MALE_SCREENED.Text);
                objHCScheduleBO.HT_FEMALE_SCREENED = Convert.ToInt32(txtHT_FEMALE_SCREENED.Text);
                objHCScheduleBO.HT_MALE_POSITIVE = Convert.ToInt32(txtHT_MALE_POSITIVE.Text);
                objHCScheduleBO.HT_FEMALE_POSITIVE = Convert.ToInt32(txtHT_FEMALE_POSITIVE.Text);
              
                int hr = Convert.ToInt16(ddlhour.SelectedItem.Text);
                int mnt = Convert.ToInt16(ddlmin.SelectedItem.Text);
                string meridian = ddlampm.SelectedItem.Text;
                DateTime fromtime = objHelperDateUI.TimeToUS(hr, mnt, meridian);
                objHCScheduleBO.HC_TIME = Convert.ToDateTime(fromtime);
               
                int hr1 = Convert.ToInt16(ddlhour1.SelectedItem.Text);
                int mnt1 = Convert.ToInt16(ddlmin1.SelectedItem.Text);
                string meridian1 = ddlampm1.SelectedItem.Text;
                DateTime totime = objHelperDateUI.TimeToUS(hr1, mnt1, meridian1);
                objHCScheduleBO.HC_ENDTIME = Convert.ToDateTime(totime); 

                objHCScheduleBO.SUBMIT_STATUS = ddlStatus.SelectedItem.Text;
                objHCScheduleBO.PAYER_CODE = entitycode;
                objHCScheduleBO.PAYER_REMARKS = txtRemarks.Text.Trim();

                specdt = new DataTable();
                specdt = saveSpeacilities();
                bool flag = false;
                if (specdt.Rows.Count > 0)
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    lblMessage.Text = "Select Atleast One specialities";
                }
                if (flag!=false)
                {
                    pkgdt = new DataTable();
                    if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                    {
                        pkgdt = SavePackageItems();
                    }
                    else
                    {
                        pkgdt = savePackages();
                    }
                    string pkg = "";
                    objHCScheduleBO.VALIDATOR_REMARKS = pkg;
                    objHCScheduleBO.UPLOAD_PLAN_DOC1 = "";
                    objHCScheduleBO.UPLOAD_PLAN_DOC1_REMARKS ="";
                    objHCScheduleBO.UPLOAD_PLAN_DOC2 = "";
                    objHCScheduleBO.UPLOAD_PLAN_DOC2_REMARKS = "";
                    type = ddlStatus.SelectedItem.Text;
                    objHCScheduleNewBAL = new HCScheduleNewBAL();
                    if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                    {
                        refid = Convert.ToString(Request.QueryString["RefNo"]);
                        refid = refid.Trim();
                        HID = Convert.ToInt32(Request.QueryString["HID"].ToString());
                        objHCScheduleBO.REFNO = refid;
                        objHCScheduleBO.HID = HID;
                        if (Convert.ToString(Request.QueryString["ST"]) == "RS")
                        {
                            objHCScheduleNewBAL.InsertScheduleResubmitDetails(objHCScheduleBO, specdt, pkgdt, userid);
                        }
                        else
                        {
                            refid = objHCScheduleNewBAL.InsertScheduleNewDetails(objHCScheduleBO, specdt, pkgdt, userid, type);
                        }

                        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
                        int Historyid= objHealthCampScheduleHistoryBAL.getMaxHid(refid);
                       // SaveImages(refid, HID);
                        
                        FileUpload[] FileCtrl = new FileUpload[2] { filScheduleUploadPlan1, filScheduleUploadPlan2 };
                        for (int i = 0; i < 2; i++)
                        {
                            if (FileCtrl[i].HasFile)
                            {
                                HCRequestFile(refid, Historyid);
                               
                            }
                            else
                            {
                                if (GV_Accreditation.Rows.Count > 0)
                                {
                                    foreach (GridViewRow gr in GV_Accreditation.Rows)
                                    {
                                        if (gr.RowIndex == 0)
                                        {
                                            img1 = gr.Cells[0].Text;
                                            if (txtScheduleUploadPlan1Remarks.Text.Length > 3)
                                            {
                                                Remarks1 = txtScheduleUploadPlan1Remarks.Text;
                                            }
                                            else
                                            {
                                                Remarks1 = gr.Cells[1].Text;
                                            }
                                        }

                                        if (gr.RowIndex == 1)
                                        {
                                            img2 = gr.Cells[0].Text;
                                            if (txtScheduleUploadPlan1Remarks.Text.Length > 3)
                                            {
                                                Remarks2 = txtScheduleUploadPlan2Remarks.Text;
                                            }
                                            else
                                            {
                                                Remarks2 = gr.Cells[1].Text;
                                            }
                                        }
                                    }
                                }
                                objHCScheduleNewBAL = new HCScheduleNewBAL();
                                objHCScheduleNewBAL.InsertImages(img1, Remarks1, img2, Remarks2, refid, Historyid);
                            }
                        }
                    }
                    else
                    {
                        refid = objHCScheduleNewBAL.InsertScheduleNewDetails(objHCScheduleBO, specdt, pkgdt, userid,type);
                       // SaveImages(refid, 1);
                        HCRequestFile(refid, 1);
                    }
                    if (refid.Length > 1)
                    {
                        msg = "HealthCamp Schedule Request on " + txtFromDate.Value + " to " + txtToDate.Value + " for the RefNo " + refid + " has been submitted to " + TxtHospital.Text;
                    }
                    else
                    {
                        msg = "Request for HealthCamp has not been submitted. please check the data.";
                    }
                    string cachekey = "HCSCHEDULE_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    Session["msg"] = msg;                   
                }
                Response.Redirect("HealthCamps.aspx", false);
            }
        }
        catch (HttpException ex)
        {
            msg= "There seems to be an HttpException. Please inform the IT Team.";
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
    
    protected void TxtHospital_TextChanged(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);    
        try
        {
            TxtDocName.Text = string.Empty;
            txtContactNo.Text = string.Empty;
            TxtDocName.Enabled = true;
            txtContactNo.Enabled = true;
            if (HidHospcode.Value.Length > 3)
            {
                hdnFieldDoc.Value = HidHospcode.Value;
                GvPackage.DataSource = null;
                GvPackage.DataBind();
                txtHCPackage.Text = string.Empty;
                LoadSpeaciality("");
                LoadSPecBasedPackages();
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

    protected void TxtDocName_TextChanged(object sender, EventArgs e)
    {
        txtContactNo.Enabled = false;
    }

    protected void gvSpecialities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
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
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void GvPackage_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
        try
        {
            if (e.CommandName == "Delete")
            {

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
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objHCScheduleNewBAL = null;
        }
    }

    protected void GvPackage_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["PackageDt"];
        string refno=Convert.ToString(Request.QueryString["RefNo"]);
        int hid=Convert.ToInt32(Request.QueryString["HID"].ToString());
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        string pkgid=dt.Rows[e.RowIndex][2].ToString();
        try
        {
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                {
                    objHCScheduleNewBAL.DeletePackage(refno, hid, pkgid);
                }
                dt.Rows.RemoveAt(e.RowIndex);
                GvPackage.DataSource = dt;
                GvPackage.DataBind();
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpAException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void GvPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       HealthCampScheduleHistoryBAL objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {             
                LinkButton lnk = e.Row.FindControl("LinkButton1") as LinkButton;
                dt = new DataTable();
                GridView GVSpl = e.Row.FindControl("GvPkgItems") as GridView;
                if (Convert.ToString(Request.QueryString["RefNo"]) != null)
                {
                    refid = Convert.ToString(Request.QueryString["RefNo"]);
                    HID = Convert.ToInt32(Request.QueryString["HID"].ToString());
                    dt = objHealthCampScheduleHistoryBAL.LoadPackagesGv(refid, HID, lnk.CommandArgument);                   
                    GVSpl.DataSource = dt;
                    GVSpl.DataBind();                   
                   
                    foreach (GridViewRow gr in GVSpl.Rows)
                    {
                        HiddenField hdnAffilid = gr.FindControl("hdnpkgAffilid") as HiddenField;                        
                        TextBox txtQty = gr.FindControl("txtQty") as TextBox;
                        TextBox txtBill = gr.FindControl("txtBill") as TextBox;
                        TextBox txtRmrks = gr.FindControl("txtRemarks") as TextBox;
                        txtQty.Visible = true;
                        txtBill.Visible = true;
                        txtRmrks.Visible = true;
                        txtQty.Text = dt.Rows[gr.RowIndex]["QUANTITY"].ToString();
                        txtBill.Text = dt.Rows[gr.RowIndex]["BILL_AMOUNT"].ToString();
                        txtRmrks.Text = dt.Rows[gr.RowIndex]["REMARKS"].ToString();
                        hdnAffilid.Value = dt.Rows[gr.RowIndex]["PACKAGE_AFFILIATE_ID"].ToString();
                        
                    }
                    GVSpl.Columns[0].Visible = false;
                    GVSpl.Columns[1].Visible = false;
                    GVSpl.Columns[7].Visible = false;
                }
                else
                {
                    dt = objHCScheduleNewBAL.SaveHCPackages(lnk.CommandArgument);
                    GVSpl.DataSource = dt;
                    GVSpl.DataBind();
                    GVSpl.Columns[0].Visible = false;
                    GVSpl.Columns[1].Visible = false;
                    GVSpl.Columns[7].Visible = false;
                }            
               
               lnk.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Package ?')");
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There Seems to be an Exception. Please Inform the IT Team. " + ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objHCScheduleNewBAL = null;
        }
    }

    //protected void btnManualIndentation_Click(object sender, EventArgs e)
    //{
    //    string refid = "";
    //    int Hid = 0;
    //    try
    //    {
    //        if (Request.QueryString["RefNo"].ToString() != null)
    //        {
    //            refid = Request.QueryString["RefNo"].ToString().Trim();
    //        }
    //        if (Request.QueryString["HID"] != null)
    //        {
    //            Hid = Convert.ToInt32(Request.QueryString["HID"].ToString().Trim());
    //        }           
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('HealthCampIndent.aspx?REFNO=" + refid + "&HID=" + Hid + "');", true);
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        lblMessage.Text = "There seems to be an Exception." + ex.Message;
    //    }
    //}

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

    private void GetHCType()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        DataTable zonedt = null;
        try
        {
            string cachekey = "HCCampType_" + entitycode;
            if (Cache["cachekey"] == null)
            {
                objHospitalEmpanelmentMasterBAL.GetHCType(entitycode);
            }
            zonedt = (DataTable)Cache[cachekey];
            ddlHealthCampType.DataSource = zonedt;
            ddlHealthCampType.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlHealthCampType.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlHealthCampType.DataBind();

            ddlHealthCampType.Items.Insert(0, "Select HealthCamp Type/Purpose");
            ddlHealthCampType.Items[0].Value = "0";
        }
        finally
        {
            objHospitalEmpanelmentMasterBAL = null;
        }
    }

    private void LoadSpeaciality(string HospitalName)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        objEmpanelMentMasterBAL = new EmpanelMentMasterBAL();
        string HospName = HidHospcode.Value;
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable Dtbl = null;
        
        try
        {
            Dtbl = new DataTable();
          
            if (Convert.ToString(Request.QueryString["RefNo"]) != null)
            {
                int HID = Convert.ToInt16(Request.QueryString["HID"].ToString());
                string refno = Convert.ToString(Request.QueryString["RefNo"]);
                Dtbl = objHealthCampScheduleHistoryBAL.GetHistSpeaciality(HospitalName, entitycode, refno, HID);
            }
            else
            {
                if (HidHospcode.Value.Length>3)
                {
                    Dtbl = objEmpanelMentMasterBAL.GetHospSpeaciality(HospName, entitycode);
                   
                    /* ------ Added For TN------*/
                    if (Dtbl.Rows.Count < 1)
                    {
                        PackageBAL objPackageBAL = new PackageBAL();
                        Dtbl = objPackageBAL.FillPackageCategory(entitycode);
                        Dtbl.Columns["CategoryId"].ColumnName = "SPECIALITY_ID";
                        Dtbl.Columns["CategoryName"].ColumnName = "SPECIALITYNAME";
                    }
                }               
            }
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
                        if (s==4)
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
                hdnSpeciality.Value = "1";               
            }
            else
            {
                hdnSpeciality.Value = "0";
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

            if (gvSpecialities.Rows.Count > 0)
            {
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
                            if (chk1.ToolTip == "")
                            {
                                chk1.Checked = false;
                            }
                            if (chk2.ToolTip == "")
                            {
                                chk2.Checked = false;
                            }
                            if (chk3.ToolTip == "")
                            {
                                chk3.Checked = false;
                            }
                            if (chk4.ToolTip == "")
                            {
                                chk4.Checked = false;
                            }
                            h++;
                        }
                        d++;
                    }
                }
            }
            else
            {
                txtHCPackage.Enabled = true;
               // btnAdd.Visible = true;       
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team.";
        }
        finally
        {
            if (Dtbl != null)
            {
                Dtbl.Dispose();
            }
            objEmpanelMentMasterBAL = null;
        }
    }
    
    private void LoadSaveHCPackages(string pkg)
    {
        HealthCampPackageNewBAL objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
        string PKGcode = hdnpkg.Value.Trim();
        DataTable columnDt = null;
        DataTable pkgdt = null;  
        try
        {
            pkgdt = new DataTable();
            columnDt = new DataTable();
            if (Convert.ToString(Request.QueryString["RefNo"]) != null)
            {
                columnDt = objHealthCampPackageNewBAL.GetPackagName(PKGcode);  
            }
            else
            {
                columnDt = objHealthCampPackageNewBAL.GetPackagName(PKGcode);  
            }          
          
            if (ViewState["PackageDt"] != null)
            {
                pkgdt = (DataTable)ViewState["PackageDt"];
                pkgdt.Merge(columnDt);
                ViewState["PackageDt"] = pkgdt;              
                GvPackage.DataSource = pkgdt;
                GvPackage.DataBind();
                ViewState["PackageDt"] = pkgdt;
                if (pkgdt.Rows.Count < 1)
                {
                    lblMessage.Text = "There is No Item to Show.";
                    hdnMandatory.Value = "0";
                }
                else
                { 
                  hdnMandatory.Value = "1";
                  //btnManualIndentation.Visible = false;
                }
            }
            else
            {                
                GvPackage.DataSource = columnDt;
                GvPackage.DataBind();
                ViewState["PackageDt"] = columnDt;
                if (columnDt.Rows.Count < 1)
                {
                    lblMessage.Text = "There is No Item to Show.";
                    hdnMandatory.Value = "0";
                }
                else
                {
                   // btnManualIndentation.Visible = false;
                    hdnMandatory.Value = "1";
                }
            }          
        }
        finally
        {
            objHealthCampPackageNewBAL = null;
            if (columnDt != null)
            {
                columnDt.Dispose();
            }            
        }
    }

    public bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        DateTime dt;
        long num;
        CultureInfo culture = new CultureInfo("ru-RU");
        if (ddlHospitalZone.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Hospital Zone.";
            return false;
        }
        if (TxtHospital.Text.Length <3)
        {
            lblMessage.Text = "Please Select Hospital.";
            return false;
        }
        if (TxtHospital.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtHospital.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Hospital.";
                return false;
            }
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
        //else if (TxtCityTB.Text.Length < 3)
        //{
        //    lblMessage.Text = "Please Select Taluk.";
        //    return false;
        //}
        //else if (TxtVillage.Text.Length < 3)
        //{
        //    lblMessage.Text = "Please Select Village.";
        //    return false;
        //}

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
            lblMessage.Text = "Please Select Camp Doctor Name.";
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

        if (TxtDocName.Text.Length < 3)
        {
            lblMessage.Text = "Please Select Camp Doctor Name.";
            return false;
        }
        if (TxtDocName.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtDocName.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Camp Doctor Name.";
                return false;
            }
        }

        if (txtContactNo.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Doctor Phone No.";
            return false;
        }
        if (!Int64.TryParse(txtContactNo.Text.Trim(), out num) && txtContactNo.Text.Trim().Length > 0)
        {
            lblMessage.Text = "Please Enter Mobile No in numbers.";
            return false;
        }
        if (txtContactNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtContactNo.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Mobile No in numbers.";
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

        if (ddlStatus.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Status.";
            return false;
        }

        if (txtDM_MALE_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtDM_MALE_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Diabetes mellitus Male (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtDM_FEMALE_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtDM_FEMALE_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Diabetes mellitus Female (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtDM_MALE_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtDM_MALE_POSITIVE.Text.Trim()))
            {
                lblMessage.Text = "Diabetes mellitus Male (POSITIVE) should be numeric.";
                return false;
            }
        }
        if (txtDM_FEMALE_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtDM_FEMALE_POSITIVE.Text.Trim()))
            {
                lblMessage.Text ="Diabetes mellitus Female (POSITIVE) should be numeric.";
                return false;
            }
        }

        if (txtHT_MALE_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtHT_MALE_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Hypertension Male (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtHT_FEMALE_SCREENED.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtHT_FEMALE_SCREENED.Text.Trim()))
            {
                lblMessage.Text = "Hypertension Female (SCREENED) should be numeric.";
                return false;
            }
        }
        if (txtHT_MALE_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtHT_MALE_POSITIVE.Text.Trim()))
            {
                lblMessage.Text = "Hypertension Male (POSITIVE)  should be numeric.";
                return false;
            }
        }
        if (txtHT_FEMALE_POSITIVE.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkNumeric(txtHT_FEMALE_POSITIVE.Text.Trim()))
            {
                lblMessage.Text = "Hypertension Female (POSITIVE) should be numeric";
                return false;
            }
        }

        if (Convert.ToInt32(txtDM_MALE_POSITIVE.Text) > Convert.ToInt32(txtDM_MALE_SCREENED.Text))
        {
            lblMessage.Text = "DM Male Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        if (Convert.ToInt32(txtDM_FEMALE_POSITIVE.Text) > Convert.ToInt32(txtDM_FEMALE_SCREENED.Text))
        {
            lblMessage.Text = "DM Female Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        if (Convert.ToInt32(txtHT_MALE_POSITIVE.Text) > Convert.ToInt32(txtHT_MALE_SCREENED.Text))
        {
            lblMessage.Text = "HT Male Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        if (Convert.ToInt32(txtHT_FEMALE_POSITIVE.Text) > Convert.ToInt32(txtHT_FEMALE_SCREENED.Text))
        {
            lblMessage.Text = "HT Female Positive count shoule be less than or equal to Screened count.";
            return false;
        }
        //else if (ViewState["SCHEDULE_MAX_GAP"] != null && ViewState["SCHEDULE_MIN_GAP"] != null)
        //{
        //    double minGap = Convert.ToDouble(ViewState["SCHEDULE_MIN_GAP"].ToString());
        //    double maxGap = Convert.ToDouble(ViewState["SCHEDULE_MAX_GAP"].ToString());
        //    DateTime now = Convert.ToDateTime(System.DateTime.Now.ToString());
        //    DateTime frm = Convert.ToDateTime(txtFromDate.Value, culture);
        //    DateTime to = Convert.ToDateTime(txtToDate.Value, culture);
        //    TimeSpan mindiff = frm.Subtract(now);
        //    //TimeSpan maxdiff = to.Subtract(frm);
        //   // double minDays = mindiff.Days;
        //    double maxDays = mindiff.Days;
        //    if (maxDays<minGap ||maxDays > maxGap)
        //    {
        //        string msg = "Camp Schedule Gap should be Minimum " + minGap + " Days  and Maximum " + maxGap + " Days From Today.";
        //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('"+msg+"');</script>", false);             
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}


        TextBox[] spRemarks = new TextBox[] { txtScheduleUploadPlan1Remarks, txtScheduleUploadPlan2Remarks, txtRemarks };
        string[] spRemarksText = new string[] { "Upload Remarks1", "Upload Remarks2", "Payer Remarks" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in " + spRemarksText[i] + ".');", true);
                    return false;
                }
            }
        }

        return true;
    }

    private void LoadStatus()
    {
        string userrole = Convert.ToString(Session["userrole"]);        
        string workflow = "SCHEDULE";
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
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; };
        }
    }

    private DataTable saveSpeacilities()
    {
        DataTable dt = new DataTable();
        try
        {

            DataRow dr = null;
            dt.Columns.Add(new DataColumn("SPECIALITY_NAME", typeof(string)));
        

            foreach (GridViewRow Gr in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gr.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gr.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gr.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gr.FindControl("chkSpeciality4") as CheckBox;              
                    if (chk1.Checked == true)
                    {
                        if (Gr.Cells[1].Text.Length > 0 )
                        {
                            if (Gr.Cells[1].Text != "&nbsp;")
                            {
                                dr = dt.NewRow();
                                dr["SPECIALITY_NAME"] = chk1.ToolTip;
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                    if (chk2.Checked == true)
                    {
                        if (Gr.Cells[3].Text.Length > 0 )
                        {
                            if (Gr.Cells[3].Text != "&nbsp;")
                            {
                                dr = dt.NewRow();
                                dr["SPECIALITY_NAME"] = chk2.ToolTip;
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                    if (chk3.Checked == true)
                    {
                        if (Gr.Cells[5].Text.Length > 0 )
                        {
                            if (Gr.Cells[5].Text != "&nbsp;")
                            {
                                dr = dt.NewRow();
                                dr["SPECIALITY_NAME"] = chk3.ToolTip;
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                    if (chk4.Checked == true)
                    {
                        if (Gr.Cells[7].Text.Length > 0 )
                        {
                            
                            if (Gr.Cells[7].Text != "&nbsp;")
                            {
                                dr = dt.NewRow();
                                dr["SPECIALITY_NAME"] = chk4.ToolTip;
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

    private DataTable  savePackages()
    {
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        DataTable dt = null;
        string packageid = "";
        DataTable pkdt = new DataTable();
        try
        {
            pkdt.Columns.Add("PACKAGE_ID");
            pkdt.Columns.Add("PACKAGE_ITEM_ID");
            pkdt.Columns.Add("AMOUNT");
            pkdt.Columns.Add("QTY");
            pkdt.Columns.Add("BILL");
            pkdt.Columns.Add("REMARKS");
            pkdt.Columns.Add("TOTALPACKAGERATE");
            pkdt.Columns.Add("PACKAGE_AFFILIATE_ID");
            if (GvPackage.Rows.Count > 0)
            {
                foreach (GridViewRow Gr in GvPackage.Rows)
                {
                    packageid += "'" + Gr.Cells[0].Text.ToString() + " ' " + ",";

                }

                dt = new DataTable();
                dt = objHCScheduleNewBAL.GetPackagesID(packageid.Trim(','));
               
              
                foreach(DataRow dtrow in dt.Rows)
                {
                    DataRow dr = pkdt.NewRow();
                    dr["PACKAGE_ID"] = dtrow["PACKAGE_ID"].ToString();
                    dr["PACKAGE_ITEM_ID"] = dtrow["PACKAGE_ITEM_ID"].ToString();
                    dr["AMOUNT"] = dtrow["ITEM_CHARGES"].ToString();                 
                    dr["TOTALPACKAGERATE"] = dtrow["TOTAL_PACKAGE_CHARGES"].ToString();                  
                    pkdt.Rows.Add(dr);
                }               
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
        return pkdt;
    }

    private bool CheckPackage(string package)
    {
        bool isValid = false;
       
            for (int i = 0; i < GvPackage.Rows.Count; i++)
            {
                if (GvPackage.Rows[i].Cells[0].Text == package)
                {
                    isValid = true;
                }
            }
     
        return isValid;
    }

    private void FillSchemeDetails()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = new DataTable();
            DdlPolicy.Items.Clear();
            string cachekey = "HCPayerHealthScheme_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentBAL.GetPayerHealthScheme(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                DdlPolicy.DataSource = dt;
                DdlPolicy.DataValueField = dt.Columns["SCHEMEID"].ToString();
                DdlPolicy.DataTextField = dt.Columns["HEALTHSCHEME"].ToString();
                DdlPolicy.DataBind();
            }
            DdlPolicy.Items.Insert(0, new ListItem("Select HealthCamp Scheme", "0"));
        }
        finally
        {          
            if (dt != null)
            {
                dt.Dispose();
            }

        }
    }

    private void LoadPackagesGv(string refno, int Hid)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.LoadPackageName(refno, Hid);
            if (dt.Rows.Count > 0)
            {
                //foreach (DataRow dr in dt.Rows)
                //{
                //    LoadSaveHCPackages(dr["PACKAGE_ID"].ToString());
                //}

                GvPackage.DataSource = dt;
                GvPackage.DataBind();
                ViewState["PackageDt"] = dt;
                
            }
            else
            {
               // btnManualIndentation.Visible = true;
            }
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
        }
    }

    private void HistoryDetails(string refno, int Hid)
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampScheduleHistoryBAL.GetScheduleHistory(refno, Hid);
            if (dt.Rows.Count > 0)
            {
                // HyperLinkRefNo.Text = refno;
                FillSchemeDetails();
                if (DdlPolicy.Items.FindByValue(dt.Rows[0]["PAYER_SCHEME_CODE"].ToString()) != null)
                {
                    DdlPolicy.Items.FindByValue(dt.Rows[0]["PAYER_SCHEME_CODE"].ToString()).Selected = true;
                }
                //getAffHospitals();
                //if (ddlHospital.Items.FindByText(dt.Rows[0]["HOSPNAME"].ToString()) != null)
                //{
                //    ddlHospital.Items.FindByText(dt.Rows[0]["HOSPNAME"].ToString()).Selected = true;
                //}
                TxtHospital.Text = dt.Rows[0]["HOSPNAME"].ToString();
                TxtHospital.Enabled = false;
                ddlHospitalZone.Items.Clear();
                FillZone();
                if (ddlHospitalZone.Items.FindByText(dt.Rows[0]["HOSPITAL_ZONE"].ToString()) != null)
                {
                    ddlHospitalZone.Items.FindByText(dt.Rows[0]["HOSPITAL_ZONE"].ToString()).Selected = true;
                }              

                TxtDistrict.Text=dt.Rows[0]["HC_DISTRICT"].ToString();
                TxtCityTB.Text = dt.Rows[0]["HC_TALUK"].ToString();
                TxtVillage.Text = dt.Rows[0]["HC_VILLAGE"].ToString();

                txtHCAddress.Text = dt.Rows[0]["HC_ADDRESS"].ToString();
                ddlHealthCampType.Items.Clear();
                GetHCType();
                if (ddlHealthCampType.Items.FindByText(dt.Rows[0]["HEALTH_CAMP_TYPE"].ToString()) != null)
                {
                    ddlHealthCampType.Items.FindByText(dt.Rows[0]["HEALTH_CAMP_TYPE"].ToString()).Selected = true;
                }
                HidDocCode.Value = dt.Rows[0]["CAMP_DR_ID"].ToString();
                TxtDocName.Text = dt.Rows[0]["DOCNAME"].ToString();
                TxtDocName.Enabled = true;
                txtContactNo.Text = dt.Rows[0]["CONTACT_NO"].ToString();
                txtContactNo.Enabled = false;
                txtFromDate.Value = dt.Rows[0]["HC_DATE_FROM"].ToString();
                txtToDate.Value = dt.Rows[0]["HC_DATE_TO"].ToString();
                string tym= dt.Rows[0]["HC_TIME"].ToString();
                string [] str=new string[2];
                str=tym.Split(':');
                ddlhour.SelectedItem.Text=str[0].ToString();

                if (ddlmin.Items.FindByText(str[1].ToString().Substring(0, 2)) != null)
                {
                    ddlmin.Items.FindByText(str[1].ToString().Substring(0, 2)).Selected = true;
                }
                if (ddlampm.Items.FindByText(str[1].ToString().Substring(2)) != null)
                {
                    ddlampm.Items.FindByText(str[1].ToString().Substring(2)).Selected = true;
                }   
               
                //ddlmin.SelectedItem.Text = str[1].ToString();
                //string mnts = str[1].ToString().Substring(0,2);
                //string ampm = str[1].ToString().Substring(2);
                string tym1 = dt.Rows[0]["HC_ENDTIME"].ToString();
                string[] str1 = new string[2];
                str1 = tym1.Split(':');
                ddlhour1.SelectedItem.Text = str1[0].ToString();

                if (ddlmin1.Items.FindByText(str1[1].ToString().Substring(0, 2)) != null)
                {
                    ddlmin1.Items.FindByText(str1[1].ToString().Substring(0, 2)).Selected = true;
                }

                if (ddlampm1.Items.FindByText(str1[1].ToString().Substring(2)) != null)
                {
                    ddlampm1.Items.FindByText(str1[1].ToString().Substring(2)).Selected = true;
                }   

                lblDuration.Text = dt.Rows[0]["DURATION"].ToString();
                txtRemarks.Text = dt.Rows[0]["PAYER_REMARKS"].ToString();
                HidHospcode.Value = dt.Rows[0]["HOSPITAL_CODE"].ToString();
               
                LoadSpeaciality(dt.Rows[0]["HOSPITAL_CODE"].ToString());
                LoadSPecBasedPackages();
                lblStatus.Visible = true;
               // lblStatus.Text = dt.Rows[0]["CURRENT_STATUS"].ToString();
                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "OBJECT")
                {
                    lblStatus.Text = "OBJECTED";
                }

                if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "NEED MORE INFO")
                {
                    ddlStatus.Items.Clear();
                    LoadStatus();
                    ddlStatus.Items.FindByText("SUBMIT INFO").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.Items.RemoveAt(4);
                    ddlStatus.Items.RemoveAt(3);
                    ddlStatus.Items.RemoveAt(1);
                  
                }               
                else if (dt.Rows[0]["CURRENT_STATUS"].ToString() == "OBJECT")
                {
                    ddlStatus.Items.Clear();
                    LoadStatus();
                    ddlStatus.Items.FindByText("RECONSIDER").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.Items.RemoveAt(4);
                    ddlStatus.Items.RemoveAt(2);
                    ddlStatus.Items.RemoveAt(1);
                }
            }

            if (Convert.ToString(Request.QueryString["ST"]) == "RS")
            {
                ddlStatus.Items.FindByText("SUBMIT").Selected = true;
                ddlStatus.Enabled = false;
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
                ViewState["UploadsDt"] = gridDt;
            }
            else
            { 
            
            }
        }
        finally
        {
            objHealthCampScheduleHistoryBAL = null;
             if (dt != null)
            {
                dt.Dispose();
            }
            if (gridDt != null)
            {
                gridDt.Dispose();
            }   
        }
    }

    private void SaveImages(string refid,int hid)
    {
        string SaveLocationDir = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        DirectoryInfo Dir=new DirectoryInfo(SaveLocationDir);
       
        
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
        objHCScheduleNewBAL.InsertImages(img1, Remarks1, img2, Remarks2,refid, hid);
    }

    private void HCRequestFile(string refid, int hid)
    {
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        FileUpload[] FileCtrl = new FileUpload[2] { filScheduleUploadPlan1, filScheduleUploadPlan2 };
        string SaveLocationDir = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string[] filename = new string[2];
        string SaveLocation = "";
        string FileNameStr = "";
        string img1 = "";
        string img2 = "";
        string Remarks1 = "";
        string Remarks2 = "";
        try
        {
            for (int i = 0; i < 2; i++)
            {
                if (FileCtrl[i].HasFile)
                {
                    filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                    if (filename[i].Contains("&"))
                    {
                        filename[i] = filename[i].Replace("&", "_");
                    }
                    if (filename[i].Contains("'"))
                    {
                        filename[i] = filename[i].Replace("'", "_");
                    }
                    //filename[i] = DateTime.Now.ToString("dd-MM-yyyy") + "_ " + i + "_ "+ filename[i];
                    filename[i] = refid + "-" + hid + "-" + filename[i];
                    if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        SaveLocation = SaveLocationDir +  filename[i];
                        FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                        if (i == 0)
                        {
                            img1 =  filename[0].ToString();
                            Remarks1 = txtScheduleUploadPlan1Remarks.Text;
                        }
                        else if (i == 1)
                        {
                            img2 = filename[1].ToString();
                            Remarks2 = txtScheduleUploadPlan2Remarks.Text;
                        }
                        hdnMandatory.Value = "1";
                    }
                    else
                    {
                        hdnMandatory.Value = "0";
                        lblMessage.Text = " File Cannot be Uploaded ... Size Should be Less Than 5MB.";
                    }
                }
            }
            objHCScheduleNewBAL = new HCScheduleNewBAL();
            objHCScheduleNewBAL.InsertImages(img1, Remarks1, img2, Remarks2, refid, hid);
        }
        finally
        {
            objHCScheduleNewBAL = null;
        }       
    }

    private void LoadSPecBasedPackages()
    {
        string Spec = "";
        if (gvSpecialities.Rows.Count > 0)
        {
            txtHCPackage.Enabled = true;
            //btnAdd.Visible = true;            
            foreach (GridViewRow Gv in gvSpecialities.Rows)
            {
                CheckBox chk1 = Gv.FindControl("chkSpeciality1") as CheckBox;
                CheckBox chk2 = Gv.FindControl("chkSpeciality2") as CheckBox;
                CheckBox chk3 = Gv.FindControl("chkSpeciality3") as CheckBox;
                CheckBox chk4 = Gv.FindControl("chkSpeciality4") as CheckBox;
                if (chk1.Checked == true)
                {
                    if (Gv.Cells[1].Text.Length > 0)
                    {
                        if (Gv.RowIndex == 0)
                        {
                            if (Gv.Cells[1].Text != "&nbsp;")
                            {
                                Spec += " SPECIALITY_ID LIKE" + " '%" + chk1.ToolTip + "%' ";
                            }
                        }
                        else
                        {
                            if (Gv.Cells[1].Text != "&nbsp;")
                            {
                                Spec += " OR SPECIALITY_ID LIKE" + " '%" + chk1.ToolTip + "%' ";
                            }
                        }

                    }
                }
                if (chk2.Checked == true)
                {
                    if (Gv.Cells[3].Text.Length > 0)
                    {
                        if (Gv.Cells[3].Text != "&nbsp;")
                        {
                            Spec += " OR SPECIALITY_ID LIKE  '%" + chk2.ToolTip + "%' ";
                        }
                    }
                }
                if (chk3.Checked == true)
                {
                    if (Gv.Cells[5].Text.Length > 0)
                    {
                        if (Gv.Cells[5].Text != "&nbsp;")
                        {
                            Spec += " OR SPECIALITY_ID LIKE  '%" + chk3.ToolTip + "%' ";
                        }
                    }
                }
                if (chk4.Checked == true)
                {
                    if (Gv.Cells[7].Text.Length > 0)
                    {
                        if (Gv.Cells[7].Text != "&nbsp;")
                        {
                            Spec += " OR SPECIALITY_ID LIKE  '%" + chk4.ToolTip + "%' ";
                        }
                    }
                }
            }
            hdnSPec.Value = Spec;
        }
        else
        {
            txtHCPackage.Enabled = false;
          //  btnAdd.Visible = false;
        }
    }

    private void FillScheduleTimeGap()
    {
        DataTable dt = null;
        objScheduleReminderTimeGapBAL = new ScheduleReminderTimeGapBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = objScheduleReminderTimeGapBAL.FillScheduleReminderTimeGap(entitycode);
            if (dt.Rows.Count > 0)
            {
                ViewState["SCHEDULE_MIN_GAP"] = Convert.ToString(dt.Rows[0]["SCHEDULE_MIN_GAP"]);
                ViewState["SCHEDULE_MAX_GAP"] = Convert.ToString(dt.Rows[0]["SCHEDULE_MAX_GAP"]);
            }           
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objScheduleReminderTimeGapBAL = null;
        }
    }

    private DataTable SavePackageItems()
    {
        objHealthCampScheduleHistoryBAL = new HealthCampScheduleHistoryBAL();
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

            foreach (GridViewRow Gv in GvPackage.Rows)
            {
                GridView GvPkgItems = GvPackage.Rows[Gv.RowIndex].FindControl("GvPkgItems") as GridView;

                if (GvPkgItems.Rows.Count > 0)
                {
                    foreach (GridViewRow Gr in GvPkgItems.Rows)
                    {
                        HiddenField hdnPkgId = Gr.FindControl("hdnpkgid") as HiddenField;
                        HiddenField hdnPkgItemId = Gr.FindControl("hdnpkgItemsid") as HiddenField;
                        TextBox txtQty = Gr.FindControl("txtQty") as TextBox;
                        TextBox TxtBill = Gr.FindControl("txtBill") as TextBox;
                        TextBox txtRmrks = Gr.FindControl("txtRemarks") as TextBox;
                        HiddenField hdnAffilid = Gr.FindControl("hdnpkgAffilid") as HiddenField;    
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
                        dt.Rows[index][7] = hdnAffilid.Value;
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
            if (GvPackage.Rows.Count == 0)
            {
                dtitems.Merge(dt);
            }
        }
        finally
        {

        }
        return dtitems;
    }
    #endregion  
}
