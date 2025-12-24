using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_PowerUserMISData : System.Web.UI.Page
{

    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    ManageAffBAL objManageAffBAL = null;
    NewUserDAL objNewUserDAL = null;
    NewEntityBAL objNewEntityBAL = null;
    PowerUserMISBAL objPowerUserMISBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int cachexp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        bool flag = true;
        string entitytype = "";
        objHelperBAL = new HelperBAL();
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
                if (!IsPostBack)
                {
                    FillGridView();
                    string userRole = Session["userrole"].ToString().Trim();
                    string entitycode = Session["entitycode"].ToString();

                    ListItem[] UserStatus = new ListItem[3];
                    UserStatus[0] = new ListItem("Select Status");
                    UserStatus[1] = new ListItem("Active");
                    UserStatus[2] = new ListItem("Inactive");
                    DdlStatus.Items.AddRange(UserStatus);
                    ListItem[] city = objHelperBAL.GetCity();
                    DdlZone.Items.AddRange(city);
                    DdlRole.Items.Insert(0, "Select Role");
                    DDLEntityname.Items.Insert(0, "Select");
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        if (userRole.Contains("LabSync"))
                        {
                            DDLEntitytype.Items.AddRange(objHelperBAL.LabEntitySubType());
                        }
                        else
                        {
                            fillEntityType(userRole);

                            if (userRole.Equals("Power User"))
                            {
                                entitytype = "C";
                            }
                            else if (userRole.Contains("TPA"))
                            {
                                entitytype = "T";
                            }
                            else if (userRole.Contains("Hospital"))
                            {
                                entitytype = "H";
                            }
                            else
                            {
                                flag = false;
                            }

                            if (flag)
                            {
                                if (DDLEntitytype.Items.FindByValue(entitytype) != null)
                                {
                                    DDLEntitytype.ClearSelection();
                                    DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                                }
                                DDLEntitytype.Enabled = false;
                                fillentitname(userRole, entitycode);
                                getUserRole(DDLEntitytype.SelectedValue, entitycode, userRole);
                            }
                        }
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
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void DDLEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = Session["entitycode"].ToString();
        try
        {
            string entitytype = DDLEntitytype.SelectedValue.ToString();
            getUserRole(entitytype, entitycode, userRole);
            fillentitname(userRole, entitycode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        MisGridView.Columns[5].Visible = true;
        MisGridView.Columns[6].Visible = true;
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string userRole = Convert.ToString(Session["userrole"]).Trim();
        string entitytype = "";
        string entityname = "";
        string zone = "";
        string role = "";
        string status = "";
        DataTable newdt = null;
        objPowerUserMISBAL = new PowerUserMISBAL();
        try
        {
            if (DDLEntitytype.SelectedIndex > 0)
            {
                entitytype = DDLEntitytype.SelectedValue.Trim();
            }
            if (DDLEntityname.SelectedIndex > 0)
            {
                entityname = DDLEntityname.SelectedValue.Trim();
            }
            if (DdlZone.SelectedIndex > 0)
            {
                zone = DdlZone.SelectedItem.Text.Trim();
            }
            if (DdlRole.SelectedIndex > 0)
            {
                role = DdlRole.SelectedItem.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.SelectedItem.Text;
                if (status == "Active")
                {
                    MisGridView.Columns[6].Visible = false;
                }
                if (status == "Inactive")
                {
                    MisGridView.Columns[5].Visible = false;
                }
            }
            newdt = new DataTable();
            newdt= objPowerUserMISBAL.GeneratePowerUserMIS(entitycode, userRole, entityname, entitytype, zone, role, status);
            string cachekey = Session.SessionID + "HS_POWERLOGIN_MIS";
            Cache.Insert(cachekey, newdt, null, DateTime.Now.AddMinutes(cachexp), TimeSpan.Zero);
            MisGridView.DataSource = newdt;
            MisGridView.DataBind();
            if (newdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (newdt != null)
            {
                newdt.Dispose();
            }
        }
    }

    protected void MisGridView_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachekey = "";
        try
        {
            //pagging function
            dt = new DataTable();
            cachekey = Session.SessionID + "HS_POWERLOGIN_MIS";
            if (Cache[cachekey] == null)
            {
                FillGridView();
            }
            dt = (DataTable)Cache[cachekey];
            MisGridView.DataSource = dt;
            MisGridView.PageIndex = e.NewPageIndex;
            MisGridView.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        string cachekey = "";
        DataTable soDt = null;
        DataTable oDt = null;
        objHelperBAL = new HelperBAL();
        try
        {
            //download excel report func.
            cachekey = Session.SessionID + "HS_POWERLOGIN_MIS";//check this once 
            if (Cache[cachekey] == null)
            {
                FillGridView();
            }
            soDt = (DataTable)Cache[cachekey];
            oDt = soDt.Copy();

            oDt.Columns["entitytype_display"].ColumnName = "ENTITY TYPE";
            oDt.Columns["ENTITYNAME"].ColumnName = "ENTITY NAME";
            oDt.Columns["CITY"].ColumnName = "LOCATION";
            oDt.Columns["USERROLE"].ColumnName = "ROLE";
            oDt.Columns["TOTAL"].ColumnName = "USERS ";
            oDt.Columns["ACTIVE"].ColumnName = "ACTIVE USERS";
            oDt.Columns["INACTIVE"].ColumnName = "INACTIVE USERS";
            oDt.Columns.Remove("ENTITYCODE");
            oDt.Columns.Remove("entitytype");
            oDt.Columns.Remove("CREATEDBY");
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=UserManagementMIS.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (soDt != null)
            {
                soDt.Dispose();
            }
        }
    }

    #endregion

    #region PRIVATE METHODS

    public void fillEntityType(string userRole)
    {
        objManageAffBAL = new ManageAffBAL();
        DataTable hospDT = null;
        try
        {
            if (Application["EntityNames"] == null)
            {
                Application["EntityNames"] = objManageAffBAL.GetEntityNames();
            }
            hospDT = (DataTable)Application["EntityNames"];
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
            if (hospDT != null)
            {
                hospDT.Dispose();
            }
            objManageAffBAL = null;
        }
    }

    private void fillentitname(string userRole, string entitycode)
    {
        DataTable EntitynameDT = null;
        string entitytype = "";
        objNewEntityBAL = new NewEntityBAL();
        string cachekey = "";
        try
        {
            DDLEntityname.Items.Clear();
            if (DDLEntitytype.SelectedIndex > 0)
            {
                EntitynameDT = new DataTable();
                entitytype = DDLEntitytype.SelectedValue.ToString();

                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    switch (entitytype)
                    {
                        case "H":
                            if (Application["AllHospitals"] == null)
                            {
                                Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
                            }
                            EntitynameDT = (DataTable)Application["AllHospitals"];
                            break;
                        case "T":
                            if (Application["AllTPA"] == null)
                            {
                                Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
                            }
                            EntitynameDT = (DataTable)Application["AllTPA"];
                            break;
                        case "I":
                            if (Application["AllInsuranceCompany"] == null)
                            {
                                Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
                            }
                            EntitynameDT = (DataTable)Application["AllInsuranceCompany"];
                            break;
                        case "D":
                            if (Application["AllDCLabs"] == null)
                            {
                                Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs();
                            }
                            EntitynameDT = (DataTable)Application["AllDCLabs"];
                            break;
                        case "C":
                            if (Application["AllCorporate"] == null)
                            {
                                Application["AllCorporate"] = objNewEntityBAL.GetALLCorporate();//CHANGE
                            }
                            EntitynameDT = (DataTable)Application["AllCorporate"];
                            break;

                        case "P":
                            if (Application["AllPharmacy"] == null)
                            {
                                Application["AllPharmacy"] = objNewEntityBAL.GetALLPharmacy();
                            }
                            EntitynameDT = (DataTable)Application["AllPharmacy"];
                            break;
                        case "B":
                            if (Application["AllBloodbank"] == null)
                            {
                                Application["AllBloodbank"] = objNewEntityBAL.GetALLBloodBank();
                            }
                            EntitynameDT = (DataTable)Application["AllBloodbank"];
                            break;
                    }
                }
                else if (userRole.Contains("LabSync"))
                {
                    switch (entitytype)
                    {
                        case "L":
                            cachekey = "LabsyncAllLabs" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                objNewEntityBAL.GetALLLabsyncLabs();
                            }
                            EntitynameDT = (DataTable)Cache[cachekey];
                            break;
                        case "V":
                            cachekey = "LabsyncAllVendor" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                objNewEntityBAL.GetALLLabsyncVendor();
                            }
                            EntitynameDT = (DataTable)Cache[cachekey];
                            break;
                    }
                }
                else
                {
                    EntitynameDT = objNewEntityBAL.GetAffEntityNameType(entitytype, entitycode);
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
                DdlRole.Items.Clear();
                DdlRole.Items.Insert(0, "Select Role");
                DdlRole.Items[0].Value = "0";
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
        }
        finally
        {
            if (EntitynameDT != null)
            {
                EntitynameDT.Dispose();
            }
        }
    }

    public void getUserRole(string entitytype, string entitycode, string userRole)
    {
        objNewUserDAL = new NewUserDAL();
        DataTable roleDT = null;
        try
        {
            roleDT = new DataTable();
            roleDT = objNewUserDAL.getUserRole(entitytype, entitycode, userRole);
            DdlRole.DataSource = roleDT;
            DdlRole.DataTextField = Convert.ToString(roleDT.Columns["ROLE"]);
            DdlRole.DataValueField = Convert.ToString(roleDT.Columns["ROLE"]);
            DdlRole.DataBind();
            DdlRole.Items.Insert(0, "Select Role");
            DdlRole.Items[0].Value = "0";
        }
        finally
        {
            if (roleDT != null)
            {
                roleDT.Dispose();
            }
        }
    }

    private void FillGridView()
    {
        //default GridView bind function
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string cachekey = "";
        objPowerUserMISBAL = new PowerUserMISBAL();
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objPowerUserMISBAL.FillGridView(entitycode, userRole);
            cachekey = Session.SessionID + "HS_POWERLOGIN_MIS";
            Cache.Insert(cachekey, globalDataTable, null, DateTime.Now.AddMinutes(cachexp), TimeSpan.Zero);
            
            MisGridView.DataSource = globalDataTable;
            MisGridView.DataBind();
        }
        finally
        {
            if (globalDataTable != null)
                globalDataTable.Dispose();
            objPowerUserMISBAL = null;
        }
    }
    #endregion
}
