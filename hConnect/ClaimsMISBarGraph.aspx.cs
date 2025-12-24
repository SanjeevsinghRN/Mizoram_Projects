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
using System.Data.OleDb;

public partial class hConnect_ClaimsMISBarGraph : System.Web.UI.Page
{
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("SessionExpiredhCon.htm");
            }
            else
            {
                if (!IsPostBack)
                {
                    statustxt.Value = Convert.ToString(Request.QueryString["status"]);
                    hospcodetxt.Value = Convert.ToString(Request.QueryString["hospcode"]);
                    fromdatetxt.Value = Convert.ToString(Request.QueryString["fromdate"]);
                    todatetxt.Value = Convert.ToString(Request.QueryString["todate"]);
                    zonetxt.Value = Convert.ToString(Request.QueryString["zone"]);
                    entitycodetxt.Value = Convert.ToString(Request.QueryString["entitycode"]);
                    claimtypetxt.Value = Convert.ToString(Request.QueryString["claimtype"]);
                    hospnametxt.Value = Convert.ToString(Request.QueryString["hospname"]);
                    villagetxt.Value = Convert.ToString(Request.QueryString["village"]);
                    familytypetxt.Value = Convert.ToString(Request.QueryString["familytype"]);
                    specialclaimtypetxt.Value = Convert.ToString(Request.QueryString["specialclaimtype"]);
                    string cachekey = "ClaimMISReImbBGraph_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        dt = (DataTable)Cache[cachekey];
                    }
                    string temp = "";
                    string temp1 = "";
                    string temp2 = "";
                    char[] ch = new char[] { '|' };
                    if (dt.Rows.Count > 0)
                    {
                        Label1.Text = Convert.ToString(Request.QueryString["msg"]);
                        foreach (DataRow dr in dt.Rows)
                        {
                            temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                            temp2 = temp2 + "|" + temp;
                            temp1 = temp1 + "|" + dr[2].ToString();
                        }

                        ViewState["my"] = temp2.Trim(ch);
                        ViewState["value"] = temp1.Trim(ch);
                    }
                    else
                    {
                        Label1.Text = Convert.ToString(Request.QueryString["msg"]) + "<br> There is No Bar Graph to Display !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Label1.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Label1.Text = "There seems to be an Exception. !!" + ex.Message;
        }
    }
      
}
