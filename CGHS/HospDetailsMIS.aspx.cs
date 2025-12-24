using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
public partial class CGHS_HospDetailsMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    NewEntityBAL objNewEntityBAL = null;
    ClaimsBAL objClaimsBaL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        NewEntityBAL objNewEntityBAL = null;
        DataTable hospDT = null;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                //Http Execution Timeout 
                Server.ScriptTimeout = 300;

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PPNHospDetailMIS";
                GVHospDetails.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    hospDT = new DataTable();
                    if (entitytype == "T")
                    {
                        string cachekey = entitycode + "_AFF";
                        if (Cache[cachekey] == null)
                        {
                            //Payer.getAffEntities(entitycode, entitytype);
                            objNewEntityBAL.getAffEntities(entitycode, entitycode);
                        }
                        hospDT = (DataTable)Cache[cachekey];
                        Ddlhosp.DataSource = hospDT;
                        Ddlhosp.DataTextField = Convert.ToString(hospDT.Columns[1]);
                        Ddlhosp.DataValueField = Convert.ToString(hospDT.Columns[0]);
                        Ddlhosp.DataBind();
                    }
                    else
                    {

                        hospDT = (DataTable)Application["AllHospitals"];
                        Ddlhosp.DataSource = hospDT;
                        Ddlhosp.DataTextField = Convert.ToString(hospDT.Columns[1]);
                        Ddlhosp.DataValueField = Convert.ToString(hospDT.Columns[0]);
                        Ddlhosp.DataBind();
                    }
                    Ddlhosp.Items.Insert(0, "Select Hospital");
                    Ddlhosp.Items[0].Value = "0";

                    ViewState["msg"] = "Hospital";
                    FillMIS();

                }

            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            objNewEntityBAL = null;
            if (hospDT!=null)
            {
                hospDT.Dispose();
            }
        }
    }

    protected void BtnDownload_Click(object sender, EventArgs e)
    {
        DataTable oDt1 = null;
        DataTable oDt = null;

        try
        {
            oDt = new DataTable();
            oDt1 = new DataTable();
            string Cachekey = "PPNHospDetailMIS_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillMIS();
            }
            oDt1 = (DataTable)Cache[Cachekey];
            oDt = oDt1.Copy();

            if (Convert.ToString(ViewState["msg"]) == "Hospital")
            {
                oDt.Columns.Remove("HOSPCODE");
                oDt.Columns.Remove("HOSPCODE1");
                oDt.Columns.Remove("HOSPITALMD");

                oDt.Columns["HOSPNAME"].ColumnName = "Provider";
                oDt.Columns["ADDRESS"].ColumnName = "Address";
                oDt.Columns["LOC"].ColumnName = "Location";
                oDt.Columns["PHONE"].ColumnName = "Contact No.";
                oDt.Columns["DMO"].ColumnName = "PreAuthorizer";


                oDt.Columns["PREAUTHCNT"].ColumnName = "#Preauth";
                oDt.Columns["APPROVERDPREAUTH"].ColumnName = "#Approved";
                oDt.Columns["DENIEDPREAUTH"].ColumnName = "#Denied";
                oDt.Columns["NEEDMOREINFOPREAUTH"].ColumnName = "#Need More Info";
                oDt.Columns["CANCELLEDPREAUTH"].ColumnName = "#Cancelled";
                oDt.Columns["TOTALPREAUTHAPPAMOUNT"].ColumnName = "Total Preauth App. Amt.";

                oDt.Columns["INFOSUBMITTEDPREAUTH"].ColumnName = "#Info Submitted";
                oDt.Columns["ENHANCEDPREAUTH"].ColumnName = "#Enhanced";
                oDt.Columns["ENHANCEPREAUTH"].ColumnName = "#Enhance";
                oDt.Columns["RECONSIDERPREAUTH"].ColumnName = "#Reconsider";
                oDt.Columns["RECONSIDERCLAIMS"].ColumnName = "#Reconsider Claims";
                oDt.Columns["INFOSUBMITTEDCLAIMS"].ColumnName = "#Info Submitted Claims";

                oDt.Columns["CLAIMCOUNT"].ColumnName = "#Claims";
                oDt.Columns["UNSUBMITTEDCLAIMS"].ColumnName = "#Unsubmitted";
                oDt.Columns["APPROVERDCLAIM"].ColumnName = "#Approved Claims";
                oDt.Columns["DENIEDCLAIM"].ColumnName = "#Denied Claims";
                oDt.Columns["NEEDMOREINFOCLAIM"].ColumnName = "#Need More Info Claims";
                oDt.Columns["CANCELLEDCLAIM"].ColumnName = "#Cancelled Claims";
                oDt.Columns["TOTALCLAIMAPPAMOUNT"].ColumnName = "Total Claims App. Amt.";
                oDt.Columns["PAIDCLAIMS"].ColumnName = "#Paid Claims";
                oDt.Columns["PAIDAMOUNT"].ColumnName = "Total Paid Amt.";
                oDt.Columns["SURGEORYDONE"].ColumnName = "#Surgeory Done";
                oDt.Columns["EXPIRED"].ColumnName = "#Expired";
            }
            else
            {
                oDt.Columns.Remove("ORDYEAR");
                oDt.Columns.Remove("ORDMON");
              
                oDt.Columns["MONTH1"].ColumnName = "Month-Year";
                oDt.Columns["CASES"].ColumnName = "#Cases";
                oDt.Columns["APPROVERDCASES"].ColumnName = "#Approved";
                oDt.Columns["ENHANCEDCASES"].ColumnName = "#Enhanced";
                oDt.Columns["NEEDMOREINFOCASES"].ColumnName = "#Need More Info";


                oDt.Columns["DENIEDCASES"].ColumnName = "#Denied";
                oDt.Columns["CANCELLEDCASES"].ColumnName = "#Cancelled";


                oDt.Columns["INFOSUBMITTEDCASES"].ColumnName = "#Info Submitted";
                oDt.Columns["ENHANCECASES"].ColumnName = "#Enhance";
                oDt.Columns["RECONSIDERCASES"].ColumnName = "#Reconsider";


                oDt.Columns["BILLAMOUNT"].ColumnName = "Bill. Amt.";
                oDt.Columns["TOTALAPPAMOUNT"].ColumnName = "App. Amt.";
                oDt.Columns["ENHANCEDAMOUNT"].ColumnName = "Enhanced Amt.";
                oDt.Columns["CANCELLEDAMOUNT"].ColumnName = "Cancelled Amt.";
                oDt.Columns["DENIEDAMOUNT"].ColumnName = "Denied Amt.";
                oDt.Columns["PAIDCLAIMS"].ColumnName = "#Paid Claims";
                oDt.Columns["PAIDAMOUNT"].ColumnName = "Total Paid Amt.";
                oDt.Columns["SURGEORYDONE"].ColumnName = "#Surgeory Done";
                oDt.Columns["EXPIRED"].ColumnName = "#Expired";

            }


            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=HospitalStatistics.xls");
            Response.Write(strBody);
            oDt.Dispose();
            oDt1.Dispose();
            Response.End();
        }

        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnDownload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnDownload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt1 != null)
                oDt1.Dispose();
            if (oDt != null)
                oDt.Dispose();
        }
    }

    protected void BtnPreAuth_Click(object sender, EventArgs e)
    {
        string timetype = DdlDateTime.SelectedValue;
        try
        {
            if (timetype == "AT")
            {
                ViewState["monthqry"] = "(left(CONVERT(datetime,CAST(authorizedtime as datetime),103),3)+ '-' + datename(YEAR,CONVERT(datetime,CAST(authorizedtime as datetime),103))) MONTH1,datename(YEAR,CONVERT(datetime,CAST(authorizedtime as datetime),103))ordyear,MONTH(CONVERT(datetime,CAST(authorizedtime as datetime),103))ordmon";
            }
            else
            {
                ViewState["monthqry"] = "(left(CONVERT(datetime,CAST(DATETIME1 as datetime),103),3)+ '-' + datename(YEAR,CONVERT(datetime,CAST(DATETIME1 as datetime),103))) MONTH1,datename(YEAR,CONVERT(datetime,CAST(DATETIME1 as datetime),103))ordyear,MONTH(CONVERT(datetime,CAST(DATETIME1 as datetime),103))ordmon";
            }
            ViewState["Status"] = " ";
            ViewState["msg"] = "PreAuth";
            FillDetails();
 

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPreAuth_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPreAuth_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnClaim_Click(object sender, EventArgs e)
    {
        string timetype = DdlDateTime.SelectedValue;
        try
        {
            if (timetype == "AT")
            {
                ViewState["monthqry"] = "(left(CONVERT(datetime,CAST(CLAIMPROTIME as datetime),103),3)+ '-' + datename(YEAR,CONVERT(datetime,CAST(CLAIMPROTIME as datetime),103))) MONTH1,datename(YEAR,CONVERT(datetime,CAST(CLAIMPROTIME as datetime),103))ordyear,MONTH(CONVERT(datetime,CAST(CLAIMPROTIME as datetime),103))ordmon";
            }
            else
            {
                ViewState["monthqry"] = "(left(CONVERT(datetime,CAST(CLAIMSUBTIME as datetime),103),3)+ '-' + datename(YEAR,CONVERT(datetime,CAST(CLAIMSUBTIME as datetime),103))) MONTH1,datename(YEAR,CONVERT(datetime,CAST(CLAIMSUBTIME as datetime),103))ordyear,MONTH(CONVERT(datetime,CAST(CLAIMSUBTIME as datetime),103))ordmon";
            }
            ViewState["Status"] = "AND CLAIMSTATUS <> 'UNSUBMITTED'";
            ViewState["msg"] = "Claim";
            FillDetails();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnClaim_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnClaim_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["msg"] = "Hospital";
            FillMIS();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }

    protected void GridView1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridView1.PageIndex = e.NewPageIndex;
            FillDetails();
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_OnPageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }
    #endregion

    #region PRIVATE METHODS

    private void FillMIS()
    {
        objClaimsBaL = new ClaimsBAL();

        DataTable Gdt = null;
        try
        {
            Gdt = new DataTable();

            string condition = "";
            string sql = "";

            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string hospcode="";
            string condquery = "";
            if (Ddlhosp.SelectedIndex > 0)
            {
                hospcode=Ddlhosp.SelectedValue.ToString();
                condquery = " AND HOSPCODE=? ";
            }

            string dateQuery = "";
            string calender1 = txtFromDate.Value.Trim();
            string calender2 = txtToDate.Value.Trim();
            string timetype = DdlDateTime.SelectedValue;
            string msg = "";
            if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
            {
                if (timetype == "AT")
                {
                    condquery += " and convert(datetime,cast(authorizedtime as datetime),103) between convert(datetime,?,103) and convert(datetime,?,103)+1";
                }
                else
                {
                    condquery += " and convert(datetime,cast(datetime1 as datetime),103) between convert(datetime,?,103) and convert(datetime,?,103)+1";
                }
                msg = "Hospital Statitics From " + calender1 + " To " + calender2 + " !!";
            }
            else
            {
                if (timetype == "AT")
                {
                    condquery += " and convert(VARCHAR,cast(authorizedtime as datetime),103)=convert(VARCHAR,getdate(),103) ";
                }
                else
                {
                    condquery += " and convert(VARCHAR,cast(datetime1 as datetime),103)=convert(VARCHAR,getdate(),103) ";
                }
                
                msg = "Hospital Statistics for Today !!";
            }
            Gdt = objClaimsBaL.GetHospStatisticDetailsFillMIS(entitycode, entitytype, hospcode, calender1, calender2, condquery);
            
            string Cachekey = "PPNHospDetailMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
            if (Gdt.Rows.Count < 1)
            {
                msg += "<br> There is No Item to Show !!";
            }

            Lblmsg.Text = msg;
        }
        finally
        {
            objClaimsBaL = null;
            if (Gdt!=null)
            {
                Gdt.Dispose();
            }
        }

    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                sb.Append("<tr style='background-color:#e0e4ee'>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    private void FillDetails()
    {
        objClaimsBaL = new ClaimsBAL();
        DataTable Gdt = null;
        string type = Convert.ToString(ViewState["msg"]);

        try
        {

            string condition = "";
            string sql = "";
            string hospcode="";
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string condquery = "";
            if (Ddlhosp.SelectedIndex > 0)
            {
                condquery = " AND HOSPCODE=? ";
                hospcode=Ddlhosp.SelectedValue.ToString();
            }

            string dateQuery = "";

            string calender1 = "";
            string calendermsg1 = "";
            string calender2 = "";
            string calendermsg2 = "";

            if (txtFromDate.Value.Trim().Length == 10)
            {
                string[] calen1 = txtFromDate.Value.Trim().Split('/');
                DateTime newdatetime = new DateTime(Convert.ToInt16(calen1[2]), Convert.ToInt16(calen1[1]), Convert.ToInt16(calen1[0]));
                DateTime firstDay = newdatetime.AddDays(-(newdatetime.Day - 1));
                calender1 = firstDay.ToString("dd/MM/yyyy");
                calendermsg1 = String.Format("{0: MMM}", firstDay) + "-" + String.Format("{0:yyyy}", firstDay);
            }

            if (txtToDate.Value.Trim().Length == 10)
            {
                string[] calen2 = txtToDate.Value.Trim().Split('/');
                DateTime newdatetime1 = new DateTime(Convert.ToInt16(calen2[2]), Convert.ToInt16(calen2[1]), Convert.ToInt16(calen2[0]));
                newdatetime1 = newdatetime1.AddMonths(1);
                DateTime lastDay = newdatetime1.AddDays(-(newdatetime1.Day));
                calender2 = lastDay.ToString("dd/MM/yyyy");
                calendermsg2 = String.Format("{0: MMM}", lastDay) + "-" + String.Format("{0:yyyy}", lastDay);
            }
            string timetype = DdlDateTime.SelectedValue;
            string msg = "";
            if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
            {
                if (type == "PreAuth")
                {
                    if (timetype == "AT")
                    {
                        condquery += "AND convert(datetime,cast(authorizedtime as datetime),103) between convert(datetime,?,103) and convert(datetime,?,103)+1 ";
                    }
                    else
                    {
                        condquery += " AND convert(datetime,cast(DATETIME1 as datetime),103) between convert(datetime,?,103) and convert(datetime,?,103)+1 ";
                    }
                }
                else
                {

                    if (timetype == "AT")
                    {
                        condquery += " and CLAIMPROTIME between convert(datetime,?,103) and convert(datetime,?,103)+1 ";
                    }
                    else
                    {
                        condquery += " and CLAIMSUBTIME  between convert(datetime,?,103) and convert(datetime,?,103)+1 ";
                    }
                }
                if (calendermsg1.Trim() != calendermsg2.Trim())
                msg = Convert.ToString(ViewState["msg"]) + " Statitics From " + calendermsg1 + " To " + calendermsg2 + " !!";
                else
                msg = Convert.ToString(ViewState["msg"]) + " Statistics for " + calendermsg1 + " !!";
            }
            else
            {
                if (type == "PreAuth")
                {
                    if (timetype == "AT")
                    {
                        condquery += " and convert(VARCHAR,cast(authorizedtime as datetime),103)=convert(VARCHAR,getdate(),103) ";
                    }
                    else
                    {
                        condquery += " and convert(VARCHAR,cast(datetime1 as datetime),103)=convert(VARCHAR,getdate(),103) ";
                    }
                }
                else
                {
                    if (timetype == "AT")
                    {
                        condquery += " and convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
                    }
                    else
                    {
                        condquery += " and convert(VARCHAR,cast(CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
                    }
                }
                msg = Convert.ToString(ViewState["msg"]) + " Statistics for " + String.Format("{0: MMM}", DateTime.Now) + "-" + String.Format("{0:yyyy}", DateTime.Now) + " !!";
            }
            condquery += Convert.ToString(ViewState["Status"]);

            string monthqry = Convert.ToString(ViewState["monthqry"]);

            Gdt=objClaimsBaL.GetHospStatisticsPreauthClaimsStatusMIS(entitycode, entitytype, hospcode, calender1, calender2, condquery, type,monthqry);
            string Cachekey = "PPNHospDetailMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));

            GridView1.DataSource = Gdt;
            GridView1.DataBind();
            GVHospDetails.Visible = false;
        
            if (Gdt.Rows.Count < 1)
            {
                msg += "<br> There is No Item to Show !!";
            }

            Lblmsg.Text = msg;
        }
        finally
        {
            objClaimsBaL = null;
            if (Gdt != null)
                Gdt.Dispose();
        }

    }

    #endregion
}
