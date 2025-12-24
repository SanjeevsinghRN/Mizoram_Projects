using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_RoleBasedAccessAuthorization : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ManageAffBAL ObjManageAffBAL = new ManageAffBAL();
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    RoleAppLimitBAL ObjRollBAL = new RoleAppLimitBAL();
    ControlIDMasterBAL ObjControlIdBAL = new ControlIDMasterBAL();
    ControlIDMasterBAL ObjControlBAL = new ControlIDMasterBAL();
    MasterFomAuthorizationBO ObjFromAuthBO = new MasterFomAuthorizationBO();
    RoleBasedAccessAuthorizationBAL ObjAuthBAL = new RoleBasedAccessAuthorizationBAL();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "RoleBasedAccessAuthorization";
                GVAuthorization.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        FillGrid();
                        fillEntityType();
                        FillWebForm();
                        SetDropDownValue();
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {
        ObjFromAuthBO.EntityType = DDLEntitytype.SelectedItem.Value;
        ObjFromAuthBO.EntityCode = DDLEntityname.SelectedValue;
        ObjFromAuthBO.UserRole = DDLRole.SelectedItem.Text;
        ObjFromAuthBO.FromId = DdlWebform.SelectedItem.Value; ;
        ObjFromAuthBO.ControlId = DdlControlID.SelectedItem.Value;
        ObjFromAuthBO.AuthStatus = DdlAuthorization.SelectedItem.Text;
        string MUserRole = Convert.ToString(Session["userrole"]);
        string VAuthId = Convert.ToString(ViewState["Auth_Id"]);
        string BtnText = BtnUpdate.Text.Trim();
        bool emailSend = false;
        try
        {
            if (FinalValdation())
            {
                string Cachekey = "HSPPN_RoleBasedAuthorization";
                if (Cache[Cachekey] == null)
                {
                    ObjAuthBAL.CreateRBAuthorizationCache();
                }
                DataTable dt = (DataTable)Cache[Cachekey];
                if (ExistsData(dt, ObjFromAuthBO))
                {
                    ObjAuthBAL.InsertUpdateRBAuthorization(ObjFromAuthBO, MUserRole, VAuthId, BtnText);
                    emailSend = true;
                    ObjAuthBAL.CreateRBAuthorizationCache();
                    Lblmsg.Text = "Authorization has been set to " + ObjFromAuthBO.AuthStatus + " for the Control " + DdlControlID.SelectedItem.Text + " for the User Role " + ObjFromAuthBO.UserRole + ".";
                }
                else
                {
                    Lblmsg.Text = "Authorization Already Exists.";
                }
            }

            if (emailSend)
            {
                ClearControls();
                FillGrid();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVAuthorization_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HSPPN_RoleBasedAuthorization";
            if (Cache[Cachekey] == null)
            {
                ObjAuthBAL.CreateRBAuthorizationCache();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GVAuthorization.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLEntitytype.SelectedIndex > 0)
            {
                string entitytype = DDLEntitytype.SelectedValue;
                FillRole();
                FillEntityName();
            }
            else
            {
                DDLEntityname.Items.Clear();
                DDLRole.Items.Clear();

                DDLEntityname.Items.Insert(0, "Select Entity Name");
                DDLEntityname.Items[0].Value = "0";

                DDLRole.Items.Insert(0, "Select Role");
                DDLRole.Items[0].Value = "0";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "Clear();setTimeout('onUpdated()',200);", true);
    }

    protected void DdlWebform_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlWebform.SelectedIndex > 0)
            {
                string webid = DdlWebform.SelectedItem.Value;
                fillControl(webid);
            }
            else
            {
                DdlControlID.Items.Clear();
                DdlControlID.Items.Insert(0, "Select Control ID");
                DdlControlID.Items[0].Value = "0";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
    }

    protected void GVAuthorization_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entityType = Convert.ToString(GVAuthorization.SelectedDataKey.Values[4]);
            if (DDLEntitytype.Items.FindByValue(entityType) != null)
            {
                DDLEntitytype.ClearSelection();
                DDLEntitytype.Items.FindByValue(entityType).Selected = true;
                FillRole();
                FillEntityName();
            }

            string entityCode = Convert.ToString(GVAuthorization.SelectedDataKey.Values[3]);
            if (DDLEntityname.Items.FindByValue(entityCode) != null)
            {
                DDLEntityname.ClearSelection();
                DDLEntityname.Items.FindByValue(entityCode).Selected = true;
            }

            string userRole = Convert.ToString(GVAuthorization.SelectedRow.Cells[2].Text);
            if (DDLRole.Items.FindByText(userRole) != null)
            {
                DDLRole.ClearSelection();
                DDLRole.Items.FindByText(userRole).Selected = true;
            }

            string formId = Convert.ToString(GVAuthorization.SelectedDataKey.Values[1]);
            if (DdlWebform.Items.FindByValue(formId) != null)
            {
                DdlWebform.ClearSelection();
                DdlWebform.Items.FindByValue(formId).Selected = true;
                fillControl(DdlWebform.SelectedValue);
            }

            string conID = Convert.ToString(GVAuthorization.SelectedDataKey.Values[2]);
            if (DdlControlID.Items.FindByValue(conID) != null)
            {
                DdlControlID.ClearSelection();
                DdlControlID.Items.FindByValue(conID).Selected = true;
            }

            string auth_Status = Convert.ToString(GVAuthorization.SelectedRow.Cells[5].Text);
            if (DdlAuthorization.Items.FindByText(auth_Status) != null)
            {
                DdlAuthorization.ClearSelection();
                DdlAuthorization.Items.FindByText(auth_Status).Selected = true;
            }

            ViewState["Auth_Id"] = Convert.ToString(GVAuthorization.SelectedDataKey.Values[0]);
            BtnUpdate.Text = "Update";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void fillControl(string webid)
    {
        DataTable dt = new DataTable();
        try
        {
            string CacheKey = "HSPPN_WebControlIds";

            if (Cache[CacheKey] == null)
            {
                ObjControlIdBAL.CreateControlIdCache();
            }
            dt = (DataTable)Cache[CacheKey];

            DataView dv = new DataView(dt);
            dv.RowFilter = "FORMID='" + webid + "'";

            if (dv.Table.Rows.Count > 0)
            {
                DdlControlID.DataSource = dv;
                DdlControlID.DataTextField = Convert.ToString(dt.Columns["WEBCONTROLID"]);
                DdlControlID.DataValueField = Convert.ToString(dt.Columns["CONTROLID"]);
                DdlControlID.DataBind();
            }

            DdlControlID.Items.Insert(0, "Select Control ID");
            DdlControlID.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public void fillEntityType()
    {
        DataTable hospDT = new DataTable();
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            if (Application["EntityNames"] == null)
            {
                Application["EntityNames"] = ObjManageAffBAL.GetEntityNames();
            }
            hospDT = (DataTable)Application["EntityNames"];
            DDLEntitytype.DataSource = hospDT;
            DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
            DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
            DDLEntitytype.DataBind();

            if ((userRole.Contains("HS Power User")) || (userRole.Contains("Super")))
            {
                DDLEntitytype.Items.Insert(DDLEntitytype.Items.Count, "HEALTH SPRINT");
                DDLEntitytype.Items[DDLEntitytype.Items.Count - 1].Value = "HS";
            }

            DDLEntitytype.Items.Insert(0, "Select Entity Type");
            DDLEntitytype.Items[0].Value = "0";
        }
        finally
        {
            if (hospDT != null)
            {
                hospDT.Dispose();
            }
        }
    }

    private void FillGrid()
    {
        DataTable dt = new DataTable();
        try
        {
            string CacheKey = "HSPPN_RoleBasedAuthorization";
            if (Cache[CacheKey] == null)
            {
                ObjAuthBAL.CreateRBAuthorizationCache();
            }
            dt = (DataTable)Cache[CacheKey];

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Item To Show.";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillWebForm()
    {
        DataTable dt = new DataTable();
        try
        {
            string CacheKey = "HSPPN_WebForms";
            if (Cache[CacheKey] == null)
            {
                ObjControlIdBAL.CreateWebFormsCache();
            }
            dt = (DataTable)Cache[CacheKey];
            if (dt.Rows.Count > 0)
            {
                DdlWebform.DataSource = dt;
                DdlWebform.DataValueField = Convert.ToString(dt.Columns["FORMID"]);
                DdlWebform.DataTextField = Convert.ToString(dt.Columns["FORMNAME"]);
                DdlWebform.DataBind();
            }
            DdlWebform.Items.Insert(0, "Select Web Form");
            DdlWebform.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void ClearControls()
    {
        BtnUpdate.Text = "Save";
        DDLEntitytype.ClearSelection();
        DDLEntityname.Items.Clear();
        DDLRole.Items.Clear();
        DdlWebform.ClearSelection();
        DdlControlID.Items.Clear();
        DdlAuthorization.ClearSelection();
        SetDropDownValue();
    }

    private bool FinalValdation()
    {
        if (DDLEntitytype.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entity Type.";
            return false;
        }
        else if (DDLRole.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select User Role.";
            return false;
        }
        else if (DDLEntityname.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entity Name.";
            return false;
        }

        else if (DdlWebform.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Web Form.";
            return false;
        }
        else if (DdlControlID.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Control Id.";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void SetDropDownValue()
    {
        DDLEntityname.Items.Insert(0, "Select Entity Name");
        DDLEntityname.Items[0].Value = "0";

        DDLRole.Items.Insert(0, "Select Role");
        DDLRole.Items[0].Value = "0";

        DdlControlID.Items.Insert(0, "Select Control ID");
        DdlControlID.Items[0].Value = "0";
    }

    private void FillRole()
    {
        DataTable dt = new DataTable();
        try
        {
            string entitytype = DDLEntitytype.SelectedValue;
            string CacheKey = "MasterUserRoles";
            if (Cache[CacheKey] == null)
            {
                ObjRollBAL.CreateUserRoleCache();
            }
            dt = (DataTable)Cache[CacheKey];
            DataView dv = new DataView(dt);
            dv.RowFilter = "ENTITYTYPE='" + entitytype + "'";
            if (dv.Table.Rows.Count > 0)
            {
                DDLRole.DataSource = dv;
                DDLRole.DataTextField = Convert.ToString(dv.Table.Columns["Role"]);
                DDLRole.DataValueField = Convert.ToString(dv.Table.Columns["Role"]);
                DDLRole.DataBind();
            }
            DDLRole.Items.Insert(0, "Select Role");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillEntityName()
    {
        DataTable EntitynameDT = new DataTable();
        try
        {
            string entitytype = DDLEntitytype.SelectedValue.ToString();
            switch (entitytype)
            {
                case "H":

                    if (Application["AllHospitals"] == null)
                    {
                        Application["AllHospitals"] = ObjEntityBAL.GetALLHospitals();
                    }

                    EntitynameDT = (DataTable)Application["AllHospitals"];
                    break;

                case "T":

                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = ObjEntityBAL.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];
                    break;

                case "I":

                    if (Application["AllInsuranceCompany"] == null)
                    {
                        Application["AllInsuranceCompany"] = ObjEntityBAL.GetALLInsuranceCompany();
                    }

                    EntitynameDT = (DataTable)Application["AllInsuranceCompany"];
                    break;

                case "D":

                    if (Application["AllDCLabs"] == null)
                    {
                        Application["AllDCLabs"] = ObjEntityBAL.GetALLDCLabs();
                    }

                    EntitynameDT = (DataTable)Application["AllDCLabs"];
                    break;

                case "C":

                    if (Application["AllCorporate"] == null)
                    {
                        Application["AllCorporate"] = ObjEntityBAL.GetALLCorporate();
                    }

                    EntitynameDT = (DataTable)Application["AllCorporate"];
                    break;
                case "B":
                    if (Application["AllBloodbank"] == null)
                    {
                        Application["AllBloodbank"] = ObjEntityBAL.GetALLBloodBank();
                    }

                    EntitynameDT = (DataTable)Application["AllBloodbank"];
                    break;
                case "P":
                    if (Application["AllPharmacy"] == null)
                    {
                        Application["AllPharmacy"] = ObjEntityBAL.GetALLPharmacy();
                    }

                    EntitynameDT = (DataTable)Application["AllPharmacy"];
                    break;


                default:
                    // EntitynameDT = null;
                    break;
            }

            if (DDLEntityname != null)
            {
                DDLEntityname.DataSource = EntitynameDT;
                DDLEntityname.DataTextField = Convert.ToString(EntitynameDT.Columns["ENTITYNAME"]);
                DDLEntityname.DataValueField = Convert.ToString(EntitynameDT.Columns["ENTITYCODE"]);
                DDLEntityname.DataBind();
                DDLEntityname.Items.Insert(0, "Select Entity Name");
            }
        }
        finally
        {
            if (EntitynameDT != null)
            {
                EntitynameDT.Dispose();
            }
        }
    }

    private bool ExistsData(DataTable dt, MasterFomAuthorizationBO ObjFromAuthBO)
    {
        bool valid = true;
        try
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string eType = Convert.ToString(dt.Rows[i].ItemArray.GetValue(1));
                string eCode = Convert.ToString(dt.Rows[i].ItemArray.GetValue(2));
                string uRole = Convert.ToString(dt.Rows[i].ItemArray.GetValue(3));
                string fId = Convert.ToString(dt.Rows[i].ItemArray.GetValue(4));
                string cId = Convert.ToString(dt.Rows[i].ItemArray.GetValue(5));
                string iD = Convert.ToString(dt.Rows[i].ItemArray.GetValue(0));

                if (ObjFromAuthBO.EntityType.Equals(eType) && ObjFromAuthBO.EntityCode.Equals(eCode) && ObjFromAuthBO.UserRole.Equals(uRole) && ObjFromAuthBO.FromId.Equals(fId) && ObjFromAuthBO.ControlId.Equals(cId) && BtnUpdate.Text.Equals("Save"))
                {
                    valid = false;
                    break;
                }
                else if (ObjFromAuthBO.EntityType.Equals(eType) && ObjFromAuthBO.EntityCode.Equals(eCode) && ObjFromAuthBO.UserRole.Equals(uRole) && ObjFromAuthBO.FromId.Equals(fId) && ObjFromAuthBO.ControlId.Equals(cId) && (!iD.Equals(Convert.ToString(ViewState["Auth_Id"]))))
                {
                    valid = false;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return valid;
    }
    #endregion
}