using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class PMJAY_PmjayResponse : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string conquery = "";
    double cachexp = 5;
    string cachkey = "";
    string query_main = "";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    PmJayBAL BAL = null;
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
                if (!IsPostBack)
                {
                    string cachkey = "PmJaynbox_" + Session.SessionID;
                    Cache.Remove(cachkey);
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

    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        BAL = new PmJayBAL();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            dt= BAL.getPmjayResponse(entitycode);
            GvPmjay.DataSource = dt;
            GvPmjay.DataBind();

            string Cachekey = "PmJaynbox_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            BAL = null;
            if (dt != null) dt.Dispose();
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
            cachkey = "PmJaynbox_" + Session.SessionID;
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

    protected void GvPmjay_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        BAL = new PmJayBAL();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();

            string response = string.Empty;
            Lblmsg.Text = "";
            if (e.CommandName == "IsEnable")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument.ToString());
                response = GvPmjay.Rows[rowIndex].Cells[0].Text.Trim();

                response = response.Replace("&nbsp;", "");

                if (!String.IsNullOrEmpty(response))
                {
                    bool flag = BAL.RePushPmjayResponse(entitycode, response);

                    Lblmsg.Text = flag == true ? response + " updated sucessfully" : response + " not udpated. Please contact IT Team";
                    btnGenerate_Click(null, null);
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
           BAL = null;
        }
    }
    #endregion


}
