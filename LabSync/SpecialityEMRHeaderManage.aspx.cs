using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class SpecialityEMRHeaderManage : System.Web.UI.Page
{
    #region Private Fields
    SpecialityEMRHeaderManageBAL EMRBAL = null;
    HelperBAL HelpBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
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
                    DdlSpeciality.Attributes.Add("OnChange", "javascript:return Clear();");

                    string userRole = Session["userRole"].ToString();
                    if (!(userRole.Contains("Power") || userRole.Contains("Super")))
                    {
                        BtnSave.Visible = false;
                    }
                    else
                    {
                        DdlSpeciality.Items.AddRange(HelpBAL.GetMedicalSpeciality1());
                        FillGrid();
                    }
                }
            }
        }

        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
  
    }
    
    protected void GVSpecialityEMR_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string mdId = Convert.ToString(GVSpecialityEMR.SelectedDataKey.Value);
            if (DdlSpeciality.Items.FindByValue(mdId) != null)
            {
                DdlSpeciality.ClearSelection();
                DdlSpeciality.Items.FindByValue(mdId).Selected = true;
            }
            DdlSpeciality.Enabled = false;
            TxtHeader1.Text = GVSpecialityEMR.SelectedRow.Cells[1].Text.Trim();
            TxtHeader2.Text = GVSpecialityEMR.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            TxtHeader3.Text = GVSpecialityEMR.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            BtnSave.Text = "Update";
        }

        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        EMRBAL = new SpecialityEMRHeaderManageBAL();
        string status = "";
        string txtHeader1 = TxtHeader1.Text.Trim().ToUpper();
        string txtHeader2 = TxtHeader2.Text.Trim().ToUpper();
        string txtHeader3 = TxtHeader3.Text.Trim().ToUpper();
        string mdName = DdlSpeciality.SelectedItem.Text;
        string mdId = DdlSpeciality.SelectedValue.Trim();
        bool isValid = false;

        try
        {
            if (FinalValidation())
            {
                if (BtnSave.Text.Equals("Save"))
                {
                    for (int i = 0; i < GVSpecialityEMR.Rows.Count; i++)
                    {
                        if (Convert.ToString(GVSpecialityEMR.DataKeys[i].Value).Equals(mdId))
                        {
                            LblMsg.Text = mdName + " Already Exists.";
                            isValid = true;
                            break;
                        }
                    }

                    if (!isValid)
                    {
                        status = "Save";                       
                    }
                }
                else if (BtnSave.Text.Equals("Update"))
                {                
                    status = "Update";
                }
                if (!isValid)
                {
                        EMRBAL.SaveEMRDetails(txtHeader1, txtHeader2, txtHeader3, mdId, status);
                        LblMsg.Text = "Speciality EMR Header has been " + BtnSave.Text+ "d  for " + mdName + " Speciality.";
                }

                EMRBAL.CreateSpecialityEMRHeaderCache(mdId);
                FillGrid();
                Clear();
                BtnSave.Text = "Save";
                EMRBAL = null;
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }
    #endregion

    #region Public Methods
    private void FillGrid()
    {
        EMRBAL = new SpecialityEMRHeaderManageBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = EMRBAL.FillEMRGrid();
            GVSpecialityEMR.DataSource = dt;
            GVSpecialityEMR.DataBind();
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There Is No Item To Show.";
            }
        }

        finally
        {
            EMRBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void Clear()
    {
        DdlSpeciality.Enabled = true;
        DdlSpeciality.ClearSelection();
        TxtHeader1.Text = "";
        TxtHeader2.Text = "";
        TxtHeader3.Text = "";
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (DdlSpeciality.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Speciality.";
            return false;
        }
        if (TxtHeader1.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Header: Unit I.";
            return false;
        }
        
        TextBox[] spRemarks = new TextBox[] { TxtHeader1, TxtHeader2, TxtHeader3};
        string[] spRemarksText = new string[] { "Header: Unit I", "Header: Unit II", "Header: Unit III" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    LblMsg.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }

        return true;
    }
    #endregion
}