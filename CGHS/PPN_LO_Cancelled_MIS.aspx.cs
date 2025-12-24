using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class CGHS_PPN_LO_Cancelled_MIS : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    int cachexp = 5;
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    UserBAL objUserBAL = new UserBAL();
    HelperBAL ObjHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    PreAuthBAL objPreAuthBAL = null;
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
                Lblmsg.Text = "";
  
                if (!IsPostBack)
                {
                    ddlRefNoPrefix.Items.AddRange(new ReportBAL().getRefNoPrefix());
                    objMasterTypeBAL = new MasterTypeBAL();
                    string refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet("POLYN", Session["entitycode"].ToString());
                    if (ddlRefNoPrefix.Items.FindByText(refnoprefix) != null)
                    {
                        ddlRefNoPrefix.ClearSelection();
                        ddlRefNoPrefix.Items.FindByText(refnoprefix).Selected = true;
                    }

                    string cachkey = "LO_Cancel_Ibx_" + Session.SessionID;
                    Cache.Remove(cachkey);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
       
    }

    
    #endregion


    private bool FinalValidation()
    {
        if (ddlRefNoPrefix.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please select Refno Prefix";
            return false;
        }

        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;          
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;

            if (FinalValidation())
            {

                objPreAuthBAL = new PreAuthBAL();
                DataTable dt = new DataTable();
                dt = objPreAuthBAL.get_LO_Cancelled_Mis(module, entitycode, refnoPrefix, refno, userrole, userid);

                GVPackageBuffer.DataSource = dt;
                GVPackageBuffer.DataBind();

                string Cachekey = "LO_Cancel_Ibx_" + Session.SessionID;
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

                if (dt.Rows.Count == 0)
                {
                    Lblmsg.Text = "There is no item to show";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            objPreAuthBAL = null;
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        HelperBAL objHelper = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string cachkey = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            cachkey = "LO_Cancel_Ibx_" + Session.SessionID;
            soDt = (DataTable)Cache[cachkey];
            if (soDt == null)
            {
                Lblmsg.Text = "Please generate and download";
                return;
            }
            oDt = soDt.Copy();
            objHelper = new HelperBAL();
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
            objHelper = null;
        }
    }

}
