/*'**************************************************************************************************
'   File Name			: PPNPieChartZoomIn.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PPN MIS Pie Chart Zoom
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 03/02/2011           Rex                     Query Change for Performance Tuning
 * 16/12/2011           Rekha
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Drawing;
using System.Collections;
using InfoSoftGlobal;

public partial class CGHS_PPNPieChartZoomIn : System.Web.UI.Page
{
    #region PRIVATE FIELDS
   
    DataTable dt = null;
    int totalsize = 15;
    string clickvalue = " "; string fromdate = " "; string todate = " "; string requesttype = " "; string clicktype = "";
    string tpacode = ""; string hospcode = ""; string status = "";
    HelperUI objhelperUI = null;
    HelperBAL objhelperBAL = null;
    MISBAL objMISBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx",false);
            }
            else
            {
                if (!IsPostBack)
                {
                    if (validate())
                    {
                        GenerateGraph();
                    }
                    else
                    {
                        Label2.Text = "Invalid data";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Label2.Text = "There seems to be problem in Network Connectivity. Please try again."+ex.ToString();
        }

        catch (Exception ex)
        {
            Label2.Text = "There seems to be an Exception. !!" + ex.ToString();

        }
    }
    #endregion

    #region PRIVATE METHODS
    private void GenerateGraph()
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]).Trim();
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            clickvalue = Convert.ToString(Request.QueryString["clickcode"]).Trim();
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            requesttype = Convert.ToString(Request.QueryString["requesttype"]).Trim();
            clicktype = Convert.ToString(Request.QueryString["clicktype"]).Trim();
            tpacode = Convert.ToString(Request.QueryString["tpacode"]).Trim();
            hospcode = Convert.ToString(Request.QueryString["hospcode"]).Trim();
            status = Convert.ToString(Request.QueryString["status"]).Trim();
            string datequery = ValidateDates();
            objMISBAL = new MISBAL();
            dt = objMISBAL.GenerateGraph(entitytype, entitycode, tpacode, clicktype, clickvalue, requesttype, status, hospcode, fromdate, todate, datequery);
            ViewState["dt"] = dt;
            if (dt.Rows.Count < 1)
            {
                Label2.Text = "There is no Data to Show !!";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objMISBAL != null) objMISBAL = null;
        }
    }
    
    protected string ValidateDates()
    {
        string dateQuery = "";
        fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
        todate = Convert.ToString(Request.QueryString["todate"]).Trim();
        requesttype = Convert.ToString(Request.QueryString["requesttype"]).Trim();
        objhelperUI = new HelperUI();
        if (objhelperUI.IsDate(fromdate, todate))
        {
            if (requesttype.Equals("Claims"))
            {
                dateQuery = @" and claimsubtime between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)+1 ";
            }
            else
            {
                dateQuery = @" and DATETIME_NEW between CONVERT(DATETIME,?,103) and CONVERT(DATETIME,?,103)+1  ";
            }
            Label2.Text = "Month wise Bill and Approved Amount for " + requesttype + " between " + fromdate + " and " + todate; 
        }
        else
        {
            if (requesttype.Equals("Claims"))
            {
                dateQuery = "  and claimsubtime >= GETDATE()- " + totalsize.ToString() + " ";
            }
            else
            {
                dateQuery = "  and DATETIME_NEW >= GETDATE()- " + totalsize.ToString() + " ";
            }
            Label2.Text = "Month wise Bill and Approved for " + requesttype + " for last " + totalsize.ToString() + "  days!!!";
        }
        return dateQuery;
    }
    
    public string CreateChart()
    {
        DataTable dt1 = null;
        DataTable ConDt = null;
        try
        {
            dt = new DataTable();
            if (ViewState["dt"] != null)
            {
                dt = (DataTable)ViewState["dt"];
            }
            if (dt.Rows.Count > 0 && dt!=null)
            {
                dt1 = new DataTable();
                ConDt = new DataTable();
                dt1 = dt.DefaultView.ToTable(true, "monthname");
                string[] BillStatus = new string[] { "BillAmount", "ApprovedAmount" };
                int concnt, monthcnt;
                bool isexist = false;
                int rcount = dt1.Rows.Count;
                string[,] arrData = new string[rcount, 500];
                for (int i = 0; i < rcount; i++)
                {
                    arrData[i, 0] = dt1.Rows[i]["monthname"].ToString();
                }
                for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                {
                    concnt = 1;
                    for (int i = 0; i < BillStatus.Length; i++)
                    {
                        foreach (DataRow dr1 in dt.Rows)
                        {
                            if ((BillStatus[i].Equals(dr1["AMOUNTSTATUS"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["MONTHNAME"].ToString().Trim()))
                            {
                                arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                break;
                            }
                        }
                    }
                }
                string strXML, strCategories;
                 strXML = "<graph caption='' decimalPrecision='0' formatNumberScale='0' showLegend='0'>";
                strCategories = "<categories>";
                if (dt.Rows.Count > 0)
                {
                    ArrayList myal = new ArrayList();
                    string color = "";
                    Color colorcode;
                    Random rand = new Random();
                    for (int j = 0; j <= BillStatus.Length; j++)
                    {
                        colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                        color = colorcode.Name;
                        if (j == 0)
                        {
                            myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                        }
                        else
                        {
                            myal.Insert(j, "<dataset seriesName='" + BillStatus[j - 1] + "' color='" + color + "'>");
                        }
                    }
                    for (int i = 0; i < rcount; i++)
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
                    }
                    strXML += strCategories;
                    for (int j = 1; j < myal.Count; j++)
                    {
                        strXML += myal[j].ToString();
                    }
                    strXML += "</graph>";

                    return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "HealthSprint", "900", "600", true, true);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        finally
        {
            if (dt1 != null)
                dt1.Dispose();
            if (ConDt != null)
                ConDt.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    }
    
    private bool validate()
    {
        objhelperBAL = new HelperBAL();
        bool retval = true;
        if ((Request.QueryString["hospcode"]) != null)
        {
            hospcode = Convert.ToString(Request.QueryString["hospcode"]).ToString().Trim();
            if ((hospcode.Length > 3) && (hospcode.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(hospcode))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["clickcode"]) != null)
        {
            clickvalue = Convert.ToString(Request.QueryString["clickcode"]).Trim();
            if ((clickvalue.Length > 3) && (clickvalue.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(clickvalue))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["status"]) != null)
        {
            status = Convert.ToString(Request.QueryString["status"]).Trim();
            if ((status.Length > 3) && (status.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(status))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        clicktype = Convert.ToString(Request.QueryString["clicktype"]).Trim();
        if ((clicktype.Equals("TPA")) || (clicktype.Equals("HOSPNAME")) || (clicktype.Equals("STATUS")) || (clicktype.Equals("MONTH")))
        {
            if (objhelperBAL.CheckBlackList(clicktype))
            {
                retval = false;
            }
        }
        else
        {
            retval = false;
        }

        requesttype = Convert.ToString(Request.QueryString["requesttype"]).ToString().Trim();
        if ((requesttype.Equals("Claims")) || (requesttype.Equals("PreAuth")))
        {
            if (objhelperBAL.CheckBlackList(requesttype))
            {
                retval = false;
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["tpacode"]) != null)
        {
            tpacode = Convert.ToString(Request.QueryString["tpacode"]).ToString().Trim();
            if ((tpacode.Length > 3) && (tpacode.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(tpacode))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["todate"]) != null)
        {
            todate = Convert.ToString(Request.QueryString["todate"]).Trim();
            if (todate.Length == 10)
            {
                if (todate.Contains("/"))
                {
                    if (objhelperBAL.CheckBlackList(todate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
            else
            {
                if (todate.Length != 0)
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }

        if ((Request.QueryString["fromdate"]) != null)
        {
            fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            if (fromdate.Length == 10)
            {
                if (fromdate.Contains("/"))
                {
                    if (objhelperBAL.CheckBlackList(fromdate))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
            else
            {
                if (fromdate.Length != 0)
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        return retval;
    }
    #endregion
}
