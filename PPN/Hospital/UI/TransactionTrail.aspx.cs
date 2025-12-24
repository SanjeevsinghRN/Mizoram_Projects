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
using System.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;


public partial class UI_Preauthinbox : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    string searchQuery = "";
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    ClaimsBAL objClaimsBAL = null;
    #endregion 

    #region PRIVATE METHOD
    public void getaffTPA()
    {
        DataTable getAffTPAdT = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";
            getAffTPAdT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT=objNewEntityBAL.GetPayerTPAAff2(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "Select TPA");
            ddltpa.Items[0].Value = "0";
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    public void FillClaimsGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string lblmsg = "";
            string query_main = "";
            string datequery = "";
            string username = txtname.Value.ToUpper();
            string entitycode = Session["entitycode"].ToString();
            string tablename = Session["getview"].ToString();
            string tpaname = "";
            bool issearch = false;
            if (Convert.ToString(ViewState["issearch"]).Equals("true"))
            {
                if (username.Contains("'"))
                {
                    username = username.Replace("'", "''");
                }
                if (username.Length > 2)
                {
                    issearch = true;
                }
                if (ddltpa.SelectedIndex > 0)
                {
                    issearch = true;
                    tpaname = ddltpa.SelectedItem.Value.Trim();
                }
            }
            globalDataTable = new DataTable();
            if (Convert.ToString(ViewState["btntype"]).Equals("c"))
            {
                lblmsg = "Claims";
                objClaimsBAL = new ClaimsBAL();
                globalDataTable = objClaimsBAL.FillHOSPClaimsGridView(entitycode, tablename, username, tpaname, issearch);
            }
            else
            {
                objPreAuthBAL = new PreAuthBAL();
                lblmsg = "PreAuth";
                globalDataTable = objPreAuthBAL.FillHOSPClaimsGridView(entitycode, tablename, username, tpaname, issearch);
            }
            string Cachekey = "HOSPTT_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.DataSource = globalDataTable;
            dgrdsearch.DataBind();
            lbltotal.Text = lblmsg;
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }    
    #endregion

    #region EVENT FUNCTION
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            if (!IsPostBack)
            {
                ViewState["searchQuery"] = "";
                FillClaimsGridView();
                getaffTPA();
            }
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HOSPTT_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            dgrdsearch.DataSource = (DataTable)Cache[Cachekey];
            dgrdsearch.PageIndex = e.NewPageIndex;
            dgrdsearch.DataBind();
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((ddltpa.SelectedIndex > 0) || (txtname.Value.Trim().Length > 2))
            {
                ViewState["issearch"] = "true";
                FillClaimsGridView();
            }
            else
            {
                lbltotal.Text = "Please Either select Hospital or Enter Patient Name !!";
            }
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnPreAuth_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "p";
            ViewState["issearch"] = "false";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnClaims_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "c";
            ViewState["issearch"] = "false";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            lbltotal.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lbltotal.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion
}

