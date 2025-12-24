using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_ICDCodesPCSAff : System.Web.UI.Page
{
    #region private fields
    int cachexp = 100;
    ICDCodesPCSAffBAL ICDBAL = null;
    HelperBAL HelpBAL = null;
    AsscociatedSpecialityBAL AssocSpclBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                Lblmsg.Text = "";
                TxtICD1.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                TxtICD1.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                TxtCPT1.Attributes.Add("onkeyup", "javascript:ValidatePackageAval1();");
                TxtCPT1.Attributes.Add("onBlur", "javascript:ValidatePackagename1();");
                TxtICD1.Attributes.Add("onpaste", "javascript:return false;");
                TxtCPT1.Attributes.Add("onpaste", "javascript:return false;");
             

                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super") || userRole.Contains("Admin"))
                    {
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    
    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            ICDBAL = new ICDCodesPCSAffBAL();
            string icdcode = TxtHidRebind.Value.Trim();
            string icddesc = TxtICD1.Text.Trim();
            string pcscode = CPTHidden.Value.Trim();
            string pcsdesc = TxtCPT1.Text.Trim();
            int sindex = pcscode.Length + 1;
            string desc = pcsdesc.Substring(sindex, pcsdesc.Length - sindex);
            string speciality = "";
           try
            {
                ICDBAL.GetIcdpcsaffiliation(icdcode, icddesc, pcscode, desc, speciality);
                Lblmsg.Text = "ICD 10 Codes and PCS Affiliation  has been Created.";             
                FillIC10PCS();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be a Network Problem." + ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {               
                ICDBAL = null;
            }           
          
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearTxtFields();", true);
        }
    }
  
    protected void GridAff_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string icdcode =Convert.ToString(GridAff.DataKeys[e.RowIndex].Values[0]);
        string cptcode = Convert.ToString(GridAff.DataKeys[e.RowIndex].Values[1]);
        ICDBAL=new ICDCodesPCSAffBAL();
        try
        {
            ICDBAL.DeleteIcdpcsaffiliation(icdcode, cptcode);
            Lblmsg.Text = "ICD 10 Codes and PCS Affiliation has been deleted.";
            FillIC10PCS();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            ICDBAL = null;
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[0];
            string filename = e.Row.Cells[0].Text.Trim();
            btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the ICD PCS Code " + filename + " ?');");
        }
    }

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {    
        DataTable dt = null;
        string icdcode = TxtHidRebind.Value.Trim();
        try
        {
            string cachkey = icdcode + "_ICD10PCSCode_Aff";
            if (Cache[cachkey] == null)
            {
                FillIC10PCS();
            }

            dt = (DataTable)Cache[cachkey];
            GridAff.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            dt.Dispose();
        }
    }

    protected void TxtICD1_TextChanged(object sender, EventArgs e)
    {
        FillIC10PCS();
    }
    #endregion

    #region Private Methods
    private bool FinalValidation()
    {
        string pcscode = CPTHidden.Value.Trim();
        string icdcode = TxtHidRebind.Value.Trim();
        string cachkey = icdcode + "_ICD10PCSCode_Aff";
        if (Cache[cachkey] == null)
        {
            FillIC10PCS();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];        

        if (icdcode.Length < 3)
        {
            Lblmsg.Text = "Please Enter ICD 10 Diagnosis Code.";
            return false;
        }
        else if (pcscode.Length < 3)
        {
            Lblmsg.Text = "Please Enter ICD 10 PCS Code.";
            return false;
        }
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if ((Convert.ToString(dr["ICDCODE"]) == icdcode) && (Convert.ToString(dr["PCSCODE"]) == pcscode))
                {
                    Lblmsg.Text = "ICD 10 Codes and PCS Affiliation already Added.";
                    return false;
                }
            }
        }
        return true;
    }

    private void FillIC10PCS()
    {
        string icdcode = TxtHidRebind.Value.Trim();
        ICDBAL = new ICDCodesPCSAffBAL();
        DataTable columnDt = null;
        try
        {
            columnDt = new DataTable();
            columnDt = ICDBAL.GetFillic10pcs(icdcode);
            string cachkey = icdcode + "_ICD10PCSCode_Aff";
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            GridAff.DataSource = columnDt;
            GridAff.DataBind();
            if (columnDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is No Item to Show.";
            }
        }

        finally
        {
            columnDt.Dispose();
            ICDBAL = null;
        }

    }

    private void GetSpeciality()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        AssocSpclBAL = new AsscociatedSpecialityBAL();
        HelpBAL = new HelperBAL();
        try
        {
            string cachekey = entitycode + "_AffDept";
            if (Cache[cachekey] == null)
            {
                string cachekey1 = "AllAffSpeciality";
                if (Cache[cachekey1] == null)
                {
                    AssocSpclBAL.GetAllAffSpeciality();
                }
                DataTable dt = (DataTable)Cache[cachekey1];
                string specialities = "";
                foreach (DataRow drow in dt.Rows)
                {
                    if (drow["entitycode"].ToString().Equals(entitycode))
                    {
                        specialities = drow["speciality"].ToString().Trim();
                        break;
                    }
                }
                AssocSpclBAL.GetAssocSpeciality(entitycode, specialities);
            }
            DataTable Spdt = (DataTable)Cache[cachekey];
            if (Spdt != null)
            {
                if (Spdt.Rows.Count > 0)
                {
                    DDLSpeciality.DataSource = Spdt;
                    DDLSpeciality.DataValueField = Spdt.Columns["SPECIALITYID"].ToString();
                    DDLSpeciality.DataTextField = Spdt.Columns["SPECIALITYNAME"].ToString();
                    DDLSpeciality.DataBind();
                }
                else
                {
                    DDLSpeciality.Items.AddRange(HelpBAL.GetMedicalSpeciality1());
                    DDLSpeciality.Items.RemoveAt(0);
                }
            }
            else
            {
                DDLSpeciality.Items.AddRange(HelpBAL.GetMedicalSpeciality1());
                DDLSpeciality.Items.RemoveAt(0);
            }

            DDLSpeciality.Items.Insert(0, "Select Speciality");
            DDLSpeciality.Items[0].Value = "0";
        }
        finally
        {
            HelpBAL = null;
            AssocSpclBAL = null;
        }
    }
   #endregion
}
