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

public partial class LabSync_CategoryMaster : System.Web.UI.Page
{
    #region Private fields
    NewEntityBAL EntityBAL = null;
    PackageBAL objPackageBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        EntityBAL = new NewEntityBAL();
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
            ObjectDataSource1.TypeName = "PackageCategoryMaster";
            GVCategory.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                try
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
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (ddlEntity.Items.FindByValue(entitycode) != null)
                    {
                        ddlEntity.ClearSelection();
                        ddlEntity.Items.FindByValue(entitycode).Selected = true;
                        ddlEntity.Enabled = false;
                    }
                }
                catch (HttpException Ex)
                {
                    Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
                }
                catch (Exception Ex)
                {
                    Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
                }
            }

        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidatePackageCategory())
            {
                string msg = "";
                string btntype = Convert.ToString(ViewState["BtnType"]);
                objPackageBAL = new PackageBAL();
                string categoryname = TxtPackageName.Text.Trim().ToUpper().ToString();
                string entitycode = ddlEntity.SelectedValue.ToString();
                string createdby = Convert.ToString(Session["userid"]);
                if (btntype != "Update")
                {
                    msg = objPackageBAL.InsertPackageCategory(categoryname, entitycode, createdby);
                    if (msg.Length > 5)
                    {
                        Lblmsg.Text = msg + " For " + ddlEntity.SelectedItem.Text; ;
                    }
                    else
                    {
                        Lblmsg.Text = "Category Name " + categoryname + " Has been created.";
                    }
                }
                else
                {
                    string catrgoryId = Convert.ToString(ViewState["categoryid"]);
                    objPackageBAL.UpdatePackageCategoryMaster(categoryname, entitycode, createdby, catrgoryId);
                    Lblmsg.Text = "Category Name " + categoryname + " Has been Updated.";
                }
                string Cachekey = "Pkg_Category_" + Session.SessionID;
                Cache.Remove(Cachekey);
                TxtPackageName.Text = "";
                ViewState["BtnType"] = "";
                FillPackageCategory(entitycode);
            }
        }
        catch (HttpException Ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtPackageName.Text = "";
            ddlEntity.SelectedIndex = 0;
        }
        catch (HttpException Ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
        }
    }

    protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = ddlEntity.SelectedValue.ToString();
            string Cachekey = "Pkg_Category_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }

            FillPackageCategory(entitycode);

        }
        catch (HttpException Ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
        }
    }

    protected void GVCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string catogory = GVCategory.SelectedRow.Cells[0].Text.Replace("&amp;", "&");
            TxtPackageName.Text = catogory;
            ViewState["categoryid"] = GVCategory.SelectedDataKey[0].ToString();
            ViewState["BtnType"] = "Update";
        }
        catch (HttpException Ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
        }
    }

    protected void GVCategory_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GVCategory.PageIndex = e.NewPageIndex;
        }
        catch (HttpException Ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + Ex.ToString();
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + Ex.ToString();
        }
    }

    public bool ValidatePackageCategory()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        bool boolVal = true;
        try
        {
            if (ddlEntity.SelectedItem.Value == "0")
            {
                Lblmsg.Text = "Select Entity Name.";
                boolVal = false;
            }
            else if (TxtPackageName.Text.Trim().Length < 2)
            {
                Lblmsg.Text = "Enter Package Category Name.";
                boolVal = false;
            }
            else if (TxtPackageName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackageName.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Category Name.";
                boolVal = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return boolVal;
    }

    public void FillPackageCategory(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPackageBAL = new PackageBAL();
            //dt = objPackageBAL.FillPackageSpecialityCategory(entitycode); 
            dt = objPackageBAL.FillPackageCategory(entitycode); 
            string Cachekey = "Pkg_Category_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


}
