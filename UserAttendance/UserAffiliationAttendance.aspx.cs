using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class UserAttendance_UserAffiliationAttendance : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int totalsize = 15;//default last 15 Days
    int CacheExp = 10;
    UserBAL objUserBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
     
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objUserBAL = new UserBAL();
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
                Server.ScriptTimeout = 300; //Http Execution Timeout 
                if (!IsPostBack)
                {
                    HidPayerCode.Value = Convert.ToString(Session["entitycode"]);
                    string userrole = Convert.ToString(Session["userrole"]);
                    if (userrole.Equals("Hospital Power User Viewer") || userrole.Equals("Master Viewer"))
                    {
                        tr_userid1.Visible = false;
                        tr_userid2.Visible = false;
                        BtnImport.Visible = false;
                        GridAff.Columns[5].Visible = false;
                    }
                    fillGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please Inform the IT Team !!" + ex.ToString();
        }
    }

    protected void BtnImport_OnClick(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string createdby = Convert.ToString(Session["userid"]);
            string userid = HidUserid.Value.Trim();
            string userid1 = TxtUserID.Text.Trim();

            string specialCharError = "";
            objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (userid1.Length > 0 && !objHelperBAL.checkSpecialChar(userid1))
            {
                Lblmsg.Text = specialCharError + " in User ID.";
                return;
            }

            objUserBAL = new UserBAL();
            dt = (DataTable)ViewState["DT"];
            string expr = "userid='" + userid1 + "' And entitycode='" + entitycode + "'";
            DataRow[] results = dt.Select(expr);

            if (results.Length == 0)
            { 
                if (userid != "" && !objHelperBAL.CheckBlackList(userid) && !userid.Contains("undefined"))
                {
                    objUserBAL.UserAttendaceAffiliation(entitycode, userid, createdby);
                    Lblmsg.Text = "UserID: " + userid + " is Affiliated!!";
                    string cachekey = entitycode + "_UserAttendaceAffiliation";
                    string cachekey1 = "UserAttandanceMISIbx_" + Session.SessionID;
                    string cachekey2 = "HRProductivityIbx_" + Session.SessionID;
                    Cache.Remove(cachekey);
                    Cache.Remove(cachekey1);
                    Cache.Remove(cachekey2);
                }
                else
                {
                    Lblmsg.Text = "UserId is Not Valid!!";
                }



            }
            else
            {
                Lblmsg.Text = "This UserId: " + userid1 + " is Already Affiliated!!";
            }

            fillGrid();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please Inform the IT Team !!" + ex.ToString();
        }

    }

    protected void GridAff_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_UserAttendaceAffiliation";
            string cachekey1 = "UserAttandanceMISIbx_" + Session.SessionID;
            string cachekey2 = "HRProductivityIbx_" + Session.SessionID;
            Cache.Remove(cachekey);
            Cache.Remove(cachekey1);
            Cache.Remove(cachekey2);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please Inform the IT Team !!" + ex.ToString();
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //string entitycode = e.Row.Cells[0].Text.ToString();
                    string userid = e.Row.Cells[2].Text.ToString().Replace("&amp;", "&");
                    LinkButton btn = (LinkButton)e.Row.Cells[5].Controls[0];
                    btn.Attributes.Add("onclick", "javascript:return confirm('Are You Sure to Delete UserId " + userid + "');");
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }

    protected void GridAff_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string command = e.CommandName.ToString();
        int index = Convert.ToInt32(e.CommandArgument);
        try
        {
            string userid = GridAff.DataKeys[index].Values[0].ToString();
            string entitycode = GridAff.DataKeys[index].Values[1].ToString();

            if (command.Equals("Delete"))
            {
                objUserBAL = new UserBAL();
                objUserBAL.DeleteUserAff(entitycode, userid);
                Lblmsg.Text = "UserId :" + userid + " Has Deleted !! ";
                string cachekey = entitycode + "_UserAttendaceAffiliation";
                Cache.Remove(cachekey);
                fillGrid();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }

    }
    #endregion

    #region PRIVATE METHODS

    private void fillGrid()
    {
        DataTable dt = null;
        try
        {

            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_UserAttendaceAffiliation";

            if (Cache[cachekey] == null)
            {
                objUserBAL = new UserBAL();
                dt = objUserBAL.fillGrid(entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            dt = (DataTable)Cache[cachekey];
            ViewState["DT"] = dt;
            if (dt != null)
            {
                GridAff.DataSource = dt;
                GridAff.DataBind();
            }
            else
            {
                Lblmsg.Text = "There is No User Affiliation Data!!";
            }
            TxtUserID.Text = "";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    #endregion
}


