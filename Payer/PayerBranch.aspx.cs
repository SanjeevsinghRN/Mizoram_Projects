using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PayerBranch : System.Web.UI.Page
{
    #region Private Field
    PayerBranchBAL branchBAL = null;
   // PAYER_BRANCHMANAGE branch = new PAYER_BRANCHMANAGE();
    int CacheExp = 5;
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
                ObjectDataSource1.TypeName = "PayerBranchInbox";
                GridBranch.DataSourceID = "ObjectDataSource1";

                string sessmsg = Convert.ToString(Session["msg"]).Trim();
                if (sessmsg.Length > 3)
                {
                    Lblmsg.Text = sessmsg;
                    string cachekey = "PayerBranch_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                }
                Session["msg"] = "";
               
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string searchstr = Textsearch.Text.Trim();
        try
        {
            if (searchstr.Length > 2)
            {
               
                FillBrachDetails();
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHOD
    private void FillBrachDetails()
    {
        branchBAL = new PayerBranchBAL();
        string searchstr = Textsearch.Text.Trim().ToUpper();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable branchdt = null;
        try
        {
             branchdt = new DataTable();
             branchdt = branchBAL.FillBranchInbox(searchstr, entitycode);
             string cachekey = "PayerBranch_" + Session.SessionID;
            Cache.Insert(cachekey, branchdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));       
            if (branchdt.Rows.Count < 1)
            {
               
                Lblmsg.Text = "There Is No Item To Show !!";
            }
        }
        finally
        {
            if(branchdt != null) branchdt.Dispose();
            branchBAL = null;
        }

    }
    #endregion
}
