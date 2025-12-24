using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using InfoSoftGlobal;
using System.Drawing;
using System.Collections;

public partial class LabSync_PowerMisActiveinactive : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    PowerUserMISBAL objPowerUserMISBAL = null;
    DataTable fdt = new DataTable();
    string entitycode = "";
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
                    string userRole = Convert.ToString(Session["userrole"]).Trim();
                    string entitycode1 = Convert.ToString(Session["entitycode"]).Trim(); ;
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
    private bool validate()
    {
        bool retval = true;
        objHelperBAL = new HelperBAL();
        string entitycode = "";
        try
        {
            if ((Request.QueryString["entitycode"]) != null)
            {
                entitycode = Convert.ToString(Request.QueryString["entitycode"]).Trim();
                if ((entitycode.Length > 3) && (entitycode.Length <= 50))
                {
                    if (objHelperBAL.CheckBlackList(entitycode))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
        }
        finally
        {
            objHelperBAL = null;
        }
        return retval;
    }

    public string activeinactiveChart()
    {
        if (fdt.Rows.Count > 0)
        {
            string[,] entitynameArr = new string[500, 2];
            DataTable MonthDt = fdt.DefaultView.ToTable(true, "USERROLE");
            int monthcount = MonthDt.Rows.Count;
            string[,] arrData = new string[monthcount, 500];
            int noOfEntities = 0;
            foreach (DataRow drow in MonthDt.Rows)
            {
                arrData[noOfEntities, 0] = drow["USERROLE"].ToString();
                entitynameArr[noOfEntities, 0] = drow["USERROLE"].ToString();
                entitynameArr[noOfEntities, 1] = drow["USERROLE"].ToString().Replace("'", "").Replace("&", "");
                noOfEntities++;
            }
            string[] Gender = new string[] { "Y", "N" };
            string[] Gender1 = new string[] { "Active", "Inactive" };
            int monthcnt;
            for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
            {
                for (int i = 0; i < Gender.Length; i++)
                {
                    foreach (DataRow dr1 in fdt.Rows)
                    {
                        if ((Gender[i].Equals(dr1["active"].ToString().Trim())) && (arrData[monthcnt, 0].Equals(dr1["USERROLE"].ToString().Trim())))
                        {
                            arrData[monthcnt, i + 1] = dr1["usercnt"].ToString();
                            break;
                        }
                    }
                }
            }
            fdt.Dispose();
            string strXML, strCategories, strDataQty;
            strXML = "<graph caption='Role wise Active/Inactive Users'   formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";
            strCategories = "<categories>";
            ArrayList myal = new ArrayList();
            ArrayList tpaArr = new ArrayList();
            string color = "";
            Color colorcode;
            Random rand = new Random();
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
                    myal.Insert(j, "<dataset seriesName='" + Gender1[j - 1] + "' color='" + color + "'>");
                }
            }
            for (int i = 0; i < monthcount; i++)
            {
                strCategories += "<category name='" + entitynameArr[i, 1] + "' />";
                for (int j = 0; j <= Gender.Length; j++)
                {
                    myal[j] += "<set value='" + arrData[i, j] + "' />";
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
            strXML += "</graph>";
            return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "activeinactiveChart", "900", "400", true, true);
        }
        else
        {
            return null;
        }
    }

    private void GenerateGraph()
    { 
        string conquery = "";
        objPowerUserMISBAL = new PowerUserMISBAL();
        entitycode = Convert.ToString(Request.QueryString["entitycode"]).Trim();
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode1 = Convert.ToString(Session["entitycode"]);
        fdt = objPowerUserMISBAL.GenerateGraphactiveinactive(entitycode, userRole, entitycode1);
    }
    #endregion
}
