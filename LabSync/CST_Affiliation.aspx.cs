using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ServiceTypeAffiliation : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    CSTAffiliationBAL BAL = new CSTAffiliationBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ClaimServiceTypeData";
                GridAff.DataSourceID = "ObjectDataSource1";

                DataTable EntitynameDT = null;
                if (!IsPostBack)
                {
                    string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string userRole = Convert.ToString(Session["userrole"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (entitytype.Equals("HS"))
                    {
                        if (userRole.Contains("Power User") || userRole.Contains("Super"))
                        {
                            FillPayer();
                            FillProvider();
                        }
                    }
                    else if (entitytype.Equals("H"))
                    {
                        if (userRole.Contains("Power User"))
                        {
                            FillPayer();
                            FillProvider();
                            DDLProvider.Items.FindByValue(entitycode).Selected = true;
                            DDLProvider.Enabled = false;
                            FillPayerProviderAffgrid();
                        }
                    }
                    else if (entitytype.Equals("T"))
                    {
                        if (userRole.Contains("Power User") || userRole.Equals("Master Viewer"))
                        {
                            FillPayer();
                            FillProvider();
                            DDLPayer.Items.FindByValue(entitycode).Selected = true;
                            DDLPayer.Enabled = false;
                            FillPayerAffGrid();
                            if (userRole.Contains("Viewer"))
                            {
                                Savebtn.Visible = false;
                                GridAff.Columns[5].Visible = false;
                            }
                        }
                    }
                    FillServiceType();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void DDLPayer_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("HS"))
            {
                FillPayerAffGrid();
            }
            else if (entitytype.Equals("H"))
            {
                FillProviderAffGrid();
            }
            else if (entitytype.Equals("T"))
            {
                FillPayerAffGrid();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void DDLProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            if (entitytype.Equals("HS"))
            {
                if (DDLPayer.SelectedIndex > 0)
                {
                    FillProviderAffGrid();
                }
                else
                {
                    FillPayerProviderAffgrid();
                }
            }
            else if (entitytype.Equals("H"))
            {
                FillPayerAffGrid();
            }
            else if (entitytype.Equals("T"))
            {
                FillProviderAffGrid();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void Savebtn_Click(object sender, EventArgs e)
    {
        string payercode = DDLPayer.SelectedItem.Value;
        string entitycode = DDLProvider.SelectedItem.Value;
        string claimServiceType = DDLServiceType.SelectedItem.ToString();
        string CST = claimServiceType;
        string userid = Convert.ToString(Session["userid"]);
        DataTable dt = new DataTable();
        try
        {
            if (finalvalidation())
            {
                if (alreadyExistServType())
                {
                    Lblmsg.Text = "Claim Service Type Affiliation already exists.";
                    return;
                }
                else
                {
                    BAL.SaveClaimServiceType(payercode, entitycode, claimServiceType, userid);
                    FillPayerAffGrid();
                    DDLServiceType.SelectedIndex = 0;
                    string Cachekey2 = entitycode + "_" + CST + "_Aff";

                    //if (Cache[Cachekey2] != null)
                    //{
                    dt = BAL.FillPayerProviderServiceTypeAffGrid(entitycode);
                    Cache.Insert(Cachekey2, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                    //}
                    Lblmsg.Text = "Claim Service Type Affiliation Data has been saved successfully.";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.ToString();
        }
        finally
        {
            if (BAL != null)
            {
                BAL = null;
            }
        }
    }

    protected void GridAff_SelectedIndexChanged(object sender, EventArgs e)
    {
        string payercode = "";
        string entitycode = "";
        string claimservicetype = "";
        string CST = "";
        try
        {
            payercode = GridAff.SelectedDataKey["PAYERCODE"].ToString();
            entitycode = GridAff.SelectedDataKey["PROVIDERCODE"].ToString();
            claimservicetype = GridAff.SelectedDataKey["SERVICETYPE"].ToString();

            CST = claimservicetype;
            BAL.DeleteClaimServiceType(payercode, entitycode, claimservicetype);
            FillPayerAffGrid();
            string Cachekey2 = entitycode + "_" + CST + "_Aff";
            if (Cache[Cachekey2] != null)
            {
                Cache.Remove(Cachekey2);
            }

            Lblmsg.Text = "Service Type -" + claimservicetype + " has been Deleted.";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FillPayerAffGrid();
            }
            DataTable dt = (DataTable)Cache[cachekey];
            GridAff.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillPayer()
    {
        DataTable payerdt = null;
        try
        {
            if (Application["AllTPA"] == null)
            {
                Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
            }
            payerdt = (DataTable)Application["AllTPA"];
            if (payerdt.Rows.Count > 0)
            {
                DDLPayer.DataSource = payerdt;
                DDLPayer.DataTextField = Convert.ToString(payerdt.Columns[1]);
                DDLPayer.DataValueField = Convert.ToString(payerdt.Columns[0]);
                DDLPayer.DataBind();
                DDLPayer.Items.Insert(0, "Select");
                DDLPayer.Items[0].Value = "0";
            }
        }
        finally
        {
            if (payerdt != null) payerdt.Dispose();
        }
    }

    private void FillProvider()
    {
        DataTable providerdt = null;
        try
        {
            providerdt = new DataTable();
            providerdt = BAL.GetALLProviders();
            if (providerdt.Rows.Count > 0)
            {
                DDLProvider.DataSource = providerdt;
                DDLProvider.DataTextField = Convert.ToString(providerdt.Columns[1]);
                DDLProvider.DataValueField = Convert.ToString(providerdt.Columns[0]);
                DDLProvider.DataBind();
                DDLProvider.Items.Insert(0, "Select");
                DDLProvider.Items[0].Value = "0";
            }
            else
            {
                DDLProvider.Items.Insert(0, "Select");
                DDLProvider.Items[0].Value = "0";
            }
        }
        finally
        {
            if (providerdt != null) providerdt.Dispose();
        }
    }

    private void FillServiceType()
    {
        string serviceType = "";
        DataTable dt = null;
        try
        {

            serviceType = "CST";
            dt = new DataTable();
            dt = BAL.GetClaimServiceType(serviceType);
            if (dt.Rows.Count > 0)
            {
                DDLServiceType.DataSource = dt;
                DDLServiceType.DataTextField = Convert.ToString(dt.Columns[0]);
                DDLServiceType.DataValueField = Convert.ToString(dt.Columns[1]);
                DDLServiceType.DataBind();
                DDLServiceType.Items.Insert(0, "Select");
                DDLServiceType.Items[0].Value = "0";
            }
            else
            {
                DDLServiceType.Items.Insert(0, "Select");
                DDLServiceType.Items[0].Value = "0";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private bool finalvalidation()
    {
        bool valid = true;
        if (DDLPayer.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Select Payer.";
            valid = false;
        }
        else if (DDLProvider.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Select Provider.";
            valid = false;
        }
        else if (DDLServiceType.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Select Claim Service Type.";
            valid = false;
        }
        return valid;
    }

    private bool alreadyExistServType()
    {
        bool exists = false;
        string payercode = DDLPayer.SelectedItem.Value;
        string entitycode = DDLProvider.SelectedItem.Value;
        string claimServiceType = DDLServiceType.SelectedItem.ToString();
        try
        {
            exists = BAL.alreadyExistServType(payercode, entitycode, claimServiceType);
        }
        finally
        {

        }
        return exists;
    }

    private void FillPayerAffGrid()
    {
        DataTable dt = null;
        string payercode = "";
        string entitycode = "";
        try
        {
            if (DDLPayer.SelectedIndex > 0)
            {
                payercode = DDLPayer.SelectedItem.Value;
                entitycode = DDLPayer.SelectedItem.Value;
                dt = new DataTable();
                dt = BAL.FillPayerServiceTypeAffGrid(payercode);
                string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                dt = (DataTable)Cache[cachekey];
                if (dt == null || dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no item to show";
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillPayerProviderAffgrid()
    {
        DataTable dt = null;
        string payercode = "";
        string entitytcode = "";
        try
        {
            string Cachekey = "CalimServiceTypeData_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            dt = new DataTable();
            if (DDLProvider.SelectedIndex > 0)
            {
                entitytcode = DDLProvider.SelectedItem.Value;
            }
            if (DDLPayer.SelectedIndex > 0)
            {
                payercode = DDLPayer.SelectedItem.Value;
            }
            dt = BAL.FillPayerProviderServiceTypeAffGrid(entitytcode);
            string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no item to show";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillProviderAffGrid()
    {
        DataTable dt = null;
        string payercode = "";
        string entitytcode = "";
        try
        {
            string Cachekey = "CalimServiceTypeData_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            dt = new DataTable();
            if (DDLProvider.SelectedIndex > 0)
            {
                entitytcode = DDLProvider.SelectedItem.Value;
            }
            if (DDLPayer.SelectedIndex > 0)
            {
                payercode = DDLPayer.SelectedItem.Value;
            }
            dt = BAL.FillProviderAffGrid(entitytcode, payercode);
            string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no item to show";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    #endregion

}
