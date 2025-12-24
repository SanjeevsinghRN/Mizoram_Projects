/*'**************************************************************************************************
'   File Name			: PPNMISData.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PPN Data MIS View
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 09/02/2011           Rex                     In Query replaced datetime by DATETIME_NEW Field
 * 14/02/2011           Rex                     Included 5 fields in expanded MIS. 
 * 19/02/2011           Rex                     Added Penalty Details in Expanded MIS (For Claim)
 * 25/02/2011           Rex                     Added City,Insurance Company in Expanded MIS For(Entity: T)
 * 10/10/2013           Nithya                  Enable/Disable the discharge type based on request type
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
using System.Threading;
using System.Globalization;
using System.IO;
//using OfficeOpenXml;

public partial class CGHS_PPNMISData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int totalsize = 15;//default last 15 Days
    int CacheExp = 10;
    string policyid = "0";
    NewEntityBAL objNewEntity = new NewEntityBAL();
    HelperBAL objHelper = new HelperBAL();
    MasterVillageBAL objMasterVillage = new MasterVillageBAL();
    EntityMemberDistrictBAL objMemberDistrict = new EntityMemberDistrictBAL();
    MasterCardBAL objMasterCard = new MasterCardBAL();
    FamilyMasterBAL objFamily = new FamilyMasterBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidator = new EnablePayerValidatorRoleBAL();
    ZoneBAL objZone = new ZoneBAL();
    ClaimsBAL objClaim = new ClaimsBAL();
    PayerNewAgentBAL objPayerNewAgent = new PayerNewAgentBAL();
    MISBAL objMISBAL = new MISBAL();
    PreAuthBAL objPreAuth = new PreAuthBAL();
    PenaltyMasterBAL objPenaltyMaster = new PenaltyMasterBAL();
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
                //Http Execution Timeout 
                Server.ScriptTimeout = 200;
                ObjectDataSource1.SelectMethod = "Select";
                GridView1.DataSourceID = "ObjectDataSource1";

                string entitytype = Convert.ToString(Session["entitytype"]);
                Lblmsg.Text = "";

                switch (entitytype)
                {
                    case "H":
                        ObjectDataSource1.TypeName = "HospReports";
                        break;
                    case "T":
                        ObjectDataSource1.TypeName = "TPAReports";
                        break;
                    case "HS":
                        ObjectDataSource1.TypeName = "HSReports";
                        break;
                    case "I":
                        ObjectDataSource1.TypeName = "InsuranceReport";
                        break;
                    case "D":
                        break;
                    case "C":
                        break;
                    case "P":
                        break;
                    case "B":
                        break;
                }
                if (!IsPostBack)
                {
                    ViewState["btntype"] = "";
                    string entitycode = Session["entitycode"].ToString();
                    switch (entitytype)
                    {
                        case "H":
                            LblH.Visible = false;
                            HospitalDDL.Visible = false;
                            FillTpaDdl();
                            //GenerateDefaultHospReport();
                            BtnRTA.Visible = false;
                            Expandmis.Visible = true;
                            getHospZone();
                            BtmPaqckageMIS.Visible = false;
                            break;
                        case "T":
                            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                            {
                                GridView1.Columns[16].Visible = true;
                                GridView1.Columns[17].Visible = true;
                                BtmPaqckageMIS.Visible = false;
                                BtnMaternity.Visible = false;
                            }
                            Expandmis.Visible = true;
                            LblPayer.Visible = true;
                            LblPayer.Text = "Insurance";
                            ddlTPA.Visible = true;
                            FillHospDdl();
                            //GenerateDefaultTPAReport();                            
                            getTPAZOne();
                            break;
                        case "HS":
                            Expandmis.Visible = true;
                            FillAllHospTpa();
                            //GenerateHSReport();
                            getHospZone();
                            break;
                        case "I":
                            Expandmis.Visible = true;
                            FillAllInsuranceTpa();
                            //GenerateINSReport();
                            getHospZone();
                            break;
                        case "D":
                            break;
                        case "C":
                            break;
                        case "P":
                            break;
                        case "B":
                            break;
                    }
                    string Cachkey = "";
                    switch (entitytype)
                    {
                        case "T":
                            Cachkey = "PPNtpaR_" + Session.SessionID;
                            break;
                        case "H":
                            Cachkey = "PPNHR_" + Session.SessionID;
                            break;
                        case "HS":
                            Cachkey = "PPNHSMIS_" + Session.SessionID;
                            break;
                        case "I":
                            Cachkey = "PPNINSMIS_" + Session.SessionID;
                            break;
                    }
                    Cache.Remove(Cachkey);

                    DDLAgeGroup.Items.AddRange(objHelper.GetAgeGroup());

                    //commented by Nithya on 10-12-2013
                    /*ListItem[] status = objHelper.GetTpastatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    status = objHelper.GetHospitalStatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    statusDDL.Items.Insert(0, "All status");*/

                    //added by Nithya on 10-12-2013
                    fillStatus();  

                    fillTAT();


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
                        DdlDistrict.Visible = true;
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
                    cachekey = entitycode + "EnablePayerCardType";
                    if (Cache[cachekey] == null)
                    {
                        objMasterCard.GetCardType(entitycode);
                    }
                    string cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        lblcardType.Visible = true;
                        DdlCardType.Visible = true;
                        TR_FamilyCardType.Visible = true;
                        cachekey = entitycode + "_PayerCardType";
                        if (Cache[cachekey] == null)
                        {
                            objMasterCard.GetCardType(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];

                        DdlCardType.DataSource = dt;
                        DdlCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlCardType.DataBind();

                        DdlCardType.Items.Insert(0, "Select CardType");
                        DdlCardType.Items[0].Value = "0";

                    }

                    cachekey = entitycode + "EnablePayerFamilyType";
                    if (Cache[cachekey] == null)
                    {
                        objFamily.GetFamilyType(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        lblFamilyType.Visible = true;
                        DdlFamilyType.Visible = true;
                        TR_FamilyCardType.Visible = true;

                        cachekey = entitycode + "_PayerFamilyType";
                        if (Cache[cachekey] == null)
                        {
                            objFamily.GetFamilyType(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlFamilyType.DataSource = dt;
                        DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlFamilyType.DataBind();

                        DdlFamilyType.Items.Insert(0, "Select Family Type");
                        DdlFamilyType.Items[0].Value = "0";
                    }

                    cachekey = "PISEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        objEnablePayerValidator.isPayerPlatformEnable(entitycode);
                    }
                    bool isPISEnable = (bool)Cache[cachekey];
                    if (isPISEnable)
                    {
                        // TR_Agent.Visible = true;
                        LblAgent.Visible = true;
                        DDLAgent.Visible = true;
                    }
                    FillAgents();
                    ddlDischargetype.Items.AddRange(objHelper.GetDischargeType());
                }
            }
        }
        catch (ThreadAbortException ex)
        {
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
            if (dt != null)
                dt.Dispose();
        }
    } 

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string Cachkey = "";
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            InsertMIS_DownoloadTrail();

            //switch (entitytype)
            //{
            //    case "H":
            //        Cachkey = "PPNHR_" + Session.SessionID;
            //        if (Cache[Cachkey] == null)
            //        {
            //            SearchMISReport();
            //        }
            //        break;
            //    case "T":
            //        Cachkey = "PPNtpaR_" + Session.SessionID;
            //        if (Cache[Cachkey] == null)
            //        {
            //            SearchMISReport();
            //        }
            //        break;
            //    case "HS":
            //        Cachkey = "PPNHSMIS_" + Session.SessionID;
            //        if (Cache[Cachkey] == null)
            //        {
            //            SearchMISReport();
            //        }
            //        break;
            //    case "I":
            //        Cachkey = "PPNINSMIS_" + Session.SessionID;
            //        if (Cache[Cachkey] == null)
            //        {
            //            SearchMISReport();
            //        }
            //        break;
            //}
            //soDt = new DataTable();
            //soDt = (DataTable)Cache[Cachkey];
            //oDt = new DataTable();
            //oDt = soDt.Copy();
            if (ViewState["btntype"] == "")
            {
                ViewState["btntype"] = "GenerateMIS";
            }
            if  ((ViewState["btntype"].ToString().Trim()) == "CaseVolumeMIS")
            {
                //soDt = (DataTable)ViewState["Exceldt"];
                soDt = (DataTable)Session["Exceldt"];
                oDt = soDt.Copy();
                switch (entitytype)
                {
                    case "T":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "H":
                        if (oDt.Columns.Contains("PAYER"))
                        {
                            oDt.Columns["PAYER"].ColumnName = "Payer";
                        }

                        break;
                    case "HS":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("TPACODE");
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "I":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("TPACODE");
                        oDt.Columns.Remove("HOSPCODE");
                        //oDt.Columns.Remove("AGEGROUP");
                        break;
                }
                oDt.Columns["total"].ColumnName = "#Total Requests";
                oDt.Columns["processed"].ColumnName = "#Processed";
                if (oDt.Columns.Contains("validated"))
                {
                    //oDt.Columns["validated"].ColumnName = "#Validated";
                    oDt.Columns.Remove("validated");
                }
            }
            else if ((ViewState["btntype"].ToString().Trim()) == "BillMIS")
            {
                //soDt = (DataTable)ViewState["Exceldt"];
                soDt = (DataTable)Session["Exceldt"];
                oDt = soDt.Copy();
                switch (entitytype)
                {
                    case "T":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "H":
                        //Changes Done by Nithya on 10-12-2013
                        //oDt.Columns["tpa"].ColumnName = "Payer";
                        if (oDt.Columns.Contains("tpa"))
                        {
                            oDt.Columns["tpa"].ColumnName = "Payer";
                        }
                        //oDt.Columns.Remove("TPACODE");                        
                        if (oDt.Columns.Contains("TPACODE"))
                        {
                            oDt.Columns.Remove("TPACODE");
                        }
                        //oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "HS":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "I":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        //oDt.Columns.Remove("AGEGROUP");
                        break;
                }
                if (oDt.Columns.Contains("DAY"))
                {
                    oDt.Columns["DAY"].ColumnName = "Date";
                }
                oDt.Columns["reqamt"].ColumnName = "BILL. AMT.";
                oDt.Columns["appamt"].ColumnName = "APP. AMT.";
                
            }
            else if ((ViewState["btntype"].ToString().Trim()) == "PaqckageMIS")
            {
                //soDt = (DataTable)ViewState["Exceldt"];
                soDt = (DataTable)Session["Exceldt"];
                oDt = soDt.Copy();
                oDt.Columns["PACKAGE_PRO"].ColumnName = "Package Name";
                oDt.Columns["volume"].ColumnName = "Volume";
                oDt.Columns["reqamt"].ColumnName = "Bill. AMT.";
                oDt.Columns["appamt"].ColumnName = "APP. AMT.";
            }
            
            else if((ViewState["btntype"].ToString().Trim()) == "MaternityMIS")
            {
                //soDt = (DataTable)ViewState["Exceldt"];
                soDt = (DataTable)Session["Exceldt"];
                oDt = soDt.Copy();
                switch (entitytype)
                {
                    case "T":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "H":
                        oDt.Columns["tpa"].ColumnName = "Payer";
                        oDt.Columns.Remove("HOSPNAME");
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "HS":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "I":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("HOSPCODE");
                        //oDt.Columns.Remove("AGEGROUP");
                        break;
                }
                oDt.Columns["Total"].ColumnName = "Volume";
                oDt.Columns["LCS"].ColumnName = "#LCS";
                oDt.Columns["NORMALDEL"].ColumnName = "#Normal";
                oDt.Columns["reqamt"].ColumnName = "Bill. AMT.";
                oDt.Columns["appamt"].ColumnName = "APP. AMT.";
            }
            else if ((ViewState["btntype"].ToString().Trim()) == "GenerateMIS")
            {
                //soDt = (DataTable)ViewState["Exceldt"];
                //soDt = (DataTable)Session["Exceldt"];
                switch (entitytype)
                {
                    case "T":
                        Cachkey = "PPNtpaR_" + Session.SessionID;
                        break;
                    case "H":
                        Cachkey = "PPNHR_" + Session.SessionID;
                        break;
                    case "HS":
                        Cachkey = "PPNHSMIS_" + Session.SessionID;
                        break;
                    case "I":
                        Cachkey = "PPNINSMIS_" + Session.SessionID;
                        break;
                }
                soDt = (DataTable)Cache[Cachkey];

                if (soDt == null)
                {
                    Lblmsg.Text = "Please Generate MIS and proceed to download";
                    return;
                }
                oDt = soDt.Copy();
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["PR_TPA"].ColumnName = "Payer";

                oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
                oDt.Columns["DATETIME"].ColumnName = "Submission Time";
                oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["TATI"].ColumnName = "TAT-I";
                oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App Amt(INR)";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["PR_SEX"].ColumnName = "Gender";
                oDt.Columns["PR_AGE"].ColumnName = "Age";
                oDt.Columns.Remove("DATEORDER1");
                oDt.Columns.Remove("DATEORDER");
                oDt.Columns.Remove("TIMEDIFF1");
                oDt.Columns.Remove("TIMEDIFF2");

                if (oDt.Columns.Contains("FAMILYCARDTYPE"))
                {
                    oDt.Columns["FAMILYCARDTYPE"].ColumnName = "Card Type";
                }
                if (oDt.Columns.Contains("VILLAGE"))
                {
                    oDt.Columns["VILLAGE"].ColumnName = "Patient Village";
                }
                if (oDt.Columns.Contains("DISTRICT"))
                {
                    oDt.Columns["DISTRICT"].ColumnName = "Patient District";
                }
                if (oDt.Columns.Contains("FAMILYTYPE"))
                {
                    oDt.Columns["FAMILYTYPE"].ColumnName = "Family Type";
                }
                if (oDt.Columns.Contains("AGENTNAME"))
                {
                    oDt.Columns["AGENTNAME"].ColumnName = "Agent Name";
                }
                if (oDt.Columns.Contains("AGEGROUP"))
                {
                    oDt.Columns["AGEGROUP"].ColumnName = "Age Group";
                }
                if (oDt.Columns.Contains("PR_TPAID"))
                {
                    oDt.Columns["PR_TPAID"].ColumnName = "Patient TPA ID";
                }
                //Added by Nithya on 3/6/2014 - implants used
                if (oDt.Columns.Contains("IMPLANTSNAME"))
                {
                    oDt.Columns["IMPLANTSNAME"].ColumnName = "Implants Name/Brand name/Model";
                }

                if (oDt.Columns.Contains("AGENTCODE"))
                {
                    oDt.Columns.Remove("AGENTCODE");
                }
                switch (entitytype)
                {
                    case "T":
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            if (oDt.Columns.Contains("DATEORDER2"))
                                oDt.Columns.Remove("DATEORDER2");
                        }
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("TAT_V");
                        oDt.Columns.Remove("VALID_TIME");
                        oDt.Columns.Remove("PAYER");
                        break;
                    case "H":
                        if (oDt.Columns.Contains("IP_OPNO")) oDt.Columns.Remove("IP_OPNO");
                        oDt.Columns.Remove("HOSPNAME");

                        break;
                    case "HS":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("TPACODE");
                        oDt.Columns.Remove("HOSPCODE");
                        break;
                    case "I":
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                        oDt.Columns.Remove("TPACODE");
                        oDt.Columns.Remove("HOSPCODE");
                        //oDt.Columns.Remove("AGEGROUP");
                        break;
                }


            }
            string strBody =objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
            //Response.End();

            /*
            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("Reports");
                workSheet.Cells["A1"].LoadFromDataTable(oDt, true, OfficeOpenXml.Table.TableStyles.None);

                workSheet.Cells[1, 1, 1, oDt.Columns.Count].Style.Font.Bold = true;
                //workSheet.Tables[0].ShowFilter = false;

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", string.Format("attachment;  filename={0}","MISReport.xlsx"));
                Response.BinaryWrite(excelPackage.GetAsByteArray());
		Response.Flush();
        	Response.End();
            }*/


        }
        catch (ThreadAbortException ex)
        {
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
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    } 

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        string userid = Session["userid"].ToString();
        try
        {
            GridView1.Visible = true;
            GridView2.Visible = false;
            GridView3.Visible = false;
            if (DdlDateFilter.Text != "FST")
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string cachekey = entitycode + "EnablePayerDistrict";
                if (Cache[cachekey] == null)
                {
                    objMemberDistrict.GetPayerDistrict(entitycode);
                }
                string villageenable = Convert.ToString(Cache[cachekey]);
                if (villageenable == "Y")
                {
                    GridView1.Columns[7].Visible = true;
                }
                cachekey = entitycode + "EnablePayerVillage";
                if (Cache[cachekey] == null)
                {
                    objMasterVillage.GetPayerVillage(entitycode);
                }
                villageenable = Convert.ToString(Cache[cachekey]);
                if (villageenable == "Y")
                {
                    GridView1.Columns[8].Visible = true;
                }

                cachekey = entitycode + "EnablePayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamily.GetFamilyType(entitycode);
                }
                string cardtypeenable = Convert.ToString(Cache[cachekey]);
                if (cardtypeenable == "Y")
                {
                    GridView1.Columns[9].Visible = true;
                }

                cachekey = entitycode + "EnablePayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCard.GetCardType(entitycode);
                }
                cardtypeenable = Convert.ToString(Cache[cachekey]);
                if (cardtypeenable == "Y")
                {
                    GridView1.Columns[10].Visible = true;
                }

                cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    objEnablePayerValidator.isPayerPlatformEnable(entitycode);
                }
                bool isPISEnable = (bool)Cache[cachekey];
                if (isPISEnable)
                {
                    GridView1.Columns[11].Visible = true;
                }
                SearchMISReport();
                ViewState["btntype"] = "GenerateMIS";
            }
            else
            {
                Lblmsg.Text = "Please Use 'First Submission Time' for Expanded MIS Only !!";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + userid + "->" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + userid + "->" + ex.ToString() + " userid seems to be an Exception. Please inform the IT Team!!");
        }
       
    } 

    protected void GridView1_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string Cachkey = "";
        string entitytype = Session["entitytype"].ToString();
        try
        {
            switch (entitytype)
            {
                case "H":
                    Cachkey = "PPNHR_" + Session.SessionID;
                    if (Cache[Cachkey] == null)
                    {
                        SearchMISReport();
                    }
                    break;
                case "T":
                    Cachkey = "PPNtpaR_" + Session.SessionID;
                    if (Cache[Cachkey] == null)
                    {
                        SearchMISReport();
                    }
                    break;
                case "HS":
                    Cachkey = "PPNHSMIS_" + Session.SessionID;
                    if (Cache[Cachkey] == null)
                    {
                        SearchMISReport();
                    }
                    break;
                case "I":
                    Cachkey = "PPNINSMIS_" + Session.SessionID;
                    if (Cache[Cachkey] == null)
                    {
                        SearchMISReport();
                    }
                    break;
            }
            GridView1.PageIndex = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    } 

    protected void BtnCaseVolume_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["abc"] = "CaseVolume";
            casevolumeReport();
            ViewState["btntype"] = "CaseVolumeMIS";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCaseVolume_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnCaseVolume_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    } 

    protected void Btnbillmis_Click(object sender, EventArgs e)
    {
        try
        {  
            billmisReport();
            ViewState["btntype"] = "BillMIS";
        }
        catch (ThreadAbortException ex)
        {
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

    protected void Expandmis_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        //string commonquery = "";
        string userid = Session["userid"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        string msssg = ddlTAT.SelectedValue.Trim();
        string str1 = "";
        string str2 = "";
        string age1 = "";
        string age2 = "";
        string FamilyType = "";
        string CardType = "";
        string GroupID = "";
        string BranchZone = "";
        string BranchCode = "";
        string PolicyType = "";
        string Corporate = "";
        string MembType = "";
        string status = "";
        string Village = "";
        string District = "";
        string Gender = "";
        string TpaCode = "";
        string InsCode = "";
        string HospCode = "";
        string AgentCode = "";
        string TpaZone = "";
        string FromDate = "";
        string ToDate = "";
        string TAT="";
        string RequestType="";
        string timetype = "";
        string viewname = Session["getview"].ToString();
        string userrole = Convert.ToString(Session["userrole"]);
        try
        {
            InsertMIS_DownoloadTrail();

            if (txtFromDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtFromDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('From Date format is wrong.');", true);
                    return;
                }
            }
            if (txtToDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtToDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('To Date format is wrong.');", true);
                    return;
                }
            }
            string dateSearchCommand = ValidateDates();

            if (RequestTypeDDL.SelectedIndex > 0)
            {
                RequestType = RequestTypeDDL.SelectedItem.Text.ToString();
            }
            if (DdlDateFilter.SelectedIndex > -1)
            {
                timetype = DdlDateFilter.SelectedValue;
            }
            if (ddlTAT.SelectedIndex > 0)
            {
                TAT = ddlTAT.SelectedValue.ToString();
                string info = ddlTAT.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = info.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    str1 = arInfo[0].ToString();
                    str2 = arInfo[1].ToString();
                }
            }
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }

            if (ddlTPA.SelectedIndex > 0)
            {
                TpaCode = ddlTPA.SelectedValue.ToString();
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

            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }

            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }
            
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
           
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.ToString();
            }
            string DischargeType = ddlDischargetype.SelectedIndex > 0 ? ddlDischargetype.SelectedItem.Text : string.Empty;

            if (entitytype == "T" || entitytype == "H")
            {
                string insurance = string.Empty;
                string subCategory = string.Empty;
                timetype = timetype == "BT" ? string.Empty : timetype;
                if (entitytype == "H")
                {
                    HospCode = entitycode;
                    entitycode = TpaCode; 
                }
                if (entitytype == "T")
                {
                    insurance = TpaCode;
                }

                soDt = objClaim.ExpandedMIS(RequestType, entitytype, entitycode, HospCode, userrole, InsCode, TpaZone, status, Gender, Village, insurance, FamilyType, CardType, subCategory, DischargeType, age1, age2, timetype, str1, str2, FromDate, ToDate);
            }
            else
            {
                soDt = objClaim.ExpandMIS(entitycode, entitytype, msssg, str1, str2, TpaZone, age1, age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, HospCode, InsCode, AgentCode, FromDate, ToDate, dateSearchCommand, viewname, RequestType, timetype, DischargeType, "", userrole);
            }

            oDt = new DataTable();
            oDt = soDt.Copy();
            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["FIRSTDATE"].ColumnName = "First Submission Time";
                oDt.Columns["DATETIME"].ColumnName = "Submission Time";
                oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";
                oDt.Columns["PR_CORP"].ColumnName = "Corporate";
                oDt.Columns["adate"].ColumnName = "Admission Date";
                oDt.Columns["DDATE"].ColumnName = "Discharged Date";
                oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["VID"].ColumnName = "Validator";
                oDt.Columns["VALID_TIME"].ColumnName = "Validation Time";
                oDt.Columns["VALIDATOR_REMARKS"].ColumnName = "Validator Remarks";
                oDt.Columns["PAYER_REMARKS"].ColumnName = "Payer Remarks";
                oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
                oDt.Columns["pr_add"].ColumnName = "Patient Address";
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App Amt.";
                oDt.Columns["ip_opno"].ColumnName = "Patient IPOP No";
                oDt.Columns["PDIAGNOSIS1"].ColumnName = "Provisional Diagnosis";

                oDt.Columns["TATI"].ColumnName = "TAT-I";
                oDt.Columns["TAT_V"].ColumnName = "TAT-V";
                oDt.Columns.Remove("DATEORDER");
                oDt.Columns.Remove("DATEORDER1");
                oDt.Columns.Remove("DATEORDER2");
                oDt.Columns.Remove("TIMEDIFF1");
                oDt.Columns.Remove("TIMEDIFF2");
                oDt.Columns.Remove("PR_TPA");


            }
            else
            {
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {

                    //oDt.Columns.Remove("fstsubtime");
                    oDt.Columns["fstsubtime"].ColumnName = "First Submission Time";
                    oDt.Columns.Remove("billamt");
                    oDt.Columns["PREAUTHAMT"].ColumnName = "Preauth Amt.";

                }
                else
                {

                    oDt.Columns["fstsubtime"].ColumnName = "First Submission Time";
                    oDt.Columns["billamt"].ColumnName = "Bill Amt";

                }
                //update column name in excel file
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["pr_sex"].ColumnName = "Gender";
                oDt.Columns["PR_AGE"].ColumnName = "Patient Age";
                //---------26/09/2013--
				oDt.Columns["PR_MOBILE"].ColumnName = "Mobile";
                //--------------------
                oDt.Columns["PR_CORP"].ColumnName = "Corporate/Cooperative Society";
                oDt.Columns["adate"].ColumnName = "Admission Date";
                oDt.Columns["DDATE"].ColumnName = "Discharged Date";
                oDt.Columns["pr_polno"].ColumnName = "Card No.";
                oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";
                oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
                oDt.Columns["datetime"].ColumnName = "Submission Time";
                oDt.Columns["POLTYPE"].ColumnName = "Policy Type";
                oDt.Columns["pr_add"].ColumnName = "Patient Address";
                oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
                oDt.Columns["TATI"].ColumnName = "TAT-I";
                oDt.Columns["ip_opno"].ColumnName = " Patient IPOP No";
                oDt.Columns["PDIAGNOSIS1"].ColumnName = "Provisional Diagnosis";
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "Final App Amt.";
                }
                else
                {
                    oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App Amt.";
                }
                //Remove column name in excel file
                //oDt.Columns.Remove("DATEORDER");
                //oDt.Columns.Remove("HOSPCODE");

                //Added by Nithya on 3/6/2014 - implants used
                if (oDt.Columns.Contains("IMPLANTSNAME"))
                {
                    oDt.Columns["IMPLANTSNAME"].ColumnName = "Implants Name/Brand name/Model";
                }
                //Added by Nithya on 5/12/2014 - enrolment type
                if (oDt.Columns.Contains("EnrolementTypeDescDisp"))
                {
                    oDt.Columns["EnrolementTypeDescDisp"].ColumnName = "Enrolled Type";
                }
                //Added by Nithya on 7/5/2015 - cancel with need more info
                if (oDt.Columns.Contains("CANCELLATIONTYPE"))
                {
                    oDt.Columns["CANCELLATIONTYPE"].ColumnName = "Cancellation Type in DMO";
                }

                if (oDt.Columns.Contains("VCANCELLATIONTYPE"))
                {
                    oDt.Columns["VCANCELLATIONTYPE"].ColumnName = "Cancellation Type in Validator";
                }

                if (oDt.Columns.Contains("TREATMENT_TYPE"))
                {
                    oDt.Columns["TREATMENT_TYPE"].ColumnName = "Treatment Type";
                }

                if (oDt.Columns.Contains("SURGERYDATE"))
                {
                    oDt.Columns["SURGERYDATE"].ColumnName = "Surgery Date";
                }

                if (oDt.Columns.Contains("ICD1"))
                {
                    oDt.Columns["ICD1"].ColumnName = "ICD Code";
                }

                if (oDt.Columns.Contains("AADHAR_CARD_NO"))
                {
                    oDt.Columns.Remove("AADHAR_CARD_NO");
                }
                if (oDt.Columns.Contains("PACKAGE_PRO"))
                {
                    oDt.Columns["PACKAGE_PRO"].ColumnName = "Package/Procedure Name";
                }
                if (oDt.Columns.Contains("PKG_CATEGORY"))
                {
                    oDt.Columns["PKG_CATEGORY"].ColumnName = "Speciality";
                }
            }
            switch (entitytype)
            {
                case "H":
                    oDt.Columns.Remove("hospadd");
                    oDt.Columns["pr_tpa"].ColumnName = "Payer";
                    //if (RequestTypeDDL.SelectedIndex > 0)
                    //{
                    //    RequestType = RequestTypeDDL.SelectedItem.Text.ToString();
                    //}
                    if (RequestType.ToLower() == "claims")
                    {
                        oDt.Columns.Remove("APVR_BY");
                        oDt.Columns.Remove("CMO_BY");
                        oDt.Columns.Remove("CLAIMHEAD_BY");
                    }
                    else
                    {
                        oDt.Columns.Remove("Approved By");
                        oDt.Columns.Remove("CMO ID");
                        oDt.Columns.Remove("VID");
                    }
                    if (oDt.Columns.Contains("agentname")) oDt.Columns.Remove("agentname");
                    break;
                case "T":
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        oDt.Columns.Remove("hospadd");
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                    }
                    else
                    {
                        oDt.Columns["hospadd"].ColumnName = "Hospital Address";
                        oDt.Columns["HOSPNAME"].ColumnName = "Hospital";

                        oDt.Columns["village"].ColumnName = "Patient Village";
                        oDt.Columns["district"].ColumnName = "Patient District";
                        oDt.Columns["Familycardtype"].ColumnName = "Card Type";
                        oDt.Columns["FAMILYTYPE"].ColumnName = "Family Type";

                        String cachekey = "PISEnable_" + entitycode;
                        if (Cache[cachekey] == null)
                        {
                            objEnablePayerValidator.isPayerPlatformEnable(entitycode);
                        }
                        bool isPISEnable = (bool)Cache[cachekey];

                        if (isPISEnable != true)
                        {
                            if (oDt.Columns.Contains("agentname"))  
                                oDt.Columns.Remove("agentname");
                        }

                        if (oDt.Columns.Contains("agentname"))
                        {
                            oDt.Columns["agentname"].ColumnName = "Agent Name";
                        }



                        // Changed By Rex

                        oDt.Columns["MEMBCATEGORY"].ColumnName = "Member Caste/Category";
                        oDt.Columns["EMPLOYER_VILLAGE"].ColumnName = "Corporate/Cooperative Society Village";
                        oDt.Columns["EMPLOYER_TALUK"].ColumnName = "Corporate/Cooperative Society Taluk";
                        oDt.Columns["EMPLOYER_DISTRICT"].ColumnName = "Corporate/Cooperative Society District";
                        oDt.Columns["RELATION"].ColumnName = "Relation with Primary Insured/Main Member";
                        oDt.Columns["EMP_OCCUPATION"].ColumnName = "Main Member Occupation";
                        oDt.Columns["ROOMTYPE"].ColumnName = "Room/Ward Type";
                        oDt.Columns["ProposedLineTreatment"].ColumnName = "Proposed Line of Treatment";
                        oDt.Columns["REMARKS"].ColumnName = "Remarks";
                        //oDt.Columns["PACKAGE_PRO"].ColumnName = "Package/Procedure Name";
                        oDt.Columns["PACKAGE_RATE"].ColumnName = "Package/Procedure Rate";

						//added on 05/06/2013 for multiple procedure capping
                        oDt.Columns["PACKAGE_PROC2"].ColumnName = "Package/Procedure Name 2";
                        oDt.Columns["PACKAGE_RATE2"].ColumnName = "Package/Procedure Rate 2";

                        oDt.Columns["PACKAGE_PROC3"].ColumnName = "Package/Procedure Name 3";
                        oDt.Columns["PACKAGE_RATE3"].ColumnName = "Package/Procedure Rate 3";

                        oDt.Columns["PACKAGE_PROC4"].ColumnName = "Package/Procedure Name 4";
                        oDt.Columns["PACKAGE_RATE4"].ColumnName = "Package/Procedure Rate 4";

                        oDt.Columns["PACKAGE_PROC5"].ColumnName = "Package/Procedure Name 5";
                        oDt.Columns["PACKAGE_RATE5"].ColumnName = "Package/Procedure Rate 5";
                        //until here
                        oDt.Columns["EMPLOYEENAME"].ColumnName = "Main Member/Employee";
                        oDt.Columns["PREM_RECIEPTNO"].ColumnName = "Premium Paid Receipt Number";
                        oDt.Columns["ADAILMENT"].ColumnName = "Chief Complaints / Admission Ailment";
                        oDt.Columns["TREATDOCTOR"].ColumnName = "Treating Doctor";
                        oDt.Columns["PATIENTID"].ColumnName = "Doctor Registration No";
                        
                        if (oDt.Columns.Contains("TREATDOCTOR_DESIGN"))
                        {
                            oDt.Columns["TREATDOCTOR_DESIGN"].ColumnName = "Doctors Specialization";
                        }

                        oDt.Columns["city"].ColumnName = "City/Location";
                        oDt.Columns["PR_INSCOMP"].ColumnName = "Insurance Company ";



                        if (oDt.Columns.Contains("PR_TPAID"))
                        {
                            oDt.Columns["PR_TPAID"].ColumnName = "Patient TPA ID";
                        }
                        if (oDt.Columns.Contains("APVR_AMT"))
                        {
                            oDt.Columns["APVR_AMT"].ColumnName = "Approver App Amt.";
                        }
                        if (oDt.Columns.Contains("CMO_AMT"))
                        {
                            oDt.Columns["CMO_AMT"].ColumnName = "CMO App Amt.";
                        }
                        if (oDt.Columns.Contains("CLAIMHEAD_AMT"))
                        {
                            oDt.Columns["CLAIMHEAD_AMT"].ColumnName = "Claims Head App Amt.";
                        }


                        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                        {
                            oDt.Columns["BILLTOT"].ColumnName = "Claims Bill Amt.";

                            oDt.Columns["CMODIFF_AMT"].ColumnName = "CMO Diff Amt.";
                            oDt.Columns["CLAIMHEADDIFF_AMT"].ColumnName = "Claims Head Diff Amt.";

                            string cachkey = entitycode + "_PenaltyMaster";
                            objPenaltyMaster.GetPenaltyMaster(entitycode);
                            dt = (DataTable)Cache[cachkey];
                            if (dt.Rows.Count == 0)
                            {
                                oDt.Columns.Remove("PENALTYAMT");
                                oDt.Columns.Remove("PENALTY");
                                oDt.Columns.Remove("NETPAYAMT");
                                oDt.Columns.Remove("DELAYSTARTRANGE");
                            }
                            if (oDt.Columns.Contains("PENALTYAMT"))
                            {
                                oDt.Columns["PENALTYAMT"].ColumnName = "Penalty Amt";
                            }
                            if (oDt.Columns.Contains("PENALTY"))
                            {
                                oDt.Columns["PENALTY"].ColumnName = "Penalty %";
                            }
                            if (oDt.Columns.Contains("NETPAYAMT"))
                            {
                                oDt.Columns["NETPAYAMT"].ColumnName = "Net Payable Amt";
                            }
                            if (oDt.Columns.Contains("DELAYSTARTRANGE"))
                            {
                                oDt.Columns["DELAYSTARTRANGE"].ColumnName = "Claims Submission Delay (>)";
                            }

                        }
                        //oDt.Columns["NK48BeneficiaryRefNo"].ColumnName = "NK48 Beneficiary Ref No";
                    }
                    break;
                case "HS":
                    oDt.Columns["hospadd"].ColumnName = "Hospital Address";
                    oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                    if (oDt.Columns.Contains("APVR_AMT"))
                    {
                        oDt.Columns["APVR_AMT"].ColumnName = "Approver App Amt.";
                    }
                    if (oDt.Columns.Contains("CMO_AMT"))
                    {
                        oDt.Columns["CMO_AMT"].ColumnName = "CMO App Amt.";
                    }
                    if (oDt.Columns.Contains("CLAIMHEAD_AMT"))
                    {
                        oDt.Columns["CLAIMHEAD_AMT"].ColumnName = "Claims Head App Amt.";
                    }

                    break;
                case "I":
                    if (oDt.Columns.Contains("APVR_AMT"))
                    {
                        oDt.Columns["APVR_AMT"].ColumnName = "Approver App Amt.";
                    }
                    if (oDt.Columns.Contains("CMO_AMT"))
                    {
                        oDt.Columns["CMO_AMT"].ColumnName = "CMO App Amt.";
                    }
                    if (oDt.Columns.Contains("CLAIMHEAD_AMT"))
                    {
                        oDt.Columns["CLAIMHEAD_AMT"].ColumnName = "Claims Head App Amt.";
                    }

                    break;
            }
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);
            //Response.End();

            /*
            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("Reports");
                workSheet.Cells["A1"].LoadFromDataTable(oDt, true, OfficeOpenXml.Table.TableStyles.None);

                workSheet.Cells[1, 1, 1, oDt.Columns.Count].Style.Font.Bold = true;
                //workSheet.Tables[0].ShowFilter = false;

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", string.Format("attachment;  filename={0}","ExpandedMISReport.xlsx"));
                Response.BinaryWrite(excelPackage.GetAsByteArray());
		Response.Flush();
        	Response.End();
            }*/

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + userid + "->" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + userid + "->" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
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

    protected void RequestTypeDDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //added by Nithya on 10-12-2013
            fillStatus();

            fillTAT();
			//added by Nithya on 10-10-2013
            if (RequestTypeDDL.SelectedItem.Text == "Claims")
            {
                ddlDischargetype.Enabled = true;
            }
            else
            {
                ddlDischargetype.SelectedIndex = 0;
                ddlDischargetype.Enabled = false;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("RequestTypeDDL_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("RequestTypeDDL_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    } 

    protected void BtnRTA_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
       
        string str1 = "";
        string str2 = "";
        string age1 = "";
        string age2 = "";
        string FamilyType = "";
        string CardType = "";
        string status = "";
        string Village = "";
        string District = "";
        string Gender = "";
        string TpaCode = "";
        string InsCode = "";
        string HospCode = "";
        string AgentCode = "";
        string TpaZone = "";
        string FromDate = "";
        string ToDate = "";
        string TAT = "";
        string RequestType = "";
        string timetype = "";
       
        try
        {
            string viewname = Session["getview"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            InsertMIS_DownoloadTrail();
            string dateSearchCommand = ValidateDates();
            if (RequestTypeDDL.SelectedIndex > 0)
            {
                RequestType = RequestTypeDDL.SelectedItem.Text.ToString();
            }
            if (DdlDateFilter.SelectedIndex > -1)
            {
                timetype = DdlDateFilter.SelectedValue;
            }
           if (ddlTAT.SelectedIndex > 0)
            {
                string info = ddlTAT.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = info.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    str1 = arInfo[0].ToString();
                    str2 = arInfo[1].ToString();
                }
            }
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TpaCode = ddlTPA.SelectedValue.ToString();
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

            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType = DdlFamilyType.SelectedItem.Text.Trim();
            }

            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }

            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }

            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode = DDLAgent.SelectedValue.ToString();
            }
            #region

            //            switch (entitytype)
