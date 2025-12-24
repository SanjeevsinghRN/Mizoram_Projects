using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class CGHS_PatientDetailsMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuth = new PreAuthBAL();
    int CacheExp = 5;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL(); 
    string specialCharError = "";
    string decreqType = null;
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/loginppn_uictn.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        string userrole = Session["userrole"].ToString().Trim();
        if (userrole.Equals("PreAuthorizer"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/loginppn_uictn.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "PatientDetailsMIS";
            dgrdsearch.DataSourceID = "ObjectDataSource1";
            string Cachekey = "PatientDetailsMIS_" + Session.SessionID;
            if (!IsPostBack)
            {
                //GetAffiliatedProvider();

                string entitytype = Convert.ToString(Session["entitytype"]);
                if(entitytype.Equals("T"))
                {
                    lblHospital.Visible = true;
                    ddltpa.Visible = true;
                }
                //FillGridView();
                getAffHospitals();
            }
            int pageIndex = 0;
            if (Session["PatientDetailsMIS_PageIndex"] != null)
            {
                pageIndex = Convert.ToInt32(Session["PatientDetailsMIS_PageIndex"]);
            }
            else
            {
                pageIndex = 0;
            }
            dgrdsearch.PageIndex = pageIndex;
        }
    }
    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";


        if ((txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10))
        {
            FillGridView();
        }
        else
        {
            lblMessage.Text = "Please select the from date and to date";
            //message.Text = "AASASA";
        }
    }
    public void getAffHospitals()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        DataTable getAffHospDT = null;

        try
        {
            string keyEntityCodeCache = entitycode + "_AFF";

            if (Cache[keyEntityCodeCache] == null)
            {
                objNewEntityBAL.getAffEntities(entitycode, entitytype);
            }
            getAffHospDT = new DataTable();

            getAffHospDT = (DataTable)Cache[keyEntityCodeCache];
            if (getAffHospDT.Rows.Count > 0)
            {
                ddltpa.DataSource = getAffHospDT;
                ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                ddltpa.DataBind();
                ddltpa.Items.Insert(0, "  All ");
                getAffHospDT.Dispose();
                Cache.Insert(keyEntityCodeCache, getAffHospDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                lblMessage.Text = "There is no item to show...";
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }

        finally
        {
            objNewEntityBAL = null;
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }

    }
    private void FillGridView()
    {
        DataTable globalDataTable = new DataTable();
        globalDataTable = null;
        try
        {
            this.dgrdsearch.DataSource = null;
            string Cachekey = "PatientDetailsMIS_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {

                string FromDate = string.Empty;
                string ToDate = string.Empty;
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    ToDate = txtToDate.Value.Trim();
                }
                string entitycode = Convert.ToString(Session["entitycode"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                if(ddltpa.SelectedIndex > 0)
                {
                    entitycode = ddltpa.SelectedValue.Trim();
                    entitytype = "H";
                }
                
                globalDataTable = objPreAuth.GePatientInOutSum(entitycode, entitytype, FromDate, ToDate);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                ViewState["PatientDetails_MIS"] = globalDataTable;
            }
            if (globalDataTable.Rows.Count < 1)
            {
                lblMessage.Text = " There is no Item to Show !!";
            }

        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    protected void dgrdsearch_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "PatientDetailsMIS_PageIndex" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["PatientDetailsMIS_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Expandmis_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtMIS = new DataTable();
            dtMIS = (DataTable)ViewState["PatientDetails_MIS"];
            if (dtMIS != null)
            {
                if (dtMIS.Rows.Count > 0)
                {
                    DownloadMIS(dtMIS);
                }
                else
                {
                    lblMessage.Text = "No items to display.";
                }
            }
            else
            {
                lblMessage.Text = "No items to display.";
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    private void DownloadMIS(DataTable soDt)
    {
        DataTable oDt = new DataTable();
        HelperBAL objHelper = new HelperBAL();
        oDt = soDt.Copy();

        //oDt.Columns["ENTRY_DATE"].ColumnName = "Entry Date";
        ////oDt.Columns.Remove("HOSP_CODE");
        //oDt.Columns["HID"].ColumnName = "History Id";
        oDt.Columns["HOSPNAME"].ColumnName = "Hospital Name";
        oDt.Columns.Remove("HOSPCODE");
        oDt.Columns["IPADMITTED"].ColumnName = "No of IP Patients Admitted";
        oDt.Columns["IPDISCHARGED"].ColumnName = "No of IP Patients Discharged";
        oDt.Columns["OPADMITTED"].ColumnName = "No of OP Patients Admitted";
        oDt.Columns["OPDISCHARGED"].ColumnName = "No of OP Patients Discharged";
        

        string strBody = objHelper.DataTable2ExcelString(oDt);
        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
        Response.AppendHeader("Content-disposition", "attachment; filename=InOutPatientDetails.xls");
        Response.Write(strBody);


    }
    //private void GetAffiliatedProvider()
    //{
    //    DataTable AffInsDT = null;
    //    DataTable getAffTPAdT = null;
    //    NewEntityBAL objNewEntityBAL = new NewEntityBAL(); 
    //    try
    //    {

    //        string entitycode = Session["entitycode"].ToString();
    //        string keyEntityCodeCahe = entitycode + "_AFF";

    //        if (Cache[keyEntityCodeCahe] == null)
    //        {
    //            getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
    //            Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    //        }
    //        getAffTPAdT = new DataTable();
    //        getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
    //        DdlProvider.DataSource = getAffTPAdT;
    //        DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
    //        DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
    //        DdlProvider.DataBind();
    //        DdlProvider.Items.Insert(0, "Select TPA");
    //        DdlProvider.Items[0].Value = "0";
    //        DdlProvider.SelectedIndex = 0;

    //        if (DdlProvider.Items.Count < 3)
    //        {
    //            DdlProvider.ClearSelection();
    //            DdlProvider.Enabled = false;
    //            DdlProvider.SelectedIndex = 1;
    //        }
    //    }
    //    finally
    //    {
    //        if (getAffTPAdT != null) getAffTPAdT.Dispose();
    //        if (AffInsDT != null) AffInsDT.Dispose();
    //        objNewEntityBAL = null;
    //    }
    //}





    protected void dgrdsearch_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink Hlink = (HyperLink)e.Row.Cells[1].Controls[0];
            string combinedt = Hlink.NavigateUrl + "&FromDt=" + txtFromDate.Value.Trim() + "&ToDate=" + txtToDate.Value.Trim();
            Hlink.NavigateUrl = QueryStringModule.Encrypt(combinedt);
            
        }
    }
}