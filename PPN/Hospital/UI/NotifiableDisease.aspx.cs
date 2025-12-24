using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;

public partial class PPN_Hospital_UI_NotifiableDisease : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    PreAuthBAL objPreauthBAL = null;

    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string DP_tpaCode = string.Empty;
    string DP_hospCode = string.Empty;
    string DP_reportDate = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();       
        DataTable gdt = new DataTable();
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
                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);

                if (!IsPostBack)
                {

                    if (entitytype == "H")
                    {
                        lblHospital.Text = "Hospital";
                        lblProvider.Text = "Payer";
                    }
                    else
                    {
                        lblHospital.Text = "Payer";
                        lblProvider.Text = "Hospital";
                    }

                    getAffHospitals();

                    if (DdlProvider.Items.Count < 3)
                    {
                        DdlProvider.ClearSelection();
                        DdlProvider.Enabled = false;
                        DdlProvider.SelectedIndex = 1;
                    }

                    TxtHospital.Text = Session["entityName"].ToString();


                    if (Request.QueryString["entitycode"] != null && Request.QueryString["hospcode"] != null && Request.QueryString["reportdate"] != null)
                    {
                        string tpaCode = Request.QueryString["entitycode"].ToString();
                        string hospCode = Request.QueryString["hospcode"].ToString();
                        string reportDate = Request.QueryString["reportdate"].ToString();

                        DP_tpaCode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"].ToString());
                        DP_hospCode = QueryStringModule.DecryptParam("hospcode", Request.QueryString["hospcode"].ToString());
                        DP_reportDate = QueryStringModule.DecryptParam("reportdate", Request.QueryString["reportdate"].ToString());


                        DdlProvider.Enabled = false;
                        txtDate.Enabled = false;

                        if (DP_tpaCode.Length > 3)
                        {
                            DdlProvider.ClearSelection();
                            DdlProvider.Items.FindByValue(DP_tpaCode.ToString()).Selected = true;                           
                        }

                        if (DP_tpaCode.Length > 3 && DP_hospCode.Length > 3 && DP_reportDate.Length == 10)
                        {
                            txtDate.Text = DP_reportDate.ToString();
                            fillNotifiableDisease(DP_tpaCode, DP_hospCode, DP_reportDate);
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Parameters";
                        }
                    }
                    
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
           

    public static bool IsNumeric(string checkvalue)
    {
        //foreach (char c in checkvalue)
        //{
        //    if (!char.IsDigit(c) && c != '.')
        //    {
        //        return false;
        //    }
        //}

        //return true;

        return System.Text.RegularExpressions.Regex.IsMatch(checkvalue, @"^[0-9]+$");
    }


    private bool FinalValidation()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "preauthorizer")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (DdlProvider.SelectedIndex == 0)
        {
            lblMessage.Text = "Please select " + lblProvider.Text + " !";
            return false;
        }

        if (txtDate.Text.Length < 10)
        {
            lblMessage.Text = "Please Select Date !";
            return false;
        }
        if (txtDate.Text.Length == 10)
        {
            DateTime entryDate;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDate.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out entryDate))
            {
            }

            DateTime curDate;
            string cDate = DateTime.Now.ToString(dformat);
            if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
            {
            }

            if (entryDate >= curDate)
            {
               lblMessage.Text = "Date should be less than current date !";
                return false;
            }
        }

        if (!(optAvailable.SelectedValue.ToLower() == "yes" || optAvailable.SelectedValue.ToLower() == "no"))
        {
            lblMessage.Text = "Please select available (Yes/No) !";
            return false;
        }

        if (optAvailable.SelectedItem.Value.ToLower() == "yes")
        {
            bool isAvailFlag = false;
            foreach (GridViewRow row in GVDisease.Rows)
            {
                CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                if (chkAvail.Checked == true)
                {
                    isAvailFlag = true;
                    break;
                }
            }
            if (isAvailFlag == false)
            {
                lblMessage.Text = "Please Select Minimum One Disease.";
                return false;
            }
        }

        return true;

    }

     protected void saveData()
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);

            if (FinalValidation())
            {

                string tpaCode = string.Empty;
                string hospCode = string.Empty;                 

                 if (entitytype == "H")
                 {
                     tpaCode = DdlProvider.SelectedItem.Value.ToString();
                     hospCode = Session["entitycode"].ToString();  
                 }
                 else
                 {
                     tpaCode = Session["entitycode"].ToString();
                     hospCode = DdlProvider.SelectedItem.Value.ToString();
                 }

                string reportDate= txtDate.Text.Trim();
                string reportBy = Session["userid"].ToString();


                //-----------------------------Notifiable Disease--------------------
                DataTable dtDisease = new DataTable();
                dtDisease.Columns.Add("NOTIFIABLE_DISEASE_TYPE");
                dtDisease.Columns.Add("NOTIFIABLE_DISEASE_TYPE_ID");
                dtDisease.Columns.Add("AVAILABLE");

                foreach (GridViewRow row in GVDisease.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    HiddenField hidAvail = ((HiddenField)row.FindControl("hidAvail"));
                    if (hidAvail.Value.ToString().ToLower().Equals("true") || chkAvail.Checked == true)
                    {
                        DataRow dr = dtDisease.NewRow();
                        dr["NOTIFIABLE_DISEASE_TYPE"] = "HND";
                        dr["NOTIFIABLE_DISEASE_TYPE_ID"] = GVDisease.DataKeys[row.RowIndex].Value.ToString();

                        if (chkAvail.Checked == true && optAvailable.SelectedValue.ToLower() == "yes")
                            dr["AVAILABLE"] = "1";
                        else
                            dr["AVAILABLE"] = "0";

                        dtDisease.Rows.Add(dr);
                    }
                }

                string available = optAvailable.SelectedValue.ToLower() == "yes" ? "1" : "0";

                objPreauthBAL = new PreAuthBAL();
                objPreauthBAL.SaveNotifiable_Disease_Report(tpaCode, hospCode, reportDate, available, reportBy, dtDisease);

                if (optAvailable.SelectedValue.ToLower() == "yes")
                {
                    string path = QueryStringModule.Encrypt("NotifiableDiseasePatient.aspx?entitycode=" + tpaCode + "&hospcode=" + hospCode + "&reportdate=" + reportDate);
                    Response.Redirect(path);
                }
                else
                {
                    if (entitytype == "H")
                    {
                        Response.Redirect("HospitalPreauthInbox.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                    }
                }
                
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            saveData();       
           
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void CalculateSchemeCount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = string.Empty;
            string hospCode = string.Empty;

            if (entitytype == "H")
            {
                tpaCode = DdlProvider.SelectedItem.Value.ToString();
                hospCode = Session["entitycode"].ToString();
            }
            else
            {
                tpaCode = Session["entitycode"].ToString();
                hospCode = DdlProvider.SelectedItem.Value.ToString();
            }

            if (DdlProvider.SelectedIndex == 0)
            {
                lblMessage.Text = "Please Select Payer !";
                return;
            }
            if (txtDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date !";
                return;
            }
            if (txtDate.Text.Length != 10)
            {
                lblMessage.Text = "Invalid Date format !";
                return;
            }
            if (txtDate.Text.Length == 10)
            {
                    string format = "dd/MM/yyyy";
                    DateTime aDate;
                    string addate = txtDate.Text.Trim();
                    if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                    {
                    }
                    else
                    {
                        lblMessage.Text = "Date format is wrong";
                        return;
                    }
            }

            fillNotifiableDisease(tpaCode, hospCode, txtDate.Text.Trim());
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void fillNotifiableDisease(string tpaCode, string hospCode,  string reportDate)
    {
        objPreauthBAL = new PreAuthBAL();
        DataTable dt = objPreauthBAL.GetNotifiableDisease("all", tpaCode, hospCode, reportDate);
        GVDisease.DataSource = dt;
        GVDisease.DataBind();

        optAvailable.ClearSelection();
        if (dt.Rows.Count == 0)
        {
            lblMessage.Text = "There is no items to show";
        }
        else
        {
            lblMessage.Text = string.Empty;

            DataView dv = new DataView(dt);
            dv.RowFilter = "AVAILABLE=true";
            if (dv.ToTable().Rows.Count > 0)
            {
                optAvailable.SelectedIndex = 0;
            }
        }
        
    }

    protected void chkProc_Click(object sender, EventArgs e)
    {
        try
        {
            //CheckBox chkProc = (CheckBox)sender;

            bool isAvailFlag = false;
            foreach (GridViewRow row in GVDisease.Rows)
            {
                CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                if (chkAvail.Checked == true)
                {
                    isAvailFlag = true;
                    optAvailable.SelectedIndex = 0;
                    break;
                }
            }
            if (isAvailFlag == false)
            {
                optAvailable.SelectedIndex = 1;
            }
           
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

        }
        catch (Exception ex)
        {

        }
    }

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
            DdlProvider.Items.Insert(0, "  Select ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    protected void GVDisease_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");
                    HiddenField patientCnt = ((HiddenField)e.Row.FindControl("hidPatientCount"));
                    if (chkProc.ToolTip.ToString().ToLower().Equals("true"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;

                    if (Convert.ToInt32(patientCnt.Value) > 0)
                    {
                        chkProc.Enabled = false;
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}