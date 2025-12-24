# region Using Directives
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Threading;
# endregion

public partial class PPN_TPA_UI_TPAhistoryView : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuth = new PreAuthBAL();
    HelperBAL objHelper = new HelperBAL();
    NewEntityBAL objNewEntity = new NewEntityBAL();
    FamilyMasterBAL objFamilyMaster = new FamilyMasterBAL();
    MasterCardBAL objMasterCard = new MasterCardBAL();
    MasterVillageBAL objMasterVillage = new MasterVillageBAL();
    MemberBAL objMember = new MemberBAL();
	UnZipFile objUnZipFile = new UnZipFile(); // Modified by Karthi download / upload on  23-04-2014
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string deccommappfile = null;
    string decrefno = null;
    string dechistoryid = null;
    #endregion

    #region EVENT METHODS

    /* REG Added by Santhosh */
    protected void Page_PreInit(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userrole"]);
        if (Request.QueryString["commappfile"] != null)
        {
            deccommappfile = QueryStringModule.DecryptParam("commappfile", Request.QueryString["commappfile"]);
        }
        if (userrole.Equals("Viewer"))
        {
            if (deccommappfile != null)
            {
                string commiteeappfile = Convert.ToString(deccommappfile);
                ViewState["commiteeappfile"] = commiteeappfile;
                Page.MasterPageFile = "../../MasterPages/TPA/HS_TPA_USER_Empty.master";
            }
        }
    }
    /* END REG */
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["historyid"] != null)
                {
                    dechistoryid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]);
                }
                if (!IsPostBack)
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        TR_CGHS_ECHS.Visible = true; // New Row for Claims Validation 
                        lblemployer.Text = "Office in which Employed";
                        lblcardholder.Text = "Card Holder";
                        lblcardno.Text = "Card No.";
                        lblcardtype.Text = "Card Type";
                        TR_Pre0.Visible = false;
                        TR_Pre1.Visible = false;
                        TR_Pre2.Visible = false;
                        TR_Pre3.Visible = false;
                        TR_Pre4.Visible = false;
                        TR_Pre5.Visible = false;
                        TR_Pre6.Visible = false;

                        TR_Pre8.Visible = false;
                        TR_Pre9.Visible = false;
                        TR_Pre10.Visible = false;
                        TR_Pre11.Visible = false;
                        TR_Pre12.Visible = false;
                        TR_Pre13.Visible = false;
                        TR_Pre14.Visible = false;


                        TR_Maternity.Visible = false;
                        TR_RTA0.Visible = false;
                        // TR_Auth.Visible = false;
                        TR_AppAmt0.Visible = false;
                        TR_CAP0.Visible = false;
                        TR_CAP1.Visible = false;
                        TR_CAP2.Visible = false;
                    }
                    else
                    {
                        lblemployer.Text = "Employer";
                        lblcardholder.Text = "Employee Name";
                        lblcardno.Text = "Policy No.";
                        lblcardtype.Text = "Policy Type";
                    }
                    display();
                    displayEmergencyData(); //Added By Nithya on 01/12/2016

                    string cachekey = entitycode + "EnablePayerVillage";
                    dt = new DataTable();
                    if (Cache[cachekey] == null)
                    {
                        objMasterVillage.GetPayerVillage(entitycode);
                    }
                    string villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        TR_Village.Visible = true;
                    }

                    cachekey = entitycode + "EnablePayerCardType";
                    if (Cache[cachekey] == null)
                    {
                        objMasterCard.GetCardType(entitycode);
                    }
                    string cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        TR_familyType.Visible = true;
                    }
                    cachekey = entitycode + "EnablePayerFamilyType";
                    if (Cache[cachekey] == null)
                    {
                        objFamilyMaster.GetFamilyType(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        TR_familyType.Visible = true;
                    }
                    ManageControlVisible();
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BTNAuthorization_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = decrefno.ToString();
            string historyid = dechistoryid.ToString();
            string reDirectURL = QueryStringModule.Encrypt("AuthorizationLetter.aspx?refno=" + refno + "&historyid=" + historyid);
            Response.Redirect(reDirectURL);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("BTNAuthorization_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("BTNAuthorization_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Download_Click();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridUploadVedio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Downloadvedios_Click();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void lnkCommteAppFile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCommteAppFile.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hplink = (HyperLink)e.Row.Cells[0].Controls[0];
                    string userrole = Convert.ToString(Session["userrole"]);
                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl.ToString());
                    if (userrole.Equals("Viewer"))
                    {
                        if (e.Row.DataItem != null)
                        {
                            //string commappfile = Convert.ToString(ViewState["commiteeappfile"]);
                            string commappfile = ViewState["commiteeappfile"] != null ? Convert.ToString(ViewState["commiteeappfile"]) : string.Empty;
                            string hid = hplink.Text;
                            string refno = HistoryGridView.DataKeys[e.Row.RowIndex].Values[0].ToString();
                            if (commappfile.Length > 3)
                            {
                                hplink.NavigateUrl = QueryStringModule.Encrypt("TPAhistoryView.aspx?refno=" + refno + "&historyid=" + hid + "&commappfile=" + commappfile);
                            }
                        }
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
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLA.Text = Err_Text;
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void lnkCancelfile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCancelfile.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region PRIVATE METHODS

    public void displayEmergencyData()
    {
        string refno = Convert.ToString(decrefno);
        DataTable dt = objPreAuth.GetEmergencyData(refno);

        if (dt.Rows.Count > 0)
        {
            lblEmergencySubmit_Text.Visible = true;
            lblEmergencySubmit_Time.Visible = true;
            lblEmergencySubmit_Text.Text = "Emergency Submit Time: ";
            lblEmergencySubmit_Time.Text = dt.Rows[0]["EMERGENCY_SUBMIT_DATE"].ToString();
        }
    }

    private void display()
    {
        DataTable dt = null;
        DataTable TPAhistoryDataTable = null;
        DataTable Dispdt = null;
        DataTable dt1 = null;
        DataTable dtpackage = null;
        try
        {
            CBLIllnessReasons.Items.AddRange(objHelper.GetPresentIllnessCause());
            CBLAnesthesiaType.Items.AddRange(objHelper.GetTypeofAnesthesia());
            string userid = Session["userid"].ToString();
            string userrole = Convert.ToString(Session["userrole"]);                    //added by santhosh for highend
            string commappfile = Convert.ToString(ViewState["commiteeappfile"]);        //added by santhosh for highend
            string historyid = Convert.ToString(dechistoryid);
            string refno = Convert.ToString(decrefno);
            //string historyQuery = "SELECT a.*,TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SS AM') datetime1,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SS AM') authorizedtime1,b.* FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.refno=? AND a.historyid=? ";

            dt = objMember.GetPatientHistory(refno, historyid);
            if (dt.Rows.Count > 0)
            {
                DataRow historyReader = dt.Rows[0];
                LBLHistoryId.Text = historyid.ToString();
                HyperLinkRefId.Text = refno.ToString();
                HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("TPADetails.aspx?refno=" + refno + "");
                //First Part
                //added by santhosh for highend
                if (userrole.Equals("Viewer"))
                {
                    if (commappfile.Length > 3)
                    {
                        HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("TPADetails.aspx?refno=" + refno + "&commappfile=" + commappfile);
                    }
                    else
                    {
                        HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("TPADetails.aspx?refno=" + refno);
                    }
                }
                else
                {
                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("TPADetails.aspx?refno=" + refno);
                }
                // added for highend untill here
                lblpname.Text = historyReader["pr_name"].ToString();
                lblage.Text = historyReader["pr_age"].ToString();
                lblsex.Text = historyReader["pr_sex"].ToString();
                lblcorporate.Text = historyReader["pr_corp"].ToString();
                lblcid.Text = historyReader["pr_corpid"].ToString();
                lbltpa.Text = historyReader["pr_tpa"].ToString();
                lbltpaid.Text = historyReader["pr_tpaid"].ToString();
                lblpolno.Text = historyReader["pr_polno"].ToString();
                lblpoltype.Text = historyReader["pr_poltype"].ToString();
                lbladdr.Text = historyReader["pr_add"].ToString();
                lblmobile.Text = historyReader["pr_mobile"].ToString();
                lblmail.Text = historyReader["pr_mailid"].ToString();
                lblempname.Text = historyReader["EMPLOYEENAME"].ToString();
                lblrelation.Text = historyReader["RELATION"].ToString();
                lblpreqno.Text = historyReader["REFNO"].ToString();
                LBLIPNo.Text = historyReader["IP_OPNO"].ToString();
                lblcopd.Text = historyReader["COPD"].ToString();
                txtinjuri.Value = historyReader["CAUSEOFINJURY"].ToString();
                txtinjurydate.Text = historyReader["DATEOFINJURY"].ToString();
                lbldrugs.Text = historyReader["ALCOHOL_DRUGS"].ToString();
                lblfir.Text = historyReader["FIR"].ToString();
                if (historyReader["PR_INSCOMP"].ToString().Length > 3)
                {
                    LblInscompname.Text = GetIncompName(historyReader["PR_INSCOMP"].ToString());
                    LblInsuranceCompany.Text = LblInscompname.Text;
                }
                
                //Added by Nithya on 21/11/2014 - enrolment type
                lblEnrolmentType.Text = !String.IsNullOrEmpty(historyReader["EnrolmentType"].ToString()) ? historyReader["EnrolementTypeDescDisp"].ToString() : "None";
                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = historyReader["AADHAR_CARD_NO"].ToString();
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = historyReader["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(historyReader["AADHAARSEEDING"]).Trim();

                lblReferalType.Text = historyReader["REFERAL_TYPE"].ToString();
                lblDateOfReferal.Text = historyReader["DATE_OF_REFERAL1"].ToString();
                lblReferalID.Text = historyReader["REFERRER_ID"].ToString();
                lblReferalRemarks.Text = historyReader["REFERRER_REMARKS"].ToString();

                lblTemperature.Text = historyReader["TEMPERATURE"].ToString();
                lblTreatmentType.Text = historyReader["TREATMENT_TYPE"].ToString();

                lblExpectedDateOfSurgery.Text = historyReader["EXPECTED_DATE_SURGERY1"].ToString();
                txtCounselingDoctorRemarks.Text = historyReader["COUNSELING_DOCTOR_REMARKS"].ToString();

                lblIcuDuration.Text = historyReader["DURATION_STAY_ICU"].ToString();
                lblRoomDuration.Text = historyReader["DURATION_STAY_ROOM"].ToString();

                string strIsChild = historyReader["IS_CHILD"].ToString();
                if (strIsChild.Equals("True") || strIsChild.Equals("true"))
                {
                    lblChildYesNo.Text = "Yes";
                }
                else
                {
                    lblChildYesNo.Text = "No";
                }

                LblTreatmentPlan.Text = historyReader["TREATMENT_PLAN"].ToString();
                LblRoomType.Text = historyReader["ROOMTYPE_TPA"].ToString();
                Lblicd10.Text = historyReader["ICD10_TPA"].ToString();

                #region....NEW FIELDS ADDED FOR SKDRDP

                DdlFamilyType.Text = historyReader["FAMILYTYPE"].ToString();
                DdlFamilyCardType.Text = historyReader["FAMILYCARDTYPE"].ToString();
                DdlVillage.Text = historyReader["VILLAGE"].ToString();
                LblDistrict.Text = historyReader["DISTRICT"].ToString();
                LblPayerZone.Text = historyReader["TPAZONE"].ToString();
                LblPulse.Text = historyReader["PULSE"].ToString();
                LblCNS.Text = historyReader["CNS"].ToString();
                lblEpilepsy.Text = historyReader["EPILEPSY"].ToString();
                LblCancer.Text = historyReader["CANCER"].ToString();

                LblCity.Text = historyReader["CITY"].ToString();
                LblState.Text = historyReader["STATE"].ToString();
                LblPostalCode.Text = historyReader["POSTCODE"].ToString();

                lblsmoking.Text = historyReader["SMOKING"].ToString();
                lblarthiritis.Text = historyReader["ARTHRITIS"].ToString();
                LblCongDisease.Text = historyReader["CONGENT_DISEASE"].ToString();
                LblConsagMarriage.Text = historyReader["CONSANG_MARRIAGE"].ToString();
                lbldutydoctor.Text = historyReader["DUTYDOC_CHARGES"].ToString();
                lblnursingcharges.Text = historyReader["NURSE_CHARGES"].ToString();
                lblicucharges.Text = historyReader["ICU_CHARGES"].ToString();
                LblSurgeonCharges.Text = historyReader["SURGEON_CHARGES"].ToString();
                LblAsstSurgeon.Text = historyReader["ASSTSURGEON_CHARGES"].ToString();
                LblAnesthesia.Text = historyReader["ANESTHESIA_CHARGES"].ToString();
                LblImplantCharges.Text = historyReader["IMPLANT_CHARGES"].ToString();
                LblConsumables.Text = historyReader["CONSUMABLES_CHARGES"].ToString();
                lblDiet.Text = historyReader["DIET_CHARGES"].ToString();
                LblBedsidecharges.Text = historyReader["BEDSIDE_CHARGES"].ToString();


                LblmedicineCAP.Text = historyReader["MEDICINE_CAP"].ToString();
                LblInvestigationCAP.Text = historyReader["INVESTIGATION_CAP"].ToString();
                LblsurgeonCAP.Text = historyReader["SURGEON_CAP"].ToString();
                LblAsstSurgeonCAP.Text = historyReader["ASSTSURGEON_CAP"].ToString();
                LblAnesthesiaCAP.Text = historyReader["ANESTHESIA_CAP"].ToString();
                LblOTCAP.Text = historyReader["OT_CAP"].ToString();
                lbldfee.Text = historyReader["DOCFEES"].ToString();//chk
                lblDurationCAP.Text = historyReader["DUR_STAY_CAP"].ToString();
                lblOTPackageCAP.Text = historyReader["OT_PACKAGECAP"].ToString();
                LblCopayment.Text = historyReader["COPAYMENT"].ToString();
                lblCopayType.Text = historyReader["COPAYMENT_TYPE"].ToString();
                lblCopayPercent.Text = historyReader["COPAYMENT_PERC"].ToString();
                LblAbsValue.Text = historyReader["COPAYMENT_AMT"].ToString();
                lblCoPayRemarks.Text = historyReader["COPAYMENT_REMARKS"].ToString();
                string pkgrate = "";
                if (historyReader["PACKAGE_PRO"].ToString().Length > 2)
                {
                    pkgrate += historyReader["PACKAGE_PRO"].ToString() + " : " + historyReader["PACKAGE_RATE"].ToString() + " : " + historyReader["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    TxtPackage.Text = historyReader["PACKAGE_PRO"].ToString();
                    TxtSelrate.Text = historyReader["PACKAGE_RATE"].ToString();
                    txtPackage_Count.Text = historyReader["PACKAGE_PRO_NOOFSTAY"].ToString();
                    lblPackage_SubTotal.Text = historyReader["PACKAGE_PRO_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC2"].ToString() + " : " + historyReader["PACKAGE_RATE2"].ToString() + " : " + historyReader["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                    TR_Package2.Visible = true;
                    TxtPackage1.Text = historyReader["PACKAGE_PROC2"].ToString();
                    TxtSelrate1.Text = historyReader["PACKAGE_RATE2"].ToString();
                    txtPackage1_Count.Text = historyReader["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    lblPackage1_SubTotal.Text = historyReader["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC3"].ToString() + " : " + historyReader["PACKAGE_RATE3"].ToString() + " : " + historyReader["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                    TR_Package3.Visible = true;
                    TxtPackage2.Text = historyReader["PACKAGE_PROC3"].ToString();
                    TxtSelrate2.Text = historyReader["PACKAGE_RATE3"].ToString();
                    txtPackage2_Count.Text = historyReader["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    lblPackage2_SubTotal.Text = historyReader["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC4"].ToString() + " : " + historyReader["PACKAGE_RATE4"].ToString() + " : " + historyReader["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                    TR_Package4.Visible = true;
                    TxtPackage3.Text = historyReader["PACKAGE_PROC4"].ToString();
                    TxtSelrate3.Text = historyReader["PACKAGE_RATE4"].ToString();
                    txtPackage3_Count.Text = historyReader["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    lblPackage3_SubTotal.Text = historyReader["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC5"].ToString() + " : " + historyReader["PACKAGE_RATE5"].ToString() + " : " + historyReader["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                    TR_Package5.Visible = true;
                    TxtPackage4.Text = historyReader["PACKAGE_PROC5"].ToString();
                    TxtSelrate4.Text = historyReader["PACKAGE_RATE5"].ToString();
                    txtPackage4_Count.Text = historyReader["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    lblPackage4_SubTotal.Text = historyReader["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC6"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC6"].ToString() + " : " + historyReader["PACKAGE_RATE6"].ToString() + " : " + historyReader["PACKAGE_PROC6_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                    TR_Package6.Visible = true;
                    TxtPackage5.Text = historyReader["PACKAGE_PROC6"].ToString();
                    TxtSelrate5.Text = historyReader["PACKAGE_RATE6"].ToString();
                    txtPackage5_Count.Text = historyReader["PACKAGE_PROC6_NOOFSTAY"].ToString();
                    lblPackage5_SubTotal.Text = historyReader["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC7"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC7"].ToString() + " : " + historyReader["PACKAGE_RATE7"].ToString() + " : " + historyReader["PACKAGE_PROC7_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                    TR_Package7.Visible = true;
                    TxtPackage6.Text = historyReader["PACKAGE_PROC7"].ToString();
                    TxtSelrate6.Text = historyReader["PACKAGE_RATE7"].ToString();
                    txtPackage6_Count.Text = historyReader["PACKAGE_PROC7_NOOFSTAY"].ToString();
                    lblPackage6_SubTotal.Text = historyReader["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC8"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC8"].ToString() + " : " + historyReader["PACKAGE_RATE8"].ToString() + " : " + historyReader["PACKAGE_PROC8_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                    TR_Package8.Visible = true;
                    TxtPackage7.Text = historyReader["PACKAGE_PROC8"].ToString();
                    TxtSelrate7.Text = historyReader["PACKAGE_RATE8"].ToString();
                    txtPackage7_Count.Text = historyReader["PACKAGE_PROC8_NOOFSTAY"].ToString();
                    lblPackage7_SubTotal.Text = historyReader["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC9"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC9"].ToString() + " : " + historyReader["PACKAGE_RATE9"].ToString() + " : " + historyReader["PACKAGE_PROC9_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                    TR_Package9.Visible = true;
                    TxtPackage8.Text = historyReader["PACKAGE_PROC9"].ToString();
                    TxtSelrate8.Text = historyReader["PACKAGE_RATE9"].ToString();
                    txtPackage8_Count.Text = historyReader["PACKAGE_PROC9_NOOFSTAY"].ToString();
                    lblPackage8_SubTotal.Text = historyReader["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                }
                if (historyReader["PACKAGE_PROC10"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC10"].ToString() + " : " + historyReader["PACKAGE_RATE10"].ToString() + " : " + historyReader["PACKAGE_PROC10_NOOFSTAY"].ToString() + " : " + historyReader["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                    TR_Package10.Visible = true;
                    TxtPackage9.Text = historyReader["PACKAGE_PROC10"].ToString();
                    TxtSelrate9.Text = historyReader["PACKAGE_RATE10"].ToString();
                    txtPackage9_Count.Text = historyReader["PACKAGE_PROC10_NOOFSTAY"].ToString();
                    lblPackage9_SubTotal.Text = historyReader["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                }

                lblPackageRate.Text = pkgrate;

                string[] tpoanesthesia = historyReader["TYPEOFANESTHESIA"].ToString().Split('|');
                for (int i = 0; i < tpoanesthesia.Length; i++)
                {
                    foreach (ListItem item in CBLAnesthesiaType.Items)
                    {
                        if (item.Text.Equals(tpoanesthesia[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                string[] preillnessdueto = historyReader["PRESENTILLNESSDUETO"].ToString().Split('|');
                for (int i = 0; i < preillnessdueto.Length; i++)
                {
                    foreach (ListItem item in CBLIllnessReasons.Items)
                    {
                        if (item.Text.Equals(preillnessdueto[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                #endregion
                //Second Part
                lblaail.Text = historyReader["ADAILMENT"].ToString();
                lbldurpail.Text = historyReader["DURADALIMENT"].ToString();
                lblehpail.Text = historyReader["EARHISOFAILMENT"].ToString();
                lblrcf.Text = historyReader["RELAVENTCLINFIND"].ToString();
                lblpay.Text = historyReader["ANYPREDIS"].ToString();
                lblbp.Text = historyReader["BP"].ToString();
                lblcsv.Text = historyReader["CSV"].ToString();
                lblrs.Text = historyReader["RS"].ToString();
                lblpa.Text = historyReader["PA"].ToString();
                lblprodiag.Text = historyReader["PDIAGNOSIS1"].ToString();
                lblicd.Text = historyReader["ICD1"].ToString();
                lblInvest.Text = historyReader["INVESTIGATION"].ToString();
                lblcpt.Text = historyReader["CPTCODE1"].ToString();
                lbldiabet.Text = historyReader["DIABETICS"].ToString();
                lblhyper.Text = historyReader["HYPERTENSION"].ToString();
                lblheart.Text = historyReader["HEARTDISEASE"].ToString();
                lblastama.Text = historyReader["ASTHMA"].ToString();
                lblstd.Text = historyReader["STD"].ToString();
                lblothers.Text = historyReader["PREOTHERS"].ToString();
                if (historyReader["PDIAGNOSIS2"].ToString().Length < 1)
                {
                    ProvDiag1.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS2.Text = historyReader["PDIAGNOSIS2"].ToString();
                    LBLICD2.Text = historyReader["ICD2"].ToString();
                }
                if (historyReader["PDIAGNOSIS3"].ToString().Length < 1)
                {
                    ProvDiag2.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS3.Text = historyReader["PDIAGNOSIS3"].ToString();
                    LBLICD3.Text = historyReader["ICD3"].ToString();
                }
                if (historyReader["PDIAGNOSIS4"].ToString().Length < 1)
                {
                    ProvDiag3.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS4.Text = historyReader["PDIAGNOSIS4"].ToString();
                    LBLICD4.Text = historyReader["ICD4"].ToString();
                }
                if (historyReader["PDIAGNOSIS5"].ToString().Length < 1)
                {
                    ProvDiag4.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS5.Text = historyReader["PDIAGNOSIS5"].ToString();
                    LBLICD5.Text = historyReader["ICD5"].ToString();
                }
                if (historyReader["INTENSIVECARE"].ToString().Length < 1)
                {
                    TRPLT1.Visible = false;
                }
                else
                {
                    LBLINTENSIVECARE.Text = historyReader["INTENSIVECARE"].ToString();
                    LBLCPTCODE2.Text = historyReader["CPTCODE2"].ToString();
                }
                if (historyReader["MEDICALMANGEMENT"].ToString().Length < 1)
                {
                    TRPLT2.Visible = false;
                }
                else
                {
                    LBLMEDICALMANGEMENT.Text = historyReader["MEDICALMANGEMENT"].ToString();
                    LBLCPTCODE3.Text = historyReader["CPTCODE3"].ToString();
                }
                if (historyReader["SURGICALMANAGEMENT"].ToString().Length < 1)
                {
                    TRPLT3.Visible = false;
                }
                else
                {
                    LBLSURGICALMANAGEMENT.Text = historyReader["SURGICALMANAGEMENT"].ToString();
                    LBLCPTCODE4.Text = historyReader["CPTCODE4"].ToString();
                }

                if (historyReader["PROPOSEDOTHERS"].ToString().Length < 1)
                {
                    TRPLT4.Visible = false;
                }
                else
                {
                    LBLPROPOSEDOTHERS.Text = historyReader["PROPOSEDOTHERS"].ToString();
                    LBLCPTCODE5.Text = historyReader["CPTCODE5"].ToString();
                }
                //maternity
                if (historyReader["pr_sex"].ToString().ToLower() == "male")
                {
                    TABLEMaternity.Visible = false;
                }
                else
                {
                    if ((historyReader["G"].ToString().Length < 1) && (historyReader["P"].ToString().Length < 1) && (historyReader["L"].ToString().Length < 1) && (historyReader["A"].ToString().Length < 1) && (historyReader["LMP"].ToString().Length < 1) && (historyReader["EDD"].ToString().Length < 1) && (historyReader["EXPECTED"].ToString().Length < 1))
                    {
                        TABLEMaternity.Visible = false;
                    }
                    else
                    {
                        LBLG.Text = historyReader["G"].ToString();
                        LBLP.Text = historyReader["P"].ToString();
                        LBLL.Text = historyReader["L"].ToString();
                        LBLA.Text = historyReader["A"].ToString();
                        LBLLMP.Text = historyReader["LMP"].ToString();
                        LBLEDD.Text = historyReader["EDD"].ToString();
                        LBLEXPECTED.Text = historyReader["EXPECTED"].ToString();
                    }
                }
                lblauthtime.Text = historyReader["AUTHORIZEDTIME1"].ToString();
                lbladate.Text = historyReader["adate"].ToString();
                lblddate.Text = historyReader["ddate"].ToString();
                lblFollowupDate.Text = historyReader["followupdate"].ToString();
                lbldurstay.Text = historyReader["durstay"].ToString();
                string[] roomtype = historyReader["roomtype"].ToString().Split('|');
                string room = "";
                if (roomtype.Length == 3)
                {
                    if (roomtype[0] != null)
                    {
                        room = roomtype[0];
                    }
                    if (roomtype[1] != null)
                    {
                        if (roomtype[1].Length > 0)
                        {
                            room = room + ", Room No:" + roomtype[1];
                        }
                    }
                    if (roomtype[2] != null)
                    {
                        if (roomtype[2].Length > 0)
                        {
                            room = room + " and Bed No:" + roomtype[2];
                        }
                    }
                }
                else
                {
                    room = historyReader["roomtype"].ToString();
                }
                lblrtype.Text = room;
                lblmedicine.Text = historyReader["medicine"].ToString();
                lblexpen.Text = historyReader["serexpencies"].ToString();
                lbldoctor.Text = historyReader["treatdoctor"].ToString();
                lblDocDesign.Text = historyReader["treatdoctor_design"].ToString();
                lbldphone.Text = historyReader["docphnno"].ToString();
                lbldoctor2.Text = historyReader["treatdoctor2"].ToString();
                lblDocDesign2.Text = historyReader["treatdoctor_design2"].ToString();
                lblregistrationno2.Text = historyReader["DOCREGNO2"].ToString();
                lbldphone2.Text = historyReader["docphnno2"].ToString();

                lbldoctor3.Text = historyReader["treatdoctor3"].ToString();
                lblDocDesign3.Text = historyReader["treatdoctor_design3"].ToString();
                lblregistrationno3.Text = historyReader["DOCREGNO3"].ToString();
                lbldphone3.Text = historyReader["docphnno3"].ToString();
                //lbldfee.Text = historyReader["docfees"].ToString();
                lblicharge.Text = historyReader["invcharges"].ToString();
                lnkCommteAppFile.Text = historyReader["CommiteAppFile"].ToString();
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    TR_CommteAppFile.Visible = true;
                }
                lbltcost.Text = historyReader["treatmentcost"].ToString();
                lblcinwords.Text = historyReader["TCInwords"].ToString();
                lblreqtypeh.Text = historyReader["hosprequest"].ToString();
                lblhosinfoothers.Text = historyReader["others"].ToString();
                lblregistrationno.Text = historyReader["patientid"].ToString();
                lblcaseSheet.Text = historyReader["casesheet"].ToString();
                lblrrent.Text = historyReader["roomrent"].ToString();
                lbluptime.Text = historyReader["datetime1"].ToString();

                //Added by Nithya on 26/6/2019 - Draft Submit Time
                if (userrole.ToLower() != "viewer" && userrole.ToLower() != "preauthorizer")
                {
                    lblDraftSubmitTimeHead.Visible = true;
                    lblDraftSubmitTime.Text = historyReader["DraftSubmit1"] != DBNull.Value ? historyReader["DraftSubmit1"].ToString() : string.Empty;
                }

                //Added by Nithya on 07-12-2018
                if (historyReader["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    lblFirstSubmitTime.Text = historyReader["FirstPreAuthSubmit1"].ToString();                    
                }
                if (historyReader["Verify_FirstPreAuthSubmit"] != null && historyReader["Verify_FirstPreAuthSubmit"].ToString().Equals("Y"))
                {
                    chkFirstSubmitTime.Checked = true;                   
                }
                chkFirstSubmitTime.Enabled = false;
                /////////////////

                LblICUCap.Text = historyReader["ICUCAP"].ToString();
                LblClaimno.Text = historyReader["CLAIMNO"].ToString();
                Lblfileno.Text = historyReader["TPA_FILENO"].ToString();

                lblImplantName.Text = historyReader["IMPLANTNAME"].ToString();
                // Last Part
                lblauthorisation.Text = historyReader["AUTHRIZATIONNO"].ToString();
                LBLstatus.Text = historyReader["PREAUTHSTATUS"].ToString();

                txtappamount.Text = historyReader["APPAMOUNT"].ToString();
                amountinwords.Text = historyReader["APPAMOUNTWORDS"].ToString();
                txtrrent.Text = historyReader["TPAROOMRENT"].ToString();
                txtdfee.Text = historyReader["TPADOCTORFEE"].ToString();
                txtothers.Text = historyReader["TPAOTHERS"].ToString();
                txtaremarks.Value = historyReader["REMARKS"].ToString();
                llblappname.Text = historyReader["APPROVEDBY"].ToString();

				//Added on 8/8/13 by Raj Sharma : Commettee Aprroval Amount for High end
                string cmtApr = string.Empty;
                string entitycode = Convert.ToString(Session["entitycode"]);
                cmtApr = objPreAuth.getCommeteeApprvd(refno, entitycode);
                if (cmtApr.Length > 0)
                {
                    lblCmtAprAmt.Visible = true;
                    lblCmmtApprAmnt.Visible = true;
                    lblCmmtApprAmnt.Text = historyReader["COMMTAPPAMOUNT"].ToString();
                }
                else
                {
                    lblCmtAprAmt.Visible = false;
                    lblCmmtApprAmnt.Visible = false;
                }
                //End
                //added on 17/06/2013 cancel upload file
                if (historyReader["HOSPREQUEST"].ToString().Equals("CANCEL"))
                {
                    Tr_cancelfile.Visible = true;
                    if (historyReader["CANCELLATIONTYPE"].ToString().Length > 3)
                    {
                        td_CancellationType.Visible = true;
                        LblCancellationType.Visible = true;
                        LblCancellationType.Text = historyReader["CANCELLATIONTYPE"].ToString();
                    }
                    if (historyReader["HospCancelFile"].ToString().Length > 3)
                    {
                        lnkCancelfile.Text = historyReader["HospCancelFile"].ToString();
                    }
                }
                //until here

                string tpa = Convert.ToString(Session["entitycode"]);
                if ((tpa.Contains("CGHS")) || (tpa.Contains("ECHS")))
                {
                    TDempId.Visible = false;
                    TDInscomp.Visible = false;
                    string[] RoomType = historyReader["ROOMTYPE"].ToString().Split('|');
                    string roomtyp = "";
                    if (RoomType.Length == 3)
                    {
                        if (RoomType[0] != null)
                        {
                            roomtyp = RoomType[0];
                        }
                        if (RoomType[1] != null)
                        {
                            roomtyp = roomtyp + ", Room No:" + RoomType[1];
                        }
                        if (RoomType[2] != null)
                        {
                            roomtyp = roomtyp + " and Bed No:" + RoomType[2];
                        }
                    }
                    else
                    {
                        roomtyp = historyReader["ROOMTYPE"].ToString();
                    }
                    lblrtype.Text = roomtyp;

                    TRCGHS1.Visible = true;
                    if (tpa.Contains("CGHS"))
                    {
                        LblTPAIdH.Text = "Patient CGHS ID";
                        LblTokenH.Text = "CGHS Token Card Validity";
                        LblDispClncsH.Text = "CGHS Dispensary";
                    }
                    else
                    {
                        LblTPAIdH.Text = "Patient ECHS ID";
                        LblTokenH.Text = "ECHS Token Card Validity";
                        LblDispClncsH.Text = "ECHS Polyclinics";
                    }
                    LblToken.Text = historyReader["TOKEN_VAL"].ToString();
                    LblAdvBy.Text = historyReader["ADVISEDBY"].ToString();
                    if (Cache["AllCGHSData"] == null)
                    {
                        objHelper.GetCGHSECHSData();
                    }
                    Dispdt = (DataTable)Cache["AllCGHSData"];
                    foreach (DataRow dr in Dispdt.Rows)
                    {
                        if (dr["CGHSCODE"].ToString().Equals(historyReader["DISP_CLINICS"].ToString()))
                        {
                            LblDispClncs.Text = dr["ADDRESS"].ToString();
                        }
                    }

                    dt1 = objPreAuth.GetPreauthValidation(refno, historyid);
                    if (dt1.Rows.Count > 0)
                    {
                        historyReader = dt1.Rows[0];
                        string vremarks = "";
                        vremarks = historyReader["VREMARKS"].ToString();
                        string[] severity = vremarks.Split(':');
                        string validatortime = "";
                        if (historyReader["VTIME"].ToString().Length > 5)
                        {
                            if ((severity[0].Trim().Equals("HIGH")) || (severity[0].Trim().Equals("MEDIUM")) || (severity[0].Trim().Equals("LOW")))
                            {
                                validatortime = "Severity: " + severity[0].Trim() + "; ";
                                string replacestr = severity[0].Trim() + ":";
                                vremarks = vremarks.Replace(replacestr, "");
                            }
                            LblValidatorTime.Text = validatortime + "Validated By " + historyReader["VID"].ToString() + " On Time: " + historyReader["VTIME"].ToString();
                        }
                        if (historyReader["ADMT_INTTIME"].ToString().Length > 5)
                        {
                            LblAdmitTime.Text = "Admit Initimation Time: " + historyReader["ADMT_INTTIME"].ToString();
                        }
                        if (vremarks.Length > 5)
                        {
                            TxtValidation.Text = vremarks;
                        }
                    }
                }
                else
                {
                    TRCGHS1.Visible = false;
                    LblTPAIdH.Text = "Patient T.P.A ID";
                }

                TPAhistoryDataTable = objPreAuth.GetTPAHistory(refno); ;
                HistoryGridView.DataSource = TPAhistoryDataTable;
                HistoryGridView.DataBind();
                FillReportGridView();
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (Dispdt != null) Dispdt.Dispose();
            if (dt1 != null) dt1.Dispose();
            if (TPAhistoryDataTable != null) TPAhistoryDataTable.Dispose();
        }
    }

    private void FillReportGridView()
    {
        DataTable dt = null;
        DataTable gridDt = null;
        try
        {
            string refno = Convert.ToString(decrefno);
            string userID = Convert.ToString(Session["userid"]);
            string historyid = Convert.ToString(dechistoryid);
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");
            dt = objPreAuth.FillReportGridView(refno, historyid);

            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                string[] FileUpload = new string[20];
                string[] remarksArr = new string[20];
                for (int i = 0; i < 20; i++)
                {
                    FileUpload[i] = Odr[i].ToString(); // buff.Substring(last + 1, (length - last) - 1);
                }
                for (int i = 20; i < 40; i++)
                {
                    remarksArr[i - 20] = Odr[i].ToString();
                }
                for (int i = 0; i < FileUpload.Length; i++)
                {
                    if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                    {
                        string[] tempArr =  { FileUpload[i], remarksArr[i] };
                        gridDt.LoadDataRow(tempArr, true);
                    }
                }
                GridViewShowUploadedFiles.DataSource = gridDt;
                GridViewShowUploadedFiles.DataBind();
				                FillReportVediosGridView(dt); //Added by Nithya on 28/3/2014 - upload video files
            }
        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    private void FillReportVediosGridView(DataTable dt)
    {
        //DataTable dt = null;
        DataTable gridDt = null;
        try
        {
            string refno = Convert.ToString(decrefno);
            string userID = Convert.ToString(Session["userid"]);
            string historyid = Convert.ToString(dechistoryid);
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedvediosfiles");
            gridDt.Columns.Add("remarks");
            //dt = objPreAuth.FillReportGridView(refno, historyid); //commented by Nithya on 28/3/2014 - upload video files

            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                string[] FileUpload = new string[5];
                string[] remarksArr = new string[5];
                int k = 0;
                int j = 0;

                for (int i = 40; i <= 44; i++)
                {
                    FileUpload[k] = Odr[i].ToString(); // buff.Substring(last + 1, (length - last) - 1);
                    k++;
                }
                for (int i = 45; i <= 49; i++)
                {
                    remarksArr[j] = Odr[i].ToString();
                    j++;
                }
                for (int i = 0; i < FileUpload.Length; i++)
                {
                    if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                    {
                        string[] tempArr =  { FileUpload[i], remarksArr[i] };
                        gridDt.LoadDataRow(tempArr, true);
                    }
                }
                GridUploadVedio.DataSource = gridDt;
                GridUploadVedio.DataBind();
            }
        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    private string GetIncompName(string inscompcode)
    {
        DataTable entityDT = null;
        try
        {
            string inscompname = "";
            if (Application["InsCompName"] == null)
            {
                Application["InsCompName"] = objNewEntity.GetINSCompName();
            }
            entityDT = (DataTable)Application["InsCompName"];

            foreach (DataRow dr in entityDT.Rows)
            {
                if (dr[dr.Table.Columns[0]].ToString().Equals(inscompcode.Trim()))
                {
                    inscompname = dr[dr.Table.Columns[1]].ToString();
                    break;
                }
            }
            return inscompname;
        }
        finally
        {
            if (entityDT != null) entityDT.Dispose();
        }
    }

    private void Download_Click()
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    private void Downloadvedios_Click()
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridUploadVedio.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + GridUploadVedio.SelectedRow.Cells[0].Text);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    private void ManageControlVisible()
    {
        //TR_employee.Visible = false;
        lblcardholder.Text = "	Family Head Name";
        TD_Empid.Visible = false;
        //lblemployer.Text = "";
        TDempId.Visible = false;
        TR_ConsultDrChg.Visible = false;
        TR_DutyDrChg.Visible = false;
        Tr_RoomChg.Visible = false;

        TR_medicineChg.Visible = false;
        TR_SurgeonChg.Visible = false;
        TR_AnethesiaChg.Visible = false;
        TR_ImplantName.Visible = false;

        TR_ConSumeChg.Visible = false;
        TR_BedSideChg.Visible = false;
    }
    
    private void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }

    }
#endregion
}
