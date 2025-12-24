using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using InfoSoftGlobal;

public partial class LabSync_PowerUserMISGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PowerUserMISBAL objPowerUserMISBAL = null;
    // OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    CreateGraphs();
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    public string EntitywiseCreateChart()
    {
        if (Session["userid"] != null)
        {
            DataTable dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userRole = Convert.ToString(Session["userrole"]).Trim();
            Random rand = new Random();
            ArrayList myal = new ArrayList();
            ArrayList tpaArr = new ArrayList();
            string color = "";
            Color colorcode;
            objPowerUserMISBAL = new PowerUserMISBAL();
            try
            {
                dt = objPowerUserMISBAL.EntitywiseCreateChart(entitycode, userRole);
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
                    string strXML, strCategories, strDataQty;
                    strXML = "<graph caption='' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='10'>";
                    strCategories = "<categories>";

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
                    strCategories += "<category name='Total Users ' />";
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
                    return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "CreateChart", "470", "300", true, true);
                }
                else
                {
                    return null;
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
        else
        {
            return null;
        }
    }

    public string CreateRolewiseChart()
    {
        if (Session["userid"] != null)
        {
            string conquery = "";
            string sql = "";
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userRole = Convert.ToString(Session["userrole"]).Trim();
            DataTable dt = new DataTable();
            objPowerUserMISBAL = new PowerUserMISBAL();
            int monthcnt = 0;
            ArrayList myal = new ArrayList();
            ArrayList tpaArr = new ArrayList();
            Random rand = new Random();
            string color = "";
            Color colorcode;
            try
            {
                dt = objPowerUserMISBAL.CreateRolewiseChart(entitycode, userRole);
                if (dt.Rows.Count > 0)
                {
                    int monthcount = dt.Rows.Count;
                    string[,] arrData = new string[monthcount, 2];
                    foreach (DataRow dr1 in dt.Rows)
                    {
                        arrData[monthcnt, 0] = dr1["ROLENAME"].ToString().Replace("&", "and").Replace("'", "");
                        arrData[monthcnt, 1] = dr1["USEROLE"].ToString();
                        monthcnt++;
                    }
                    string strXML, strCategories, strDataQty;
                    strXML = "<graph caption='' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='10'>";
                    strCategories = "<categories>";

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
                    strCategories += "<category name='Users' />";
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
                    return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "CreateRoleChart", "500", "300", true, true);
                }
                else
                {
                    return null;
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
        else
        {
            return null;
        }
    }

    protected void CreateGraphs()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Convert.ToString(Session["userrole"]).Trim();

        DataTable dt = new DataTable();
        DataTable dt2 = new DataTable();
        DataTable dt3 = new DataTable();
        DataTable dt4 = new DataTable();
        objPowerUserMISBAL = new PowerUserMISBAL();
        try
        {
            # region entitytype user wise Pie cahrt
            dt = objPowerUserMISBAL.CreateGraphsEntitytypeUserWisePieCahrt(entitycode, userRole);
            if (dt.Rows.Count > 0)
            {
                bool isGraph = false;
                DataTable spDt = dt.DefaultView.ToTable(true, "entitytype1");
                string entitytypeuser = "";
                int apptcount = 0;
                foreach (DataRow dr in spDt.Rows)
                {
                    apptcount = 0;
                    isGraph = true;
                    foreach (DataRow dr1 in dt.Rows)
                    {
                        if (dr1["entitytype1"].ToString().Equals(dr["entitytype1"].ToString()))
                        {
                            if (apptcount == 0)
                            {
                                entitytypeuser = entitytypeuser + "|" + dr1["entitytype"].ToString().Replace(",", "");
                            }
                            apptcount = apptcount + Convert.ToInt32(dr1["total"]);
                        }
                    }
                    entitytypeuser = entitytypeuser + "," + apptcount.ToString() + "," + dr["entitytype1"].ToString();
                }
                if (isGraph)
                {
                    ViewState["entitytypeuser_name_count"] = entitytypeuser.Trim('|');
                    entitytypeuserwisepie.Visible = true;
                }
                else
                {
                    ViewState["entitytypeuser_name_count"] = "";
                    entitytypeuserwisepie.Visible = false;
                }
            }
            #endregion

            # region Entity Type Wise Pie Chart
            string EntityType = "";
            dt2 = objPowerUserMISBAL.CreateGraphsEntitytypeWisePieCahrt(entitycode, userRole);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt2.Rows)
                {
                    EntityType = EntityType + "|" + dr["entitytype"].ToString() + "," + dr["COUNT"].ToString() + "," + dr["entitytype1"].ToString();
                }
                ViewState["entitytype_name_count"] = EntityType.Trim('|');
            }
            else
            {
                ViewState["entitytype_name_count"] = "";
                entitytypewisepie.Visible = false;
            }
            #endregion

            # region Entity  Wise Active Inactive Pie
            dt3 = objPowerUserMISBAL.CreateGraphsEntityWiseActiveInactivePie(entitycode, userRole);
            if (dt3.Rows.Count > 0)
            {
                string useractive = "";
                string users = "";
                foreach (DataRow dr in dt3.Rows)
                {
                    users = "Active: " + dr["ACTIVE"].ToString() + "\\nInActive: " + dr["INACTIVE"].ToString();
                    useractive = useractive + "|" + dr["entityname"].ToString().Replace("'", "").Replace(",", " ") + "\\n" + users + "," + dr["Total"].ToString() + "," + dr["entitycode"].ToString();
                }
                ViewState["entitywise_active_inactive"] = useractive.Trim('|');
            }
            else
            {
                ViewState["entitywise_active_inactive"] = "";
                DivActiveinactive.Visible = false;
            }
            #endregion

            # region Location  wise Entity Pie
            string locationname = "";
            dt4 = objPowerUserMISBAL.CreateGraphsLocationWiseEntityPie(entitycode, userRole);
            if (dt4.Rows.Count > 0)
            {
                foreach (DataRow dr in dt4.Rows)
                {
                    locationname = locationname + "|" + dr["city"].ToString() + "," + dr["TOTAL"].ToString();
                }
                ViewState["locationwise_name_count"] = locationname.Trim('|');
            }
            else
            {
                ViewState["locationwise_name_count"] = "";
                locationwisepie.Visible = false;
            }
            #endregion
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt2 != null)
            {
                dt2.Dispose();
            }
            if (dt3 != null)
            {
                dt3.Dispose();
            }
            if (dt4 != null)
            {
                dt4.Dispose();
            }
        }
    }
    #endregion
}
