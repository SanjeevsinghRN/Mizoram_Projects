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

public partial class Payer_PackageInvestigationMap : System.Web.UI.Page
{
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    PackageInvestigationMapBAL objPackageInvestigationMapBAL = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                TxtPkg.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtPkg.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtPkg.Attributes.Add("onBlur", "javascript:ValidatePackagename();");

                TxtPreOP.Attributes.Add("onfocus", "javascript:SetContextKey1('onload');");
                TxtPreOP.Attributes.Add("onkeyup", "javascript:ValidatePackageAval1();");
                TxtPreOP.Attributes.Add("onBlur", "javascript:ValidatePackagename1();");


                TxtPostOP.Attributes.Add("onfocus", "javascript:SetContextKey2('onload');");
                TxtPostOP.Attributes.Add("onkeyup", "javascript:ValidatePackageAval2();");
                TxtPostOP.Attributes.Add("onBlur", "javascript:ValidatePackagename2();");
                Lblmsg.Text = "";
                Server.ScriptTimeout = 1000; //HTTP run-time out is 10 minutes. 
                if (!IsPostBack)
                {
                    btnRemove.Visible = true;
                    LoadTPA();
                }
            }
            hospcodetxt.Value = ddlTPA.SelectedItem.Value;

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
           Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnBUlkUpload_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PackageInvestigationMapBulkUpload.aspx");
        }
        catch (HttpException ex)
        {
           Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
           Lblmsg.Text = ex.ToString();
        }
    }

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        if (validation())
        {
            objPackageInvestigationMapBAL = new PackageInvestigationMapBAL();
            string[] str = new string[1];
            String[] strpkg = new string[1];
            string procCode = "";
            string procName = "";
            string PreOP = "";
            string PostOP = "";
            string Entitycode = "";
            string userid = Convert.ToString(Session["userid"]);
            DataTable packavailable = null;
            try
            {
                packavailable = new DataTable();
                str = TxtPkg.Text.Trim().Split(':');
                strpkg = TxtPkg.Text.Trim().Split('-');
                procCode = str[0].ToString();
                procName = strpkg[1].ToString();
                PreOP = TxtHidRebind.Value.Trim();
                PostOP = CPTHidden.Value.Trim();
                if (TxtHidRebind.Value.Length > 0)
                {
                    PreOP = TxtHidRebind.Value.Trim();
                }
                else
                {
                    PreOP = Convert.ToString(DBNull.Value);
                }
                if (CPTHidden.Value.Length > 0)
                {
                    PostOP = CPTHidden.Value.Trim();
                }
                else
                {
                    PostOP = Convert.ToString(DBNull.Value);
                }
                if (ddlTPA.SelectedIndex > 0)
                {
                    Entitycode = ddlTPA.SelectedItem.Value;
                }
                packavailable = objPackageInvestigationMapBAL.getpackagedetails(procCode, Entitycode, PreOP, PostOP);
                if (packavailable.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Pre Operative and Post Operative for the Procedure has already been created!!');", true);
                }
                else
                {
                    objPackageInvestigationMapBAL.InsertpkgDetails(procCode,procName, PreOP, PostOP, Entitycode, userid);
                    Lblmsg.Text = " Procedure " + TxtPkg.Text + " Has been Sucessfully Updated to " + Entitycode;
                }
                
                string cachkey = "PKGInvestigation" + Entitycode;
                Cache.Remove(cachkey);
                LoadGV();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                TxtHidRebind.Value = "";
                CPTHidden.Value = "";
                TxtPkg.Text = string.Empty;
                TxtPreOP.Text = string.Empty;
                TxtPostOP.Text = string.Empty;
                ddlTPA.SelectedIndex = 0;
            }
        }
    }

    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            LoadGV();
        }
        catch (HttpException ex)
        {
           Lblmsg.Text = "There seems to be an HTTP exception";
        }
        catch (Exception ex)
        {
          Lblmsg.Text = "There seems to be an Exception.Please inform IT team!!";
        }
    }

    protected void btnRemove_Click(object sender, EventArgs e)
    {
        string Entitycode = "";
        objPackageInvestigationMapBAL = new PackageInvestigationMapBAL();
        try
        {
            //if (hdnConfirm.Value == "true")
            //{
            //    if (ddlTPA.SelectedIndex > 0)
            //    {
            //        Entitycode = ddlTPA.SelectedItem.Value;
            //        objPackageInvestigationMapBAL.DeletepkgDetails(Entitycode);
            //        Lblmsg.Text = " Procedures Has been Sucessfully Deleted to " + Entitycode;
            //        string cachkey = "PKGInvestigation" + Entitycode;
            //        Cache.Remove(cachkey);
            //        LoadGV();
            //    }
            //}
            for (int i = 0; i < GridAff.Rows.Count; i++)
            {
                string mapid = "";
                GridViewRow row = GridAff.Rows[i];
                Entitycode = ddlTPA.SelectedItem.Value;
                if (row.RowType == DataControlRowType.DataRow)
                {
                    mapid = GridAff.DataKeys[i].Value.ToString();
                    if (((CheckBox)GridAff.Rows[i].FindControl("chkSelect1")).Checked)
                    {
                        objPackageInvestigationMapBAL.DeletepkgDetails(Entitycode,mapid);
                        
                    }
                }
            }
            LoadGV();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {

        }
    }

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = ddlTPA.SelectedItem.Value;
            string cachkey = "PKGInvestigation" + entitycode;
            if (Cache[cachkey] == null)
            {
                LoadGV();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GridAff.PageIndex = e.NewPageIndex;
            GridAff.DataSource = dt;
            GridAff.DataBind();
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


    private void LoadTPA()
    {
        if (Application["AllTPA"] == null)
        {
            Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
        }
        DataTable zonedt = (DataTable)Application["AllTPA"];
        ddlTPA.DataSource = zonedt;
        ddlTPA.DataTextField = Convert.ToString(zonedt.Columns[1]);
        ddlTPA.DataValueField = Convert.ToString(zonedt.Columns[0]);
        ddlTPA.DataBind();
        ddlTPA.Items.Insert(0, "Select Payer");
        ddlTPA.Items[0].Value = "0";    
    }

    private void LoadGV()
    {
        string entitycode = ddlTPA.SelectedItem.Value;
        DataTable Dt = null;
        objPackageInvestigationMapBAL = new PackageInvestigationMapBAL();
        try
        {
            Dt = new DataTable();
            Dt = objPackageInvestigationMapBAL.GetDetails(entitycode);            
            string cachkey = "PKGInvestigation" + entitycode;
            Cache.Insert(cachkey, Dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Dt.Rows.Count > 0)
            {
                GridAff.DataSource = Dt;
                GridAff.DataBind();
            }
            else
            {
                GridAff.DataSource = null;
                GridAff.DataBind();
                Lblmsg.Text = "There is No Item to Show !!";
            }
        }
        finally
        {
            objPackageInvestigationMapBAL = null;
            Dt.Dispose(); 
        }
    }

    private bool validation()
    {
        if(ddlTPA.SelectedIndex==0)
        {
            Lblmsg.Text ="Please select TPA!!!";
            return false;
        }
        if (TxtPkg.Text.Length < 3)
        {
            Lblmsg.Text = "Please select a Package!!!";
            return false;
        }
        if((TxtHidRebind.Value == null) || (CPTHidden.Value == null))
        {
            Lblmsg.Text ="Please enter Pre Operative or Post Operative Investigation !!!";
            return false;
        }
        return true;
    }

}
