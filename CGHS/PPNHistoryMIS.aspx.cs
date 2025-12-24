/*'**************************************************************************************************
'   File Name			: PPNHistoryMIS.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: History MIS View
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 21/01/2011           Rex                     Add Filter By Condition with Three Options Submission Time ,Authorized Time and Both
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
/// <summary>
/// Summary description for Caim History
/// </summary>

public partial class CGHS_PPNHistoryMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
   
    double CacheExp = 10;
    ClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    MISDownloadTrailBO objMISDownloadTrailBO = null;
    MISBAL objMISBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {


        HelperBAL objHelperBAL = new HelperBAL();
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            Lblmsg.Text = "";

            ObjectDataSource1.SelectMethod = "Select";
            GVHistoryMIS.DataSourceID = "ObjectDataSource1";
            ObjectDataSource1.TypeName = "PPNHistoryMISData";


            if (!IsPostBack)
            {
                try
                {                   
                    Server.ScriptTimeout = 600;
                    //DefaultHistoryMISReport();
                    Expandmis.Visible = true;
                    LblPayer.Visible = false;
                    ddlTPA.Visible = false;
                    FillHospDdl();
                    DdlQueryPend.Items.AddRange(objHelperBAL.GetQueryPending());
                    DdlCategory.Items.AddRange(objHelperBAL.GetCategory());

                    //TR_DistBoard.Visible = true;
                    //TR_QueryPend.Visible = true;

                    getTPAZOne();
                    FillBoardAndDistrict();

                    //Commented by Nithya on 10-12-2013
                    /*ListItem[] status = objHelperBAL.GetTpastatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    status = objHelperBAL.GetHospitalStatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    statusDDL.Items.Insert(0, "All status");*/
                    //added by Nithya on 10-12-2013
                    fillStatus();

                    fillTAT();

                    string Cachkey = "HistoryMIS_" + Session.SessionID;
                    Cache.Remove(Cachkey);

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
            }
        }
    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        GenerateHistoryMISReport();
        if (txtFromDate.Value.Length < 10 && txtToDate.Value.Length < 10)
        {
            Lblmsg.Text = "This is the Default Yesterday's [" + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy") + "] and Today's Report !!";
        }
    }

    protected void GVHistoryMIS_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string Cachkey = "HistoryMIS_" + Session.SessionID;
        if (Cache[Cachkey] == null)
        {
            GenerateHistoryMISReport();
        }
        GVHistoryMIS.PageIndex = e.NewPageIndex;
    }

    protected void Expandmis_Click(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable soDt = null;
        DataTable oDt = null;
        try
        {

            soDt = new DataTable();
            oDt = new DataTable();

            InsertMIS_DownoloadTrail();
            string dateSearchCommand = ValidateDates();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string userrole = Convert.ToString(Session["userrole"]);

            string ddlhospcode = "";
            string tpaddl = "";
            string ddlstatus = "";
            string ddlrequesttype = "";
            string ddlzone = "";
            string tatddl = "";
            string querypendddl = "";
            string districtddl = "";
            string catecogyddl = "";



            if (HospitalDDL.SelectedIndex > 0)
            {
                ddlhospcode = HospitalDDL.SelectedValue.Trim();

            }
            if (statusDDL.SelectedIndex > 0)
            {
                ddlstatus = statusDDL.SelectedItem.Text.Trim();  //statusDDL.SelectedValue.Trim(); //changes done by Nithya on 10-12-2013
            }
            if (RequestTypeDDL.SelectedIndex > 0)
            {
                ddlrequesttype = RequestTypeDDL.SelectedItem.Text.ToString();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                ddlzone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (ddlTAT.SelectedIndex > 0)
            {
                tatddl = ddlTAT.SelectedValue.ToString();

            }
            if (DdlQueryPend.SelectedIndex > 0)
            {
                querypendddl = DdlQueryPend.SelectedValue.ToString();

            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                districtddl = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DdlCategory.SelectedIndex > 0)
            {
                catecogyddl = DdlCategory.SelectedItem.Text.Trim();
            }

            string timetype = DdlDateFilter.SelectedValue;
            string fromdate = txtFromDate.Value.ToString();
            string todate = txtToDate.Value.ToString();
            //soDt = objClaimsBAL.GenerateClaimHistoryExpanMISReport(entitycode, ddlhospcode, ddlstatus, ddlrequesttype, ddlzone, tatddl, querypendddl, districtddl, catecogyddl, timetype, fromdate, todate, dateSearchCommand);

            string subCategory = string.Empty;
            timetype = timetype == "BT" ? string.Empty : timetype;
            string HospCode = string.Empty;

            if (entitytype == "H")
            {
                HospCode = entitycode;
                entitycode = tpaddl;
            }

            soDt = objClaimsBAL.ExpandedHistoryMIS(ddlrequesttype, entitytype, entitycode, userrole, HospCode, ddlzone, ddlstatus, catecogyddl, timetype, fromdate, todate);


            oDt = soDt.Copy();

            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                oDt.Columns.Remove("fstsubtime");
                oDt.Columns.Remove("billamt");
                oDt.Columns["PREAUTHAMT"].ColumnName = "Preauth Amt.";
                oDt.Columns["AUTHORIZEDTIME1"].ColumnName = "Authorized Time";
                oDt.Columns["datetime"].ColumnName = "Submission Time";
                oDt.Columns["validatedTime"].ColumnName = "Validated Time";
                oDt.Columns["VID"].ColumnName = "Validated By";
                oDt.Columns["ApprovedTime"].ColumnName = "Approved Time";
                oDt.Columns["APVR_BY"].ColumnName = "Approved By";                
                oDt.Columns["ClaimsHeadTime"].ColumnName = "ClaimsHead Time";
                oDt.Columns["CLAIMHEAD_BY"].ColumnName = "ClaimsHead By";
                oDt.Columns.Remove("AUTHORIZEDTIME");
                oDt.Columns.Remove("datetime1");

            }
            else
            {
                //  oDt.Columns["fstsubtime"].ColumnName = "First Submission Time";
                oDt.Columns["billamt"].ColumnName = "Bill Amt";
                oDt.Columns["AUTHORIZEDTIME1"].ColumnName = "Authorized Time";
                oDt.Columns["datetime"].ColumnName = "Submission Time";
                oDt.Columns.Remove("AUTHORIZEDTIME");
                oDt.Columns.Remove("datetime1");
                oDt.Columns["validatedTime"].ColumnName = "Validated Time";
                oDt.Columns["VID"].ColumnName = "Validated By";
                oDt.Columns["APPROVEDBY"].ColumnName = "Approved By";
            }
            oDt.Columns["refno"].ColumnName = "Ref No.";
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["district"].ColumnName = "District";
            oDt.Columns["pr_sex"].ColumnName = "Gender";
            oDt.Columns["PR_AGE"].ColumnName = "Patient Age";
            oDt.Columns["adate"].ColumnName = "Admission Date";
            oDt.Columns["ExpectedDC"].ColumnName = "Expected Discharge Date";
            oDt.Columns["actualDC"].ColumnName = "Discharged Date";
            oDt.Columns["surgeorydate"].ColumnName = "Surgery Date";
            oDt.Columns["expirydate"].ColumnName = "Expiry(Death) Date";
            //  oDt.Columns["FOLLOWUPDATE"].ColumnName = "Follow-Up Date";
            oDt.Columns["pr_polno"].ColumnName = "Card No.";

            oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
            oDt.Columns["POLTYPE"].ColumnName = "Welfare Board";
            oDt.Columns["hospadd"].ColumnName = "Hospital Address";
            oDt.Columns["pr_add"].ColumnName = "Patient Address";
            oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
            oDt.Columns["historyid"].ColumnName = "History Id";
            //oDt.Columns["PCATEGORY"].ColumnName = "Package Category";
            oDt.Columns["APPAMOUNT"].ColumnName = "App Amt.";
            oDt.Columns["PACKAGERATE"].ColumnName = "PACKAGERATE1";
            oDt.Columns["PACKAGERATE2"].ColumnName = "PACKAGERATE2";
            oDt.Columns["PACKAGERATE3"].ColumnName = "PACKAGERATE3";
            oDt.Columns["PACKAGERATE4"].ColumnName = "PACKAGERATE4";
            oDt.Columns["PACKAGERATE5"].ColumnName = "PACKAGERATE5";
            oDt.Columns["HOSPRESPONSE"].ColumnName = "Hospital Response";
            oDt.Columns["TPARESPONSE"].ColumnName = "Payer Response";
            oDt.Columns.Remove("HOSPCODE");
            oDt.Columns.Remove("DOCSPECIALITY");
            oDt.Columns.Remove("PSPECIALITY");

            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);

            oDt.Dispose();
            soDt.Dispose();
            Response.End();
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
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (soDt != null)
            {
                soDt.Dispose();
            }
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        try
        {
            soDt = new DataTable();
            oDt = new DataTable();
            string Cachkey = "HistoryMIS_" + Session.SessionID;
            if (Cache[Cachkey] == null)
            {
                GenerateHistoryMISReport();
            }

            soDt = (DataTable)Cache[Cachkey];
            oDt = soDt.Copy();
            oDt.Columns["refno"].ColumnName = "Ref No.";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            //oDt.Columns["TPAZONE"].ColumnName = "Payer Zone";
            oDt.Columns["hospname"].ColumnName = "Hospital";
            oDt.Columns["DATETIME"].ColumnName = "Submission Time";
            oDt.Columns["AUTHORIZEDTIME1"].ColumnName = "Authorized Time";
            //oDt.Columns["TIMEDIFF"].ColumnName = "TAT";
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["appamount"].ColumnName = "App. Amt";
            oDt.Columns["poltype"].ColumnName = "Welfare Board";
            oDt.Columns["pr_sex"].ColumnName = "Gender";
            oDt.Columns["district"].ColumnName = "District";
            oDt.Columns["historyid"].ColumnName = "History Id";
            oDt.Columns["PKG_CATEGORY1"].ColumnName = "Package Category";
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                oDt.Columns["Preauthamt"].ColumnName = "Preauth Amt.";
                oDt.Columns.Remove("billamt");
                oDt.Columns.Remove("APPAMOUNT1");

            }
            else
            {
                oDt.Columns.Remove("Preauthamt");
                oDt.Columns["billamt"].ColumnName = "Bill Amt";
            }
            oDt.Columns.Remove("TPAZONE");
            oDt.Columns.Remove("TIMEDIFF1");
            oDt.Columns.Remove("docspeciality");
            oDt.Columns.Remove("PR_TPA");
            oDt.Columns.Remove("AUTHORIZEDTIME");
            oDt.Columns.Remove("TIMEDIFF");
            oDt.Columns.Remove("DATETIME1");
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
            oDt.Dispose();
            soDt.Dispose();
            Response.End();
           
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
            if (soDt != null)
            {
                soDt.Dispose();
            }
            if (oDt != null)
            {
                oDt.Dispose();
            }
        }

    }

    protected void RequestTypeDDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        //added by Nithya on 10-12-2013
        fillStatus();

        fillTAT();
    }

    #endregion

    #region PRIVATE METHODS

    private void FillHospDdl()
    {
        objHelperBAL = new HelperBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffHospDT = null;
        try
        {
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                string selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')";
                //getAffHospDT = Helper.GetDataTableGiveSql(selectQuery);
                getAffHospDT = objHelperBAL.GetDataTableGiveSql(selectQuery);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(45));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            HospitalDDL.DataSource = getAffHospDT;
            HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");
            getAffHospDT.Dispose();
        }
        finally
        {
            objHelperBAL = null;
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private void FillTpaDdl()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        objHelperBAL = new HelperBAL();
        DataTable getAffTPAdT = null;
        try
        {
            getAffTPAdT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {                         
                string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "') order by tpaname asc";
                //getAffTPAdT = Helper.GetDataTableGiveSql(selectQuery);
                getAffTPAdT = objHelperBAL.GetDataTableGiveSql(selectQuery);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(45));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddlTPA.DataSource = getAffTPAdT;
            ddlTPA.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddlTPA.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            ddlTPA.DataBind();
            ddlTPA.Items.Insert(0, "  All ");
            getAffTPAdT.Dispose();
        }
        finally
        {
            objHelperBAL = null;
            if (getAffTPAdT!=null)
            {
                getAffTPAdT.Dispose();
            }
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
            if (tempDt!=null)
            {
                tempDt.Dispose();
            }
        }
        
    }

    private void FillBoardAndDistrict()
    {
        objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
        string payercode = Session["entitycode"].ToString();
        string Cachekey = "EntityDistrict_" + payercode;
         DataTable BoardDt = new DataTable();
        try
        {
            if (Cache[Cachekey] == null)
            {
                //PowerUser.GetEntityDistrict(payercode);
                BoardDt= objEntityMemberDistrictBAL.GetEntityDistrict(payercode);
            }
            BoardDt = (DataTable)Cache[Cachekey];
            if (BoardDt != null)
            {
                DdlDistrict.DataSource = BoardDt;
                DdlDistrict.DataTextField = BoardDt.Columns[0].ToString();
                DdlDistrict.DataValueField = BoardDt.Columns[0].ToString();
                DdlDistrict.DataBind();
            }
            DdlDistrict.Items.Insert(0, "Select District");
            DdlDistrict.Items[0].Value = "0";
        }
        finally
        {
            if (BoardDt!=null)
            {
                BoardDt.Dispose();
            }
        }
       
    }
   
    private void DefaultHistoryMISReport()
    {
        DataTable dt = null;
        objClaimsBAL = new ClaimsBAL();
        string entitycode = Session["entitycode"].ToString();
        try
        {
           
            dt = new DataTable();
            string yesterday_date = DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
            Lblmsg.Text = "This is the  Yesterday's [" + yesterday_date + "] Report !!";
            dt = objClaimsBAL.getDefaultHistoryMISReport(entitycode);
            string Cachkey = "HistoryMIS_" + Session.SessionID;
            Cache.Insert(Cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show for " + yesterday_date + " !! ";
            }
        }
        finally
        {
           
            objClaimsBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
        }
    }

    private void GenerateHistoryMISReport()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable globalDataTable = null;

        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
        {
            GVHistoryMIS.Columns[13].Visible = true;
            GVHistoryMIS.Columns[15].Visible = false;
        }
        else
        {
            GVHistoryMIS.Columns[13].Visible = false;
            GVHistoryMIS.Columns[15].Visible = true;
        }
        try
        {
            globalDataTable = new DataTable();
            string ddlhospcode = "";
            string tpaddl = "";
            string ddlstatus = "";
            string ddlrequesttype = "";
            string ddlzone = "";
            string tatddl = "";
            string querypendddl = "";
            string districtddl = "";
            string catecogyddl = "";
            string Cachkey = "";
            string dateSearchCommand = ValidateDates();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string msssg = ddlTAT.SelectedValue.Trim();
            string userrole = Convert.ToString(Session["userrole"]);

            #region TPA SearchMIS

            Cachkey = "HistoryMIS_" + Session.SessionID;
            if (HospitalDDL.SelectedIndex > 0)
            {
                ddlhospcode = HospitalDDL.SelectedValue.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                ddlstatus = statusDDL.SelectedItem.Text.Trim(); //statusDDL.SelectedValue.Trim(); //changes done by Nithya on 10-12-2013
            }
            if (RequestTypeDDL.SelectedIndex > 0)
            {
                ddlrequesttype = RequestTypeDDL.SelectedItem.Text.ToString();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                ddlzone = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (ddlTAT.SelectedIndex > 0)
            {
                tatddl = ddlTAT.SelectedValue.ToString();
            }
            if (DdlQueryPend.SelectedIndex > 0)
            {
                querypendddl = DdlQueryPend.SelectedValue.ToString();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                districtddl = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DdlCategory.SelectedIndex > 0)
            {
                catecogyddl = DdlCategory.SelectedItem.Text.Trim();
            }

            # endregion

            if (ddlTPA.SelectedIndex > 0)
            {
                tpaddl = ddlTPA.SelectedValue.Trim();
            }
            string timetype = DdlDateFilter.SelectedValue;
            string fromdate = txtFromDate.Value.ToString();
            string todate = txtToDate.Value.ToString();

            timetype = timetype == "BT" ? string.Empty : timetype;
            string HospCode = string.Empty;

            if (entitytype == "H")
            {
                HospCode = entitycode;
                entitycode = tpaddl;
            }
           
            globalDataTable = objClaimsBAL.GenerateHistoryMIS(ddlrequesttype, entitytype, entitycode, userrole, HospCode, ddlzone, ddlstatus, catecogyddl,  timetype, fromdate, todate);


            //globalDataTable = objClaimsBAL.GenerateClaimHistoryMISReport(entitycode,tpaddl,ddlhospcode, ddlstatus, ddlrequesttype, ddlzone, tatddl, querypendddl, districtddl, catecogyddl, timetype, fromdate, todate, dateSearchCommand);
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show !!";
            }

        }
        finally
        {
            objClaimsBAL = null;
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }

        }
    }

    private string ValidateDates()
    {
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
                    //dateQuery = @" and f.claimsubtime between to_date(?,'dd/mm/yyyy') and to_date(?,'dd/mm/yyyy')+1 ";
                    dateQuery = @" and f.claimsubtime between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ";
                }
                else if (timetype == "AT")
                {
                    dateQuery = @" and f.claimprotime between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ";
                }
                else
                {
                    dateQuery = @" AND ((f.claimsubtime between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1) OR ( f.claimprotime between convert(datetime,@fromparam,103) and to_date(datetime,@tillparam,103)+1 ) )  ";
                }

            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = @" and convert(datetime,cast(datetime1 as datetime),103) between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ";
                }
                else if (timetype == "AT")
                {
                    dateQuery = @" and convert(datetime,cast(authorizedtime as datetime),103) between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ";
                }
                else
                {
                    dateQuery = @" AND ((convert(datetime,cast(datetime1 as datetime),103) between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ) OR (convert(datetime,cast(authorizedtime as datetime),103) between convert(datetime,@fromparam,103) and convert(datetime,@tillparam,103)+1 ) )  ";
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
                    //dateQuery = @"  and f.claimsubtime between trunc(sysdate-1) and trunc(sysdate) ";
                    dateQuery = @"  and CONVERT(date,cast(f.claimsubtime as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) ";
                }
                else if (timetype == "AT")
                {
                    dateQuery = @"  and CONVERT(date,cast(f.claimprotime as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) ";

                }
                else
                {
                    dateQuery = @" AND ((CONVERT(date,cast(f.claimsubtime as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103)) OR ( CONVERT(date,cast(f.claimprotime as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) )  ";
                }


            }
            else
            {
                if (timetype == "ST")
                {
                    dateQuery = @"  and convert(date,cast(datetime1 as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) ";
                }
                else if (timetype == "AT")
                {
                    dateQuery = @"  and convert(date,cast(authorizedtime as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) ";
                }
                else
                {
                    dateQuery = @" AND ((convert(date,cast(datetime1 as datetime),103) between CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103)) OR (convert(date,cast(authorizedtime as datetime),103) between (CONVERT(date,(GETDATE()-1) ,103) and CONVERT(date,(GETDATE()) ,103) )  ";
                }
            }
         
                Lblmsg.Text = "This is the Default Yesterday's [" + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy") + "] Report !!";
         
            return dateQuery;
        }
    }

    //public string DataTable2ExcelString(System.Data.DataTable oDt)
    //{
    //    StringBuilder sbTop = new StringBuilder();
    //    sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
    //    sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
    //    sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
    //    sbTop.Append("<![endif]--></head><body><table>");
    //    string bottom = "</table></body></html>";
    //    StringBuilder sb = new StringBuilder();
    //    //Header
    //    sb.Append("<tr>");
    //    for (int i = 0; i < oDt.Columns.Count; i++)
    //    {
    //        sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
    //    }
    //    sb.Append("</tr>");
    //    //Items
    //    for (int x = 0; x < oDt.Rows.Count; x++)
    //    {
    //        if (x % 2 == 0)
    //        {
    //            sb.Append("<tr style='background-color:#e0e4ee'>");
    //        }
    //        else
    //        {
    //            sb.Append("<tr>");
    //        }
    //        for (int i = 0; i < oDt.Columns.Count; i++)
    //        {
    //            sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
    //        }
    //        sb.Append("</tr>");
    //    }
    //    string SSxml = sbTop.ToString() + sb.ToString() + bottom;
    //    return SSxml;
    //}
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
        double number;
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
                if (double.TryParse(oDt.Rows[x][i].ToString(), out number))
                {
                    if (Convert.ToString(oDt.Rows[x][i]).Length > 10) //Why we are checking for length > 15//Beacuse after 15 digit xls Will Concate multiple '0'
                    {
                        sb.Append("<td>" + "`" + oDt.Rows[x][i] + "</td>");//adding apostrophe to convert as string 
                    }
                    else
                    {
                        sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                    }
                }
                else
                {
                    sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                }
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }
    private void InsertMIS_DownoloadTrail()
    {
        objMISDownloadTrailBO = new MISDownloadTrailBO();
        objMISBAL = new MISBAL();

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
        string userid = Convert.ToString(Session["userid"]);
        string username = Convert.ToString(Session["username"]);
        string userrole = Convert.ToString(Session["userrole"]);
        string entityname = Convert.ToString(Session["entityname"]);
        string fromdate = txtFromDate.Value.Trim();
        string todate = txtToDate.Value.Trim();
        string reqtype = RequestTypeDDL.SelectedItem.Text;
        string status = statusDDL.SelectedItem.Text;
        if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
        {
            fromdate = txtFromDate.Value.Trim();
            todate = txtToDate.Value.Trim();
        }
        else
        {
            todate = DateTime.Now.ToString("dd/MM/yyyy");
            fromdate = DateTime.Now.AddDays(-60).ToString("dd/MM/yyyy");
        }
        try
        {
            objMISDownloadTrailBO.ENTITYCODE = entitycode;
            objMISDownloadTrailBO.USERID = userid;
            objMISDownloadTrailBO.USERNAME = username;
            objMISDownloadTrailBO.USERROLE = userrole;
            objMISDownloadTrailBO.ENTITYNAME = entityname;
            objMISDownloadTrailBO.TIMEFROM = fromdate;
            objMISDownloadTrailBO.TIMETO = todate;
            objMISDownloadTrailBO.ReqType = reqtype;
            objMISDownloadTrailBO.PAYER = payer;
            objMISDownloadTrailBO.PROVIDER = provider;
            objMISDownloadTrailBO.STATUS = status;
            

            objMISBAL.InsertMISDownloadTrail(objMISDownloadTrailBO);
        }
        finally
        {
            objMISDownloadTrailBO = null;
            objMISBAL = null;
        }
    }

    public void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            zonedt = new DataTable();

            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                //Helper.GetAffZone();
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
                    //Application["TPAZONE"] = Helper.GetTPAZone();
                    Application["TPAZONE"] = (DataTable)Cache["AffZone"];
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
            objZoneBAL = null;
            if (zonedt!=null)
            {
                zonedt.Dispose();
            }
        }
       
    }

    public void getHospZone()
    {
        DataTable zonedt = null;    
        try
        {
            zonedt = new DataTable();
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select Zone");
        }
        finally
        {
            if (zonedt!=null)
            {
                zonedt.Dispose();
            }
        }
       
    }

    //added by Nithya on 10-12-2013
    private void fillStatus()
    {
        try
        {
            objHelperBAL = new HelperBAL();
            statusDDL.Items.Clear();

            if (RequestTypeDDL.SelectedItem.Text == "Claims")
            {
                statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
            }
            else
            {
                statusDDL.Items.AddRange(objHelperBAL.GetAllPreAuthStatus());
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void fillTAT()
    {
        objHelperBAL = new HelperBAL();
        ddlTAT.Items.Clear();
        if (RequestTypeDDL.SelectedItem.Text == "Claims")
        {
             //ddlTAT.Items.AddRange(Payer.GetTATClaims());
            ddlTAT.Items.AddRange(objHelperBAL.GetTATClaims());
        }
        else
        {
            //ddlTAT.Items.AddRange(Payer.GetTATPreauth());
            ddlTAT.Items.AddRange(objHelperBAL.GetTATPreauth());
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
    }

    #endregion

}