//            {
//                case "T":
//                    if (ddlTPA.SelectedIndex > 0)
//                    {
//                        condition += " AND PR_INSCOMP=:tpacode";
//                    }
//                    if (HospitalDDL.SelectedIndex > 0)
//                    {
//                        condition += " AND hospcode=:hospcode";
//                    }
//                    if (statusDDL.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text == "Claims")
//                        {
//                            condition += " AND CLAIMSTATUS =:status";
//                        }
//                        else
//                        {
//                            condition += " AND preauthstatus =:status";
//                        }
//                    }
//                    if (DDLtpaZone.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(TPAZONE) =:tpazone ";
//                    }
//                    if (DdlVillage.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(village) =:village ";
//                    }

//                    if (DdlDistrict.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(district) =:district ";
//                    }

//                    if (DdlCardType.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(FAMILYCARDTYPE) =:cardtype ";
//                    }

//                    if (DdlFamilyType.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(FAMILYTYPE) =:cardtype ";
//                    }

//                    if (DDLGender.SelectedIndex > 0)
//                    {
//                        condition += " AND pr_sex =:vprsex ";
//                    }
//                    if (ddlTAT.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                        {
//                            condition += " and TO_NUMBER(claimprotime-claimsubtime)>=:vstr1 and TO_NUMBER(claimprotime-claimsubtime)<:vstr2 ";
//                        }
//                        else
//                        {
//                            condition += " and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)>=:vstr1 and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)<:vstr2 ";
//                        }
//                    }
//                    if (DDLAgeGroup.SelectedIndex > 0)
//                    {
//                        condition1 += " AND agegroup between ''||:age1||'' and ''||:age2||'' ";
//                    }
//                    if (DDLAgent.SelectedIndex > 0)
//                    {
//                        condition1 += " AND trim(z.AGENTCODE ) = :agent ";
//                    }


