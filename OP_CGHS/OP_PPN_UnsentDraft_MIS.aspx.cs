using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
public partial class OP_CGHS_OP_PPN_UnsentDraft_MIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    OPPreAuthBAL objPreauth = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidator = new EnablePayerValidatorRoleBAL();
    PenaltyMasterBAL objPenaltyMaster = new PenaltyMasterBAL();
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region PRIVATE METHODS

    public void getAffHospitals()
    {
        DataTable getAffHospDT = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_OP_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                NewEntityBAL objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.GetDiagnosticCenterDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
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
            keyEntityCodeCahe = entitycode + "_DC_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            if (getAffTPAdT.Rows.Count > 0)
            {
                DdlProvider.DataSource = getAffTPAdT;
                DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
                DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
                // getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
                DdlProvider.DataBind();
            }
            else
            {
                DataTable dt = new DataTable();
                DdlProvider.DataSource = dt;
                DdlProvider.DataBind();
            }
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            //if (getAffTPAdT != null) getAffTPAdT.Dispose();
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

            string cachkey = "UnsentOPDraft_MIS" + Session.SessionID;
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
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "UnsentOPDraft_MIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);

                if (!IsPostBack)
                {

		    switch (entitytype)
                    {
                        case "H":
                            LblPayerProvider.Text = "TPA/Payer";
                            FillTpaDdl();
                            break;
                        case "T":
                            getAffHospitals();
                            LblPayerProvider.Text = "Diagnostic Center";
                            break;
                    }

                    //getAffHospitals();
                    //GenerateMIS();
                    string cachkey = "UnsentOPDraft_MIS" + Session.SessionID;
                    Cache.Remove(cachkey);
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
            cachkey = "UnsentOPDraft_MIS" + Session.SessionID;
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

            if (oDt.Columns.Contains("SUBMIT_DATE"))
                oDt.Columns.Remove("SUBMIT_DATE");

            if (oDt.Columns.Contains("SUBMIT_DATE1"))
                oDt.Columns["SUBMIT_DATE1"].ColumnName = "LO DRAFT DATE";
                    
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
        objPreauth = new OPPreAuthBAL();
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

            globalDataTable = objPreauth.GenerateMis_UnsentDraft(TpaCode, FromDate, ToDate, HospCode);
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
        finally
        {
            objPreauth = null;
        }
        return globalDataTable;
    }

    #endregion

}
