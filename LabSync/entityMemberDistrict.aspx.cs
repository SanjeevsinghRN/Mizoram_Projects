using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_entityMemberDistrict : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EntityMemberDistrictBAL BAL=null;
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

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        FillDistrict();
                    }
                    else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin") || userRole.Equals("Master Viewer"))
                    {
                        string entitycode = Session["entitycode"].ToString();
                        if (userRole.Contains("Viewer"))
                        {
                            GridView1.Columns[3].Visible = false;
                            BtnSave.Visible = false;
                        }
                        if (ddlEntity.Items.FindByValue(entitycode) != null)
                        {
                            ddlEntity.ClearSelection();
                            ddlEntity.Items.FindByValue(entitycode).Selected = true;
                            ddlEntity.Enabled = false;
                            FillDistrict();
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

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            string specialCharError = "";
            HelperBAL objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (ddlEntity.SelectedIndex < 1)
            {
                Lblmsg.Text = "Please Select Entity.";
                return;
            }
            else if (TxtDistrict.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please enter district minimum 3 characters.";
                return;
            }
            else if (TxtDistrict.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDistrict.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in District.";
                return;
            }

            if (ddlEntity.SelectedIndex > 0)
            {
                string district = TxtDistrict.Text.Trim().ToUpper();
                if (district.Contains("|"))
                {
                    district = district.Replace("|", "");
                }

                if (district.Length > 2)
                {
                    string entitycode = ddlEntity.SelectedValue;
                    string Cachekey = "EntityDistrict_" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        FillDistrict();
                    }
                    DataTable Gdt = (DataTable)Cache[Cachekey];
                    bool isUpdate = false;
                    bool isDuplicate = false;
                    foreach (DataRow Grow in Gdt.Rows)
                    {
                        if (Grow[0].ToString().Equals(entitycode))
                        {
                            isUpdate = true;
                            if (Grow[2].ToString().ToUpper().Equals(district))
                            {
                                isDuplicate = true;
                                break;
                            }
                        }
                    }
                    if (isDuplicate)
                    {
                        Lblmsg.Text = "District '" + district + "' is already Added to " + ddlEntity.SelectedItem.Text + ".";
                    }
                    else
                    {
                        BAL = new EntityMemberDistrictBAL();
                        if (isUpdate)
                        {
                            BAL.UpdateInsertEntityMemberDistrict(district, entitycode, true);
                            Lblmsg.Text = "District " + district + " has been Updated to " + ddlEntity.SelectedItem.Text + ".";
                        }
                        else
                        {
                            BAL.UpdateInsertEntityMemberDistrict(district, entitycode, false);
                            Lblmsg.Text = "District " + district + " has been added to " + ddlEntity.SelectedItem.Text + ".";
                        }
                        if (Cache[Cachekey] != null)
                        {
                            Cache.Remove(Cachekey);
                        }
                        string Cachekey1 = "EntityDistrict_" + entitycode;
                        if (Cache[Cachekey1] != null)
                        {
                            Cache.Remove(Cachekey1);
                        }
                        string cachekey2 = entitycode + "EnablePayerDistrict";
                        if (Cache[cachekey2] != null)
                        {
                            Cache.Remove(cachekey2);
                        }
                        FillDistrict();
                        new EntityMemberDistrictBAL().GetEntityDistrict(entitycode);
                    }
                }
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResetFields();", true);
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

    protected void GV_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "EntityDistrict_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillDistrict();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GridView1.PageIndex = e.NewPageIndex;
            GridView1.DataSource = dt;
            GridView1.DataBind();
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

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = GridView1.SelectedRow.Cells[1].Text;
            string Del_dist = GridView1.SelectedRow.Cells[2].Text;
            string Cachekey = "EntityDistrict_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillDistrict();
            }
            DataTable Gdt = (DataTable)Cache[Cachekey];
            string district = "";
            foreach (DataRow Grow in Gdt.Rows)
            {
                if (Grow[0].ToString().Equals(entitycode))
                {
                    if (!Grow[2].ToString().Equals(Del_dist))
                    {
                        district += "|" + Grow[2].ToString();
                    }
                }
            }
            district = district.Trim('|');
            string flag="";
            BAL = new EntityMemberDistrictBAL();
            if (district.Length > 2)
            {
               flag = "Update";
            }
            else
            {
               flag = "Delete";
            }
            BAL.DeleteEntityMemberDistrict(district.Trim('|'), entitycode, flag);
            FillDistrict();
            Lblmsg.Text = "District " + Del_dist + " has been Deleted.";
            new EntityMemberDistrictBAL().GetEntityDistrict(entitycode);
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

    protected void GV_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
    try
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
            string filename = e.Row.Cells[2].Text.Trim();
            btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the district " + filename + " ?');");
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
    #endregion

    #region PRIVATE METHODS
    public void FillDistrict()
    {
        string userRole = Session["userrole"].ToString().Trim();
        BAL = new EntityMemberDistrictBAL();
        string Cachekey = "EntityDistrict_" + Session.SessionID;
        BAL.FillDistrict(userRole);
        DataTable dt = (DataTable)Cache[Cachekey];
        GridView1.DataSource = dt;
        GridView1.DataBind();
        if (dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no Item to Show.";
        }
    }
    #endregion
}
