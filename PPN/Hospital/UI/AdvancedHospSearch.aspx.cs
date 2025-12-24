using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class PPN_Hospital_UI_AdvancedHospSearch : System.Web.UI.Page
{
    #region PRIVATE VARIABLE
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    ClaimsBAL objCliamsBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    int CacheExp = 5;
    #endregion

    #region PRIVATE METHOD
    public void FillSearchGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string username = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
            string refno = RefNoTB.Text.Trim().ToUpper();
            string calender1 = txtFromDate.Value.Trim();
            string calender2 = txtToDate.Value.Trim();
            string calender3 = txtExpectedDateSurgery.Value.Trim();
            string package = TxtPackage.Text.Trim();
            string tpacode = "";
            string status = "";
            string tablename = Session["getview"].ToString();
            string Cachekey = "HOSPASearch_" + Session.SessionID;
            globalDataTable = new DataTable();
            if (TpaDDL.SelectedIndex > 0)
            {
                tpacode = TpaDDL.SelectedItem.Value;
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                objCliamsBAL = new ClaimsBAL();
                //globalDataTable = objCliamsBAL.FillHospitalSearchGridView(tpacode, tablename, status, username, refno, calender1, calender2,calender3,package);
                globalDataTable = objCliamsBAL.FillHospitalAdvanceSearch(tpacode, tablename, status, username, refno, calender1, calender2,calender3,package);
            }
            else
            {
                objPreAuthBAL = new PreAuthBAL();
                //globalDataTable = objPreAuthBAL.FillHospitalSearchGridView(tpacode, tablename, status, username, refno, calender1, calender2,calender3,package);
                globalDataTable = objPreAuthBAL.FillHospitalSearchGridView(tpacode, tablename, status, username, refno, calender1, calender2,calender3,package);
            }
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 1)
            {
                msgLB.Text = "There is no Item to Show !!";
            }
            else
            {
                msgLB.Text = "Search Results for given input and selected options!!";
            }
        }
        catch (Exception ex)
        {
            msgLB.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    #endregion

    #region  EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable getAffTPAdT = null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                msgLB.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HospSearch";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                TxtPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtPackage.Attributes.Add("onpaste", "JavaScript:return false;");
                if (!IsPostBack)
                {
                    hospcodetxt.Value = Convert.ToString(Session["entitycode"]);
                    objHelperBAL = new HelperBAL();
                    TxtPname.Attributes.Add("OnKeyPress", "JavaScript:return charactervalidate(event);");
                    TxtPname.Attributes.Add("onpaste", "JavaScript:return false;");
                    RefNoTB.Attributes.Add("OnKeyPress", "JavaScript:return numcharvalidate(event);");
                    RefNoTB.Attributes.Add("onpaste", "JavaScript:return false;");
                    string entitycode = Session["entitycode"].ToString();
                    string keyEntityCodeCahe = entitycode + "_AFF";
                    if (Cache[keyEntityCodeCahe] == null)
                    {
                        objNewEntityBAL = new NewEntityBAL();
                        getAffTPAdT = objNewEntityBAL.GetPayerTPAAff2(entitycode);
                        Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                    }
                    getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
                    TpaDDL.DataSource = getAffTPAdT;
                    TpaDDL.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
                    TpaDDL.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
                    TpaDDL.DataBind();
                    TpaDDL.Items.Insert(0, "  All ");
                    ListItem[] status = objHelperBAL.GetTpastatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    status = objHelperBAL.GetHospitalStatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    statusDDL.Items.Insert(0, "All status");
                }
            }
        }
        catch (HttpException ex)
        {
            msgLB.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            msgLB.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    protected void AdvSearchBTN_Click(object sender, EventArgs e)
    {
        try
        {
            string userName = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
            string refno = RefNoTB.Text.Trim().ToUpper();
            if ((userName.Length >= 3) || (refno.Length >= 3))
            {
                FillSearchGridView();
            }
            else
            {
                msgLB.Text = " Please Enter Search input of atleast 3 Character !!";
            }
        }
        catch (HttpException ex)
        {
             msgLB.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
             msgLB.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HOSPASearch_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillSearchGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
             msgLB.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
             msgLB.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        HyperLink link = null;
        Control ctr = null;
        try
        {
            if ((e.Row != null) && (e.Row.RowType == DataControlRowType.DataRow))
            {
                ctr = e.Row.Cells[0].Controls[0];
                link = (HyperLink)ctr;
                string refno = link.Text;
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    link.NavigateUrl = "ClaimsRedirect.aspx?refno=" + refno;
                }
                else
                {
                    link.NavigateUrl = "HospitalTPAResponse.aspx?refno=" + refno;
                }
            }
        }
        catch (HttpException ex)
        {
             msgLB.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
             msgLB.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion
  
}
