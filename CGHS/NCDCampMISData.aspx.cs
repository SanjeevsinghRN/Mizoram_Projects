using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
public partial class CGHS_NCDCampMISData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = null;
    NewEntityBAL objNewEntity = null;
    HelperBAL objHelper = null;
    MasterVillageBAL objMasterVillage = null;
    EntityMemberDistrictBAL objMemberDistrict = null;
    MasterCardBAL objMasterCard = null;
    FamilyMasterBAL objFamily = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidator = null;
    ZoneBAL objZone = null;
    HCMISBAL objHCMISBAL = null;
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    MISBAL objMISBAL = null;
    int totalsize = 15;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string statusworkflow = "SCHEDULE";
                Lblmsg.Text = "";
                Server.ScriptTimeout = 200;
                ObjectDataSource1.SelectMethod = "Select";
                GridView1.DataSourceID = "ObjectDataSource1";

                #region DatasourceType
                switch (entitytype)
                {
                    case "H":
                        ObjectDataSource1.TypeName = "HCDefaultHospMISDt";
                        break;
                    case "T":
                        ObjectDataSource1.TypeName = "HCDefaultTpaMISDt";
                        break;
                }
                #endregion
                if (!IsPostBack)
                {                    
                    GetHCTaluk();
                    #region entity based MIS
                    switch (entitytype)
                    {
                        case "H":
                            LblH.Visible = false;
                            HospitalDDL.Visible = false;
                            ViewState["MISType"] = "HealthCamp";
                            GenerateDefaultHospReport();                            
                            getHospZone();                            
                            break;
                        case "T":                            
                            FillHospDdl();
                            ViewState["MISType"] = "HealthCamp";
                            GenerateDefaultTPAReport();
                            getTPAZOne();
                            //BtnAttendeeMIS.Visible = true;
                            break;
                    }
                #endregion

                    #region Class Object
                    objHelper = new HelperBAL();
                    objNewEntity = new NewEntityBAL();
                    objZone = new ZoneBAL();
                    objMemberDistrict = new EntityMemberDistrictBAL();
                    objMasterVillage = new MasterVillageBAL();
                    objMasterCard = new MasterCardBAL();
                    objEnablePayerValidator = new EnablePayerValidatorRoleBAL();
                    objFamily = new FamilyMasterBAL();
                    objHealthCampsBAL = new HealthCampsBAL();
                    #endregion

                    #region FillDDL
                    DDLAgeGroup.Items.AddRange(objHelper.GetAgeGroup());
                    //string cachekeyStatus = "HCStatus_" + userrole;
                    //if (Cache[cachekeyStatus] == null)
                    //{
                    //    dt = objHealthCampsBAL.GetStatus(userrole, statusworkflow);
                    //    Cache.Insert(cachekeyStatus, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                    //}
                    //dt = (DataTable)Cache[cachekeyStatus];
                    //statusDDL.DataSource = dt;
                    //statusDDL.DataTextField = Convert.ToString(dt.Columns[1]);
                    //statusDDL.DataValueField = Convert.ToString(dt.Columns[0]);
                    //statusDDL.DataBind();
                    //statusDDL.Items.Insert(0, "All status");
                    //dt.Clear();

                    fillSpeciality();

                    string cachekey = entitycode + "EnablePayerVillage";
                    dt = new DataTable();
                    if (Cache[cachekey] == null)
                    {
                        objMasterVillage.GetPayerVillage(entitycode);
                    }
                    string villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        lblVillage.Visible = true;
                        DdlVillage.Visible = true;
                        TR_DistVillage.Visible = true;
                        cachekey = entitycode + "_PayerVillage";
                        if (Cache[cachekey] == null)
                        {
                            objMasterVillage.GetPayerVillage(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlVillage.DataSource = dt;
                        DdlVillage.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlVillage.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlVillage.DataBind();
                        DdlVillage.Items.Insert(0, "Select Village");
                        DdlVillage.Items[0].Value = "0";
                    }

                    cachekey = entitycode + "EnablePayerDistrict";
                    if (Cache[cachekey] == null)
                    {
                        objMemberDistrict.GetPayerDistrict(entitycode);
                    }
                    villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        LblDistrict.Visible = true;
                        DdlDistrict.Visible = false;
                        TR_DistVillage.Visible = true;

                        cachekey = "EntityDistrict_" + entitycode;
                        if (Cache[cachekey] == null)
                        {
                            objMemberDistrict.GetEntityDistrict(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlDistrict.DataSource = dt;
                        DdlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                        DdlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlDistrict.DataBind();
                        DdlDistrict.Items.Insert(0, "Select District");
                        DdlDistrict.Items[0].Value = "0";
                    }
                    //cachekey = entitycode + "EnablePayerCardType";
                    //if (Cache[cachekey] == null)
                    //{
                    //    objMasterCard.GetCardType(entitycode);
                    //}
                    //string cardtypeenable = Convert.ToString(Cache[cachekey]);
                    //if (cardtypeenable == "Y")
                    //{
                    //    lblcardType.Visible = true;
                    //    DdlCardType.Visible = true;
                    //    TR_FamilyCardType.Visible = true;
                    //    cachekey = entitycode + "_PayerCardType";
                    //    if (Cache[cachekey] == null)
                    //    {
                    //        objMasterCard.GetCardType(entitycode);
                    //    }
                    //    dt = (DataTable)Cache[cachekey];

                    //    DdlCardType.DataSource = dt;
                    //    DdlCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                    //    DdlCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                    //    DdlCardType.DataBind();

                    //    DdlCardType.Items.Insert(0, "Select CardType");
                    //    DdlCardType.Items[0].Value = "0";

                    //}

                    //cachekey = entitycode + "EnablePayerFamilyType";
                    //if (Cache[cachekey] == null)
                    //{
                    //    objFamily.GetFamilyType(entitycode);
                    //}
                    //cardtypeenable = Convert.ToString(Cache[cachekey]);
                    //if (cardtypeenable == "Y")
                    //{
                    //    lblFamilyType.Visible = true;
                    //    DdlFamilyType.Visible = true;
                    //    TR_FamilyCardType.Visible = true;

                    //    cachekey = entitycode + "_PayerFamilyType";
                    //    if (Cache[cachekey] == null)
                    //    {
                    //        objFamily.GetFamilyType(entitycode);
                    //    }
                    //    dt = (DataTable)Cache[cachekey];
                    //    DdlFamilyType.DataSource = dt;
                    //    DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                    //    DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                    //    DdlFamilyType.DataBind();

                    //    DdlFamilyType.Items.Insert(0, "Select Family Type");
                    //    DdlFamilyType.Items[0].Value = "0";
                    //}

                    cachekey = "PISEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        objEnablePayerValidator.isPayerPlatformEnable(entitycode);
                    }
                    
                    FillSchemeDetails();
                    FillHCDiagnosis();
                    FillHCType();
                    hidHCCamp.Value = entitycode;
                    #endregion

                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objMasterVillage != null) objMasterVillage = null;
            if (objMemberDistrict != null) objMemberDistrict = null;
            if (objNewEntity != null) objNewEntity = null;
            if (objFamily != null) objFamily = null;
            if (objEnablePayerValidator != null) objEnablePayerValidator = null;
            if (objMasterCard != null) objMasterCard = null;
            if (objHealthCampsBAL != null) objHealthCampsBAL = null; 
   
        }
    }

    protected void SchemeDDL_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["MISType"] = "HealthCamp";
            SearchMISReport();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {        
        try
        {        
           ExportToExcel();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }     
    }

    protected void GridView1_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {

    }

    protected void BtnAttendeeMIS_Click(object sender, EventArgs e)
    {
        DataTable soDt = new DataTable();
        DataTable oDt = new DataTable();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string CardType = "";
            string FinalDiagnosis = "";
            string PatientType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Taluk = "";
            string TpaCode = "";
            string InsCode = "";
            string HospCode = "";
            string HospZone = "";
            string FromDate = "";
            string ToDate = "";
            string scheme = "";
            string camptype = "";
            string CampId = "";
            if (ddlHealthCampType.SelectedIndex > 0)
            {
                camptype = ddlHealthCampType.SelectedItem.Text.ToString();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                HospCode = HospitalDDL.SelectedValue.ToString();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                HospZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (ddlHCTaluk.SelectedIndex > 0)
            {
                Taluk = ddlHCTaluk.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
            string msg = FromDate + "  to  " + ToDate;
            if (FromDate.Length == 10 && ToDate.Length == 10)
            {
                Lblmsg.Text = "This is the report between  " + msg + ".";
            }
            else
            {
                Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            }
            objHCMISBAL = new HCMISBAL();
            soDt = objHCMISBAL.ReferredAttendeeMISReport(entitycode, entitytype, HospZone, CardType, HospCode, status, Village, Taluk, entitycode, FromDate, ToDate, scheme, camptype, CampId);
            oDt = soDt.Copy();
            oDt.Columns["HEALTHCAMPID"].ColumnName = "Camp Refno";
            oDt.Columns["ATTENDENAME"].ColumnName = "Patient Name";
            oDt.Columns["TPA_ID"].ColumnName = "URN No";
            oDt.Columns["CARD_NO"].ColumnName = "Ration Card No";
            oDt.Columns["CARD_TYPE"].ColumnName = "Card TYPE";
            oDt.Columns["AGE"].ColumnName = "AGE";
            oDt.Columns["GENDER"].ColumnName = "GENDER";
            oDt.Columns["CONTACTNO"].ColumnName = "CONTACT NO";
            oDt.Columns["ADDRESS"].ColumnName = "PATIENT ADDRESS";
            oDt.Columns["SCREENING_DOC"].ColumnName = "HEALTHCAMP DOCTOR";
            oDt.Columns["REFERRAL_STATUS"].ColumnName = "REFERRAL STATUS";
            oDt.Columns["REFERRED_HOSP"].ColumnName = "REFERRED HOSPITAL";
            oDt.Columns["HEALTHCAMPREFERRALDATE1"].ColumnName = "Health Camp Referral Date";

            oDt.Columns["HC_ADDRESS"].ColumnName = "HEALTHCAMP ADDRESS";
            oDt.Columns["HC_TALUK"].ColumnName = "Taluk";
            oDt.Columns["HC_VILLAGE"].ColumnName = "Village";
            oDt.Columns["HC_DATE_FROM"].ColumnName = "Camp Start Date";
            oDt.Columns["HC_DATE_TO"].ColumnName = "Camp End Date";
            //oDt.Columns["SUBMIT_STATUS"].ColumnName = "Camp Status";
            oDt.Columns["preauthrefno"].ColumnName = "Preauth Refno";

            oDt.Columns.Remove("ENTITYTYPE");
            oDt.Columns.Remove("ENTITYCODE");
            oDt.Columns.Remove("PROVISIONAL_DIAGNOSIS");
            oDt.Columns.Remove("HOSPNAME");
            oDt.Columns.Remove("UPLOADEDBY");
            oDt.Columns.Remove("PATIENT_DISTRICT");
            oDt.Columns.Remove("PREAUTH_REFNO");
            //oDt.Columns.Remove("HC_TIME");
            oDt.Columns.Remove("HEALTHCAMPREFERRALDATE");
            oDt.Columns.Remove("UPLOADTIME");

            //oDt.Columns.Remove("ATTENDEEUPLOADEXCEL");
            if (soDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=NCDCampMISReport.xls");
            Response.Write(strBody);
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnAttendeeMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillSchemeDetails()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = new DataTable();
            SchemeDDL.Items.Clear();
            string cachekey = "HCPayerHealthScheme_" + entitycode;
            if (Cache[cachekey] == null)
            {
               objHospitalEmpanelmentBAL.GetPayerHealthScheme(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                SchemeDDL.DataSource = dt;
                SchemeDDL.DataValueField = dt.Columns["SCHEMEID"].ToString();
                SchemeDDL.DataTextField = dt.Columns["HEALTHSCHEME"].ToString();
                SchemeDDL.DataBind();
            }
            SchemeDDL.Items.Insert(0, new ListItem("Select Scheme", "0"));
        }
        finally
        {
            if (objHospitalEmpanelmentBAL != null) objHospitalEmpanelmentBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }    
        }
    }

    private void FillHCType()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            //objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
            //dt = new DataTable();
            ddlHealthCampType.Items.Clear();
            //string cachekey = "HCCampType_" + entitycode;
            //if (Cache[cachekey] == null)
            //{
            //    objHospitalEmpanelmentMasterBAL.GetHCType(entitycode);
            //}
            //dt = (DataTable)Cache[cachekey];
            //if (dt != null)
            //{
            //    ddlHealthCampType.DataSource = dt;
            //    ddlHealthCampType.DataValueField = dt.Columns["MASTER_TYPE_DATA_ID"].ToString();
            //    ddlHealthCampType.DataTextField = dt.Columns["MASTER_TYPE_DATA"].ToString();
            //    ddlHealthCampType.DataBind();
            //}
            ddlHealthCampType.Items.Insert(0, new ListItem("NCD", "NCD"));
        }
        finally
        {
            if (objHospitalEmpanelmentMasterBAL != null) objHospitalEmpanelmentMasterBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillHCDiagnosis()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            objHCMISBAL = new HCMISBAL();
            dt = new DataTable();
            DDLFinalDiagnosis.Items.Clear();
            string cachekey = "HCFinalDiagnosis_";
            if (Cache[cachekey] == null)
            {
                objHCMISBAL.GetFinalDiagnosis();

            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                DDLFinalDiagnosis.DataSource = dt;
                DDLFinalDiagnosis.DataValueField = dt.Columns["Diagnosis_Code"].ToString();
                DDLFinalDiagnosis.DataTextField = dt.Columns["Description"].ToString();
                DDLFinalDiagnosis.DataBind();
            }
            DDLFinalDiagnosis.Items.Insert(0, new ListItem("Select Final Diagnosis", "0"));
        }
        finally
        {
            if (objHCMISBAL!= null) objHCMISBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void getTPAZOne()
    {
        DataTable zonedt = null;
        objZone = new ZoneBAL();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZone.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            
            DDLtpaZone.Items.Insert(i, "Select Zone");
            DDLtpaZone.Items[i].Value = "0";
            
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
                    Application["TPAZONE"] = objZone.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Zone");
            }
        }
        finally
        {
            if (objZone != null) objZone = null;
            if (zonedt != null)
                zonedt.Dispose();
        }
    }

    private void getHospZone()
    {
        DataTable zonedt = null;
        try
        {
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select Zone");
        }
        finally
        {
            if (zonedt != null)
                zonedt.Dispose();
        }
    } 
  
    private void FillHospDdl()
    {
        DataTable dt = null;
        DataTable getAffHospDT = null;
        try
        {
            objNewEntity = new NewEntityBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntity.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            HospitalDDL.DataSource = getAffHospDT;
            HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");     
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffHospDT != null)
                getAffHospDT.Dispose();
            if (objNewEntity != null) objNewEntity = null;

        }
    }

    private void fillSpeciality()
    {
        DataTable dt = null;
        try
        {
            objHelper = new HelperBAL();
            ddlspeciality.Items.Clear();
            // ddlspeciality.Items.AddRange(objHelper.GetMedicalSpecialities());

            string cachekey = "HealthCampsSpeciality_" + Convert.ToString(Session["entitycode"]);
            if (Cache[cachekey] == null)
            {
                dt = objHelper.GetMedicalSpecialities();
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachekey];
            ddlspeciality.DataSource = dt;
            ddlspeciality.DataTextField = Convert.ToString(dt.Columns[1]);
            ddlspeciality.DataValueField = Convert.ToString(dt.Columns[0]);
            ddlspeciality.DataBind();
            ddlspeciality.Items.Insert(0, "Select Speciality");

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if(objHelper!=null) objHelper = null;
        }
    }
      
    private void GenerateDefaultTPAReport()
    {
        DataTable gDt = null;
        try
        {
            objHCMISBAL = new HCMISBAL();
            GridView1.Columns[1].Visible = false;
            string entitycode = Session["entitycode"].ToString();
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            gDt = objHCMISBAL.GenerateDefaultNCDTPAReport(entitycode);
            string Cachkey = "HCDefaultTPAMIS_" + Session.SessionID;
            Cache.Insert(Cachkey, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (gDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
     
        finally
        {
            if (gDt != null)
                gDt.Dispose();
            if (objHCMISBAL != null) objHCMISBAL = null;  
        }
    }

    private void GenerateDefaultHospReport()
    {
        DataTable gDt = null;
        try
        {
            objHCMISBAL = new HCMISBAL();
            GridView1.Columns[2].Visible = false;
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + " days!!";
            string entitycode = Session["entitycode"].ToString();
            gDt = objHCMISBAL.GenerateDefaultNCDHospReport(entitycode);
            string Cachkey = "HCDefaultHospMIS_" + Session.SessionID;
            Cache.Insert(Cachkey, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (gDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (gDt != null)
                gDt.Dispose();
            if (objHCMISBAL != null) objHCMISBAL = null;
        }
    }

    private void SearchMISReport()
    {

        DataTable globalDataTable = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string CardType = "";
            string FinalDiagnosis = "";
            string PatientType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Taluk = "";
            string TpaCode = "";
            string InsCode = "";
            string HospCode = "";
            string HospZone = "";
            string FromDate = "";
            string ToDate = "";
            string scheme = "";
            string camptype = "";
            string CampId = "";
           
            GridView1.Visible = true;
            
            string Cachkey = "";
            switch (entitytype)
            {
                case "T":
                    Cachkey = "HCDefaultTPAMIS_" + Session.SessionID;
                    GridView1.Columns[1].Visible = false;
                    GridView1.Columns[2].Visible = true;
                    break;
                case "H":
                    Cachkey = "HCDefaultHospMIS_" + Session.SessionID;
                    GridView1.Columns[2].Visible = false;
                    GridView1.Columns[1].Visible = true;
                    break;
            }
            if (ddlHealthCampType.SelectedIndex > 0)
            {
                camptype = ddlHealthCampType.SelectedItem.Text.ToString();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                HospCode = HospitalDDL.SelectedValue.ToString();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                HospZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (ddlHCTaluk.SelectedIndex > 0)
            {
                Taluk = ddlHCTaluk.SelectedItem.Text.Trim();
            }           
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
            string msg = FromDate + "  to  " + ToDate;
            if (FromDate.Length==10 && ToDate.Length==10)
            {
                Lblmsg.Text = "This is the report between  " + msg + ".";
            }
            else
            {
                Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            }
            objHCMISBAL = new HCMISBAL();
            globalDataTable = objHCMISBAL.SearchNCDMISReport(entitycode, entitytype, HospZone, CardType, HospCode, status, Village, Taluk, entitycode, FromDate, ToDate, scheme, camptype, CampId);
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        try
        {
            string payer = "";
            string provider = "";
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            switch (entitytype)
            {
                case "H":
                    //payer = ddlTPA.SelectedItem.Text;
                    provider = Session["entityname"].ToString();
                    break;
                case "T":
                    payer = Session["entityname"].ToString();
                    provider = HospitalDDL.SelectedItem.Text;
                    break;
            }

            BO.PAYER = "";
            BO.PROVIDER = "";
            BO.ENTITYCODE = entitycode;
            BO.USERID = Convert.ToString(Session["userid"]);
            BO.USERNAME = Convert.ToString(Session["username"]);
            BO.USERROLE = Convert.ToString(Session["userrole"]);
            BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                BO.TIMEFROM = txtFromDate.Value.Trim().ToString();
                BO.TIMETO = txtToDate.Value.Trim().ToString();
            }
            else
            {
                BO.TIMETO = DateTime.Now.ToString("dd/MM/yyyy");
                BO.TIMEFROM = DateTime.Now.AddDays(-15).ToString("dd/MM/yyyy");
            }
            objMISBAL = new MISBAL();
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    }

    private void GetHCTaluk()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHCMISBAL = new HCMISBAL();
        DataTable zonedt = null;
        try
        {
            string cachekey = "HCCampTaluk" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHCMISBAL.GetHCTaluk(entitycode);
            }
            zonedt = (DataTable)Cache[cachekey];
            ddlHCTaluk.DataSource = zonedt;
            ddlHCTaluk.DataTextField = Convert.ToString(zonedt.Columns[1]);
            ddlHCTaluk.DataValueField = Convert.ToString(zonedt.Columns[0]);
            ddlHCTaluk.DataBind();

            ddlHCTaluk.Items.Insert(0, "Select Taluk");
            ddlHCTaluk.Items[0].Value = "0";
        }
        finally
        {
            objHCMISBAL = null;
        }
    }

    private void ExportToExcel()
    {
        DataTable soDt = new DataTable();
        DataTable oDt = new DataTable();
        try
        {
            string SPMISType = Convert.ToString(ViewState["MISType"]);
            if (SPMISType == "HealthCamp")
            {
                string cachekey = "HCDefaultTPAMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    SearchMISReport();
                }
                soDt = (DataTable)Cache[cachekey];
                oDt = soDt.Copy();
                oDt.Columns["refno"].ColumnName = "Camp Refno";              
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital Name";
                oDt.Columns["HEALTH_CAMP_TYPE"].ColumnName = "HealthCamp Type";
                oDt.Columns["HOSPITAL_ZONE"].ColumnName = "Hospital Zone";
                oDt.Columns["HC_TALUK"].ColumnName = "Taluk";
                oDt.Columns["HC_VILLAGE"].ColumnName = "Village";
                oDt.Columns["HC_DATE_FROM"].ColumnName = "Camp Date From";
                oDt.Columns["HC_DATE_TO"].ColumnName = "Camp Date To";
                oDt.Columns["SUBMIT_STATUS"].ColumnName = "Camp Status";
                oDt.Columns["SUBMIT_BY"].ColumnName = "Camp Scheduled By";
                oDt.Columns["HC_DISTRICT"].ColumnName = "District";
                oDt.Columns["HC_ADDRESS"].ColumnName = "Address";
                oDt.Columns["SUBMIT_TIME"].ColumnName = "Submit Time";
                oDt.Columns["PAYER_REMARKS"].ColumnName = "Payer Remarks";

                if (oDt.Columns.Contains("HID"))
                {
                    oDt.Columns.Remove("HID");
                }
                if (oDt.Columns.Contains("SUBMIT_STATUS"))
                {
                    oDt.Columns.Remove("SUBMIT_STATUS");
                }
                if (oDt.Columns.Contains("APPROVE_STATUS"))
                {
                    oDt.Columns.Remove("APPROVE_STATUS");
                }
                if (oDt.Columns.Contains("APPROVE_TIME"))
                {
                    oDt.Columns.Remove("APPROVE_TIME");
                }
                if (oDt.Columns.Contains("APPROVE_BY"))
                {
                    oDt.Columns.Remove("APPROVE_BY");
                }
                if (oDt.Columns.Contains("CURRENT_STATUS"))
                {
                    oDt.Columns.Remove("CURRENT_STATUS");
                }
                if (oDt.Columns.Contains("PAYER_CODE"))
                {
                    oDt.Columns.Remove("PAYER_CODE");
                }
                if (oDt.Columns.Contains("PAYER_SCHEME_CODE"))
                {
                    oDt.Columns.Remove("PAYER_SCHEME_CODE");
                }
                if (oDt.Columns.Contains("HOSPITAL_CODE"))
                {
                    oDt.Columns.Remove("HOSPITAL_CODE");
                }
                if (oDt.Columns.Contains("UPLOAD_PLAN_DOC"))
                {
                    oDt.Columns.Remove("UPLOAD_PLAN_DOC");
                }
                if (oDt.Columns.Contains("UPLOAD_PLAN_DOC_REMARKS"))
                {
                    oDt.Columns.Remove("UPLOAD_PLAN_DOC_REMARKS");
                }
                if (oDt.Columns.Contains("PROVIDER_REMARKS"))
                {
                    oDt.Columns.Remove("PROVIDER_REMARKS");
                }
                if (oDt.Columns.Contains("HC_FROM_DATE"))
                {
                    oDt.Columns.Remove("HC_FROM_DATE");
                }
                if (oDt.Columns.Contains("HC_TO_DATE"))
                {
                    oDt.Columns.Remove("HC_TO_DATE");
                }
            }
            else if (SPMISType == "HealthCampAttendees")
            {
                string Cachkey = "HCAttendeeMIS_" + Session.SessionID;
                if (Cache[Cachkey] == null)
                {
                    //ReporteeMis();
                }
                soDt = (DataTable)Cache[Cachkey];
                oDt = soDt.Copy();
                oDt.Columns["REFNO"].ColumnName = "Camp RefNo";             
            }           

            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=NCDCampMISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExportToExcel ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExportToExcel ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            soDt.Dispose();
            oDt.Dispose();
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
        sb.Append("<tr style='font-weight:bold'>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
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
    #endregion

}
