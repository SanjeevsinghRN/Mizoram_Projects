using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class IntegratedApptScheduleManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    IntegratedApptScheduleManageBAL BAL = null;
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
                if (!IsPostBack)
                {
                    DdlEntity.Attributes.Add("OnChange", "javascript:return Clear();");

                    string userRole = Session["userRole"].ToString();
                    if (!(userRole.Contains("Power") || userRole.Contains("Super")))
                    {
                        BtnEnable.Visible = false;
                    }
                    else
                    {
                        FillEntityCode();
                        FillGrid();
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

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        bool isCheck = false;
        string entityCode = "";
        string eName = DdlEntity.SelectedItem.Text;
        string entityName = "";
        bool emailSend = false;
        try
        {
            string Cachekey = Session.SessionID + "_IntegratedSchEnabled";
            if (Cache[Cachekey] == null)
            {
                FillGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            if (!DdlEntity.SelectedItem.Text.Equals("Select Entity"))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    entityCode = dt.Rows[i].ItemArray.GetValue(1).ToString();
                    if (DdlEntity.SelectedValue.Equals(entityCode))
                    {
                        isCheck = true;
                        break;
                    }
                }
                if (!isCheck)
                {
                    entityCode = DdlEntity.SelectedValue.Trim();
                    entityName = DdlEntity.SelectedItem.Text;
                    BAL = new IntegratedApptScheduleManageBAL();
                    BAL.InsertIntegratedApptSchedule(entityCode);
                    emailSend = true;
                }
                else
                {
                    LblMsg.Text = eName + " Already" + " Exists.";
                }
            }
            else
            {
                LblMsg.Text = "Please Select an Entity.";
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
            if (emailSend)
            {
                new IntegratedApptScheduleManageBAL().CreateIntegratedSchEnableCache(entityCode);
                LblMsg.Text = "Integrated Appointment Scheduling has been Enabled For Entity : " + entityName + ".";
                FillGrid();

            }
        }
    }

    protected void GVEnableEntity_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string vStatus = "";
        string status = GVEnableEntity.SelectedDataKey.Value.ToString();
        bool emailSend = false;
        if (status.Equals("N"))
        {
            vStatus = "Y";
        }
        else
        {
            vStatus = "N";
        }
        string entityCode = GVEnableEntity.SelectedRow.Cells[1].Text;
        string entityName = GVEnableEntity.SelectedRow.Cells[0].Text;
        try
        {
            BAL = new IntegratedApptScheduleManageBAL();
            BAL.UpdateIntegratedApptSchedule(entityCode, vStatus);
            emailSend = true;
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
            if (emailSend)
            {
                new IntegratedApptScheduleManageBAL().CreateIntegratedSchEnableCache(entityCode);

                if (status.Equals("Y"))
                {
                    LblMsg.Text = "Integrated Appointment Scheduling has been Disabled For Entity : " + entityName + ".";
                }
                else if (status.Equals("N"))
                {
                    LblMsg.Text = "Integrated Appointment Scheduling has been Enabled For Entity : " + entityName +".";
                }
                FillGrid();
            }
        } 
    }

    protected void GVEnableEntity_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Object ob = DataBinder.Eval(e.Row.DataItem, "VSTATUS");
                string status = ob.ToString();
                LinkButton link1 = (LinkButton)e.Row.Cells[3].Controls[0];
                if (status.Equals("N"))
                {
                    link1.Text = "Enable";
                }
                else
                {
                    link1.Text = "Disable";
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

    protected void GVEnableEntity_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = Session.SessionID + "_IntegratedSchEnabled";
            if (Cache[Cachekey] == null)
            {
                FillGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];

            GVEnableEntity.DataSource = dt;
            GVEnableEntity.PageIndex = e.NewPageIndex;
            GVEnableEntity.DataBind();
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
    #endregion

    #region PRIVATE METHODS
    private void FillEntityCode()
    {
        DataTable entityDt = null;
        DataTable hospDt = null;

        try
        {
            entityDt = new DataTable();

            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = new NewEntityBAL().GetALLHospitals();
            }
            hospDt = (DataTable)Application["AllHospitals"];
            entityDt.Merge(hospDt);
            if (entityDt != null)
            {
                DdlEntity.DataSource = entityDt;
                DdlEntity.DataTextField = Convert.ToString(entityDt.Columns["ENTITYNAME"]);
                DdlEntity.DataValueField = Convert.ToString(entityDt.Columns["ENTITYCODE"]);
                DdlEntity.DataBind();
            }
            DdlEntity.Items.Insert(0, "Select Entity");
        }
        finally
        {
            if(entityDt != null)entityDt.Dispose();
            if (hospDt != null) hospDt.Dispose();
        }
    }

    private void FillGrid()
    {
        DataTable dt = null;
        try
        {
            BAL = new IntegratedApptScheduleManageBAL();
            string Cachekey = HttpContext.Current.Session.SessionID + "_IntegratedSchEnabled";
            BAL.FillGrid();
            dt = (DataTable)Cache[Cachekey];
            GVEnableEntity.DataSource = dt;
            GVEnableEntity.DataBind();
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There Is No Item To Show.";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    #endregion
}
