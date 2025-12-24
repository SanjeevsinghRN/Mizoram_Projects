/*'**************************************************************************************************
'   File Name			: PackagePayerProviderMapper.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Payer ,Provider Package Mapping
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 16/05/2011           Rex                     Payer ,Provider Package Mapping

' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_PackagePayerProviderMapper : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackageBAL objPackageBAL = null;
    int cachexp = 10;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                TxtPkg.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Manager") || userRole.Contains("CMO") || userRole.Contains("Head"))
                    {

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    protected void GridAff_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string cachkey = "PAYERPKGANDPROVIDERPKG_Aff" + Session.SessionID; ;
            if (Cache[cachkey] == null)
            {
                FillPKG();
            }
            string payercode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PAYERCODE"]);
            string payerpkg = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PAYERPKGCODE"]);
            string providerpkg = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PROVIDERPKGCODE"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPackageBAL.DeletePAYERPROVIDERPKGMAPPING(entitycode, payercode, payerpkg, providerpkg);
            Lblmsg.Text = "Payer Package,Provider Package Mapping has been deleted!!";
            FillPKG();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            objPackageBAL = null;
        }
    }
    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
                string pkgname = e.Row.Cells[1].Text.Trim().Replace("&amp;", "&");
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the record for Payer Package Name  " + pkgname + "  ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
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
            GridAff.PageIndex = e.NewPageIndex;
            string PKGcode = HidPkg.Value.Trim();
            string cachkey = "PAYERPKGANDPROVIDERPKG_Aff" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillPKG();
            }
            else
            {
                DataTable dt = null;
                dt = (DataTable)Cache[cachkey];
                GridAff.DataSource = dt;
                GridAff.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    protected void TxtPayer_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ValidateTPAName(TxtPayer.Text.Trim()))
            {
                if (CheckPackageTemp())
                {
                    FillPKG();
                }
                else
                {
                    GridAff.DataSource = null;
                    GridAff.DataBind();
                    Lblmsg.Text = "For This Payer Package Template is not Exists !! So We Can not do Mapping !!";
                }
            }
            else
            {
                GridAff.DataSource = null;
                GridAff.DataBind();
                Lblmsg.Text = "Please Enter Valid Payer/TPA";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnImport_Click2(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            if (FinalValidation())
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string payercode = HidPayerId.Value.Trim();
                string payerpkg = HidPkg.Value.Trim();
                string providerpkg = HidPkghosp.Value.Trim();
                objPackageBAL.UpdatePAYERPROVIDERPKGMAPPING(entitycode,payercode,payerpkg,providerpkg);
                Lblmsg.Text = "Payer Package,Provider Package Mapping has been Created !!";
                FillPKG();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            ClearTxtFields();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillPKG()
    {
        objPackageBAL = new PackageBAL();
        DataTable columnDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string PAYERCODE = HidPayerId.Value.Trim();
            columnDt = new DataTable();
            columnDt = objPackageBAL.FillPKG(entitycode, PAYERCODE); 
            GridAff.DataSource = columnDt;
            GridAff.DataBind();
            string cachkey = "PAYERPKGANDPROVIDERPKG_Aff" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));

            if (columnDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (columnDt!=null)
            columnDt.Dispose();
        }
    }
    private bool FinalValidation()
    {
        try
        {
            string payercode = HidPayerId.Value.Trim();
            string payerpkg = HidPkg.Value.Trim();
            string providerpkg = HidPkghosp.Value.Trim();
            string cachkey = "PAYERPKGANDPROVIDERPKG_Aff" + Session.SessionID;
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (Cache[cachkey] == null)
            {
                FillPKG();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            if (payercode.Length < 2)
            {
                Lblmsg.Text = "Please Enter Valid Payer Name !!";
                return false;
            }
            else if (payerpkg.Length < 2)
            {
                Lblmsg.Text = "Please Enter Payer Package !!";
                return false;
            }
            else if (providerpkg.Length < 2)
            {
                Lblmsg.Text = "Please Enter Provider Package !!";
                return false;
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if ((Convert.ToString(dr["ENTITYCODE"]) == entitycode) && (Convert.ToString(dr["PAYERCODE"]) == payercode) && (Convert.ToString(dr["PAYERPKGCODE"]) == payerpkg) && (Convert.ToString(dr["PROVIDERPKGCODE"]) == providerpkg))
                    {
                        Lblmsg.Text = "Payer Package,Provider Package Mapping already Added  !!";
                        return false;
                    }
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    private bool CheckPackageTemp()
    {
        try
        {
            bool valid = false;
            string payercode = HidPayerId.Value.Trim();
            string cachekey = payercode + "_PackageCodes";
            if (HttpRuntime.Cache[cachekey] == null)
            {
                PowerUser.GetCPTorPackagecode(payercode);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
            if (dt.Rows.Count > 1)
            {
                valid = true;
            }
            return valid;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    private bool ValidateTPAName(String TPAName)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            bool validate = false;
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
                HidPayerId.Value = "";
                validate = true;
            }
            return validate;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    private void ClearTxtFields()
    {
        try
        {
            TxtPkg.Text = "";
            HidPkg.Value = "";
            TxtPkghosp.Text = "";
            HidPkghosp.Value = "";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

}
