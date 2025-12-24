using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Configuration;
using OfficeOpenXml;

public partial class Dashboard_HospitalProfile : System.Web.UI.Page
{
    #region PRIVATE FIELD
    DashboardBAL ObjpanTaxHosBAL = new DashboardBAL();
   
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
            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            else
            {
                Lblmsg.Text = "";
                               
                if (!IsPostBack)
                {

                    string userRole = Convert.ToString(Session["userrole"]);

                    //string Cachekey = "HospitalProfile" + Session.SessionID;
                    //Cache.Remove(Cachekey);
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
    }
   
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        Lblmsg.Text = "";
        try
        {   

            if (txtSearch.Text.Length < 3)
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }
            else if (txtSearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search Text.";
            }
            else
            {
                FillGridView();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillGridView()
    {
        DataSet ds = null;
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            string userRole = Convert.ToString(Session["userrole"]);
            ds = new DataSet();
            ds = ObjpanTaxHosBAL.FillHospitalProfile(entitycode, userid, userRole, txtSearch.Text);
            string Cachekey = "HospitalProfile" + Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, ds.Tables[0], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GVhospProfile.DataSource = ds.Tables[0];
            GVhospProfile.DataBind();

            Cachekey = "HospitalCases" + Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, ds.Tables[1], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GVhopCases.DataSource = ds.Tables[1];
            GVhopCases.DataBind();

            if (ds.Tables[0].Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!!";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
 
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string Cachekey = "";
        string strBody = "";
        try
        {
            
            entitytype = Session["entitytype"].ToString();


           

            //Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            //Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            //Response.Write(strBody);
            //Response.End();

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                Cachekey = "HospitalProfile" + Session.SessionID;
                if (Cache[Cachekey] == null)
                {
                    FillGridView();
                }


                soDt = (DataTable)Cache[Cachekey];
                oDt = soDt.Copy();
                strBody = objHelperBAL.DataTable2ExcelString(oDt);
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("HospitalProfile");
                workSheet.Cells["A1"].LoadFromDataTable(oDt, true, OfficeOpenXml.Table.TableStyles.None);
                workSheet.Cells[1, 1, 1, oDt.Columns.Count].Style.Font.Bold = true;
                workSheet.Tables[0].ShowFilter = false;
                               
                Cachekey = "HospitalCases" + Session.SessionID;
                soDt = (DataTable)Cache[Cachekey];
                oDt = soDt.Copy();
                strBody = objHelperBAL.DataTable2ExcelString(oDt);
                workSheet = excelPackage.Workbook.Worksheets.Add("Reports");
                workSheet.Cells["A1"].LoadFromDataTable(oDt, true, OfficeOpenXml.Table.TableStyles.None);
                workSheet.Cells[1, 1, 1, oDt.Columns.Count].Style.Font.Bold = true;
                workSheet.Tables[0].ShowFilter = false;

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", string.Format("attachment;  filename={0}", "MISReport.xlsx"));
                Response.BinaryWrite(excelPackage.GetAsByteArray());
                Response.Flush();
                Response.End();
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
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    #endregion

}
