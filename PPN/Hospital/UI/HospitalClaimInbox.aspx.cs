using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Drawing ;
using System.Configuration;
using System.Threading;
public partial class PPN_Hospital_UI_HospitalClaimInbox : BasePage
{
    #region PRIVATE FIELDS
    public  string userID = "";
    string datequery = "";
    int CacheExp = 10;
    NewEntityBAL objEntityBAL = null;
    ClaimsBAL objClaimBAL = null;
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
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

                txtRefNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");

                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HospClaimInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");
                    Page.Form.DefaultButton = BTNsearch.UniqueID;
                    userID = Session["userid"].ToString();
                    ViewState["BtnType"] = "PageLoad";
                    objHelperBAL = new HelperBAL();
                    statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());
                    FillClaimsGridView();
                    getaffTPA(userID);
                    string state = Request.QueryString["msg"] != null ? QueryStringModule.DecryptParam("msg", Request.QueryString["msg"]) : string.Empty;
                    //state = QueryStringModule.DecryptParam("msg", Request.QueryString["msg"]);
                    if (state == "yes")
                    {
                        //Response.Write("<script>window.alert('You can not submit claim request as total preauth approved amount is not more than zero')</script>");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You can not submit claim request as total preauth approved amount is not more than zero');", true);
                    }
                    if (Session["msg"].ToString().Length < 3)
                    {
                        message.Text = "";
                    }
                    else
                    {
                        message.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    
    protected void BTNunsub_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "UnSubmitted";
            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNunsub_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNunsub_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNsub_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Submitted";
            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsub_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsub_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "UnProcessed";
            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Processed";
            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }   

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HOSPClaimIbx_" + Session.SessionID;       
            if(Cache[Cachekey]==null)
            {
                FillClaimsGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;       
            lbltotal.Text = dgrdsearch.Rows.Count.ToString();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BTNsearch_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Search";
            if (FinalValidation_Search())
            {
                FillClaimsGridView();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }


    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();

        if (userName.Contains("'"))
        {
            userName = userName.Replace("'", "''");
        }
  
        if (!((userName.Length > 2) || (refno.Length > 6) || (ddltpa.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0)))
        {
            message.Text = "Please enter search input with minimum 3 characters or Select Status. !!";
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            message.Text =specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            message.Text = specialCharError + " in Name.";
            return false;
        }
       
        return true;
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //string dischargedate = dgrdsearch.DataKeys[e.Row.RowIndex].Value.ToString();

            //HyperLink Hlink = (HyperLink)e.Row.Cells[0].Controls[0];
            //DateTime dtdischargedate = Convert.ToDateTime(dischargedate);
            //DateTime currentDate = DateTime.Today;
            //if (currentDate < dtdischargedate)
            //{
            //    Hlink.Visible = false;
            //}

            HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
            string url = hyper.NavigateUrl.ToString();
            hyper.NavigateUrl = QueryStringModule.Encrypt(url);
        }
    }
    #endregion

    #region PRIVATE METHODS

    public void FillClaimsGridView()
    {
        DataTable globalDataTable = null;
        
        try
        {
            objClaimBAL = new ClaimsBAL();
            globalDataTable = new DataTable();

            string tpaName=string.Empty; 
            if (ddltpa.SelectedIndex > 0)
            {
                tpaName =  ddltpa.SelectedValue.Trim();
            }

            string btnType=ViewState["BtnType"].ToString();
            string userName = txtname.Value.Trim();
            string getview = Session["getview"].ToString();
            //globalDataTable= objClaimBAL.FillClaimsGridView(btnType,tpaName,userName,getview);
            string hospCode = Session["entitycode"].ToString();
            string userrole = Session["userrole"].ToString();
            string refNo = txtRefNo.Value.Trim();
            string claimStatus = statusDDL.SelectedIndex != 0 ? statusDDL.SelectedItem.Text : String.Empty;
            globalDataTable = objClaimBAL.GetClaimsInbox_Hospital(hospCode, userrole, btnType, tpaName, refNo, userName, claimStatus);
            string Cachekey = "HOSPClaimIbx_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            dgrdsearch.AllowSorting = true;
            if (globalDataTable.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show !!";
            }
            else
            {
                message.Text = "";
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
            objClaimBAL = null;
        }
    }

    public void getaffTPA(string userid)
    {
        DataTable getAffTPAdT=null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            objEntityBAL = new NewEntityBAL();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
                objEntityBAL.getaffTPA(entitycode);
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "  All ");
        }
        finally
        { 
        if(getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }   
    #endregion

    
}
