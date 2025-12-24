using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class hConnect_AsscociatedDiagnostics : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    NewEntityBAL EntityBAL = new NewEntityBAL();
    AsscociatedSpecialityBAL ObjSplBAL = new AsscociatedSpecialityBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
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

                if (!IsPostBack)
                {
                    BTNUpdate.Attributes.Add("OnClick", "javascript:return ValidateDDlSpeciality();");

                    if (Application["AllHospitals"] == null)
                    {
                        Application["AllHospitals"] = EntityBAL.GetALLHospitals();
                    }
                    DataTable dt = ((DataTable)Application["AllHospitals"]);
                    int i = 0;
                    DdlProvider.Items.Insert(i, "Select Hospital/Diagnostic Centre");
                    DdlProvider.Items[i].Value = "0";
                    string value = "";
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        DdlProvider.Items.Insert(i, dr[1].ToString());
                        value = "H_" + dr[0].ToString();
                        DdlProvider.Items[i].Value = value;
                    }
                    if (Application["AllDCLabs"] == null)
                    {
                        Application["AllDCLabs"] = EntityBAL.GetALLDCLabs();
                    }
                    dt = (DataTable)Application["AllDCLabs"];
                    foreach (DataRow dr in dt.Rows)
                    {
                        i++;
                        DdlProvider.Items.Insert(i, dr[1].ToString());
                        value = "D_" + dr[0].ToString();
                        DdlProvider.Items[i].Value = value;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlProvider.SelectedIndex > 0)
            {
                FillSpeciality();
            }
            else
            {
                AffSpeciality.DataSource = "";
                AffSpeciality.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string NewAff = "";
        string provider = "";
        bool isChecked = false;
        char[] ch = new char[] { '|' };
        //string query = "";
        string state = "";
        try
        {
            provider = DdlProvider.SelectedValue;
            string[] EntityCode = provider.Split('_');

            GridViewRow row = null;
            for (int i = 0; i < AffSpeciality.Rows.Count; i++)
            {
                row = AffSpeciality.Rows[i];
                isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                if (isChecked)
                {
                    NewAff = NewAff + "|" + ((Label)row.Cells[1].FindControl("Lblspecility")).Text.Trim();
                }
            }
            NewAff = NewAff.Trim(ch);
            string IsData = Convert.ToString(ViewState["isdata"]);
            state = ObjSplBAL.UpdateSpeciality(NewAff, IsData, EntityCode);
            ViewState["isdata"] = state;
            Lblmsg.Text = "Associated Specialities have been Updated !!";
            ObjSplBAL.GetAllAffSpeciality();
            ObjSplBAL.GetAssocSpeciality(EntityCode[1].Trim(), NewAff.Trim());
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }


    }
    #endregion

    #region PRIVATE METHODS
    public void FillSpeciality()
    {
        int count = 0;
        DataTable globalDataTable = null;
        DataTable dt = null;
        string speciality = "";

        try
        {
            string provider = DdlProvider.SelectedValue;
            string[] entitycode = provider.Split('_');
            globalDataTable = new DataTable();
            dt = new DataTable();
            speciality = ObjSplBAL.GetSpeciality(entitycode);

            globalDataTable = ObjSplBAL.FillProvSpeciality(speciality);
            dt = ObjSplBAL.FIllRemSpeciality(speciality);
            //AffSpeciality.DataSource = globalDataTable;
            //AffSpeciality.DataBind();
            count = globalDataTable.Rows.Count;
            if (count > 0)
            {
                globalDataTable.Merge(dt);
                AffSpeciality.DataSource = globalDataTable;
            }
            else
            {
                dt.Merge(globalDataTable);
                AffSpeciality.DataSource = dt;
            }

            AffSpeciality.DataBind();

            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    //if (AffSpeciality.SelectedRow != null)
                    //{
                    GridViewRow row = AffSpeciality.Rows[i];
                    ((CheckBox)row.FindControl("chkSelect")).Checked = true;
                //}
                }

                ViewState["isdata"] = "Y";
            }
            else
            {
                ViewState["isdata"] = "N";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion
}
