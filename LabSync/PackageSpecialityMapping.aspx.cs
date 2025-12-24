using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_PackageSpecialityMapping : System.Web.UI.Page
{
    #region Private fields
    PackageSpecialityMappingBAL PkgBAL = null;
    NewEntityBAL EntityBAL =null;
    HelperBAL HelpBAL = null;
    PackageBAL objPackageBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event fields
    protected void Page_Load(object sender, EventArgs e)
    {
        EntityBAL = new NewEntityBAL();
        HelpBAL = new HelperBAL();
        objPackageBAL = new PackageBAL();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PackageMapper";
                GridView1.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    DataTable EntitynameDT = new DataTable();

                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = EntityBAL.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];
                    if (EntitynameDT != null)
                    {
                        if (EntitynameDT.Rows.Count > 0)
                        {
                            ddlEntity.DataSource = EntitynameDT;
                            ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                            ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                            ddlEntity.DataBind();
                        }
                    }
                    ddlEntity.Items.Insert(0, "Select");
                    ddlEntity.Items[0].Value = "0";
                    
                    //DdlCategory.Items.AddRange(HelpBAL.GetCategory());
                    //DdlSpeciality.Items.AddRange(HelpBAL.GetSpeciality());

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {

                    }
                    else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin"))
                    {
                        string entitycode = Session["entitycode"].ToString();
                        if (ddlEntity.Items.FindByValue(entitycode) != null)
                        {
                            ddlEntity.ClearSelection();
                            ddlEntity.Items.FindByValue(entitycode).Selected = true;
                            ddlEntity.Enabled = false;
                            FillPkg_SpecialityMapping();
                        }
                        else
                        {
                            Response.Redirect(logoutUrl);
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                    string cachekey = "Pkg_Specilaity_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                }                
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            EntityBAL = null;
        }
    }
        
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string speciality = "";
            if (ddlEntity.SelectedIndex > 0)
            {
                if (DdlCategory.SelectedIndex > 0)
                {
                    //if (DdlSpeciality.SelectedIndex > 0)
                    //{
                        string entitycode = ddlEntity.SelectedValue;
                        string category = DdlCategory.SelectedItem.Text;
                        if (DdlSpeciality.SelectedIndex > 0)
                        {
                            speciality = DdlSpeciality.SelectedItem.Text;
                        }
                        else
                        {
                            speciality = "";
                        }
                        string proc_code = Convert.ToString(ViewState["package_desc"]);
                        string insert_update = GridView1.SelectedDataKey.Values[0].ToString();
                        string package_id = Convert.ToString(ViewState["package_id"]);
                        PkgBAL = new PackageSpecialityMappingBAL();
                        try
                        {
                            if (insert_update.Equals("0"))
                            {

                                //PkgBAL.GetInsertSpeacialityMapping(speciality, category, entitycode, proc_code, "Insert", package_id);
                                PkgBAL.GetInsertSpeacialityMapping(speciality, category, entitycode, proc_code, "Insert");
                            }
                            else
                            {
                                //PkgBAL.GetInsertSpeacialityMapping(speciality, category, entitycode, proc_code, "Update", package_id);
                                PkgBAL.GetInsertSpeacialityMapping(speciality, category, entitycode, proc_code, "Update");

                            }

                            Lblmsg.Text = "Package '" + LblPackage.Text + "' has been Mapped with Category '" + category + "' and Speciality '" + speciality + "'.";

                            DivPackageMapping.Visible = false;

                            string cachekey = "Pkg_Specilaity_" + Session.SessionID;
                            if (Cache[cachekey] != null)
                            {
                                Cache.Remove(cachekey);
                            }
                            FillPkg_SpecialityMapping();
                        }

                        catch (HttpException ex)
                        {
                            Lblmsg.Text = "There seems to be Network Problem.";
                        }
                        catch (Exception ex)
                        {
                            Lblmsg.Text = ex.ToString();
                        }
                        finally
                        {
                            PkgBAL = null;
                        }
                    //}
                    //else
                    //{
                    //    Lblmsg.Text = "Please Select Speciality !";
                    //}
                }
                else
                {
                    Lblmsg.Text = "Please Select Category.";
                }
            }
            else
            {
                Lblmsg.Text = "Please Select Entity.";
            }      
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string Cachekey = "Pkg_Specilaity_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPkg_SpecialityMapping();
            }
            DivPackageMapping.Visible = true;
            LblPackage.Text = GridView1.SelectedRow.Cells[0].Text;
            ViewState["package_desc"] = GridView1.SelectedDataKey[2].ToString();
            ViewState["package_id"] = GridView1.SelectedDataKey[1].ToString();

            string catogory = GridView1.SelectedRow.Cells[1].Text.Replace("&amp;", "&"); ;
            string speciality = GridView1.SelectedRow.Cells[2].Text.Replace("&amp;", "&"); ;
            DdlCategory.ClearSelection();
            DdlSpeciality.ClearSelection();
            if (DdlCategory.Items.FindByText(catogory) != null)
            {
                DdlCategory.Items.FindByText(catogory).Selected = true;
            }
            if (DdlSpeciality.Items.FindByText(speciality) != null)
            {
                DdlSpeciality.Items.FindByText(speciality).Selected = true;
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "setTimeout('MoveToTop()',500);", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void GV_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "Pkg_Specilaity_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillPkg_SpecialityMapping();
            }
            GridView1.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dtCategory = new DataTable();
            DataTable dtSpeciality = new DataTable();
            objPackageBAL = new PackageBAL();
            string entitycode=ddlEntity.SelectedValue.ToString();
            //dtCategory = objPackageBAL.FillPackageSpecialityCategory(entitycode);
            dtCategory = objPackageBAL.FillPackageCategory(entitycode);
            if (dtCategory.Rows.Count > 0)
            {
                DdlCategory.DataSource = dtCategory;
                DdlCategory.DataTextField = Convert.ToString(dtCategory.Columns["CategoryName"]);
                DdlCategory.DataValueField = Convert.ToString(dtCategory.Columns["CategoryId"]);
                DdlCategory.DataBind();
            }
            DdlCategory.Items.Insert(0, "Select Category");
            DdlCategory.Items[0].Value = "0";

            //dtSpeciality = objPackageBAL.FillPackageCategory(entitycode);
            dtSpeciality = objPackageBAL.FillPackageSpecialityCategory(entitycode);
            if (dtSpeciality.Rows.Count > 0)
            {
                DdlSpeciality.DataSource = dtSpeciality;
                DdlSpeciality.DataTextField = Convert.ToString(dtSpeciality.Columns["SPECIALITYNAME"]);
                DdlSpeciality.DataValueField = Convert.ToString(dtSpeciality.Columns["SUBCATEGORYID"]);
                DdlSpeciality.DataBind();
            }
            DdlSpeciality.Items.Insert(0, "Select Speciality");
            DdlSpeciality.Items[0].Value = "0";

            FillPkg_SpecialityMapping();
            DivPackageMapping.Visible = false;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
     #endregion

    #region Private Methods
    private void FillPkg_SpecialityMapping()
    {
        PkgBAL = new PackageSpecialityMappingBAL();
        if (ddlEntity.SelectedIndex > 0)
        {
            string entitycode = ddlEntity.SelectedValue; 
            DataTable gdt =null;
            try
            {
                gdt =new DataTable();
                gdt= PkgBAL.GetFillPkg_SpecialityMapping(entitycode);
                string Cachekey = "Pkg_Specilaity_" + Session.SessionID;
                Cache.Insert(Cachekey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                if (gdt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no Item to Show.";
                }
            }
            finally
            {
                if (gdt != null) { gdt.Dispose(); }
                PkgBAL = null;
            }
        }
        else
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
            Lblmsg.Text = "Please Select an Entity.";
        }
    }    
    #endregion

}
