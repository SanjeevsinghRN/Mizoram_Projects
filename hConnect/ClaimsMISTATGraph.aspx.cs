using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;

public partial class hConnect_ClaimsMISTATGraph : System.Web.UI.Page
{
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        if (!IsPostBack)
        {
            string cachekey = "claimTATGraph_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                dt = (DataTable)Cache[cachekey];
            }
            Label1.Text = Convert.ToString(Request.QueryString["msg"]);
            string temp = "";
            string month = "";
            string count = "";
            string tat = "";
            string monthname = "";
            char[] ch = new char[] { '|' };
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    monthname = monthname + "|" + dr[0].ToString();
                    temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                    month = month + "|" + temp;
                    count = count + "|" + dr[2].ToString();
                    tat = tat + "|" + dr[5].ToString();
                }
                ViewState["month"] = month.Trim(ch);
                ViewState["count"] = count.Trim(ch);
                ViewState["tat"] = tat.Trim(ch);
                ViewState["monthname"] = monthname.Trim(ch);
            }
            else
            {
                Label1.Text = Convert.ToString(Request.QueryString["msg"]) + "<br> There is No TAT Graph to Display !!";
                Panel1.Visible = false;
            }

        }
    }
}
