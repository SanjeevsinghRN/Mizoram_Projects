using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FieldDoctorAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    CampDoctorBAL objCampDoctorBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            if (!IsPostBack)
            {
                if (Request.QueryString["Doctype"] != null)
                {
                    string doctype = Convert.ToString(Request.QueryString["Doctype"]);
                    if (doctype.Length > 2)
                    {
                        lblHead.Text = "Affiliate Providers to a " + doctype  + " Doctor"; 
                    }
                }
                GetFieldDoctors();
                string userrole = Convert.ToString(Session["userrole"]);
                if (userrole.Contains("CampViewer"))
                {
                    BtnUpdate.Visible = false;
                }
            }
        }
    }
   
    protected void DdlGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlGroup.SelectedIndex > 0)
            {
                BtnUpdate.Visible = true;
                FillAffiliationGrid();
            }
            else
            {
                Affiliation.DataSource = null;
                Affiliation.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string status = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        objCampDoctorBAL = new CampDoctorBAL();
        DataTable Dt = null;
        DataTable tbl = null;
        try
        {
            string docname = DdlGroup.SelectedValue.Trim();
            
            tbl = new DataTable("temp");
            DataColumn EFT = new DataColumn("EFTFILEID", System.Type.GetType("System.String"));
            tbl.Columns.Add(EFT);
            if (Affiliation.Rows.Count > 0)
            {

                string[] prev_aff = new string[5000];
                string[] new_aff = new string[5000];
                string[] del_aff = new string[5000];
                string[] update_aff = new string[5000];
                int prev_aff_count = 0;
                Dt = new DataTable();
                Dt = objCampDoctorBAL.UpdateAffiliationGrid(docname);
                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    prev_aff[i] = Convert.ToString(Dt.Rows[i].ItemArray.GetValue(0));
                    prev_aff_count++;
                }
                int new_aff_count = 0;
                for (int i = 0; i < Affiliation.Rows.Count; i++)
                {
                    GridViewRow row = Affiliation.Rows[i];
                    bool isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;

                    if (isChecked)
                    {
                        new_aff[new_aff_count] = Affiliation.DataKeys[i].Value.ToString();
                        new_aff_count++;
                    }
                }

                bool flag = false;
                int del_aff_count = 0;
                int update_aff_count = 0;
                if (prev_aff_count > 0)
                {
                    for (int i = 0; i < prev_aff_count; i++)
                    {
                        flag = false;
                        int j;
                        for (j = 0; j < new_aff_count; j++)
                        {
                            if (prev_aff[i].Equals(new_aff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {

                            del_aff[del_aff_count] = prev_aff[i];
                            DataRow drow = tbl.NewRow();
                            drow[0] = prev_aff[i].ToString();
                            tbl.Rows.Add(drow);
                            del_aff_count++;
                        }
                    }
                    if (del_aff[0] != null)
                    {
                        status = "Del";
                        objCampDoctorBAL.UpdateDoctorAff(docname, tbl, status);
                    }
                    tbl.Clear();

                }

                if (new_aff_count > 0)
                {
                    for (int i = 0; i < new_aff_count; i++)
                    {
                        flag = false;
                        for (int j = 0; j < prev_aff_count; j++)
                        {
                            if (new_aff[i].Equals(prev_aff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }

                        if (!flag)
                        {
                            update_aff[update_aff_count] = new_aff[i];
                            DataRow drow = tbl.NewRow();
                            drow[0] = new_aff[i].ToString();
                            tbl.Rows.Add(drow);
                            update_aff_count++;
                        }
                    }

                    if (update_aff[0] != null)
                    {
                        status = "Update";
                        objCampDoctorBAL.UpdateDoctorAff(docname, tbl, status);
                    }
                }
                    Lblmsg.Text = "Affiliation for Camp Doctor " + DdlGroup.SelectedItem.Text + " has been Updated.";
                    for (int i = 0; i < update_aff.Length; i++)
                    {
                        if (update_aff[i] != null)
                        {
                            if (update_aff[i].Length > 2)
                            {
                                objCampDoctorBAL.CreateFieldDoctor(entitycode, update_aff[i]);
                            }
                        }
                    }

                    for (int i = 0; i < del_aff.Length; i++)
                    {
                        if (del_aff[i] != null)
                        {
                            if (del_aff[i].Length > 2)
                            {
                                objCampDoctorBAL.CreateFieldDoctor(entitycode, del_aff[i]);
                            }
                        }
                    }
            
            }
            else
            {
                Lblmsg.Text = "Please Select Camp Doctor.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {   
            string cachkey = "HCCampDoc_" + entitycode;
            if (Cache[cachkey] != null)
            {
                Cache.Remove(cachkey);
            }
         
            objCampDoctorBAL = null;
            if (Dt != null) { Dt.Dispose(); }
            if (tbl != null) { tbl.Dispose(); }
        }
    }
    #endregion
   
    #region PRIVATE METHODS
    public void GetFieldDoctors()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        DataTable getAffdoctDT = null;
        string entitycode =Convert.ToString(Session["entitycode"]);
        try
        {
            getAffdoctDT = new DataTable();
            getAffdoctDT = objCampDoctorBAL.GetFieldDoctors(entitycode);
            DdlGroup.DataSource = getAffdoctDT;
            DdlGroup.DataTextField = Convert.ToString(getAffdoctDT.Columns[1]);
            DdlGroup.DataValueField = Convert.ToString(getAffdoctDT.Columns[0]);
            DdlGroup.DataBind();
            DdlGroup.Items.Insert(0, " Select Camp Doctor");
        }
        finally
        {
            objCampDoctorBAL = null;
            if (getAffdoctDT != null)
            {
                getAffdoctDT.Dispose();
            }
        }
    }

    public void FillAffiliationGrid()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        int count = 0;
        DataTable dt = null;
        DataTable dt1 = null;
       
        try
        {
            dt = new DataTable();
            dt1 = new DataTable();

            string entitycode = Convert.ToString(Session["entitycode"]);
            string FieldDoc = DdlGroup.SelectedValue.Trim();

            dt = objCampDoctorBAL.FillAffiliationGrid(FieldDoc);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                count++;
            }
            dt1 = objCampDoctorBAL.FillAffiliationGrid1(entitycode, FieldDoc);
            dt.Merge(dt1);
            string cachekey = "PayerFieldDoctorAff_" + entitycode;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            Affiliation.DataSource = dt;
            Affiliation.DataBind();
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    GridViewRow row = Affiliation.Rows[i];
                    ((CheckBox)row.FindControl("chkSelect")).Checked = true;
                }
            }
        }
        finally
        {
            objCampDoctorBAL = null;
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
        }
    }
    #endregion
}