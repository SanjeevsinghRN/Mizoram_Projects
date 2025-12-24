using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_ICDCodesPCSAff : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    PackageBAL objPackageBAL = new PackageBAL();
    int cachexp = 10;
    #endregion

    #region EVENT FUNCTIONS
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
                TxtPkg.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtPkg.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtPkg.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtCPT1.Attributes.Add("onkeyup", "javascript:ValidatePackageAval2();");
                TxtCPT1.Attributes.Add("onBlur", "javascript:ValidatePackagename2();");
                TxtICD1.Attributes.Add("onkeyup", "javascript:ValidatePackageAval1();");
                TxtICD1.Attributes.Add("onBlur", "javascript:ValidatePackagename1();");

                if (!IsPostBack)
                {
                    hospcodetxt.Value = Convert.ToString(Session["entitycode"]);

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Manager") || userRole.Contains("CMO") || userRole.Contains("Head"))
                    {

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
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

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            if (FinalValidation())
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string PKGcode = HidPkg.Value.Trim();
                string ICDcode = TxtHidRebind.Value.Trim();
                string pcscode = CPTHidden.Value.Trim();
                objPackageBAL.UpdateProviderPackage(entitycode, PKGcode, ICDcode, pcscode);
                Lblmsg.Text = "Package,ICD 10 Codes and PCS Codes Affiliation has been Created !!";
                FillPKGIC10PCS();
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
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearTxtFields();", true);
    }

    protected void GridAff_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string cachkey = "PROVPKGANDICDCPT_Aff" + Session.SessionID; ;
            if (Cache[cachkey] == null)
            {
                FillPKGIC10PCS();
            }
            string PKGcode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PKGCODE"]);
            string icdcode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["ICDCODE"]);
            string cptcode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PCSCODE"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPackageBAL.DeletePKGANDICDMAPPING(entitycode, PKGcode, icdcode, cptcode);
            Lblmsg.Text = "Package,ICD 10 Codes and PCS Codes Affiliation has been deleted!!";
            FillPKGIC10PCS();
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

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[4].Controls[0];
                string pkgname = e.Row.Cells[0].Text.Trim().Replace("&amp;", "&");
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the record for Package Name  " + pkgname + "  ?');");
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

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridAff.PageIndex = e.NewPageIndex;
            string cachkey = "PROVPKGANDICDCPT_Aff" + Session.SessionID; ;
            if (Cache[cachkey] == null)
            {
                FillPKGIC10PCS();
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
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void TxtPkg_TextChanged(object sender, EventArgs e)
    {
        try
        {
            FillPKGIC10PCS();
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
    
    #region PRIVATE METHODS
    private void FillPKGIC10PCS()
    {
        objPackageBAL = new PackageBAL();
        DataTable columnDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string PKGcode = HidPkg.Value.Trim();
            columnDt = new DataTable();
            columnDt = objPackageBAL.FillPKGIC10PCS(entitycode, PKGcode);
            GridAff.DataSource = columnDt;
            GridAff.DataBind();
            string cachkey = "PROVPKGANDICDCPT_Aff" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (columnDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!";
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
            string pcscode = CPTHidden.Value.Trim();
            string icdcode = TxtHidRebind.Value.Trim();
            string PKGcode = HidPkg.Value.Trim();
            string cachkey = "PROVPKGANDICDCPT_Aff" + Session.SessionID;
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (Cache[cachkey] == null)
            {
                FillPKGIC10PCS();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            if (PKGcode.Length < 2)
            {
                Lblmsg.Text = "Please Enter Valid Package Name !!";
                return false;
            }
            else if (icdcode.Length < 2)
            {
                Lblmsg.Text = "Please Enter ICD 10 Diagnosis Code !!";
                return false;
            }
            else if (pcscode.Length < 2)
            {
                Lblmsg.Text = "Please Enter ICD 10 PCS Code !!";
                return false;
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if ((Convert.ToString(dr["ENTITYCODE"]) == entitycode) && (Convert.ToString(dr["PKGCODE"]) == PKGcode) && (Convert.ToString(dr["ICDCODE"]) == icdcode) && (Convert.ToString(dr["PCSCODE"]) == pcscode))
                    {
                        Lblmsg.Text = "Package,ICD 10 Codes and PCS code Affiliation already Added  !!";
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
    #endregion
}
