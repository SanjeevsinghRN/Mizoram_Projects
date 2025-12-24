using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;

public partial class HighEnd_HighEndSetting_Followup : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    HighEndBAL objHighEndBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();       
        DataTable gdt = new DataTable();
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
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string entityname = Session["entityName"].ToString();
                    string entitycode = Session["entitycode"].ToString();

                    if (entitytype == "H")
                    {
                        LblPayerProvider.Text = "TPA/Payer";
                        FillTpaDdl();
                        GetAllHighEndPackages(DdlProvider.SelectedItem.Value);
                    }
                    else if (entitytype == "T")
                    {
                        ListItem[] payer = new ListItem[2];
                        payer[0] = new ListItem("Select", "0");
                        payer[1] = new ListItem(entityname, entitycode);
                        DdlProvider.Items.AddRange(payer);

                        DdlProvider.ClearSelection();
                        DdlProvider.SelectedIndex = 1;                        
                        DdlProvider.Enabled = false;

                        GetAllHighEndPackages(entitycode);
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
           

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }


    private bool FinalValidation()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if(ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }
      
        return true;

    }

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        string entitycode = "";
        string keyEntityCodeCahe = "";
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.GetPayerTPAAff2(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;                
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }
    private void GetAllHighEndPackages(string entitycode)
    {
        try
        {
            DataTable dt = new HighEndBAL().GetAllHighEndPackages(entitycode);
            ddlPackage.Items.Clear();
            ddlPackage.DataSource = dt;
            ddlPackage.DataTextField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataValueField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, "Select");
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Session["entitytype"].ToString();
            if (entitytype.Equals("H"))
            {
                string entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : String.Empty;
                GetAllHighEndPackages(entitycode);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlPackage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getHighEndLetter();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");

                    if (chkProc.ToolTip.ToString().Equals("Y"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    private void getHighEndLetter()
    {
        try
        {
            ddlActive.SelectedIndex = 0;
            ddlCycle.SelectedIndex = 0;       
            txtREQUEST_AMOUNT_FOLLOWUP1.Text = "";
            txtREQUEST_AMOUNT_FOLLOWUP2.Text = "";
            txtREQUEST_AMOUNT_FOLLOWUP3.Text = "";
            txtREQUEST_AMOUNT_FOLLOWUP4.Text = "";
            txtDURATION_MONTHS_FOLLOWUP1.Text = "";
            txtDURATION_MONTHS_FOLLOWUP2.Text = "";
            txtDURATION_MONTHS_FOLLOWUP3.Text = "";
            txtDURATION_MONTHS_FOLLOWUP4.Text = "";

            if (DdlProvider.SelectedIndex == 0)
            {
                lblMessage.Text = "Select Payer and Proceed.";
            }
            else if (ddlPackage.SelectedIndex == 0)
            {
                lblMessage.Text = "Select Package and Proceed.";
            }
            else
            {
                if (DdlProvider.SelectedIndex > 0)
                {
                    string entitycode = DdlProvider.SelectedItem.Value;                   
                    string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text : string.Empty;

                    objHighEndBAL = new HighEndBAL();
                    DataSet ds = objHighEndBAL.GetHighendSetting_Followup(entitycode, package);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow drow = ds.Tables[0].Rows[0];

                        if (ddlActive.Items.FindByValue(drow["ACTIVE"].ToString().Trim()) != null)
                        {
                            ddlActive.ClearSelection();
                            ddlActive.Items.FindByValue(drow["ACTIVE"].ToString().Trim()).Selected = true;
                        }

                        if (ddlCycle.Items.FindByValue(drow["CYCLE"].ToString().Trim()) != null)
                        {
                            ddlCycle.ClearSelection();
                            ddlCycle.Items.FindByValue(drow["CYCLE"].ToString().Trim()).Selected = true;
                        }

                        txtREQUEST_AMOUNT_FOLLOWUP1.Text = drow["REQUEST_AMOUNT_FOLLOWUP1"].ToString();
                        txtREQUEST_AMOUNT_FOLLOWUP2.Text = drow["REQUEST_AMOUNT_FOLLOWUP2"].ToString();
                        txtREQUEST_AMOUNT_FOLLOWUP3.Text = drow["REQUEST_AMOUNT_FOLLOWUP3"].ToString();
                        txtREQUEST_AMOUNT_FOLLOWUP4.Text = drow["REQUEST_AMOUNT_FOLLOWUP4"].ToString();
                        txtDURATION_MONTHS_FOLLOWUP1.Text = drow["DURATION_MONTHS_FOLLOWUP1"].ToString();
                        txtDURATION_MONTHS_FOLLOWUP2.Text = drow["DURATION_MONTHS_FOLLOWUP2"].ToString();
                        txtDURATION_MONTHS_FOLLOWUP3.Text = drow["DURATION_MONTHS_FOLLOWUP3"].ToString();
                        txtDURATION_MONTHS_FOLLOWUP4.Text = drow["DURATION_MONTHS_FOLLOWUP4"].ToString();
                    }
                }
                else
                {
                    lblMessage.Text = "Invalid Parameters";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getHighEndLetter ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getHighEndLetter ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlLetterType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getHighEndLetter();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlLetterType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlLetterType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private bool FinalValidationHighEndSetting()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }

        if (ddlActive.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Active !";
            return false;
        }

        if (ddlCycle.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Cycle !";
            return false;
        }

        return true;

    }

    protected void btnUpdateSetting_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidationHighEndSetting())
            {
                string package = ddlPackage.SelectedItem.Value;

                HighEndFollowupSettingBO objMeetingBO = new HighEndFollowupSettingBO();
                objMeetingBO.ENTITYCODE = entitycode;
                objMeetingBO.PROCEDURENAME = package;
                objMeetingBO.ACTIVE = ddlActive.SelectedItem.Value;
                objMeetingBO.CYCLE = ddlCycle.SelectedItem.Value;
                objMeetingBO.REQUEST_AMOUNT_FOLLOWUP1 = txtREQUEST_AMOUNT_FOLLOWUP1.Text.Trim();
                objMeetingBO.REQUEST_AMOUNT_FOLLOWUP2 = txtREQUEST_AMOUNT_FOLLOWUP2.Text.Trim();
                objMeetingBO.REQUEST_AMOUNT_FOLLOWUP3 = txtREQUEST_AMOUNT_FOLLOWUP3.Text.Trim();
                objMeetingBO.REQUEST_AMOUNT_FOLLOWUP4 = txtREQUEST_AMOUNT_FOLLOWUP4.Text.Trim();
                objMeetingBO.DURATION_MONTHS_FOLLOWUP1 = txtDURATION_MONTHS_FOLLOWUP1.Text.Trim();
                objMeetingBO.DURATION_MONTHS_FOLLOWUP2 = txtDURATION_MONTHS_FOLLOWUP2.Text.Trim();
                objMeetingBO.DURATION_MONTHS_FOLLOWUP3 = txtDURATION_MONTHS_FOLLOWUP3.Text.Trim();
                objMeetingBO.DURATION_MONTHS_FOLLOWUP4 = txtDURATION_MONTHS_FOLLOWUP4.Text.Trim();
                objMeetingBO.CREATEDBY = submitBy;
                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighendSetting_Followup(userrole, objMeetingBO);

                lblMessage.Text = "Added Successfully";

            }

        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnUpdateSetting_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnUpdateSetting_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

}