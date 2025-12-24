using RN.CLAIM_MODEL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospEmpanel_HEM_Incentive_Scoring_Dashboard : System.Web.UI.Page
{
    HEM_Model objModel_HEM = new HEM_Model();
    Common_Model objModel_Common = new Common_Model();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string specialCharError = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                txtHospType.Attributes["autocomplete"] = "off";
                pnlSearchFilter.Visible = true;
                if (ViewState["TabFilter"] == null)
                {
                    ViewState["TabFilter"] = "Registration";
                }
                FillHEM_RegistrationGridView(ViewState["TabFilter"].ToString());
                DataTable DtResponse_District = new DataTable();
                string strResponse_District = objModel_Common.GetAllDistrict("15", out DtResponse_District);
                if (strResponse_District.ToLower() == "success")
                {
                    if (DtResponse_District.Rows.Count > 0)
                    {
                        ViewState["BIS_DISTRICT"] = DtResponse_District;
                        Ddl_vDistrict.DataSource = DtResponse_District;
                        Ddl_vDistrict.DataTextField = "DISTRICT_NAME";
                        Ddl_vDistrict.DataValueField = "DISTRICT_CODE";
                        Ddl_vDistrict.DataBind();
                        Ddl_vDistrict.Items.Insert(0, new ListItem("Select", "0"));
                        Ddl_vDistrict.SelectedValue = "0";
                    }
                }

                if (Request.QueryString["page"] != null)
                {
                    string pageno = Request.QueryString["page"].ToString();
                    string tabID = string.Empty;
                }
                ViewState["HID"] = "0";
                if (Session["userRole"] != null)
                {
                    string userRole = Session["userRole"].ToString();
                    ViewState["UserRole"] = userRole;
                    hfUserRole.Value = userRole;
                }
            }
            catch (Exception ex)
            {
                LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
                appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
        }
    }

    protected void btnsearch_ServerClick(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            if (FinalValidation_Search())
            {
                string hospRefNo = txtHospRefNo.Text.Trim().ToUpper();
                string hospName = txtHospname.Text.Trim();
                string hospCode = txtHospCode.Text.Trim();
                string district = Ddl_vDistrict.SelectedItem.Text;
                string email = txtEmailName.Text.Trim();
                string phoneNo = txtMobile.Text.Trim();
                string hospType = txtHospType.Text.Trim();

                ViewState["PreAuth_BtnType"] = "Search";
                string btntype = Convert.ToString(ViewState["PreAuth_BtnType"]);

                if (!((hospRefNo.Length > 2) || (hospName.Length > 6) || (hospCode.Length > 2) || (district.Length > 2) || (email.Length > 2) || (phoneNo.Length > 2) || (hospType.Length > 2)))
                {
                    message.Text = "Please enter search input with minimum 7 characters or Select Payer.";
                }
                else
                {

                    string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                    globalDataTable = new DataTable();
                    globalDataTable = objModel_HEM.GetHospitalEmpanelmentSearchData(hospRefNo, hospName, hospCode, district, email, phoneNo, hospType);
                    if (globalDataTable.Rows.Count < 1)
                    {
                        message.Text = "There is no Item to Show.";
                        dgrdsearch.DataSource = null;
                        dgrdsearch.DataBind();
                    }
                    else
                    {
                        message.Text = "";
                        if (ViewState["PageIndex"] != null)
                        {
                            dgrdsearch.PageIndex = Convert.ToInt32(ViewState["PageIndex"]);
                        }

                        dgrdsearch.PageSize = 10;
                        dgrdsearch.AllowPaging = true;
                        dgrdsearch.DataSource = globalDataTable;
                        dgrdsearch.DataBind();
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private bool FinalValidation_Search()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string hospRefNo = txtHospRefNo.Text.Trim().ToUpper();
        string hospName = txtHospname.Text.Trim();
        string hospCode = txtHospCode.Text.Trim();
        string district = Ddl_vDistrict.SelectedValue.Trim();
        string email = txtEmailName.Text.Trim();
        string phoneNo = txtMobile.Text.Trim();
        string hospType = txtHospType.Text.Trim();

        if (!((hospRefNo.Length > 2) || (hospName.Length > 2) || (hospCode.Length > 2) || (district.Length > 2) || (email.Length > 2) || (phoneNo.Length > 2) || (hospType.Length > 2)))
        {
            message.Text = "Please enter search input with a minimum of 3 characters or select a district.";
            return false;
        }
        if (hospRefNo.Length > 0 && !objHelperBAL.checkRefNo(hospRefNo))
        {
            message.Text = specialCharError + " in Hospital Reference Number.";
            return false;
        }
        if (hospName.Length > 0 && !objHelperBAL.checkSpecialChar(hospName))
        {
            message.Text = specialCharError + " in Hospital Name.";
            return false;
        }
        if (hospCode.Length > 0 && !objHelperBAL.checkRefNo(hospCode))
        {
            message.Text = specialCharError + " in Hospital Code.";
            return false;
        }
        if (email.Length > 0 && !objHelperBAL.IsEmail(email))
        {
            message.Text = "Invalid email format.";
            return false;
        }
        if (phoneNo.Length > 0 && !objHelperBAL.checkNumeric(phoneNo))
        {
            message.Text = "Phone number should contain only digits.";
            return false;
        }
        if (hospType.Length > 0 && !objHelperBAL.checkSpecialChar(hospType))
        {
            message.Text = specialCharError + " in Hospital Type.";
            return false;
        }
        return true;
    }


    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable globalDataTable = null;
            string buttonType = "UnProcessed";
            globalDataTable = new DataTable();
            globalDataTable = objModel_HEM.LoadIncentivesEmpanelmentRecords(buttonType);
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show.";
            }
            else
            {
                message.Text = "";
                if (ViewState["PageIndex"] != null)
                {
                    //dgrdsearch.PageIndex = Convert.ToInt32(ViewState["PageIndex"]);
                    dgrdsearch.PageIndex = 0;
                }

                dgrdsearch.PageSize = 10;
                dgrdsearch.AllowPaging = true;
                dgrdsearch.DataSource = globalDataTable;
                dgrdsearch.DataBind();
            }
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnreceived_ServerClick(object sender, EventArgs e)
    {
        try
        {
            DataTable globalDataTable = null;
            string buttonType = "Processed";
            globalDataTable = new DataTable();
            globalDataTable = objModel_HEM.LoadIncentivesEmpanelmentRecords(buttonType);
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show.";
            }
            else
            {
                message.Text = "";
                if (ViewState["PageIndex"] != null)
                {
                    // dgrdsearch.PageIndex = Convert.ToInt32(ViewState["PageIndex"]);
                    dgrdsearch.PageIndex = 0;
                }

                dgrdsearch.PageSize = 10;
                dgrdsearch.AllowPaging = true;
                dgrdsearch.DataSource = globalDataTable;
                dgrdsearch.DataBind();
            }
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnreceived_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnreceived_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnreceived_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void btnall_ServerClick(object sender, EventArgs e)
    {
        try
        {
            DataTable globalDataTable = null;
            string buttonType = "AllTransaction";
            globalDataTable = new DataTable();
            globalDataTable = objModel_HEM.LoadIncentivesEmpanelmentRecords(buttonType);
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show.";
            }
            else
            {
                message.Text = "";
                if (ViewState["PageIndex"] != null)
                {
                    //dgrdsearch.PageIndex = Convert.ToInt32(ViewState["PageIndex"]);
                    dgrdsearch.PageIndex = 0;
                }

                dgrdsearch.PageSize = 10;
                dgrdsearch.AllowPaging = true;
                dgrdsearch.DataSource = globalDataTable;
                dgrdsearch.DataBind();
            }
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    private void FillHEM_RegistrationGridView(string tabname)
    {
        DataTable globalDataTable = null;

        try
        {
            string userRole = Session["userRole"].ToString();
            if (objModel_HEM == null)
            {
                objModel_HEM = new HEM_Model();
            }
            switch (userRole)
            {
                case "SVC":
                    globalDataTable = objModel_HEM.GetIncentiveScoringDetails();
                    break;
                default:
                    globalDataTable = new DataTable();
                    break;
            }
            string hospCode = Convert.ToString(Session["entitycode"]);
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show.";
                dgrdsearch.PageSize = 10;
                dgrdsearch.AllowPaging = true;
                dgrdsearch.DataSource = null;
                dgrdsearch.DataBind();
            }
            else
            {
                message.Text = "";
                if (ViewState["PageIndex"] != null)
                {
                    dgrdsearch.PageIndex = Convert.ToInt32(ViewState["PageIndex"]);
                }

                dgrdsearch.PageSize = 10;
                dgrdsearch.AllowPaging = true;
                dgrdsearch.DataSource = globalDataTable;
                dgrdsearch.DataBind();

            }
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            message.Text = "An error occurred while fetching data.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-FillHEM_RegistrationGridView ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                    string status = e.Row.Cells[7].Text.Trim();
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[1].Controls[0];
                    string rrefno = hypreffno.Text.Trim();
                    if (userRole == "SVC")
                    {
                        hypreffno.NavigateUrl = "../HospEmpanel/HEM_Incentive_Scoring_Details.aspx?refno=" + rrefno;
                        hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_RowDataBound -> " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void btnGo_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string refno = btn.CommandArgument;
            string userRole = Session["userRole"] != null ? Session["userRole"].ToString() : "";

            string url = string.Empty;

            if (userRole == "SVC")
            {
                url = "../HospEmpanel/HEM_Incentive_Scoring_Details.aspx?refno=" + refno;
            }

            string encryptedUrl = QueryStringModule.Encrypt(url);
            Response.Redirect(encryptedUrl, false);
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-btnGo_Click -> " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }



    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            ViewState["PageIndex"] = e.NewPageIndex;
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = "An unexpected error occurred. Please inform the IT team.";
            appErr.Err_Log_Write("HEM_Incentive_Scoring_Dashboard-dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void dgrdsearch_PageIndexChanged(object sender, EventArgs e)
    {
    }
    protected void TabChanged(object sender, CommandEventArgs e)
    {
        string selectedTab = e.CommandArgument.ToString();
        ViewState["TabFilter"] = selectedTab;
        ViewState["ActiveTab"] = selectedTab;
        ViewState["PageIndex"] = 0;
        dgrdsearch.PageIndex = 0;
        FillHEM_RegistrationGridView(selectedTab);
    }
    protected void btnReset_ServerClick(object sender, EventArgs e)
    {
        txtHospRefNo.Text = string.Empty;
        txtHospname.Text = string.Empty;
        txtHospCode.Text = string.Empty;
        txtEmailName.Text = string.Empty;
        txtMobile.Text = string.Empty;
        txtHospType.Text = string.Empty;
        Ddl_vDistrict.ClearSelection();
        FillHEM_RegistrationGridView(ViewState["TabFilter"].ToString());
        message.Text = string.Empty;
        ViewState["PageIndex"] = 0;
        dgrdsearch.PageIndex = 0;

    }
}