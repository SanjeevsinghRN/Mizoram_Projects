using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PayerPolicy : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double CacheExp = 5;
    PolicyBAL objPolicyBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {

                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerPolicyInbox";
                GVPolicy.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    if (Session["msg"] != null)
                    {
                        string message = Convert.ToString(Session["msg"]);
                        if (message.Length > 3)
                        {
                            Lblmsg.Text = message;
                        }
                    }
                    Session["msg"] = "";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void Btnsearch_OnClick(object sender, EventArgs e)
    {
        try
        {
            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                FillPolicyData();
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GVPolicy_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "PayerPolIbx_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPolicyData();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPolicyData()
    {
        DataTable dt = null;
      
        try
        {
            objPolicyBAL = new PolicyBAL();
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]).ToUpper();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string query = "";

            if (entitytype == "T")
            {
                GVPolicy.Columns[1].Visible = true;
            }
            dt = new DataTable();
            dt = objPolicyBAL.FillPolicyData(entitytype, entitycode, searchstr);
            string Cachekey = "PayerPolIbx_" + Session.SessionID;

            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objPolicyBAL = null;
        }
    }
    #endregion
}