//                    if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                    {
//                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
//                        {
//                            //commonquery = @"SELECT a.*,TO_CHAR(b.CLAIMSUBTIME,'dd/MM/yyyy HH12:MI:SSAM') FirstDATE FROM ( " +
//                            //              "SELECT a.refno,pr_name,hospname ,pr_tpa,TPAZONE,PR_CORP,adate,ddate,TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))  timediff,(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440,3)) timediff1,ROUND(TO_NUMBER(claimprotime-claimsubtime)) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,TO_CHAR(b.VTIME,'dd/MM/yyyy HH12:MI:SS AM') VALID_TIME,b.vtime dateorder2 ,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(b.vtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) TAT_V,trim(BOTH '0'  FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(c.DISCHARGEDATE) - LENGTH(REPLACE(c.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(c.DISCHARGEDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),7,4)) BETWEEN 1900 AND 9999) THEN c.DISCHARGEDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(c.DISCHARGEDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(c.DISCHARGEDATE))- LENGTH(TRANSLATE(trim(UPPER(c.DISCHARGEDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+}{?><`-=][.,','1234567890/:AMP'))=0 THEN CASE WHEN LENGTH(trim(c.DISCHARGEDATE)) - LENGTH(REPLACE(trim(c.DISCHARGEDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),0,INSTR(trim(c.DISCHARGEDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),INSTR(trim(c.DISCHARGEDATE),'/',1,1)+1,INSTR(trim(c.DISCHARGEDATE),'/',1,2)-INSTR(trim(c.DISCHARGEDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(c.DISCHARGEDATE,INSTR(trim(c.DISCHARGEDATE),'/',1,2)+1,INSTR(trim(c.DISCHARGEDATE),'/',1,2)-INSTR(trim(c.DISCHARGEDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),INSTR(trim(c.DISCHARGEDATE),' ',1,1)+1,INSTR(trim(c.DISCHARGEDATE),':',1,1)-INSTR(trim(c.DISCHARGEDATE),' ',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(trim(c.DISCHARGEDATE),INSTR(trim(c.DISCHARGEDATE),':',1,1)+1,INSTR(trim(c.DISCHARGEDATE),' ',1,2)-INSTR(trim(c.DISCHARGEDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(c.DISCHARGEDATE),-2)) = 'AM' OR (SUBSTR(trim(c.DISCHARGEDATE),-2)) = 'PM') THEN SUBSTR(c.DISCHARGEDATE,0,INSTR(c.DISCHARGEDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(c.DISCHARGEDATE,INSTR(c.DISCHARGEDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(c.DISCHARGEDATE,INSTR(c.DISCHARGEDATE,':')+1,2)) ELSE TRIM(SUBSTR(c.DISCHARGEDATE,INSTR(c.DISCHARGEDATE,':')+1,2)) END ||':00'||SUBSTR(c.DISCHARGEDATE,LENGTH(TRIM(c.DISCHARGEDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN claimrespstatus  IS  NULL THEN ''  ELSE claim_remarks END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) " +
//                            //              "LEFT OUTER JOIN  TPACLAIMSINFO c ON(c.REFNO=a.refno)WHERE CLAIMSTATUS<>'UNSUBMITTED' AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " ) a ,CLAIMSHISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and a.refno is not null " + condition1 + "ORDER BY dateorder DESC ";
//                            commonquery = "SELECT a.*,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) FirstDATE FROM ( SELECT a.refno,pr_name,hospname ,pr_tpa,TPAZONE,PR_CORP,adate,ddate,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimprotime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimprotime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimprotime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimprotime,claimsubtime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,convert(varchar(10), b.VTIME,103)+' '+RIGHT(CONVERT(VARCHAR, b.VTIME,100),7)VALID_TIME,b.vtime dateorder2 ,CONVERT(varchar(6),DATEDIFF(second,b.vtime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,claimsubtime) % 60), 2)TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,(CASE WHEN LEN(c.DISCHARGEDATE) - LEN(REPLACE(c.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(c.DISCHARGEDATE,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(c.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(c.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(c.DISCHARGEDATE,7,4))AS INT)BETWEEN 1900 AND 9999) THEN c.DISCHARGEDATE+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(c.DISCHARGEDATE) BETWEEN 17 AND 22 THEN CASE WHEN LEN(c.DISCHARGEDATE)- LEN(UPPER(c.DISCHARGEDATE))=0  THEN CASE WHEN LEN(c.DISCHARGEDATE) - LEN(REPLACE(c.DISCHARGEDATE, ':', ''))=1 THEN CASE WHEN (SUBSTRING(c.DISCHARGEDATE,0,CAST(CHARINDEX('/',c.DISCHARGEDATE)-1 AS INT)) BETWEEN 1 AND 31) AND(SUBSTRING(c.DISCHARGEDATE,CHARINDEX('/',c.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',c.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',c.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1 AND 12)AND (SUBSTRING(c.DISCHARGEDATE,CHARINDEX('/',c.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',c.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',c.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1900 AND 9999) AND (SUBSTRING(c.DISCHARGEDATE,CHARINDEX(' ',c.DISCHARGEDATE,1)+1,CAST(CHARINDEX(':',c.DISCHARGEDATE,1)AS INT)-CAST(CHARINDEX(' ',c.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 1 AND 12) AND (SUBSTRING(c.DISCHARGEDATE,CHARINDEX(':',c.DISCHARGEDATE,1)+1,CAST(CHARINDEX(' ',c.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX(':',c.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 0 AND 59)AND((RIGHT(c.DISCHARGEDATE,2)) = 'AM' OR (RIGHT(c.DISCHARGEDATE,2)) = 'PM') THEN SUBSTRING(c.DISCHARGEDATE,0,CAST(CHARINDEX(':',c.DISCHARGEDATE) AS INT))+ CASE WHEN LEN(SUBSTRING(c.DISCHARGEDATE,CAST(CHARINDEX(':',c.DISCHARGEDATE)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(c.DISCHARGEDATE,CHARINDEX(':',c.DISCHARGEDATE)+1,2)) ELSE (SUBSTRING(c.DISCHARGEDATE,CHARINDEX(':',c.DISCHARGEDATE)+1,2)) END +':00'+ SUBSTRING(c.DISCHARGEDATE,LEN(c.DISCHARGEDATE)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,c.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,c.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,c.DISCHARGEDATE,103)) % 60), 2)TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN claimrespstatus  IS  NULL THEN ''  ELSE claim_remarks END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON ( a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID )LEFT OUTER JOIN  TPACLAIMSINFO c ON(c.REFNO=a.refno)WHERE CLAIMSTATUS<>'UNSUBMITTED' AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " ) a ,CLAIMSHISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and a.refno is not null " + condition1 + " ORDER BY dateorder DESC";
//                        }
//                        else
//                        {

//                            //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,village,district,FAMILYCARDTYPE,familytype,agentname FROM(SELECT g.*,h.hospadd,''fstsubtime,z.agentcode,z.agentname FROM( " +
//                            //                "SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))  timediff,(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440,3)) timediff1,ROUND(TO_NUMBER(claimprotime-claimsubtime)) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(b.DISCHARGEDATE) - LENGTH(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(b.DISCHARGEDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),7,4)) BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(b.DISCHARGEDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE))- LENGTH(TRANSLATE(trim(UPPER(b.DISCHARGEDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0  THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE)) - LENGTH(REPLACE(trim(b.DISCHARGEDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,INSTR(trim(b.DISCHARGEDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),'/',1,1)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(b.DISCHARGEDATE,INSTR(trim(b.DISCHARGEDATE),'/',1,2)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),' ',1,1)+1,INSTR(trim(b.DISCHARGEDATE),':',1,1)-INSTR(trim(b.DISCHARGEDATE),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),':',1,1)+1,INSTR(trim(b.DISCHARGEDATE),' ',1,2)-INSTR(trim(b.DISCHARGEDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'AM' OR (SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'PM') THEN SUBSTR(b.DISCHARGEDATE,0,INSTR(b.DISCHARGEDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) ELSE TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) END ||':00'||SUBSTR(b.DISCHARGEDATE,LENGTH(TRIM(b.DISCHARGEDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM  PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d left outer join PPN_PATADDINFO x on(d.refno=x.refno) WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=:ventitycode AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " )g " +
//                            //                 "LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID) where refno is not null " + condition1 + " ORDER BY dateorder DESC ) ";

