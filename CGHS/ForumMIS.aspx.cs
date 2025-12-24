
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
using System.Globalization;
public partial class CGHS_ForumMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int totalsize = 15;
    int CacheExp = 10;
    ForumBAL objForumBAL = null;
    HelperBAL objHelper = new HelperBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
      string Cachkey;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Server.ScriptTimeout = 200;
                ObjectDataSource1.SelectMethod = "Select";
                GridView1.DataSourceID = "ObjectDataSource1";
                ObjectDataSource1.TypeName = "HospForumMis";

                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                Lblmsg.Text = "";
                Cachkey = "HospForumMis_" + Session.SessionID;         
                if (!IsPostBack)
                {
                    try
                    {
                        GetAffiliatedProvider();

                        if (entitytype == "T")
                        {
                            FillSubjects(entitycode);
                            lblPayer.Text = "Hospital";
                        }
                        else
                        {
                            lblPayer.Text = "Payer";
                        }

                    }
                    catch (System.Exception ex)
                    {
                        Response.Write("ERROR" + ex.Message);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = DdlProvider.SelectedValue.ToString();
            string entitytype = Session["entitytype"].ToString();
            if (entitytype == "H")
            {
                FillSubjects(entitycode);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    //private bool FinalValidation()
    //{
    //    if (DdlProvider.SelectedIndex == 0)
    //    {
    //        Lblmsg.Text = "Please select TPA/Payer";
    //        return false;
    //    }

        
    //    return true;
    //}
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();
        try
        {
            soDt = (DataTable)Session["Exceldt"];
            if (soDt == null)
            {
                Lblmsg.Text = "Please Generate MIS and proceed to download";
                return;
            }
            oDt = soDt.Copy();
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
       
    } 

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        try
        {
            string entitycode = string.Empty;
            string entitytype = Session["entitytype"].ToString();
            if (entitytype == "H")
            {
                //entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedValue : string.Empty;
                entitycode = DdlProvider.SelectedValue.ToString();
                if (!(String.IsNullOrEmpty(entitycode)))
                {
                    GenerateMIS();
                }
                else
                {
                    Lblmsg.Text = "Select Hospital and Proceed !!!";
                }
                
            }
            else if (entitytype == "T")
            {
                GenerateMIS();
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
       
    } 

    protected void GridView1_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string entitytype = Session["entitytype"].ToString();
        try
        {
            if (Cache[Cachkey] == null)
            {
                GenerateMIS();
            }
            GridView1.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }   
    #endregion

    #region PRIVATE METHODS

    private void GenerateMIS()
    {
        DataTable dt = null;
        objForumBAL = new ForumBAL();

        string entitytype = Session["entitytype"].ToString();
        string entityCode = string.Empty;
        string hospCode = string.Empty;
        string threadId = null;
        string userId = null;

        int subjectCode = 0; 
        int result=0;
        if (Int32.TryParse(ddlForumSubject.SelectedValue, out result))
        {
            subjectCode = result;
        }
        

        string fromDate = string.Empty;
        string toDate = string.Empty;

        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            DateTime fDate;
            string dformat = "dd/MM/yyyy";
            if (DateTime.TryParseExact(calender1, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
            {
            }

            DateTime tDate;
            if (DateTime.TryParseExact(calender2, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
            {
            }

            fromDate = fDate.ToString();
            toDate = tDate.ToString();
        }
        else
        {
            DateTime fDate;
            string dformat = "dd/MM/yyyy";
            string currentDate = DateTime.Today.AddDays(-15).ToString(dformat);
            if (DateTime.TryParseExact(currentDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
            {
            }

            DateTime tDate;
            string tcurrentDate = DateTime.Today.AddDays(1).ToString(dformat);
            if (DateTime.TryParseExact(tcurrentDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
            {
            }

            fromDate = fDate.ToString();
            toDate = tDate.ToString();
        }

        if (entitytype == "T")
        {
            entityCode = Session["entitycode"].ToString();
            hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedValue : string.Empty;
        }
        else if (entitytype == "H")
        {
            hospCode = Session["entitycode"].ToString();
            //entityCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedValue : string.Empty;
            entityCode = DdlProvider.SelectedValue.ToString();
        }



        try
        {
            dt = new DataTable();
            dt = objForumBAL.FillForumMis(entityCode, subjectCode, hospCode, threadId, userId, fromDate, toDate);
            string Cachekey = "HospForumMis_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            Session["Exceldt"] = dt;
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }

        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            objForumBAL = null;
            //Message_entry.Text = "";
        }
    }

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            //if (Cache[keyEntityCodeCahe] == null)
            //{
            //    getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
            //    Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            //}
            //getAffTPAdT = new DataTable();
            //getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            //DdlProvider.DataSource = getAffTPAdT;
            //DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            //DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            //DdlProvider.DataBind();
            //DdlProvider.Items.Insert(0, "Select TPA");
            //DdlProvider.Items[0].Value = "0";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            DdlProvider.DataBind();
            if (entitytype == "H")
            {
                //DdlProvider.Items.Insert(0, "Select Hospital");
            }
            else
            {
                DdlProvider.Items.Insert(0, "All");
            }
            //DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;

                if (entitytype == "H")
                {
                    FillSubjects(DdlProvider.SelectedValue.ToString());
                }

            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private void FillSubjects(string entitycode)
    {
        ddlForumSubject.Items.Clear();
        objForumBAL = new ForumBAL();
        DataTable dtSubject = objForumBAL.FillForumSubject(entitycode);
        ddlForumSubject.DataSource = dtSubject;
        if (dtSubject.Rows.Count > 0)
        {
            ddlForumSubject.DataTextField = Convert.ToString(dtSubject.Columns["SubjectName"]);
            ddlForumSubject.DataValueField = Convert.ToString(dtSubject.Columns["SubjectCode"]);
            ddlForumSubject.DataBind();
        }
    }
    #endregion
}