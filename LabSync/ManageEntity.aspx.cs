using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ManageEntity : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ManageEntityBAL BAL =null;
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PowerEntityInbox";
                GridEntity.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                   if (Session["msg"] != null)
                    {
                        Lblmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                    }
                    string userRole = Session["userrole"].ToString().Trim();
                    if (!(userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Equals("Master Viewer")))
                    {
                        Response.Redirect(logoutUrl);
                    }
                    else
                    {
                        if (userRole.Contains("Viewer"))
                        {
                            a_newbranch.Visible = false;
                        }
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
   
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Length > 2)
            {
                string specialCharError = "";
                HelperBAL objHelperBAL = new HelperBAL();
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
                {
                    Lblmsg.Text = specialCharError + " in Search Input.";
                    return;
                }
                FillEntitydetails();
            }
            else
            {
                Lblmsg.Text = "Please Enter Search input of atleast 3 Character.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEntitydetails()
    {
        BAL = new ManageEntityBAL();
        string cachkey = Session.SessionID + "_PowerEntityIbx";
        string text = Textsearch.Text;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        BAL.FillEntitydetails(text,entitycode,userRole);
        DataTable dt = (DataTable)Cache[cachkey];
        if (dt.Rows.Count < 1)
        {
            Lblmsg.Text = "No Item to Show For " + text + ".";
        }
    }
    #endregion


    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (HttpException ex)
        {
        }
        catch (Exception ex)
        {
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
            cachkey = Session.SessionID + "_PowerEntityIbx";
            soDt = (DataTable)Cache[cachkey];
            if (soDt == null)
            {               
                string text = Textsearch.Text;
                BAL = new ManageEntityBAL();
                BAL.FillEntitydetails(text, entitycode, userRole);
                soDt = (DataTable)Cache[cachkey];
                if (soDt == null)
                {
                    Lblmsg.Text = "There is no records to generate";
                    return;
                }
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
