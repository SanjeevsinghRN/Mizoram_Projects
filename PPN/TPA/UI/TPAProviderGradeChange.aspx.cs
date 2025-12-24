using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Configuration;

public partial class PPN_TPA_UI_TPAProviderGradeChange : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    Excel.Application exclApp;
    PackageBAL objPackageBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTIONS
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
                MessageLBL.Text = "";
                if (!IsPostBack)
                {
                    TxtHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
                    TxtHospital.Attributes.Add("OnPaste", "javascript:return false;");

                    DDLGrade.Items.Insert(0, "Select");
                    DDLGrade.Items[0].Value = "0";
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void Btn_update_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        string providercode = "";
        string payercode = "";
        string packagegrade = "";
        string userid = "";
        try
        {
            if (FinalValidation())
            {
                payercode = Convert.ToString(Session["entitycode"]);
                packagegrade = DDLGrade.SelectedItem.Text.ToString();
                providercode = HidHospcode.Value;
                userid = Convert.ToString(Session["userid"]);

                if (providercode.Trim().Length > 0 && DDLGrade.SelectedIndex > 0)
                {
                    string oldGrade = objPackageBAL.isExistingProviderGrade(payercode, providercode);
                    if (oldGrade.ToUpper().Equals(packagegrade.ToUpper()))
                    {
                        MessageLBL.Text = "Old and New Grade Should not be Equal. Please Change and Proceed.";
                    }
                    else
                    {
                        objPackageBAL.ProviderGradeChange(userid, payercode, providercode, packagegrade);
                        MessageLBL.Text = "Grade Changed Successfully";
                        TxtHospital.Enabled = false;
                        DDLGrade.Enabled = false;
                    }
                }
            }           
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            
        }
    }
    
    #endregion

    #region PRIVATE METHODS
    private void loadGrade()
    {
        DataTable dt = null;
        EntityGradeMasterBAL objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = objEntityGradeMasterBAL.FillPayerPackageGrade(entitycode);
            DDLGrade.DataSource = dt;
            DDLGrade.DataTextField = Convert.ToString(dt.Columns["PROCEDURE_GRADE"]);
            DDLGrade.DataBind();

            DDLGrade.Items.Insert(0, "Select");
            DDLGrade.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }
   
    private bool FinalValidation()
    {
        if (HidHospcode.Value.Trim().Length==0)
        {
            MessageLBL.Text = "Please Select Provider Name.";
            return false;
        }
        else if (DDLGrade.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Grade.";
            return false;
        }
        else
        {
            return true;
        }
    }

    protected void TxtHospital_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = HidHospcode.Value;
            lblOldGrade.Text = "";
            if (providercode.Trim().Length > 0)
            {
                objPackageBAL = new PackageBAL();
                string OldGrade = objPackageBAL.isExistingProviderGrade(payercode, providercode);

                lblOldGrade.Text = OldGrade;
                TxtHospital.Enabled = false;
                loadGrade();

                if (DDLGrade.Items.FindByText(OldGrade) != null)
                {
                    ListItem removeItem = DDLGrade.Items.FindByValue(OldGrade);
                    DDLGrade.Items.Remove(removeItem);
                }
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
    }
    #endregion
}