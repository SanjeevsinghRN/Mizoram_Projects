using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;

public partial class PPN_TPA_UI_AdvancedSearchTPA : System.Web.UI.Page
{
    #region PRIVATE VARIABLE
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL=null;
    ClaimsBAL objCliamBAL = null;
    PreAuthBAL objPreauthBAL = null;
    int CacheExp = 5;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region PRIVATE METHOD
    public void FillSearchGridView()
    {
        DataTable globalDataTable = null;
        string userName = "";
        string refno = "";
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string hospcode = "";
        string status = "";
        string username = "";
        string Cachekey = "";
        string calender1 = "";
        string tablename = "";
        string calender2 = "";
        string calender3 = "";
        string package = "";
        string expecteddate = "";
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            query_main = "";
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            calender3 = txtExpectedDateSurgery.Value.Trim(); 
           // expecteddate = string.Format("{yyyy-mm-dd}", expecteddate);
            package = TxtPackage.Text.Trim();
            tablename = Session["getview"].ToString();

            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedValue.Trim();
            }
            username = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
            refno = RefNoTB.Text.Trim().ToUpper();
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                objCliamBAL = new ClaimsBAL();
                dt = objCliamBAL.FillAdvanceSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2, calender3, package);
            }
            else
            {
                // including expected date of surgery and package
                objPreauthBAL = new PreAuthBAL();
                dt = objPreauthBAL.FillAdvanceSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2, calender3, package);
            }
            Cachekey = "TPAASearch_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.Now.AddMinutes(CacheExp), TimeSpan.Zero);
            if (dt.Rows.Count < 1)
            {
                message.Text = "There is no Item to Show !!";
            }
            else
            {
                message.Text = "Search Results for given input and selected options!!";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("FillSearchGridView ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (System.Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("FillSearchGridView ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    private bool finalvalidation()
    {
        if (txtFromDate.Value != "" && txtToDate.Value != "" && txtExpectedDateSurgery.Value != "")
        {
            lblMsg.Text = "Please enter either from date and to date or expected date of surgery!!";
            return false;
        }
        return true;
    }
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "TPASearch";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                TxtPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtPackage.Attributes.Add("onpaste", "JavaScript:return false;");

                if (!IsPostBack)
                {
                    hospcodetxt.Value = Convert.ToString(Session["entitycode"]);
                    objHelperBAL = new HelperBAL();
                    TxtPname.Attributes.Add("OnKeyPress", "JavaScript:return charactervalidate(event);");
                    TxtPname.Attributes.Add("onpaste", "JavaScript:return false;");
                    RefNoTB.Attributes.Add("OnKeyPress", "JavaScript:return numcharvalidate(event);");
                    RefNoTB.Attributes.Add("onpaste", "JavaScript:return false;");
                    string entitycode = Session["entitycode"].ToString();
                    string keyEntityCodeCahe = entitycode + "_AFF";
                    DataTable getAffHospDT;
                    if (Cache[keyEntityCodeCahe] == null)
                    {
                        objNewEntityBAL = new NewEntityBAL();
                        getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                        Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromHours(1));
                    }
                    getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
                    HospitalDDL.DataSource = getAffHospDT;
                    HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                    HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                    HospitalDDL.DataBind();
                    HospitalDDL.Items.Insert(0, "  All ");
                    ListItem[] status = objHelperBAL.GetTpastatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    status = objHelperBAL.GetHospitalStatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    statusDDL.Items.Insert(0, "All status");
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "";
        try
        {
            Cachekey = "TPAASearch_" + Session.SessionID;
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
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if ((e.Row != null) && (e.Row.RowType == DataControlRowType.DataRow))
            {
                Control ctr = e.Row.Cells[0].Controls[0];
                HyperLink link = (HyperLink)ctr;
                string refno = link.Text;
                if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                {
                    link.NavigateUrl = "TPAClaimsDetails.aspx?refno=" + refno;
                }
                else
                {
                    link.NavigateUrl = "TPADetails.aspx?refno=" + refno;
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void AdvSearchBTN_Click(object sender, EventArgs e)
    {
        if (finalvalidation())
        {
            try
            {
                string userName = TxtPname.Text.Trim().ToUpper().Replace("'", "''");
                string refno = RefNoTB.Text.Trim().ToUpper();
                if ((userName.Length >= 3) || (refno.Length >= 3))
                {
                    FillSearchGridView();
                }
                else
                {
                    message.Text = "Please Enter Search input of atleast 3 Character !!";
                }
            }
            catch (HttpException ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                message.Text = Err_Text;
                appErr.Err_Log_Write("AdvSearchBTN_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                message.Text = Err_Text;
                appErr.Err_Log_Write("AdvSearchBTN_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
        }
    }
    #endregion
}

