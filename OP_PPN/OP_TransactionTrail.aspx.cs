/*'**************************************************************************************************
'   File Name			: OP_TransactionTrail.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: OP_TransactionTrail Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
*                       Shyjith                  Initial webform and Logic Design for OP_TransactionTrail
*   26/10/2012          Santhosh                 Coding
' **************************************************************************************************/
using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
using System.Threading;
public partial class OP_PPN_OP_TransactionTrail : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    NewEntityBAL objNewEntityBAL = null;
    OPClaimsBAL objOPClaimsBAL = null;
    OPPreAuthBAL objOPPreAuthBAL = null;
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTION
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
                if (!IsPostBack)
                {
                    Page.Form.DefaultButton = this.ImageButton1.UniqueID;

                    ViewState["issearch"] = "false";

                    getProviderDetails();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    objMasterTypeBAL = new MasterTypeBAL();
                    string mastertypecode = "DCPRE";
                    string mastertypeentitycode = "HSPRINT";
                    string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
                    if (IsDcPreauthEnable.Equals("NO"))
                    {
                        BtnPreAuth.Visible = false;
                        ViewState["btntype"] = "c";
                    }
                    else
                    {
                        ViewState["btntype"] = "p";
                    }
                    FillClaimsGridView();
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        try
        {
            HelperBAL objhelper = new HelperBAL();
            string specialCharError = objhelper.SpecialCharacterErrorMsg();
            string name = txtname.Value.Trim();
            if (name.Length > 0)
            {
                if (!objhelper.checkSpecialChar((name)))
                {
                    lbltotal.Text = specialCharError + " in Patient Name.";
                    return;
                }
            }

            if ((ddltpa.SelectedIndex > 0) || (txtname.Value.Trim().Length > 2))
            {
                ViewState["issearch"] = "true";
                FillClaimsGridView();
            }
            else
            {
                lbltotal.Text = "Please Either select Hospital or Enter Patient Name.";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnPreAuth_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "p";
            ViewState["issearch"] = "false";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("BtnPreAuth_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("BtnPreAuth_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string Cachekey = "";
        DataTable soDt = null;
        DataTable oDt = null;
        objHelperBAL = new HelperBAL();
        try
        {
            Cachekey = "OP_TPATT_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();

            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["DCNAME"].ColumnName = "DCNAME";
            oDt.Columns["USERID"].ColumnName = "Requested By";
            oDt.Columns.Remove("TYPE");
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=Transaction.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (soDt != null) soDt.Dispose();
            if (oDt != null) oDt.Dispose();
        }
    }

    protected void BtnClaims_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "c";
            ViewState["issearch"] = "false";
            FillClaimsGridView();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("BtnClaims_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("BtnClaims_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "";
        try
        {
            Cachekey = "OP_TPATT_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            dgrdsearch.DataSource = (DataTable)Cache[Cachekey];
            dgrdsearch.PageIndex = e.NewPageIndex;
            dgrdsearch.DataBind();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    #endregion

    #region PRIVATE METHOD
    public void FillClaimsGridView()
    {
        string lblmsg = "";
        DataTable globalDataTable = null;
        string Cachekey = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string username = txtname.Value.Trim().ToUpper();
            string tpaname = "";
            string searchQuery = "";
            string datequery = "";
            bool issearch = false;
            string tablename = Session["getview"].ToString();
            string userrole = Convert.ToString(Session["userrole"]);
            if (Convert.ToString(ViewState["issearch"]).Equals("true"))
            {
                if (username.Contains("'"))
                {
                    username = username.Replace("'", "''");
                }
                if (username.Length > 2)
                {
                    issearch = true;
                }
                if (ddltpa.SelectedIndex > 0)
                {
                    issearch = true;
                    tpaname = ddltpa.SelectedItem.Value.Trim();
                }
            }
            if (Convert.ToString(ViewState["btntype"]).Equals("c"))
            {
                objOPClaimsBAL = new OPClaimsBAL();
                globalDataTable = objOPClaimsBAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch, userrole);
                lblmsg = "Claims";
            }
            else
            {
                objOPPreAuthBAL = new OPPreAuthBAL();
                lblmsg = "Preauth";
                globalDataTable = objOPPreAuthBAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch, userrole);
            }
            Cachekey = "OP_TPATT_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.DataSource = globalDataTable;
            dgrdsearch.DataBind();
            dgrdsearch.AllowSorting = true;
            lbltotal.Text = lblmsg;
            if (globalDataTable.Rows.Count < 1)
            {
                lbltotal.Text = lblmsg + ": There is no Item to Show";
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("FillClaimsGridView ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
    }

    private void getProviderDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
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

            ddltpa.DataSource = getAffHospDT;
            ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "All");
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }
    #endregion

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}
