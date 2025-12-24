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
using System.Threading;

public partial class PPN_Hospital_UI_HospitalIPupdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    PreAuthBAL objPreauthBAL = null;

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

                txtNonScheme_Male.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtNonScheme_Female.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);

                if (!IsPostBack)
                {
                    if (entitytype == "H")
                    {
                        lblHospital.Text = "Hospital";
                        lblProvider.Text = "Payer";
                    }
                    else
                    {
                        lblHospital.Text = "Payer";
                        lblProvider.Text = "Hospital";
                    }

                    getAffHospitals();

                    if (DdlProvider.Items.Count < 3)
                    {
                        DdlProvider.ClearSelection();
                        DdlProvider.Enabled = false;
                        DdlProvider.SelectedIndex = 1;
                    }

                    TxtHospital.Text = Session["entityName"].ToString();                   
                }
            }
        }
	catch (ThreadAbortException ex)
        {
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
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        lblMessage.Text = "";
        
        if (Session["userrole"].ToString().ToLower() != "preauthorizer")
        {
            lblMessage.Text = "Invalid login. Please logout and try again.";
            return false;
        }

        if (DdlProvider.SelectedIndex == 0)
        {
            lblMessage.Text = "Please select " + lblProvider.Text + ".";
            return false;
        }

        if (txtDate.Text.Length < 10)
        {
            lblMessage.Text = "Please Select Date.";
            return false;
        }

        if (txtDate.Text.Length == 10 && !objHelperBAL.checkDate(txtDate.Text))
        {
            lblMessage.Text = "Date should be dd/MM/yyyy format.";
            return false;
        }

        if (txtDate.Text.Length == 10)
        {
            DateTime entryDate;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDate.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out entryDate))
            {
            }

            DateTime curDate;
            string cDate = DateTime.Now.ToString(dformat);
            if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
            {
            }

            if (entryDate >= curDate)
            {
               lblMessage.Text = "Date should be less than current date.";
                return false;
            }
        }

        if (txtNonScheme_Male.Text == "")
        {
            lblMessage.Text = "Please Enter Total No of Male patients admitted other than CMCHIS in your hospital (Per day).";
            return false;
        }
        if (txtNonScheme_Male.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtNonScheme_Male.Text.Trim()))
        {
            lblMessage.Text = "Please enter numbers in Total No of Male patients admitted other than CMCHIS in your hospital (Per day).";
            return false;
        }
        if (txtNonScheme_Female.Text == "")
        {
            lblMessage.Text = "Please Enter Total No of Female patients admitted other than CMCHIS in your hospital (Per day).";
            return false;
        }
        if (txtNonScheme_Female.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtNonScheme_Female.Text.Trim()))
        {
            lblMessage.Text = "Please enter numbers in Total No of Female patients admitted other than CMCHIS in your hospital (Per day).";
            return false;
        }
        return true;

    }

     protected void saveData()
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);

            if (FinalValidation())
            {

                string tpaCode = string.Empty;
                string HOSPCODE = string.Empty;                 

                 if (entitytype == "H")
                 {
                     tpaCode = DdlProvider.SelectedItem.Value.ToString();
                     HOSPCODE = Session["entitycode"].ToString();  
                 }
                 else
                 {
                     tpaCode = Session["entitycode"].ToString();
                     HOSPCODE = DdlProvider.SelectedItem.Value.ToString();
                 }

                string HOSPITAL_IP_ID =  ViewState["HOSPITAL_IP_ID"]  != null ?  ViewState["HOSPITAL_IP_ID"].ToString() : string.Empty;
                string HOSPITAL_IP_DATE = txtDate.Text.Trim();                        
                string SUBMITTED_BY = Session["userid"].ToString();

                int NONSCHEME_MALE = 0;
                int NONSCHEME_FEMALE =0;

                if (Int32.TryParse(txtNonScheme_Male.Text.ToString(), out NONSCHEME_MALE))
                {
                }
                if (Int32.TryParse(txtNonScheme_Female.Text.ToString(), out NONSCHEME_FEMALE))
                {
                }
                            

                objPreauthBAL = new PreAuthBAL();
                objPreauthBAL.SaveHospital_IP_Update(HOSPITAL_IP_ID, HOSPITAL_IP_DATE, tpaCode, HOSPCODE, NONSCHEME_MALE, NONSCHEME_FEMALE, SUBMITTED_BY);


                if (entitytype == "H")
                {
                    Response.Redirect("HospitalPreauthInbox.aspx");
                }
                else
                {
                    Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                }
                
            }
        }
	catch (ThreadAbortException ex)
        {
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
	catch (ThreadAbortException ex)
        {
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

    protected void CalculateSchemeCount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string tpaCode = DdlProvider.SelectedItem.Value.ToString();
            string hospCode = Session["entitycode"].ToString();
            Int32 schemeMale = 0;
            Int32 schemeFemale = 0;
            Int32 nonSchemeMale = 0;
            Int32 nonSchemeFemale = 0;

            if (DdlProvider.SelectedIndex == 0)
            {
                lblMessage.Text = "Please Select Payer !";
            }
            else if (txtDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date !";
            }
            else if (txtDate.Text.Length == 10)
            {
                objPreauthBAL = new PreAuthBAL();
                DataTable dt = objPreauthBAL.GetHospital_IP_Update(tpaCode, hospCode, txtDate.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    DataRow drow = dt.Rows[0];

                     ViewState["HOSPITAL_IP_ID"] = drow["HOSPITAL_IP_ID"].ToString();
                   
                    if (Int32.TryParse(drow["MALE"].ToString(), out schemeMale))
                    {
                    }                    
                    if (Int32.TryParse(drow["FEMALE"].ToString(), out schemeFemale))
                    {
                    }                    
                    if (Int32.TryParse(drow["NONSCHEME_MALE"].ToString(), out nonSchemeMale))
                    {
                    }                    
                    if (Int32.TryParse(drow["NONSCHEME_FEMALE"].ToString(), out nonSchemeFemale))
                    {
                    }
                }
            }
            else
            {
                lblMessage.Text = "Invalid Date format !";
            }

            txtScheme_Male.Text = schemeMale.ToString();
            txtScheme_Female.Text = schemeFemale.ToString();
            txtNonScheme_Male.Text = nonSchemeMale.ToString();
            txtNonScheme_Female.Text = nonSchemeFemale.ToString();

            Int32 schemeTotal = schemeMale + schemeFemale;
            Int32 nonSchemeTotal = nonSchemeMale + nonSchemeFemale;

            lblScheme_Total.Text = schemeTotal.ToString();
            lblNonScheme_Total.Text = nonSchemeTotal.ToString();

        }
	catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  Select ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

}