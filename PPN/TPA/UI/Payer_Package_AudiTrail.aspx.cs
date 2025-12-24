using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class PPN_TPA_UI_Payer_Package_AudiTrail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackagePayerUploadBAL ObjPackagePayerUploadBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            MessageLBL.Text = "";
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

                if (!IsPostBack)
                {
                    FillAuditTrail();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Exception. Please inform the IT Team. " + ex.Message; ;
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void GVPackageTrail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Download")
            {
                ViewState["file"] = e.CommandArgument.ToString();
                Download_Click(e.CommandArgument.ToString());
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillAuditTrail()
    {
        System.Data.DataTable dt = null;
        try
        {

            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new System.Data.DataTable();
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            dt = ObjPackagePayerUploadBAL.getAudiTrail(entitycode);
            string Payercode_PackageExcelTemplateCacheKey = "Payercode_PackageExcelTemplateKey" + entitycode;
            HttpRuntime.Cache.Insert(Payercode_PackageExcelTemplateCacheKey, dt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);

            if (dt.Rows.Count > 0)
            {

                GVPackageTrail.DataSource = dt;
                GVPackageTrail.DataBind();
            }
        }
        catch (HttpException ex)
        {
            throw ex;
        }

    }

    private void Download_Click(string filename)
    {

        try
        {
            string fixedpath = ConfigurationManager.AppSettings["pgfilelocation"];
            string buff = ViewState["file"].ToString();
            //int buff1 = GV_Accreditation.SelectedIndex;
            string path = fixedpath + @"\" + filename;
            System.IO.FileInfo file = new System.IO.FileInfo(path);
            if (file.Exists)
            {
                Response.Clear();
                Response.ClearContent();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/xml";
                Response.TransmitFile(file.FullName);
                Response.Flush();
                //Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
