using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ManageExpenditureAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ManageAffBAL BAL = new ManageAffBAL();
    HelperBAL objHelperBAL = new HelperBAL();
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
                    //Updatebtn.Visible = false;
                    string entitycode = Session["entitycode"].ToString();
                    string entitytype = Session["entitytype"].ToString();
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User")  || userRole.Contains("Super") || (userRole.Contains("Admin") && entitytype.Equals("T")))
                    {
                            //DataTable hospDT = new DataTable();
                            //hospDT = new ManageAffBAL().GetUserIdExpenditure();
                            //DDLUserID.DataSource = hospDT;
                            //DDLUserID.DataTextField = Convert.ToString(hospDT.Columns["userid"]);
                            //DDLUserID.DataValueField = Convert.ToString(hospDT.Columns["userid"]);
                            //DDLUserID.DataBind();
                            //DDLUserID.Items.Insert(0, "Select");
                            //DDLUserID.Items[0].Value = "0";
                            //hospDT.Dispose();

                            //if (userRole.Contains("LabSync Power User"))
                            //{
                            //    DDLEntitytype.Items.AddRange(new HelperBAL().LabEntitySubType());
                            //}
                            //else
                            //{
                            //    if (Application["EntityNames"] == null)
                            //    {
                            //        Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
                            //    }
                            //    DataTable hospDT = new DataTable();
                            //    hospDT = (DataTable)Application["EntityNames"];
                            //    DDLEntitytype.DataSource = hospDT;
                            //    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                            //    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                            //    DDLEntitytype.DataBind();
                            //    DDLEntitytype.Items.Insert(0, "Select");
                            //    DDLEntitytype.Items[0].Value = "0";
                            //    hospDT.Dispose();

                            //    bool flag = true;
                            //    string entitytype = "";
                            //    if (userRole.Equals("Power User"))
                            //    {
                            //        entitytype = "C";
                            //    }
                            //    else if (userRole.Contains("TPA"))
                            //    {
                            //        entitytype = "H";
                            //    }
                            //    else if (userRole.Contains("Hospital"))
                            //    {
                            //        entitytype = "T";
                            //    }
                            //    else
                            //    {
                            //        flag = false;
                            //    }
                            //    if (flag)
                            //    {
                            //        DDLEntitytype.ClearSelection();
                            //        DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                            //        DDLEntitytype.Enabled = false;
                            //        fillentityname();
                            //        if (!userRole.Equals("Power User"))
                            //        {
                            //            Div_entitytype.Visible = false;
                            //            FillAffiliationGrid();
                            //        }
                            //    }
                        //}
                        if (userRole.Contains("Power User"))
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
            Lblmsg.Text = "There seems to be an Exception" + ex.ToString();
        }
    }

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //fillentityname();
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

    protected void DDLEntityname_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //FillAffiliationGrid();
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

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (GridAff.DataKeys[e.Row.RowIndex].Values[0].ToString().Equals("Y"))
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
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        string searchstr = Textsearch.Text.Trim();
        if (searchstr.Length > 2)
        {
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search.";
                return;
            }
            BAL = new ManageAffBAL();
            string userid = searchstr;
                try
                {

                    string[] prev_aff = new string[45];
                    string[] new_aff = new string[45];
                    string[] del_aff = new string[45];
                    string[] update_aff = new string[45];

                    DataTable table = new DataTable("temp");
                    DataColumn DISTNAME = new DataColumn("DISTNAME", System.Type.GetType("System.String"));
                    DataColumn USERID = new DataColumn("USERID", System.Type.GetType("System.String"));
                    table.Columns.Add(DISTNAME);
                    table.Columns.Add(USERID);

                    DataTable dt = BAL.CheckManageExpenditureAff(userid);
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
                            new_aff[new_aff_count] = row.Cells[1].Text.ToString();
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
                                drow[1] = userid.ToString();
                                table.Rows.Add(drow);
                                del_aff_count++;
                            }
                        }
                        if (del_aff[0] != null)
                        {
                            BAL.DeleteManageExpenditureAff(userid, table);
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
                                drow[1] = userid.ToString();
                                table.Rows.Add(drow);
                                update_aff_count++;
                            }
                        }
                        if (update_aff[0] != null)
                        {
                            BAL.UpdateManageExpenditureAff(userid, table);
                        }
                        table.Clear();
                    }

                    //BAL.RefreshManageAffEntityNames(entitytype, entitycode);
                    Lblmsg.Text = "Affiliation Details has been Updated";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Affiliation Details has been Updated.');", true);
                    table.Dispose();
                    Updatebtn.Visible = false;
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200); ", true);
                }
            
        }
        else
        {
            Lblmsg.Text = "Please enter search input with minimum 3 characters.";
        }    
       
    }
    #endregion

    #region PRIVATE METHODS
   

    private void FillAffiliationGrid()
    {
        DataTable dt = null;
        try
        {
            string creatorid = Convert.ToString(Session["entitycode"]);
            if (Textsearch.Text.Trim().Length > 0)
            {
                BAL = new ManageAffBAL();
                dt = new DataTable();
                string userid = Textsearch.Text.Trim();
                dt = BAL.FillExpenditureAffiliationGrid(userid);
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
    
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string searchstr = Textsearch.Text.Trim();
        if (searchstr.Length > 2)
        {
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search.";
                return;
            }
            DataTable hospDT = new DataTable();
            hospDT = new ManageAffBAL().GetUserIdExpenditure(searchstr);
            if (hospDT.Rows.Count > 0)
            {
                FillAffiliationGrid();
                Updatebtn.Visible = true;
                Textsearch.Enabled = false;
            }
            else
            {
                GridAff.DataSource = "";
                GridAff.DataBind();
                Updatebtn.Visible = false;
                Lblmsg.Text = "No Data To Show.";
            }
        }
        else
        {
            Lblmsg.Text = "Please enter search input with minimum 3 characters.";
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Textsearch.Text = "";
        Textsearch.Enabled = true;
        GridAff.DataSource = "";
        GridAff.DataBind();
        Updatebtn.Visible = false;
    }
}
