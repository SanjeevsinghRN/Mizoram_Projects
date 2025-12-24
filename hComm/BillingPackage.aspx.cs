using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class hComm_BillingPackage : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    double cacheExp = 5;
    PackageBAL objPackageBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "hCommBillPackage";
                GVBillPackage.DataSourceID = "ObjectDataSource1";

                LblMessage.Text = "";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]).Trim();
                    string userid = Convert.ToString(Session["userid"]).Trim();
                    string[] items = new string[0];
                    if (userrole.Contains("Group"))
                    {
                        TrZone.Visible = true;
                        DdlZone.Items.AddRange(objHelperBAL.GetMetroCity());
                        DdlZone.Items.Insert(0, "Select Zone");
                        DdlHosp.Enabled = false;
                    }
                    else if ((userrole.Contains("Region")) || (userrole.Contains("Zone")))
                    {
                        TrZone.Visible = true;
                        string cachkey = "UserZoneAff";
                        if (Cache[cachkey] == null)
                        {
                            CreateUserZonCache();
                        }
                        if (Cache[cachkey] != null)
                        {
                            DataTable globalDataTable = (DataTable)Cache[cachkey];
                            foreach (DataRow zonerow in globalDataTable.Rows)
                            {
                                if (zonerow["USERID"].ToString().Trim().Equals(userid))
                                {
                                    items = zonerow["CITY"].ToString().Split('|');
                                    for (int j = 0; j < items.Length; j++)
                                    {
                                        DdlZone.Items.Insert(j, items[j].Trim());
                                    }
                                    break;
                                }
                            }
                        }
                        if (userrole.Contains("Region"))
                        {
                            DdlZone.Items.Insert(0, "Select Zone");
                            DdlHosp.Enabled = false;
                        }
                        else
                        {
                            Session.Add("GroupZone", DdlZone.SelectedItem.Text.Trim());
                            FillHospcode();
                        }
                    }
                    else
                    {
                        TrZone.Visible = false;
                    }

                    if (!(userrole.Contains("Group") || userrole.Contains("Region") || userrole.Contains("Zone")))
                    {
                        FillBillPackage();
                    }
                    else
                    {
                        a_newbranch.Visible = false;
                        bool flag = true;

                        if (Session["GroupZone"] != null)
                        {
                            string zone = Convert.ToString(Session["GroupZone"]).Trim();
                            if (DdlZone.Items.FindByText(zone) != null)
                            {
                                DdlZone.Items.FindByText(zone).Selected = true;
                                DdlHosp.Enabled = true;
                                FillHospcode();

                                if (Session["GroupHospital"] != null)
                                {
                                    string hospCode = Convert.ToString(Session["GroupHospital"]).Trim();
                                    if (DdlHosp.Items.FindByValue(hospCode) != null)
                                    {
                                        DdlHosp.Items.FindByValue(hospCode).Selected = true;

                                        if (DdlHosp.SelectedIndex > 0)
                                        {
                                            FillBillPackage();
                                            flag = false;
                                        }
                                        else
                                        {
                                            LblMessage.Text = "Please Select Provider !!";
                                        }
                                    }
                                }
                            }
                        }

                        if (flag)
                        {
                            string cacheKey = "hCommBillPkg_" + Session.SessionID;
                            Cache.Remove(cacheKey);
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSearch_OnClick(object sender, EventArgs e)
    {
        try
        {
            if (Textsearch.Text.Trim().Length > 2)
            {
                FillBillPackage();
            }
            else
            {
                LblMessage.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }

        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVBillPackage_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cacheKey = "hCommBillPkg_" + Session.SessionID;
            if (Cache[cacheKey] == null)
            {
                FillBillPackage();
            }
            GVBillPackage.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void DdlHosp_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlHosp.SelectedIndex > 0)
            {
                FillBillPackage();
            }
            else
            {
                LblMessage.Text = "Please Select Provider !!";
                string cacheKey = "hCommBillPkg_" + Session.SessionID;
                Cache.Remove(cacheKey);
            }
            Session.Add("GroupHospital", DdlHosp.SelectedValue.Trim());
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void DdlZone_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlZone.SelectedIndex > 0)
            {
                DdlHosp.Enabled = true;

            }
            else
            {
                DdlHosp.Enabled = false;
            }

            Session.Add("GroupZone", DdlZone.SelectedItem.Text.Trim());
            FillHospcode();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillBillPackage()
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            string userrole = Convert.ToString(Session["userrole"]);
            string entityCode = "";
            if ((userrole.Contains("Group")) || (userrole.Contains("Region")) || (userrole.Contains("Zone")))
            {
                if (DdlHosp.SelectedIndex > 0)
                {
                    entityCode = DdlHosp.SelectedValue.Trim();
                }
                else
                {
                    LblMessage.Text = "Please Select Provider !!";
                    return;
                }
            }
            else
            {
                entityCode = Convert.ToString(Session["entitycode"]);
            }

            string searchStr = Textsearch.Text.Trim().ToLower();
            bool flag = false;
            long fees;

            if (searchStr.Length > 2)
            {
                if (Int64.TryParse(searchStr, out fees))
                {
                    flag = true;
                }
            }
            dt = new DataTable();
            dt = objPackageBAL.hCommFillBillPackageTPA(searchStr, flag, entityCode);
            string cacheKey = "hCommBillPkg_" + Session.SessionID;
            Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));

            if (dt.Rows.Count < 1)
            {
                LblMessage.Text = "There Is No Item To Show !!";
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
 
    private void CreateUserZonCache()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPackageBAL = new PackageBAL();
            dt = objPackageBAL.CreateUserZonCache();
            string cachkey = "UserZoneAff";
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    private void FillHospcode()
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            string loc = DdlZone.SelectedItem.Text.ToLower();
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();
            string query = "";
            dt = new DataTable();
            dt = objPackageBAL.FillHospcode(entitytype, entitycode, loc);
            DdlHosp.DataSource = dt;
            DdlHosp.DataTextField = Convert.ToString(dt.Columns[1]);
            DdlHosp.DataValueField = Convert.ToString(dt.Columns[2]);
            DdlHosp.DataBind();
            DdlHosp.Items.Insert(0, "Select Provider");
        }
        catch (Exception ex)
        {
            objPackageBAL = null;
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    #endregion
}
