using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class CGHS_PEDStatMISZoomIn : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string diseasetype = ""; string fromdate = ""; string todate = ""; string age1 = "";
    int totalsize = 30; string age2 = ""; string btntype = ""; string pedname = ""; string gender = "";
    MemberBAL objMemberBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    if (validate())
                    {
                        PEDStatMISZoom();
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid data";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PUBLIC METHODS
    protected void PEDStatMISZoom()
    {
        objMemberBAL = new MemberBAL();
       string condition1 = "";
        string condition = "";
        string dateQuery = ValidateDates();
        string entitytype = Convert.ToString(Session["entitytype"]).Trim();
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        diseasetype = Convert.ToString(Request.QueryString["diseasetype"]).Trim();
        age1 = Convert.ToString(Request.QueryString["age1"]).Trim();
        age2 = Convert.ToString(Request.QueryString["age2"]).Trim();
        btntype = Convert.ToString(Request.QueryString["btntype"]).Trim();
        fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
        todate = Convert.ToString(Request.QueryString["todate"]).Trim();
        pedname = Convert.ToString(Request.QueryString["pedname"]).Trim();
        gender = Convert.ToString(Request.QueryString["gender"]).Trim();
        string msg = "";
        DataTable dt = null;
        try
        {
            LblZoomIn.Text = diseasetype;

            if (gender != "Select Gender")
            {
                if (gender.Equals("Male"))
                {
                    if (btntype.Equals("P"))
                    {
                        switch (entitytype)
                        {
                            case "H":
                                GVStatPayer.Columns[3].Visible = true;
                                GVStatPayer.Columns[4].Visible = false;
                                break;
                            case "T":
                                GVPEDStatMISZoomIn.Columns[2].Visible = true;
                                GVPEDStatMISZoomIn.Columns[3].Visible = false;
                                break;
                            case "HS":
                                GVStatPayer.Columns[3].Visible = true;
                                GVStatPayer.Columns[4].Visible = false;
                                GVPEDStatMISZoomIn.Columns[2].Visible = true;
                                GVPEDStatMISZoomIn.Columns[3].Visible = false;
                                break;
                        }
                    }
                    else if (btntype.Equals("M"))
                    {
                        GVStatPayer.Columns[3].Visible = true;
                        GVStatPayer.Columns[4].Visible = false;
                    }
                }
                else if (gender.Equals("Female"))
                {
                    if (btntype.Equals("P"))
                    {
                        switch (entitytype)
                        {
                            case "H":
                                GVStatPayer.Columns[3].Visible = false;
                                GVStatPayer.Columns[4].Visible = true;
                                break;
                            case "T":
                                GVPEDStatMISZoomIn.Columns[2].Visible = false;
                                GVPEDStatMISZoomIn.Columns[3].Visible = true;
                                break;
                            case "HS":
                                GVStatPayer.Columns[3].Visible = false;
                                GVStatPayer.Columns[4].Visible = true;
                                GVPEDStatMISZoomIn.Columns[2].Visible = false;
                                GVPEDStatMISZoomIn.Columns[3].Visible = true;
                                break;
                        }
                    }
                    else if (btntype.Equals("M"))
                    {
                        GVStatPayer.Columns[3].Visible = false;
                        GVStatPayer.Columns[4].Visible = true;
                    }
                }
            }
            else
            {
                if (btntype.Equals("P"))
                {
                    switch (entitytype)
                    {
                        case "H":
                            GVStatPayer.Columns[3].Visible = true;
                            GVStatPayer.Columns[4].Visible = true;
                            break;
                        case "T":
                            GVPEDStatMISZoomIn.Columns[2].Visible = true;
                            GVPEDStatMISZoomIn.Columns[3].Visible = true;
                            break;
                        case "HS":
                            GVStatPayer.Columns[3].Visible = true;
                            GVStatPayer.Columns[4].Visible = true;
                            GVPEDStatMISZoomIn.Columns[2].Visible = true;
                            GVPEDStatMISZoomIn.Columns[3].Visible = true;
                            break;
                    }
                }
                else if (btntype.Equals("M"))
                {
                    GVStatPayer.Columns[3].Visible = true;
                    GVStatPayer.Columns[4].Visible = true;
                }

            }
            if (pedname.Length > 1)
            {
                condition += " AND " + pedname + " IS NOT NULL AND SUBSTRING(" + pedname + ",1,3) IN ('yes','Yes') ";
            }
            if (gender != "Select Gender")
            {
                if (btntype.Equals("P"))
                {
                    condition += " AND pr_sex= ? ";
                }
                else if (btntype.Equals("M"))
                {
                    condition1 += " AND gender = ? ";
                }
            }
            if (age1.Length > 0 && age2.Length > 0)
            {
                condition1 += " AND agegroup between ''+?+'' and ''+?+'' ";
            }


            if (btntype.Equals("P"))
            {
                switch (entitytype)
                {
                    case "H":
                        GVStatPayer.Visible = true;
                        GVPEDStatMISZoomIn.Visible = false;
                        GVStatPayer.Columns[1].Visible = false;
                        GVStatPayer.Columns[0].Visible = true;
                        GVStatPayer.Columns[5].HeaderText = "Bill Amt.";
                        GVStatPayer.Columns[6].HeaderText = "App. Amt.";
                        dt = new DataTable();                        
                        dt = objMemberBAL.GeneratePEDPatientMIS1(condition, condition1, dateQuery, entitycode, gender, fromdate, todate, age1, age2);
                        GVStatPayer.DataSource = dt;
                        GVStatPayer.DataBind();
                        break;
                    case "T":
                        GVPEDStatMISZoomIn.Visible = true;
                        GVStatPayer.Visible = false;
                        GVPEDStatMISZoomIn.Columns[4].HeaderText = "Bill Amt.";
                        GVPEDStatMISZoomIn.Columns[5].HeaderText = "App. Amt.";                        
                        dt = new DataTable();
                        dt = objMemberBAL.GeneratePEDPatientMIS2(condition, condition1, dateQuery, entitycode, gender, fromdate, todate, age1, age2);
                        GVPEDStatMISZoomIn.DataSource = dt;
                        GVPEDStatMISZoomIn.DataBind();
                        break;
                    case "HS":
                        GVPEDStatMISZoomIn.Visible = true;
                        GVStatPayer.Visible = true;
                        GVStatPayer.Columns[1].Visible = false;
                        GVStatPayer.Columns[0].Visible = true;
                        GVPEDStatMISZoomIn.Columns[4].HeaderText = "Bill Amt.";
                        GVPEDStatMISZoomIn.Columns[5].HeaderText = "App. Amt.";
                        GVStatPayer.Columns[5].HeaderText = "Bill Amt.";
                        GVStatPayer.Columns[6].HeaderText = "App. Amt.";                     
                        dt = new DataTable();
                        dt = objMemberBAL.GeneratePEDPatientMIS2(condition, condition1, dateQuery, entitycode, gender, fromdate, todate, age1, age2);
                        GVPEDStatMISZoomIn.DataSource = dt;
                        GVPEDStatMISZoomIn.DataBind();
                                               
                        DataTable dt1 = new DataTable();
                        dt1 = objMemberBAL.GeneratePEDPatientMIS1(condition, condition1, dateQuery, entitycode, gender, fromdate, todate, age1, age2);
                        GVStatPayer.DataSource = dt1;
                        GVStatPayer.DataBind();
                        break;
                        break;
                }
            }
            else if (btntype.Equals("M"))
            {
                GVStatPayer.Visible = true;
                GVPEDStatMISZoomIn.Visible = false;
                GVStatPayer.Columns[0].Visible = false;
                GVStatPayer.Columns[1].Visible = true;
                GVStatPayer.Columns[5].HeaderText = "Premium Amt.";
                GVStatPayer.Columns[6].HeaderText = "Claim Amt.";              
                dt = new DataTable();
                dt = objMemberBAL.GeneratePEDPatientMIS3(condition, condition1, dateQuery, entitycode, gender, fromdate, todate, age1, age2);
                GVStatPayer.DataSource = dt;
                GVStatPayer.DataBind();
            }
            else
            {
                Lblmsg.Text = "There is no Data to Show !!";
            }
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show !!";
            }
        }
        finally
        { 
          if(dt!=null){dt.Dispose();}         
          objMemberBAL = null;
        }
    }

    private string ValidateDates()
    {
        string dateQuery = "";
        fromdate = Convert.ToString(Request.QueryString["fromdate"]).Trim();
        todate = Convert.ToString(Request.QueryString["todate"]).Trim();
        string entitytype = Session["entitytype"].ToString().Trim();
        btntype = Convert.ToString(Request.QueryString["btntype"]).Trim();

        if (IsDate(fromdate, todate))
        {
            if (btntype.Equals("P"))
            {
                dateQuery = @" and CONVERT(varchar,datetime1,103) between CONVERT(datetime,?,103) and CONVERT(datetime,?,103)+1 ";
                switch (entitytype)
                {
                    case "H":
                        Lblmsg.Text = "Payer wise number of cases between " + fromdate + " and " + todate;
                        break;
                    case "T":
                        Lblmsg.Text = "Hospital wise number of cases between " + fromdate + " and " + todate;
                        break;
                    case "HS":
                        Lblmsg.Text = "Payer/Hospital wise number of cases between " + fromdate + " and " + todate;
                        break;
                }   
            }
            else
            {
                dateQuery = @" and b.POLICY_SDATE between CONVERT(datetime,? ,103) and CONVERT(datetime,?,103)+ 1  ";
                Lblmsg.Text = "Date wise number of cases between " + fromdate + " and " + todate;
            }
            return dateQuery;
        }
        else
        {
            if (btntype.Equals("P"))
            {
                dateQuery = @"  and CONVERT(varchar,datetime1,103) >GETDATE()- " + totalsize + " ";
                switch (entitytype)
                {
                    case "H":
                        Lblmsg.Text = "Payer wise number of cases for last " + totalsize + " days !!!";
                        break;
                    case "T":
                        Lblmsg.Text = "Hospital wise number of cases for last " + totalsize + " days !!!";
                        break;
                    case "HS":
                        Lblmsg.Text = "Payer/Hospital wise number of cases for last " + totalsize + " days !!!";
                        break;
                }
            }
            else
            {
                dateQuery = @" and b.POLICY_SDATE >=GETDATE()-" + totalsize + "";
                Lblmsg.Text = "Date wise number of cases for last " + totalsize + " days !!!";
            }
            return dateQuery;
        }
    }

    private bool validate()
    {
        objMemberBAL = new MemberBAL();
        HelperBAL objHelperBAL = new HelperBAL();
        DataTable dt = new DataTable();
        bool retval = true;
        btntype = Convert.ToString(Request.QueryString["btntype"]).Trim();
        try
        {
            if ((Request.QueryString["diseasetype"]) != null)
            {
                diseasetype = Convert.ToString(Request.QueryString["diseasetype"]).ToString().Trim();
                if ((diseasetype.Length > 1) && (diseasetype.Length <= 100))
                {
                    if (objHelperBAL.CheckBlackList(diseasetype))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
            if ((Request.QueryString["btntype"]) != null)
            {
                btntype = Convert.ToString(Request.QueryString["btntype"]).ToString().Trim();
                if (btntype.Equals("P") || btntype.Equals("M"))
                {
                    if (objHelperBAL.CheckBlackList(btntype))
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
                        if (objHelperBAL.CheckBlackList(todate))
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
                        if (objHelperBAL.CheckBlackList(fromdate))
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

            if ((Request.QueryString["gender"]) != "Select Gender")
            {
                gender = Convert.ToString(Request.QueryString["gender"]).ToString().Trim();
                if ((gender != "Male") || (gender != "Female"))
                {
                    if (objHelperBAL.CheckBlackList(gender))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
            if ((Request.QueryString["age1"]) != null)
            {
                age1 = Convert.ToString(Request.QueryString["age1"]).ToString().Trim();
                if ((age1.Length == 1) || (age1.Length == 2))
                {
                    if (objHelperBAL.CheckBlackList(age1))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
            if ((Request.QueryString["age2"]) != null)
            {
                age2 = Convert.ToString(Request.QueryString["age2"]).ToString().Trim();
                if ((age2.Length == 2))
                {
                    if (objHelperBAL.CheckBlackList(age2))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
            if ((Request.QueryString["pedname"]) != null)
            {
                pedname = Convert.ToString(Request.QueryString["pedname"]).ToString().Trim();
                if ((pedname.Length > 1) && (pedname.Length <= 100))
                {
                    if (objHelperBAL.CheckBlackList(pedname))
                    {
                        retval = false;
                    }
                }
            }
            else
            {
                retval = false;
            }
            if (btntype.Equals("P"))
            {             
                dt = objMemberBAL.GeneratePEDPatient(pedname);
            }
            else if (btntype.Equals("M"))
            {            
                dt = objMemberBAL.GeneratePEDMember(pedname);
            }
            else
            {
                retval = false;
            }

            if (dt.Rows.Count > 0)
            {
                retval = true;
            }
            else
            {
                retval = false;
            }
        }
        finally
        {
            objHelperBAL = null;
            objMemberBAL = null;
            if(dt!=null){dt.Dispose();}
        }
        return retval;
    }

    public static bool IsDate(string calender1, string calender2)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime dt;
        if ((DateTime.TryParse(calender1, culture, DateTimeStyles.None, out dt)) && (DateTime.TryParse(calender2, culture, DateTimeStyles.None, out dt)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion
}
