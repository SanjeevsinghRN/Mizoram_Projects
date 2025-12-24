/*'**************************************************************************************************
'   File Name			: PackageICD10Mapping.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PackageICD10Mapping Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 25/04/2011           Shilpa.V                Code quality and to n-tier architectures
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_ICDCodesPCSAff : System.Web.UI.Page
{
    #region PRIVATE FIELD
    int cachexp = 5;
    PackageICD10MappingBAL pBAL = null;
    PKGANDICDMAPPING pkgBO = null;
    #endregion

    #region EVENT METHODS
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
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    
    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            pkgBO = new PKGANDICDMAPPING();
            pkgBO.EntityCode = Convert.ToString(Session["entitycode"]);
            pkgBO.PkgCode = HidPkg.Value.Trim();
            pkgBO.ICDCode = TxtHidRebind.Value.Trim();
            pkgBO.PCSCode = CPTHidden.Value.Trim();

            try
            {
                pBAL = new PackageICD10MappingBAL();
                pBAL.InsertPackage(pkgBO);
                Lblmsg.Text = "Package,ICD 10 Codes and PCS Codes Affiliation has been Created !!";            
                FillPKGIC10PCS();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearTxtFields();", true);
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                pBAL = null;
                pkgBO = null;
            }
        }
    }

    protected void GridAff_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string cachkey = "PKGANDICDCPT_Aff" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillPKGIC10PCS();
            }
            pkgBO = new PKGANDICDMAPPING();
            pkgBO.PkgCode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PKGCODE"]);
            pkgBO.ICDCode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["ICDCODE"]);
            pkgBO.PCSCode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values["PCSCODE"]);
            pkgBO.EntityCode = Convert.ToString(Session["entitycode"]);


            pBAL = new PackageICD10MappingBAL();
            pBAL.DeletePackage(pkgBO);
            Lblmsg.Text = "Package,ICD 10 Codes and PCS Codes Affiliation has been deleted!!";
            FillPKGIC10PCS();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            pBAL = null;
            pkgBO = null;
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
            Lblmsg.Text = "There seems to be Network Problem !!";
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
            string PKGcode = HidPkg.Value.Trim();
            string cachkey = "PKGANDICDCPT_Aff" + Session.SessionID; ;
            if (Cache[cachkey] == null)
            {
                FillPKGIC10PCS();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GridAff.PageIndex = e.NewPageIndex;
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
    
    protected void TxtPkg_TextChanged(object sender, EventArgs e)
    {
        try
        {
            FillPKGIC10PCS();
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

    #region PRIVATE METHODS
    private void FillPKGIC10PCS()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string PKGcode = HidPkg.Value.Trim();

        DataTable columnDt = null;
        pkgBO = new PKGANDICDMAPPING();
        pBAL = new PackageICD10MappingBAL();
       
        try
        {
            columnDt = new DataTable();
            columnDt = pBAL.FillPKGIC10PCS(entitycode, PKGcode);
            GridAff.DataSource = columnDt;
            GridAff.DataBind();
            string cachkey = "PKGANDICDCPT_Aff" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));

            if (columnDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show !!";
            }
        }
        finally
        {
            pBAL = null;
            columnDt.Dispose();
            pkgBO = null;
         
        }
    }

    private bool FinalValidation()
    {
       
            string pcscode = CPTHidden.Value.Trim();
            string icdcode = TxtHidRebind.Value.Trim();
            string PKGcode = HidPkg.Value.Trim();
            string cachkey = "PKGANDICDCPT_Aff" + Session.SessionID;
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
    #endregion
}
