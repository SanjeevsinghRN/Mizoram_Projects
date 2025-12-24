using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
public partial class CGHS_PPN_MM_MIS : System.Web.UI.Page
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
                ObjectDataSource1.TypeName = "FM_MIS";
                MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);

                if (!IsPostBack)
                {
                    getAffHospitals();
                    getTPAZOne();
                    objHelperBAL = new HelperBAL();
                    DdlStatus.Items.AddRange(objHelperBAL.GetAllClaimsStatus());

                    DataTable dt1 = objHelperBAL.getMasterTypeDate(entitycode, entitytype, "MMR");
                    if (dt1.Rows.Count > 0)
                    {
                        ddlM_and_M_Reason.DataSource = dt1;
                        ddlM_and_M_Reason.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                        ddlM_and_M_Reason.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                        ddlM_and_M_Reason.DataBind();
                    }
                    ddlM_and_M_Reason.Items.Insert(0, new ListItem("All", "All"));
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

            if (oDt.Columns.Contains("AGING"))
                oDt.Columns.Remove("AGING");

            if (oDt.Columns.Contains("TOTAGING"))
                oDt.Columns.Remove("TOTAGING");

            if (oDt.Columns.Contains("dateorder"))
                oDt.Columns.Remove("dateorder");

            if (oDt.Columns.Contains("ClaimProcesTime"))
                oDt.Columns.Remove("ClaimProcesTime");

            if (oDt.Columns.Contains("HID"))
                oDt.Columns.Remove("HID");

           // if (oDt.Columns.Contains("PKG_CATEGORY"))
            //    oDt.Columns.Remove("PKG_CATEGORY");

            if (oDt.Columns.Contains("VSTATUS"))
                oDt.Columns.Remove("VSTATUS");

            if (oDt.Columns.Contains("HIST_TABLE_SIZE"))
                oDt.Columns.Remove("HIST_TABLE_SIZE");

            if (oDt.Columns.Contains("INT_MSG_LASTPOSTEDBY"))
                oDt.Columns.Remove("INT_MSG_LASTPOSTEDBY");

            if (oDt.Columns.Contains("INT_MSG_STATUS"))
                oDt.Columns.Remove("INT_MSG_STATUS");

            if (oDt.Columns.Contains("urnCount"))
                oDt.Columns.Remove("urnCount");

            if (oDt.Columns.Contains("ADATE"))
                oDt.Columns.Remove("ADATE");

            if (oDt.Columns.Contains("SURGERYDATE"))
                oDt.Columns.Remove("SURGERYDATE");

            if (oDt.Columns.Contains("DISCHARGEDATE"))
                oDt.Columns.Remove("DISCHARGEDATE");

            if (oDt.Columns.Contains("MOVETO_MM_SUBMITTED_DATE"))
                oDt.Columns.Remove("MOVETO_MM_SUBMITTED_DATE");

            if (oDt.Columns.Contains("MM_SUBMITTED_DATE"))
                oDt.Columns.Remove("MM_SUBMITTED_DATE");

            if (oDt.Columns.Contains("CASESHEETDATE"))
                oDt.Columns.Remove("CASESHEETDATE");
        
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
            
            string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Text.Trim() : string.Empty;
            string status = DdlStatus.SelectedIndex > 0 ? DdlStatus.SelectedItem.Text.Trim() : string.Empty;

            string moveto_mm = ddlMoveTo_mm.SelectedIndex > 0 ? ddlMoveTo_mm.SelectedItem.Value.ToString().Trim() : string.Empty;
            string screeningStatus = ddlScreeningStatus.SelectedIndex > 0 ? ddlScreeningStatus.SelectedItem.Value.ToString().Trim() : string.Empty;
            string mm_status = ddlM_and_M_Status.SelectedIndex > 0 ? ddlM_and_M_Status.SelectedItem.Value.ToString().Trim() : string.Empty;
            string mm_reason = ddlM_and_M_Reason.SelectedIndex > 0 ? ddlM_and_M_Reason.SelectedItem.Value.ToString().Trim() : string.Empty;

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

            globalDataTable = objClaim.GenerateMis_M_and_M(TpaCode, FromDate, ToDate, HospCode, tpaZone,  moveto_mm, screeningStatus, mm_status, mm_reason);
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
