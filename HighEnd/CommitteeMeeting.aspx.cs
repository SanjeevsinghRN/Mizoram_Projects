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

public partial class HighEnd_CommitteeMeeting : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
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
                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);

                if (!IsPostBack)
                {
                    TxtHospital.Text = Session["entityName"].ToString();

                    if (Request.QueryString["refno"] != null)
                    {
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

                        display(refno);
                    }
                    
                }
            }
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

        if (Session["userrole"].ToString().ToLower() != "highend admin")
        {
            lblMessage.Text = "Invalid login. Please logout and try again.";
            return false;
        }

        if (txtDate.Text.Length != 10)
        {
            lblMessage.Text = "Please Select Date.";
            return false;
        }
        if (txtDate.Text.Trim().Length == 10)
        {
            if (!objHelperBAL.checkDate(txtDate.Text.Trim()))
            {
                lblMessage.Text = "Invalid Committee Meeting Date.";
                return false;
            }
        }

        if (txtHeldAt.Text.Length < 3)
        {
            lblMessage.Text = "Please Enter Meeting HeldAt.";
            return false;
        }

        if (txtHeldAt.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtHeldAt.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Meeting HeldAt.";
                return false;
            }
        }

        //if (txtDate.Text.Length == 10)
        //{
        //    DateTime entryDate;
        //    string dformat = "dd/MM/yyyy";
        //    string ddDate = txtDate.Text.Trim();
        //    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out entryDate))
        //    {
        //    }

        //    DateTime curDate;
        //    string cDate = DateTime.Now.ToString(dformat);
        //    if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
        //    {
        //    }

        //    if (entryDate < curDate)
        //    {
        //       lblMessage.Text = "Date should be greater than current date.";
        //        return false;
        //    }
        //}


        bool isAvailFlag = false;
        foreach (GridViewRow row in GVDisease.Rows)
        {
            CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
            if (chkAvail.Checked == true)
            {
                isAvailFlag = true;
                break;
            }
        }
        if (isAvailFlag == false)
        {
            lblMessage.Text = "Please Select Minimum One Procedure.";
            return false;
        }

        return true;

    }

     protected void saveData()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = Session["entitycode"].ToString();
            string refnoprefix = "";
            string mastertypedata = "POLYN";
            string refno = string.Empty;
            if (FinalValidation())
            {
                refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, tpaCode);

                if (refnoprefix.Length <= 10)
                {
                    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        string meetingdate = txtDate.Text.Trim();
                        string submitBy = Session["userid"].ToString();
                        string meetingHeldAt = txtHeldAt.Text.Trim();

                        if (Request.QueryString["refno"] != null)
                        {
                            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        }
                        else
                        {
                            refno = string.Empty;
                        }

                        //----------------------------Highend Pacakges--------------------
                        DataTable dtProc = new DataTable();
                        dtProc.Columns.Add("PROCEDURENAME");
                        dtProc.Columns.Add("AVAILABLE");
                        dtProc.Columns.Add("CONSULTANT1");
                        dtProc.Columns.Add("CONSULTANT2");
                        dtProc.Columns.Add("CONSULTANT3");
                        dtProc.Columns.Add("CONSULTANT4");
                        dtProc.Columns.Add("CONSULTANT5");
                        dtProc.Columns.Add("CONSULTANT6");

                        DataTable dtPackage = new DataTable();
                        dtPackage.Columns.Add("PACKAGENAME");

                        foreach (GridViewRow row in GVDisease.Rows)
                        {
                            CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));

                            DataRow dr = dtProc.NewRow();
                            dr["PROCEDURENAME"] = GVDisease.DataKeys[row.RowIndex].Value.ToString();

                            if (chkAvail.Checked == true)
                            {
                                dr["AVAILABLE"] = "1";

                                DropDownList ddlCons1 = ((DropDownList)row.FindControl("ddlConsultant1"));
                                dr["CONSULTANT1"] = ddlCons1.SelectedIndex > 0 ? ddlCons1.SelectedItem.Value : string.Empty;

                                DropDownList ddlCons2 = ((DropDownList)row.FindControl("ddlConsultant2"));
                                dr["CONSULTANT2"] = ddlCons2.SelectedIndex > 0 ? ddlCons2.SelectedItem.Value : string.Empty;

                                DropDownList ddlCons3 = ((DropDownList)row.FindControl("ddlConsultant3"));
                                dr["CONSULTANT3"] = ddlCons3.SelectedIndex > 0 ? ddlCons3.SelectedItem.Value : string.Empty;

                                DropDownList ddlCons4 = ((DropDownList)row.FindControl("ddlConsultant4"));
                                dr["CONSULTANT4"] = ddlCons4.SelectedIndex > 0 ? ddlCons4.SelectedItem.Value : string.Empty;

                                DropDownList ddlCons5 = ((DropDownList)row.FindControl("ddlConsultant5"));
                                dr["CONSULTANT5"] = ddlCons5.SelectedIndex > 0 ? ddlCons5.SelectedItem.Value : string.Empty;

                                DropDownList ddlCons6 = ((DropDownList)row.FindControl("ddlConsultant6"));
                                dr["CONSULTANT6"] = ddlCons6.SelectedIndex > 0 ? ddlCons6.SelectedItem.Value : string.Empty;

                                DataRow drP = dtPackage.NewRow();
                                drP["PACKAGENAME"] = GVDisease.DataKeys[row.RowIndex].Value.ToString();
                                dtPackage.Rows.Add(drP);

                            }
                            else
                            {
                                dr["AVAILABLE"] = "0";
                                dr["CONSULTANT1"] = string.Empty;
                                dr["CONSULTANT2"] = string.Empty;
                                dr["CONSULTANT3"] = string.Empty;
                                dr["CONSULTANT4"] = string.Empty;
                                dr["CONSULTANT5"] = string.Empty;
                                dr["CONSULTANT6"] = string.Empty;
                            }

                            dtProc.Rows.Add(dr);
                        }

                        objHighEndBAL = new HighEndBAL();
                        string refid = objHighEndBAL.SaveHighEnd_Committee_Meeting(tpaCode, meetingdate, meetingHeldAt, submitBy, dtProc, refno, refnoprefix);
                        if (!String.IsNullOrEmpty(refid))
                        {
                            if (String.IsNullOrEmpty(refno))
                            {
                                SendEmailToDMO(tpaCode, meetingdate, dtPackage);
                            }
                            Session["msg"] = "HighEnd basic Info. Has Been Submitted For RefNo: " + refid + ".";
                            Response.Redirect("MeetingHeldAtInbox.aspx");
                        }
                        else
                        {
                            lblMessage.Text = "Commitee Meeting is not updated.";
                        }
                        
                    }
                    else
                    {
                        lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters.";
                    }
                }
                else
                {
                    lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters.";
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void CalculateSchemeCount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = Session["entitycode"].ToString();

            if (txtDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date.";
            }
            else if (txtDate.Text.Length != 10)
            {
                lblMessage.Text = "Invalid Date format.";               
            }
            else
            {
                fillHighendPackages("new",tpaCode, txtDate.Text.Trim());
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void display(string refno)
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.getMeetingHeldAt(refno);
        if (dt.Rows.Count > 0)
        {
            DataRow drow = dt.Rows[0];

            txtDate.Enabled = false;
            txtDate.Text = drow["COMMITTEE_MEETING_DATE1"].ToString();
            txtHeldAt.Text = drow["MEETING_HELDAT"].ToString();
            TxtHospital.Text = drow["TPANAME"].ToString();

            fillHighendPackages("all", drow["TPACODE"].ToString(), refno);
        }
        
    }

    private void fillHighendPackages(string mode, string entityCode, string refno)
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.GetHighEndPackages(mode, entityCode, refno);
        GVDisease.DataSource = dt;
        GVDisease.DataBind();
        lblMessage.Text = dt.Rows.Count == 0 ? "There is no items to show" : string.Empty;
    }
    
    protected void GVDisease_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");

                    if (chkProc.ToolTip.ToString().ToLower().Equals("true"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;

                   
                    //Fill Consultant
                    string entitycode = Session["entitycode"].ToString();
                    if (ViewState["dtConsulant"] == null)
                    {
                        objHighEndBAL = new HighEndBAL();
                        ViewState["dtConsulant"] = objHighEndBAL.GetUsersByUserRole(entitycode, "HighEnd Consultant");
                    }

                    DataTable dtC1 = new DataTable();
                    dtC1 = (DataTable)ViewState["dtConsulant"];

                    DropDownList ddlCons1 = e.Row.Cells[2].FindControl("ddlConsultant1") as DropDownList;
                    ddlCons1.DataSource = dtC1;
                    ddlCons1.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons1.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons1.DataBind();
  
                    DropDownList ddlCons2 = e.Row.Cells[2].FindControl("ddlConsultant2") as DropDownList;
                    ddlCons2.DataSource = dtC1;
                    ddlCons2.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons2.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons2.DataBind();

                    DropDownList ddlCons3 = e.Row.Cells[2].FindControl("ddlConsultant3") as DropDownList;
                    ddlCons3.DataSource = dtC1;
                    ddlCons3.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons3.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons3.DataBind();

                    DropDownList ddlCons4 = e.Row.Cells[2].FindControl("ddlConsultant4") as DropDownList;
                    ddlCons4.DataSource = dtC1;
                    ddlCons4.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons4.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons4.DataBind();

                    DropDownList ddlCons5 = e.Row.Cells[2].FindControl("ddlConsultant5") as DropDownList;
                    ddlCons5.DataSource = dtC1;
                    ddlCons5.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons5.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons5.DataBind();

                    DropDownList ddlCons6 = e.Row.Cells[2].FindControl("ddlConsultant6") as DropDownList;
                    ddlCons6.DataSource = dtC1;
                    ddlCons6.DataTextField = Convert.ToString(dtC1.Columns[1]);
                    ddlCons6.DataValueField = Convert.ToString(dtC1.Columns[0]);
                    ddlCons6.DataBind();

                    string Cons1 = (e.Row.FindControl("lblConsultant1") as Label).Text;
                    if (ddlCons1.Items.FindByValue(Cons1) != null)
                    {
                        ddlCons1.Items.FindByValue(Cons1).Selected = true;
                    }

                    string Cons2 = (e.Row.FindControl("lblConsultant2") as Label).Text;
                    if (ddlCons2.Items.FindByValue(Cons2) != null)
                    {
                        ddlCons2.Items.FindByValue(Cons2).Selected = true;
                    }

                    string Cons3 = (e.Row.FindControl("lblConsultant3") as Label).Text;
                    if (ddlCons3.Items.FindByValue(Cons3) != null)
                    {
                        ddlCons3.Items.FindByValue(Cons3).Selected = true;
                    }

                    string Cons4 = (e.Row.FindControl("lblConsultant4") as Label).Text;
                    if (ddlCons4.Items.FindByValue(Cons4) != null)
                    {
                        ddlCons4.Items.FindByValue(Cons4).Selected = true;
                    }

                    string Cons5 = (e.Row.FindControl("lblConsultant5") as Label).Text;
                    if (ddlCons5.Items.FindByValue(Cons5) != null)
                    {
                        ddlCons5.Items.FindByValue(Cons5).Selected = true;
                    }

                    string Cons6 = (e.Row.FindControl("lblConsultant6") as Label).Text;
                    if (ddlCons6.Items.FindByValue(Cons6) != null)
                    {
                        ddlCons6.Items.FindByValue(Cons6).Selected = true;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void SendEmailToDMO(string tpaCode, string COMMITTEE_MEETING_DATE, DataTable dtProc)
    {
        objHighEndBAL = new HighEndBAL();
        try
        {
            string subject = string.Empty;
            string message = string.Empty;
            string cc = string.Empty;
            string to = string.Empty;

            string PACKAGE_NAME = string.Empty;
            DataTable dtS = objHighEndBAL.getHighEndInvestigationSettings(tpaCode,dtProc);
            {
                for (int i = 0; i < dtS.Rows.Count; i++)
                {
                    if(!String.IsNullOrEmpty(dtS.Rows[i]["PROCEDURE_SHORTNAME"].ToString()))
                    {
                        PACKAGE_NAME += dtS.Rows[i]["PROCEDURE_SHORTNAME"].ToString();
                    }
                    //else
                    //{
                    //    PACKAGE_NAME += dtS.Rows[i]["PROCEDURENAME"].ToString();
                    //}
                    
                    if (i != dtS.Rows.Count-1)
                    {
                        PACKAGE_NAME += ",";
                    }
                }
            }

            //PACKAGE_NAME = PACKAGE_NAME.Remove(PACKAGE_NAME.Length - 1);
            
            subject = "High End technical Committee Meet: " + COMMITTEE_MEETING_DATE;

            message = "\nSir/Madam,";
            message += "\nGreetings from CMCHISTN- ABPMJAY!";
            message += "\n\nAs per the instructions from the competent authority, the Online High-End Committee for ";
            message += PACKAGE_NAME + " under CMCHISTN will be conducted on " + COMMITTEE_MEETING_DATE + ". ";
            message += "Kindly upload all the necessary documentation in the online module immediately.";
            message += "\n\nKind Note: Last date to submit high-end cases before the day of committee meeting date till 6 PM.";

            DataTable dt = objHighEndBAL.getHighEndDMOEmailID(tpaCode);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                to = dt.Rows[i]["EMAIL"].ToString();
                if (!String.IsNullOrEmpty(to))
                {
                    new HelperBAL().EmailGenerator_MIS_TN(to, cc, subject, message);
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("SendEmailToDMO ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("SendEmailToDMO ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objHighEndBAL = null;
        }

    }
}