using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class HealthsprintAdmin_RoleAppLimit : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    RoleAppLimitBAL BAL = null;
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

                LblMsg.Text = "";

                BtnAddUpdate.Attributes.Add("OnClick", "javascript:return FieldValidate();");
                TxtAppLimit.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtAppLimit.Attributes.Add("OnPaste", "javascript:return false;");

                if (!IsPostBack)
                {
                    string userRole = Session["userRole"].ToString();

                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        FillEntityType();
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
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }

    }

    protected void DDLEntitytype_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnAddUpdate.Text = "Save";
            TxtAppLimit.Text = "";
            if (DDLEntitytype.SelectedIndex > 0)
            {
                FillRole();
                FillEntityName();
            }
            else
            {
                DDLEntityname.DataSource = "";
                DDLEntityname.DataBind();
                DDLRole.DataSource = "";
                DDLRole.DataBind();
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void DDLEntityname_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnAddUpdate.Text = "Save";
            TxtAppLimit.Text = "";
            if (DDLRole.SelectedIndex > 0 && DDLEntityname.SelectedIndex > 0)
            {
                FillApprovalLimit();
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void DDLRole_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnAddUpdate.Text = "Save";
            if (DDLRole.SelectedIndex > 0 && DDLEntityname.SelectedIndex > 0)
            {
                FillApprovalLimit();
            }
            else
            {
                TxtAppLimit.Text = "";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BtnAddUpdate_OnClick(object sender, EventArgs e)
    {
        bool emailsend = false;
        try
        {
            BAL = new RoleAppLimitBAL();
            if (FinalValidation())
            {
                string flag = "";
                string entitycode = DDLEntityname.SelectedValue.ToString();
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                string role = DDLRole.SelectedItem.Text.ToString();
                int limit = Convert.ToInt32(TxtAppLimit.Text.Trim());
                if (BtnAddUpdate.Text == "Update")
                {
                    flag = "Update";
                    BAL.UpdateEntityAppRoleLmt(entitytype, role, entitycode, limit, flag);
                    LblMsg.Text = "Approval Limit for Entity " + DDLEntityname.SelectedItem.Text + " Role " + DDLRole.SelectedItem.Text + " has been Updated.";
                }
                else
                {
                    flag = "Insert";
                    BAL.UpdateEntityAppRoleLmt(entitytype, role, entitycode, limit, flag);
                    LblMsg.Text = "Approval Limit for Entity " + DDLEntityname.SelectedItem.Text + " Role " + DDLRole.SelectedItem.Text + " has been saved.";
                }
                emailsend = true;
                GetApprovalLimit();
        }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (emailsend)
            {
                BtnAddUpdate.Text = "Update";
            }
        }
        
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEntityType()
    {
        DataTable hospDT = null;

        try
        {
            string userRole = HttpContext.Current.Session["userrole"].ToString().Trim();
            if (HttpContext.Current.Application["EntityNames"] == null)
            {
                HttpContext.Current.Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
            }
            hospDT = (DataTable)HttpContext.Current.Application["EntityNames"];
            DDLEntitytype.DataSource = hospDT;
            DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
            DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
            DDLEntitytype.DataBind();

            DDLEntitytype.Items.Insert(0, "Select");
            DDLEntitytype.Items[0].Value = "0";

            if ((userRole.Contains("HS Power User")) || (userRole.Contains("Super")))
            {
                DDLEntitytype.Items.Insert(DDLEntitytype.Items.Count, "HEALTH SPRINT");
                DDLEntitytype.Items[DDLEntitytype.Items.Count - 1].Value = "HS";
            }
        }
        finally
        {
            if (hospDT != null) hospDT.Dispose();
        }
       
    }

    private void FillRole()
    {
        DataTable dt = null;
        try
        {
            BAL = new RoleAppLimitBAL();
            string entitytype = DDLEntitytype.SelectedValue.ToString();
            string cachkey = "UserRole" + entitytype;

            if (Cache[cachkey] == null)
            {
                BAL.FillRole(entitytype);
            }
            dt = (DataTable)Cache[cachkey];

            if (dt.Rows.Count > 0)
            {
                DDLRole.DataSource = dt;
                DDLRole.DataTextField = Convert.ToString(dt.Columns["role"]);
                DDLRole.DataValueField = Convert.ToString(dt.Columns["role"]);
                DDLRole.DataBind();
            }
            DDLRole.Items.Insert(0, "Select");
            
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
   
    private void FillEntityName()
    {
        DataTable EntitynameDT = null;
        try
        {
            NewUserBAL BAL = new NewUserBAL();
            NewEntityBAL BALEntity = new NewEntityBAL();
            DDLEntityname.Items.Clear();
            string cachkey = "";
            if (DDLEntitytype.SelectedIndex > 0)
            {
                EntitynameDT = new DataTable();
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                string entitycode = HttpContext.Current.Session["entitycode"].ToString();
                string userRole = HttpContext.Current.Session["userrole"].ToString().Trim();

                string sql = "";
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    switch (entitytype)
                    {
                        case "H":
                            if (HttpContext.Current.Application["AllHospitals"] == null)
                            {
                                HttpContext.Current.Application["AllHospitals"] = new NewEntityBAL().GetALLHospitals();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllHospitals"];
                            break;
                        case "T":
                            if (HttpContext.Current.Application["AllTPA"] == null)
                            {
                                HttpContext.Current.Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllTPA"];
                            break;
                        case "I":
                            if (HttpContext.Current.Application["AllInsuranceCompany"] == null)
                            {
                                HttpContext.Current.Application["AllInsuranceCompany"] = new NewEntityBAL().GetALLInsuranceCompany();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllInsuranceCompany"];
                            break;
                        case "D":
                            if (HttpContext.Current.Application["AllDCLabs"] == null)
                            {
                                HttpContext.Current.Application["AllDCLabs"] = new NewEntityBAL().GetALLDCLabs();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllDCLabs"];
                            break;
                        case "C":
                            if (HttpContext.Current.Application["AllCorporate"] == null)
                            {
                                HttpContext.Current.Application["AllCorporate"] = new NewEntityBAL().GetALLCorporate();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllCorporate"];
                            break;

                        case "P":
                            if (HttpContext.Current.Application["AllPharmacy"] == null)
                            {
                                HttpContext.Current.Application["AllPharmacy"] = new NewEntityBAL().GetALLPharmacy();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllPharmacy"];
                            break;
                        case "B":
                            if (HttpContext.Current.Application["AllBloodbank"] == null)
                            {
                                HttpContext.Current.Application["AllBloodbank"] = new NewEntityBAL().GetALLBloodBank();
                            }
                            EntitynameDT = (DataTable)HttpContext.Current.Application["AllBloodbank"];
                            break;
                    }
                }
                else if (userRole.Contains("LabSync"))
                {
                    switch (entitytype)
                    {
                        case "L":
                            cachkey = "LabsyncAllLabs" + entitycode;
                            if (HttpRuntime.Cache[cachkey] == null)
                            {
                                new NewEntityBAL().GetALLLabsyncLabs();
                            }
                            EntitynameDT = (DataTable)HttpRuntime.Cache[cachkey];
                            break;
                        case "V":
                            cachkey = "LabsyncAllVendor" + entitycode;
                            if (HttpRuntime.Cache[cachkey] == null)
                            {
                                new NewEntityBAL().GetALLLabsyncVendor();
                            }
                            EntitynameDT = (DataTable)HttpRuntime.Cache[cachkey];
                            break;
                    }
                }
                else
                {
                    EntitynameDT = new NewEntityBAL().GetAffEntityNameType(entitytype, entitycode);
                }

                if (EntitynameDT != null)
                {
                    if (EntitynameDT.Rows.Count > 0)
                    {
                        DDLEntityname.DataSource = EntitynameDT;
                        DDLEntityname.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);

                        DDLEntityname.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                        DDLEntityname.DataBind();
                    }
                }
                DDLEntityname.Items.Insert(0, "Select");
                DDLEntityname.Items[0].Value = "0";

                if (DDLEntitytype.SelectedValue.ToString() == "HS")
                {
                    DDLEntityname.Items.Insert(DDLEntityname.Items.Count, "HEALTH SPRINT");
                    DDLEntityname.Items[DDLEntityname.Items.Count - 1].Value = "HSPRINT";
                }
            }
            else
            {
                DDLEntityname.Items.Clear();
                DDLEntityname.Items.Insert(0, "Select");
                DDLEntityname.Items[0].Value = "0";
            }
        }
        finally
        {
            if (EntitynameDT != null) EntitynameDT.Dispose();
        }
    }

    private void FillApprovalLimit()
    {
        string entitycode = DDLEntityname.SelectedValue.ToString();
        string userrole = DDLRole.SelectedItem.Text.ToString();
        string entitytype = DDLEntitytype.SelectedValue.ToString();
        string cachkey = entitycode + "_" + userrole + "_limit";
        if (Cache[cachkey] == null)
        {
            GetApprovalLimit();
        }
        long applimit = Convert.ToInt64(Cache[cachkey]);
        if (applimit> 0)
        {
            TxtAppLimit.Text = Convert.ToString(Cache[cachkey]);
            BtnAddUpdate.Text = "Update";
        }
        else
        {
            TxtAppLimit.Text = "";
        }

    }

    private bool FinalValidation()
    {
        bool flag = true;
        int result = 0;
        if (DDLEntitytype.SelectedIndex<1)
        {
            LblMsg.Text = "Please Select Entity Type.";
            flag = false;
        }
        else if (DDLRole.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Role.";
            flag = false;
        }
        else if (DDLEntityname.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Entity Name.";
            flag = false;
        }
        else if (TxtAppLimit.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Approval Amount.";
            flag = false;
        }        
        else if(!Int32.TryParse(TxtAppLimit.Text.Trim(),out result))
        {
            LblMsg.Text = "Please Enter Approval Amount In Numbers.";
            flag = false;
        }
        return flag;
    }

    private int GetApprovalLimit()
    {
        string entitycode = DDLEntityname.SelectedValue;
        string userrole = DDLRole.SelectedItem.Text;
        string entitytype = DDLEntitytype.SelectedValue;
        int lmt = 0;
        BAL = new RoleAppLimitBAL();
        lmt = BAL.GetApprovalLimit(entitycode, userrole, entitytype);
        return lmt;
    }
    #endregion
}
