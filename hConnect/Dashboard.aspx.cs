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


public partial class hConnect_Dashboard : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DashboardBAL objDashboardBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    #endregion

    #region EVENTS

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            Response.AppendHeader("Refresh", AutoRefreshDuration);

            if (!IsPostBack)
            {

                FillAgeLimit();
                FillPreauthData();
                FillClaimsData();
                FillPaid();
                FillUnPaid();
                FillCancelled();
                FillClaimsGenderWise();
                FillPreauthGenderWise();
                //FillDistricts();
                FillZone();

                ddlDistrict_OnSelectedIndexChanged(null, null);
                ddlAgeLimit_OnSelectedIndexChanged(null, null);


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

    protected void ddlAgeLimit_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {


            clearAge();
            clearClaimsAge();
            FillPreauthAgeWise(ddlAgeLimit.SelectedItem.Value);
            FillClaimsAgeWise(ddlAgeLimit.SelectedItem.Value);
            //ViewState["Dash"] = "";

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);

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
            ClearClaimsDistrict();
            ClearDistrict();
            FillPreauthDistrictWise(ddlDistrict.SelectedItem.Value.Trim().ToUpper());
            FillClaimsDistrictWise(ddlDistrict.SelectedItem.Value.Trim().ToUpper());
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);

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
    #endregion

    #region PRIVATE MENTHODS

    /********Preauth************/
    private void FillPreauthData()
    {

        try
        {
            objDashboardBAL = new DashboardBAL();
            DataTable dt = new DataTable();
            dt = objDashboardBAL.getPreauth();

            if (dt.Rows.Count > 0)
            {

                lblSubAmt24hr.Text = Convert.ToString(dt.Rows[12]["Amount"]).Trim();
                if (lblSubAmt24hr.Text.Length < 1)
                    lblSubAmt24hr.Text = "0.00";

                lblSubAmtCum.Text = Convert.ToString(dt.Rows[13]["Amount"]).Trim();
                if (lblSubAmtCum.Text.Length < 1)
                    lblSubAmtCum.Text = "0.00";
                lblSubNo24hr.Text = Convert.ToString(dt.Rows[12]["No"]).Trim();
                lblSubNoCum.Text = Convert.ToString(dt.Rows[13]["No"]).Trim();


                lblAppr24amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblAppr24amt.Text.Length < 1)
                    lblAppr24amt.Text = "0.00";
                lblAppr24hr.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
                lblApprCumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblApprCumAmt.Text.Length < 1)
                    lblApprCumAmt.Text = "0.00";
                lblApprCum.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();

                lblDenAmt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblDenAmt.Text.Length < 1)
                    lblDenAmt.Text = "0.00";
                lblDenAmtCum.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblDenAmtCum.Text.Length < 1)
                    lblDenAmtCum.Text = "0.00";
                lblDenNo24hr.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
                lblDenNocum.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


                LblEnh24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (LblEnh24Amt.Text.Length < 1)
                    LblEnh24Amt.Text = "0.00";
                lblEnhCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblEnhCumAmt.Text.Length < 1)
                    lblEnhCumAmt.Text = "0.00";
                lblEnh24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
                lblEnhCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();


                lblEnhd24Amt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblEnhd24Amt.Text.Length < 1)
                    lblEnhd24Amt.Text = "0.00";
                lblEnhdCumAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblEnhdCumAmt.Text.Length < 1)
                    lblEnhdCumAmt.Text = "0.00";
                lblEnhd24no.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();
                lblEnhdCumNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();


                lblEnhDnt24Amt.Text = Convert.ToString(dt.Rows[8]["Amount"]).Trim();
                if (lblEnhDnt24Amt.Text.Length < 1)
                    lblEnhDnt24Amt.Text = "0.00";
                lblEnhDntCumAmt.Text = Convert.ToString(dt.Rows[9]["Amount"]).Trim();
                if (lblEnhDntCumAmt.Text.Length < 1)
                    lblEnhDntCumAmt.Text = "0.00";
                lblEnhDnt24No.Text = Convert.ToString(dt.Rows[8]["No"]).Trim();
                lblEnhDntCumNo.Text = Convert.ToString(dt.Rows[9]["No"]).Trim();



                lblNeedInfo24Amnt.Text = Convert.ToString(dt.Rows[10]["Amount"]).Trim();
                if (lblNeedInfo24Amnt.Text.Length < 1)
                    lblNeedInfo24Amnt.Text = "0.00";
                lblNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[11]["Amount"]).Trim();
                if (lblNeedInfoCumAmt.Text.Length < 1)
                    lblNeedInfoCumAmt.Text = "0.00";
                lblNeedInfo24No.Text = Convert.ToString(dt.Rows[10]["No"]).Trim();
                lblNeedInfoCumNo.Text = Convert.ToString(dt.Rows[11]["No"]).Trim();

                //string format = "ddd dd MMM yyyy h:mm tt zzz";
                //CultureInfo provider = CultureInfo.InvariantCulture;
                //DateTime result = DateTime.ParseExact(dt.Rows[0]["updatedon"], format, provider);
                //DateTime.ParseExact("12/02/21 10:56:09", "yy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture).ToString("MMM. dd, yyyy HH:mm:ss");

                

            }

        }
        catch (HttpException ex)
        {
            throw ex;
        }
    }

    private void FillPreauthDistrictWise(string district)
    {
        try
        {
            objDashboardBAL = new DashboardBAL();

            DataTable dt = new DataTable();
            dt = objDashboardBAL.getPreauthDistrictWise(district.Trim().ToUpper());

            if (dt.Rows.Count > 0)
            {
              

                foreach (DataRow dr in dt.Rows)
                {

                    if (dr.ItemArray[0].Equals("SUBMITTED1"))
                    {

                        if (lblDisSub24Amt.Text.Length < 1)
                            lblDisSub24Amt.Text = "0.00";
                        else
                        {
                            lblDisSub24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        }
                        lblDisSub24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblDisSub24Amt.Text = "0.00";
                    //    lblDisSub24No.Text = "0";
                    //}

                    if (dr.ItemArray[0].Equals("SUBMITTED2"))
                    {
                        lblDisSubCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblDisSubCumAmt.Text.Length < 1)
                            lblDisSubCumAmt.Text = "0.00";
                        lblDisSubCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblDisSubCumAmt.Text = "0.00";
                    //    lblDisSubCumNo.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("DENIED1"))
                    {
                        lblDisDnd24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblDisDnd24Amt.Text.Length < 1)
                            lblDisDnd24Amt.Text = "0.00";
                        lblDisDnd24No.Text = Convert.ToString(dr["No"]).Trim();

                    }
                    //else
                    //{
                    //    lblDisDnd24Amt.Text = "0.00";
                    //    lblDisDnd24No.Text = "0";
                    //}

                    if (dr.ItemArray[0].Equals("DENIED2"))
                    {
                        lblDisDndCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblDisDndCumAmt.Text.Length < 1)
                            lblDisDndCumAmt.Text = "0.00";
                        lblDisDndCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblDisDndCumAmt.Text = "0.00";
                    //    lblDisDndCumNo.Text = "0";
                    //}

                    if (dr.ItemArray[0].Equals("APPROVED1"))
                    {
                        if (lblDisA24Amt.Text.Length < 1)
                            lblDisA24Amt.Text = "0.00";
                        else
                            lblDisA24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblDisA24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblDisA24Amt.Text = "0.00";
                    //    lblDisA24No.Text = "0";
                    //}

                    if (dr.ItemArray[0].Equals("APPROVED2"))
                    {
                        if (lblDisACumAmt.Text.Length < 1)
                            lblDisACumAmt.Text = "0.00";
                        else
                            lblDisACumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblDisACumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblDisACumAmt.Text = "0.00";
                    //    lblDisACumNo.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCE1"))
                    {
                        if (lblPDstcEnh24Amt.Text.Length < 1)
                            lblPDstcEnh24Amt.Text = "0.00";
                        else
                            lblPDstcEnh24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDstcEnh24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDstcEnh24Amt.Text = "0.00";
                    //    lblPDstcEnh24No.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCE2"))
                    {
                        if (lblPDstcEnhCumAmt.Text.Length < 1)
                            lblPDstcEnhCumAmt.Text = "0.00";
                        else
                            lblPDstcEnhCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDstcEnhCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDstcEnhCumAmt.Text = "0.00";
                    //    lblPDstcEnhCumNo.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCED1"))
                    {
                        if (lblPDstEnhd24Amt.Text.Length < 1)
                            lblPDstEnhd24Amt.Text = "0.00";
                        else
                            lblPDstEnhd24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDstEnhd24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDstEnhd24Amt.Text = "0.00";
                    //    lblPDstEnhd24No.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCED2"))
                    {
                        if (lblPDstEnhdCumAmt.Text.Length < 1)
                            lblPDstEnhdCumAmt.Text = "0.00";
                        else
                            lblPDstEnhdCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDstEnhdCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDstEnhdCumAmt.Text = "0.00";
                    //    lblPDstEnhdCumNo.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCE-DENIED1"))
                    {
                        if (lblPDistEnhDnd24Amt.Text.Length < 1)
                            lblPDistEnhDnd24Amt.Text = "0.00";
                        else
                            lblPDistEnhDnd24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDistEnhDnd24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDistEnhDnd24Amt.Text = "0.00";
                    //    lblPDistEnhDnd24No.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("ENHANCE-DENIED2"))
                    {
                        if (lblPDistEnhDndCumAmt.Text.Length < 1)
                            lblPDistEnhDndCumAmt.Text = "0.00";
                        else
                            lblPDistEnhDndCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDistEnhDndCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDistEnhDndCumAmt.Text = "0.00";
                    //    lblPDistEnhDndCumNo.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("NEED MORE INFO1"))
                    {
                        if (lblPDistNeedInfo24Amt.Text.Length < 1)
                            lblPDistNeedInfo24Amt.Text = "0.00";
                        else
                            lblPDistNeedInfo24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDistNeedInfo24No.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDistNeedInfo24Amt.Text = "0.00";
                    //    lblPDistNeedInfo24No.Text = "0";
                    //}


                    if (dr.ItemArray[0].Equals("NEED MORE INFO2"))
                    {
                        if (lblPDistNeedInfoCumAmt.Text.Length < 1)
                            lblPDistNeedInfoCumAmt.Text = "0.00";
                        else
                            lblPDistNeedInfoCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblPDistNeedInfoCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }
                    //else
                    //{
                    //    lblPDistNeedInfoCumAmt.Text = "0.00";
                    //    lblPDistNeedInfoCumNo.Text = "0";

                }

            }
            else
                ClearDistrict();

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    private void FillPreauthAgeWise(string ageFlg)
    {
        try
        {
            objDashboardBAL = new DashboardBAL();
            DataTable dt = new DataTable();
            dt = objDashboardBAL.getPreauthAgeWise(ageFlg);
            if (dt.Rows.Count > 0)
            {
               

                lblageSub24Amt.Text = Convert.ToString(dt.Rows[12]["Amount"]).Trim();
                if (lblageSub24Amt.Text.Length < 1)
                    lblageSub24Amt.Text = "0.00";
                lblageSub24No.Text = Convert.ToString(dt.Rows[12]["No"]).Trim();
                lblageSubCumAmt.Text = Convert.ToString(dt.Rows[13]["Amount"]).Trim();
                if (lblageSubCumAmt.Text.Length < 1)
                    lblageSubCumAmt.Text = "0.00";
                lblageSubCumNo.Text = Convert.ToString(dt.Rows[13]["No"]).Trim();

                lblAgeA24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblAgeA24Amt.Text.Length < 1)
                    lblAgeA24Amt.Text = "0.00";
                lblAgeACumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblAgeACumAmt.Text.Length < 1)
                    lblAgeACumAmt.Text = "0.00";
                lblAgeA24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
                lblAgeACumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();


                lblAgeD24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblAgeD24Amt.Text.Length < 1)
                    lblAgeD24Amt.Text = "0.00";
                lblAgeDCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblAgeDCumAmt.Text.Length < 1)
                    lblAgeDCumAmt.Text = "0.00";
                lblAgeD24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
                lblAgeDCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


                lblPAEnh24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (lblPAEnh24Amt.Text.Length < 1)
                    lblPAEnh24Amt.Text = "0.00";
                lblPAEnhCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblPAEnhCumAmt.Text.Length < 1)
                    lblPAEnhCumAmt.Text = "0.00";
                lblPAEnh24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
                lblPAEnhCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();

                lblPAEnhd24Amt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblPAEnhd24Amt.Text.Length < 1)
                    lblPAEnhd24Amt.Text = "0.00";
                lblPAEnhdCumAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblPAEnhdCumAmt.Text.Length < 1)
                    lblPAEnhdCumAmt.Text = "0.00";
                lblPAEnhd24No.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();
                lblPAEnhdCumNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();

                lblPAEnhcDnd24Amt.Text = Convert.ToString(dt.Rows[8]["Amount"]).Trim();
                if (lblPAEnhcDnd24Amt.Text.Length < 1)
                    lblPAEnhcDnd24Amt.Text = "0.00";
                lblPAEnhcDndCumAmt.Text = Convert.ToString(dt.Rows[9]["Amount"]).Trim();
                if (lblPAEnhcDndCumAmt.Text.Length < 1)
                    lblPAEnhcDndCumAmt.Text = "0.00";
                lblPAEnhcDnd24No.Text = Convert.ToString(dt.Rows[8]["No"]).Trim();
                lblPAEnhcDndCumNo.Text = Convert.ToString(dt.Rows[9]["No"]).Trim();


                lblPANeedInfo24Amt.Text = Convert.ToString(dt.Rows[10]["Amount"]).Trim();
                if (lblPANeedInfo24Amt.Text.Length < 1)
                    lblPANeedInfo24Amt.Text = "0.00";
                lblPANeedInfoCumAmt.Text = Convert.ToString(dt.Rows[11]["Amount"]).Trim();
                if (lblPANeedInfoCumAmt.Text.Length < 1)
                    lblPANeedInfoCumAmt.Text = "0.00";
                lblPANeedInfo24No.Text = Convert.ToString(dt.Rows[10]["No"]).Trim();
                lblPANeedInfoCumNo.Text = Convert.ToString(dt.Rows[11]["No"]).Trim();


            }
            else
                clearAge();


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillPreauthGenderWise()
    {
        try
        {
            objDashboardBAL = new DashboardBAL();
            DataTable dt = new DataTable();
            dt = objDashboardBAL.getPreauthGenderWise();

            if (dt.Rows.Count > 0)
            {
               
                lblMSubAmt.Text = Convert.ToString(dt.Rows[26]["Amount"]).Trim();
                if (lblMSubAmt.Text.Length < 1)
                    lblMSubAmt.Text = "0.00";
                lblMSubCumAmt.Text = Convert.ToString(dt.Rows[27]["Amount"]).Trim();
                if (lblMSubCumAmt.Text.Length < 1)
                    lblMSubCumAmt.Text = "0.00";
                lblMSub24No.Text = Convert.ToString(dt.Rows[26]["No"]).Trim();
                lblMSubCumNo.Text = Convert.ToString(dt.Rows[27]["No"]).Trim();


                lblMApr24Amt.Text = Convert.ToString(dt.Rows[14]["Amount"]).Trim();
                if (lblMApr24Amt.Text.Length < 1)
                    lblMApr24Amt.Text = "0.00";
                lblMAprCumAmt.Text = Convert.ToString(dt.Rows[15]["Amount"]).Trim();
                if (lblMAprCumAmt.Text.Length < 1)
                    lblMAprCumAmt.Text = "0.00";
                lblMApr24No.Text = Convert.ToString(dt.Rows[14]["No"]).Trim();
                lblMAprCumNo.Text = Convert.ToString(dt.Rows[15]["No"]).Trim();


                lblMD24Amt.Text = Convert.ToString(dt.Rows[16]["Amount"]).Trim();
                if (lblMD24Amt.Text.Length < 1)
                    lblMD24Amt.Text = "0.00";
                lblMDCumAmt.Text = Convert.ToString(dt.Rows[17]["Amount"]).Trim();
                if (lblMDCumAmt.Text.Length < 1)
                    lblMDCumAmt.Text = "0.00";
                lblMD24No.Text = Convert.ToString(dt.Rows[16]["No"]).Trim();
                lblMDCumNo.Text = Convert.ToString(dt.Rows[17]["No"]).Trim();

                lblFSub24Amt.Text = Convert.ToString(dt.Rows[12]["Amount"]).Trim();
                if (lblFSub24Amt.Text.Length < 1)
                    lblFSub24Amt.Text = "0.00";
                lblFSubCumAmt.Text = Convert.ToString(dt.Rows[13]["Amount"]).Trim();
                if (lblFSubCumAmt.Text.Length < 1)
                    lblFSubCumAmt.Text = "0.00";
                lblFSub24No.Text = Convert.ToString(dt.Rows[12]["No"]).Trim();
                lblFSubCumNo.Text = Convert.ToString(dt.Rows[13]["No"]).Trim();


                lblFA24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblFA24Amt.Text.Length < 1)
                    lblFA24Amt.Text = "0.00";
                lblFACumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblFACumAmt.Text.Length < 1)
                    lblFACumAmt.Text = "0.00";
                lblFA24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
                lblFACumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();

                lblFD24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblFD24Amt.Text.Length < 1)
                    lblFD24Amt.Text = "0.00";
                lblFDCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblFDCumAmt.Text.Length < 1)
                    lblFDCumAmt.Text = "0.00";
                lblFD24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
                lblFDCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();

                lblPEnh24Amt.Text = Convert.ToString(dt.Rows[18]["Amount"]).Trim();
                if (lblPEnh24Amt.Text.Length < 1)
                    lblPEnh24Amt.Text = "0.00";
                lblPEnhCumAmt.Text = Convert.ToString(dt.Rows[19]["Amount"]).Trim();
                if (lblPEnhCumAmt.Text.Length < 1)
                    lblPEnhCumAmt.Text = "0.00";
                lblPEnh24No.Text = Convert.ToString(dt.Rows[18]["No"]).Trim();
                lblPEnhCumNo.Text = Convert.ToString(dt.Rows[19]["No"]).Trim();


                lblPEnhd24Amt.Text = Convert.ToString(dt.Rows[20]["Amount"]).Trim();
                if (lblPEnhd24Amt.Text.Length < 1)
                    lblPEnhd24Amt.Text = "0.00";
                lblPEnhdCumAmt.Text = Convert.ToString(dt.Rows[21]["Amount"]).Trim();
                if (lblPEnhdCumAmt.Text.Length < 1)
                    lblPEnhdCumAmt.Text = "0.00";
                lblPEnhd24No.Text = Convert.ToString(dt.Rows[20]["No"]).Trim();
                lblPEnhdCumNo.Text = Convert.ToString(dt.Rows[21]["No"]).Trim();


                lblPEnDnd24Amt.Text = Convert.ToString(dt.Rows[22]["Amount"]).Trim();
                if (lblPEnDnd24Amt.Text.Length < 1)
                    lblPEnDnd24Amt.Text = "0.00";
                lblPEnDndCumAmt.Text = Convert.ToString(dt.Rows[23]["Amount"]).Trim();
                if (lblPEnDndCumAmt.Text.Length < 1)
                    lblPEnDndCumAmt.Text = "0.00";
                lblPEnDnd24No.Text = Convert.ToString(dt.Rows[22]["No"]).Trim();
                lblPEnDndCumNo.Text = Convert.ToString(dt.Rows[23]["No"]).Trim();

                lblPNeedInfo24Amt.Text = Convert.ToString(dt.Rows[24]["Amount"]).Trim();
                if (lblPNeedInfo24Amt.Text.Length < 1)
                    lblPNeedInfo24Amt.Text = "0.00";
                lblPNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[25]["Amount"]).Trim();
                if (lblPNeedInfoCumAmt.Text.Length < 1)
                    lblPNeedInfoCumAmt.Text = "0.00";
                lblPNeedInfo24No.Text = Convert.ToString(dt.Rows[24]["No"]).Trim();
                lblPNeedInfoCumNo.Text = Convert.ToString(dt.Rows[25]["No"]).Trim();


                lblPFEnh24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (lblPFEnh24Amt.Text.Length < 1)
                    lblPFEnh24Amt.Text = "0.00";
                lblPFEnhCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblPFEnhCumAmt.Text.Length < 1)
                    lblPFEnhCumAmt.Text = "0.00";
                lblPFEnh24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
                lblPFEnhCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();


                lblPFEnhcd24Amt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblPFEnhcd24Amt.Text.Length < 1)
                    lblPFEnhcd24Amt.Text = "0.00";
                lblPFEnhcdCumAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblPFEnhcdCumAmt.Text.Length < 1)
                    lblPFEnhcdCumAmt.Text = "0.00";
                lblPFEnhcd24No.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();
                lblPFEnhcdCumNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();


                lblPFEnhDnd24Amt.Text = Convert.ToString(dt.Rows[8]["Amount"]).Trim();
                if (lblPFEnhDnd24Amt.Text.Length < 1)
                    lblPFEnhDnd24Amt.Text = "0.00";
                lblPFEnhDndCumAmt.Text = Convert.ToString(dt.Rows[9]["Amount"]).Trim();
                if (lblPFEnhDndCumAmt.Text.Length < 1)
                    lblPFEnhDndCumAmt.Text = "0.00";
                lblPFEnhDnd24No.Text = Convert.ToString(dt.Rows[8]["No"]).Trim();
                lblPFEnhDndCumNo.Text = Convert.ToString(dt.Rows[9]["No"]).Trim();

                lblPFNeedInfo24Amt.Text = Convert.ToString(dt.Rows[10]["Amount"]).Trim();
                if (lblPFNeedInfo24Amt.Text.Length < 1)
                    lblPFNeedInfo24Amt.Text = "0.00";
                lblPFNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[11]["Amount"]).Trim();
                if (lblPFNeedInfoCumAmt.Text.Length < 1)
                    lblPFNeedInfoCumAmt.Text = "0.00";
                lblPFNeedInfo24No.Text = Convert.ToString(dt.Rows[10]["No"]).Trim();
                lblPFNeedInfoCumNo.Text = Convert.ToString(dt.Rows[11]["No"]).Trim();

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void clearAge()
    {
        lblageSub24Amt.Text = "0.00";
        lblageSub24No.Text = "0";
        lblageSubCumAmt.Text = "0.00";

        lblageSubCumNo.Text = "0";
        lblAgeA24Amt.Text = "0.00";

        lblAgeACumAmt.Text = "0.00";
        lblAgeA24No.Text = "0";
        lblAgeACumNo.Text = "0";

        lblAgeD24Amt.Text = "0.00";

        lblAgeDCumAmt.Text = "0.00";
        lblAgeD24No.Text = "0";
        lblAgeDCumNo.Text = "0";


        lblPAEnh24Amt.Text = "0.00";
        lblPAEnhCumAmt.Text = "0.00";
        lblPAEnhCumNo.Text = "0";
        lblPAEnh24No.Text = "0";

        lblPAEnhd24Amt.Text = "0.00";
        lblPAEnhdCumAmt.Text = "0.00";
        lblPAEnhd24No.Text = "0";
        lblPAEnhdCumNo.Text = "0";

        lblPAEnhcDnd24Amt.Text = "0.00";
        lblPAEnhcDndCumAmt.Text = "0.00";
        lblPAEnhcDnd24No.Text = "0";
        lblPAEnhcDndCumNo.Text = "0";

        lblPANeedInfo24Amt.Text = "0.00";
        lblPANeedInfoCumAmt.Text = "0.00";
        lblPANeedInfo24No.Text = "0";
        lblPANeedInfoCumNo.Text = "0";

    }

    private void ClearDistrict()
    {
        lblDisDnd24Amt.Text = "0.00";
        lblDisDnd24No.Text = "0";
        lblDisDndCumAmt.Text = "0.00";
        lblDisDndCumNo.Text = "0";

        lblDisA24Amt.Text = "0.00";
        lblDisA24No.Text = "0";
        lblDisACumAmt.Text = "0.00";
        lblDisACumNo.Text = "0";

        lblDisSubCumAmt.Text = "0.00";
        lblDisSubCumNo.Text = "0";
        lblDisSub24Amt.Text = "0.00";
        lblDisSub24No.Text = "0";

        lblPDstcEnh24Amt.Text = "0.00";
        lblPDstcEnh24No.Text = "0";
        lblPDstcEnhCumAmt.Text = "0.00";
        lblPDstcEnhCumNo.Text = "0";

        lblPDstEnhd24Amt.Text = "0.00";
        lblPDstEnhd24No.Text = "0";
        lblPDstEnhdCumAmt.Text = "0.00";
        lblPDstEnhdCumNo.Text = "0";

        lblPDistEnhDnd24Amt.Text = "0.00";
        lblPDistEnhDnd24No.Text = "0";
        lblPDistEnhDndCumAmt.Text = "0.00";
        lblPDistEnhDndCumNo.Text = "0";

        lblPDistNeedInfo24Amt.Text = "0.00";
        lblPDistNeedInfo24No.Text = "0";
        lblPDistNeedInfoCumAmt.Text = "0.00";
        lblPDistNeedInfoCumNo.Text = "0";

    }

    /**********End*************/


    /********Claims************/
    private void FillClaimsData()
    {

        try
        {
            DataTable dt = new DataTable();
            objDashboardBAL = new DashboardBAL();
            dt = objDashboardBAL.getClaims();

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["updatedon"] != null)
                {
                    DateTime updateOn = Convert.ToDateTime(dt.Rows[0]["updatedon"]);
                    lblUpdatedOn.Text = "Updated as on : " + updateOn.ToString("dd/MMM/yyyy HH:mm:ss");
                }
                else
                    Label1.Text = "Loading data.....";

                lblClm24SubAmt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblClm24SubAmt.Text.Length < 1)
                    lblClm24SubAmt.Text = "0.00";
                lblClm24SubNo.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();

                lblClmCumSubAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblClmCumSubAmt.Text.Length < 1)
                    lblClmCumSubAmt.Text = "0.00";
                lblClmCumSubNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();


                lblClm24ApprAmt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblClm24ApprAmt.Text.Length < 1)
                    lblClm24ApprAmt.Text = "0.00";
                lblClm24ApprNo.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();

                lblClmCumApprAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblClmCumApprAmt.Text.Length < 1)
                    lblClmCumApprAmt.Text = "0.00";
                lblClmCumApprNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();


                lblClm24DndAmt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblClm24DndAmt.Text.Length < 1)
                    lblClm24DndAmt.Text = "0.00";
                lblClm24DndNo.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();

                lblClmCumDndAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblClmCumDndAmt.Text.Length < 1)
                    lblClmCumDndAmt.Text = "0.00";
                lblClmCumDndNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


                lblClmNeedInfo24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (lblClmNeedInfo24Amt.Text.Length < 1)
                    lblClmNeedInfo24Amt.Text = "0.00";
                lblClmNeedInfo24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();

                lblClmNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblClmNeedInfoCumAmt.Text.Length < 1)
                    lblClmNeedInfoCumAmt.Text = "0.00";
                lblClmNeedInfoCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();
            }

        }
        catch (HttpException ex)
        {
            throw ex;
        }
    }

    private void FillClaimsAgeWise(string ageFlg)
    {
        try
        {
            objDashboardBAL = new DashboardBAL();
            DataTable dt = new DataTable();
            dt = objDashboardBAL.getClaimsAgeWise(ageFlg);
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["updatedon"] != null)
                {
                    DateTime updateOn = Convert.ToDateTime(dt.Rows[0]["updatedon"]);
                    lblAge.Text = "Updated as on : " + updateOn.ToString("dd/MMM/yyyy HH:mm:ss");
                }
                else
                {
                    Label16.Text = "Loading data.....";
                }

                lblClmSub24Amt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblClmSub24Amt.Text.Length < 1)
                    lblClmSub24Amt.Text = "0.00";
                lblClmSub24No.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();
                lblClmSubCumAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblClmSubCumAmt.Text.Length < 1)
                    lblClmSubCumAmt.Text = "0.00";
                lblClmSubCumNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();

                lblClmAgeA24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblClmAgeA24Amt.Text.Length < 1)
                    lblClmAgeA24Amt.Text = "0.00";
                lblClmAgeACumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblClmAgeACumAmt.Text.Length < 1)
                    lblClmAgeACumAmt.Text = "0.00";
                lblClmAgeA24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
                lblClmAgeACumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();


                lblClmAgeD24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblClmAgeD24Amt.Text.Length < 1)
                    lblClmAgeD24Amt.Text = "0.00";
                lblClmAgeDCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblClmAgeDCumAmt.Text.Length < 1)
                    lblClmAgeDCumAmt.Text = "0.00";
                lblClmAgeD24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
                lblClmAgeDCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


                lblCANeedInfo24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (lblCANeedInfo24Amt.Text.Length < 1)
                    lblCANeedInfo24Amt.Text = "0.00";
                lblCANeedInfo24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
                lblCANeedInfoCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblCANeedInfoCumAmt.Text.Length < 1)
                    lblCANeedInfoCumAmt.Text = "0.00";
                lblCANeedInfoCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();

            }
            else
                clearClaimsAge();


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void clearClaimsAge()
    {
        lblClmSub24Amt.Text = "0.00";
        lblClmSub24No.Text = "0";
        lblClmSubCumAmt.Text = "0.00";
        lblClmSubCumNo.Text = "0";

        lblClmAgeA24Amt.Text = "0.00";
        lblClmAgeACumAmt.Text = "0.00";
        lblClmAgeA24No.Text = "0";
        lblClmAgeACumNo.Text = "0";

        lblClmAgeD24Amt.Text = "0.00";
        lblClmAgeDCumAmt.Text = "0.00";
        lblClmAgeD24No.Text = "0";
        lblClmAgeDCumNo.Text = "0";

        lblCANeedInfo24Amt.Text = "0.00";
        lblCANeedInfoCumAmt.Text = "0.00";
        lblCANeedInfo24No.Text = "0";
        lblCANeedInfoCumNo.Text = "0";
    }

    private void FillClaimsGenderWise()
    {
        try
        {
            objDashboardBAL = new DashboardBAL();
            DataTable dt = new DataTable();
            dt = objDashboardBAL.getClaimsGenderWise();

            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["updatedon"] != null)
                {
                    DateTime updateOn = Convert.ToDateTime(dt.Rows[0]["updatedon"]);
                    lblSex.Text = "Updated as on : " + updateOn.ToString("dd/MMM/yyyy HH:mm:ss");
                }
                else
                {
                    Label14.Text = "Loading data.....";
                }

                lblCMSub24Amt.Text = Convert.ToString(dt.Rows[14]["Amount"]).Trim();
                if (lblCMSub24Amt.Text.Length < 1)
                    lblCMSub24Amt.Text = "0.00";
                lblCMSubCumAmt.Text = Convert.ToString(dt.Rows[15]["Amount"]).Trim();
                if (lblCMSubCumAmt.Text.Length < 1)
                    lblCMSubCumAmt.Text = "0.00";
                lblCMSub24No.Text = Convert.ToString(dt.Rows[14]["No"]).Trim();
                lblCMSubCumNo.Text = Convert.ToString(dt.Rows[15]["No"]).Trim();


                lblCMAppr24Amt.Text = Convert.ToString(dt.Rows[8]["Amount"]).Trim();
                if (lblCMAppr24Amt.Text.Length < 1)
                    lblCMAppr24Amt.Text = "0.00";
                lblCMApprCumAmt.Text = Convert.ToString(dt.Rows[9]["Amount"]).Trim();
                if (lblCMApprCumAmt.Text.Length < 1)
                    lblCMApprCumAmt.Text = "0.00";
                lblCMAppr24No.Text = Convert.ToString(dt.Rows[8]["No"]).Trim();
                lblCMApprCumNo.Text = Convert.ToString(dt.Rows[9]["No"]).Trim();


                lblPMDnd24Amt.Text = Convert.ToString(dt.Rows[10]["Amount"]).Trim();
                if (lblPMDnd24Amt.Text.Length < 1)
                    lblPMDnd24Amt.Text = "0.00";
                lblPMDndCumAmt.Text = Convert.ToString(dt.Rows[11]["Amount"]).Trim();
                if (lblPMDndCumAmt.Text.Length < 1)
                    lblPMDndCumAmt.Text = "0.00";
                lblPMDnd24No.Text = Convert.ToString(dt.Rows[10]["No"]).Trim();
                lblPMDndCumNo.Text = Convert.ToString(dt.Rows[11]["No"]).Trim();


                lblCMNeedInfo24Amt.Text = Convert.ToString(dt.Rows[12]["Amount"]).Trim();
                if (lblCMNeedInfo24Amt.Text.Length < 1)
                    lblCMNeedInfo24Amt.Text = "0.00";
                lblCMNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[13]["Amount"]).Trim();
                if (lblCMNeedInfoCumAmt.Text.Length < 1)
                    lblCMNeedInfoCumAmt.Text = "0.00";
                lblCMNeedInfo24No.Text = Convert.ToString(dt.Rows[12]["No"]).Trim();
                lblCMNeedInfoCumNo.Text = Convert.ToString(dt.Rows[13]["No"]).Trim();


                lblCFSub24Amt.Text = Convert.ToString(dt.Rows[6]["Amount"]).Trim();
                if (lblCFSub24Amt.Text.Length < 1)
                    lblCFSub24Amt.Text = "0.00";
                lblCFSubCumAmt.Text = Convert.ToString(dt.Rows[7]["Amount"]).Trim();
                if (lblCFSubCumAmt.Text.Length < 1)
                    lblCFSubCumAmt.Text = "0.00";
                lblCFSub24No.Text = Convert.ToString(dt.Rows[6]["No"]).Trim();
                lblCFSubCumNo.Text = Convert.ToString(dt.Rows[7]["No"]).Trim();


                lblCFAppr24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
                if (lblCFAppr24Amt.Text.Length < 1)
                    lblCFAppr24Amt.Text = "0.00";
                lblCFApprCumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
                if (lblCFApprCumAmt.Text.Length < 1)
                    lblCFApprCumAmt.Text = "0.00";
                lblCFAppr24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
                lblCFApprCumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();

                lblCFDnd24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
                if (lblCFDnd24Amt.Text.Length < 1)
                    lblCFDnd24Amt.Text = "0.00";
                lblCFDndCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
                if (lblCFDndCumAmt.Text.Length < 1)
                    lblCFDndCumAmt.Text = "0.00";
                lblCFDnd24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
                lblCFDndCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


                lblCFNeedInfo24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
                if (lblCFNeedInfo24Amt.Text.Length < 1)
                    lblCFNeedInfo24Amt.Text = "0.00";
                lblCFNeedInfoCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
                if (lblCFNeedInfoCumAmt.Text.Length < 1)
                    lblCFNeedInfoCumAmt.Text = "0.00";
                lblCFNeedInfo24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
                lblCFNeedInfoCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillClaimsDistrictWise(string district)
    {
        try
        {
            objDashboardBAL = new DashboardBAL();

            DataTable dt = new DataTable();
            dt = objDashboardBAL.getClaimsDistrictWise(district.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["updatedon"] != null)
                {
                    DateTime updateOn = Convert.ToDateTime(dt.Rows[0]["updatedon"]);
                    lblDist.Text = "Updated as on : " + updateOn.ToString("dd/MMM/yyyy HH:mm:ss");
                }
                else
                {
                    Label6.Text = "Loading data.....";
                }

                foreach (DataRow dr in dt.Rows)
                {

                    if (dr.ItemArray[0].Equals("SUBMITTED1"))
                    {

                        if (lblCDistSub24Amt.Text.Length < 1)
                            lblCDistSub24Amt.Text = "0.00";
                        else
                        {
                            lblCDistSub24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        }
                        lblCDistSub24No.Text = Convert.ToString(dr["No"]).Trim();
                    }


                    if (dr.ItemArray[0].Equals("SUBMITTED2"))
                    {
                        lblCDistSubCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblCDistSubCumAmt.Text.Length < 1)
                            lblCDistSubCumAmt.Text = "0.00";
                        lblCDistSubCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }



                    if (dr.ItemArray[0].Equals("DENIED1"))
                    {
                        lblCDnd24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblCDnd24Amt.Text.Length < 1)
                            lblCDnd24Amt.Text = "0.00";
                        lblCDnd24No.Text = Convert.ToString(dr["No"]).Trim();

                    }

                    if (dr.ItemArray[0].Equals("DENIED2"))
                    {
                        lblCDndCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        if (lblCDndCumAmt.Text.Length < 1)
                            lblCDndCumAmt.Text = "0.00";
                        lblCDndCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }


                    if (dr.ItemArray[0].Equals("APPROVED1"))
                    {
                        if (lblCAppr24Amt.Text.Length < 1)
                            lblCAppr24Amt.Text = "0.00";
                        else
                            lblCAppr24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblCAppr24No.Text = Convert.ToString(dr["No"]).Trim();
                    }

                    if (dr.ItemArray[0].Equals("APPROVED2"))
                    {
                        if (lblCApprCumAmt.Text.Length < 1)
                            lblCApprCumAmt.Text = "0.00";
                        else
                            lblCApprCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblCApprCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }



                    if (dr.ItemArray[0].Equals("NEED MORE INFO1"))
                    {
                        if (lblCNeedInfo24Amt.Text.Length < 1)
                            lblCNeedInfo24Amt.Text = "0.00";
                        else
                            lblCNeedInfo24Amt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblCNeedInfo24No.Text = Convert.ToString(dr["No"]).Trim();
                    }


                    if (dr.ItemArray[0].Equals("NEED MORE INFO2"))
                    {
                        if (lblCNeedInfoCumAmt.Text.Length < 1)
                            lblCNeedInfoCumAmt.Text = "0.00";
                        else
                            lblCNeedInfoCumAmt.Text = Convert.ToString(dr["Amount"]).Trim();
                        lblCNeedInfoCumNo.Text = Convert.ToString(dr["No"]).Trim();
                    }

                }

            }
            else
                ClearClaimsDistrict();

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    private void ClearClaimsDistrict()
    {
        lblCDistSub24Amt.Text = "0.00";
        lblCDistSub24No.Text = "0";
        lblCDistSubCumAmt.Text = "0.00";
        lblCDistSubCumNo.Text = "0";
        lblCDnd24Amt.Text = "0.00";
        lblCDnd24No.Text = "0";
        lblCDndCumAmt.Text = "0.00";
        lblCDndCumNo.Text = "0";
        lblCAppr24Amt.Text = "0.00";
        lblCAppr24No.Text = "0";
        lblCApprCumAmt.Text = "0.00";
        lblCApprCumNo.Text = "0";
        lblCNeedInfo24Amt.Text = "0.00";
        lblCNeedInfo24No.Text = "0";
        lblCNeedInfoCumAmt.Text = "0.00";
        lblCNeedInfoCumNo.Text = "0";
    }

    /**********End*************/


    private void FillAgeLimit()
    {
        /******** Preauth Age Limit *******/
        ddlAgeLimit.Items.Insert(0, " Select age-limit");
        ddlAgeLimit.Items[0].Value = "0";
        ddlAgeLimit.Items.Insert(1, "At birth to 5 years-Infant");
        ddlAgeLimit.Items[1].Value = "A";
        ddlAgeLimit.Items.Insert(2, "6 years to 13 years-Paediatrics");
        ddlAgeLimit.Items[2].Value = "B";
        ddlAgeLimit.Items.Insert(3, "14 to 19 years-Adolescent");
        ddlAgeLimit.Items[3].Value = "C";
        ddlAgeLimit.Items.Insert(4, "20 to 60-Adult");
        ddlAgeLimit.Items[4].Value = "D";
        ddlAgeLimit.Items.Insert(5, "61 and above - Geriatrics");
        ddlAgeLimit.Items[5].Value = "E";

        /************End*****************/

    }

    private void FillDistricts()
    {

        try
        {
            objEntityMemberDistrictDAL = new EntityMemberDistrictBAL();
            string Cachekey = "EntityDistrict_" + "T_18193";//T_18193
            DataTable dt = new DataTable();
            if (Cache[Cachekey] == null)
            {
                dt = objEntityMemberDistrictDAL.GetEntityDistrict("T_18193");//T_18193

            }
            dt = (DataTable)Cache[Cachekey];
            if (dt.Rows.Count > 0)
            {
                ddlDistrict.DataSource = dt;
                ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataBind();


            }
            ddlDistrict.Items.Insert(0, " Select district");
            ddlDistrict.Items[0].Value = "0";

        }
        catch (Exception ex)
        {
            throw ex;
        }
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
            bool zoneflag = false;
            int i = 0;
            ddlDistrict.Items.Insert(i, "Select Payer Zone/District");
            ddlDistrict.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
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

    /********e-Payment************/

    private void FillPaid()
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getPaid();
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["updatedon"] != null)
            {
                DateTime updateOn = Convert.ToDateTime(dt.Rows[0]["updatedon"]);
                lblepaymnt.Text = "Updated as on : " + updateOn.ToString("dd/MMM/yyyy HH:mm:ss");
            }
            else
            {
                Label10.Text = "Loading data.....";
            }

           

            DataRow[] Chennaidr1 = dt.Select("ZONES='Chennai Zone1'");
            foreach (DataRow dr1 in Chennaidr1)
            {
                lblttk24Amt.Text = Convert.ToString(dr1["Amount"]).Trim();
                if (lblttk24Amt.Text.Length < 1)
                    lblttk24Amt.Text = "0.00";
                lblttk24No.Text = Convert.ToString(dr1["No"]).Trim();
                if (lblttk24No.Text.Length < 1)
                    lblttk24No.Text = "0";
            }

            DataRow[] Chennaidr2 = dt.Select("ZONES='Chennai Zone2'");
            foreach (DataRow dr2 in Chennaidr2)
            {
                lblttkCumAmt.Text = Convert.ToString(dr2["Amount"]).Trim();
                if (lblttkCumAmt.Text.Length < 1)
                    lblttkCumAmt.Text = "0.00";
                lblttkCumNo.Text = Convert.ToString(dr2["No"]).Trim();
                if (lblttkCumNo.Text.Length < 1)
                    lblttkCumNo.Text = "0";
            }



            DataRow[] Maduaridr1 = dt.Select("ZONES='Madurai Zone1'");
            foreach (DataRow dr3 in Maduaridr1)
            {
                lblMdIn24Amt.Text = Convert.ToString(dr3["Amount"]).Trim();
                if (lblMdIn24Amt.Text.Length < 1)
                    lblMdIn24Amt.Text = "0.00";
                lblMdIn24No.Text = Convert.ToString(dr3["No"]).Trim();
            }

            DataRow[] Maduaridr2 = dt.Select("ZONES='Madurai Zone2'");
            foreach (DataRow dr4 in Maduaridr2)
            {
                lblMdInCumAmt.Text = Convert.ToString(dr4["Amount"]).Trim();
                if (lblMdInCumAmt.Text.Length < 1)
                    lblMdInCumAmt.Text = "0.00";
                lblMdInCumNo.Text = Convert.ToString(dr4["No"]).Trim();
            }


            DataRow[] Coimtoredr1 = dt.Select("ZONES='Coimbatore Zone1'");
            foreach (DataRow dr5 in Coimtoredr1)
            {
                lblMedi24Amt.Text = Convert.ToString(dr5["Amount"]).Trim();
                if (lblMedi24Amt.Text.Length < 1)
                    lblMedi24Amt.Text = "0.00";
                lblMedi24No.Text = Convert.ToString(dr5["No"]).Trim();
            }
            DataRow[] Coimtoredr2 = dt.Select("ZONES='Coimbatore Zone2'");
            foreach (DataRow dr6 in Coimtoredr2)
            {
                lblMediCumAmt.Text = Convert.ToString(dr6["Amount"]).Trim();
                if (lblMediCumAmt.Text.Length < 1)
                    lblMediCumAmt.Text = "0.00";
                lblMediNo.Text = Convert.ToString(dr6["No"]).Trim();
            }




            //lblttk24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
            //if (lblttk24Amt.Text.Length < 1)
            //    lblttk24Amt.Text = "0.00";
            //lblttkCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
            //if (lblttkCumAmt.Text.Length < 1)
            //    lblttkCumAmt.Text = "0.00";
            //lblttk24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
            //lblttkCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();


            //lblMedi24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
            //if (lblMedi24Amt.Text.Length < 1)
            //    lblMedi24Amt.Text = "0.00";
            //lblMediCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
            //if (lblMediCumAmt.Text.Length < 1)
            //    lblMediCumAmt.Text = "0.00";
            //lblMedi24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
            //lblMediNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();


            //lblMdIn24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
            //if (lblMdIn24Amt.Text.Length < 1)
            //    lblMdIn24Amt.Text = "0.00";
            //lblMdInCumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
            //if (lblMdInCumAmt.Text.Length < 1)
            //    lblMdInCumAmt.Text = "0.00";
            //lblMdIn24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
            //lblMdInCumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();

        }
    }

    private void FillUnPaid()
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getUnPaid();

        if (dt.Rows.Count > 0)
        {

            DataRow[] Chennaidr1 = dt.Select("ZONES='Chennai Zone1'");
            foreach (DataRow dr1 in Chennaidr1)
            {
                lblUttk24Amt.Text = Convert.ToString(dr1["Amount"]).Trim();
                if (lblUttk24Amt.Text.Length < 1)
                    lblUttk24Amt.Text = "0.00";
                lblUttk24No.Text = Convert.ToString(dr1["No"]).Trim();
                if (lblUttk24No.Text.Length < 1)
                    lblUttk24No.Text = "0";
            }

            DataRow[] Chennaidr2 = dt.Select("ZONES='Chennai Zone2'");
            foreach (DataRow dr2 in Chennaidr2)
            {
                lblUttkCumAmt.Text = Convert.ToString(dr2["Amount"]).Trim();
                if (lblUttkCumAmt.Text.Length < 1)
                    lblUttkCumAmt.Text = "0.00";
                lblUttkCumNo.Text = Convert.ToString(dr2["No"]).Trim();
                if (lblUttkCumNo.Text.Length < 1)
                    lblUttkCumNo.Text = "0";
            }



            DataRow[] Maduaridr1 = dt.Select("ZONES='Madurai Zone1'");
            foreach (DataRow dr3 in Maduaridr1)
            {
                lblUMd24Amt.Text = Convert.ToString(dr3["Amount"]).Trim();
                if (lblUMd24Amt.Text.Length < 1)
                    lblUMd24Amt.Text = "0.00";
                lblUMd24No.Text = Convert.ToString(dr3["No"]).Trim();
            }

            DataRow[] Maduaridr2 = dt.Select("ZONES='Madurai Zone2'");
            foreach (DataRow dr4 in Maduaridr2)
            {
                lblUMdCumAmt.Text = Convert.ToString(dr4["Amount"]).Trim();
                if (lblUMdCumAmt.Text.Length < 1)
                    lblUMdCumAmt.Text = "0.00";
                lblUMdCumNo.Text = Convert.ToString(dr4["No"]).Trim();
            }


            DataRow[] Coimtoredr1 = dt.Select("ZONES='Coimbatore Zone1'");
            foreach (DataRow dr5 in Coimtoredr1)
            {
                lblUMedi24Amt.Text = Convert.ToString(dr5["Amount"]).Trim();
                if (lblUMedi24Amt.Text.Length < 1)
                    lblUMedi24Amt.Text = "0.00";
                lblUMedi24No.Text = Convert.ToString(dr5["No"]).Trim();
            }
            DataRow[] Coimtoredr2 = dt.Select("ZONES='Coimbatore Zone2'");
            foreach (DataRow dr6 in Coimtoredr2)
            {
                lblUMediCumAmt.Text = Convert.ToString(dr6["Amount"]).Trim();
                if (lblUMediCumAmt.Text.Length < 1)
                    lblUMediCumAmt.Text = "0.00";
                lblUMediCumNo.Text = Convert.ToString(dr6["No"]).Trim();
            }



            //if (dt.Rows.Count > 0)
            //{
            //    lblUttk24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
            //    if (lblUttk24Amt.Text.Length < 1)
            //        lblUttk24Amt.Text = "0.00";
            //    lblUttkCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
            //    if (lblUttkCumAmt.Text.Length < 1)
            //        lblUttkCumAmt.Text = "0.00";
            //    lblUttk24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
            //    lblUttkCumNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();

            //    lblUMedi24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
            //    if (lblUMedi24Amt.Text.Length < 1)
            //        lblUMedi24Amt.Text = "0.00";
            //    lblUMediCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
            //    if (lblUMediCumAmt.Text.Length < 1)
            //        lblUMediCumAmt.Text = "0.00";
            //    lblUMedi24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
            //    lblUMediCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();

            //    lblUMd24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
            //    if (lblUMd24Amt.Text.Length < 1)
            //        lblUMd24Amt.Text = "0.00";
            //    lblUMdCumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
            //    if (lblUMdCumAmt.Text.Length < 1)
            //        lblUMdCumAmt.Text = "0.00";
            //    lblUMd24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
            //    lblUMdCumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();
        }

    }

    private void FillCancelled()
    {
        objDashboardBAL = new DashboardBAL();
        DataTable dt = new DataTable();
        dt = objDashboardBAL.getCancelled();
        if (dt.Rows.Count > 0)
        {
            DataRow[] Chennaidr1 = dt.Select("ZONES='Chennai Zone1'");
            foreach (DataRow dr1 in Chennaidr1)
            {
                lblCttkC24Amt.Text = Convert.ToString(dr1["Amount"]).Trim();
                if (lblCttkC24Amt.Text.Length < 1)
                    lblCttkC24Amt.Text = "0.00";
                lblCttkC24No.Text = Convert.ToString(dr1["No"]).Trim();
                if (lblCttkC24No.Text.Length < 1)
                    lblCttkC24No.Text = "0";
            }

            DataRow[] Chennaidr2 = dt.Select("ZONES='Chennai Zone2'");
            foreach (DataRow dr2 in Chennaidr2)
            {
                lblCttkCumAmt.Text = Convert.ToString(dr2["Amount"]).Trim();
                if (lblCttkCumAmt.Text.Length < 1)
                    lblCttkCumAmt.Text = "0.00";
                lblCttkCunNo.Text = Convert.ToString(dr2["No"]).Trim();
                if (lblCttkCunNo.Text.Length < 1)
                    lblCttkCunNo.Text = "0";
            }

            //lblCttkC24Amt.Text = Convert.ToString(dt.Rows[4]["Amount"]).Trim();
            //if (lblCttkC24Amt.Text.Length < 1)
            //    lblCttkC24Amt.Text = "0.00";
            //lblCttkCumAmt.Text = Convert.ToString(dt.Rows[5]["Amount"]).Trim();
            //if (lblCttkCumAmt.Text.Length < 1)
            //    lblCttkCumAmt.Text = "0.00";
            //lblCttkC24No.Text = Convert.ToString(dt.Rows[4]["No"]).Trim();
            //lblCttkCunNo.Text = Convert.ToString(dt.Rows[5]["No"]).Trim();


            DataRow[] Maduaridr1 = dt.Select("ZONES='Madurai Zone1'");
            foreach (DataRow dr3 in Maduaridr1)
            {
                lblCMd24Amt.Text = Convert.ToString(dr3["Amount"]).Trim();
                if (lblCMd24Amt.Text.Length < 1)
                    lblCMd24Amt.Text = "0.00";
                lblCMd24No.Text = Convert.ToString(dr3["No"]).Trim();
            }

            DataRow[] Maduaridr2 = dt.Select("ZONES='Madurai Zone2'");
            foreach (DataRow dr4 in Maduaridr2)
            {
                lblCMdCumAmt.Text = Convert.ToString(dr4["Amount"]).Trim();
                if (lblCMdCumAmt.Text.Length < 1)
                    lblCMdCumAmt.Text = "0.00";
                lblCMdCumNo.Text = Convert.ToString(dr4["No"]).Trim();
            }

            //lblCMd24Amt.Text = Convert.ToString(dt.Rows[0]["Amount"]).Trim();
            //if (lblCMd24Amt.Text.Length < 1)
            //    lblCMd24Amt.Text = "0.00";
            //lblCMdCumAmt.Text = Convert.ToString(dt.Rows[1]["Amount"]).Trim();
            //if (lblCMdCumAmt.Text.Length < 1)
            //    lblCMdCumAmt.Text = "0.00";
            //lblCMd24No.Text = Convert.ToString(dt.Rows[0]["No"]).Trim();
            //lblCMdCumNo.Text = Convert.ToString(dt.Rows[1]["No"]).Trim();

            DataRow[] Coimtoredr1 = dt.Select("ZONES='Coimbatore Zone1'");
            foreach (DataRow dr5 in Coimtoredr1)
            {
                lblCMedi24Amt.Text = Convert.ToString(dr5["Amount"]).Trim();
                if (lblCMedi24Amt.Text.Length < 1)
                    lblCMedi24Amt.Text = "0.00";
                lblCMedi24No.Text = Convert.ToString(dr5["No"]).Trim();
            }
            DataRow[] Coimtoredr2 = dt.Select("ZONES='Coimbatore Zone2'");
            foreach (DataRow dr6 in Coimtoredr2)
            {
                lblCMediCumAmt.Text = Convert.ToString(dr6["Amount"]).Trim();
                if (lblCMediCumAmt.Text.Length < 1)
                    lblCMediCumAmt.Text = "0.00";
                lblCMediCumNo.Text = Convert.ToString(dr6["No"]).Trim();
            }

            //lblCMedi24Amt.Text = Convert.ToString(dt.Rows[2]["Amount"]).Trim();
            //if (lblCMedi24Amt.Text.Length < 1)
            //    lblCMedi24Amt.Text = "0.00";
            //lblCMediCumAmt.Text = Convert.ToString(dt.Rows[3]["Amount"]).Trim();
            //if (lblCMediCumAmt.Text.Length < 1)
            //    lblCMediCumAmt.Text = "0.00";
            //lblCMedi24No.Text = Convert.ToString(dt.Rows[2]["No"]).Trim();
            //lblCMediCumNo.Text = Convert.ToString(dt.Rows[3]["No"]).Trim();

        }

    }
    /**********End*************/

    #endregion
}
