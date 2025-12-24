using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Globalization;
using System.Web.UI;

public partial class CGHS_PatientDetails : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuth = new PreAuthBAL();
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL(); 
    string specialCharError = "";
    int CacheExp = 5;
    int NoofDays = 30;
    #endregion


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
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "PatientDetailsMISAll";
            dgrdsearch.DataSourceID = "ObjectDataSource1";
            string Cachekey = "PatientDetailsMISAll_" + Session.SessionID;

            if (!IsPostBack)
            {
                txtIPAdmitted.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtIPDischarged.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtOPAdmitted.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtOPDischarged.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                GetAffiliatedProvider();
                FillGridView();
            }

            int pageIndex = 0;
            if (Session["PatientDetailsMISAll_PageIndex"] != null)
            {
                pageIndex = Convert.ToInt32(Session["PatientDetailsMISAll_PageIndex"]);
            }
            else
            {
                pageIndex = 0;
            }
            dgrdsearch.PageIndex = pageIndex;
        }
    }


    protected void btnSubmitClick(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Text = "";
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);

            string ENTRY_DATE = Convert.ToString(txtDate.Value.Trim());
            string HOSPCODE = Convert.ToString(Session["entitycode"]);
            string IPADMITTED = Convert.ToString(txtIPAdmitted.Text.Trim());
            string IPDISCHARGED = Convert.ToString(txtIPDischarged.Text.Trim());
            string OPADMITTED = Convert.ToString(txtOPAdmitted.Text.Trim());
            string OPDISCHARGED = Convert.ToString(txtOPDischarged.Text.Trim());
            string TPACODE =  DdlProvider.SelectedValue.Trim();
            string SUBMIT_BY = Convert.ToString(Session["userid"]);
               


            if (FinalValidation())
            {
                objPreAuth.UpdateInsertINOUT_PATIENTDETAILS(ENTRY_DATE, HOSPCODE, IPADMITTED, IPDISCHARGED, OPADMITTED, OPDISCHARGED, TPACODE, SUBMIT_BY);
                lblMessage.Text = "Sucessfully Inserted";
                FillGridView();
                Reset();
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text =  Err_Text;
            appErr.Err_Log_Write("btnSubmitClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmitClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        //lblMessage.Text = "submit";
    }

    private void FillGridView()
    {
        DataTable globalDataTable = new DataTable();
        globalDataTable = null;
        try
        {
            this.dgrdsearch.DataSource = null;
            string Cachekey = "PatientDetailsMISAll_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                 
                string entitycode = Convert.ToString(Session["entitycode"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                

                globalDataTable = objPreAuth.GePatientInOutInbox(entitycode, entitytype, NoofDays);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                ViewState["PatientDetails_MIS"] = globalDataTable;
                Reset();
            }
            if (globalDataTable.Rows.Count < 1)
            {
                lblMessage.Text = " There is no Item to Show !!";
            }
            else
            {
                lblMessagedays.Text = "The Data displayed for last 30 days of Submitted date.";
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
    protected bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        if (txtDate.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter the Entry Date.";
            return false;
        }       
        if (txtDate.Value.Trim().Length != 10)
        {
            lblMessage.Text = "Please Enter the Correct Entry Date.";
            return false;
        }
        if (txtDate.Value.Length == 10 && !objHelperBAL.checkDate(txtDate.Value.Trim()))
        {
            lblMessage.Text = "Entry Date format is wrong.";
            return false;
        }

        DateTime entryDate;
        string dformat = "dd/MM/yyyy";
        string ddDate = txtDate.Value.Trim();
        if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out entryDate))
        {
        }

        DateTime curDate;
        string cDate = DateTime.Now.ToString(dformat);
        if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
        {
        }

        DateTime yesDate;
        //var yesterday = today.AddDays(-1);
        string yDate = DateTime.Now.AddDays(-1).ToString(dformat);
        if (DateTime.TryParseExact(yDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out yesDate))
        {
        }

        if (entryDate == curDate || yesDate == entryDate)
        {
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Entry date should be today or yesterday date.');", true);
            return false;
        }


        if (txtIPAdmitted.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter the No of IP Patients Admitted.";
            return false;
        }
        if (!objHelperBAL.checkNumeric(txtIPAdmitted.Text.Trim()))
        {
            lblMessage.Text = "Please Enter the No of IP Patients Admitted in Numbers.";
            return false;
        }
        if (txtIPDischarged.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter the No of IP Patients Discharged.";
            return false;
        }
        if (!objHelperBAL.checkNumeric(txtIPDischarged.Text.Trim()))
        {
            lblMessage.Text = "Please Enter the No of IP Patients Discharged in Numbers.";
            return false;
        }
        if (txtOPAdmitted.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter the No of OP Patients Admitted.";
            return false;
        }
        if (!objHelperBAL.checkNumeric(txtOPAdmitted.Text.Trim()))
        {
            lblMessage.Text = "Please Enter the No of OP Patients Admitted in Numbers.";
            return false;
        }
        if (txtOPDischarged.Text.Trim().Length == 0)
        {
            lblMessage.Text = "Please Enter the No of OP Patients Discharged.";
            return false;
        }
        if (!objHelperBAL.checkNumeric(txtOPDischarged.Text.Trim()))
        {
            lblMessage.Text = "Please Enter the No of OP Patients Discharged in Numbers.";
            return false;
        }
        return true;
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        //lblMessage.Text = "reset";
        Reset();
    }
    private void Reset()
    {
        txtDate.Value = string.Empty;
        txtIPAdmitted.Text = string.Empty;
        txtIPDischarged.Text = string.Empty;
        txtOPAdmitted.Text = string.Empty;
        txtOPDischarged.Text = string.Empty;
    }
        private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSubmitClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "PatientDetailsMISAll_PageIndex" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["PatientDetailsMISAll_PageIndex"] = dgrdsearch.PageIndex;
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
}