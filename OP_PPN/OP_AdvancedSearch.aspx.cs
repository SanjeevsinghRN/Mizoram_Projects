/*'**************************************************************************************************
'   File Name			: OP_AdvancedSearch
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Advance Search for OP PreAuth/Cliams 
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 16/10/2012           Radha                   Released
 
 * **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class OP_PPN_OP_AdvancedSearch : System.Web.UI.Page
{

    #region PRIVATE VARIABLE
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    OPClaimsBAL objOPClaimsBAL = null;
    int CacheExp = 5;
    MasterTypeBAL objMasterTypeBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OPAdvanceSearchDt";
                dgrdsearch.DataSourceID = "ObjectDataSource1";

                TxtPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtPackage.Attributes.Add("onpaste", "JavaScript:return false;");
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    //string entitycode = Convert.ToString(Session["entitycode"]);
                    HidEntityType.Value = entitytype;
                    objHelperBAL = new HelperBAL();
                    objMasterTypeBAL = new MasterTypeBAL();
                    string mastertypecode = "DCPRE";
                    string mastertypeentitycode = "HSPRINT";
                    string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        RequestTypeDDL.SelectedItem.Text = "Claims";
                        RequestTypeDDL.Enabled = false;
                    }

                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        dgrdsearch.Columns[3].Visible = false;
                        lblEntityTypeLabel.Text = "Payer/TPA";
                        GetAffiliatedTPA();
                        //Commented by Nithya on 10-12-2013
                        /*ListItem[] status = objHelperBAL.GetAllTpaHospitalStatus();
                        foreach (ListItem item in status)
                        {
                            statusDDL.Items.Add(item.Text);
                        }*/
                        //added by Nithya on 10-12-2013
                        statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
                    }
                    else if (entitytype.Equals("T"))
                    {
                        dgrdsearch.Columns[2].Visible = false;
                        lblEntityTypeLabel.Text = "Hospital";
                        LoadDCDetails();
                        //Commented by Nithya on 10-12-2013
                        /*ListItem[] status = objHelperBAL.GetAllTpaHospitalStatus();
                        foreach (ListItem item in status)
                        {
                            statusDDL.Items.Add(item.Text);
                        }*/
                        //added by Nithya on 10-12-2013
                        statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
                    }
                    //Commented by Nithya on 10-12-2013
                    //statusDDL.Items.Insert(0, "All status");
                    hospcodetxt.Value = Convert.ToString(Session["entitycode"]);
                                    
                     TxtPname.Attributes.Add("onpaste", "JavaScript:return false;");                
                    RefNoTB.Attributes.Add("onpaste", "JavaScript:return false;");
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
  
    protected void AdvSearchBTN_Click(object sender, EventArgs e)
    {
        try
        {
            string userName = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
            string refno = RefNoTB.Text.Trim().ToUpper();
            if ((userName.Length > 2) || (refno.Length > 2))
            {
                objHelperBAL = new HelperBAL();
                string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (TxtPname.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPname.Text))
                {
                    message.Text = specialCharError + " in Patient Name.";
                    return;
                }
                if (RefNoTB.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(RefNoTB.Text))
                {
                    message.Text = specialCharError + " in Ref Id.";
                    return;
                }
                if (txtFromDate.Value.Length == 10 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
                {
                    message.Text = "DOB format is wrong.";
                    return;
                }
                FillSearchGridView();

            }
            else
            {
                message.Text = "Please Enter Search input of atleast 3 Character.";
            }

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("AdvSearchBTN_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("AdvSearchBTN_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if ((e.Row != null) && (e.Row.RowType == DataControlRowType.DataRow))
            {
                string HID = dgrdsearch.DataKeys[e.Row.RowIndex].Value.ToString();
                Control ctr = e.Row.Cells[0].Controls[0];
                HyperLink link = (HyperLink)ctr;
                string refno = link.Text;
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    if (e.Row.Cells[4].Text.ToString()  !="UNSUBMITTED")
                    {
                        //link.NavigateUrl = "~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno + "&HID=" + HID;
                        link.NavigateUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno) ;
                    }
                    else
                    {
                        link.NavigateUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno);
                    }
                }
                else
                {
                    link.NavigateUrl = QueryStringModule.Encrypt("~/OP_PPN/OP_PreAuthProcessView.aspx?refno=" + refno);
                }
                if (e.Row.Cells[6].Text.ToString().Equals("&nbsp;"))
                {
                    e.Row.Cells[6].Text = "0.00";
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "";
        try
        {
            Cachekey = "OPAdvanceSearch_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillSearchGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region PRIVATE METHOD
    public void FillSearchGridView()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userName = "";
        string refno = "";  
        string hospcode = "";
        string status = "";
        string username = "";
        string Cachekey = "";
        string calender1 = "";      
        string calender2 = "";        
        string package = "";       
        DataTable dt = null;
        objOPClaimsBAL = new OPClaimsBAL();
        try
        {
            dt = new DataTable();           
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            package = TxtPackage.Text.Trim();
            if (TpaDDL.SelectedIndex > 0)
            {
                hospcode = TpaDDL.SelectedValue.Trim();
            }
            username = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
            refno = RefNoTB.Text.Trim().ToUpper();
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dt = objOPClaimsBAL.FillAdvanceClaimSearch(hospcode, status, username, refno, calender1, calender2, package, entitytype, entitycode);
            }
            else
            {
                dt = objOPClaimsBAL.FillAdvancePreAuthSearch(hospcode, status, username, refno, calender1, calender2, package, entitytype, entitycode);
            }
            Cachekey = "OPAdvanceSearch_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            if (dt.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show.";
            }
            else
            {
                message.Text = "Search Results for given input and selected options.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("FillSearchGridView ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("FillSearchGridView ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadDCDetails()
    {
       
        DataTable getAffHospDT = new DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_OP_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.GetDiagnosticCenterDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }
            TpaDDL.DataSource = getAffHospDT;
            TpaDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            TpaDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            TpaDDL.DataBind();
            TpaDDL.Items.Insert(0, "All");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private void GetAffiliatedTPA()
    {       
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();        
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_DC_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            TpaDDL.DataSource = getAffTPAdT;
            TpaDDL.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            TpaDDL.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            TpaDDL.DataBind();
            TpaDDL.Items.Insert(0, "Select TPA");
            TpaDDL.Items[0].Value = "0";
            if (TpaDDL.Items.Count < 3)
            {
                TpaDDL.ClearSelection();
                TpaDDL.Enabled = false;
                TpaDDL.SelectedIndex = 1;
            }
        }
        finally
        {
            getAffTPAdT.Dispose();        
        }
    }
    #endregion
}