//                            commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,village,district,FAMILYCARDTYPE,familytype,agentname FROM(SELECT g.*,h.hospadd,''fstsubtime,z.agentcode,z.agentname FROM( SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimprotime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimprotime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimprotime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimprotime,claimsubtime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,(CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(b.DISCHARGEDATE,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,7,4))AS INT)BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(b.DISCHARGEDATE) BETWEEN 17 AND 22 THEN CASE WHEN LEN(b.DISCHARGEDATE)- LEN(UPPER(b.DISCHARGEDATE))=0  THEN CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, ':', ''))=1 THEN CASE WHEN (SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX('/',b.DISCHARGEDATE)-1 AS INT)) BETWEEN 1 AND 31) AND(SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1 AND 12)AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1900 AND 9999) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(' ',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(':',b.DISCHARGEDATE,1)AS INT)-CAST(CHARINDEX(' ',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 1 AND 12) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(' ',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX(':',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 0 AND 59)AND((RIGHT(b.DISCHARGEDATE,2)) = 'AM' OR (RIGHT(b.DISCHARGEDATE,2)) = 'PM') THEN SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX(':',b.DISCHARGEDATE) AS INT))+ CASE WHEN LEN(SUBSTRING(b.DISCHARGEDATE,CAST(CHARINDEX(':',b.DISCHARGEDATE)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) ELSE (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) END +':00'+ SUBSTRING(b.DISCHARGEDATE,LEN(b.DISCHARGEDATE)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 60), 2)TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM  PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d left outer join PPN_PATADDINFO x on(d.refno=x.refno) WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " )g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC ";
//
//                        }
//                    }
//                    else
//                    {
//                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
//                        {
//                            //commonquery = @"SELECT a.*,TO_CHAR(TO_DATE(b.datetime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') FirstDATE FROM ( " +
//                            //              "SELECT a.refno,pr_name,hospname ,pr_tpa,TPAZONE,PR_CORP,adate,ddate,TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(authorizedtime),'MM/dd/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(datetime),'MM/dd/yyyy HH12:MI:SS AM'))) timediff,(ROUND(TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM')-(DATETIME_NEW))*1440,3)) timediff1,(ROUND(TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM')))*24)) timediff2,preauthstatus status, DATETIME_NEW dateorder,TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM') dateorder1,TO_CHAR(b.VTIME,'dd/MM/yyyy HH12:MI:SS AM') VALID_TIME,b.vtime dateorder2,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(b.vtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))) TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(adate) - LENGTH(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(adate,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(adate),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),7,4)) BETWEEN 1900 AND 9999) THEN ADATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(adate)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(adate))- LENGTH(TRANSLATE(trim(UPPER(adate)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+}{?><`-=][.,','1234567890/:AMP'))=0 THEN CASE WHEN LENGTH(REPLACE(trim(adate),'.','')) - LENGTH(REPLACE(REPLACE(trim(adate), ':', ''),'.',''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,INSTR(trim(adate),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),'/',1,1)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(adate,INSTR(trim(adate),'/',1,2)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),' ',1,1)+1,INSTR(trim(adate),':',1,1)-INSTR(trim(adate),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),':',1,1)+1,INSTR(trim(adate),' ',1,2)-INSTR(trim(adate),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(adate),-2)) = 'AM' OR (SUBSTR(trim(adate),-2)) = 'PM') THEN SUBSTR(ADATE,0,INSTR(adate,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) ELSE TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) END ||':00'||SUBSTR(ADATE,LENGTH(TRIM(adate))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI,TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN tparesponse  IS  NULL THEN ''  ELSE REMARKSP END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " )a ,HISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' ORDER BY dateorder DESC ";
//                            commonquery = "SELECT a.*,CONVERT(VARCHAR,b.datetime1,103)+' '+ RIGHT(CONVERT(VARCHAR,b.DATETIME1,100),7) FirstDATE FROM ( SELECT a.refno,pr_name,hospname ,pr_tpa,TPAZONE,PR_CORP,adate,ddate,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATE,authorizedtime,103),DATETIME_NEW)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,authorizedtime,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,authorizedtime,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,authorizedtime,103),DATETIME_NEW) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATE,authorizedtime,103) dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2)TAT_V,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,(CASE WHEN LEN(adate) - LEN(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(adate,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,7,4))AS INT)BETWEEN 1900 AND 9999) THEN adate+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(adate) BETWEEN 17 AND 22 THEN CASE WHEN LEN(adate)- LEN(UPPER(adate))=0  THEN CASE WHEN LEN(adate) - LEN(REPLACE(adate, ':', ''))=1 THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,0,CAST(CHARINDEX('/',adate)-1 AS INT)))AS INT) BETWEEN 1 AND 31) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1 AND 12)AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1900 AND 9999) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(' ',adate,1)+1,CAST(CHARINDEX(':',adate,1)AS INT)-CAST(CHARINDEX(' ',adate,1)-1 AS INT)))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(':',adate,1)+1,CAST(CHARINDEX(' ',adate,2)AS INT)-CAST(CHARINDEX(':',adate,1)-1 AS INT)))AS INT) BETWEEN 0 AND 59) AND((RIGHT(adate,2)) = 'AM' OR (RIGHT(adate,2)) = 'PM') THEN SUBSTRING(adate,0,CAST(CHARINDEX(':',adate) AS INT))+ CASE WHEN LEN(SUBSTRING(adate,CAST(CHARINDEX(':',adate)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) ELSE (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) END +':00'+ SUBSTRING(adate,LEN(adate)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,adate) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,adate) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,adate) % 60), 2)TATI,TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN tparesponse  IS  NULL THEN ''  ELSE REMARKSP END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM  "+ viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL AND (LEN((causeofinjury))>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " )a ,HISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' ORDER BY dateorder DESC ";
//                        }
//                        else
//                        {

//                            //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,village,district,FAMILYCARDTYPE,familytype,agentname FROM(SELECT g.*,h.hospadd,z.agentcode,z.agentname FROM( " +
//                            //                 "SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,pr_tpaid,a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(authorizedtime),'MM/dd/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(datetime),'MM/dd/yyyy HH12:MI:SS AM'))) timediff,(ROUND(TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM')))*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM') dateorder1, '' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(adate) - LENGTH(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(adate,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(adate),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),7,4)) BETWEEN 1900 AND 9999) THEN ADATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(adate)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(adate))- LENGTH(TRANSLATE(trim(UPPER(adate)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0 THEN CASE WHEN LENGTH(REPLACE(trim(adate),'.','')) - LENGTH(REPLACE(REPLACE(trim(adate), ':', ''),'.',''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,INSTR(trim(adate),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),'/',1,1)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(adate,INSTR(trim(adate),'/',1,2)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),' ',1,1)+1,INSTR(trim(adate),':',1,1)-INSTR(trim(adate),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),':',1,1)+1,INSTR(trim(adate),' ',1,2)-INSTR(trim(adate),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(adate),-2)) = 'AM' OR (SUBSTR(trim(adate),-2)) = 'PM') THEN SUBSTR(ADATE,0,INSTR(adate,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) ELSE TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) END ||':00'||SUBSTR(ADATE,LENGTH(TRIM(adate))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))))TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d left outer join PPN_PATADDINFO x on(d.refno=x.refno) WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=:ventitycode AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c " +
//                            //                 "LEFT OUTER JOIN(SELECT refno,TO_CHAR(to_date(datetime,'MM/dd/YYYY HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID) where refno is not null " + condition1 + " ORDER BY dateorder DESC) ";

//                            commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY,village,district,FAMILYCARDTYPE,familytype,agentnameFROM(SELECT g.*,h.hospadd,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (   SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,pr_tpaid,a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7)DATETIME ,CONVERT(VARCHAR,AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATE,authorizedtime,103),CONVERT(date,DATETIME_NEW,103))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,authorizedtime,103),CONVERT(date,DATETIME_NEW,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,authorizedtime,103),CONVERT(date,DATETIME_NEW,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,authorizedtime,103),CONVERT(date,DATETIME_NEW,103)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATE,authorizedtime,103) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,(CASE WHEN LEN(adate) - LEN(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(adate,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,7,4))AS INT)BETWEEN 1900 AND 9999) THEN adate+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(adate) BETWEEN 17 AND 22 THEN CASE WHEN LEN(adate)- LEN(UPPER(adate))=0  THEN CASE WHEN LEN(adate) - LEN(REPLACE(adate, ':', ''))=1 THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,0,CAST(CHARINDEX('/',adate)-1 AS INT)))AS INT) BETWEEN 1 AND 31) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1 AND 12)AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1900 AND 9999) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(' ',adate,1)+1,CAST(CHARINDEX(':',adate,1)AS INT)-CAST(CHARINDEX(' ',adate,1)-1 AS INT)))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(':',adate,1)+1,CAST(CHARINDEX(' ',adate,2)AS INT)-CAST(CHARINDEX(':',adate,1)-1 AS INT)))AS INT) BETWEEN 0 AND 59) AND((RIGHT(adate,2)) = 'AM' OR (RIGHT(adate,2)) = 'PM') THEN SUBSTRING(adate,0,CAST(CHARINDEX(':',adate) AS INT))+ CASE WHEN LEN(SUBSTRING(adate,CAST(CHARINDEX(':',adate)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) ELSE (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) END +':00'+ SUBSTRING(adate,LEN(adate)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 60), 2)TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegrouFROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d left outer join PPN_PATADDINFO x on(d.refno=x.refno) WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=? AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,CONVERT(VARCHAR,DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC";

//                        }
//                    }
//                    break;
//                case "HS":
//                    if (ddlTPA.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(tpacode) =:tpacode ";
//                    }
//                    if (HospitalDDL.SelectedIndex > 0)
//                    {
//                        condition += " AND hospcode=:hospcode";
//                    }
//                    if (statusDDL.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text == "Claims")
//                        {
//                            condition += " AND CLAIMSTATUS =:status";
//                        }
//                        else
//                        {
//                            condition += " AND preauthstatus =:status";
//                        }
//                    }
//                    if (DDLtpaZone.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(TPAZONE) =:tpazone ";
//                    }
//                    if (DDLGender.SelectedIndex > 0)
//                    {
//                        condition += " AND pr_sex =:vprsex ";
//                    }
//                    if (ddlTAT.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                        {
//                            condition += " and TO_NUMBER(claimprotime-claimsubtime)>=:vstr1 and TO_NUMBER(claimprotime-claimsubtime)<:vstr2 ";
//                        }
//                        else
//                        {
//                            condition += " and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)>=:vstr1 and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)<:vstr2 ";
//                        }
//                    }
//                    if (DDLAgeGroup.SelectedIndex > 0)
//                    {
//                        condition1 += " AND agegroup between ''||:age1||'' and ''||:age2||'' ";
//                    }
//                    if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                    {
//                        //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd,''fstsubtime FROM( " +
//                        //              "SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))  timediff,(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440,3)) timediff1,ROUND(TO_NUMBER(claimprotime-claimsubtime)) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(b.DISCHARGEDATE) - LENGTH(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(b.DISCHARGEDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),7,4)) BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(b.DISCHARGEDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE))- LENGTH(TRANSLATE(trim(UPPER(b.DISCHARGEDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0  THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE)) - LENGTH(REPLACE(trim(b.DISCHARGEDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,INSTR(trim(b.DISCHARGEDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),'/',1,1)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(b.DISCHARGEDATE,INSTR(trim(b.DISCHARGEDATE),'/',1,2)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),' ',1,1)+1,INSTR(trim(b.DISCHARGEDATE),':',1,1)-INSTR(trim(b.DISCHARGEDATE),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),':',1,1)+1,INSTR(trim(b.DISCHARGEDATE),' ',1,2)-INSTR(trim(b.DISCHARGEDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'AM' OR (SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'PM') THEN SUBSTR(b.DISCHARGEDATE,0,INSTR(b.DISCHARGEDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) ELSE TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) END ||':00'||SUBSTR(b.DISCHARGEDATE,LENGTH(TRIM(b.DISCHARGEDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%'  " + condition + " " + dateSearchCommand + " )g " +
//                        //              "LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " ORDER BY dateorder DESC ) ";
//                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd,''fstsubtime FROM(SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimprotime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimprotime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimprotime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimprotime,claimsubtime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,(CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(b.DISCHARGEDATE,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,7,4))AS INT)BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(b.DISCHARGEDATE) BETWEEN 17 AND 22 THEN CASE WHEN LEN(b.DISCHARGEDATE)- LEN(UPPER(b.DISCHARGEDATE))=0  THEN CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, ':', ''))=1 THEN CASE WHEN (SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX('/',b.DISCHARGEDATE)-1 AS INT)) BETWEEN 1 AND 31) AND(SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1 AND 12)AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1900 AND 9999) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(' ',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(':',b.DISCHARGEDATE,1)AS INT)-CAST(CHARINDEX(' ',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 1 AND 12) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(' ',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX(':',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 0 AND 59)AND((RIGHT(b.DISCHARGEDATE,2)) = 'AM' OR (RIGHT(b.DISCHARGEDATE,2)) = 'PM') THEN SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX(':',b.DISCHARGEDATE) AS INT))+ CASE WHEN LEN(SUBSTRING(b.DISCHARGEDATE,CAST(CHARINDEX(':',b.DISCHARGEDATE)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) ELSE (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) END +':00'+ SUBSTRING(b.DISCHARGEDATE,LEN(b.DISCHARGEDATE)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 60), 2)TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND (LEN((causeofinjury))>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%'  " + condition + " " + dateSearchCommand + " )g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )r1  ORDER BY dateorder DESC";
//                    }
//                    else
//                    {
//                        //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd FROM( " +
//                        //              "SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(authorizedtime),'MM/dd/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(datetime),'MM/dd/yyyy HH12:MI:SS AM'))) timediff,(ROUND(TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM')))*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM') dateorder1, '' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(adate) - LENGTH(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(adate,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(adate),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),7,4)) BETWEEN 1900 AND 9999) THEN ADATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(adate)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(adate))- LENGTH(TRANSLATE(trim(UPPER(adate)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0 THEN CASE WHEN LENGTH(REPLACE(trim(adate),'.','')) - LENGTH(REPLACE(REPLACE(trim(adate), ':', ''),'.',''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,INSTR(trim(adate),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),'/',1,1)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(adate,INSTR(trim(adate),'/',1,2)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),' ',1,1)+1,INSTR(trim(adate),':',1,1)-INSTR(trim(adate),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),':',1,1)+1,INSTR(trim(adate),' ',1,2)-INSTR(trim(adate),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(adate),-2)) = 'AM' OR (SUBSTR(trim(adate),-2)) = 'PM') THEN SUBSTR(ADATE,0,INSTR(adate,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) ELSE TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) END ||':00'||SUBSTR(ADATE,LENGTH(TRIM(adate))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))))TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c " +
//                        //              "LEFT OUTER JOIN(SELECT refno,TO_CHAR(to_date(datetime,'MM/dd/YYYY HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " ORDER BY dateorder DESC) ";
//                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimprotime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimprotime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimprotime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimprotime,claimsubtime) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,AUTHORIZEDTIME,101)dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,(CASE WHEN LEN(adate) - LEN(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(adate,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,7,4))AS INT)BETWEEN 1900 AND 9999) THEN adate+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(adate) BETWEEN 17 AND 22 THEN CASE WHEN LEN(adate)- LEN(UPPER(adate))=0  THEN CASE WHEN LEN(adate) - LEN(REPLACE(adate, ':', ''))=1 THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,0,CAST(CHARINDEX('/',adate)-1 AS INT)))AS INT) BETWEEN 1 AND 31) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1 AND 12)AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1900 AND 9999) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(' ',adate,1)+1,CAST(CHARINDEX(':',adate,1)AS INT)-CAST(CHARINDEX(' ',adate,1)-1 AS INT)))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(':',adate,1)+1,CAST(CHARINDEX(' ',adate,2)AS INT)-CAST(CHARINDEX(':',adate,1)-1 AS INT)))AS INT) BETWEEN 0 AND 59) AND((RIGHT(adate,2)) = 'AM' OR (RIGHT(adate,2)) = 'PM') THEN SUBSTRING(adate,0,CAST(CHARINDEX(':',adate) AS INT))+ CASE WHEN LEN(SUBSTRING(adate,CAST(CHARINDEX(':',adate)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) ELSE (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) END +':00'+ SUBSTRING(adate,LEN(adate)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,DATETIME_NEW,103),CONVERT(DATE,adate,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,DATETIME_NEW,103),CONVERT(DATE,adate,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,DATETIME_NEW,103),CONVERT(DATE,adate,103)) % 60), 2)TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' "+ condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,CONVERT(VARCHAR,DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC";
//                    }
//                    break;
//                case "I":

//                    if (ddlTPA.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(tpacode) =:tpacode ";
//                    }
//                    if (HospitalDDL.SelectedIndex > 0)
//                    {
//                        condition += " AND hospcode=:hospcode";
//                    }
//                    if (statusDDL.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text == "Claims")
//                        {
//                            condition += " AND CLAIMSTATUS =:status";
//                        }
//                        else
//                        {
//                            condition += " AND preauthstatus =:status";
//                        }
//                    }
//                    if (DDLtpaZone.SelectedIndex > 0)
//                    {
//                        condition += " AND trim(TPAZONE) =:tpazone ";
//                    }
//                    if (DDLGender.SelectedIndex > 0)
//                    {
//                        condition += " AND pr_sex =:vprsex ";
//                    }
//                    if (ddlTAT.SelectedIndex > 0)
//                    {
//                        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                        {
//                            condition += " and TO_NUMBER(claimprotime-claimsubtime)>=:vstr1 and TO_NUMBER(claimprotime-claimsubtime)<:vstr2 ";
//                        }
//                        else
//                        {
//                            condition += " and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)>=:vstr1 and (TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(DATETIME_NEW))*24)<:vstr2 ";
//                        }
//                    }
//                    if (DDLAgeGroup.SelectedIndex > 0)
//                    {
//                        condition1 += " AND agegroup between ''||:age1||'' and ''||:age2||'' ";
//                    }

