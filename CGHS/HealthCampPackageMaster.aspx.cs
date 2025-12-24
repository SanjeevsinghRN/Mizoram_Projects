using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampPackageMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double CacheExp = 5;
    HealthCampPackageMasterBAL objHealthCampPackageMasterBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                LblMessage.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HealthCampPackageMasterData";
                GVBillPackage.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        if (Session["msg"] != null)
                        {
                            if (Convert.ToString(Session["msg"]).Length > 3)
                            {
                                LblMessage.Text = Convert.ToString(Session["msg"]);
                                Session["msg"] = "";
                                string cachekey1 = "HealthCampPackageMaster_" + Session.SessionID;
                                if (Cache[cachekey1] != null)
                                {
                                    Cache.Remove(cachekey1);
                                }
                            }
                        }
                        FillPackageDetails();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void BtnSearch_OnClick(object sender, EventArgs e)
    {
        try
        {
            string searchstr = Textsearch.Text.Trim();            
            if (searchstr.Length > 2)
            {
                FillPackageDetails();
            }
            else
            {
                LblMessage.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to a Network problem !!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
    }

    protected void GVBillPackage_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "PackageMaster_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FillPackageDetails();
            }
            GVBillPackage.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be a Network problem";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHOD
    private void FillPackageDetails()
    {
        objHealthCampPackageMasterBAL = new HealthCampPackageMasterBAL();
        DataTable dt = null;
        DataTable specialitydt = null;
        try
        {
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            specialitydt = new DataTable();
            specialitydt = objHealthCampPackageMasterBAL.getSpecialities();
            dt = objHealthCampPackageMasterBAL.SearchDetails(entitycode, searchstr);
            DataTable NewData = new DataTable();
            NewData = dt.Clone();
            foreach (DataRow DR in dt.Rows)
            {
                string spcID = "";
                string[] spcIDs = Convert.ToString(DR["SPECIALITY"]).Split(',');
                foreach(string id in spcIDs)
                {
                    DataRow[] sDR = specialitydt.Select("SPECIALITYID =" + id);
                    foreach (DataRow row in sDR)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(row["SPECIALITYNAME"])))
                        {
                            spcID += Convert.ToString(row["SPECIALITYNAME"]) + "|";
                        }
                    }
                    
                }
                DR["SPECIALITY"] = spcID.Trim('|');
            }

            string cachekey = "HealthCampPackageMaster_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                LblMessage.Text = "There is no Item to Show !!!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objHealthCampPackageMasterBAL = null;
        }
    }
    #endregion
}
