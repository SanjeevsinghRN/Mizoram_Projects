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
using System.Text;

public partial class LabSync_HospitalEmpanelmentInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    ManageAffBAL objManageAffBAL = null;
    PowerEntityViewBO objPowerEntityViewBO = null;
    NewEntityBAL objNewEntityBAL = null;

    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            objHelperBAL = new HelperBAL();
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            DataTable dt = new DataTable();
            divmessage.Attributes.Remove("class");
            Lblmsg.Text = "";
            try
            {
                if (!IsPostBack)
                {
                    CheckAutoAffliation();
                    string userRole = Convert.ToString(Session["userrole"]).Trim();
                    ViewState["btntype"] = "pageload";

                    //added by Nithya on 23-10-2013
                    if (userRole.Contains("Empanel-Viewer"))
                    {
                        BtnProcessed.Visible = false;
                        BtnUnProcessed.Visible = false;                     
                        BtnACCCERTIFÌCATIONS.Visible = false;
                        BtnFUNCTIONARIES.Visible = false;
                        BtnSPECWISEINFDETAILS.Visible = false;
                        BtnCATEGWISEBEDINFRAST.Visible = false;
                        BtnCRITICALFACILITIESDETAILS.Visible = false;
                        BtnEQUIPMENTDETAILS.Visible = false;
                        BtnEMPANELSTAFFDETAILS.Visible = false;
                        BtnEMPANELSPECIALISTSDETAIL.Visible = false;

                        BtnExcel.Text = "Download MIS";

                        GridEntity.Columns[14].Visible = false;
                        GridEntity.Columns[15].Visible = false;
                    }

                    string EntityCode = Convert.ToString(Session["entitycode"]).Trim();
                    //if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Admin") || userRole.Contains("Empanel-Approver"))
                    {
                        DdlCity.Items.AddRange(objHelperBAL.GetCity());
                        GetDistrict(EntityCode);
                        //DdlSpeciality.Items.AddRange(objHelperBAL.GetMedicalSpeciality1());
                        dt = objHospitalEmpanelmentBAL.SelectMedicalSpeciality();
                        if (dt.Rows.Count > 0)
                        {
                            DdlSpeciality.DataSource = dt;
                            DdlSpeciality.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                            DdlSpeciality.DataValueField = Convert.ToString(dt.Columns["SPECIALITYID"]);
                            DdlSpeciality.DataBind();
                        }
                        DdlSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));

                        //if (Application["EntityNames"] == null)
                        //{
                        //    Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
                        //}
                        string cachkey = "EmpanelmentProviders";
                        if (Cache["cachkey"] == null)
                        {
                            objHelperBAL.EmpanelmentProviders();
                        }
                        DataTable hospDT = (DataTable)(Cache[cachkey]);
                        DdlHospType.DataSource = hospDT;
                        DdlHospType.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                        DdlHospType.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                        DdlHospType.DataBind();

                        DdlHospType.Items.Insert(0, new ListItem("Select Entity Type", "0"));
                        if (hospDT != null)
                            hospDT.Dispose();

                    }
                    //added by Nithya on 23-10-2013
                    if (userRole.Contains("Empanel-Viewer"))
                    {
                        ViewState["selectQuery"] = @" and A.PROVIDER_STATUS!='DRAFT'";
                        ViewState["selectQuery1"] = @" and R1.PROVIDER_STATUS!='DRAFT'";
                    }
                    else if (userRole.Contains("Empanel-Validator"))
                    {
                        ViewState["selectQuery"] = @" and A.PROVIDER_SUBMIT_TIME !='' and A.PROVIDER_STATUS!='DRAFT' and A.VALIDATOR_TIME  is null";
                        ViewState["selectQuery1"] = @" and R1.PROVIDER_SUBMIT_TIME !='' and R1.PROVIDER_STATUS!='DRAFT' and R1.VALIDATOR_TIME  is null";
                    }
                    else
                    {
                        ViewState["selectQuery"] = @" and VALIDATOR_STATUS='VALIDATED'and APPROVE_STATUS is null ";
                        ViewState["selectQuery1"] = @" and R1.VALIDATOR_STATUS='VALIDATED'and R1.APPROVE_STATUS is null ";
                    }
                    FillEmplementGrid();

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        divmessage.Attributes.Add("class", "alert alert-success");
                        Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }
                }
            }
            catch (HttpException ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            }
            finally
            {
                if (dt != null)
                {
                    dt.Dispose();
                }
            }
        }
    }

    protected void GridEntity_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        Lblmsg.Text = "";
        ViewState["btntype"] = "search";
        try
        {
            CheckAutoAffliation();

            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                ViewState["selectQuery"] = @" AND A.PROVIDER_STATUS!='DRAFT'";
                ViewState["selectQuery1"] = @" AND R1.PROVIDER_STATUS!='DRAFT'";
                FillEmplementGrid();
            }
            else
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }

        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }

    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        Lblmsg.Text = "";
        ViewState["btntype"] = "unprocessed";
        string userRole = Convert.ToString(Session["userrole"]);
        try
        {
            CheckAutoAffliation();

            if (userRole.Contains("Empanel-Validator") || userRole.Contains("Empanel-Viewer"))//added by Nithya on 23-10-2013
            {
                //ViewState["selectQuery"] = @" and PROVIDER_STATUS='SUBMITTED' and VALIDATOR_STATUS is null Order By PROVIDER_SUBMIT_TIME asc";
                ViewState["selectQuery"] = @" and A.PROVIDER_SUBMIT_TIME !='' and A.PROVIDER_STATUS!='DRAFT' and A.VALIDATOR_TIME  is null";
                ViewState["selectQuery1"] = @" and R1.PROVIDER_SUBMIT_TIME !='' and R1.PROVIDER_STATUS!='DRAFT' and R1.VALIDATOR_TIME  is null";
            }
            else
            {
                ViewState["selectQuery"] = @" and A.VALIDATOR_STATUS='VALIDATED' and A.APPROVE_TIME  is null ";
                ViewState["selectQuery1"] = @" and R1.VALIDATOR_STATUS='VALIDATED' and R1.APPROVE_TIME  is null ";
            }
            FillEmplementGrid();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        Lblmsg.Text = "";
        ViewState["btntype"] = "processed";
        string userRole = Convert.ToString(Session["userrole"]);
        try
        {
            CheckAutoAffliation();

            if (userRole.Contains("Empanel-Validator") || userRole.Contains("Empanel-Viewer"))//added by Nithya on 23-10-2013
            {
                ViewState["selectQuery"] = @" and A.PROVIDER_SUBMIT_TIME !='' and A.VALIDATOR_TIME  is not null ";
                ViewState["selectQuery1"] = @" and R1.PROVIDER_SUBMIT_TIME !='' and R1.VALIDATOR_TIME  is not null ";
            }
            else
            {
                ViewState["selectQuery"] = @" and A.APPROVE_TIME is not null ";
                ViewState["selectQuery1"] = @" and R1.APPROVE_TIME is not null ";
            }
            FillEmplementGrid();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnAll_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        Lblmsg.Text = "";
        ViewState["btntype"] = "all";
        string userRole = Convert.ToString(Session["userrole"]);
        try
        {
            CheckAutoAffliation();

            if (userRole.Contains("Empanel-Validator") || userRole.Contains("Empanel-Viewer"))//added by Nithya on 23-10-2013
            {
                ViewState["selectQuery"] = @" and A.PROVIDER_STATUS!='DRAFT'";
                ViewState["selectQuery1"] = @" and R1.PROVIDER_STATUS!='DRAFT'";
            }
            else
            {
                ViewState["selectQuery"] = @" and A.PROVIDER_STATUS!='DRAFT' and A.VALIDATOR_STATUS='VALIDATED'";
                ViewState["selectQuery1"] = @" and R1.PROVIDER_STATUS!='DRAFT' and R1.VALIDATOR_STATUS='VALIDATED'";
            }
            FillEmplementGrid();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnDraft_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        Lblmsg.Text = "";
        ViewState["btntype"] = "draft";
        try
        {
            ViewState["selectQuery"] = @" and PROVIDER_STATUS='DRAFT'";
            ViewState["selectQuery1"] = @" and R1.PROVIDER_STATUS='DRAFT'";
            FillEmplementGrid();
            GridEntity.Columns[17].Visible = false;
            GridEntity.Columns[18].Visible = false;
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
       
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentInbox";
            if (Cache[Cachekey] == null)
            {
                FillEmplementGrid();
            } 
            oDt1 = (DataTable)Cache[Cachekey]; 
            oDt = oDt1.Copy();

            oDt.Columns["REFNO"].ColumnName = "Ref ID.";
            oDt.Columns.Remove("PAYER_CODE");
            oDt.Columns["PROVIDER_ENTITY_NAME"].ColumnName = "PROVIDER_ENTITY_NAME.";
            oDt.Columns["PROVIDER_TYPE"].ColumnName = "Entity Type.";
            oDt.Columns["CITY"].ColumnName = "Location/City.";
            oDt.Columns["DISTRICT"].ColumnName = "District.";
            oDt.Columns["APPLICANT_NAME"].ColumnName = "Applicant.";
            oDt.Columns["APPLICANT_MOBILE_NO"].ColumnName = "Applicant Mobile.";
            oDt.Columns["APPLICANT_EMAIL_ID"].ColumnName = "Applicant Email.";
            oDt.Columns["MD_NAME"].ColumnName = "CEO/MD Name.";
            oDt.Columns["MD_EMAIL"].ColumnName = "CEO/MD Email.";
            oDt.Columns["MD_MOBILE"].ColumnName = "CEO/MD Mobile.";
            oDt.Columns["MD_FAX"].ColumnName = "CEO/MD Fax No.";
            
            //Added By Nithya on 23-10-2013
            /*oDt.Columns["REGISTRATION_NO"].ColumnName = "Registration No.";
            oDt.Columns["REGISTRATION_DATE"].ColumnName = "Registration Date";
            oDt.Columns["EXPIRY_DATE"].ColumnName = "Expiry Date";*/
            oDt.Columns.Remove("REGISTRATION_NO");
            oDt.Columns.Remove("REGISTRATION_DATE");
            oDt.Columns.Remove("EXPIRY_DATE");

            oDt.Columns["PAN_NO"].ColumnName = "PAN No.";
            oDt.Columns["PROVIDER_BED_STRENGTH"].ColumnName = "Provider/Hospital Bed Strength";
            oDt.Columns["GENERAL_WARD_BEDS"].ColumnName = "General Ward Beds (Total)";
            oDt.Columns["NO_OF_BEDS_MALE"].ColumnName = "No. of Beds (Male)";
            oDt.Columns["NO_OF_BEDS_FEMALE"].ColumnName = "No. of Beds (Female)";
            oDt.Columns["GENERAL_WARD_THEATRES_NO"].ColumnName = "General Ward Theatres No.";
            oDt.Columns["ICU_FACILITY_NO_BEDS"].ColumnName = "ICU facility (No. of beds)";
            oDt.Columns["POST_OP_FACILITY_NO_BEDS"].ColumnName = "Post-op facility(No. of beds)";
            oDt.Columns["STEP_DOWN_FACILITY_NO_BEDS"].ColumnName = "Step-down facility(No. of beds)";
           
            //Added by Nithya on 23-10-2013
            //oDt.Columns["VALIDATOR_STATUS"].ColumnName = "Validation Status.";
            //oDt.Columns["APPROVE_STATUS"].ColumnName = "Authorization Status.";
            oDt.Columns.Remove("VALIDATOR_STATUS");
            oDt.Columns.Remove("APPROVE_STATUS");
            oDt.Columns.Remove("LASTMODIFIEDDATE1");
            oDt.Columns.Remove("HID");
            if (oDt.Columns.Contains("HID1"))
            {
                oDt.Columns.Remove("HID1");
            }
            if (oDt.Columns.Contains("REFNO1"))
            {
                oDt.Columns.Remove("REFNO1");
            }
            if (oDt.Columns.Contains("SPECIALITYNAME"))
            {
                oDt.Columns.Remove("SPECIALITYNAME");
            }
            oDt.Columns.Remove("APPROVE_TIME");
            oDt.Columns.Remove("VALIDATOR_TIME");
            oDt.Columns.Remove("PROVIDER_SUBMIT_TIME");
            if (oDt.Columns.Contains("IS_ACTIVE"))
            {
                oDt.Columns.Remove("IS_ACTIVE");
            }
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnExpanded_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            //if (Cache[Cachekey] == null)
            //{
                FillEmpanelmentMISExcel();
            //}

            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[0];
            oDt = oDt1.Copy();

            oDt.Columns["REFNO"].ColumnName = "Ref ID.";
            oDt.Columns.Remove("PAYER_CODE");
            oDt.Columns["PROVIDER_ENTITY_NAME"].ColumnName = "PROVIDER_ENTITY_NAME.";
            oDt.Columns["PROVIDER_TYPE"].ColumnName = "Entity Type.";
            oDt.Columns["CITY"].ColumnName = "Location/City.";
            oDt.Columns["DISTRICT"].ColumnName = "District.";
            oDt.Columns["APPLICANT_NAME"].ColumnName = "Applicant.";
            oDt.Columns["APPLICANT_MOBILE_NO"].ColumnName = "Applicant Mobile.";
            oDt.Columns["APPLICANT_EMAIL_ID"].ColumnName = "Applicant Email.";
            oDt.Columns["MD_NAME"].ColumnName = "CEO/MD Name.";
            oDt.Columns["MD_EMAIL"].ColumnName = "CEO/MD Email.";
            oDt.Columns["MD_MOBILE"].ColumnName = "CEO/MD Mobile.";
            oDt.Columns["MD_FAX"].ColumnName = "CEO/MD Fax No.";
            
            //Added by Nithya on 23-10-2013
            /*oDt.Columns["REGISTRATION_NO"].ColumnName = "Registration No.";
            oDt.Columns["REGISTRATION_DATE"].ColumnName = "Registration Date";
            oDt.Columns["EXPIRY_DATE"].ColumnName = "Expiry Date";*/
            oDt.Columns.Remove("REGISTRATION_NO");
            oDt.Columns.Remove("REGISTRATION_DATE");
            oDt.Columns.Remove("EXPIRY_DATE");
            
            oDt.Columns["PAN_NO"].ColumnName = "PAN No.";
            oDt.Columns["PROVIDER_BED_STRENGTH"].ColumnName = "Provider/Hospital Bed Strength";
            oDt.Columns["GENERAL_WARD_BEDS"].ColumnName = "General Ward Beds (Total)";
            oDt.Columns["NO_OF_BEDS_MALE"].ColumnName = "No. of Beds (Male)";
            oDt.Columns["NO_OF_BEDS_FEMALE"].ColumnName = "No. of Beds (Female)";
            oDt.Columns["GENERAL_WARD_THEATRES_NO"].ColumnName = "General Ward Theatres No.";
            oDt.Columns["ICU_FACILITY_NO_BEDS"].ColumnName = "ICU facility (No. of beds)";
            oDt.Columns["POST_OP_FACILITY_NO_BEDS"].ColumnName = "Post-op facility(No. of beds)";
            oDt.Columns["STEP_DOWN_FACILITY_NO_BEDS"].ColumnName = "Step-down facility(No. of beds)";
            
            //Added by Nithya on 23-10-2013
            /*oDt.Columns["VALIDATOR_STATUS"].ColumnName = "Validation Status.";
            oDt.Columns["APPROVE_STATUS"].ColumnName = "Authorization Status.";*/
            oDt.Columns.Remove("VALIDATOR_STATUS");
            oDt.Columns.Remove("APPROVE_STATUS");
            
            oDt.Columns.Remove("HID");
            if (oDt.Columns.Contains("HID1"))
            {
                oDt.Columns.Remove("HID1");
            }
            if (oDt.Columns.Contains("REFNO1"))
            {
                oDt.Columns.Remove("REFNO1");
            }
            if (oDt.Columns.Contains("SPECIALITYNAME"))
            {
                oDt.Columns.Remove("SPECIALITYNAME");
            }
            oDt.Columns.Remove("APPROVE_TIME");
            oDt.Columns.Remove("VALIDATOR_TIME");
            //oDt.Columns.Remove("PROVIDER_SUBMIT_TIME");
            if (oDt.Columns.Contains("IS_ACTIVE"))
            {
                oDt.Columns.Remove("IS_ACTIVE");
            }

            //Added by Nithya on 23-10-2013
            oDt.Columns.Remove("REGISTRATION_DOC");
            oDt.Columns.Remove("DECLERATION_FORM");
            oDt.Columns.Remove("HOSPITAL_PHOTO");
            oDt.Columns.Remove("FATHER_PROMOTER_NAME");
            oDt.Columns.Remove("DATE_OF_INCORPORATION");
            oDt.Columns.Remove("TAX_EXEMPT");
            oDt.Columns.Remove("TDS_PERCENT");
            oDt.Columns.Remove("EXEMPT_FROM_DATE");
            oDt.Columns.Remove("EXEMPT_TO_DATE");
            oDt.Columns.Remove("TAX_EXEMPT_REASON");
            oDt.Columns.Remove("SERVICE_TAX_REG_FROM");
            oDt.Columns.Remove("SERVICE_TAX_REG_TO");
            oDt.Columns.Remove("TAX_EXEMPT_CERT");
            oDt.Columns.Remove("TAN_CERTIFICATE");
            oDt.Columns.Remove("SERVICE_TAX_CERT");
            oDt.Columns.Remove("PATHOLOGY_BIOCHEMISTRY");
            oDt.Columns.Remove("ECG");
            oDt.Columns.Remove("XRAY");
            oDt.Columns.Remove("ADVANCED_DIAG_FACILITY_AVAIL");
            oDt.Columns.Remove("ADVANCED_DIAG_FACILITY_DETAIL");
            oDt.Columns.Remove("ADVANCED_DIAG_FACILITY_DOC");
            oDt.Columns.Remove("TIEDUP_FACILITY");
            oDt.Columns.Remove("DIST_OF_TIEDUP_FACILITY");
            oDt.Columns.Remove("MOU_DOCUMENT");
            oDt.Columns.Remove("ROUND_CLOCK_ANES_FAC_AVAIL");
            oDt.Columns.Remove("ANESTHETIST");
            oDt.Columns.Remove("ANESTH_MOBILE");
            oDt.Columns.Remove("ANESTH_EMAIL");
            oDt.Columns.Remove("ANESTH_REGISTRATION_NO");
            oDt.Columns.Remove("ANESTH_QUALIFICATION");
            oDt.Columns.Remove("ANESTH_COLLEGE_UNIVERSITY");
            oDt.Columns.Remove("ANESTH_YEARS_OF_EXP");
            oDt.Columns.Remove("OUT_PATIENTS_CASES_CURR_YEAR");
            oDt.Columns.Remove("OUT_PATIENTS_CASES_PREV_YEAR");
            oDt.Columns.Remove("OUT_PATIENTS_CASES_TWO_YEARS_PAST");
            oDt.Columns.Remove("IN_PATIENTS_CASES_CURR_YEAR");
            oDt.Columns.Remove("IN_PATIENTS_CASES_PREV_YEAR");
            oDt.Columns.Remove("IN_PATIENTS_CASES_TWO_YEARS_PAST");
            oDt.Columns.Remove("DETAILS_FACULTY_FULL_TIME");
            oDt.Columns.Remove("FUTURE_EXPANSION_PLANS");
            oDt.Columns.Remove("SIGNED_SELALED_PACK_RATE_LIST");
            oDt.Columns.Remove("SIGNED_SELALED_PACK_RATE_LIST_REMARKS");
            oDt.Columns.Remove("CREATED_BY");
            oDt.Columns.Remove("VALIDATOR_REMARKS");
            oDt.Columns.Remove("APPROVE_REMARKS");
            oDt.Columns.Remove("SIGNED_SEALED_LATTER");


            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void GridEntity_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentInbox";
            if (Cache[Cachekey] == null)
            {
                FillEmplementGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GridEntity.PageIndex = e.NewPageIndex;
            GridEntity.DataSource = dt;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Boolean available = true;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        if (!IsCallback)
        {
            string refno = "";
            string Hid = "";
            string cur_status = string.Empty;
            string hospcode = string.Empty;
            string tpacode = string.Empty;

            DataTable dt = null;
            DataTable dtTable = null;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    string btntpe = Convert.ToString(ViewState["btntype"]);
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    LinkButton ImgSpl = (LinkButton)e.Row.FindControl("lnkSpecialities");
                    ImgSpl.CommandArgument = e.Row.RowIndex.ToString();
                    HyperLink hplink = (HyperLink)e.Row.Cells[1].Controls[0];
                    refno = hplink.Text;
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    string pstatus = Convert.ToString(GridEntity.DataKeys[e.Row.RowIndex].Values[1]);
                    string isactive = Convert.ToString(GridEntity.DataKeys[e.Row.RowIndex].Values["IS_ACTIVE"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[0].Controls[1];
                    string cachkey = "HospEMPANEL_" + refno + userrole;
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
                    if (btntpe.Contains("draft"))
                    {
                        hplink.NavigateUrl = "";
                        lnkUnLock.Visible = false;
                    }
                    if (pstatus.Equals("DRAFT"))
                    {
                        hplink.NavigateUrl = "";
                    }

                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl);

                    //LinkButton link1 = (LinkButton)e.Row.Cells[17].Controls[0];
                    LinkButton link2 = (LinkButton)e.Row.Cells[18].Controls[0];
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    cur_status = e.Row.Cells[16].Text.ToString();
                    if (cur_status == "APPROVED")
                    {
                        //Boolean boolIsAuto = objHospitalEmpanelmentBAL.GetAutoAffiliation(entitycode);
                        //if (boolIsAuto==false)
                        //{
                        //    dt = new DataTable();
                        //    dt = objHospitalEmpanelmentBAL.GetAllPayerEmpanalmentStatus(refno);
                        //    if (dt.Rows.Count > 0)
                        //    {
                        //        DataRow[] drStatusApp = dt.Select("PAYER_STATUS='APPROVED'");
                        //        //if (drStatusApp.Length == 1)
                        //        //{
                        //        //    link1.Visible = true;
                        //        //}
                        //        //else
                        //        //{
                        //        //    link1.Visible = false;
                        //        //}
                        //    }
                        //}
                        if (isactive.Equals("1") || isactive.Equals("True"))
                        {
                            // link1.Visible = false;
                            link2.Text = "UnAffiliate";
                        }
                        else
                        {
                            link2.Text = "Affiliate";
                        }
                        //dtTable = new DataTable();
                        //dtTable = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
                        //if (dtTable.Rows.Count > 0)
                        //{
                        //    hospcode = dtTable.Rows[0]["PROVIDER_CODE"].ToString();
                        //    tpacode = dtTable.Rows[0]["PAYER_CODE"].ToString();
                        //    available = objHospitalEmpanelmentBAL.EntityAffiliationAvailability(hospcode, tpacode);
                        //}
                        //if (available)
                        //{
                        //    link2.Text = "UnAffiliate";
                        //}
                    }
                    else
                    {
                        //link1.Visible = false;
                        link2.Visible = false;
                    }
                }
            }
            catch (HttpException ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            }
        }
    }

    protected void GridEntity_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;

        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string type = e.CommandName.ToString().Trim();
            string hospcode = string.Empty;
            string tpacode = string.Empty;
            string refno = string.Empty;
            string entityname = string.Empty;
            int index = 0;


            if (type.Equals("UnLock"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                refno = GridEntity.DataKeys[index].Values["refno"].ToString();
                string cachkey = "HospEMPANEL_" + refno + userrole;
                Cache.Remove(cachkey);
                divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = "Empanelment for Ref No: " + refno + " has been Unlocked.";
                FillEmplementGrid();
            }
            else if (type.Equals("Speciality"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GridEntity.Rows[index];
                HyperLink hplink = (HyperLink)row.Cells[1].Controls[0];
                refno = hplink.Text;
                lblrefno.Text = refno;
                string Approverspl = GridEntity.Rows[index].Cells[15].Text;
                string Hid = GridEntity.DataKeys[index]["HID"].ToString();
                dt = objHospitalEmpanelmentBAL.GetSpecialityList(refno, Hid);
                Label ImgSpl = (Label)divPopUp.FindControl("LblrefSpl");
                if (dt.Rows.Count > 0)
                {
                    GvSpec.DataSource = dt;
                    GvSpec.DataBind();
                    ImgSpl.Text = "";
                }
                else
                {
                    GvSpec.DataSource = "";
                    GvSpec.DataBind();
                    ImgSpl.Text = "No Specialities";
                }
                ModalPopupExtender1.Show();
            }

            //else if (type.Equals("CreateEntity"))
            //{
            //    //index = Convert.ToInt32(e.CommandArgument);
            //    //refno = GridEntity.DataKeys[index].Values["refno"].ToString();
            //    //CreateEntityAffiliation(refno);
            //    //LinkButton hlinkCreateEntity = (LinkButton)GridEntity.Rows[index].Cells[17].Controls[0];
            //    //hlinkCreateEntity.Visible = false;
            //}
            else if (type.Equals("AffiliationEntity"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                refno = GridEntity.DataKeys[index].Values["refno"].ToString();
                GridViewRow row = GridEntity.Rows[index];
                entityname = row.Cells[2].Text;
                LinkButton hlinkAff = (LinkButton)row.Cells[18].Controls[0];
                if (hlinkAff.Text.Equals("Affiliate"))
                {
                    EntityAffliation(refno);
                    divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = entityname + " Affiliated With " + Convert.ToString(Session["entityname"]);
                    hlinkAff.Text = "UnAffiliate";

                }
                else
                {
                    dt = new DataTable();
                    dt = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
                    hospcode = dt.Rows[0]["PROVIDER_CODE"].ToString();
                    tpacode = dt.Rows[0]["PAYER_CODE"].ToString();
                    UnAffiliateEntity(hospcode, tpacode, refno, entitytype);
                    divmessage.Attributes.Add("class", "alert alert-success"); Lblmsg.Text = entityname + " UnAffiliated With " + Convert.ToString(Session["entityname"]);
                    hlinkAff.Text = "Affiliate";
                }
            }
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnACCCERTIFÌCATIONS_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[1];
            oDt = oDt1.Copy();
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }

    }

    protected void BtnFUNCTIONARIES_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[2];
            oDt = oDt1.Copy();
            oDt.Columns["MASTER_TYPE_DATA"].ColumnName = "FUNCTIONARY TYPE";
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnSPECWISEINFDETAILS_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[3];
            oDt = oDt1.Copy();
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnCATEGWISEBEDINFRAST_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[4];
            oDt = oDt1.Copy();
            oDt.Columns["MASTER_TYPE_DATA"].ColumnName = "CATEGORY";
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnCRITICALFACILITIESDETAILS_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[5];
            oDt = oDt1.Copy();
            oDt.Columns["MASTER_TYPE_DATA"].ColumnName = "DIAGNOSTICS/CRITICAL FACILITIES";
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }

    }

    protected void BtnEQUIPMENTDETAILS_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[6];
            oDt = oDt1.Copy();
            oDt.Columns["MASTER_TYPE_DATA"].ColumnName = "EQUIPMENT TYPE";
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnEMPANELSTAFFDETAILS_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[7];
            oDt = oDt1.Copy();
            oDt.Columns.Remove("HID");
            oDt.Columns["DEPARTMENTID"].ColumnName = "DEPARTMENT";
            oDt.Columns.Remove("CREATED_ON");
            oDt.Columns["CREATED_ON1"].ColumnName = "CREATED_ON";
             oDt.Columns.Remove("STAFFID");
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnEMPANELSPECIALISTSDETAIL_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;
        DataSet ds = null;
        //ViewState["btntype"] = "excel";
        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            if (Cache[Cachekey] == null)
            {
                FillEmpanelmentMISExcel();
            }
            ds = (DataSet)Cache[Cachekey];
            oDt1 = ds.Tables[8];
            oDt = oDt1.Copy();
            oDt.Columns.Remove("HID");
            oDt.Columns.Remove("SPECIALITY_ID");
            oDt.Columns.Remove("SPECIALIST_ID");
            oDt.Columns.Remove("CREATED_ON");
            oDt.Columns["CREATED_ON1"].ColumnName = "CREATED_ON";
            //oDt.Columns["DEPARTMENTID"].ColumnName = "DEPARTMENT";
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = ex.ToString();

        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void GetDistrict(string EntityCode)
    {
        DataTable DistrictDt = null;
        try
        {
            objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
            DistrictDt = new DataTable();
            DistrictDt = objEntityMemberDistrictBAL.GetEntityDistrict(EntityCode);
            DdlDistrict.DataSource = DistrictDt;
            DdlDistrict.DataTextField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataValueField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataBind();
            DdlDistrict.Items.Insert(0, new ListItem("Select District", "0"));
        }
        finally
        {
            if (DistrictDt != null)
            {
                DistrictDt.Dispose();
            }
            objEntityMemberDistrictBAL = null;
        }
    }

    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentInbox";
            if (Cache[Cachekey] == null)
            {
                FillEmplementGrid();
            }
            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridEntity.DataSource = dv;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }

    private void FillEmplementGrid()
    {
        DataTable dt = null;
        string city = "";
        string District = "";
        string Speciality = "";
        string HospType = "";
        string SerachQuries = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string btntype = Convert.ToString(ViewState["btntype"]);
        string userRole = Convert.ToString(Session["userrole"]);
        string condition1 = "";
        if (btntype != "search")
        {
            condition1 = Convert.ToString(ViewState["selectQuery"]).Trim();
        }
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            if (DdlCity.SelectedIndex > 0)
            {
                city = DdlCity.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DdlSpeciality.SelectedIndex > 0)
            {
                Speciality = DdlSpeciality.SelectedItem.Text.Trim();
            }
            if (DdlHospType.SelectedIndex > 0)
            {
                HospType = DdlHospType.SelectedItem.Text.Trim();
            }
            if (btntype == "search")
            {
                if (Textsearch.Text.Length > 2)
                {
                    SerachQuries = Textsearch.Text.Trim();
                }
            }
            dt = objHospitalEmpanelmentBAL.FillEmpanelmentGrid(city, District, Speciality, HospType, SerachQuries, entitycode, condition1, userRole, btntype);
            if (dt.Rows.Count < 1)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There Is no Item To Show";
            }
            GridEntity.DataSource = dt;
            GridEntity.DataBind();
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentInbox";
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                sb.Append("<tr style='background-color:#e0e4ee'>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    private void CreateEntityAffiliation(string refno)
    {
        bool isupdate = false;

        DataTable dt = null;
        DataTable dtTable = null;

        string userRole = "";
        string hospcode = string.Empty;
        string tpacode = string.Empty;
        string entitytype = string.Empty;
        string hid = string.Empty;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            objHelperBAL = new HelperBAL();
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            objManageAffBAL = new ManageAffBAL();
            objPowerEntityViewBO = new PowerEntityViewBO();

            //------------------------Entity and User Creation-----------------------
            if (Application["entitynames"] == null)
            {
                Application["entitynames"] = new ManageAffBAL().GetEntityNames();
            }

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
            if (dt.Rows.Count > 0)
            {
                hospcode = dt.Rows[0]["provider_code"].ToString();
                tpacode = dt.Rows[0]["payer_code"].ToString();
                hid = dt.Rows[0]["hid"].ToString();
            }
            DataTable hospDT = (DataTable)Application["entitynames"];

            DataRow[] dr = hospDT.Select("ENTITYTYPE_DISPLAY='HOSPITAL'");
            objPowerEntityViewBO.ENTITYTYPE = "";
            objPowerEntityViewBO.SUBENTITYTYPE = Convert.ToString(dr[0]["entitytype"]);
            objPowerEntityViewBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.GetEmpanelmentData(refno, hid);
            DataRow dRow = dtTable.Rows[0];

            objPowerEntityViewBO.ENTITYNAME = dRow["PROVIDER_ENTITY_NAME"].ToString();
            objPowerEntityViewBO.ADDRESS = dRow["ADDRESS"].ToString();
            objPowerEntityViewBO.LOC = dRow["CITY"].ToString();
            objPowerEntityViewBO.PINCODE = Convert.ToInt64(dRow["PINCODE"].ToString());

            objPowerEntityViewBO.STATE = dRow["STATE"].ToString();
            objPowerEntityViewBO.COUNTRY = dRow["COUNTRY"].ToString();
            objPowerEntityViewBO.PHONE1 = dRow["TELEPHONE"].ToString();
            objPowerEntityViewBO.MOBILE = dRow["MOBILE"].ToString();
            objPowerEntityViewBO.FAX = dRow["FAX"].ToString();
            objPowerEntityViewBO.EMAIL = dRow["EMAIL"].ToString();
            objPowerEntityViewBO.WEBADDRESS = dRow["WEB_ADDRESS"].ToString();
            objPowerEntityViewBO.Createdby = Convert.ToString(Session["userid"]);
            objPowerEntityViewBO.Creatorrole = Convert.ToString(Session["userrole"]);
            objPowerEntityViewBO.Industry = "";

            objPowerEntityViewBO.ENTITYCREATEDBY = Convert.ToString(Session["entitycode"]);
            string defaultrole = "Admin";
            userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("LabSync Power User"))
            {
                objPowerEntityViewBO.ENTITYTYPE = Convert.ToString(Session["entitytype"]);
                if (objPowerEntityViewBO.SUBENTITYTYPE.Equals("L"))
                {
                    defaultrole = "Lab Admin";
                }
                else if (objPowerEntityViewBO.SUBENTITYTYPE.Equals("V"))
                {
                    defaultrole = "Vendor Admin";
                }
            }
            else
            {
                objPowerEntityViewBO.ENTITYTYPE = Convert.ToString(dr[0]["ENTITYTYPE"]);
            }
            objPowerEntityViewBO.userrole = defaultrole;
            objPowerEntityViewBO.TANNO = dRow["TAN_NO"].ToString();
            objPowerEntityViewBO.PANNO = dRow["PAN_NO"].ToString();
            objPowerEntityViewBO.TAXREGNO = dRow["SERVICE_TAX_REG_NO"].ToString();
            objPowerEntityViewBO.ALTCONTACTNO = dRow["ALTERNATE_CONTACT_NO"].ToString();
            objPowerEntityViewBO.ALTADDRESS = dRow["ALTERNATE_COM_ADDRESS"].ToString();
            objPowerEntityViewBO.ALTEMAILID = dRow["ALTERNATE_EMAIL"].ToString();

            objPowerEntityViewBO.username = dRow["MD_NAME"].ToString();
            objPowerEntityViewBO.Userid = "Admim_" + tpacode + "_" + hospcode;
            objPowerEntityViewBO.SecQuestion = "";
            objPowerEntityViewBO.SecAnswer = "";
            objPowerEntityViewBO.usermobile = dRow["MD_MOBILE"].ToString();
            objPowerEntityViewBO.userPhone = dRow["TELEPHONE"].ToString();
            objPowerEntityViewBO.userFax = dRow["MD_FAX"].ToString();
            objPowerEntityViewBO.userEmail = dRow["MD_EMAIL"].ToString();
            string DefaultPasswd = "hsprint";
            objPowerEntityViewBO.Password = objHelperBAL.EncryptPassword(DefaultPasswd);

            objHospitalEmpanelmentBAL.Create_NewEntityWithLogin(refno, objPowerEntityViewBO);
            isupdate = true;

            if (isupdate)
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    switch (objPowerEntityViewBO.SUBENTITYTYPE)
                    {
                        case "L":
                            objNewEntityBAL.GetALLLabsyncLabs();
                            break;
                        case "V":
                            objNewEntityBAL.GetALLLabsyncVendor();
                            break;
                    }
                }
                else
                {
                    switch (objPowerEntityViewBO.ENTITYTYPE)
                    {
                        case "H":
                            Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
                            break;
                        case "T":
                            Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
                            break;
                        case "I":
                            Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
                            break;
                        case "D":
                            Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs();
                            break;
                        case "C":
                            Application["AllCorporate"] = objNewEntityBAL.GetALLCorporate();
                            break;
                        case "P":
                            Application["AllPHARMACY"] = objNewEntityBAL.GetALLPharmacy();
                            break;
                        case "B":
                            Application["AllBloodbank"] = objNewEntityBAL.GetALLBloodBank();
                            break;
                    }
                }
                string cachkey = Session.SessionID + "_PowerEntityIbx";
                Cache.Remove(cachkey);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void EntityAffliation(string refno)
    {
        DataTable dt = null;
        string entitytype = Convert.ToString(Session["entitytype"]);
        string hospcode = string.Empty;
        string tpacode = string.Empty;

        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
            if (dt.Rows.Count > 0)
            {
                hospcode = dt.Rows[0]["provider_code"].ToString();
                tpacode = dt.Rows[0]["payer_code"].ToString();
            }
            objHospitalEmpanelmentBAL.InsertEmpanelmentEntityAffiliation(hospcode, tpacode, entitytype, refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }

    private void UnAffiliateEntity(string hospcode, string tpacode, string REFNO, string entitytype)
    {
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            objHospitalEmpanelmentBAL.UnAffiliateEntity(hospcode, tpacode, REFNO, entitytype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void CheckAutoAffliation()
    {
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            string userRole = Convert.ToString(Session["userrole"]).Trim();
            string entitycode = Convert.ToString(Session["entityname"]);
            if (userRole.Contains("Power User") || userRole.Contains("Admin") || userRole.Equals("Empanel-Approver"))
            {
                //Boolean boolIsAuto = objHospitalEmpanelmentBAL.GetAutoAffiliation(entitycode);
                //if (boolIsAuto == false)
                //{
                GridEntity.Columns[17].Visible = false;
                GridEntity.Columns[18].Visible = true;
                //}
                //else
                //{
                //    //GridEntity.Columns[17].Visible = false;
                //    GridEntity.Columns[18].Visible = true;
                //}
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void FillEmpanelmentMISExcel()
    {
        DataSet ds = null;
        //string status = "";
        //string city = "";
        //string District = "";
        //string Speciality = "";
        //string HospType = "";
        //string SerachQuries = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        //string btntype = Convert.ToString(ViewState["btntype"]);
        //string userRole = Convert.ToString(Session["userrole"]);
        //string condition1 = "";
        //if (btntype != "search")
        //{
        //    condition1 = Convert.ToString(ViewState["selectQuery1"]).Trim();
        //}
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            //if (DdlCity.SelectedIndex > 0)
            //{
            //    city = DdlCity.SelectedItem.Text.Trim();
            //}
            //if (DdlDistrict.SelectedIndex > 0)
            //{
            //    District = DdlDistrict.SelectedItem.Text.Trim();
            //}
            //if (DdlSpeciality.SelectedIndex > 0)
            //{
            //    Speciality = DdlSpeciality.SelectedItem.Text.Trim();
            //}
            //if (DdlHospType.SelectedIndex > 0)
            //{
            //    HospType = DdlHospType.SelectedItem.Text.Trim();
            //}
            //if (btntype == "search")
            //{
            //    if (Textsearch.Text.Length > 3)
            //    {
            //        SerachQuries = Textsearch.Text.Trim();
            //    }
            //}
            ds = objHospitalEmpanelmentBAL.FillEmpanelmentMISExcel(entitycode);
            //if (dt.Rows.Count < 1)
            //{
            //    divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text = "There Is no Item To Show";
            //}

            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMISExcel";
            Cache.Insert(Cachekey,ds, null,DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        finally
        {
            if (ds != null)
            {
                ds.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    #endregion
   
}
