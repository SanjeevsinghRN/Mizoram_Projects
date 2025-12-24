/*'**************************************************************************************************
'   File Name			: PPNMISGraph.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PPN Graphical MIS View
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 01/02/2011           Rex                                 Performance Tuning
 * 13/12/2011           Rekha                           
' **************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI.WebControls;
using System.Drawing;
using InfoSoftGlobal;
using System.Configuration;
public partial class CGHS_PPNMISGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int AgeGap = 10;
    int AgeGroupCnt = 8;
    int totalsize = 30;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    MISBAL objMISBAL = null;
    HelperUI objHelperUI = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Server.ScriptTimeout = 200;
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    switch (entitytype)
                    {
                        case "H":
                            LblH.Visible = false;
                            HospitalDDL.Visible = false;
                            FillTpaDdl();
                            break;
                        case "T":
                            //LblPayer.Visible = false;
                            //ddlTPA.Visible = false;
                            FillHospDdl();
                            string entitycode = Convert.ToString(Session["entitycode"]);
                            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                            {
                                TATVLineGraph();
                                TRCGHS1.Visible = true;
                                TRCGHS2.Visible = true;
                                LblPayer.Visible = false;
                                ddlTPA.Visible = false;
                            }
                            LblPayer.Text = "Insurance";
                            ddlTPA.Visible = true;

                            break;
                        case "HS":
                            totalsize = 15;
                            Lblmsg.Text = "Graphical Dashboard for " + totalsize.ToString() + " days";                            
                            FillAllHospTpa();
                            break;
                        case "I":
                            FillAllInsuranceTpa();
                            break;
                    }
                    objHelperBAL = new HelperBAL();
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
                    CaseVolumePieChart();
                    CaseVolumeBarGraph();
                    TATLineGraph();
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
    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            CaseVolumePieChart();
            CaseVolumeBarGraph();
            TATLineGraph();
            string entitycode = Convert.ToString(Session["entitycode"]);
            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                TATVLineGraph();
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillHospDdl()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string selectQuery = "";
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffHospDT = null;
        DataTable dt = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL.getAffEntities(entitycode, entitytype);
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            if (getAffHospDT.Rows.Count > 0)
            {
                HospitalDDL.DataSource = getAffHospDT;
                HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
                HospitalDDL.DataBind();
            }
            HospitalDDL.Items.Insert(0, "  All ");
           
            string cachekey = entitycode + "EnablePayerInsuranceAff";
           
            if (Cache[cachekey] == null)
            {
                objNewEntityBAL.GetPayerInsuranceAff(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerInsuranceAff";
                if (Cache[cachekey] == null)
                {
                    objNewEntityBAL.GetPayerInsuranceAff(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlTPA.DataSource = dt;
                ddlTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlTPA.DataBind();
            }
            ddlTPA.Items.Insert(0, "Select Insurance");
            ddlTPA.Items[0].Value = "0";
        }
        finally
        {
            if (getAffHospDT != null)
                getAffHospDT.Dispose();
        }
    }

    private void FillTpaDdl()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string keyEntityCodeCahe = entitycode + "_AFF";
        string selectQuery = "";
        DataTable getAffTPAdT =null;
        try
        {
            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                objNewEntityBAL.getAffEntities(entitycode, entitytype);
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            if (getAffTPAdT.Rows.Count > 0)
            {
                ddlTPA.DataSource = getAffTPAdT;
                ddlTPA.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
                ddlTPA.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
                getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
                ddlTPA.DataBind();
            }
            ddlTPA.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (objNewEntityBAL != null) objNewEntityBAL = null;  
        }
       
    }

    private void FillAllHospTpa()
    {
        DataTable tempDt = null;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            if (Application["AllTPA"] == null)
            {
                Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
            }

            tempDt = (DataTable)Application["AllTPA"];
            if (tempDt.Rows.Count > 0)
            {
                ddlTPA.DataSource = tempDt;
                ddlTPA.DataTextField = Convert.ToString(tempDt.Columns[1]);
                ddlTPA.DataValueField = Convert.ToString(tempDt.Columns[0]);
                tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
                ddlTPA.DataBind();
            }
            ddlTPA.Items.Insert(0, "  All ");

            if (Application["AllHospitals"] == null)
            {
                Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
            }
            tempDt = (DataTable)Application["AllHospitals"];
            if (tempDt.Rows.Count > 0)
            {
                HospitalDDL.DataSource = tempDt;
                HospitalDDL.DataTextField = Convert.ToString(tempDt.Columns[1]);
                HospitalDDL.DataValueField = Convert.ToString(tempDt.Columns[0]);
                tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
                HospitalDDL.DataBind();
            }
            HospitalDDL.Items.Insert(0, "  All ");
        }
        finally
        {
            if (tempDt != null) tempDt.Dispose();
            if (objNewEntityBAL != null) objNewEntityBAL = null;

        }
    }

    private void FillAllInsuranceTpa()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachekey = entitycode + "EnablePayerTPAAff";
        DataTable dt = null;
        DataTable tempDt = null;
        try
        {
            tempDt = (DataTable)Application["AllHospitals"];
            HospitalDDL.DataSource = tempDt;
            objNewEntityBAL = new NewEntityBAL();
            if (tempDt.Rows.Count > 0)
            {
                HospitalDDL.DataTextField = Convert.ToString(tempDt.Columns[1]);
                HospitalDDL.DataValueField = Convert.ToString(tempDt.Columns[0]);
                tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
                HospitalDDL.DataBind();
            }
            HospitalDDL.Items.Insert(0, "  All ");

            if (Cache[cachekey] == null)
            {
                objNewEntityBAL.GetPayerTPAAff(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerTPAAff";
                if (Cache[cachekey] == null)
                {
                    objNewEntityBAL.GetPayerTPAAff(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                if (dt.Rows.Count > 0)
                {
                    ddlTPA.DataSource = dt;
                    ddlTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                    ddlTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                    ddlTPA.DataBind();
                }
            }
            ddlTPA.Items.Insert(0, "Select TPA");
            ddlTPA.Items[0].Value = "0";
        }
        finally
        {
            if (tempDt != null) tempDt.Dispose();
            if (dt != null) dt.Dispose();
            if (objNewEntityBAL != null) objNewEntityBAL = null;
        }
    }

    protected void CaseVolumePieChart()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string condition = "";
        DataTable dt1 = null;

        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType="";
            string FromDate="";
            string Todate="";
           
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            if (HospitalDDL.SelectedIndex > 0)
            {
                condition += " AND hospcode=?";
                hospcode = HospitalDDL.SelectedItem.Value.ToString().Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                if (entitytype.Contains("T"))
                {
                    condition += " AND PR_INSCOMP =? ";
                }
                else
                {
                    condition += " AND tpacode=?";
                }
                TPACode = ddlTPA.SelectedItem.Value.ToString().Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                if (RequestTypeDDL.SelectedItem.Text == "Claims")
                {
                    condition += " AND CLAIMSTATUS =?";
                }
                else
                {
                    condition += " AND preauthstatus =?";
                }
                status = statusDDL.SelectedItem.Text.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            dt1 = objMISBAL.CaseVolumePieChart(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, condition, dateQuery);
            string temp = "";
            string temp1 = "";
            string temp2 = "";
            string temp3 = "";
            string temp4 = "";
            char[] ch = new char[] { '|' };
            int cnt = dt1.Rows.Count;
            if (cnt > 0)
            {
                chartpie.Visible = true;
                foreach (DataRow dr in dt1.Rows)
                {
                    temp2 = temp2 + "|" + dr[0].ToString();
                    temp1 = temp1 + "|" + dr[1].ToString();
                    temp3 = temp3 + "|" + dr["code"].ToString();
                    temp4 = temp4 + "|" + dr["clicktype"].ToString();
                }
                temp = temp.Replace("'", "");
                ViewState["piename"] = temp2.Trim(ch).Replace("'", "").Replace("&", "And");
                ViewState["pievalue"] = temp1.Trim(ch);
                ViewState["code"] = temp3.Trim(ch);
                ViewState["clicktype"] = temp4.Trim(ch);
            }
            else
            {
                chartpie.Visible = false;
            }
        }
        finally
        {
            if (dt1 != null)
                dt1.Dispose();

        }
    }

    protected void CaseVolumeBarGraph()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt1 = null;
        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();  
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            dt1 = objMISBAL.CaseVolumeBarGraph(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery);
           
            string temp = "";
            string temp1 = "";
            string temp2 = "";
            string temp3 = "";
            string temp4 = "";
            char[] ch = new char[] { '|' };
            int cnt = dt1.Rows.Count;
            if (cnt > 0)
            {
                chartbar.Visible = true;
                foreach (DataRow dr in dt1.Rows)
                {
                    temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                    temp2 = temp2 + "|" + temp;
                    temp1 = temp1 + "|" + dr[2].ToString();
                }
                ViewState["barname"] = temp2.Trim(ch);
                ViewState["barvalue"] = temp1.Trim(ch);
            }
            else
            {
                chartbar.Visible = false;
            }
        }
        finally
        {
            
            if (dt1 != null)
                dt1.Dispose();

        }
    }

    protected void TATLineGraph()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt1 = null;
        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim().ToString();
                Todate = txtToDate.Value.Trim().ToString();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            dt1 = objMISBAL.TATLineGraph(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery);
            string temp = "";
            string month = "";
            string count = "";
            string tat = "";
            string monthname = "";
            char[] ch = new char[] { '|' };
            int cnt = dt1.Rows.Count;
            if (cnt > 0)
            {
                if (RequestTypeDDL.SelectedItem.Text == "Claims")
                {
                    PanelTATC.Visible = true;
                    PanelTATP.Visible = false;
                }
                else
                {
                    PanelTATP.Visible = true;
                    PanelTATC.Visible = false;
                }
                TATLinegraph.Visible = true;
                foreach (DataRow dr in dt1.Rows)
                {
                    monthname = monthname + "|" + dr[0].ToString();
                    temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                    month = month + "|" + temp;
                    count = count + "|" + dr[2].ToString();
                    tat = tat + "|" + dr[5].ToString();
                }
                ViewState["month"] = month.Trim(ch);
                ViewState["count"] = count.Trim(ch);
                ViewState["tat"] = tat.Trim(ch);
                ViewState["monthname"] = monthname.Trim(ch);
            }
            else
            {
                PanelTATC.Visible = false;
                PanelTATP.Visible = false;
                TATLinegraph.Visible = false;

            }
        }
        finally
        {
            if (dt1 != null)
                dt1.Dispose();
        }
    }

    protected void TATVLineGraph()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt1 = null;
        try
        {
            string dateQuery =ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            string getview = Convert.ToString(Session["getview"]);
            dt1 = new DataTable();
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            dt1 = objMISBAL.TATVLineGraph(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery,getview);
            string temp = "";
            string month = "";
            string count = "";
            string tat = "";
            string monthname = "";
            char[] ch = new char[] { '|' };
            int cnt = dt1.Rows.Count;
            if (cnt > 0)
            {
                if (RequestTypeDDL.SelectedItem.Text == "Claims")
                {
                    PanelTATVC.Visible = true;
                    PanelTATVP.Visible = false;
                }
                else
                {
                    PanelTATVP.Visible = true;
                    PanelTATVC.Visible = false;
                }
                TATVLinegraph.Visible = true;
                foreach (DataRow dr in dt1.Rows)
                {
                    monthname = monthname + "|" + dr[0].ToString();
                    temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                    month = month + "|" + temp;
                    count = count + "|" + dr[2].ToString();
                    tat = tat + "|" + dr[5].ToString();
                }
              
                ViewState["monthV"] = month.Trim(ch);
                ViewState["countV"] = count.Trim(ch);
                ViewState["tatV"] = tat.Trim(ch);
                ViewState["monthnameV"] = monthname.Trim(ch);
            }
            else
            {
                PanelTATVP.Visible = false;
                PanelTATVC.Visible = false;
                TATVLinegraph.Visible = false;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "TAT Line Graph Cannot be Load !!";
        }
        finally
        {
            if (dt1 != null)
                dt1.Dispose();
        }
    }

    public string CreateBillTandAChart()
    {
        DataTable fdt = null;
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            fdt = objMISBAL.CreateBillTandAChart(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery);
            if (fdt.Rows.Count > 0)
            {


                DataTable MonthDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = MonthDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                int cnt = 0;

                foreach (DataRow monthrow in MonthDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt++;
                }

                string[,] entitynameArr = new string[500, 2];

                int noOfEntities = 0;

                string[] BillStatus = new string[] { "BillAmount", "ApprovedAmount" };
                string[,] arrData1 = new string[12, 500];

                int concnt, monthcnt, linecnt;
                //bool isexist = false;
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    concnt = 1;
                    for (int i = 0; i < BillStatus.Length; i++)
                    {
                        //isexist = false;
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if ((BillStatus[i].Equals(dr1["AMOUNTSTATUS"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                            {
                                arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                break;
                            }
                        }

                    }
                }



                string strXML, strCategories, strDataQty;

                strXML = "<graph caption=''   formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";

                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= BillStatus.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    //myal.Insert(j, "<dataset seriesName='" + arrData1[0, j] + "' color='" + color + "'>");
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + BillStatus[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph Entitynames



                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";
                    for (int j = 0; j <= BillStatus.Length; j++)
                    {
                        myal[j] += "<set value='" + arrData[i, j] + "' />";
                    }

                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= BillStatus.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }
                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "</dataset>";
                    }
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                for (int j = 0; j < noOfEntities; j++)
                {
                    strXML += tpaArr[j].ToString();
                }
                strXML += "</graph>";

                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3D.swf", "", strXML, "BillTandAWiseCaseVolume", "500", "300", true, true);
            }
            else
            {
                return null;
            }
            return null;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Billing Line & Bar Graph cannot be load !!";
            return null;
        }
        finally
        {
            
            if (fdt != null)
                fdt.Dispose();

        }

    }

    public string CaseVolumeVP()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
        {
            DataTable dt = null;
            try
            {
                string dateQuery = ValidateDates();
                string hospcode = "";
                string status = "";
                string ReqType = "";
                string FromDate = "";
                string Todate = "";
                string view = Convert.ToString(Session["getview"]);
                if (HospitalDDL.SelectedIndex > 0)
                {
                    hospcode = HospitalDDL.SelectedItem.Value.Trim();
                }
                
                if (statusDDL.SelectedIndex > 0)
                {
                    status = statusDDL.SelectedItem.Text.Trim();
                }
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    Todate = txtToDate.Value.Trim();
                }
                ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
                objMISBAL = new MISBAL();
                dt = objMISBAL.CaseVolumeVP(ReqType, status, hospcode, FromDate, Todate, dateQuery,view);
          
                //string condition = "";
                //if (HospitalDDL.SelectedIndex > 0)
                //{
                //    condition += " AND hospcode=:hospcode ";
                //}
                //if (statusDDL.SelectedIndex > 0)
                //{
                //    if (RequestTypeDDL.SelectedItem.Text == "Claims")
                //    {
                //        condition += " AND CLAIMSTATUS =:status ";
                //    }
                //    else
                //    {
                //        condition += " AND preauthstatus =:status ";
                //    }
                //}
                //string sql = "";
                //string dateQuery = ValidateDates();
                //if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
                //{
                //    sql = "SELECT 'Processed' status,claimapprover approvedby,COUNT(refno) COUNT FROM " + Session["getview"].ToString() + " WHERE claimrespstatus IS NOT NULL and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY claimapprover UNION SELECT 'Validated' status,vid,COUNT(a.refno)COUNT FROM " + Session["getview"].ToString() + " a,CGHS_CLAIM_VALID b " +
                //          "WHERE a.REFNO=b.REFNO AND  a.CLAIM_HIST_TABLE_SZ=b.HID AND VREMARKS IS NOT NULL  AND CLAIMSTATUS<>'UNSUBMITTED'  " + condition + " " + dateQuery + " GROUP BY vid";
                //}
                //else
                //{
                //    sql = "SELECT 'Processed' status,approvedby,COUNT(refno) COUNT FROM " + Session["getview"].ToString() + " WHERE tparesponse IS NOT NULL " + condition + " " + dateQuery + " GROUP BY approvedby UNION SELECT 'Validated' status,vid,COUNT(a.refno)COUNT FROM " + Session["getview"].ToString() + " a ,CGHS_PREAUTH_VALID b " +
                //          "WHERE a.REFNO=b.REFNO AND  a.HIST_TABLE_SIZE=b.HID  AND VREMARKS IS NOT NULL " + condition + " " + dateQuery + " GROUP BY vid";
                //}

                //cmd = new OracleCommand(sql, conn);
                //if (HospitalDDL.SelectedIndex > 0)
                //{
                //    cmd.Parameters.AddWithValue("@hospcode", HospitalDDL.SelectedValue.Trim());
                //}
                //if (statusDDL.SelectedIndex > 0)
                //{
                //    cmd.Parameters.AddWithValue("@status", statusDDL.SelectedItem.Text.Trim());
                //}
                //if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                //{
                //    if (Payer.IsDate(txtFromDate.Value.Trim(), txtToDate.Value.Trim()))
                //    {
                //        cmd.Parameters.AddWithValue("@fromparam", txtFromDate.Value.Trim());
                //        cmd.Parameters.AddWithValue("@tillparam", txtToDate.Value.Trim());
                //    }
                //}
                //da = new OracleDataAdapter(cmd);
                //dt = new DataTable();
                //da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string[,] arrData = new string[2, 500];
                    arrData[0, 0] = "Processed";
                    arrData[1, 0] = "Validated";

                    DataTable ConDt = dt.DefaultView.ToTable(true, "approvedby");
                    int usercount = ConDt.Rows.Count;
                    string[] UserArr = new string[usercount];
                    int count = 0;
                    foreach (DataRow dr in ConDt.Rows)
                    {
                        UserArr[count] = dr["approvedby"].ToString();
                        count++;
                    }

                    int monthcnt;
                    bool isexist = false;
                    for (monthcnt = 0; monthcnt < 2; monthcnt++)
                    {
                        for (int i = 0; i < usercount; i++)
                        {
                            foreach (DataRow dr1 in dt.Rows)
                            {
                                if ((UserArr[i].Trim().Equals(dr1["approvedby"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["status"].ToString().Trim()))
                                {
                                    arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                    break;
                                }
                            }
                        }
                    }

                    string strXML, strCategories;
                    strXML = "<graph caption='' decimalPrecision='0' showLegend='0' >";
                    strCategories = "<categories>";
                    ArrayList myal = new ArrayList();
                    string color = "";
                    Color colorcode;
                    Random rand = new Random();
                    for (int j = 0; j <= usercount; j++)
                    {
                        colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                        color = colorcode.Name;
                        if (j == 0)
                        {
                            myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                        }
                        else
                        {
                            myal.Insert(j, "<dataset seriesName='" + UserArr[j - 1] + "' color='" + color + "'>");
                        }
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        strCategories += "<category name='" + arrData[i, 0] + "' />";
                        for (int j = 0; j <= ConDt.Rows.Count; j++)
                        {
                            myal[j] += "<set value='" + arrData[i, j] + "' />";
                        }
                    }
                    strCategories += "</categories>";
                    {
                        for (int j = 0; j <= ConDt.Rows.Count; j++)
                        {
                            myal[j] += "</dataset>";
                        }
                    }
                    strXML += strCategories;
                    for (int j = 1; j < myal.Count; j++)
                    {
                        strXML += myal[j].ToString();
                    }
                    strXML += "</graph>";
                    return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "UserWiseValidate", "500", "250", true, true);
                }
                else
                {
                    return null;
                }
                return null;
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "User wise Validated and Processed Case Volume cannot be load !!" ;
                //Added by Karthick Hiding error log from user on 16/03/2016
                appErr.Err_Log_Write("CaseVolumeVP ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                return null;
            }
            finally
            {
                if (dt != null)
                    dt.Dispose();
            }
        }
        else
        {
            return null;
        }
    }

    protected string ValidateDates()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        objHelperUI = new HelperUI();
        if (objHelperUI.IsDate(calender1, calender2))
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dateQuery = @" and claimsubtime between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)+1 ";
            }
            else
            {
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    dateQuery = @" and datetime between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)+1  ";
                }
                else
                {
                    dateQuery = @" and DATETIME_NEW between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)+1  ";
                }
            }
        }
        else
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dateQuery = "  and claimsubtime >= GETDATE()- " + totalsize.ToString() + " ";
            }
            else
            {
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    dateQuery = "  and datetime >= GETDATE()- " + totalsize.ToString() + " ";
                }
                else
                {
                    dateQuery = "  and DATETIME_NEW >= GETDATE()- " + totalsize.ToString() + " ";
                }
            }
        }
        return dateQuery;
    }

    public string CreateGenderwiseChart()
    {
        DataTable fdt = null;
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            fdt = objMISBAL.CreateGenderwiseChart(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery);
           
            if (fdt.Rows.Count > 0)
            {
                string[,] entitynameArr = new string[500, 2];
                DataTable MonthDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = MonthDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                string[,] LineData = new string[monthcount, 500];
                int cnt = 0;

                foreach (DataRow monthrow in MonthDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt++;
                }

                int noOfEntities = 0;

                string[] Gender = new string[] { "Male", "Female" };
                int monthcnt;
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int i = 0; i < Gender.Length; i++)
                    {
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if ((Gender[i].Equals(dr1["pr_sex"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                            {
                                arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                break;
                            }
                        }
                    }
                }
                



                string strXML, strCategories, strDataQty;
                strXML = "<graph caption=''   formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";

                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= Gender.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + Gender[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph Entitynames


                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";
                    for (int j = 0; j <= Gender.Length; j++)
                    {
                        myal[j] += "<set value='" + arrData[i, j] + "' />";
                    }

                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "<set value='" + LineData[i, k] + "' />";
                    }
                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= Gender.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }

                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                for (int j = 0; j < noOfEntities; j++)
                {
                    strXML += tpaArr[j].ToString();
                }
                strXML += "</graph>";
                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3D.swf", "", strXML, "GenderWiseCaseVolume", "450", "300", true, true);
            }
            else
            {
                return null;
            }
            return null;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Gender wise Request Volume Line & Bar Graph Cannot be load !!";
            return null;
        }
        finally
        {
           

            if (fdt != null)
                fdt.Dispose();
        }

    }

    public string CreateAgeGroupWiseChart()
    {
        DataTable fdt = null;
        DataTable LineDt = new DataTable();
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
       
        try
        {
            string dateQuery = ValidateDates();
            string TPACode = "";
            string hospcode = "";
            string status = "";
            string ReqType = "";
            string FromDate = "";
            string Todate = "";
            if (HospitalDDL.SelectedIndex > 0)
            {
                hospcode = HospitalDDL.SelectedItem.Value.Trim();
            }
            if (ddlTPA.SelectedIndex > 0)
            {
                TPACode = ddlTPA.SelectedItem.Value.Trim();
            }
            if (statusDDL.SelectedIndex > 0)
            {
                status = statusDDL.SelectedItem.Text.Trim();
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                Todate = txtToDate.Value.Trim();
            }
            ReqType = RequestTypeDDL.SelectedItem.Text.ToString().Trim();
            objMISBAL = new MISBAL();
            fdt = objMISBAL.CreateAgeGroupWiseChart(entitycode, entitytype, ReqType, TPACode, status, hospcode, FromDate, Todate, dateQuery);
           
            if (fdt.Rows.Count > 0)
            {
                LineDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = LineDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                string[,] LineData = new string[monthcount, 500];

                string[,] MaileData = new string[monthcount, 500];
                string[,] FemaleData = new string[monthcount, 500];

                int cnt = monthcount - 1;

                foreach (DataRow monthrow in LineDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt--;
                }

                string[] AgeGroup = new string[AgeGroupCnt];
                int[,] AgeGroupVal = new int[AgeGroupCnt, 2];

                for (int i = 0; i < AgeGroupCnt; i++)
                {
                    if (i == 0)
                    {
                        AgeGroup[i] = (i * AgeGap) + "-" + ((i + 1) * AgeGap) + " Years";
                        AgeGroupVal[i, 0] = (i * AgeGap);
                        AgeGroupVal[i, 1] = ((i + 1) * AgeGap);
                    }
                    else
                    {
                        AgeGroup[i] = (i * AgeGap) + 1 + "-" + ((i + 1) * AgeGap) + " Years";
                        AgeGroupVal[i, 0] = (i * AgeGap) + 1;
                        AgeGroupVal[i, 1] = ((i + 1) * AgeGap);
                        if (i == AgeGroupCnt - 1)
                        {
                            AgeGroup[i] = (i * AgeGap) + " Plus";
                            AgeGroupVal[i, 0] = (i * AgeGap) + 1;
                            AgeGroupVal[i, 1] = 200;
                        }
                    }
                }

                int monthcnt;
                long result1;

                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int i = 0; i < AgeGroup.Length; i++)
                    {
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if (Int64.TryParse(dr1["AGE"].ToString(), out result1))
                            {
                                if ((result1 >= AgeGroupVal[i, 0]) && (result1 <= AgeGroupVal[i, 1]) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                                {
                                    arrData[monthcnt, i + 1] = Convert.ToString(Convert.ToInt32(arrData[monthcnt, i + 1]) + 1);
                                    LineData[monthcnt, 0] = Convert.ToString(Convert.ToInt32(LineData[monthcnt, 0]) + 1);

                                }
                            }
                        }
                    }
                }
                

                string strXML, strCategories, strDataQty;

                strXML = "<graph caption='' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";

                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= AgeGroup.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + AgeGroup[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph
                colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                color = colorcode.Name;
                tpaArr.Insert(0, "<dataset seriesName='Total'  parentYAxis='S' color='" + color + "'>");
                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";

                    for (int j = 0; j <= AgeGroup.Length; j++)
                    {
                        if (Int64.TryParse(arrData[i, j], out result1))
                        {
                            myal[j] += "<set value='" + Math.Floor(result1 + result1 * .2) + "'/>";
                        }
                        else
                        {
                            myal[j] += "<set value='" + arrData[i, j] + "' />";
                        }
                    }



                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= AgeGroup.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }
                    //for (int k = 0; k < 2; k++)
                    //{
                    tpaArr[0] += "</dataset>";
                    //}
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                //for (int j = 0; j < 2; j++)
                //{
                strXML += tpaArr[0].ToString();
                //}
                strXML += "</graph>";
                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3D.swf", "", strXML, "AgeGroupwiseCaseVolume ", "450", "300", true, true);
            }
            else
            {
                return null;
            }
            return null;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Age Group wise Case Volume Line & Bar Graph cannot be load !!";
            return null;
        }

        finally
        {
            
            if (LineDt != null)
                LineDt.Dispose();

            if (fdt != null)
                fdt.Dispose();

        }


    }

   
    #endregion
}