using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
public partial class CGHS_HealthCampMISData : System.Web.UI.Page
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
                ObjectDataSource2.SelectMethod = "Select";
                GVReportee.DataSourceID = "ObjectDataSource2";
                ObjectDataSource2.TypeName = "HCAttendeeMIS";
                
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
                    GVReportee.Visible = false;
                    GetHCTaluk();
                    #region entity based MIS
                    switch (entitytype)
                    {
                        case "H":
                            LblH.Visible = false;
                            HospitalDDL.Visible = false;
                            //FillTpaDdl();
                            GenerateDefaultHospReport();
                            Expandmis.Visible = false;
                            getHospZone();
                            BtmPaqckageMIS.Visible = false;
                            break;
                        case "T":
                            Expandmis.Visible = false;
                            //LblPayer.Visible = true;
                           // LblPayer.Text = "Insurance";
                           // ddlTPA.Visible = true;
                            FillHospDdl();
                            GenerateDefaultTPAReport();
                            getTPAZOne();
                            BtnAttendeeMIS.Visible = true;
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

    protected void BtnHCReportee_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["MISType"] = "HealthCampAttendees";
            ReporteeMis();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnHCReportee_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnHCReportee_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Btnbillmis_Click(object sender, EventArgs e)
    {
        try
        {
            billmisReport();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnbillmis_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnbillmis_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtmPaqckageMIS_Click(object sender, EventArgs e)
    {

    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        //DataTable soDt = null;
        //DataTable oDt = null;
        //string Cachkey = "";
        //string entitytype = Session["entitytype"].ToString();
        //string entitycode = Session["entitycode"].ToString();

        try
        {
        //    InsertMIS_DownoloadTrail();

        //    switch (entitytype)
        //    {
        //        case "T":
        //            Cachkey = "HCDefaultTPAMIS_" + Session.SessionID;
        //            if (Cache[Cachkey] == null)
        //            {
        //                SearchMISReport();
        //            }
        //            break;
        //        case "H":
        //            Cachkey = "HCHospitalMIS_" + Session.SessionID;
        //            if (Cache[Cachkey] == null)
        //            {
        //                SearchMISReport();
        //            }
        //            break;
                
        //    }
        //    soDt = new DataTable();
        //    soDt = (DataTable)Cache[Cachkey];
        //    oDt = new DataTable();
        //    oDt = soDt.Copy();
        //    if (oDt.Columns.Contains("refno"))
        //    {
        //        oDt.Columns["refno"].ColumnName = " Camp Ref No.";
        //    }
        //    if (oDt.Columns.Contains("HOSPNAME"))
        //    {
        //        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
        //    }
        //    if (oDt.Columns.Contains("Payer"))
        //    {
        //        oDt.Columns["Payer"].ColumnName = "Payer";
        //    }
        //    if (oDt.Columns.Contains("Hospital_Zone"))
        //    {
        //        oDt.Columns["Hospital_Zone"].ColumnName = "Zone";
        //    }
        //    if (oDt.Columns.Contains("Submit_Time1"))
        //    {
        //        oDt.Columns["Submit_Time1"].ColumnName = "Submission Time";
        //    }
        //    if (oDt.Columns.Contains("Approve_Time1"))
        //    {
        //        oDt.Columns["Approve_Time1"].ColumnName = "Approve Time";
        //    }
        //    if (oDt.Columns.Contains("Submit_Status"))
        //    {
        //        oDt.Columns["Submit_Status"].ColumnName = "Status";
        //    }
        //    if (oDt.Columns.Contains("Total_Bill_Amount"))
        //    {
        //        oDt.Columns["Total_Bill_Amount"].ColumnName = "TotalBillAmount";
        //    }
        //    if (oDt.Columns.Contains("Approved_Amount "))
        //    {
        //        oDt.Columns["Approved_Amount "].ColumnName = "TotalAppAmount";
        //    }
        //    if (oDt.Columns.Contains("Attendee_ID"))
        //    {
        //        oDt.Columns["Attendee_ID"].ColumnName = "Attendee ID";
        //    }
        //    if (oDt.Columns.Contains("Attendee"))
        //    {
        //        oDt.Columns["Attendee"].ColumnName = "Attendee";
        //    }
        //    if (oDt.Columns.Contains("Age"))
        //    {
        //        oDt.Columns["Age"].ColumnName = "Age";
        //    }
        //    if (oDt.Columns.Contains("CardNo"))
        //    {
        //        oDt.Columns["CardNo"].ColumnName = "Card No";
        //    }
        //    if (oDt.Columns.Contains("Visiting_Date"))
        //    {
        //        oDt.Columns["Visiting_Date"].ColumnName = "Visiting Date";
        //    }
        //    if (oDt.Columns.Contains("Patient_type"))
        //    {
        //        oDt.Columns["Patient_type"].ColumnName = "Patient type";
        //    } 
        //    if (oDt.Columns.Contains("Provisional_Diagnosis"))
        //    {
        //        oDt.Columns["Provisional_Diagnosis"].ColumnName = "Provisional Diagnosis";
        //    }
        //    if (oDt.Columns.Contains("Final_Diagnosis"))
        //    {
        //        oDt.Columns["Final_Diagnosis"].ColumnName = "Final Diagnosis";
        //    }
        //    if (oDt.Columns.Contains("Procedure_Name"))
        //    {
        //    oDt.Columns["Procedure_Name"].ColumnName = "Procedure Name";
        //    }
        //    if (oDt.Columns.Contains("Screening_Dr"))
        //    {
        //        oDt.Columns["Screening_Dr"].ColumnName = "Screening Dr.";
        //    }
        //    if (oDt.Columns.Contains("Drug_Prescribed"))
        //    {
        //        oDt.Columns["Drug_Prescribed"].ColumnName = "Drug Prescribed";
        //    }
        //    if (oDt.Columns.Contains("Scheme_Name"))
        //    {
        //        oDt.Columns["Scheme_Name"].ColumnName = "Scheme Name";
        //    }
        //    if (oDt.Columns.Contains("HC_Purpose"))
        //    {
        //        oDt.Columns["HC_Purpose"].ColumnName = "HC Purpose";
        //    }
        //    if (oDt.Columns.Contains("Camp_ID"))
        //    {
        //        oDt.Columns["Camp_ID"].ColumnName = "Camp ID";
        //    }
        //    if (oDt.Columns.Contains("Camp_Date"))
        //    {
        //        oDt.Columns["Camp_Date"].ColumnName = "Camp Date";
        //    }
        //    if (oDt.Columns.Contains("Camp_Conducted_Hosp"))
        //    {
        //        oDt.Columns["Camp_Conducted_Hosp"].ColumnName = "Camp Conducted Hosp";
        //    }
        //    if (oDt.Columns.Contains("Refered_Hospital"))
        //    {
        //        oDt.Columns["Refered_Hospital"].ColumnName = "Refered Hospital";
        //    }

        //    if (oDt.Columns.Contains("FAMILYCARDTYPE"))
        //    {
        //        oDt.Columns["CARDNO"].ColumnName = "Card No";
        //    }
        //    if (oDt.Columns.Contains("VILLAGE"))
        //    {
        //        oDt.Columns["VILLAGE"].ColumnName = "Village";
        //    }
        //    if (oDt.Columns.Contains("DISTRICT"))
        //    {
        //        oDt.Columns["DISTRICT"].ColumnName = "District";
        //    }
        //    if (oDt.Columns.Contains("FAMILYTYPE"))
        //    {
        //        oDt.Columns["FAMILYTYPE"].ColumnName = "Type";
        //    }
        //    if (oDt.Columns.Contains("AGEGROUP"))
        //    {
        //        oDt.Columns["AGEGROUP"].ColumnName = "Age Group";
        //    }
        //    if (entitytype.Contains("T"))
        //    {
        //        if (oDt.Columns.Contains("Payer"))
        //            oDt.Columns.Remove("Payer");
        //    }
        //    if (entitytype.Contains("H"))
        //    {
        //        if (oDt.Columns.Contains("HOSPNAME"))
        //            oDt.Columns.Remove("HOSPNAME");
        //    }
        //    if (oDt.Columns.Contains("PAYER_CODE"))
        //    {
        //        oDt.Columns.Remove("PAYER_CODE");
        //    }
        //     if (oDt.Columns.Contains("HOSPITAL_CODE"))
        //     {
        //         oDt.Columns.Remove("HOSPITAL_CODE");
        //     }
        //    objHelper = new HelperBAL();
        //    string strBody =objHelper.DataTable2ExcelString(oDt);
        //    Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
        //    Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
        //    Response.Write(strBody);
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

    protected void Expandmis_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        string CardType = "";
        string FinalDiagnosis = "";
        string PatientType = "";
        string status = "";
        string Village = "";
        string District = "";
        string TpaCode = "";
        string TpaZone = "";
        string HospCode = "";
        string HospZone = "";
        string FromDate = "";
        string ToDate = "";
        string camptype = "";
        string CampId = "";
        string Gender = "";
        string specialityId = "";
        string provdiagnosis = "";
        string Age1 = "";
        string Age2 = "";
        string schemeID = "";
        try
        {
            InsertMIS_DownoloadTrail();
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    Age1 = arInfo[0].ToString();
                    Age2 = arInfo[1].ToString();
                }
            }
            if (SchemeDDL.SelectedIndex > 0)
            {
                schemeID = SchemeDDL.SelectedValue.ToString();
            }
            if (TxtHealthCampId.Text!= "Enter Health Camp ID")
            {
                CampId = TxtHealthCampId.Text.Trim().ToString();
            }
            if (ddlHealthCampType.SelectedIndex > 0)
            {
                camptype = ddlHealthCampType.SelectedItem.Text.ToString();
            }
            //if (ddlTPA.SelectedIndex > 0)
            //{
            //    TpaCode = ddlTPA.SelectedValue.ToString();
            //}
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
                TpaZone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village = DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }

            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }

            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Value.Trim();
                if (Gender == "1")
                    Gender = "M";
                if (Gender == "2")
                    Gender = "F";
            }
            if (DdlPatientType.SelectedIndex > 0)
            {
                PatientType = DdlPatientType.SelectedItem.Text.Trim();
            }
            if (ddlspeciality.SelectedIndex > 0)
            {
                specialityId = ddlspeciality.SelectedItem.Value.Trim();
            }
            if (DDLFinalDiagnosis.SelectedIndex > 0)
            {
                FinalDiagnosis = DDLFinalDiagnosis.SelectedItem.Value.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
            objHCMISBAL = new HCMISBAL();
            soDt = objHCMISBAL.ExpandMIS(entitycode, entitytype,TpaCode,HospZone, CardType, HospCode, Village, District, FromDate, ToDate, schemeID, camptype, CampId, PatientType, FinalDiagnosis, provdiagnosis, specialityId, Gender, Age1, Age2); ;
            oDt = new DataTable();
            oDt = soDt.Copy();
            if (oDt.Columns.Contains("refno"))
            {
                oDt.Columns["refno"].ColumnName = " Camp Ref No.";
            }
            if (oDt.Columns.Contains("HOSPNAME"))
            {
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
            }
            if (oDt.Columns.Contains("Payer"))
            {
                oDt.Columns["Payer"].ColumnName = "Payer";
            }
            if (oDt.Columns.Contains("Hospital_Zone"))
            {
                oDt.Columns["Hospital_Zone"].ColumnName = "Zone";
            }
            if (oDt.Columns.Contains("Submit_Time1"))
            {
                oDt.Columns["Submit_Time1"].ColumnName = "Submission Time";
            }
            if (oDt.Columns.Contains("Approve_Time1"))
            {
                oDt.Columns["Approve_Time1"].ColumnName = "Approve Time";
            }
            if (oDt.Columns.Contains("Submit_Status"))
            {
                oDt.Columns["Submit_Status"].ColumnName = "Status";
            }
            if (oDt.Columns.Contains("Total_Bill_Amount"))
            {
                oDt.Columns["Total_Bill_Amount"].ColumnName = "TotalBillAmount";
            }
            if (oDt.Columns.Contains("Approved_Amount "))
            {
                oDt.Columns["Approved_Amount "].ColumnName = "TotalAppAmount ";
            }
            if (oDt.Columns.Contains("Attendee_ID"))
            {
                oDt.Columns["Attendee_ID"].ColumnName = "Attendee ID";
            }
            if (oDt.Columns.Contains("Attendee"))
            {
                oDt.Columns["Attendee"].ColumnName = "Attendee";
            }
            if (oDt.Columns.Contains("Age"))
            {
                oDt.Columns["Age"].ColumnName = "Age";
            }
            if (oDt.Columns.Contains("CardNo"))
            {
                oDt.Columns["CardNo"].ColumnName = "Card No";
            }
            if (oDt.Columns.Contains("Visiting_Date"))
            {
                oDt.Columns["Visiting_Date"].ColumnName = "Visiting Date";
            }
            if (oDt.Columns.Contains("Patient_type"))
            {
                oDt.Columns["Patient_type"].ColumnName = "Patient type";
            }
            if (oDt.Columns.Contains("Provisional_Diagnosis"))
            {
                oDt.Columns["Provisional_Diagnosis"].ColumnName = "Provisional Diagnosis";
            }
            if (oDt.Columns.Contains("Final_Diagnosis"))
            {
                oDt.Columns["Final_Diagnosis"].ColumnName = "Final Diagnosis";
            }
            if (oDt.Columns.Contains("Procedure_Name"))
            {
                oDt.Columns["Procedure_Name"].ColumnName = "Procedure Name";
            }
            if (oDt.Columns.Contains("Screening_Dr"))
            {
                oDt.Columns["Screening_Dr"].ColumnName = "Screening Dr.";
            }
            if (oDt.Columns.Contains("Drug_Prescribed"))
            {
                oDt.Columns["Drug_Prescribed"].ColumnName = "Drug Prescribed";
            }
            if (oDt.Columns.Contains("Scheme_Name"))
            {
                oDt.Columns["Scheme_Name"].ColumnName = "Scheme Name";
            }
            if (oDt.Columns.Contains("HC_Purpose"))
            {
                oDt.Columns["HC_Purpose"].ColumnName = "HC Purpose";
            }
            if (oDt.Columns.Contains("Camp_ID"))
            {
                oDt.Columns["Camp_ID"].ColumnName = "Camp ID";
            }
            if (oDt.Columns.Contains("Camp_Date"))
            {
                oDt.Columns["Camp_Date"].ColumnName = "Camp Date";
            }
            if (oDt.Columns.Contains("Camp_Conducted_Hosp"))
            {
                oDt.Columns["Camp_Conducted_Hosp"].ColumnName = "Camp Conducted Hosp";
            }
            if (oDt.Columns.Contains("Refered_Hospital"))
            {
                oDt.Columns["Refered_Hospital"].ColumnName = "Refered Hospital";
            }

            if (oDt.Columns.Contains("FAMILYCARDTYPE"))
            {
                oDt.Columns["CARDNO"].ColumnName = "Card No";
            }
            if (oDt.Columns.Contains("VILLAGE"))
            {
                oDt.Columns["VILLAGE"].ColumnName = "Village";
            }
            if (oDt.Columns.Contains("DISTRICT"))
            {
                oDt.Columns["DISTRICT"].ColumnName = "District";
            }
            if (oDt.Columns.Contains("FAMILYTYPE"))
            {
                oDt.Columns["FAMILYTYPE"].ColumnName = "Type";
            }
            if (oDt.Columns.Contains("AGEGROUP"))
            {
                oDt.Columns["AGEGROUP"].ColumnName = "Age Group";
            }
            if (entitytype.Contains("T"))
            {
                if (oDt.Columns.Contains("Payer"))
                oDt.Columns.Remove("Payer");
            }
            if (entitytype.Contains("H"))
            {
                if (oDt.Columns.Contains("HOSPNAME"))
                oDt.Columns.Remove("HOSPNAME");
            }
            if (oDt.Columns.Contains("PAYER_CODE"))
            {
                oDt.Columns.Remove("PAYER_CODE");
            }
            if (oDt.Columns.Contains("HOSPITAL_CODE"))
            {
                oDt.Columns.Remove("HOSPITAL_CODE");
            }
            objHelper = new HelperBAL();
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);
            //Response.End();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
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
            oDt.Columns["HC_DATE_FROM1"].ColumnName = "Camp Start Date";
            oDt.Columns["HC_DATE_TO1"].ColumnName = "Camp End Date";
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
            Response.AppendHeader("Content-disposition", "attachment; filename=HealthCampMISReport.xls");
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
            objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
            dt = new DataTable();
            ddlHealthCampType.Items.Clear();
            string cachekey = "HCCampType_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objHospitalEmpanelmentMasterBAL.GetHCType(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            if (dt != null)
            {
                ddlHealthCampType.DataSource = dt;
                ddlHealthCampType.DataValueField = dt.Columns["MASTER_TYPE_DATA_ID"].ToString();
                ddlHealthCampType.DataTextField = dt.Columns["MASTER_TYPE_DATA"].ToString();
                ddlHealthCampType.DataBind();
            }
            ddlHealthCampType.Items.Insert(0, new ListItem("Select HealthCamp Type", "0"));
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

            //string cachekey = entitycode + "EnablePayerInsuranceAff";
            //if (Cache[cachekey] == null)
            //{
            //    objNewEntity.GetPayerInsuranceAff(entitycode);
            //}

            //string cardtypeenable = Convert.ToString(Cache[cachekey]);
            //if (cardtypeenable == "Y")
            //{

            //    cachekey = entitycode + "_PayerInsuranceAff";
            //    if (Cache[cachekey] == null)
            //    {
            //        objNewEntity.GetPayerInsuranceAff(entitycode);
            //    }
            //    dt = (DataTable)Cache[cachekey];
            //    ddlTPA.DataSource = dt;
            //    ddlTPA.DataTextField = Convert.ToString(dt.Columns[1]);
            //    ddlTPA.DataValueField = Convert.ToString(dt.Columns[0]);
            //    ddlTPA.DataBind();

            //    ddlTPA.Items.Insert(0, "Select Insurance");
            //    ddlTPA.Items[0].Value = "0";
            //}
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

    //private void FillTpaDdl()
    //{
    //    DataTable getAffTPAdT = null;
    //    try
    //    {
    //        objNewEntity = new NewEntityBAL();
    //        string entitycode = Convert.ToString(Session["entitycode"]);
    //        string keyEntityCodeCahe = entitycode + "_AFF";

    //        if (Cache[keyEntityCodeCahe] == null)
    //        {
    //            getAffTPAdT = objNewEntity.getaffTPA(entitycode);
    //            Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    //        }
    //        getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
    //        ddlTPA.DataSource = getAffTPAdT;
    //        ddlTPA.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
    //        ddlTPA.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
    //        getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);

    //        ddlTPA.DataBind();
    //        ddlTPA.Items.Insert(0, "  All ");

    //    }
    //    finally
    //    {
    //        if (getAffTPAdT != null)
    //            getAffTPAdT.Dispose();
    //        if (objNewEntity != null) objNewEntity = null;
    //    }
    //}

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

    private void billmisReport()
    {
        DataSet ds = null;
        try
        {
            objHCMISBAL = new HCMISBAL();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GVReportee.Visible = false;
            string hospcode = "";
            string tpacode = "";
            string ToDate = "";
            string FromDate = "";
            string msg = "";
            //if (ddlTPA.SelectedIndex > 0)
            //{
            //    tpacode = ddlTPA.SelectedValue.ToString();
            //}
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedValue.ToString();
            }
            msg = entitycode;
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
                Lblmsg.Text = " Billing Statistics for " + msg + " between " + FromDate + " to " + ToDate + ".";
            }
            GridView5.Visible = true;
            GridView4.Visible = false;
            # region tpa billmis
            GridView5.Columns[0].Visible = true;
            GridView5.Columns[1].Visible = false;
            ds = objHCMISBAL.BillMIS(entitycode, entitytype, ToDate, FromDate, hospcode, tpacode);
            GridView5.DataSource = ds.Tables["dt"];
            GridView5.DataBind();
            string cachekey = "HCbillmis_" + Session.SessionID;
            Cache.Insert(cachekey, ds.Tables["dt"], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            double totcase = 0;
            double totProcase = 0;
            double totVldcase = 0;
            string str1 = "";
            string str2 = "";
            string str3 = "";
            int nRows = ds.Tables["dt"].Rows.Count;
            for (int count = 0; count < nRows; count++)
            {
                str1 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(0).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                str2 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                if (str1.Length > 0)
                {
                    totcase += Convert.ToDouble(str1);
                }
                if (str2.Length > 0)
                {
                    totProcase += Convert.ToDouble(str2);
                }
            }
            Lblmsg.Text = Lblmsg.Text + "<br>" + "Overall REQ. AMT.(INR): " + totcase.ToString() + "<br>" + "Overall APP. AMT.(INR): " + totProcase.ToString();
            if (nRows < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            # endregion

        }
        finally
        {
            if (ds != null)
                ds.Dispose();
            if (objHCMISBAL != null) objHCMISBAL = null;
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
            gDt = objHCMISBAL.GenerateDefaultTPAReport(entitycode);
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
            gDt = objHCMISBAL.GenerateDefaultHospReport(entitycode);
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
            GVReportee.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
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
            //if (SchemeDDL.SelectedIndex > 0)
            //{
            //    scheme = SchemeDDL.SelectedValue.ToString();
            //}
            //if (TxtHealthCampId.Text.Trim() != "Enter Health Camp ID")
            //{
            //     CampId = TxtHealthCampId.Text.Trim().ToString();
            //}
            if (ddlHealthCampType.SelectedIndex > 0)
            {
                camptype = ddlHealthCampType.SelectedItem.Text.ToString();
            }
            //if (ddlTPA.SelectedIndex > 0)
            //{
            //    TpaCode = ddlTPA.SelectedValue.ToString();
            //}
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

            //if (DdlCardType.SelectedIndex > 0)
            //{
            //    CardType = DdlCardType.SelectedItem.Text.Trim();
            //}
           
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
            globalDataTable = objHCMISBAL.SearchMISReport(entitycode, entitytype, HospZone, CardType, HospCode, status, Village, Taluk, entitycode, FromDate, ToDate, scheme, camptype, CampId);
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

    private void ReporteeMis()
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
            string Gender = "";
            string specialityId = "";
            string provdiagnosis = "";
            string Age1 = "";
            string Age2 = "";
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    Age1 = arInfo[0].ToString();
                    Age2 = arInfo[1].ToString();
                }
            }
            GVReportee.Visible = true;
            GridView1.Visible = false;
            GridView2.Visible = true;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
           
            string Cachkey = "HCAttendeeMIS_" + Session.SessionID;
            //if (SchemeDDL.SelectedIndex > 0)
            //{
            //    scheme = SchemeDDL.SelectedValue.ToString();
            //}
            //if (TxtHealthCampId.Text.Trim() != "Enter Health Camp ID")
            //{
            //   CampId = TxtHealthCampId.Text.Trim().ToString();
            //}
            if (ddlHealthCampType.SelectedIndex > 0)
            {
                camptype = ddlHealthCampType.SelectedItem.Text.ToString();
            }
            //if (ddlTPA.SelectedIndex > 0)
            //{
            //    TpaCode = ddlTPA.SelectedValue.ToString();
            //}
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
            if (DdlDistrict.SelectedIndex > 0)
            {
                District = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (ddlHCTaluk.SelectedIndex > 0)
            {
                Taluk = ddlHCTaluk.SelectedItem.Text.Trim();
            }
            if (DdlCardType.SelectedIndex > 0)
            {
                CardType = DdlCardType.SelectedItem.Text.Trim();
            }

            //if (DDLGender.SelectedIndex > 0)
            //{
            //    Gender = DDLGender.SelectedItem.Text.Trim();
            //    if (Gender == "Male")
            //        Gender = "M";
            //    if (Gender == "Female")
            //        Gender = "F";
            //}
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
            //if (ddlspeciality.SelectedIndex > 0)
            //{
            //    specialityId = ddlspeciality.SelectedItem.Value.Trim();
            //}
            //if (DdlPatientType.SelectedIndex > 0)
            //{
            //    PatientType = DdlPatientType.SelectedItem.Text.ToString();
            //}
            //if (DDLFinalDiagnosis.SelectedIndex > 0)
            //{
            //    FinalDiagnosis = DDLFinalDiagnosis.SelectedItem.Text.Trim();
            //}
           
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
            globalDataTable = objHCMISBAL.AttendeeMISReport(entitycode, entitytype, TpaCode, HospZone, CardType, HospCode, Village, Taluk, FromDate, ToDate, scheme, camptype, CampId, PatientType, FinalDiagnosis, provdiagnosis, specialityId, Gender, Age1, Age2);
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
            if (objMISBAL != null) objMISBAL = null;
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
               // oDt.Columns["PAYER_CODE"].ColumnName = "Payer";
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital Name";
                oDt.Columns["HEALTH_CAMP_TYPE"].ColumnName = "HealthCamp Type";
                oDt.Columns["HOSPITAL_ZONE"].ColumnName = "Hospital Zone";
                oDt.Columns["HC_TALUK"].ColumnName = "Taluk";
                oDt.Columns["HC_VILLAGE"].ColumnName = "Village";
                oDt.Columns["HC_DATE_FROM1"].ColumnName = "Camp Date From";
                oDt.Columns["HC_DATE_TO1"].ColumnName = "Camp Date To";
                oDt.Columns["SUBMIT_STATUS"].ColumnName = "Camp Status";
                oDt.Columns["SUBMIT_BY"].ColumnName = "Camp Scheduled By";
                oDt.Columns["TOTOALATTENDESSREF"].ColumnName = "Total No of Attendees Refereed";
                oDt.Columns["TOTOALATTENDESSNONREF"].ColumnName = "Total No of Attendees Non Refered";
                oDt.Columns["TOTOALATTENDESS"].ColumnName = "Total No of Attendees";           
                oDt.Columns.Remove("ATTENDEEUPLOADEXCEL");

            }
            else if (SPMISType == "HealthCampAttendees")
            {
                string Cachkey = "HCAttendeeMIS_" + Session.SessionID;
                if (Cache[Cachkey] == null)
                {
                    ReporteeMis();
                }
                soDt = (DataTable)Cache[Cachkey];
                oDt = soDt.Copy();
                oDt.Columns["REFNO"].ColumnName = "Camp RefNo";
                oDt.Columns["TOTOALATTENDESSREF"].ColumnName = "Total No of Attendees Refereed";
                oDt.Columns["TOTOALATTENDESSNONREF"].ColumnName = "Total No of Attendees Non Refered";
                oDt.Columns["TOTOALATTENDESS"].ColumnName = "Total No of Attendees";
                //oDt.Columns["totalCLAIMAPP"].ColumnName = "Total No Of Claims Approved";
                //oDt.Columns["totalCLAIMAPPAMT"].ColumnName = "Total No Of Claims Approved Amount";
            }           

            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HealthCampMISReport.xls");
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
