/*'**************************************************************************************************
'   File Name			: Dashboard.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 27/10/2012  
'   Summary				: Dashboard Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 30/01/2013          Raj Kumar Sharma         Page design and technical design and develop  
 * ' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;


public partial class hConnect_DashboardTN : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DashboardBAL objDashboardBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            Response.AppendHeader("Refresh", AutoRefreshDuration);

            if (!IsPostBack)
            {

                FillZone();
                //FillProcedure();


                FillConsolidate();
                FillProcGrid();

                ddlDistrict.Items.FindByText("CHENNAI").Selected = true;
                FillZoneGrid(ddlDistrict.SelectedItem.Text.ToString());

                ddlGender.Items.FindByText("Male").Selected = true;
                FillGenderGrid(ddlGender.SelectedItem.Text.ToString());


            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);
        }
    }


    protected void ddlDistrict_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillZoneGrid(ddlDistrict.SelectedItem.Text.ToString());
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);

        }
    }

    protected void ddlGender_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillGenderGrid(ddlGender.SelectedItem.Text.ToString());
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);

        }

    }

   
    private void FillConsolidate()
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_PrauthStatus();
        GV_Preauth.DataSource = dt;
        GV_Preauth.DataBind();

        dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_ClaimsStatus();
        GV_Claims.DataSource = dt;
        GV_Claims.DataBind();
    }

    private void FillZoneGrid(string zone)
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Zone_Preauth(zone);
        GV_Zone_Preauth.DataSource = dt;
        GV_Zone_Preauth.DataBind();

        dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Zone_Claims(zone);
        GV_Zone_Claims.DataSource = dt;
        GV_Zone_Claims.DataBind();

        lblDist.Text = "Zone : " + zone;
    }

    private void FillGenderGrid(string gender)
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Gender_Preauth(gender);
        GV_Gender_Preauth.DataSource = dt;
        GV_Gender_Preauth.DataBind();

        dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Gender_Claims(gender);
        GV_Gender_Claims.DataSource = dt;
        GV_Gender_Claims.DataBind();

        lblGender.Text = "Gender : " + gender;
    }


    private void FillProcGrid()
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Proc_Preauth();
        GV_Proc_Preauth.DataSource = dt;
        GV_Proc_Preauth.DataBind();

        dt = new DataTable();
        dt = objDashboardBAL.getEmpMis_Proc_Claims();
        GV_Proc_Claims.DataSource = dt;
        GV_Proc_Claims.DataBind();
    }


    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            ddlDistrict.Items.Clear();
            string payercode = "T_18193";
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            ddlDistrict.Items.Insert(i, "Select Payer Zone/District");
            ddlDistrict.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrict.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


}
