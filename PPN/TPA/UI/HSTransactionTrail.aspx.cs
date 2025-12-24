using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UI_GenTPAinbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    ClaimsBAL objClaimsBAL = null;
    PreAuthBAL objPreAuthBAL = null;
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
            if (!IsPostBack)
            {
                Page.Form.DefaultButton = this.ImageButton1.UniqueID;
                ViewState["issearch"] = "false";
                FillClaimsGridView();
                getAffHospitalsAndTPAs();
            }
        }
        catch (HttpException ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HSTT_" + Session.SessionID;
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
            lbltotal.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((ddltpa.SelectedIndex > 0) || (txtname.Value.Trim().Length > 2) || (DdlHospital.SelectedIndex > 0))
            {
                ViewState["issearch"] = "true";
                FillClaimsGridView();
            }
            else
            {
                lbltotal.Text = "Please Either select Hospital/TPA or Enter Patient Name !!";
            }
        }
        catch (HttpException ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be an Exception. !!";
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
            lbltotal.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be an Exception. !!";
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
            lbltotal.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lbltotal.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillClaimsGridView()
    {
        DataTable globalDataTable = null;
        objClaimsBAL = new ClaimsBAL();
        objPreAuthBAL = new PreAuthBAL();
        string lblmsg = "";
        try
        {
            string userName = txtname.Value.Trim().ToUpper();
            string hospcode = DdlHospital.SelectedValue.Trim();
            string tpacode = ddltpa.SelectedValue.Trim();
            string Viewsearch = Convert.ToString(ViewState["issearch"]);
            string viewBtnType = Convert.ToString(ViewState["btntype"]);

            globalDataTable = new DataTable();
            if (viewBtnType.Equals("c"))
            {
                lblmsg = "Claims";
                globalDataTable = objClaimsBAL.FillTransactionTrailClaimsGridView(userName, hospcode, tpacode, Viewsearch);
            }
            else
            {
                lblmsg = "Preauth";
                globalDataTable = objPreAuthBAL.FillTransactionTrailGridView(userName, hospcode, tpacode, Viewsearch);
            }

            string Cachekey = "HSTT_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.DataSource = globalDataTable;
            dgrdsearch.DataBind();
            dgrdsearch.AllowSorting = true;
            lbltotal.Text = lblmsg;
            if (globalDataTable.Rows.Count < 1)
            {
                lbltotal.Text = lblmsg + ": There is no Item to Show ";
            }
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
            objClaimsBAL = null;
            objPreAuthBAL = null;
        }
    }

    private void getAffHospitalsAndTPAs()
    {
        DataTable alltpaDT = null;
        DataTable allhospDT = null;
        try
        {
            alltpaDT = (DataTable)Application["AllTPA"];
            ddltpa.DataSource = alltpaDT;
            ddltpa.DataTextField = Convert.ToString(alltpaDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(alltpaDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, new ListItem(" All ", "0"));

            allhospDT = (DataTable)Application["AllHospitals"];
            DdlHospital.DataSource = allhospDT;
            DdlHospital.DataTextField = Convert.ToString(allhospDT.Columns[1]);
            DdlHospital.DataValueField = Convert.ToString(allhospDT.Columns[0]);
            DdlHospital.DataBind();
            DdlHospital.Items.Insert(0, new ListItem(" All ", "0"));
        }
        finally
        {
            if (alltpaDT != null)
            {
                alltpaDT.Dispose();
            }
            if (allhospDT != null)
            {
                allhospDT.Dispose();
            }
        }
    }
    #endregion
}



