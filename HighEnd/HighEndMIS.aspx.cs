using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
public partial class HighEnd_HighEndMIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    HighEndBAL objHighEnd = new HighEndBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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

            Lblmsg.Text = "This is the report between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {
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

            string cachkey = "FM_HighEndMIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }

            ViewState["Exceldt"] = gdt;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "FM_HighEndMIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);

                if (!IsPostBack)
                {
                    getAffHospitals();
                }
            }           
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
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
            cachkey = "FM_HighEndMIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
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
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            soDt = (DataTable)ViewState["Exceldt"];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("HISTORYID"))
                oDt.Columns.Remove("HISTORYID");

            if (oDt.Columns.Contains("TPA_CODE"))
                oDt.Columns.Remove("TPA_CODE");

            if (oDt.Columns.Contains("HOSP_CODE"))
                oDt.Columns.Remove("HOSP_CODE");

            if (oDt.Columns.Contains("AGE_TIME"))
                oDt.Columns.Remove("AGE_TIME");

            if (oDt.Columns.Contains("UPLOAD_FILE1"))
                oDt.Columns.Remove("UPLOAD_FILE1");

            if (oDt.Columns.Contains("UPLOAD_FILE2"))
                oDt.Columns.Remove("UPLOAD_FILE2");

            if (oDt.Columns.Contains("UPLOAD_FILE3"))
                oDt.Columns.Remove("UPLOAD_FILE3");

            if (oDt.Columns.Contains("UPLOAD_FILE4"))
                oDt.Columns.Remove("UPLOAD_FILE4");

            if (oDt.Columns.Contains("UPLOAD_FILE5"))
                oDt.Columns.Remove("UPLOAD_FILE5");

            if (oDt.Columns.Contains("BMT_SETTING"))
                oDt.Columns.Remove("BMT_SETTING");

            if (oDt.Columns.Contains("BMT_TYPE"))
                oDt.Columns.Remove("BMT_TYPE");

            if (oDt.Columns.Contains("BMT_SUBTYPE"))
                oDt.Columns.Remove("BMT_SUBTYPE");

            if (oDt.Columns.Contains("STAGE_SETTING"))
                oDt.Columns.Remove("STAGE_SETTING");

            if (oDt.Columns.Contains("STAGE_LEVEL"))
                oDt.Columns.Remove("STAGE_LEVEL");

            if (oDt.Columns.Contains("STAGE"))
                oDt.Columns.Remove("STAGE");

            if (oDt.Columns.Contains("COMMITTEE_MEETING_DATE"))
                oDt.Columns.Remove("COMMITTEE_MEETING_DATE");

            if (oDt.Columns.Contains("CREATED_DATE"))
                oDt.Columns.Remove("CREATED_DATE");

            if (oDt.Columns.Contains("SUBMITTED_DATE"))
                oDt.Columns.Remove("SUBMITTED_DATE");

            if (oDt.Columns.Contains("PROCESSED_DATE"))
                oDt.Columns.Remove("PROCESSED_DATE");

            if (oDt.Columns.Contains("DATE_OF_BIRTH"))
                oDt.Columns.Remove("DATE_OF_BIRTH");

            if (oDt.Columns.Contains("DONOR_DATE_OF_BIRTH"))
                oDt.Columns.Remove("DONOR_DATE_OF_BIRTH");

            if (oDt.Columns.Contains("VALIDATOR_DATE"))
                oDt.Columns.Remove("VALIDATOR_DATE");

            if (oDt.Columns.Contains("CONSULTANT1_DATE"))
                oDt.Columns.Remove("CONSULTANT1_DATE");

            if (oDt.Columns.Contains("CONSULTANT2_DATE"))
                oDt.Columns.Remove("CONSULTANT2_DATE");

            if (oDt.Columns.Contains("CONSULTANT3_DATE"))
                oDt.Columns.Remove("CONSULTANT3_DATE");

            if (oDt.Columns.Contains("UIIC_PM_DATE"))
                oDt.Columns.Remove("UIIC_PM_DATE");

            if (oDt.Columns.Contains("MO_DATE"))
                oDt.Columns.Remove("MO_DATE");

            if (oDt.Columns.Contains("CAO_DATE"))
                oDt.Columns.Remove("CAO_DATE");

            if (oDt.Columns.Contains("DD_DATE"))
                oDt.Columns.Remove("DD_DATE");

            if (oDt.Columns.Contains("AD_DATE"))
                oDt.Columns.Remove("AD_DATE");

            if (oDt.Columns.Contains("DRO_DATE"))
                oDt.Columns.Remove("DRO_DATE");

            if (oDt.Columns.Contains("FA_DATE"))
                oDt.Columns.Remove("FA_DATE");

            if (oDt.Columns.Contains("PD_DATE"))
                oDt.Columns.Remove("PD_DATE");

            if (oDt.Columns.Contains("FM_DATE"))
                oDt.Columns.Remove("FM_DATE");


            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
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


    protected DataTable searchResult(string reportType)
    {
        DataTable globalDataTable = null;
        try
        {
            string entitytype = Session["entitytype"].ToString();
            string userrole = Convert.ToString(Session["userrole"]);

            string FromDate = string.Empty;
            string ToDate = string.Empty;

            string TpaCode = string.Empty;
            string HospCode = string.Empty;
            
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }

            if (entitytype == "T")
            {
                HospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.Trim() : string.Empty;
                TpaCode = Session["entitycode"].ToString();
            }
            else if (entitytype == "H")
            {
                TpaCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.Trim() : string.Empty;
                HospCode = Session["entitycode"].ToString();
            }
            string dateSearchCommand = ValidateDates();
            globalDataTable = objHighEnd.GenerateHighEnd_Mis(userrole, TpaCode, HospCode, FromDate, ToDate);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        return globalDataTable;
    }

    #endregion

}
