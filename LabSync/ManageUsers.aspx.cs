using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
public partial class LabSync_ManageUsers : BasePage
{
    #region PRIVATE FIELDS
    ManageUsersBAL BAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
          if (this.Master != null)
            {
                var masterPage = this.Master as HS_TPA_User;
                if (masterPage != null)
                {
                    masterPage.MasterHeaderLabel.Text = "MUHCS - Admin control";
                }
            }
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
           //     Response.Redirect(logoutUrl);
           // }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PoweruserInbox";
                GridUser.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
                    string message = string.Empty;
                    if (Session["msg"] != null && !string.IsNullOrEmpty(Session["msg"].ToString()))
                    {
                        message = Session["msg"].ToString().Replace("'", "\\'");
                        string script = string.Format(
                            "<script type='text/javascript'>alert('{0}'); window.close();</script>",
                            message
                        );
                        ClientScript.RegisterStartupScript(this.GetType(), "alertAndClose", script);
                       
                    }
                    Session["msg"] = "";

                    string userRole = Session["userrole"].ToString().Trim();
                    if (!(userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Master Viewer") || userRole.Contains("Admin")))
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
                     FillUserDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            //Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
             ShowMessage("", "", ex.ToString() + "There seems to be problem in Network Connectivity. Please try again. Please inform the IT Team!!", "");
        }
        catch (Exception ex)
        {
           // Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            ShowMessage("", "", "There seems to be an Exception." + ex.ToString(), "");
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
                   // Lblmsg.Text = specialCharError + " in Search Input.";
                     ShowMessage("", specialCharError + " in Search Input.", "", "");
                    return;
                }
                FillUserDetails();
            }
            else
            {
              //  Lblmsg.Text = "Please Enter Search input of atleast 3 Character.";
                ShowMessage("", "Please Enter Search input of atleast 3 Character.", "", "");
            }
        }
        catch (HttpException ex)
        {
          //  Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
           ShowMessage("", "", "There seems to be problem in Network Connectivity. Please try again." + ex.ToString(), "");
        }
        catch (Exception ex)
        {
           // Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
             ShowMessage("", "", "There seems to be an Exception." + ex.ToString(), "");
        }
    }
    #endregion

    #region PRIVATE METHODS
    public void FillUserDetails()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        BAL = new ManageUsersBAL();
        string cachkey = Session.SessionID + "_HSPOWERuserinbox";
        string searchkey = Textsearch.Text.Trim();
        BAL.FillUserDetails(searchkey, entitycode, userRole);
        DataTable dt = (DataTable)Cache[cachkey];
        if (dt.Rows.Count < 1)
        {
           // Lblmsg.Text = "No Item to Show For " + searchkey + ".";
             ShowMessage("", "No Item to Show For " + searchkey + ".","" , "");
        }

    }
    #endregion

    protected void GridUser_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                //string url = hyper.NavigateUrl.ToString();
                //hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                string userid = DataBinder.Eval(e.Row.DataItem, "userid").ToString();
                hyper.NavigateUrl = "../LabSync/NewUser.aspx?userid=" + userid;// DataNavigateUrlFormatString = "NewUser.aspx?userid={0}"
                hyper.NavigateUrl = QueryStringModule.Encrypt(hyper.NavigateUrl);
                //hyper.Target = "_blank";
               // hyper.Attributes.Add("onclick", "return openOrReuseTab(this.href);");
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[9].Controls[0];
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
            cachkey = Session.SessionID + "_HSPOWERuserinbox";
            soDt = (DataTable)Cache[cachkey];
            if (soDt == null)
            {
                string text = Textsearch.Text;
                BAL = new ManageUsersBAL();
                BAL.FillUserDetails(text, entitycode, userRole);
                soDt = (DataTable)Cache[cachkey];
                if (soDt == null)
                {
                    //Lblmsg.Text = "There is no records to generate";
                     ShowMessage("", "There is no records to generate", "", "");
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
           // Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
             ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
        catch (Exception ex)
        {
            //Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
             ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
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
