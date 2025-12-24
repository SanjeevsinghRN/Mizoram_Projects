using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InfoSoftGlobal;
using System.Drawing;

public partial class LabSync_PowerUserMISHistoGram : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DataTable dt = new DataTable();
    HelperBAL objHelperBAL = null;
    PowerUserMISBAL objPowerUserMISBAL = null;
    string entitytype = "";
    string location = "";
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
            Label2.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Label2.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void GenerateGraph()
    {
        objPowerUserMISBAL = new PowerUserMISBAL();
        string conquery = "";
        try
        {

            string userRole = Session["userrole"].ToString().Trim();
            string entitycode1 = Convert.ToString(Session["entitycode"]).Trim();

            if (Request.QueryString["entitytype"] != null)
            {
                entitytype = Convert.ToString(Request.QueryString["entitytype"]).Trim();
            }
            if (Request.QueryString["location"] != null)
            {
                location = Convert.ToString(Request.QueryString["location"]).Trim();
            }
            dt = objPowerUserMISBAL.GenerateGraphHistroGram(entitycode1, userRole, entitytype, location);
        }
        finally
        {
            objPowerUserMISBAL = null;
        }
    }

    public string CreateChart()
    {
        if (dt.Rows.Count > 0)
        {
            int monthcount = dt.Rows.Count;
            string[,] arrData = new string[monthcount, 2];
            int monthcnt = 0;
            foreach (DataRow dr1 in dt.Rows)
            {
                arrData[monthcnt, 0] = dr1["entityname"].ToString().Replace("&", "and").Replace("'", "");
                arrData[monthcnt, 1] = dr1["Total"].ToString();
                monthcnt++;
            }
            string strXML = "";
            string strCategories, strDataQty;
            if (Request.QueryString["entitytype"] != null)
            {
                strXML = "<graph caption='Entity Wise Users ' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='10'>";
            }
            if (Request.QueryString["location"] != null)
            {
                strXML = "<graph caption='Entity Wise Users from " + location + "' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='10'>";
            }
            strCategories = "<categories>";
            ArrayList myal = new ArrayList();
            ArrayList tpaArr = new ArrayList();
            string color = "";
            Color colorcode;
            Random rand = new Random();
            for (int j = 0; j <= monthcount; j++)
            {
                colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                color = colorcode.Name;
                if (j == 0)
                {
                    myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                }
                else
                {
                    myal.Insert(j, "<dataset seriesName='" + arrData[j - 1, 0] + "' color='" + color + "'>");
                }
            }
            if (Request.QueryString["entitytype"] != null)
            {
                strCategories += "<category name='Total Users ' />";
            }
            if (Request.QueryString["location"] != null)
            {
                strCategories += "<category name='Users ' />";
            }
            for (int j = 0; j <= monthcount; j++)
            {
                if (j == 0)
                {
                    myal[j] += "<set value='' />";
                }
                else
                {
                    myal[j] += "<set value='" + arrData[j - 1, 1] + "' />";
                }
            }
            strCategories += "</categories>";
            {
                for (int j = 0; j <= monthcount; j++)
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
            return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "CreateChart", "900", "400", true, true);
        }
        else
        {
            return null;
        }
    }

    private bool validate()
    {
        bool retval = true;
        objHelperBAL = new HelperBAL();
        if ((Request.QueryString["entitytype"]) != null)
        {
            entitytype = Convert.ToString(Request.QueryString["entitytype"]).Trim();
            if ((entitytype.Length > 1) && (entitytype.Length <= 10))
            {
                if (objHelperBAL.CheckBlackList(entitytype))
                {
                    retval = false;
                }
            }
        }
        else if ((Request.QueryString["location"]) != null)
        {
            location = Convert.ToString(Request.QueryString["location"]).Trim();
            if ((location.Length > 3) && (location.Length <= 50))
            {
                if (objHelperBAL.CheckBlackList(location))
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
