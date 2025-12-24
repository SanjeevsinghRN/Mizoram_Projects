/*'**************************************************************************************************
'   File Name			: BillingPackageTPA.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Billing Package For TPA
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 09/05/2011           Rex                     Added 3 more Filter for search and two more columns in Gridview

' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class hComm_BillingPackage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackageBAL objPackageBAL = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    RoomTypeMasterBAL objRoomTypeMasterBAL = null;
    double cacheExp = 5;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        DataTable dt = null;
        objHelperBAL = new HelperBAL();
        objRoomTypeMasterBAL = new RoomTypeMasterBAL();
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "hCommBillPackTPA";
                GVBillPackage.DataSourceID = "ObjectDataSource1";

                LblMessage.Text = "";

                if (!IsPostBack)
                {
                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        LblMessage.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                    }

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
                            globalDataTable = (DataTable)Cache[cachkey];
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
                    if (!(userrole.Contains("Admin") || userrole.Contains("Package") || userrole.Contains("Power") || userrole.Contains("Finance")))
                    {
                        a_newbranch.Visible = false;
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
                            string cacheKey = "hCommBillPkgTPA_" + Session.SessionID;
                            Cache.Remove(cacheKey);
                        }
                    }
                    string entitycode = Convert.ToString(Session["entitycode"]).Trim();
                    string Cachekey2 = entitycode + "_RoomtypeMaster";
                    if (Cache[Cachekey2] == null)
                    {
                        objRoomTypeMasterBAL.CreateRoomTypeMasterCache(entitycode);
                    }
                    dt = (DataTable)Cache[Cachekey2];
                    if (dt != null)
                    {
                        DdlRoomType.DataSource = dt;
                        DdlRoomType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlRoomType.DataTextField = Convert.ToString(dt.Columns[0]);
                        DdlRoomType.DataBind();
                    }
                    DdlRoomType.Items.Insert(0, "Select Room Type");
                    DdlRoomType.Items[0].Value = "0";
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
        finally
        {
            objHelperBAL = null;
            if (dt != null)
                dt.Dispose();
            if (globalDataTable != null)
                globalDataTable.Dispose();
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
            string cacheKey = "hCommBillPkgTPA_" + Session.SessionID;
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
                string cacheKey = "hCommBillPkgTPA_" + Session.SessionID;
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

    protected void txtTpa_OnTextChanged(object sender, EventArgs e)
    {

        try
        {
            if (ValidateTPAName(txtTpa.Text.Trim()))
            {
                FillBillPackage();
            }
            else
            {
                LblMessage.Text = "Please Enter Valid Payer/TPA";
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

    protected void txtInsurComp_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ValidateInsComp(txtInsurComp.Text.Trim()))
            {
                FillBillPackage();
            }
            else
            {
                LblMessage.Text = "Please Enter Valid Insurance Company";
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

    protected void DdlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBillPackage();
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
        string searchStr = Textsearch.Text.Trim().ToLower();
        string userrole = "";
        try
        {
            userrole = Convert.ToString(Session["userrole"]);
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

            searchStr = Textsearch.Text.Trim().ToLower();
            bool flag = false;
            long fees;

            if (searchStr.Length > 2)
            {
                if (Int64.TryParse(searchStr, out fees))
                {
                    flag = true;
                }
            }

            int RoomTypeSelected = 0;
            RoomTypeSelected = DdlRoomType.SelectedIndex;
            string cacheKey = "hCommBillPkgTPA_" + Session.SessionID;
            dt = objPackageBAL.FillBillPackage(entityCode, HidTpaCode.Value.Trim(), HidInsCode.Value.Trim(), DdlRoomType.SelectedValue, searchStr, RoomTypeSelected);
            Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void CreateUserZonCache()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPackageBAL.CreateUserZonCache();
            string cachkey = "UserZoneAff";
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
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
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    public bool ValidateInsComp(String CorpName)
    {
        objNewEntityBAL = new NewEntityBAL();
        bool validate = false;
        try
        {
            if (CorpName != "")
            {
                if (HttpContext.Current.Application["AllInsuranceCompany"] == null)
                {
                    HttpContext.Current.Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
                }
                DataTable dt = (DataTable)HttpContext.Current.Application["AllInsuranceCompany"];
                string strSearchkey = "ENTITYNAME = '" + CorpName + "'";
                DataRow[] dr1 = dt.Select(strSearchkey);
                if (dr1.Length > 0)
                {
                    validate = true;
                }
            }
            else
            {
                HidInsCode.Value = "";
                validate = true;
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objNewEntityBAL = null;
        }
        return validate;
    }

    public bool ValidateTPAName(String TPAName)
    {
        bool validate = false;
        objPackageBAL = new PackageBAL();
        try
        {
            if (TPAName != "")
            {
                string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
                string cacheKey = entitycode + "_AFF";
                if (HttpRuntime.Cache[cacheKey] == null)
                {
                    objPackageBAL.CreateHospAffPayerCache(entitycode);
                }
                DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
                string strSearchkey = "TPANAME = '" + TPAName + "'";
                DataRow[] dr1 = dt.Select(strSearchkey);
                if (dr1.Length > 0)
                {
                    validate = true;
                }
            }
            else
            {
                HidTpaCode.Value = "";
                validate = true;
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            objPackageBAL = null;
        }
        return validate;
    }
    #endregion
}
