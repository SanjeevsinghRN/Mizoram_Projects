using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Threading; 

public partial class CGHS_InwardCasesInbox : System.Web.UI.Page
{
    #region PUBLIC FIELDS
    int cacheExp = 5;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ClaimsBAL objClaimsBAL = null;

    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = new HelperBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string userID = "";
        string userrole = "";
        string entitycode = "";
        string entitytype = "";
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
                txtUrnNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtCardNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");

                //Btnsearch.Attributes.Add("OnClick", "javascript:return Validatesearch();");
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "InwardCasesIbx";
                GridDraft.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    userID = Convert.ToString(Session["userid"]);
                    entitycode = Session["entitycode"].ToString();
                    entitytype = Session["entitytype"].ToString();
                    userrole = Convert.ToString(Session["userrole"]);
 

                    ViewState["BtnType"] = "UnProcessed";

                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        Lblmsg.Text = Convert.ToString(Session["msg"]);
                        Session["msg"] = "";
                    }
                    getaffTPA(entitycode);
                    string payercode = ddltpa.SelectedValue.Trim();  
                    string userRole = Session["userRole"].ToString();
                    if (entitytype.Equals("H"))
                    {
                        DDLtpaZone.Visible = false;
                    }
                    else
                    {
                        payercode = Session["entitycode"].ToString();
                        fillZone(payercode);
                    }
                    FillPreauthDraft();

                    int pageIndex = 0;
                    if (Session["InwardCases_PageIndex"] != null)
                    {
                        pageIndex = Convert.ToInt32(Session["InwardCases_PageIndex"]);
                    }
                    else
                    {
                        pageIndex = 0;
                    }
                    GridDraft.PageIndex = pageIndex;

                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Search";
            //if (FinalValidation_Search())
            {
                FillPreauthDraft();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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

        if (!((userName.Length > 2) || (refno.Length > 2) || (ddltpa.SelectedIndex > 0)))
        {
            Lblmsg.Text = "Please enter search input with minimum 3 characters. !!";
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            Lblmsg.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            Lblmsg.Text = specialCharError + " in Name.";
            return false;
        }

        return true;
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected void GridDraft_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "InwardCasesIbx_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillPreauthDraft();
            }

            GridDraft.PageIndex = e.NewPageIndex;
            Session["InwardCases_PageIndex"] = GridDraft.PageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridDraft_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void fillZone(string Payercode)
    {
        objZoneBAL = new ZoneBAL();
        bool isfound = false;
        DataTable zonedt = null;
        try
        {
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Contains(Payercode))//TPA SHOULD COME FROM DDL
                {
                    isfound = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (int j = 0; j < Zonename.Length; j++)
                    {
                        DDLtpaZone.Items.Insert(j, Zonename[j]);
                        DDLtpaZone.Items[j].Value = Zonename[j];
                    }
                    break;
                }
            }

            if (!isfound)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = zonedt.Columns[0].ToString();
                DDLtpaZone.DataValueField = zonedt.Columns[0].ToString();
                DDLtpaZone.DataBind();
            }
            DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            DDLtpaZone.Items[0].Value = "0";
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }

    public void getaffTPA(string userID)
    {
        //hospOdr["entitycode"].ToString();
        string entitycode = userID;
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, " All ");
            if (ddltpa.Items.Count < 3)
            {
                //ddltpa.SelectedItem.Text = "SAST";
                ddltpa.ClearSelection();
                ddltpa.SelectedIndex = 1;
                ddltpa.Enabled = false;
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            objNewEntityBAL = null;
        }
    }


    private string ValidateDates()
    {
        int totalsize = 15;//default last 15 Days
        string entitytype = Session["entitytype"].ToString();
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();

            Lblmsg.Text = "This is the report between " + fromdate + " and " + tilldate + "";
            return dateQuery;
        }
        else
        {

            Lblmsg.Text = "iSprint System usage report for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }

    private void FillPreauthDraft()
    {
        DataTable dt = null;
        objClaimsBAL = new ClaimsBAL();
        try
        {
            string btnType = ViewState["BtnType"].ToString();
            string hospCode = string.Empty;
            string tpaCode = string.Empty;
            string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Value : string.Empty;
            string userrole = Session["userrole"].ToString();
            string name = txtname.Value.Trim();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();

            string FromDate = string.Empty;
            string ToDate = string.Empty;
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }

            if (Session["entitytype"].ToString().Equals("H"))
            {
                 hospCode = Session["entitycode"].ToString();
                 tpaCode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;
            }
            else
            {
                hospCode = ddltpa.SelectedIndex > 0 ? ddltpa.SelectedValue.Trim() : string.Empty;  
                tpaCode = Session["entitycode"].ToString();
            }

            string dateSearchCommand = ValidateDates();
            dt = objClaimsBAL.GetInwardCasesInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnNo, cardNo, FromDate, ToDate);

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show.";
            }
            string cacheKey = "InwardCasesIbx_" + Session.SessionID;
            Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillPreauthDraft ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillPreauthDraft ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objClaimsBAL=null;
        }
    }

    #endregion
}