//                    if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
//                    {
//                        //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd,''fstsubtime FROM( " +
//                        //              "SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(claimprotime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))  timediff,(ROUND(TO_NUMBER(claimprotime-claimsubtime)*1440,3)) timediff1,ROUND(TO_NUMBER(claimprotime-claimsubtime)) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(claimsubtime,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM') - TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(b.DISCHARGEDATE) - LENGTH(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(b.DISCHARGEDATE,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),7,4)) BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(b.DISCHARGEDATE)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE))- LENGTH(TRANSLATE(trim(UPPER(b.DISCHARGEDATE)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0  THEN CASE WHEN LENGTH(trim(b.DISCHARGEDATE)) - LENGTH(REPLACE(trim(b.DISCHARGEDATE), ':', ''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),0,INSTR(trim(b.DISCHARGEDATE),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),'/',1,1)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(b.DISCHARGEDATE,INSTR(trim(b.DISCHARGEDATE),'/',1,2)+1,INSTR(trim(b.DISCHARGEDATE),'/',1,2)-INSTR(trim(b.DISCHARGEDATE),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),' ',1,1)+1,INSTR(trim(b.DISCHARGEDATE),':',1,1)-INSTR(trim(b.DISCHARGEDATE),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(b.DISCHARGEDATE),INSTR(trim(b.DISCHARGEDATE),':',1,1)+1,INSTR(trim(b.DISCHARGEDATE),' ',1,2)-INSTR(trim(b.DISCHARGEDATE),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'AM' OR (SUBSTR(trim(b.DISCHARGEDATE),-2)) = 'PM') THEN SUBSTR(b.DISCHARGEDATE,0,INSTR(b.DISCHARGEDATE,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) ELSE TRIM(SUBSTR(b.DISCHARGEDATE,INSTR(b.DISCHARGEDATE,':')+1,2)) END ||':00'||SUBSTR(b.DISCHARGEDATE,LENGTH(TRIM(b.DISCHARGEDATE))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM'))))) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY ,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' AND PR_INSCOMP ='" + entitycode + "' " + condition + " " + dateSearchCommand + " )g " +
//                        //              "LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " ORDER BY dateorder DESC ) ";
//                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd,''fstsubtime FROM(SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimprotime,claimsubtime)/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimprotime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimprotime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimprotime,claimsubtime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,(CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(b.DISCHARGEDATE,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(b.DISCHARGEDATE,7,4))AS INT)BETWEEN 1900 AND 9999) THEN b.DISCHARGEDATE+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(b.DISCHARGEDATE) BETWEEN 17 AND 22 THEN CASE WHEN LEN(b.DISCHARGEDATE)- LEN(UPPER(b.DISCHARGEDATE))=0  THEN CASE WHEN LEN(b.DISCHARGEDATE) - LEN(REPLACE(b.DISCHARGEDATE, ':', ''))=1 THEN CASE WHEN (SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX('/',b.DISCHARGEDATE)-1 AS INT)) BETWEEN 1 AND 31) AND(SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1 AND 12)AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX('/',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX('/',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX('/',b.DISCHARGEDATE,3)-1 AS INT)) BETWEEN 1900 AND 9999) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(' ',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(':',b.DISCHARGEDATE,1)AS INT)-CAST(CHARINDEX(' ',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 1 AND 12) AND (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE,1)+1,CAST(CHARINDEX(' ',b.DISCHARGEDATE,2)AS INT)-CAST(CHARINDEX(':',b.DISCHARGEDATE,1)-1 AS INT)) BETWEEN 0 AND 59)AND((RIGHT(b.DISCHARGEDATE,2)) = 'AM' OR (RIGHT(b.DISCHARGEDATE,2)) = 'PM') THEN SUBSTRING(b.DISCHARGEDATE,0,CAST(CHARINDEX(':',b.DISCHARGEDATE) AS INT))+ CASE WHEN LEN(SUBSTRING(b.DISCHARGEDATE,CAST(CHARINDEX(':',b.DISCHARGEDATE)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) ELSE (SUBSTRING(b.DISCHARGEDATE,CHARINDEX(':',b.DISCHARGEDATE)+1,2)) END +':00'+ SUBSTRING(b.DISCHARGEDATE,LEN(b.DISCHARGEDATE)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATE,claimsubtime,103),CONVERT(DATE,b.DISCHARGEDATE,103)) % 60), 2)TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY ,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' AND PR_INSCOMP =? " + condition + " " + dateSearchCommand + " )g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC";
//                    }
//                    else
//                    {
//                        //commonquery = @"SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd FROM( " +
//                        //              "SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,TRIM(BOTH '0' FROM TRIM(LEADING  '+' FROM TO_TIMESTAMP(TO_CHAR(authorizedtime),'MM/dd/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(datetime),'MM/dd/yyyy HH12:MI:SS AM'))) timediff,(ROUND(TO_NUMBER(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SSAM')-(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM')))*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM') dateorder1, '' VALID_TIME,'' TAT_V,trim(BOTH '0' FROM TRIM(LEADING '-' FROM TRIM(LEADING '+' FROM(TO_TIMESTAMP(TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')-TO_TIMESTAMP(TO_CHAR(TO_DATE(trim(CASE WHEN LENGTH(adate) - LENGTH(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LENGTH(trim(REPLACE(adate,'.','')))='10' THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,2)) BETWEEN 1 AND 31) AND (TO_NUMBER(SUBSTR(trim(adate),4,2)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),7,4)) BETWEEN 1900 AND 9999) THEN ADATE||' '||12||':00:00 PM'ELSE NULL END WHEN LENGTH(trim(adate)) BETWEEN 17 AND 22 THEN CASE WHEN LENGTH(trim(adate))- LENGTH(TRANSLATE(trim(UPPER(adate)),'1234567890BCDEFGHIJKLNOQRSTUVWXYZ~!@#$%^&*()_+|}{?><`-=][''''.,','1234567890/:AMP'))=0 THEN CASE WHEN LENGTH(REPLACE(trim(adate),'.','')) - LENGTH(REPLACE(REPLACE(trim(adate), ':', ''),'.',''))=1 THEN CASE WHEN (TO_NUMBER(SUBSTR(trim(adate),0,INSTR(trim(adate),'/')-1)) BETWEEN 1 AND 31) AND(TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),'/',1,1)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,1)-1)) BETWEEN 1 AND 12)AND (TO_NUMBER(SUBSTR(adate,INSTR(trim(adate),'/',1,2)+1,INSTR(trim(adate),'/',1,2)-INSTR(trim(adate),'/',1,3)-1)) BETWEEN 1900 AND 9999) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),' ',1,1)+1,INSTR(trim(adate),':',1,1)-INSTR(trim(adate),' ',1,1)-1)) BETWEEN 1 AND 12) AND (TO_NUMBER(SUBSTR(trim(adate),INSTR(trim(adate),':',1,1)+1,INSTR(trim(adate),' ',1,2)-INSTR(trim(adate),':',1,1)-1)) BETWEEN 0 AND 59) AND ((SUBSTR(trim(adate),-2)) = 'AM' OR (SUBSTR(trim(adate),-2)) = 'PM') THEN SUBSTR(ADATE,0,INSTR(adate,':'))||CASE WHEN LENGTH(TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)))=1 THEN '0'||TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) ELSE TRIM(SUBSTR(ADATE,INSTR(adate,':')+1,2)) END ||':00'||SUBSTR(ADATE,LENGTH(TRIM(adate))-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END),'dd/MM/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:SS AM'),'dd/mm/yyyy HH12:MI:SS AM')))))TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY ,(CASE WHEN INSTR(trim(pr_age),'Years',1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='3' THEN '0' || REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN INSTR(trim(pr_age),'Years',1)='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND (LENGTH(trim(causeofinjury))>2 OR LENGTH(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' AND PR_INSCOMP ='" + entitycode + "' " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c " +
//                        //              "LEFT OUTER JOIN(SELECT refno,TO_CHAR(to_date(datetime,'MM/dd/YYYY HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,trim(hno || ' ' || street || ' ' || loc || ' ' || areacode)hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " ORDER BY dateorder DESC) ";
//                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,hospname,TPAZONE,PR_CORP,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,hospadd,pr_add,ip_opno,PDIAGNOSIS1,causeofinjury RTA,DATEOFINJURY FROM(SELECT g.*,h.hospadd FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE,hospname,hospcode ,TPAZONE,PR_CORP,adate,DDATE,CONVERT(VARCHAR(10),DATETIME_NEW,103)+' '+RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),CONVERT(DATETIME,DATETIME_NEW,101))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),CONVERT(DATETIME,DATETIME_NEW,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),CONVERT(DATETIME,DATETIME_NEW,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),CONVERT(DATETIME,DATETIME_NEW,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1, '' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,(CASE WHEN LEN(adate) - LEN(REPLACE(adate, '/', ''))=2 THEN CASE WHEN LEN(REPLACE(adate,'.',''))='10' THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 31) AND(CAST(ISNUMERIC(SUBSTRING(adate,4,2))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,7,4))AS INT)BETWEEN 1900 AND 9999) THEN adate+' '+12+':00:00 PM'ELSE NULL END WHEN LEN(adate) BETWEEN 17 AND 22 THEN CASE WHEN LEN(adate)- LEN(UPPER(adate))=0  THEN CASE WHEN LEN(adate) - LEN(REPLACE(adate, ':', ''))=1 THEN CASE WHEN (CAST(ISNUMERIC(SUBSTRING(adate,0,CAST(CHARINDEX('/',adate)-1 AS INT)))AS INT) BETWEEN 1 AND 31) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1 AND 12)AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX('/',adate,1)+1,CAST(CHARINDEX('/',adate,2)AS INT)-CAST(CHARINDEX('/',adate,3)-1 AS INT)))AS INT) BETWEEN 1900 AND 9999) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(' ',adate,1)+1,CAST(CHARINDEX(':',adate,1)AS INT)-CAST(CHARINDEX(' ',adate,1)-1 AS INT)))AS INT) BETWEEN 1 AND 12) AND (CAST(ISNUMERIC(SUBSTRING(adate,CHARINDEX(':',adate,1)+1,CAST(CHARINDEX(' ',adate,2)AS INT)-CAST(CHARINDEX(':',adate,1)-1 AS INT)))AS INT) BETWEEN 0 AND 59) AND((RIGHT(adate,2)) = 'AM' OR (RIGHT(adate,2)) = 'PM') THEN SUBSTRING(adate,0,CAST(CHARINDEX(':',adate) AS INT))+ CASE WHEN LEN(SUBSTRING(adate,CAST(CHARINDEX(':',adate)+1 AS INT),2))=1 THEN '0'+ (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) ELSE (SUBSTRING(adate,CHARINDEX(':',adate)+1,2)) END +':00'+ SUBSTRING(adate,LEN(adate)-2,3)ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END ELSE NULL END))/86400) + ':' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATE,adate,103)) % 60), 2)TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,ip_opno,PDIAGNOSIS1,TPACODE,causeofinjury,DATEOFINJURY ,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c, PATIENTMEDIDETAIL d  WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND (LEN(causeofinjury)>2 OR LEN(DATEOFINJURY)>5) AND LOWER(causeofinjury) NOT LIKE '%nil%' AND LOWER(causeofinjury) NOT LIKE '%--%' AND LOWER(causeofinjury) NOT LIKE '%n/a%' AND UPPER(causeofinjury) NOT LIKE '%NOT APPLICABLE%'  AND UPPER(causeofinjury) NOT LIKE '%000%' AND PR_INSCOMP =? " + condition + " " + dateSearchCommand + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,CONVERT(VARCHAR,datetime1,103)+' '+ RIGHT(CONVERT(VARCHAR,datetime1,100),7) fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc  as varchar) + ' ' + CAST(areacode  as varchar))hospadd FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) where refno is not null " + condition1 + " )r1 ORDER BY dateorder DESC";
//                    }
//                    break;
//            }
//            soDt = new DataTable();
//            cmd = new OracleCommand(commonquery, conn);
//            dataAdapter = new OracleDataAdapter(cmd);
//            switch (entitytype)
//            {
//                case "T":
//                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
//                    {
//                    }
//                    else
//                    {
//                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
//                        if (ddlTPA.SelectedIndex > 0)
//                        {
//                            cmd.Parameters.AddWithValue("@tpacode", ddlTPA.SelectedValue.Trim());
//                        }
//                    }
//                    break;
//                case "HS":
//                    if (ddlTPA.SelectedIndex > 0)
//                    {
//                        cmd.Parameters.AddWithValue("@tpacode", ddlTPA.SelectedValue.Trim());
//                    }
//                    break;
//                case "I":
//                    if (ddlTPA.SelectedIndex > 0)
//                    {
//                        cmd.Parameters.AddWithValue("@tpacode", ddlTPA.SelectedValue.Trim());
//                    }
//                    break;
//            }
//            if (HospitalDDL.SelectedIndex > 0)
//            {
//                cmd.Parameters.AddWithValue("@hospcode", HospitalDDL.SelectedValue.Trim());
//            }
//            if (statusDDL.SelectedIndex > 0)
//            {
//                cmd.Parameters.AddWithValue("@status", statusDDL.SelectedItem.Text.Trim());
//            }
//            if (DDLtpaZone.SelectedIndex > 0)
//            {
//                cmd.Parameters.AddWithValue("@TPAZONE", DDLtpaZone.SelectedItem.Text.Trim());
//            }


//            if (entitytype == "T")
//            {

//                if (DdlVillage.SelectedIndex > 0)
//                {
//                    cmd.Parameters.AddWithValue("@village", DdlVillage.SelectedItem.Text.Trim());
//                }
//                if (DdlDistrict.SelectedIndex > 0)
//                {
//                    cmd.Parameters.AddWithValue("@district", DdlDistrict.SelectedItem.Text.Trim());
//                }
//                if (DdlCardType.SelectedIndex > 0)
//                {
//                    cmd.Parameters.AddWithValue("@cardtype", DdlCardType.SelectedItem.Text.Trim());
//                }

//                if (DdlFamilyType.SelectedIndex > 0)
//                {
//                    cmd.Parameters.AddWithValue("@familytype", DdlFamilyType.SelectedItem.Text.Trim());
//                }
//            }

