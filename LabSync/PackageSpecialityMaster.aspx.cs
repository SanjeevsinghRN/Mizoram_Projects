using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_PackageSpecialityMaster : System.Web.UI.Page
{
    #region Private fields
    PackageBAL objPackageBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event fields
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PackageSpecialityMaster";
                GVSpeciality.DataSourceID = "ObjectDataSource1";
                string userid = Session["userid"].ToString().Trim();
                if (!IsPostBack)
                {
                    DataTable EntitynameDT = new DataTable();
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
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
                    string Cachekey = "PKG_CATEGORYSPECIALITY_" + Session.SessionID;
                    if (Cache[Cachekey] != null)
                    {
                        Cache.Remove(Cachekey);
                    }
                }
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

    protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = ddlEntity.SelectedValue.ToString();
            string Cachekey = "PKG_CATEGORYSPECIALITY_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            FillPackageSpecialityCategory(entitycode);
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

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidatePackageCategory())
            {
                string msg = "";
                string btntype = Convert.ToString(ViewState["BtnType"]);
                objPackageBAL = new PackageBAL();
                string specialityname = TxtPackageSpeciality.Text.Trim().ToUpper().ToString();
                string entitycode = ddlEntity.SelectedValue.ToString();
                string createdby = Convert.ToString(Session["userid"]);
                if (btntype != "Update")
                {
                    msg = objPackageBAL.InsertPackageSpeciality(specialityname, entitycode, createdby);
                    if (msg.Length > 5)
                    {
                        Lblmsg.Text = msg + " For " + ddlEntity.SelectedItem.Text; ;
                    }
                    else
                    {
                        Lblmsg.Text = "Speciality Name " + specialityname + " Has been created.";
                    }
                }
                else
                {
                    string subcategoryId = Convert.ToString(ViewState["specialityid"]);
                    msg = objPackageBAL.UpdatePackageSpecialityMaster(specialityname, entitycode, createdby, subcategoryId);
                    if (msg.Length > 5)
                    {
                        Lblmsg.Text = msg + " For " + ddlEntity.SelectedItem.Text; ;
                    }
                    else
                    {
                        Lblmsg.Text = "Speciality Name " + specialityname + " Has been Updated.";
                    }
                }
                string Cachekey = "PKG_CATEGORYSPECIALITY_" + Session.SessionID;
                Cache.Remove(Cachekey);
                FillPackageSpecialityCategory(entitycode);
                TxtPackageSpeciality.Text = "";
                ViewState["BtnType"] = "";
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
            ddlEntity.SelectedIndex = 0;
            TxtPackageSpeciality.Text = "";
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

    protected void GVSpeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string speciality = GVSpeciality.SelectedRow.Cells[0].Text.Replace("&amp;", "&");
            TxtPackageSpeciality.Text = speciality;
            ViewState["specialityid"] = GVSpeciality.SelectedDataKey[0].ToString();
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

    protected void GVSpeciality_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GVSpeciality.PageIndex = e.NewPageIndex;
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

    #endregion

    #region Private Methods

    public void FillPackageSpecialityCategory(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPackageBAL = new PackageBAL();
            //dt = objPackageBAL.FillPackageCategory(entitycode);
            dt = objPackageBAL.FillPackageSpecialityCategory(entitycode);
            string Cachekey = "PKG_CATEGORYSPECIALITY_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception Ex)
        {
            throw Ex;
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
            else if (TxtPackageSpeciality.Text.Trim().Length < 2)
            {
                Lblmsg.Text = "Enter Package Speciality Name.";
                boolVal = false;
            }
            else if (TxtPackageSpeciality.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackageSpeciality.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Package Speciality Name.";
                boolVal = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return boolVal;
    }

    #endregion



   
}
