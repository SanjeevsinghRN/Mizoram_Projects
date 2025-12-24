using System;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 15;
    string optionstr = "";
    PackageBAL objPackageBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    string payercode = string.Empty;
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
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
                if (Request.QueryString["Providercode"] != null)
                {
                    payercode = QueryStringModule.DecryptParam("Providercode", Request.QueryString["Providercode"].ToString());
                }

                optionstr = Session.SessionID + "_option";
                if (!IsPostBack)
                {
                    Page.Form.DefaultButton = this.BtnSearch.UniqueID;                    
                    //string payercode = Request.QueryString["Providercode"].ToString();
                    string provider = Session["entitycode"].ToString();
                    string payerName = QueryStringModule.DecryptParam("tpaname", Request.QueryString["tpaname"].ToString()); //Request.QueryString["tpaname"].ToString();
                    LblPayerName.Text = payerName;
                    string grade = objPackageBAL.GetProviderPackageGrade(payercode, provider);
                    if (!String.IsNullOrEmpty(grade))
                    {
                        string cachekey = payercode + provider + grade + "_PR";
                        //string cachekey = payercode + provider + "_PR";
                        if (Cache[cachekey] == null)
                        {
                            //objPackageBAL.CreatePackageRateCache(payercode, provider);
                            //appErr.Err_Log_Write("Page_Load ->  " + payercode + "-" + provider + "-" + " FillProviderPackageRates.");
                            objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
                        }
                        DataTable prData = new DataTable();
                        prData = (DataTable)Cache[cachekey];
                        if (prData.Rows.Count > 0)
                        {
                            GridViewUploadPaymentFileListing.DataSource = prData;
                            GridViewUploadPaymentFileListing.DataBind();
                            GridViewUploadPaymentFileListing.Columns[2].Visible = false;
                        }
                        else
                        {
                            MessageLBL.Text = "Package Rate is Not Available.";
                        }
                        Cache.Insert(optionstr, "default", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                    }
                    else
                    {
                        MessageLBL.Text = Err_Text;
                        appErr.Err_Log_Write("Page_Load ->  " + payercode + "-" + provider + "-" + " Grade Not Available.");
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }

    protected void GridViewUploadPaymentFileListing_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            objPackageBAL = new PackageBAL();
            string provider = Session["entitycode"].ToString();
            //string payercode = Request.QueryString["Providercode"].ToString();
            string grade = objPackageBAL.GetProviderPackageGrade(payercode, provider);
            if (!String.IsNullOrEmpty(grade))
            {
                string cachekey = "";
                // string optionstr = Session.SessionID + "_option";
                string searchClick = "N";
                if (ViewState["SearchClicked"] != null)
                {
                    searchClick = ViewState["SearchClicked"].ToString().Trim();
                }
                //if (Convert.ToString(Cache[optionstr]).Trim().Equals("search"))
                if (Textsearch.Text.Trim().Length > 0 && searchClick.Equals("Y"))
                {
                    cachekey = Session.SessionID + "_PRSearch";
                }
                else
                {
                    cachekey = payercode + provider + grade + "_PR";
                }
                if (Cache[cachekey] == null)
                {
                    //objPackageBAL.CreatePackageRateCache(payercode, provider);
                    objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
                }
                GridViewUploadPaymentFileListing.DataSource = (DataTable)Cache[cachekey];
                GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
                GridViewUploadPaymentFileListing.DataBind();
                GridViewUploadPaymentFileListing.Columns[2].Visible = false;
            }
            else
            {
                MessageLBL.Text = Err_Text;
                appErr.Err_Log_Write("GridViewUploadPaymentFileListing_PageIndexChanging ->  " + payercode + "-" + provider + "-" + " Grade Not Available.");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewUploadPaymentFileListing_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewUploadPaymentFileListing_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }

    protected bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (Textsearch.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Search Input of atleast 3 Character.";
            return false;
        }
        if (Textsearch.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Search.";
                return false;
            }
        }

        return true;
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            //objHelperBAL = new HelperBAL();
            //if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            //{
            //    MessageLBL.Text = "Please Remove Special characters in Name.";
            //    return;
            //}

            string provider = Session["entitycode"].ToString();
            if (FinalValidation_Search())
            {
                objPackageBAL = new PackageBAL();
                
                //string payercode = Request.QueryString["Providercode"].ToString();
                string grade = objPackageBAL.GetProviderPackageGrade(payercode, provider);

                if (!String.IsNullOrEmpty(grade))
                {
                    string cachekey = payercode + provider + grade + "_PR";
                    ViewState["SearchClicked"] = "Y";
                    if (Cache[cachekey] == null)
                    {
                        objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
                    }

                    //DataTable dt = new DataTable();
                    DataTable dt = (DataTable)Cache[cachekey];
                    string searchString = Textsearch.Text.Trim();
                    if (searchString.Contains("'"))
                    {
                        searchString = searchString.Replace("'", "''");
                    }
                    string strSearchkey = "procedure_description like '%" + searchString + "%'";

                    //appErr.Err_Log_Write("Page_Load ->  " + payercode + "-" + provider + "-" + searchString + " FillProviderPackageRates.");

                    if (searchString.Length > 0)
                    {
                        DataTable newdt = new DataTable();
                        newdt = dt.Clone();
                        DataRow[] dr = dt.Select(strSearchkey);
                        foreach (DataRow row in dr)
                        {
                            newdt.ImportRow(row);
                        }
                        Cache.Insert(optionstr, "search", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                        cachekey = Session.SessionID + "_PRSearch";
                        Cache.Insert(cachekey, newdt, null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                        GridViewUploadPaymentFileListing.DataSource = newdt;
                        GridViewUploadPaymentFileListing.DataBind();
                        if (newdt.Rows.Count < 1)
                        {
                            MessageLBL.Text = "No Data Found.";
                        }
                    }
                    else
                    {
                        Cache.Insert(optionstr, "default", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                        GridViewUploadPaymentFileListing.DataSource = dt;
                        GridViewUploadPaymentFileListing.DataBind();
                    }
                    GridViewUploadPaymentFileListing.Columns[2].Visible = false;
                }
            }
            else
            {
                MessageLBL.Text = Err_Text;
                appErr.Err_Log_Write("Page_Load ->  " + payercode + "-" + provider + "-" + " Grade Not Available.");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }
    #endregion
}
