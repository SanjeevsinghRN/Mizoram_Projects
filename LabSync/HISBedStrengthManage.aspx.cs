using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HealthsprintAdmin_HISBedStrengthManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL ObjEntityBAL = new NewEntityBAL();
    HISBedStrengthManageBAL ObjBedBAL = new HISBedStrengthManageBAL();
    double CacheExp = 5;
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
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("Power User") || userRole.Contains("Super"))
                {
                    if (!IsPostBack)
                    {
                        TxtMax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        TxtMax.Attributes.Add("OnPaste", "javascript:return false;");
                        BtnSave.Attributes.Add("OnClick", "javascript:return SaveValidate();");

                        FillEntityCode();
                        FillBedStrength();
                    }
                }
                else
                {
                    Response.Redirect(logoutUrl);
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        string entityCode = DdlEntity.SelectedValue.Trim();
        double currBed = 0;
        double maxBed = 0;
        bool flag = false;
        bool emailSend = false;
        string userid = Convert.ToString(Session["userid"]);
        string BtnText = BtnSave.Text.Trim();
        try
        {
            if (FinalValidation())
            {
                maxBed = Convert.ToDouble(TxtMax.Text.Trim());

                if (LblCurrent.Text.Trim().Length > 0)
                {
                    currBed = Convert.ToDouble(LblCurrent.Text.Trim());
                }

                if (BtnSave.Text.Trim().Equals("Save"))
                {
                    int gridCnt = GVBed.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (entityCode.Equals(GVBed.Rows[i].Cells[0].Text.Trim()))
                        {
                            flag = true;
                            break;
                        }
                    }
                }

                if (flag)
                {
                    LblMsg.Text = "Bed Allocation for the Hospital <i>" + DdlEntity.SelectedItem.Text + "</i> Already Exist ...  You Can Update.";
                }
                else
                {
                    if ((currBed > maxBed) && BtnText.Equals("Update"))
                    {
                        LblMsg.Text = "Maximum Bed Allocation Should not be Less Than Current Bed Allocation.";
                        return;
                    }
                    else
                    {
                        ObjBedBAL.SaveUpdateBed(entityCode, currBed, maxBed, BtnText, userid);
                        LblMsg.Text = "Maximum Bed Strength has been " + BtnText + "d for the Hospital: " + DdlEntity.SelectedItem.Text;
                        emailSend = true;
                    }
                }
            }

            if (emailSend)
            {
                string cachkey = "BedStrength_" + entityCode;
                Cache.Remove(cachkey);
                FillBedStrength();
                ClearFields();
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVBed_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Update";
            DdlEntity.Enabled = false;
            string entityCode = Convert.ToString(GVBed.SelectedRow.Cells[0].Text.Trim());
            if (DdlEntity.Items.FindByValue(entityCode) != null)
            {
                DdlEntity.ClearSelection();
                DdlEntity.Items.FindByValue(entityCode).Selected = true;
            }
            TxtMax.Text = GVBed.SelectedRow.Cells[2].Text.Trim();
            LblCurrent.Text = GVBed.SelectedRow.Cells[3].Text.Trim();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('MoveToTop()',500);", true);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillEntityCode()
    {
        DataTable EntitynameDT = null;
        try
        {
            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = ObjEntityBAL.GetALLHospitals();
            }
            EntitynameDT = (DataTable)Application["AllHospitals"];

            if (EntitynameDT != null)
            {
                DdlEntity.DataSource = EntitynameDT;
                DdlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns["ENTITYNAME"]);
                DdlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns["ENTITYCODE"]);
                DdlEntity.DataBind();
            }

            DdlEntity.Items.Insert(0, "Select Hospital");
        }
        finally
        {
            if (EntitynameDT != null)
            {
                EntitynameDT.Dispose();
            }
        }
    }

    private void FillBedStrength()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjBedBAL.FillBedStrength();
            GVBed.DataSource = dt;
            GVBed.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void ClearFields()
    {
        BtnSave.Text = "Save";
        DdlEntity.Enabled = true;
        TxtMax.Text = "";
        LblCurrent.Text = "";
        DdlEntity.ClearSelection();
    }

    private bool FinalValidation()
    {
        long result = 0;

        if (DdlEntity.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Hospital.";
            return false;
        }
        if (TxtMax.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Maximum Bed Alloation.";
            return false;
        }
        else if (!(Int64.TryParse(TxtMax.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Valid Maximum Bed Alloation [ in Numbers ].";
            return false;
        }

        return true;
    }
    #endregion
}