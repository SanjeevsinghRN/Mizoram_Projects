using System;
using System.Data;
using System.Web;

public partial class CGHS_MaternityMISZoomIn : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string hospcode = ""; string hospname = ""; string tpacode = ""; string fromdate = ""; string todate = ""; string reqtype = "";
    int totalsize = 30; string tpa = "";
    HelperBAL objHelper = new HelperBAL();
    ClaimsBAL objClaims = new ClaimsBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    if (validate())
                    {
                        MaternityMISZoom();
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid data";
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
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();

        }
    }
    #endregion
    
    #region PRIVATE METHODS
    protected void MaternityMISZoom()
    {
        DataTable dt = null;
        try
        {
            string dateQuery = MaternityValidateDates();
            string entitytype = Convert.ToString(Session["entitytype"]).Trim();
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            hospcode = Convert.ToString(Request.QueryString["hospcode"]).Trim();
            tpacode = Convert.ToString(Request.QueryString["tpacode"]).Trim();
            tpa = Convert.ToString(Request.QueryString["tpa"]).Trim();
            hospname = Convert.ToString(Request.QueryString["hospname"]).Trim();
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            reqtype = Convert.ToString(Request.QueryString["reqtype"]).Trim();

            if (hospcode.Length > 2)
            {
                LblZoomIn.Text = "Hospital : " + hospname;
            }
            if (tpacode.Length > 2)
            {
                LblZoomIn.Text = "Payer : " + tpa;
            }
            dt = objClaims.MaternityMISZoom(entitycode,entitytype,tpacode,hospcode,fromdate,todate,dateQuery,reqtype);
            GVMaternityMISZoom.DataSource = dt;
            GVMaternityMISZoom.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show !!";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private string MaternityValidateDates()
    {
        string dateQuery = "";
        string calender1 = Convert.ToString(Request.QueryString["fromdate"]);
        string calender2 = Convert.ToString(Request.QueryString["todate"]);
        reqtype = Convert.ToString(Request.QueryString["reqtype"]);
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            if (reqtype == "Claims")
            {
                dateQuery = @" and cast(claimsubtime as DATETIME) between CONVERT(DATETIME,?,103) and dateadd(day,1,CONVERT(DATETIME,?,103))";
            }
            else
            {
                dateQuery = @" and CAST(DATETIME_NEW as DATETIME)  between  CONVERT(DATETIME,?,103) and dateadd(day,1,CONVERT(DATETIME,?,103)) ";
            }
            Lblmsg.Text = "Date wise number of Maternity cases  between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {
            if (reqtype=="Claims")
            {

                dateQuery = " and CAST(claimsubtime as DATETIME)>GETDATE()- " + totalsize + " ";
            }
            else
            {
                dateQuery = "  and CAST(DATETIME_NEW as DATETIME) >GETDATE()- " + totalsize + " ";
            }
            Lblmsg.Text = "Date wise number of Maternity cases for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }

    private bool validate()
    {
        bool retval = true;
        if ((Request.QueryString["hospcode"]) != null)
        {
            hospcode = Convert.ToString(Request.QueryString["hospcode"]).ToString().Trim();
            if ((hospcode.Length > 2) && (hospcode.Length <= 50))
            {
                if (objHelper.CheckBlackList(hospcode))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["reqtype"]) != null)
        {
            reqtype = Convert.ToString(Request.QueryString["reqtype"]).ToString().Trim();
            if ((reqtype.Equals("Claims")) || (reqtype.Equals("PreAuth")))
            {
                if (objHelper.CheckBlackList(reqtype))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["tpa"]) != null)
        {
            tpa = Convert.ToString(Request.QueryString["tpa"]).ToString().Trim().Replace("'", " ").Replace("&", "and");
            if ((tpa.Length > 2) && (tpa.Length <= 100))
            {
                if (objHelper.CheckBlackList(tpa))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }

        if ((Request.QueryString["hospname"]) != null)
        {
            hospname = Convert.ToString(Request.QueryString["hospname"]).ToString().Trim().Replace("'", " ").Replace("&", "and");
            if ((hospname.Length > 2) && (hospname.Length <= 100))
            {
                if (objHelper.CheckBlackList(hospname))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["tpacode"]) != null)
        {
            tpacode = Convert.ToString(Request.QueryString["tpacode"]).ToString().Trim();
            if ((tpacode.Length > 2) && (tpacode.Length <= 50))
            {
                if (objHelper.CheckBlackList(tpacode))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["todate"]) != null)
        {
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            if (todate.Length == 10)
            {
                if (todate.Contains("/"))
                {
                    if (objHelper.CheckBlackList(todate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
            else
            {
                if (todate.Length != 0)
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }

        if ((Request.QueryString["fromdate"]) != null)
        {
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            if (fromdate.Length == 10)
            {
                if (fromdate.Contains("/"))
                {
                    if (objHelper.CheckBlackList(fromdate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
            else
            {
                if (fromdate.Length != 0)
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        return retval;
    }
    #endregion

}
