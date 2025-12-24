using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Drawing;
using System.Configuration;

public partial class PPN_TPA_UI_PackageRateAuditTrail : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 15;
    Excel.Application exclApp;
    PackageICD10MappingBAL pkgBAL = null;
    PackageBAL objPackageBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelper = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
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
                LBLmsg.Text = "";
                if (!IsPostBack)
                {
                    getProviderDetails();
                    getProcedureDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            FillGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        try
        {
            string payercode = Session["entitycode"].ToString();
            string providercode = HospitalDDL.SelectedIndex > 0 ? HospitalDDL.SelectedValue.ToString() : string.Empty;
            string procedurecode = ProcedureDDL.SelectedIndex > 0 ? ProcedureDDL.SelectedValue.ToString() : string.Empty;

            string cachekey = "PackageAudit_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                objPackageBAL = new PackageBAL();
                soDt = objPackageBAL.FillPackageRateAuditTrial(payercode, providercode, procedurecode);
            }
            else
            {
                soDt = (DataTable)Cache[cachekey];
            }

            oDt = soDt.Copy();
            
            if (oDt.Columns.Contains("PAYERCODE")) oDt.Columns.Remove("PAYERCODE");
            if (oDt.Columns.Contains("PROVIDERCODE")) oDt.Columns.Remove("PROVIDERCODE");
            if (oDt.Columns.Contains("CREATEDON1")) oDt.Columns.Remove("CREATEDON1");

            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PackageAuditTrail.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            LBLmsg.Text = "There seems to be an Exception." + ex.ToString();

        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

    #endregion

    private void FillGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string payercode = Session["entitycode"].ToString();
            string providercode = HospitalDDL.SelectedIndex > 0 ? HospitalDDL.SelectedValue.ToString() : string.Empty;
            string procedurecode = ProcedureDDL.SelectedIndex > 0 ? ProcedureDDL.SelectedValue.ToString() : string.Empty;

            objPackageBAL = new PackageBAL();
            globalDataTable = objPackageBAL.FillPackageRateAuditTrial(payercode, providercode, procedurecode);
       
            if (globalDataTable.Rows.Count > 0)
            {
                dgrdsearch.DataSource = globalDataTable;
                dgrdsearch.DataBind();
                string cachekey = "PackageAudit_" + Session.SessionID;
                Cache.Insert(cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            else            
            {
                LBLmsg.Text = "\n There is no Item to Show.";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void getProviderDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.getProviderDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            HospitalDDL.DataSource = getAffHospDT;
            HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "All");
            HospitalDDL.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void getProcedureDetails()
    {
        System.Data.DataTable dt = new System.Data.DataTable();
        try
        {
            string payercode = Session["entitycode"].ToString();
            string cachekey = payercode + "_PackageCodes";
            if (HttpRuntime.Cache[cachekey] == null)
            {
                pkgBAL = new PackageICD10MappingBAL();
                pkgBAL.GetCPTorPackagecode(payercode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachekey];


            ProcedureDDL.DataSource = dt;
            ProcedureDDL.DataTextField = Convert.ToString(dt.Columns[1]);
            ProcedureDDL.DataValueField = Convert.ToString(dt.Columns[0]);
            ProcedureDDL.DataBind();
            ProcedureDDL.Items.Insert(0, "All");
            ProcedureDDL.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
}

