using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_CorporateInbox : System.Web.UI.Page
{
    #region EVENT METHORDS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "CorporateInbox";
                GridEntity.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        Lblmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                    }

                    string UserRole = Session["userrole"].ToString().Trim();
                    if (!(UserRole.Contains("Power User") || UserRole.Contains("Admin") || UserRole.Contains("Manager")))
                    {
                        a_newbranch.Visible = false;
                    }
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

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string SearchKey = Textsearch.Text.ToUpper().Trim();
            if (SearchKey.Length > 2)
            {
                FillCorprateGV();
            }
            else
            {
                Lblmsg.Text = "Please Enter Search input of atleast 3 Character !!";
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

    #region PRIVATE METHORDS
    private void FillCorprateGV()
    {
        CorporateNewBAL CourpBal = new CorporateNewBAL();
        string EntityType = Convert.ToString(Session["entitytype"]).Trim();
        string EntityCode = Convert.ToString(Session["entitycode"]).Trim();
        string SearchKey = Textsearch.Text.ToUpper().Trim();
        string UserRole = Session["userrole"].ToString().Trim();
        DataTable dt = null;

        if (SearchKey.Contains("'"))
        {
            SearchKey = SearchKey.Replace("'", "''");
        }
        try
        {
            dt = new DataTable();
            dt = CourpBal.FillCorprateGVBal(EntityCode, SearchKey, EntityType, UserRole);
            string Cachkey = Session.SessionID + "_CorporateIbx";
            Cache.Insert(Cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        finally
        {
            if(dt != null) dt.Dispose();
            CourpBal = null;
        }
    }
    #endregion
}
