using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using InfoSoftGlobal;
using Oracle.ManagedDataAccess.Client;
using System.Drawing;

public partial class MultiSeries : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ToString());
    DataTable dt = new DataTable();
    DataTable dt1 = new DataTable();
    string todate = "";
    string fromdate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        OracleCommand cmd = new OracleCommand("SELECT  MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MM')) MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTHY,pr_sex,COUNT(pr_sex)COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm'))orderdata FROM commonview WHERE hospcode='DEMOH01' GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MM'),pr_sex ORDER BY orderdata", conn);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        da.Fill(dt);
    }
   
    public string CreateChart()
    {
        string monthy = "";
        string[,] arrData = new string[12, 500];
        monthy = "SELECT DISTINCT TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON')MONTHY FROM commonview";
        OracleDataAdapter dtm = new OracleDataAdapter(monthy, conn);
        dtm.Fill(dt1);
        for (int i = 0; i < 12; i++)
        {
           arrData[i, 0] = dt1.Rows[i]["MONTHY"].ToString();
        }
        string cacheConsultant = Session.SessionID + "_CONSULTANTS";
        FillConsultantGridview();
        DataTable ConDt = (DataTable)Cache[cacheConsultant];
        string[,] arrData1 = new string[12, 500];
        #region....
        int concnt, monthcnt;
        bool isexist = false;
        for (monthcnt = 0; monthcnt < 12; monthcnt++)
        {
            concnt = 1;
            foreach (DataRow dr in ConDt.Rows)
            {
                isexist = false;
                foreach (DataRow dr1 in dt.Rows)
                {
                    if ((dr["pr_sex"].ToString().Trim().Equals(dr1["pr_sex"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["MONTHY"].ToString().Trim()))
                    {
                        arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                        arrData1[monthcnt, concnt] = dr["pr_sex"].ToString().Trim();
                        isexist = true;
                        break;
                    }
                }
                if (!isexist)
                {
                    arrData[monthcnt, concnt] = "";
                    arrData1[monthcnt, concnt] = dr["pr_sex"].ToString().Trim();
                }
                concnt++;
            }
        }
        if (dt.Rows.Count > 0)
        {
            string strXML, strCategories, entitycode, strDataQty;
            int i;
            strXML = "<graph caption='' decimalPrecision='0'  >";
            strXML = "<graph caption=''   formatNumberScale='0' showValues='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000'>";


            strCategories = "<categories>";
            ArrayList myal = new ArrayList();
            ArrayList tpaArr = new ArrayList();
            string color = "";
            Color colorcode;
            Random rand = new Random();
            for (int j = 0; j <= ConDt.Rows.Count; j++)
            {
                colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                color = colorcode.Name;
                myal.Insert(j, "<dataset seriesName='" + arrData1[0, j] + "' color='" + color + "'>");
                tpaArr.Insert(j, "<dataset seriesName='TPA' parentYAxis='S' color='" + color + "'>");
                tpaArr.Insert(j+1, "<dataset seriesName='TPA' parentYAxis='S' color='" + color + "'>");
              
            }
            for (i = 0; i < 12; i++)
            {
                strCategories += "<category name='" + arrData[i, 0] + "' />";
                for (int j = 0; j <= ConDt.Rows.Count; j++)
                {
                    myal[j] += "<set value='" + arrData[i, j] + "' />";
                    tpaArr[j] += "<set value='" + arrData[i, j] + "' />";               

                }
            }
            strCategories += "</categories>";
            {
                for (int j = 0; j <= ConDt.Rows.Count; j++)
                {
                    myal[j] += "</dataset>";
                    tpaArr[j] += "</dataset>";
                    
                }
            }
            strXML += strCategories;
            for (int j = 1; j < myal.Count; j++)
            {
                strXML += myal[j].ToString();
            }
            for (int j = 1; j < myal.Count; j++)
            {
                strXML += tpaArr[j].ToString();
            }
            strXML += "</graph>";
            return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3DLineDY.swf", "", strXML, "HealthSprint", "1000", "600", true, true);
        }
        else
        {
            return null;
        }
        #endregion
    }
    private void FillConsultantGridview()
    {
        OracleDataAdapter oda = null;
        
        string SelectCmd = "";
        SelectCmd = "SELECT distinct pr_sex FROM commonview";
        try
        {
            oda = new OracleDataAdapter(SelectCmd, conn);
            DataTable dt = new DataTable();
            oda.Fill(dt);
            string cacheConsultant = Session.SessionID + "_CONSULTANTS";
            Cache.Insert(cacheConsultant, dt, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
        }
        finally
        {
            oda.Dispose();
        }
    }
}
