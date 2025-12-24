/*'**************************************************************************************************
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 10/10/2013           Nithya                  Remove cache on page load event
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Globalization;
using System.Configuration;
using System.Web.UI.WebControls; 

public partial class UserAttendance_EntityUserAttendance_Prod : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int totalsize = 15;//default last 15 Days
    int CacheExp = 10;   //minute
    UserBAL objUserBAL = null;
    string specialCharError = "";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    string decAffiliated = null;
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
                if (Request.QueryString["Affiliated"] != null)
                {
                    decAffiliated = QueryStringModule.DecryptParam("Affiliated", Request.QueryString["Affiliated"]);
                }

                ObjectDataSource1.SelectMethod = "Select";
                if (decAffiliated == null)
                {
                    ObjectDataSource1.TypeName = "UserAttandanceMISIbx";
                }
                else
                {
                    ObjectDataSource1.TypeName = "HRProductIbx";
                }
                GridEntity.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    //if (decAffiliated == null)
                    //{
                    //    string cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
                    //    Cache.Remove(cachekey);
                    //    FillUserAttendanceMIS();
                    //}
                    //else
                    //{
                    //    string cachekey = "HRProductivityIbx_" + Session.SessionID;
                    //    Cache.Remove(cachekey);
                    //    FillAffiliatedUserAttendanceMIS();
                    //}
                }
            }
            string userrole = Convert.ToString(Session["userrole"]);
            if (userrole.Equals("Hospital Power User"))
            {
                Lblmsg.Text = "";
                Session["msg"] = "";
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

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            HelperBAL objHelperBAL = null;
            objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

            string serachkey = Textsearch.Text.Trim();

            if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
            {
                Lblmsg.Text = specialCharError + " in Search.";
                return;
            }

            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }
            if (serachkey.Length > 2)
            {
                string cachekey = "";
                if (decAffiliated == null)
                {
                    cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
                    Cache.Remove(cachekey);
                    FillUserAttendanceMIS();
                    //Lblmsg.Text = "User Attandance for " + serachkey;
                }
                else
                {
                    cachekey = "HRProductivityIbx_" + Session.SessionID;
                    Cache.Remove(cachekey);
                    FillAffiliatedUserAttendanceMIS();
                    //Lblmsg.Text = "Affiliated User Attendance for " + serachkey;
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

    protected void BtnProductivity_Click(object sender, EventArgs e)
    {
        try
        {
            HelperBAL objHelperBAL = null;
            objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
            {
                Lblmsg.Text = specialCharError + " in Search.";
                return;
            }
            else if (txtFromDate.Value.Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
            {
                Lblmsg.Text = "Date from format is wrong.";
                return;
            }
            else if (txtToDate.Value.Length > 0 && !objHelperBAL.checkDate(txtToDate.Value.Trim()))
            {
                Lblmsg.Text = "Date to format is wrong.";
                return;
            }

            string cachekey = "";
            if (decAffiliated == null)
            {
                cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
                Cache.Remove(cachekey);
                FillUserAttendanceMIS();
            }
            else
            {
                cachekey = "HRProductivityIbx_" + Session.SessionID;
                Cache.Remove(cachekey);
                FillAffiliatedUserAttendanceMIS();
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
    #endregion

    #region PRIVATE METHODS

    private void FillAffiliatedUserAttendanceMIS()
    {
        DataTable dt = null;
        try
        {
            //string strtotaldays = "";
            //string calender1 = txtFromDate.Value.Trim();
            //string calender2 = txtToDate.Value.Trim();
            //if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
            //{
            //    CultureInfo culture = new CultureInfo("ru-RU");
            //    TimeSpan difference = Convert.ToDateTime(calender2, culture).AddDays(1).Subtract(Convert.ToDateTime(calender1, culture));
            //    double totalDays = difference.TotalDays;
            //    strtotaldays = totalDays.ToString().Trim();
            //    if (totalDays < 1)
            //    {
            //        strtotaldays = "1";
            //    }
            //}
            //else
            //{
            //    strtotaldays = "1";
            //}
            //string entitycode = Convert.ToString(Session["entitycode"]);
            //string conqry = "";
            //string serachkey = Textsearch.Text.Trim();
            //if (serachkey.Contains("'"))
            //{
            //    serachkey = serachkey.Replace("'", "''");
            //}
            //if (serachkey.Length > 2)
            //{
            //    conqry = " and (R.USERNAME) like '%" + serachkey + "%' OR LOWER(R.USERIDENTITYNAME) like '%" + serachkey + "%' OR R.USERID like '%" + serachkey + "%' OR R.USERROLE like '%" + serachkey + "%'";
            //}

            //string transqry = "";
            //string transqry1 = "";
            //if (txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10)
            //{
            //    transqry = "  CAST(DATETIME1 AS DATETIME) between CONVERT(DATETIME,'" + txtFromDate.Value.Trim() + "',103) and CONVERT(DATETIME,'" + txtToDate.Value.Trim() + "',103)+1";
            //    transqry1 = "  CAST(LOGINTIME AS DATETIME) between CONVERT(DATETIME,'" + txtFromDate.Value.Trim() + "',103) and CONVERT(DATETIME,'" + txtToDate.Value.Trim() + "',103)+1";
            //}
            //else
            //{
            //    transqry = "  CONVERT(VARCHAR,CAST(DATETIME1 AS DATETIME),103)=CONVERT(VARCHAR,GETDATE(),103) ";
            //    transqry1 = "  CONVERT(VARCHAR,LOGINTIME,103)= CONVERT(VARCHAR,GETDATE(),103) ";
               
            //}
            
            //string cachekey = "HRProductivityIbx_" + Session.SessionID;
            //if (Cache[cachekey] == null)
            //{
            //    objUserBAL = new UserBAL();
            //    string isaff = "Y";
            //    objUserBAL.AffiliatedUserAttendanceMIS(isaff, entitycode, conqry, transqry, transqry1, strtotaldays);
            //    Session["msg"] = "";
            //}
            //dt = (DataTable)Cache[cachekey];


            string entitycode = Convert.ToString(Session["entitycode"]);
            string calender1 = txtFromDate.Value.Trim();
            string calender2 = txtToDate.Value.Trim();
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            string cachekey = "HRProductivityIbx_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                objUserBAL = new UserBAL();
                dt = objUserBAL.AffiliatedUserAttendance(entitycode, calender1, calender2, serachkey);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }

            if (dt.Rows.Count == 0)
            {
                Lblmsg.Text = "No Item to Show !!";
            }
            else if ((txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10) || serachkey.Length > 2)
            {
                string msg = "Affiliated User Attandance";

                if (serachkey.Length > 2)
                {
                    msg += " for " + serachkey;
                }
                if (txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10)
                {
                    msg += " From " + txtFromDate.Value.Trim() + " To " + txtToDate.Value.Trim();
                }

                if (Session["msg"].ToString() == "")
                {
                    Lblmsg.Text = msg;
                    Session["msg"] = Lblmsg.Text.ToString();
                }
            }
            else
            {
                if (Session["msg"].ToString() == "")
                {
                    Lblmsg.Text = "Affiliated User Attandance for Today.";
                    Session["msg"] = Lblmsg.Text.ToString();
                }
            }

        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillUserAttendanceMIS()
    {
        DataTable dt = null;
        try
        {
            //string strtotaldays = "";
            //string calender1 = txtFromDate.Value.Trim();
            //string calender2 = txtToDate.Value.Trim();
            //if ((calender1.Length == 10) && 
            //        (calender2.Length == 10) && 
            //            (calender1.Contains("/")) && 
            //                (calender2.Contains("/")))
            //{
            //    CultureInfo culture = new CultureInfo("ru-RU");

            //    TimeSpan difference = Convert.ToDateTime(calender2, culture).AddDays(1).Subtract(Convert.ToDateTime(calender1, culture));
            //    double totalDays = difference.TotalDays;
            //    strtotaldays = totalDays.ToString().Trim();
            //    if (totalDays < 1)
            //    {
            //        strtotaldays = "1";
            //    }
            //}
            //else
            //{
            //     strtotaldays = "1";
            //}

            //string entitycode = Convert.ToString(Session["entitycode"]);
            //string conqry = "";
            //string conqry1 = "";
            //string serachkey = Textsearch.Text.Trim();
            //if (serachkey.Contains("'"))
            //{
            //    serachkey = serachkey.Replace("'", "''");
            //}
            //if (serachkey.Length > 2)
            //{
            //    conqry = " WHERE (R.USERNAME) like '%" + serachkey + "%' OR LOWER(R.USERIDENTITYNAME) like '%" +
            //                serachkey + "%' OR R.USERID like '%" + serachkey + "%' OR R.USERROLE like '%" + 
            //                    serachkey + "%'";
            //}
            //string transqry = "";
            //string transqry1 = "";
            //if (txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10)
            //{
            //    transqry = "  CAST(DATETIME1 AS DATETIME) between CONVERT(DATETIME,'" + txtFromDate.Value.Trim() + 
            //                    "',103) and CONVERT(DATETIME,'" + txtToDate.Value.Trim() + "',103)+1";
            //    transqry1 = "  LOGINTIME between CONVERT(DATETIME,'" + txtFromDate.Value.Trim() + 
            //                    "',103) and CONVERT(DATETIME,'" + txtToDate.Value.Trim() + "',103)+1";
            //}
            //else
            //{
            //    transqry = "  CONVERT(VARCHAR,CAST(DATETIME1 AS DATETIME),103)=CONVERT(VARCHAR,GETDATE(),103) ";
            //    transqry1 = "  CONVERT(VARCHAR,LOGINTIME,103)= CONVERT(VARCHAR,GETDATE(),103) ";
                
            //}

            //string cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
            //if (Cache[cachekey] == null)
            //{
            //    objUserBAL = new UserBAL();
            //    string isaff = "N";
            //    objUserBAL.UserAttendanceMIS(isaff, entitycode, conqry, transqry, transqry1, strtotaldays);
            //    Session["msg"] = "";
            //}
            //dt = (DataTable)Cache[cachekey];

            string entitycode = Convert.ToString(Session["entitycode"]);
            string calender1 = txtFromDate.Value.Trim();
            string calender2 = txtToDate.Value.Trim();
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            string cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                objUserBAL = new UserBAL();
                dt = objUserBAL.AllUserAttendance(entitycode, calender1, calender2, serachkey);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }

            if (dt == null)
            {
                Lblmsg.Text = "No Item to Show !!";
            }
            else if ((txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10) || serachkey.Length > 2)
            {
                //if (Session["msg"] == "")
                //{
                //    Lblmsg.Text = "User Attandance From " + txtFromDate.Value.Trim() + " To " + 
                //        txtToDate.Value.Trim();
                //    Session["msg"] = Lblmsg.Text.ToString();
                //}

                string msg = "User Attandance";
                if (serachkey.Length > 2)
                {
                    msg += " for " + serachkey;
                }
                if (txtFromDate.Value.Length == 10 && txtToDate.Value.Length == 10)
                {
                    msg += " From " + txtFromDate.Value.Trim() + " To " + txtToDate.Value.Trim();
                }
                if (Session["msg"].ToString() == "")
                {
                    Lblmsg.Text = msg;
                    Session["msg"] = Lblmsg.Text.ToString();
                }
            }
            else
            {
                if (Session["msg"].ToString() == "")
                {
                    Lblmsg.Text = "User Attandance for Today.";
                    Session["msg"] = Lblmsg.Text.ToString();
                }
            }

        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachekey = "";
        string strBody = "";
        try
        {
            if (Request.QueryString["Affiliated"] == null)
            {
                cachekey = "UserAttandanceMISIbx_" + Session.SessionID;
                Cache.Remove(cachekey);
                FillUserAttendanceMIS();
            }
            else
            {
                cachekey = "HRProductivityIbx_" + Session.SessionID;
                Cache.Remove(cachekey);
                FillAffiliatedUserAttendanceMIS();
            }

            HelperBAL objHelperBAL = new HelperBAL();

            soDt = (DataTable)Cache[cachekey];
            oDt = soDt.Copy();
           
            oDt.Columns.Remove("ENTITYCODE");          
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=UserAttendance.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    #endregion


    protected void GridEntity_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);

                HyperLink hyper1 = (HyperLink)e.Row.Cells[7].Controls[0];
                string url1 = hyper1.NavigateUrl.ToString();
                hyper1.NavigateUrl = QueryStringModule.Encrypt(url1);
            }
        }
        catch (HttpException ex)
        {
        }
        catch (Exception ex)
        {
        }
    }
}
