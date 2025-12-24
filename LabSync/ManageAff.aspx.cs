using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ManageAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ManageAffBAL BAL = new ManageAffBAL();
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string entitycode = Session["entitycode"].ToString();
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Master Viewer"))
                    {
                        if (userRole.Contains("LabSync Power User"))
                        {
                            DDLEntitytype.Items.AddRange(new HelperBAL().LabEntitySubType());
                        }
                        else
                        {
                            if (Application["EntityNames"] == null)
                            {
                                Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
                            }
                            DataTable hospDT = new DataTable();
                            hospDT = (DataTable)Application["EntityNames"];
                            DDLEntitytype.DataSource = hospDT;
                            DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                            DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                            DDLEntitytype.DataBind();
                            DDLEntitytype.Items.Insert(0, "Select");
                            DDLEntitytype.Items[0].Value = "0";
                            hospDT.Dispose();

                            bool flag = true;
                            string entitytype = "";
                            if (userRole.Equals("Power User"))
                            {
                                entitytype = "C";
                            }
                            else if (userRole.Contains("TPA"))
                            {
                                entitytype = "H";
                            }
                            else if (userRole.Contains("Hospital") || userRole.Contains("Master Viewer"))
                            {
                                entitytype = "T";
                            }
                            else
                            {
                                flag = false;
                            }
                            if (flag)
                            {
                                DDLEntitytype.ClearSelection();
                                DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                                DDLEntitytype.Enabled = false;
                                fillentityname();
                                if (!userRole.Equals("Power User"))
                                {
                                    Div_entitytype.Visible = false;
                                    FillAffiliationGrid();
                                }
                            }
                        }
                        if (userRole.Contains("Power User") || userRole.Equals("Master Viewer"))
                        {
                            if (userRole.Contains("Viewer"))
                            {
                                Updatebtn.Visible = false;
                            }
                        }
                    }

                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                    if (entitycode == "T_18193")
                    {
                        if (userRole.Contains("Hospital Power User"))
                        {
                            Updatebtn.Visible = false;
                        }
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

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillentityname();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void DDLEntityname_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillAffiliationGrid();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (GridAff.DataKeys[e.Row.RowIndex].Values[0].ToString().Equals("1"))
                {
                    CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                    chkbox.Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        BAL = new ManageAffBAL();
        if (DDLEntitytype.SelectedIndex > 0)
        {
            if (DDLEntityname.SelectedIndex > 0)
            {
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                string entitycode = DDLEntityname.SelectedValue.ToString();
                try
                {

                    string[] prev_aff = new string[10000];
                    string[] new_aff = new string[10000];
                    string[] del_aff = new string[10000];
                    string[] update_aff = new string[10000];

                    DataTable table = new DataTable("temp");
                    DataColumn HOSPCODE = new DataColumn("HOSPCODE", System.Type.GetType("System.String"));
                    DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
                    table.Columns.Add(HOSPCODE);
                    table.Columns.Add(TPACODE);

                    DataTable dt = BAL.CheckManageAffEntity(entitytype, entitycode);
                    int prev_aff_count = 0;
                    int count = dt.Rows.Count;
                    while (count > 0)
                    {
                        prev_aff[prev_aff_count] = dt.Rows[prev_aff_count][0].ToString();
                        prev_aff_count++;
                        count = count - 1;
                    }
                    int new_aff_count = 0;
                    bool isChecked = false;
                    for (int i = 0; i < GridAff.Rows.Count; i++)
                    {
                        GridViewRow row = GridAff.Rows[i];
                        isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                        if (isChecked)
                        {
                            new_aff[new_aff_count] = row.Cells[2].Text.ToString();
                            new_aff_count++;
                        }
                    }
                    bool flag = false;
                    int del_aff_count = 0;
                    int update_aff_count = 0;
                    if (prev_aff_count > 0)
                    {
                        for (int i = 0; i < prev_aff_count; i++)
                        {
                            flag = false;
                            int j;
                            for (j = 0; j < new_aff_count; j++)
                            {
                                if (prev_aff[i].Equals(new_aff[j]))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                            if (!flag)
                            {
                                del_aff[del_aff_count] = prev_aff[i];
                                DataRow drow = table.NewRow();
                                drow[0] = prev_aff[i].ToString();
                                drow[1] = entitycode.ToString();
                                table.Rows.Add(drow);
                                del_aff_count++;
                            }
                        }
                        if (del_aff[0] != null)
                        {
                            BAL.DeleteManageAffEntityNames(entitytype, entitycode, table);
                        }
                        table.Clear();
                    }
                    if (new_aff_count > 0)
                    {
                        for (int i = 0; i < new_aff_count; i++)
                        {
                            flag = false;
                            for (int j = 0; j < prev_aff_count; j++)
                            {
                                if (new_aff[i].Equals(prev_aff[j]))
                                {
                                    flag = true;
                                    break;
                                }
                            }

                            if (!flag)
                            {
                                update_aff[update_aff_count] = new_aff[i];
                                DataRow drow = table.NewRow();
                                drow[0] = new_aff[i].ToString();
                                drow[1] = entitycode.ToString();
                                table.Rows.Add(drow);
                                update_aff_count++;
                            }
                        }
                        if (update_aff[0] != null)
                        {
                            BAL.UpdateManageAffEntityNames(entitytype, table);
                        }
                        table.Clear();
                    }

                    BAL.RefreshManageAffEntityNames(entitytype, entitycode);
                    Lblmsg.Text = "Affiliation Details has been Updated.";
                    table.Dispose();
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
                }
                finally
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200); ", true);
                }
            }
            else
            {
                Lblmsg.Text = "Please Select Entity Name.";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select Entity Type.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void fillentityname()
    {
        if (DDLEntitytype.SelectedIndex > 0)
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
                    string entitycode = Session["entitycode"].ToString();
                    string userRole = Session["userrole"].ToString().Trim();

                    string sql = "";
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        switch (entitytype)
                        {
                            case "H":
                                if (Application["AllHospitals"] == null)
                                {
                                    Application["AllHospitals"] = new NewEntityBAL().GetALLHospitals();
                                }
                                EntitynameDT = (DataTable)Application["AllHospitals"];
                                break;
                            case "T":
                                if (Application["AllTPA"] == null)
                                {
                                    Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
                                }
                                EntitynameDT = (DataTable)Application["AllTPA"];
                                break;
                            case "I":
                                if (Application["AllInsuranceCompany"] == null)
                                {
                                    Application["AllInsuranceCompany"] = new NewEntityBAL().GetALLInsuranceCompany();
                                }
                                EntitynameDT = (DataTable)Application["AllInsuranceCompany"];
                                break;
                            case "D":
                                if (Application["AllDCLabs"] == null)
                                {
                                    Application["AllDCLabs"] = new NewEntityBAL().GetALLDCLabs();
                                }
                                EntitynameDT = (DataTable)Application["AllDCLabs"];
                                break;
                            case "C":
                                if (Application["AllCorporate"] == null)
                                {
                                    Application["AllCorporate"] = new NewEntityBAL().GetALLCorporate();
                                }
                                EntitynameDT = (DataTable)Application["AllCorporate"];
                                break;

                            case "P":
                                if (Application["AllPharmacy"] == null)
                                {
                                    Application["AllPharmacy"] = new NewEntityBAL().GetALLPharmacy();
                                }
                                EntitynameDT = (DataTable)Application["AllPharmacy"];
                                break;
                            case "B":
                                if (Application["AllBloodbank"] == null)
                                {
                                    Application["AllBloodbank"] = new NewEntityBAL().GetALLBloodBank();
                                }
                                EntitynameDT = (DataTable)Application["AllBloodbank"];
                                break;
                            case "AT":
                                if (Application["AllAAT"] == null)
                                {
                                    Application["AllAAT"] = new NewEntityBAL().GetAllAAT();
                                }
                                EntitynameDT = (DataTable)Application["AllAAT"];
                                break;
                            case "HD":
                                if (Application["AllHospitalDean"] == null)
                                {
                                    Application["AllHospitalDean"] = new NewEntityBAL().GetAllHospitalDean();
                                }
                                EntitynameDT = (DataTable)Application["AllHospitalDean"];
                                break;
                        }
                    }
                    else if (userRole.Contains("LabSync"))
                    {
                        switch (entitytype)
                        {
                            case "L":
                                cachkey = "LabsyncAllLabs" + entitycode;
                                if (Cache[cachkey] == null)
                                {
                                    new NewEntityBAL().GetALLLabsyncLabs();
                                }
                                EntitynameDT = (DataTable)Cache[cachkey];
                                break;
                            case "V":
                                cachkey = "LabsyncAllVendor" + entitycode;
                                if (Cache[cachkey] == null)
                                {
                                    new NewEntityBAL().GetALLLabsyncVendor();
                                }
                                EntitynameDT = (DataTable)Cache[cachkey];
                                break;
                        }
                    }
                    else
                    {
                        //EntitynameDT = new NewEntityBAL().GetAffEntityNameType(entitytype, entitycode);
                        EntitynameDT = new NewEntityBAL().GetAffEntityNameType1(entitytype, entitycode);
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
                    if (userRole.Contains("TPA") || userRole.Contains("Hospital"))
                    {
                        if (DDLEntityname.Items.FindByValue(entitycode) != null)
                        {
                            DDLEntityname.ClearSelection();
                            DDLEntityname.Items.FindByValue(entitycode).Selected = true;
                        }
                        DDLEntityname.Enabled = false;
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
        else
        {
            DDLEntityname.Items.Clear();
        }
        GridAff.DataSource = "";
        GridAff.DataBind();
    }

    private void FillAffiliationGrid()
    {
        DataTable dt = null;
        try
        {
            string creatorid = Convert.ToString(Session["entitycode"]);
            if (DDLEntityname.SelectedIndex > 0)
            {
                BAL = new ManageAffBAL();
                dt = new DataTable();
                string entitycode = DDLEntityname.SelectedValue;
                string entitytype = DDLEntitytype.SelectedValue;
                dt = BAL.FillAffiliationGrid(creatorid, entitycode, entitytype);
                if (dt != null)
                {
                    GridAff.DataSource = dt;
                    GridAff.DataBind();

                }
                else
                {
                    Lblmsg.Text = "No Data To Show.";
                }
            }
            else
            {
                GridAff.DataSource = "";
                GridAff.DataBind();
                Lblmsg.Text = "No Data To Show.";
            }
        }

        finally
        {
            if (BAL != null) BAL = null;
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}