//            if (DDLGender.SelectedIndex > 0)
//            {
//                cmd.Parameters.AddWithValue("@vprsex", DDLGender.SelectedItem.Text.Trim());
//            }
//            if (ddlTAT.SelectedIndex > 0)
//            {
//                cmd.Parameters.Add("vstr1", str1);
//                cmd.Parameters.Add("vstr2", str2);
//            }
//            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
//            {
//                cmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value);
//                cmd.Parameters.AddWithValue("@tillparam", txtToDate.Value);
//            }
//            if (DDLAgeGroup.SelectedIndex > 0)
//            {
//                cmd.Parameters.AddWithValue("@vage1", age1);
//                cmd.Parameters.AddWithValue("@vage2", age2);
//            }
//            if (entitytype == "T")
//            {
//                if (DDLAgent.SelectedIndex > 0)
//                {
//                    cmd.Parameters.AddWithValue("@agent", DDLAgent.SelectedValue);
//                }
//            }

            //            dataAdapter.Fill(soDt);
            #endregion
            dateSearchCommand = dateSearchCommand.Replace("ch.CLAIMSUBTIME", "CLAIMSUBTIME");
            soDt = objClaim.AccidentMIS(entitycode,entitytype,str1,str2,TpaZone,age1,age2,TAT,FamilyType,CardType,status,Village,District,Gender,TpaCode,HospCode,InsCode,AgentCode,FromDate,ToDate,dateSearchCommand,viewname,RequestType,timetype,"");
            oDt = soDt.Copy();
            //display Header name in excel report.
            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["FIRSTDATE"].ColumnName = "First Submission Time";
                oDt.Columns["DATETIME"].ColumnName = "Submission Time";
                oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";
                oDt.Columns["PR_CORP"].ColumnName = "Corporate";
                oDt.Columns["adate"].ColumnName = "Admission Date";
                oDt.Columns["DDATE"].ColumnName = "Discharged Date";
                oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["VID"].ColumnName = "Validator";
                oDt.Columns["VALID_TIME"].ColumnName = "Validation Time";
                oDt.Columns["VALIDATOR_REMARKS"].ColumnName = "Validator Remarks";
                oDt.Columns["PAYER_REMARKS"].ColumnName = "Payer Remarks";
                oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
                oDt.Columns["pr_add"].ColumnName = "Patient Address";
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App Amt.";
                oDt.Columns["RTA"].ColumnName = "Mechanism of injury";
                oDt.Columns["DATEOFINJURY"].ColumnName = "Date of Accident";
                oDt.Columns["ip_opno"].ColumnName = " Patient IPOP No";
                oDt.Columns["PDIAGNOSIS1"].ColumnName = "Provisional Diagnosis";
                oDt.Columns["TATI"].ColumnName = "TAT-I";
                oDt.Columns["TAT_V"].ColumnName = "TAT-V";
                oDt.Columns.Remove("DATEORDER");
                oDt.Columns.Remove("DATEORDER1");
                oDt.Columns.Remove("DATEORDER2");
                oDt.Columns.Remove("TIMEDIFF1");
                oDt.Columns.Remove("TIMEDIFF2");
                oDt.Columns.Remove("PR_TPA");
            }
            else
            {
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    oDt.Columns.Remove("fstsubtime");
                    oDt.Columns.Remove("billamt");
                    oDt.Columns["PREAUTHAMT"].ColumnName = "Preauth Amt.";
                }
                else
                {
                    oDt.Columns["fstsubtime"].ColumnName = "First Submission Time";
                    oDt.Columns["billamt"].ColumnName = "Bill Amt";
                }
                //update column name in excel file
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["pr_sex"].ColumnName = "Gender";
                oDt.Columns["PR_AGE"].ColumnName = "Patient Age";
                oDt.Columns["PR_CORP"].ColumnName = "Corporate";
                oDt.Columns["adate"].ColumnName = "Admission Date";
                oDt.Columns["DDATE"].ColumnName = "Discharged Date";
                oDt.Columns["pr_polno"].ColumnName = "Card No.";
                oDt.Columns["AUTHORIZEDTIME"].ColumnName = "Authorized Time";
                oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
                oDt.Columns["datetime"].ColumnName = "Submission Time";
                oDt.Columns["POLTYPE"].ColumnName = "Card Type";
                oDt.Columns["hospadd"].ColumnName = "Hospital Address";
                oDt.Columns["pr_add"].ColumnName = "Patient Address";
                oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
                oDt.Columns["TATI"].ColumnName = "TAT-I";
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App Amt.";
                oDt.Columns["RTA"].ColumnName = "Mechanism of injury";
                oDt.Columns["DATEOFINJURY"].ColumnName = "Date of Accident";
                oDt.Columns["ip_opno"].ColumnName = " Patient IPOP No";
                oDt.Columns["PDIAGNOSIS1"].ColumnName = "Provisional Diagnosis";


                //Remove column name in excel file
                oDt.Columns.Remove("DATEORDER");
                oDt.Columns.Remove("HOSPCODE");
            }
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=AccidentMISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnRTA_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnRTA_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (soDt != null)
                soDt.Dispose();
            if (dt != null)
                dt.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtmPaqckageMIS_Click(object sender, EventArgs e)
    {

        DataTable dt = null;
        string TpaCode = "";
        string InsCode = "";
        string HospCode = "";
        string tpazone = "";
        string FromDate = "";
        string ToDate = "";

        try
        {
            
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            string DateCondition = PackageValidateDates();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();

            if (ddlTPA.SelectedIndex > 0)
            {
                TpaCode = ddlTPA.SelectedValue.ToString();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                HospCode = HospitalDDL.SelectedValue.ToString();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }
            dt = objClaim.PaqckageMIS(entitycode, entitytype, tpazone, TpaCode, HospCode, InsCode, FromDate, ToDate, DateCondition);
            GVPackageMIS.DataSource = dt;
            GVPackageMIS.DataBind();
            #region....msg
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show!!!!";
            }
            else
            {
                double totvolume = 0;
                double totvalue = 0;
                string str1 = "";
                string str2 = "";
                for (int count = 0; count < dt.Rows.Count; count++)
                {
                    str1 = dt.Rows[count].ItemArray.GetValue(1).ToString().Trim();
                    str2 = dt.Rows[count].ItemArray.GetValue(2).ToString().Trim();
                    if (str1.Length > 0)
                    {
                        totvolume += Convert.ToDouble(str1);
                    }
                    if (str2.Length > 0)
                    {
                        totvalue += Convert.ToDouble(str2);
                    }
                }
                //ViewState["Exceldt"] = dt;
                Session["Exceldt"] = dt;
                ViewState["btntype"] = "PaqckageMIS";
                Lblmsg.Text = Lblmsg.Text + "<br /> Total Volume : " + totvolume + "<br /> Total Value : " + totvalue;
            }
            #endregion
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtmPaqckageMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtmPaqckageMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void BtnMaternity_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "MaternityMIS";
            MaternityMIS();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnMaternity_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnMaternity_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    } 
    #endregion

    #region PRIVATE METHODS
    private void FillHospDdl()
    {
        DataTable dt = null;
        DataTable getAffHospDT = null;
        try
        {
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
            
            string cachekey = entitycode + "EnablePayerInsuranceAff";
            if (Cache[cachekey] == null)
            {
                objNewEntity.GetPayerInsuranceAff(entitycode);
            }
           
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                cachekey = entitycode + "_PayerInsuranceAff";
                if (Cache[cachekey] == null)
                {
                    objNewEntity.GetPayerInsuranceAff(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlTPA.DataSource = dt;
                ddlTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlTPA.DataBind();

                ddlTPA.Items.Insert(0, "Select Insurance");
                ddlTPA.Items[0].Value = "0";
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffHospDT != null)
                getAffHospDT.Dispose();
         }
    } 

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_AFF";
            
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntity.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddlTPA.DataSource = getAffTPAdT;
            ddlTPA.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddlTPA.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);

            ddlTPA.DataBind();
            ddlTPA.Items.Insert(0, "  All ");
            
        }
        finally
        {
            if (getAffTPAdT != null)
                getAffTPAdT.Dispose();
        }
    } 

    private void FillAllHospTpa()
    {
        DataTable tempDt = null;
        try
        {
            tempDt = (DataTable)Application["AllTPA"];
            ddlTPA.DataSource = tempDt;
            ddlTPA.DataTextField = Convert.ToString(tempDt.Columns[1]);
            ddlTPA.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            ddlTPA.DataBind();
            ddlTPA.Items.Insert(0, "  All ");

            tempDt = (DataTable)Application["AllHospitals"];
            HospitalDDL.DataSource = tempDt;
            HospitalDDL.DataTextField = Convert.ToString(tempDt.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    } 

    private void FillAllInsuranceTpa()
    {
        DataTable dt = null;
        DataTable tempDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "EnablePayerTPAAff";
            tempDt = (DataTable)Application["AllHospitals"];
            HospitalDDL.DataSource = tempDt;
            HospitalDDL.DataTextField = Convert.ToString(tempDt.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");

            if (Cache[cachekey] == null)
            {
                objNewEntity.GetPayerTPAAff(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                cachekey = entitycode + "_PayerTPAAff";
                if (Cache[cachekey] == null)
                {
                    objNewEntity.GetPayerTPAAff(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlTPA.DataSource = dt;
                ddlTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlTPA.DataBind();

                ddlTPA.Items.Insert(0, "Select TPA");
                ddlTPA.Items[0].Value = "0";

            }
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    } 

    private void GenerateDefaultTPAReport()
    {
        DataTable gDt = null;
        try
        {
            GridView1.Columns[5].Visible = false;
            string entitycode = Session["entitycode"].ToString();
            string cachekey = entitycode + "EnablePayerDistrict";
            if (Cache[cachekey] == null)
            {
                objMemberDistrict.GetPayerDistrict(entitycode);
            }
            string villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                GridView1.Columns[7].Visible = true;
            }
            cachekey = entitycode + "EnablePayerVillage";
            if (Cache[cachekey] == null)
            {
                objMasterVillage.GetPayerVillage(entitycode);
            }
            villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                GridView1.Columns[8].Visible = true;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamily.GetFamilyType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                GridView1.Columns[9].Visible = true;
            }

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCard.GetCardType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                GridView1.Columns[10].Visible = true;
            }

            cachekey = "PISEnable_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objEnablePayerValidator.isPayerPlatformEnable(entitycode);
            }
            bool isPISEnable = (bool)Cache[cachekey];
            if (isPISEnable)
            {
                GridView1.Columns[11].Visible = true;
            }

            Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            string viewname = Convert.ToString(Session["getview"]);

            gDt = objClaim.GenerateDefaultTPAReport(entitycode, viewname);
            string Cachkey = "PPNtpaR_" + Session.SessionID;
            Cache.Insert(Cachkey, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (gDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            //ViewState["Exceldt"] = gDt;
            Session["Exceldt"] = gDt;
        }
        finally
        {
            if (gDt != null)
                gDt.Dispose();
        }
    } 

    private void GenerateDefaultHospReport()
    {
        DataTable gDt = null;
        try
        {
            GridView1.Columns[4].Visible = false;
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + " days!!";
            string entitycode = Session["entitycode"].ToString();
            gDt = objClaim.GenerateDefaultHospReport(entitycode);
            string Cachkey = "PPNHR_" + Session.SessionID;
            Cache.Insert(Cachkey, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            //ViewState["Exceldt"] = gDt;
            Session["Exceldt"] = gDt;
        }
        finally
        {
            if (gDt != null)
                gDt.Dispose();
        }
    } 

    void GenerateHSReport()
    {
        DataTable globalDataTable = null;
        try
        {
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + " days!!";
            globalDataTable = objClaim.GenerateHSReport();
            string Cachkey = "PPNHSMIS_" + Session.SessionID;
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);

            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            //ViewState["Exceldt"] = globalDataTable;
            Session["Exceldt"] = globalDataTable;
        }
        finally
        {
            if (globalDataTable != null)
                globalDataTable.Dispose();
        }
    } 

    void GenerateINSReport()
    {
        DataTable gDt = null;
        try
        {
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + " days!!";
            string entitycode = Session["entitycode"].ToString();
            gDt = objClaim.GenerateINSReport(entitycode);
            string Cachkey = "PPNINSMIS_" + Session.SessionID;
            Cache.Insert(Cachkey, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            //ViewState["Exceldt"] = gDt;
            Session["Exceldt"] = gDt;
        }
        finally
        {
            if (gDt != null)
                gDt.Dispose();
        }
    } 

    private void SearchMISReport()
    {
        
        DataTable globalDataTable = null;
        string conditon = "";
        string conditon1 = "";
        string conditon2 = "";
        string userid = Session["userid"].ToString();
        string reportDetail = string.Empty;
        try
        {
            string commonquery = "";
            string dateSearchCommand = "";
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string msssg = ddlTAT.SelectedValue.Trim();
            string str1 = "";
            string str2 = "";
            string age1 = "";
            string age2 = "";
            string FamilyType = "";
            string CardType = "";
            string GroupID = "";
            string BranchZone = "";
            string BranchCode = "";
            string PolicyType = "";
            string Corporate = "";
            string MembType = "";
            string status = "";
            string Village = "";
            string District = "";
            string Gender = "";
            string TpaCode = "";
            string InsCode = "";
            string HospCode = "";
            string AgentCode = "";
            string TpaZone = "";
            string FromDate = "";
            string ToDate = "";
            string TAT="";
            string RequestType="";
            string DischargeType = "";
            string timetype = "";
            string userrole = Convert.ToString(Session["userrole"]);
            if (DdlDateFilter.SelectedIndex > -1)
            {
                timetype=DdlDateFilter.SelectedValue;
            }
            string viewname = Session["getview"].ToString();

            if (RequestTypeDDL.SelectedIndex > 0)
            {
            RequestType=RequestTypeDDL.SelectedItem.Text.ToString();
            }
            if (ddlTAT.SelectedIndex > 0)
            {
                TAT=ddlTAT.SelectedValue.ToString();
                string info = ddlTAT.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = info.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    str1 = arInfo[0].ToString();
                    str2 = arInfo[1].ToString();
                }
            }
            //if (DDLAgeGroup.SelectedIndex > 0)
            //{
            //    string agebetween = DDLAgeGroup.SelectedValue.Trim();
            //    char[] splitter = { '-' };
            //    string[] arInfo = agebetween.Split(splitter);
            //    for (int x = 0; x < arInfo.Length; x++)
            //    {
            //        age1 = arInfo[0].ToString();
            //        age2 = arInfo[1].ToString();
            //    }
            //}
            if (DDLAgeGroup.SelectedIndex > 0 && !DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }
            else if (DDLAgeGroup.SelectedIndex > 0 && DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString().Substring(0, 2);
                    age2 = arInfo[0].ToString().Substring(0, 2);
                    int age11 = int.Parse(age1);
                    int age12 = int.Parse(age2) + 100;
                    age1 = age11.ToString();
                    age2 = age12.ToString();

                }
            }
            //string DischargeType = ddlDischargetype.SelectedIndex > 0 ? ddlDischargetype.SelectedItem.Text : string.Empty;
            GridView1.Visible = true;
            GridView2.Visible = false;
            GridView3.Visible = false;
            GridView4.Visible = false;
            GridView5.Visible = false;
            string Cachkey = "";
            switch (entitytype)
            {
                case "T":
                    Cachkey = "PPNtpaR_" + Session.SessionID;
                    break;
                case "H":
                    Cachkey = "PPNHR_" + Session.SessionID;
                    break;
                case "HS":
                    Cachkey = "PPNHSMIS_" + Session.SessionID;
                    break;
                case "I":
                    Cachkey = "PPNINSMIS_" + Session.SessionID;
                    break;
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TpaCode= ddlTPA.SelectedValue.ToString();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                HospCode=HospitalDDL.SelectedValue.Trim().ToString();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status= statusDDL.SelectedItem.Text.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TpaZone= DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (DdlVillage.SelectedIndex > 0)
            {
                Village= DdlVillage.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                District= DdlDistrict.SelectedItem.Text.Trim();
            }

            if (DdlCardType.SelectedIndex > 0)
            {
                CardType=DdlCardType.SelectedItem.Text.Trim();
            }

            if (DdlFamilyType.SelectedIndex > 0)
            {
                FamilyType= DdlFamilyType.SelectedItem.Text.Trim();
            }

            if (DDLGender.SelectedIndex > 0)
            {
                Gender = DDLGender.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate= txtFromDate.Value.Trim();
                ToDate= txtToDate.Value.Trim();
            }
            if (DDLAgent.SelectedIndex > 0)
            {
                AgentCode= DDLAgent.SelectedValue.ToString();
            }
           	if (ddlDischargetype.SelectedIndex > 0 && RequestTypeDDL.SelectedItem.Text=="Claims")
            {
                DischargeType = ddlDischargetype.SelectedItem.Text;
            }
            
            if (txtFromDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtFromDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('From Date format is wrong.');", true);
                    return;
                }
            }
            if (txtToDate.Value.Trim().Length > 0)
            {
                string dformat = "dd/MM/yyyy";
                DateTime dDate;
                if (DateTime.TryParseExact(txtToDate.Value.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('To Date format is wrong.');", true);
                    return;
                }
            }
            dateSearchCommand = ValidateDates();

            if (entitytype == "T" || entitytype == "H")
            {
                string insurance = string.Empty;
                string subCategory = string.Empty;
                timetype = timetype == "BT" ? string.Empty : timetype;
                if (entitytype == "H")
                {
                    HospCode = entitycode;
                    entitycode = TpaCode;
                }
                if (entitytype == "T")
                {
                    insurance = TpaCode;
                }

                reportDetail = RequestType + "," + entitytype + "," + entitycode + "," + HospCode + "," + userrole + "," + InsCode + "," + TpaZone + "," + status + "," + Gender + "," + Village + "," + District + "," + FamilyType + "," + CardType + "," + subCategory + "," + DischargeType + "," + age1 + "," + age2 + "," + timetype + "," + str1 + "," + str2 + "," + FromDate + "," + ToDate; 
                //appErr.Err_Log_Write("SearchMISReport -> " + reportDetail);

                globalDataTable = objClaim.GenerateMIS(RequestType, entitytype, entitycode, HospCode, userrole, InsCode, TpaZone, status, Gender, Village, District, FamilyType, CardType, subCategory, DischargeType, age1, age2, timetype, str1, str2, FromDate, ToDate);

//appErr.Err_Log_Write("SearchMISReport -> " + globalDataTable.Rows.Count);

            }
            else
            {
                globalDataTable = objClaim.SearchMISReport(entitycode, entitytype, msssg, str1, str2, TpaZone, age1, age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, HospCode, InsCode, AgentCode, FromDate, ToDate, dateSearchCommand, viewname, RequestType, timetype, DischargeType, "", userrole);
            }
            
            
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            //ViewState["Exceldt"] = globalDataTable;
            //Session["Exceldt"] = globalDataTable;
            reportDetail = " userid : " + userid + entitycode + "-" + entitytype + "-" + HospCode + "-" + "request type : " + RequestType + " date filter type : " + timetype + " from date : " + FromDate + " to date : " + ToDate;
            //appErr.Err_Log_Write("SearchMISReport -> " + reportDetail );

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("SearchMISReport -> " + reportDetail  + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("SearchMISReport ->  " + reportDetail + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose(); 
        }
    }

    private string ValidateDates()
    {
        string entitytype = Session["entitytype"].ToString();
        string timetype = DdlDateFilter.SelectedValue;
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();

            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                if (timetype == "ST")
                {
                    dateQuery = @" and CAST(claimsubtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @" and CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }
                else if (timetype == "FST")
                {
                    if (entitytype.Equals("H"))
                    {
                        dateQuery = @" and CAST(CLAIMSUBTIME AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                    }
                    else if (entitytype.Equals("T"))
                    {
                        dateQuery = @" and CAST(ch.CLAIMSUBTIME AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                    }
                }
                else
                {
                    dateQuery = @" and ( CAST(claimsubtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) OR CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ) ";
                }
            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = @" and CAST(DATETIME_NEW AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @" and CAST(authorizedtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }
                else if (timetype == "FST")
                {
                    if (entitytype.Equals("H"))
                    {
                        dateQuery = @" and CAST(DATETIME1 AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                    }
                    else if (entitytype.Equals("T"))                   
                    {
                        dateQuery = @" and CAST(fstsubtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                    }
                }
                else
                {
                    dateQuery = @" and ( CAST(DATETIME_NEW AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) OR CAST(authorizedtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ) ";
                }
            }
            Lblmsg.Text = "This is the report between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                if (timetype == "ST")
                {
                    dateQuery = @"  and claimsubtime >GETDATE() - " + totalsize + " ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @"  and claimprotime >GETDATE() - " + totalsize + " ";
                }
                else if (timetype == "FST")
                {
                    dateQuery = @" and c.claimsubtime >GETDATE() - " + totalsize + " ";
                }
                else
                {
                    dateQuery = @" and ( (claimsubtime >GETDATE() - " + totalsize + ") OR (claimprotime >GETDATE() - " + totalsize + ") ) ";
                }
            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = @"  and DATETIME_NEW >GETDATE() - " + totalsize + " ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @"  and CAST(authorizedtime as DATETIME)>GETDATE() - " + totalsize + " ";
                }
                else if (timetype == "FST")
                {
                    if (entitytype.Equals("H"))
                    {
                        dateQuery = @"  and CAST(DATETIME1 as DATETIME)>GETDATE() - " + totalsize + " ";
                    }
                    if (entitytype.Equals("T"))
                    {
                        dateQuery = @"  and CAST(fstsubtime as DATETIME)>GETDATE() - " + totalsize + " ";
                    }
                }
                else
                {
                    dateQuery = @" and ( (DATETIME_NEW >GETDATE()- " + totalsize + " ) OR (CAST(authorizedtime as DATETIME) >GETDATE()- " + totalsize + " ) ) ";
                }

            }
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }

    private void casevolumeReport()
    {
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();

        GridView1.Visible = false;
        GridView4.Visible = false;
        GridView5.Visible = false;
        DataTable dt = null;
        DataSet ds = null;
        string tpacode = "";
        string hospcode = "";
        string FromDate = "";
        string ToDate = "";
        string timetype = "";
        string ReqType = "";

        try
        {
            if (DdlDateFilter.SelectedIndex > -1)
            {
                timetype = DdlDateFilter.SelectedValue;
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString();
            if (ddlTPA.SelectedIndex > 0)
            {
                tpacode = ddlTPA.SelectedValue.ToString();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedValue.ToString();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate= txtFromDate.Value.Trim();
                ToDate= txtToDate.Value.Trim();
            }
            int totcase = 0;
            int totProcase = 0;
            int totVldcase = 0;
            string str1 = "";
            string str2 = "";
            string str3 = "";
            int nRows = 0;
            string viewname = Session["getview"].ToString();
            string dateQuery = ValidateDates1();
            switch (entitytype)
            {
                case "H":
                    GridView2.Visible = false;
                    GridView3.Visible = true;
                    # region hospital casevolume
                    //dt = objClaim.HospitalCasevolume(ReqType, dateQuery, viewname, ToDate, FromDate, timetype);
                    hospcode = Session["entitycode"].ToString();
                    ds = objClaim.CasevolumeMis(ReqType, entitytype, tpacode, hospcode, timetype, FromDate, ToDate);
                    dt = ds.Tables[0];
                    GridView3.DataSource = dt;
                    GridView3.DataBind();

                    nRows = dt.Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = dt.Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        str2 = dt.Rows[count].ItemArray.GetValue(3).ToString().Trim();
                        if (str1.Length > 0)
                        {

                            totcase += Convert.ToInt32(str1);
                        }
                        if (str2.Length > 0)
                        {

                            totProcase += Convert.ToInt32(str2);
                        }
                    }

                    Lblmsg.Text = Lblmsg.Text + "<br>" + "Overall Total Requests : " + totcase.ToString() + "<br>" + "Overall Processed Cases : " + totProcase.ToString();
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    
                    # endregion

                    break;
                case "T":
                    GridView2.Visible = true;
                    GridView3.Visible = false;

                    #region tpa casevolume
                    //ds = objClaim.TPACasevolume(entitycode, ReqType, dateQuery, viewname, ToDate, FromDate, timetype);
                    tpacode = Session["entitycode"].ToString();
                    ds = objClaim.CasevolumeMis(ReqType, entitytype, tpacode, hospcode, timetype, FromDate, ToDate);
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        GridView2.Columns[3].Visible = true;
                    }
                    GridView2.DataSource = ds.Tables[0];
                    GridView2.DataBind();
                    nRows = ds.Tables[0].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables[0].Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        str2 = ds.Tables[0].Rows[count].ItemArray.GetValue(3).ToString().Trim();
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            str3 = ds.Tables[0].Rows[count].ItemArray.GetValue(4).ToString().Trim();
                            if (str3.Length > 0)
                            {
                                totVldcase += Convert.ToInt32(str3);
                            }
                        }
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToInt32(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totProcase += Convert.ToInt32(str2);
                        }
                    }
                    string str4 = "";
                    string str5 = "";
                    string str6 = "";
                    string str7 = "";
                    for (int count1 = 0; count1 < ds.Tables[1].Rows.Count; count1++)
                    {
                        str4 = ds.Tables[1].Rows[count1].ItemArray.GetValue(0).ToString().Trim() + ":" + ds.Tables[1].Rows[count1].ItemArray.GetValue(1).ToString().Trim();
                        str5 = str5 + ", " + str4;
                        str5 = str5.TrimStart(',');
                    }
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        int nRows1 = ds.Tables[2].Rows.Count;
                        for (int count2 = 0; count2 < nRows1; count2++)
                        {
                            str6 = ds.Tables[2].Rows[count2].ItemArray.GetValue(0).ToString().Trim() + ":" + ds.Tables[2].Rows[count2].ItemArray.GetValue(1).ToString().Trim();
                            str7 = str7 + ", " + str6;
                            str7 = str7.TrimStart(',');
                        }
                        Lblmsg.Text = Lblmsg.Text + "<br>" + " Overall Total Requests : " + totcase.ToString() + "<br>" + " Overall Processed Cases : " + totProcase.ToString() + "(" + str5.ToString() + ")<br>" + " Overall Validated Cases : " + totVldcase.ToString() + "(" + str7.ToString() + ")";
                    }
                    else
                    {
                        Lblmsg.Text = Lblmsg.Text + "<br>" + "Overall Total Requests : " + totcase.ToString() + "<br>" + "Overall Processed Cases : " + totProcase.ToString() + "(" + str5.ToString() + ")<br>";
                    }
                    if (ds.Tables[0].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }

                    dt = ds.Tables[0];
                    
                    # endregion

                    break;
                case "HS":
                    GridView2.Visible = true;
                    GridView3.Visible = true;

                    # region HS casevolume
                    ViewState["abc"] = RequestTypeDDL.SelectedItem.Text + " Statistics ";
                    ds = objClaim.HSCasevolume(ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);

                    if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                    {
                        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                        {
                            GridView3.Visible = true;
                        }
                        else
                        {
                            GridView3.Visible = false;
                        }
                        GridView3.Columns[1].Visible = true;
                        GridView3.Columns[0].Visible = false;
                        GridView3.DataSource = ds.Tables[0];
                        GridView3.DataBind();
                        GridView2.Visible = false;
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        GridView3.Visible = true;
                        GridView3.Columns[0].Visible = true;
                        GridView3.Columns[1].Visible = false;
                        GridView3.DataSource = ds.Tables[0];
                        GridView3.DataBind();
                        GridView2.Visible = false;

                    }
                    else if (ddlTPA.SelectedIndex > 0)
                    {
                        GridView2.Visible = true;
                        GridView2.Columns[0].Visible = true;
                        GridView2.Columns[1].Visible = false;
                        GridView2.DataSource = ds.Tables[0];
                        GridView2.DataBind();
                        GridView3.Visible = false;
                    }
                    else
                    {
                        GridView3.Visible = true;
                        GridView3.Columns[0].Visible = true;
                        GridView3.Columns[1].Visible = false;
                        GridView2.Visible = true;
                        //GridView2.Columns[0].Visible = true;
                        //GridView2.Columns[1].Visible = false;

                        GridView2.DataSource = ds.Tables[0];
                        GridView2.DataBind();
                        GridView3.DataSource = ds.Tables[1];
                        GridView3.DataBind();
                    }


                    nRows = ds.Tables[0].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables[0].Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        str2 = ds.Tables[0].Rows[count].ItemArray.GetValue(3).ToString().Trim();

                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToInt32(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totProcase += Convert.ToInt32(str2);
                        }
                    }

                    Lblmsg.Text = Lblmsg.Text + "<br>" + " Overall Total Requests : " + totcase.ToString() + "<br>" + " Overall Processed Cases : " + totProcase.ToString();
                    if (ds.Tables[0].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    dt = ds.Tables[0];

                    # endregion
                    break;
                case "I":
                    GridView2.Visible = true;
                    GridView3.Visible = true;
                    # region Insurance casevolume
                    ViewState["abc"] = RequestTypeDDL.SelectedItem.Text + " Statistics ";
                    ds = objClaim.INSCasevolume(ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
                    if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                    {
                        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                        {
                            GridView3.Visible = true;
                        }
                        else
                        {
                            GridView3.Visible = false;
                        }
                        ds.Clear();
                        GridView3.Columns[1].Visible = true;
                        GridView3.Columns[0].Visible = false;
                        GridView3.DataSource = ds.Tables[0];
                        GridView3.DataBind();
                        GridView2.Visible = false;
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        ds.Clear();
                        GridView3.Visible = true;
                        GridView3.Columns[0].Visible = true;
                        GridView3.Columns[1].Visible = false;
                        GridView3.DataSource = ds.Tables[0];
                        GridView3.DataBind();
                        GridView2.Visible = false;

                    }
                    else if (ddlTPA.SelectedIndex > 0)
                    {
                        GridView2.Visible = true;
                        //GridView2.Columns[0].Visible = true;
                        //GridView2.Columns[1].Visible = false;
                        GridView2.DataSource = ds.Tables[0];
                        GridView2.DataBind();
                        GridView3.Visible = false;
                    }
                    else
                    {
                        GridView3.Visible = true;
                        GridView3.Columns[0].Visible = true;
                        GridView3.Columns[1].Visible = false;
                        GridView2.Visible = true;
                        //GridView2.Columns[0].Visible = true;
                        //GridView2.Columns[1].Visible = false;

                        GridView2.DataSource = ds.Tables[0];
                        GridView2.DataBind();
                        GridView3.DataSource = ds.Tables[1];
                        GridView3.DataBind();
                    }


                    nRows = ds.Tables[0].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables[0].Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        str2 = ds.Tables[0].Rows[count].ItemArray.GetValue(3).ToString().Trim();

                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToInt32(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totProcase += Convert.ToInt32(str2);
                        }
                    }
                    Lblmsg.Text = Lblmsg.Text + "<br>" + " Overall Total Requests : " + totcase.ToString() + "<br>" + " Overall Processed Cases : " + totProcase.ToString();
                    if (ds.Tables[0].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    dt = ds.Tables[0];
                    # endregion
                    break;
                case "D":
                    break;
                case "C":
                    break;
                case "P":
                    break;
                case "B":
                    break;
            }
            //ViewState["Exceldt"] = dt;
            Session["Exceldt"] = dt;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("casevolumeReport() -> " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("casevolumeReport() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (ds != null)
                ds.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    } 

    private string ValidateDates1()
    {
        string timetype = DdlDateFilter.SelectedValue;
        string entitytype = Session["entitytype"].ToString();
        string msg = "";
        switch (entitytype)
        {
            case "H":
                if (HospitalDDL.SelectedIndex > 0)
                {
                    msg = " Hospital : " + HospitalDDL.SelectedItem.Text;
                }
                else
                {
                    msg = " Affiliated Payers ";
                }
                break;
            case "T":
                if (ddlTPA.SelectedIndex > 0)
                {
                    msg = " Payer : " + ddlTPA.SelectedItem.Text;
                }
                else
                {
                    msg = " Affiliated Hospitals ";
                }
                break;
            case "HS":
                if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                {
                    msg = " Payer : " + ddlTPA.SelectedItem.Text + " , Hospital : " + HospitalDDL.SelectedItem.Text;
                }
                else if (HospitalDDL.SelectedIndex > 0)
                {
                    msg = " Hospital : " + HospitalDDL.SelectedItem.Text;
                }
                else if (ddlTPA.SelectedIndex > 0)
                {
                    msg = " Payer : " + ddlTPA.SelectedItem.Text;
                }
                else
                {
                    msg = " Payers and Hospitals";
                }
                break;
            case "I":
                if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                {
                    msg = " Date wise " + ViewState["abc"] + " for Payer : " + ddlTPA.SelectedItem.Text + " , Hospital : " + HospitalDDL.SelectedItem.Text;
                }
                else if (HospitalDDL.SelectedIndex > 0)
                {
                    msg = " Payer wise " + ViewState["abc"] + " for Hospital : " + HospitalDDL.SelectedItem.Text;
                }
                else if (ddlTPA.SelectedIndex > 0)
                {
                    msg = " Hospital wise " + ViewState["abc"] + " for Payer : " + ddlTPA.SelectedItem.Text;
                }
                else
                {
                    msg = " Payer and Hospital wise " + ViewState["abc"];
                }
                break;
        }
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                if (timetype == "ST")
                {
                    dateQuery = @" and CAST(claimsubtime as DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @" and CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else
                {
                    dateQuery = @" and ( CAST(claimsubtime as DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) OR CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ) ";
                }
            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = @" and CAST(DATETIME_NEW AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else if (timetype == "AT")
                {
                    dateQuery = @" and CAST(authorizedtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
                }

                else
                {
                    dateQuery = @" and ( CAST(DATETIME_NEW AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) OR CAST(authorizedtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ) ";
                }
            }
            switch (entitytype)
            {
                case "H":
                    if (ViewState["abc"] == "CaseVolume")
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Statistics for Affiliated Payers between " + fromdate + " and " + tilldate + "";
                    }
                    else
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Billing Statistics for " + msg + " between " + fromdate + " and " + tilldate + "";
                    }
                    break;
                case "T":
                    if (ViewState["abc"] == "CaseVolume")
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Statistics for Affiliated Hospitals between " + fromdate + " and " + tilldate + "";
                    }
                    else
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Billing Statistics for " + msg + " between " + fromdate + " and " + tilldate + "";
                    }
                    break;
                case "HS":
                    Lblmsg.Text = ViewState["abc"] + " for " + msg + " betweem " + fromdate + " and " + tilldate + "";
                    break;
                case "I":
                    Lblmsg.Text = msg + " between " + fromdate + " and " + tilldate + "";
                    break;
            }
            return dateQuery;
        }
        else
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {

                if (timetype == "ST")
                {
                    dateQuery = @" and CONVERT(varchar,claimsubtime,103)=CONVERT(varchar,GETDATE(),103) ";


                }

                else if (timetype == "AT")
                {
                    dateQuery = @" and CONVERT(varchar,claimprotime,103)=CONVERT(varchar,GETDATE(),103) ";

                }

                else
                {
                    dateQuery = @" and ( CONVERT(varchar,claimsubtime,103)=CONVERT(varchar,GETDATE(),103) OR CONVERT(varchar,claimprotime,103)=CONVERT(varchar,GETDATE(),103) ) ";
                }
            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = " and  CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103) ";


                }

                else if (timetype == "AT")
                {
                    dateQuery = " and  CONVERT(VARCHAR,authorizedtime,103)=CONVERT(VARCHAR,GETDATE(),103) ";

                }

                else
                {
                    dateQuery = @" and ( CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103) OR  CONVERT(VARCHAR,authorizedtime ,103)=CONVERT(VARCHAR,GETDATE(),103))  ";
                }
            }
            switch (entitytype)
            {
                case "H":
                    if (ViewState["abc"] == "CaseVolume")
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Statistics for Affiliated Payers  for Today";
                    }
                    else
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Billing Statistics for " + msg + " for Today";
                    }
                    break;
                case "T":
                    if (ViewState["abc"] == "CaseVolume")
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Statistics for Affiliated Hospitals  for Today";
                    }
                    else
                    {
                        Lblmsg.Text = RequestTypeDDL.SelectedItem.Text + " Billing Statistics for " + msg + " for Today";
                    }
                    break;
                case "HS":
                    Lblmsg.Text = ViewState["abc"] + " for " + msg + " for Today";
                    break;
                case "I":
                    Lblmsg.Text = msg + " for Today";
                    break;
            }
            return dateQuery;
        }
    }

    void billmisReport()
    {
        DataTable dt = null;
        DataSet ds = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            GridView1.Visible = false;
            GridView2.Visible = false;
            GridView3.Visible = false;

            string hospcode = HospitalDDL.SelectedValue.Trim();
            string tpacode = ddlTPA.SelectedValue.Trim();
            string viewname = Session["getview"].ToString();
            string ReqType = RequestTypeDDL.SelectedItem.Text;
            string ToDate = txtToDate.Value.ToString();
            string FromDate = txtFromDate.Value.ToString();
            string timetype = "";
            if (DdlDateFilter.SelectedIndex > -1)
            {
                timetype = DdlDateFilter.SelectedValue;
            }
            string dateQuery = ValidateDates1();
            switch (entitytype)
            {
                case "T":
                    GridView5.Visible = true;
                    GridView4.Visible = false;
                    # region tpa billmis
                    if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                    {
                        if (HospitalDDL.SelectedIndex > 0)
                        {
                            GridView5.Columns[0].Visible = false;
                            GridView5.Columns[1].Visible = true;
                        }
                        else
                        {
                            GridView5.Columns[1].Visible = false;
                            GridView5.Columns[0].Visible = true;
                        }
                    }
                    else
                    {
                        if (HospitalDDL.SelectedIndex > 0)
                        {
                            GridView5.Columns[0].Visible = false;
                            GridView5.Columns[1].Visible = true;
                        }
                        else
                        {
                            GridView5.Columns[1].Visible = false;
                            GridView5.Columns[0].Visible = true;
                        }
                    }
                    dt = objClaim.TPABillMIS(ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
                    GridView5.DataSource = dt;
                    GridView5.DataBind();
                    string cachekey = "billmis_" + Session.SessionID;
                    Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    double totcase = 0;
                    double totProcase = 0;
                    double totVldcase = 0;
                    string str1 = "";
                    string str2 = "";
                    string str3 = "";
                    int nRows = dt.Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = dt.Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str2 = dt.Rows[count].ItemArray.GetValue(2).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        if (str1.Length > 0)
                        {
                            totcase += float.Parse(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totProcase += float.Parse(str2);
                        }
                    }
                    Lblmsg.Text = Lblmsg.Text + "<br>" + "Overall REQ. AMT.(INR): " + totcase.ToString() + "<br>" + "Overall APP. AMT.(INR): " + totProcase.ToString();
                    if (nRows < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    # endregion
                    break;

                case "H":
                    GridView4.Visible = true;
                    GridView5.Visible = false;
                    # region hospital billmis

                    if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                    {
                        if (ddlTPA.SelectedIndex > 0)
                        {
                            GridView4.Columns[0].Visible = false;
                            GridView4.Columns[1].Visible = true;
                        }
                    }
                    else
                    {
                        if (ddlTPA.SelectedIndex > 0)
                        {
                            GridView4.Columns[0].Visible = false;
                            GridView4.Columns[1].Visible = true;
                        }
                    }
                    dt = objClaim.HospitalBillMIS(ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
                    GridView4.DataSource = dt;
                    GridView4.DataBind();
                    totcase = 0;
                    totProcase = 0;
                    nRows = dt.Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = dt.Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace("Rs", "").Replace(".00", "");
                        str2 = dt.Rows[count].ItemArray.GetValue(2).ToString().Trim().Replace("Rs", "").Replace(".00", "");
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totProcase += Convert.ToDouble(str2);
                        }
                    }
                    Lblmsg.Text = Lblmsg.Text + "<br>" + "Overall REQ AMT.(INR): " + totcase.ToString() + "<br>" + "Overall APP AMT.(INR): " + totProcase.ToString();
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }

                    # endregion
                    break;
                case "HS":
                    # region hs billmis

                    ViewState["abc"] = RequestTypeDDL.SelectedItem.Text + " Billing Statistics ";
                    ds = objClaim.HSBillMIS(ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);

                    if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                    {
                        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                        {
                            GridView4.Visible = true;
                        }
                        else
                        {
                            GridView4.Visible = false;
                        }
                        GridView4.Columns[0].Visible = false;
                        GridView4.Columns[1].Visible = true;
                        GridView4.DataSource = ds.Tables["dt"];
                        GridView4.DataBind();
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        GridView4.Visible = true;
                        GridView4.Columns[1].Visible = false;
                        GridView4.Columns[0].Visible = true;
                        GridView4.DataSource = ds.Tables["dt"];
                        GridView4.DataBind();
                    }
                    else if (ddlTPA.SelectedIndex > 0)
                    {
                        GridView5.Visible = true;
                        GridView5.Columns[1].Visible = false;
                        GridView5.Columns[0].Visible = true;
                        GridView5.DataSource = ds.Tables["dt"];
                        GridView5.DataBind();
                    }
                    else
                    {
                        GridView4.Visible = true;
                        GridView4.Columns[1].Visible = false;
                        GridView4.Columns[0].Visible = true;
                        GridView5.Visible = true;
                        GridView5.Columns[1].Visible = false;
                        GridView5.Columns[0].Visible = true;
                        GridView4.DataSource = ds.Tables["dt1"];
                        GridView4.DataBind();
                        GridView5.DataSource = ds.Tables["dt"];
                        GridView5.DataBind();
                    }
                    double totreqamt = 0;
                    double totappamt = 0;
                    str1 = "";
                    str2 = "";
                    nRows = ds.Tables["dt"].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(1).ToString().Trim();
                        str2 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        if (str1.Length > 0)
                        {
                            totreqamt += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str2);
                        }
                    }
                    Lblmsg.Text = Lblmsg.Text + "<br>" + " Overall Total Request Amount : " + totreqamt.ToString() + "<br>" + " Overall Total Approved Amount : " + totappamt.ToString();
                    if (ds.Tables["dt"].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to show!!!";
                    }
                    dt = ds.Tables["dt"];
                    # endregion
                    break;

                case "I":
                    # region Insurace billmis

                    ViewState["abc"] = RequestTypeDDL.SelectedItem.Text + " Billing Statistics ";
                    ds = objClaim.INSBillMIS(entitycode, ReqType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
                    if ((ddlTPA.SelectedIndex > 0) && (HospitalDDL.SelectedIndex > 0))
                    {
                        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                        {
                            GridView4.Visible = true;
                        }
                        else
                        {
                            GridView4.Visible = false;
                        }
                        GridView4.Columns[0].Visible = false;
                        GridView4.Columns[1].Visible = true;
                        GridView4.DataSource = ds.Tables["dt"];
                        GridView4.DataBind();
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        GridView4.Visible = true;
                        GridView4.Columns[1].Visible = false;
                        GridView4.Columns[0].Visible = true;
                        GridView4.DataSource = ds.Tables["dt"];
                        GridView4.DataBind();
                    }
                    else if (ddlTPA.SelectedIndex > 0)
                    {
                        GridView5.Visible = true;
                        GridView5.Columns[1].Visible = false;
                        GridView5.Columns[0].Visible = true;
                        GridView5.DataSource = ds.Tables["dt"];
                        GridView5.DataBind();
                    }
                    else
                    {
                        GridView4.Visible = true;
                        GridView4.Columns[1].Visible = false;
                        GridView4.Columns[0].Visible = true;
                        GridView5.Visible = true;
                        GridView5.Columns[1].Visible = false;
                        GridView5.Columns[0].Visible = true;
                        GridView4.DataSource = ds.Tables["dt1"];
                        GridView4.DataBind();
                        GridView5.DataSource = ds.Tables["dt"];
                        GridView5.DataBind();
                    }
                    totreqamt = 0;
                    totappamt = 0;
                    str1 = "";
                    str2 = "";
                    nRows = ds.Tables["dt"].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(1).ToString().Trim();
                        str2 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(2).ToString().Trim();
                        if (str1.Length > 0)
                        {
                            totreqamt += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str2);
                        }
                    }
                    Lblmsg.Text = Lblmsg.Text + "<br>" + " Overall Total Request Amount : " + totreqamt.ToString() + "<br>" + " Overall Total Approved Amount : " + totappamt.ToString();
                    if (ds.Tables["dt"].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to show!!!";
                    }
                    dt = ds.Tables["dt"];
                    # endregion
                    break;
                case "D":
                    break;
                case "C":
                    break;
                case "P":
                    break;
                case "B":
                    break;
            }
            //ViewState["Exceldt"] = dt;
            Session["Exceldt"] = dt;
        }
        finally
        {

            if (dt != null)
                dt.Dispose();
            if (ds != null)
                ds.Dispose();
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
                    payer = ddlTPA.SelectedItem.Text;
                    provider = Session["entityname"].ToString();
                    break;
                case "T":
                    payer = Session["entityname"].ToString();
                    provider = HospitalDDL.SelectedItem.Text;
                    break;
                case "HS":
                    payer = ddlTPA.SelectedItem.Text;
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
                BO.TIMEFROM = DateTime.Now.AddDays(-60).ToString("dd/MM/yyyy");
            }
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    } 

    public void getTPAZOne()
    {
        DataTable zonedt = null;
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
                    Application["TPAZONE"] = objZone.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {

            if (zonedt != null)
                zonedt.Dispose();
        }
    } 

    public void getHospZone()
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

    //added by Nithya on 10-12-2013
    private void fillStatus()
    {
        try
        {

            statusDDL.Items.Clear();

            if (RequestTypeDDL.SelectedItem.Text == "Claims")
            {
                statusDDL.Items.AddRange(objHelper.GetAllClaimsStatus());
            }
            else
            {
                statusDDL.Items.AddRange(objHelper.GetAllPreAuthStatus());
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void fillTAT()
    {
		try
        {
        ddlTAT.Items.Clear();
        if (RequestTypeDDL.SelectedItem.Text == "Claims")
        {
            ddlTAT.Items.AddRange(objHelper.GetTATClaims());
        }
        else
        {
            ddlTAT.Items.AddRange(objHelper.GetTATPreauth());
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',10000);", true);
		}
        catch (Exception ex)
        {
            throw ex;
        }   
 	} 

    private string PackageValidateDates()
    {
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            dateQuery = " and DATETIME_NEW between CONVERT(Date,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
            Lblmsg.Text = "Package wise number of cases  between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {
            dateQuery = "  and DATETIME_NEW >GETDATE()- " + totalsize + " ";
            Lblmsg.Text = "Package wise number of cases for last " + totalsize + "  days!!";
            return dateQuery;
        }
    } 

    void MaternityMIS()
    {
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();

        string msgtype = "";
        GridView1.Visible = false;
        GridView2.Visible = false;
        GridView3.Visible = false;
        GridView4.Visible = false;
        GridView5.Visible = false;
        GVPackageMIS.Visible = false;

        DataTable dt = null;
        DataSet ds=null;
        try
        { 
            string hospcode = HospitalDDL.SelectedValue.Trim();
            string tpacode = ddlTPA.SelectedValue.Trim();
            string reqtype=RequestTypeDDL.SelectedItem.Text;
            string viewname=Session["getview"].ToString();
            string dateQuery = MaternityValidateDates();
            string ToDate=txtToDate.Value.ToString();
            string FromDate = txtFromDate.Value.ToString();
            switch (entitytype)
            {
                case "T":
                    GVMaternityHosp.Visible = false;
                    GVMaternityTPA.Visible = true;
                    # region TPA Maternity MIS
                    dt = objClaim.TPAMaternityMIS(reqtype, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
                    GVMaternityTPA.DataSource = dt;
                    GVMaternityTPA.DataBind();
                    double totcase = 0;
                    double totbillamt = 0;
                    double totappamt = 0;
                    string str1 = "";
                    string str2 = "";
                    string str3 = "";
                    int nRows = dt.Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = dt.Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str2 = dt.Rows[count].ItemArray.GetValue(4).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str3 = dt.Rows[count].ItemArray.GetValue(5).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totbillamt += Convert.ToDouble(str2);
                        }
                        if (str3.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str3);
                        }
                    }
                    Lblmsg.Text = "Hospital " + Lblmsg.Text + "<br>" + "Overall Cases : " + totcase.ToString() + "<br>" + "Overall Bill Amount : " + totbillamt.ToString() + "<br>" + "Overall Approved Amount : " + totappamt.ToString(); ;
                    if (nRows < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    # endregion 
                    break;
                case "H":
                    GVMaternityHosp.Visible = true;
                    GVMaternityTPA.Visible = false;
                    # region Hospital Maternity MIS
                    dt = objClaim.HospitalMaternityMIS(reqtype, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
                    GVMaternityHosp.DataSource = dt;
                    GVMaternityHosp.DataBind();
                    totcase = 0;
                    totbillamt = 0;
                    totappamt = 0;
                    nRows = dt.Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = dt.Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str2 = dt.Rows[count].ItemArray.GetValue(4).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str3 = dt.Rows[count].ItemArray.GetValue(5).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totbillamt += Convert.ToDouble(str2);
                        }
                        if (str3.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str3);
                        }
                    }
                    Lblmsg.Text = "Payer " + Lblmsg.Text + "<br>" + "Overall Cases : " + totcase.ToString() + "<br>" + "Overall Bill Amount : " + totbillamt.ToString() + "<br>" + "Overall Approved Amount : " + totappamt.ToString();
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                    
                    # endregion 
                   
                    break;
                case "HS":
                    GVMaternityTPA.Visible = true;
                    GVMaternityHosp.Visible = true;
                    # region HS Maternity MIS
                    ds = objClaim.HSMaternityMIS(reqtype, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
                    GVMaternityTPA.DataSource = ds.Tables["dt"];
                    GVMaternityTPA.DataBind();
                    GVMaternityHosp.DataSource = ds.Tables["dt1"];
                    GVMaternityHosp.DataBind();
                    totcase = 0;
                    totbillamt = 0;
                    totappamt = 0;
                    nRows = ds.Tables["dt"].Rows.Count;
                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str2 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(4).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str3 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(5).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totbillamt += Convert.ToDouble(str2);
                        }
                        if (str3.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str3);
                        }
                    }
                    Lblmsg.Text = "Payer and Hopital " + Lblmsg.Text + "<br>" + "Overall Cases : " + totcase.ToString() + "<br>" + "Overall Bill Amount : " + totbillamt.ToString() + "<br>" + "Overall Approved Amount : " + totappamt.ToString();
                    if (ds.Tables["dt"].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to show!!!";
                    }
                    dt = ds.Tables["dt"];
                    # endregion
                    break;
                case "I":
                    GVMaternityTPA.Visible = true;
                    GVMaternityHosp.Visible = true;
                    # region Ins Maternity MIS
                    ds = objClaim.INSMaternityMIS(entitycode, reqtype, dateQuery, viewname, ToDate,FromDate, hospcode, tpacode);
                    GVMaternityTPA.DataSource =ds.Tables["dt"];
                    GVMaternityTPA.DataBind();
                    GVMaternityHosp.DataSource = ds.Tables["dt1"];
                    GVMaternityHosp.DataBind();
                    totcase = 0;
                    totbillamt = 0;
                    totappamt = 0;
                    nRows = ds.Tables["dt"].Rows.Count;

                    for (int count = 0; count < nRows; count++)
                    {
                        str1 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(1).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str2 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(4).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        str3 = ds.Tables["dt"].Rows[count].ItemArray.GetValue(5).ToString().Trim().Replace(",", "").Replace(".00", "").Replace("/", "");
                        if (str1.Length > 0)
                        {
                            totcase += Convert.ToDouble(str1);
                        }
                        if (str2.Length > 0)
                        {
                            totbillamt += Convert.ToDouble(str2);
                        }
                        if (str3.Length > 0)
                        {
                            totappamt += Convert.ToDouble(str3);
                        }
                    }
                    Lblmsg.Text = "Payer and Hopital " + Lblmsg.Text + "<br>" + "Overall Cases : " + totcase.ToString() + "<br>" + "Overall Bill Amount : " + totbillamt.ToString() + "<br>" + "Overall Approved Amount : " + totappamt.ToString();
                    if (ds.Tables["dt"].Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to show!!!";
                    }
                    dt = ds.Tables["dt"];
                    # endregion
                    break;
            }
            //ViewState["Exceldt"] = dt;
            Session["Exceldt"] = dt;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (ds != null)
                ds.Dispose();
        }
    } 

    private string MaternityValidateDates()
    {
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dateQuery = @" and cast(claimsubtime as DATETIME) between CONVERT(DATETIME,?,103) and dateadd(day,1,CONVERT(DATETIME,?,103))";
            }
            else
            {
                dateQuery = @" and CAST(DATETIME_NEW as DATETIME)  between  CONVERT(DATETIME,?,103) and dateadd(day,1,CONVERT(DATETIME,?,103)) ";
            }
            Lblmsg.Text = "Date wise number of Maternity cases  between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {

                dateQuery = " and CAST(claimsubtime as DATETIME)>GETDATE()- " + totalsize + " ";
            }
            else
            {
                dateQuery = "  and CAST(DATETIME_NEW as DATETIME) >GETDATE()- " + totalsize + " ";
            }
            Lblmsg.Text = "Date wise number of Maternity cases for last " + totalsize + "  days!!";
            return dateQuery;
        }
    } 

    private void FillAgents()
    {
        DataTable branchdt = null;
        DataTable newdt = null;
        try
        {
            DDLAgent.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerPolicyAgents";
            if (Cache[cachekey] == null)
            {
                objPayerNewAgent.GetPayerPolicyAgents(entitycode);
            }

            if (Cache[cachekey] != null)
            {

                branchdt = (DataTable)Cache[cachekey];

                string filter = "";
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    filter = " BRANCH_ZONE='" + DDLtpaZone.SelectedValue.Trim() + "' ";
                }

                if (branchdt.Rows.Count > 0)
                {
                    if (filter.Length > 3)
                    {
                        DataRow[] newrow = branchdt.Select(filter);
                        newdt = branchdt.Clone();
                        foreach (DataRow row in newrow)
                        {
                            newdt.ImportRow(row);
                        }
                        if (newdt.Rows.Count > 0)
                        {
                            DDLAgent.DataSource = newdt;
                            DDLAgent.DataTextField = Convert.ToString(newdt.Columns["AGENT_NAME"]);
                            DDLAgent.DataValueField = Convert.ToString(newdt.Columns["AGENTID"]);
                            DDLAgent.DataBind();
                        }
                    }
                    else
                    {
                        DDLAgent.DataSource = branchdt;
                        DDLAgent.DataTextField = Convert.ToString(branchdt.Columns["AGENT_NAME"]);
                        DDLAgent.DataValueField = Convert.ToString(branchdt.Columns["AGENTID"]);
                        DDLAgent.DataBind();
                    }
                }
                DDLAgent.Items.Insert(0, "DIRECT");
                DDLAgent.Items[0].Value = "DIRECT";
            }
            DDLAgent.Items.Insert(0, "Select Agent");
            DDLAgent.Items[0].Value = "0";
        }
        finally
        {
            if (branchdt != null)
                branchdt.Dispose();
            if (newdt != null)
                newdt.Dispose();
        }
    } 
    #endregion
}