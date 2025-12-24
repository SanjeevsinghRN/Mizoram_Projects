using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class IntegratedSchDurationManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double cacheExp = 5;
    IntegratedSchDurationManageBAL ObjSchBAL = new IntegratedSchDurationManageBAL();
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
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
                    TxtDurAR_R.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtDurR_Con.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtDurAR_R.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtDurR_Con.Attributes.Add("OnPaste", "javascript:return false;");

                    string userRole = Session["userRole"].ToString();
                    if (!(userRole.Contains("Power") || userRole.Contains("Super")))
                    {
                        BtnSave.Visible = false;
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
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void GVEntitySch_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = Session.SessionID + "_IntegratedSchDuration";
        try
        {
            if (Cache[Cachekey] != null)
            {
                FillGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GVEntitySch.DataSource = dt;
            GVEntitySch.PageIndex = e.NewPageIndex;
            GVEntitySch.DataBind();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void GVEntitySch_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Update";
            string entityCode = GVEntitySch.SelectedRow.Cells[1].Text.Trim();
            if (DdlEntity.Items.FindByValue(entityCode) != null)
            {
                DdlEntity.ClearSelection();
                DdlEntity.Items.FindByValue(entityCode).Selected = true;
            }
            DdlEntity.Enabled = false;
            TxtDurAR_R.Text = GVEntitySch.SelectedRow.Cells[2].Text.Trim();
            TxtDurR_Con.Text = GVEntitySch.SelectedRow.Cells[3].Text.Trim();

        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string entityCode = DdlEntity.SelectedValue.ToString();
        string entityname = DdlEntity.SelectedItem.Text;
        string txtAR = TxtDurAR_R.Text.Trim();
        string txtCon = TxtDurR_Con.Text.Trim();
        string status = "";
        bool emailSend = false;
        string BtnText = BtnSave.Text.ToString();
        try
        {
            if (FinalValidation())
            {
                if (ExistsData(entityname, entityCode))
                {
                    ObjSchBAL.SaveScheduleDuration(BtnText,txtCon,txtAR, entityCode);
                    emailSend = true;
                    LblMsg.Text = "Integrated Appointment Schedule Duration has been " + BtnSave.Text + "d For Entity: " + entityname + ".";
                }
                else
                {
                    LblMsg.Text = entityname + " Already Exists.";
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
        finally
        {

            if (emailSend)
            {
                BtnSave.Text = "Save";
                ObjSchBAL.CreateIntegratedSchDurationCache(entityCode);
                Clear();
                FillGrid();
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEntityCode()
    {
        DataTable entityDt = new DataTable();
        DataTable hospDt = null;
        try
        {
            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = ObjEntityBAL.GetALLHospitals();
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
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
        finally
        {
            if (hospDt != null)
            {
                hospDt.Dispose();
            }
            if (entityDt != null)
            {
                entityDt.Dispose();
            }
        }
    }

    private void FillGrid()
    {
        DataTable dt = null;
        try
        {
            string Cachekey = Session.SessionID + "_IntegratedSchDuration";
            dt = ObjSchBAL.FillGrid();
            GVEntitySch.DataSource = dt;
            GVEntitySch.DataBind();
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There Is No Item To Show.";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void Clear()
    {
        DdlEntity.ClearSelection();
        DdlEntity.Enabled = true;
        TxtDurAR_R.Text = "";
        TxtDurR_Con.Text = "";
    }

    private bool FinalValidation()
    {
        long num;
        if (DdlEntity.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Entity.";
            return false;
        }
        else if (TxtDurAR_R.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Duration: AR Unit - R Unit (Minutes).";
            return false;
        }
        else if (!Int64.TryParse(TxtDurAR_R.Text.Trim(), out num))
        {
            LblMsg.Text = "Please Enter Duration: AR Unit - R Unit In Number (Minutes).";
            return false;
        }
        else if (TxtDurR_Con.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Duration: R Unit - Consultation Unit(Minutes).";
            return false;
        }
        else if (!Int64.TryParse(TxtDurR_Con.Text.Trim(), out num))
        {
            LblMsg.Text = "Please Enter Duration: R Unit - Consultation Unit In Number (Minutes).";
            return false;
        }

        return true;
    }

    private bool ExistsData(string entityname, string entityCode)
    {
        bool isValid = true;
        DataTable dt = null;
        try
        {
            if (BtnSave.Text.Equals("Save"))
            {
                string Cachekey = Session.SessionID + "_IntegratedSchDuration";
                if (Cache[Cachekey] != null)
                {
                    FillGrid();
                }
                dt = (DataTable)Cache[Cachekey];

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i].ItemArray.GetValue(1).Equals(entityCode))
                    {
                        isValid = false;
                        break;
                    }
                }
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return isValid;
    }
    #endregion

}

