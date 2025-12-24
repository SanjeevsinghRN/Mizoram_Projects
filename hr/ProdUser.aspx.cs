/*'**************************************************************************************************
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 10/10/2013           Nithya                  Download Excel option
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class hr_ProdUser : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int duration = 1;
    UserBAL objuserBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    string decuserid = null;
    string decusername = null;
    string decFromDate = null;
    string decToDate = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objuserBAL = new UserBAL();
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objuserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["userid"] != null)
                    {
                        decuserid = QueryStringModule.DecryptParam("userid", Request.QueryString["userid"]);
                    }
                    if (Request.QueryString["username"] != null)
                    {
                        decusername = QueryStringModule.DecryptParam("username", Request.QueryString["username"]);
                    }

                    if (Request.QueryString["fromDate"] != null)
                    {
                        decFromDate = QueryStringModule.DecryptParam("fromDate", Request.QueryString["fromDate"]);
                    }
                    if (Request.QueryString["toDate"] != null)
                    {
                        decToDate = QueryStringModule.DecryptParam("toDate", Request.QueryString["toDate"]);
                    }

                    if (decuserid != null && decusername != null)
                    {
                        DataTable dt = null;
                        string userid = Convert.ToString(decuserid).Trim();
                        string username = Convert.ToString(decusername).Trim();
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string conquery = " AND LOGINTIME >GETDATE()-60 ";

                        if ((userid.Length > 2) && (userid.Length <= 50))
                        {
                            objHelperBAL = new HelperBAL();
                            if (objHelperBAL.CheckBlackList(userid))
                            {
                                lblUserIdNameEntity.Text = "In-Valid User ID/Employee Id !!";
                            }
                            else
                            {
                                if (decFromDate.Length == 10 && decToDate.Length == 10)
                                {
                                    lblUserIdNameEntity.Text = " Duration From : " + decFromDate + "  To : " + decToDate + " days For User Id: " + userid + "; User Name: " + username;

                                }
                                else
                                {
                                    lblUserIdNameEntity.Text = " Last " + duration.ToString() + " days For User Id: " + userid + "; User Name: " + username;
                                }

                                try
                                {
                                    objuserBAL = new UserBAL();
                                    //dt = objuserBAL.UserProductivityInfo(userid, duration);
                                    dt = objuserBAL.UserAttendance_Productivity(userid, decFromDate, decToDate);
                                    ViewState["Exceldt"] = dt;
                                    GridView1.DataSource = dt;
                                    GridView1.DataBind();

                                }
                                finally
                                {
                                    if (dt != null) dt.Dispose();
                                }
                            }
                        }
                    }
                    else
                    {
                        lblUserIdNameEntity.Text = "In-Valid User ID or User Name";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception !!');", true);
        }


    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
       
        try
        {
            soDt = (DataTable)ViewState["Exceldt"];
            if (soDt != null && soDt.Rows.Count > 0)
            {
                oDt = soDt.Copy();

                oDt.Columns.Remove("USERID");
                oDt.Columns["ENTITYNAME"].ColumnName = "Entity Name";
                oDt.Columns["DAYS"].ColumnName = "Date";
                oDt.Columns["PRODUCTIVITY"].ColumnName = "#Transactions";

                HelperBAL objHelper = new HelperBAL();
                string strBody = objHelper.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=UserAttendanceReport.xls");
                Response.Write(strBody);
            }
            else
            {
                lblUserIdNameEntity.Text = "No items to download";
            }
        }
        catch (HttpException ex)
        {
            lblUserIdNameEntity.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblUserIdNameEntity.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    protected void GridView1_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[2].Controls[0];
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
    #endregion


}
