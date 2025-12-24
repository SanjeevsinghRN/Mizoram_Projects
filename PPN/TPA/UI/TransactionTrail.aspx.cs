using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
public partial class UI_GenTPAinbox : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    NewEntityBAL objNewEntityBAL = null;
    ClaimsBAL objClaimsBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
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
                objClaimsBAL = new ClaimsBAL();
                globalDataTable = objClaimsBAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch);
                lblmsg = "Claims";
            }
            else
            {
                objPreAuthBAL = new PreAuthBAL();
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    lblmsg = "Intimation";
                }
                else
                {
                    lblmsg = "Preauth";
                }
                globalDataTable = objPreAuthBAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch);
            }
            Cachekey = "TPATT_" + Session.SessionID;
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
            appErr.Err_Log_Write("FillClaimsGridView ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    public void getAffHospitals()
    {
        string entitycode = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;
        try
        {
            entitycode = Session["entitycode"].ToString();
            keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffHospDT;
            ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "Select Hospital");
            ddltpa.Items[0].Value = "0";
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("getAffHospitals ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lbltotal.Text = Err_Text;
            appErr.Err_Log_Write("getAffHospitals ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }
    #endregion

    #region EVENT FUNCTION
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            if (!IsPostBack)
            {
                Page.Form.DefaultButton = this.ImageButton1.UniqueID;

                ViewState["issearch"] = "false";
                FillClaimsGridView();
                getAffHospitals();
                string entitycode = Convert.ToString(Session["entitycode"]);
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    BtnPreAuth.Text = "Intimation";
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

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "";
        try
        {
            Cachekey = "TPATT_" + Session.SessionID;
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

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((ddltpa.SelectedIndex > 0) || (txtname.Value.Trim().Length > 2))
            {
                ViewState["issearch"] = "true";
                FillClaimsGridView();
            }
            else
            {
                lbltotal.Text = "Please Either select Hospital or Enter Patient Name !!";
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        string Cachekey = "";
        DataTable soDt = null;
        DataTable oDt = null;
        objHelperBAL = new HelperBAL();
        try
        {
            Cachekey = "TPATT_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();

            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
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
    #endregion
}



