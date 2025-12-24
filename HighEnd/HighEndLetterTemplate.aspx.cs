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

public partial class HighEnd_HighEndLetterTemplate : System.Web.UI.Page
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

        if (txtFromAddress_uiic.Text.Length < 10)
        {
            lblMessage.Text = "Please Enter From Address !";
            return false;
        }

        if(ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Package !";
            return false;
        }
      
        return true;

    }

     protected void saveData()
    {
        try
        {
            string tpaCode = Session["entitycode"].ToString();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string submitBy = Session["userid"].ToString();
            string userrole = Session["userrole"].ToString();

            if (FinalValidation())
            {
                HighEndMeetingBO objMeetingBO = new HighEndMeetingBO();
                objMeetingBO.COMMITTEE_MEETING_ID = string.Empty;
                objMeetingBO.LETTER_TYPE = ddlLetterType.SelectedItem.Text;
                objMeetingBO.ENTITYCODE = tpaCode;
                objMeetingBO.FROM_ADDRESS = txtFromAddress_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.TO_ADDRESS = txtToAddress_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.ROCNO = txtRocNo_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.SUBJECT = txtSubject_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.REF = txtRef_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.CONTENT = txtContent_uiic.Text.ToString().Trim().Replace("&lt;", "<").Replace("&gt;", ">");
                objMeetingBO.PROCEDURENAME = ddlPackage.SelectedItem.Value;
                objMeetingBO.LETTER_GENERATED_BY = submitBy;

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighEnd_LetterTemplate(userrole, objMeetingBO);

                lblMessage.Text = "Letter Template Updated Successfully";
                //Response.Redirect("MeetingHeldAtInbox.aspx");
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            saveData();       
           
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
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

    private void getHighEndLetter()
    {
        try
        {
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
                    string letterType = ddlLetterType.SelectedItem.Value;
                    string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text : string.Empty;

                    objHighEndBAL = new HighEndBAL();
                    DataTable dt = objHighEndBAL.GetHighEnd_LetterTemplate(entitycode, letterType, package);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow drow = dt.Rows[0];
                        txtFromAddress_uiic.Text = drow["FROM_ADDRESS"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        txtToAddress_uiic.Text = drow["TO_ADDRESS"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        txtRocNo_uiic.Text = drow["ROCNO"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        txtSubject_uiic.Text = drow["SUBJECT"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        txtRef_uiic.Text = drow["REF"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
                        txtContent_uiic.Text = drow["CONTENT"].ToString().Replace("<", "&lt;").Replace(">", "&gt;");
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
}