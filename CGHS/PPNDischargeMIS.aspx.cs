using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
public partial class CGHS_PPNDischargeMIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    ClaimsBAL objClaim = new ClaimsBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidator = new EnablePayerValidatorRoleBAL();
    PenaltyMasterBAL objPenaltyMaster = new PenaltyMasterBAL();
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region PRIVATE METHODS

    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        string entitycode = "";
        string keyEntityCodeCahe = "";
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.GetPayerTPAAff2(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    public void getTPAZOne()
    {
        string entitycode = "";
        string entitytype = "";
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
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
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private string ValidateDates()
    {
        int totalsize = 15;//default last 15 Days
        string entitytype = Session["entitytype"].ToString();
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();

            dateQuery = @" and ( CAST(claimsubtime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) OR CAST(claimprotime AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ) ";
            Lblmsg.Text = "This is the report between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {

            dateQuery = @" and ( (claimsubtime >GETDATE() - " + totalsize + ") OR (claimprotime >GETDATE() - " + totalsize + ") ) ";
            Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }

    private void GenerateMIS()
    {
        DataTable gdt = null;
        try
        {
            gdt = searchResult("generateMis");

            string cachkey = "FM_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }

            ViewState["Exceldt"] = gdt;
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
            if(gdt != null) gdt.Dispose();
        }
    }

#endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "FM_MIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string requesttype = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["reqtype"] != null)
                    {
                        requesttype = Convert.ToString(Request.QueryString["reqtype"]);
                        ViewState["reqtype"] = requesttype;
                    }
                    switch (entitytype)
                    {
                        case "H":
                            LblPayerProvider.Text = "TPA/Payer";
                            FillTpaDdl();
                            MisGridView.Columns[3].HeaderText = "Payer";
                            break;
                        case "T":
                            getAffHospitals();
                            LblPayerProvider.Text = "Hospital";                    
                            break;
                    }
                    string cachkey = "FM_MIS" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    getAffHospitals();
                    getTPAZOne();
                    objHelperBAL = new HelperBAL();
                    ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                    DdlStatus.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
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
        }
    }

    protected void BTNMIS_Click(object sender, EventArgs e)
    {
        try
        {
            GenerateMIS();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            cachkey = "FM_MIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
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
            soDt = (DataTable)ViewState["Exceldt"];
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
                    oDt.Columns.Remove("IP_OPNO");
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
        
            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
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

    protected void Expandmis_Click(object sender, EventArgs e)
    {
       DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        try
        {
            soDt = searchResult("expandedMis");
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
                    oDt.Columns.Remove("fstsubtime");
                    oDt.Columns.Remove("billamt");
                    oDt.Columns["PREAUTHAMT"].ColumnName = "Preauth Amt.";
               
                //update column name in excel file
                oDt.Columns["refno"].ColumnName = "Ref No.";
                oDt.Columns["STATUS"].ColumnName = "Status";
                oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
                oDt.Columns["pr_sex"].ColumnName = "Gender";
                oDt.Columns["PR_AGE"].ColumnName = "Patient Age";
                oDt.Columns["PR_MOBILE"].ColumnName = "Mobile";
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
               
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "Final App Amt.";                
              
                //Remove column name in excel file
                oDt.Columns.Remove("DATEORDER");
                oDt.Columns.Remove("HOSPCODE");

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

                if (oDt.Columns.Contains("AADHAR_CARD_NO"))
                {
                    oDt.Columns.Remove("AADHAR_CARD_NO");
                }
            }
            switch (entitytype)
            {
                case "H":
                    oDt.Columns.Remove("hospadd");
                    oDt.Columns["pr_tpa"].ColumnName = "Payer";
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
                            oDt.Columns.Remove("agentname");
                        }

                        if (oDt.Columns.Contains("agentname"))
                        {
                            oDt.Columns["agentname"].ColumnName = "Agent Name";
                        }
                        oDt.Columns["MEMBCATEGORY"].ColumnName = "Member Caste/Category";
                        oDt.Columns["EMPLOYER_VILLAGE"].ColumnName = "Corporate/Cooperative Society Village";
                        oDt.Columns["EMPLOYER_TALUK"].ColumnName = "Corporate/Cooperative Society Taluk";
                        oDt.Columns["EMPLOYER_DISTRICT"].ColumnName = "Corporate/Cooperative Society District";
                        oDt.Columns["RELATION"].ColumnName = "Relation with Primary Insured/Main Member";
                        oDt.Columns["EMP_OCCUPATION"].ColumnName = "Main Member Occupation";
                        oDt.Columns["ROOMTYPE"].ColumnName = "Room/Ward Type";
                        oDt.Columns["ProposedLineTreatment"].ColumnName = "Proposed Line of Treatment";
                        oDt.Columns["REMARKS"].ColumnName = "Remarks";
                        oDt.Columns["PACKAGE_PRO"].ColumnName = "Package/Procedure Name";
                        oDt.Columns["PACKAGE_RATE"].ColumnName = "Package/Procedure Rate";

                        oDt.Columns["PACKAGE_PROC2"].ColumnName = "Package/Procedure Name 2";
                        oDt.Columns["PACKAGE_RATE2"].ColumnName = "Package/Procedure Rate 2";

                        oDt.Columns["PACKAGE_PROC3"].ColumnName = "Package/Procedure Name 3";
                        oDt.Columns["PACKAGE_RATE3"].ColumnName = "Package/Procedure Rate 3";

                        oDt.Columns["PACKAGE_PROC4"].ColumnName = "Package/Procedure Name 4";
                        oDt.Columns["PACKAGE_RATE4"].ColumnName = "Package/Procedure Rate 4";

                        oDt.Columns["PACKAGE_PROC5"].ColumnName = "Package/Procedure Name 5";
                        oDt.Columns["PACKAGE_RATE5"].ColumnName = "Package/Procedure Rate 5";

                        oDt.Columns["EMPLOYEENAME"].ColumnName = "Main Member/Employee";
                        oDt.Columns["PREM_RECIEPTNO"].ColumnName = "Premium Paid Receipt Number";
                        oDt.Columns["ADAILMENT"].ColumnName = "Chief Complaints / Admission Ailment";
                        oDt.Columns["TREATDOCTOR"].ColumnName = "Treating Doctor";
                        oDt.Columns["PATIENTID"].ColumnName = "Doctor Registration No";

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
            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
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

    protected DataTable searchResult(string reportType)
    {
        DataTable globalDataTable = null;
        try
        {
            string viewname = Session["getview"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string msssg = "Select Claims TAT";

            string FromDate = string.Empty;
            string ToDate = string.Empty;
            string TAT = string.Empty;
            string str1 = string.Empty;
            string str2 = string.Empty;
            string age1 = string.Empty; ;
            string age2 = string.Empty;

            string GroupID = string.Empty;
            string BranchZone = string.Empty;
            string BranchCode = string.Empty;
            string PolicyType = string.Empty;
            string Corporate = string.Empty;
            string MembType = string.Empty;
            string InsCode = string.Empty;

            string timetype = string.Empty;
            string RequestType = "Claims";
            string TpaCode = string.Empty;
            string HospCode = string.Empty;
            string status = DdlStatus.SelectedIndex > 0 ? DdlStatus.SelectedItem.Text.Trim() : string.Empty;
            string TpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Text.Trim() : string.Empty;
            string Village = string.Empty;
            string District = string.Empty;
            string CardType = string.Empty;
            string FamilyType = string.Empty;
            string Gender = string.Empty;
            string AgentCode = string.Empty;
            string DischargeType = ddlDischargetype.SelectedIndex > 0 ? ddlDischargetype.SelectedItem.Text : string.Empty;
            string subCategory = string.Empty;
            string userrole = Convert.ToString(Session["userrole"]);

            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }

            if (entitytype == "T")
            {
                HospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.Trim() : string.Empty;
            }
            else if (entitytype == "H")
            {
                TpaCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.Trim() : string.Empty;
            }

            string dateSearchCommand = ValidateDates();

            switch (reportType.ToLower())
            {
                case "expandedmis":
                    globalDataTable = objClaim.ExpandMIS(entitycode, entitytype, msssg, str1, str2, TpaZone, age1, age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, HospCode, InsCode, AgentCode, FromDate, ToDate, dateSearchCommand, viewname, RequestType, timetype, DischargeType, subCategory,userrole);
                    break;
                default:
                    globalDataTable = objClaim.SearchMISReport(entitycode, entitytype, msssg, str1, str2, TpaZone, age1, age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, HospCode, InsCode, AgentCode, FromDate, ToDate, dateSearchCommand, viewname, RequestType, timetype, DischargeType, subCategory,userrole);
                    break;
            }

        }

        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        return globalDataTable;
    }

    #endregion

}
