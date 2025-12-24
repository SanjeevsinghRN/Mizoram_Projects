using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FieldDocProviderAff : System.Web.UI.Page
{
    //OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    CampDoctorBAL objCampDoctorBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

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

        //    ObjectDataSource1.SelectMethod = "Select";
        //    ObjectDataSource1.TypeName = "FieldDocHospAff";
        //    Affiliation.DataSourceID = "ObjectDataSource1";

            if (!IsPostBack)
            {
                if (Request.QueryString["Doctype"] != null)
                {
                    string doctype = Convert.ToString(Request.QueryString["Doctype"]);
                    if (doctype.Length > 2)
                    {
                        lblHead.Text = " Affiliated " + doctype + " Doctors to Provider  ";
                    }
                }
                getAffHospitals();
                string userrole = Convert.ToString(Session["userrole"]);
                if (userrole.Contains("CampViewer"))
                {
                    BtnUpdate.Visible = false;
                }
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        // CampDoctorBAL objCampDoctorBAL = null;
        //string docName=DdlGroup.SelectedValue.Trim();
        //  DataTable Dt = null;
        //if (Affiliation.Rows.Count > 0)
        //{
        //    string docname = DdlGroup.SelectedValue.Trim();
        //    string[] prev_aff = new string[5000];
        //    string[] new_aff = new string[5000];
        //    string[] del_aff = new string[5000];
        //    string[] update_aff = new string[5000];

        //    Dt=new DataTable();
        //    objCampDoctorBAL=new CampDoctorBAL();
        //     int prev_aff_count = 0;
        //    Dt=objCampDoctorBAL.PrevAffiliationCount(docName);

        //      for (int i = 0; i < Dt.Rows.Count; i++)
        //        {
        //            prev_aff[i] = Convert.ToString(Dt.Rows[i].ItemArray.GetValue(0));
        //            prev_aff_count++;
        //        }

        //        int new_aff_count = 0;
        //        for (int i = 0; i < Affiliation.Rows.Count; i++)
        //        {
        //            GridViewRow row = Affiliation.Rows[i];
        //            bool isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;

        //            if (isChecked)
        //            {
        //                new_aff[new_aff_count] = Affiliation.DataKeys[i].Value.ToString();
        //                new_aff_count++;
        //            }
        //        }

        //        bool flag = false;
        //        int del_aff_count = 0;
        //        int update_aff_count = 0;
        //        if (prev_aff_count > 0)
        //        {
        //            for (int i = 0; i < prev_aff_count; i++)
        //            {
        //                flag = false;
        //                int j;
        //                for (j = 0; j < new_aff_count; j++)
        //                {
        //                    if (prev_aff[i].Equals(new_aff[j]))
        //                    {
        //                        flag = true;
        //                        break;
        //                    }
        //                }
        //                if (!flag)
        //                {

        //                    del_aff[del_aff_count] = prev_aff[i];
        //                    del_aff_count++;
        //                }
        //            }
        //        }

        //        if (new_aff_count > 0)
        //        {
        //            for (int i = 0; i < new_aff_count; i++)
        //            {
        //                flag = false;
        //                for (int j = 0; j < prev_aff_count; j++)
        //                {
        //                    if (new_aff[i].Equals(prev_aff[j]))
        //                    {
        //                        flag = true;
        //                        break;
        //                    }
        //                }

        //                if (!flag)
        //                {
        //                    update_aff[update_aff_count] = new_aff[i];
        //                    update_aff_count++;
        //                }

        //            }
        //        }

        //        try
        //        {
        //            string payercode = Session["entitycode"].ToString();
        //            if (update_aff[0] != null)
        //            {

        //                affcmd = conn.CreateCommand();

        //                affcmd.CommandText = "Ppn_Afffielddoc_Provider.AFFILIATE_PROVIDER_FIELDDOC";
        //                affcmd.CommandType = CommandType.StoredProcedure;
        //                OracleParameter PROVIDERCODE_VAR = new OracleParameter();
        //                PROVIDERCODE_VAR.OracleDbType = OracleDbType.Varchar2;
        //                PROVIDERCODE_VAR.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        //                PROVIDERCODE_VAR.Value = update_aff;
        //                PROVIDERCODE_VAR.Size = update_aff_count;
        //                affcmd.Parameters.AddWithValue("@FIELDDOCID_VAR", docname);
        //                affcmd.Parameters.Add(PROVIDERCODE_VAR);
        //                affcmd.ExecuteNonQuery();


        //            }

        //            if (del_aff[0] != null)
        //            {
        //                delcmd = conn.CreateCommand();
        //                delcmd.CommandText = "Ppn_Afffielddoc_Provider.UNAFFILIATE_PROVIDER_FIELDDOC";
        //                delcmd.CommandType = CommandType.StoredProcedure;
        //                OracleParameter PROVIDERCODE_VAR = new OracleParameter();
        //                PROVIDERCODE_VAR.OracleDbType = OracleDbType.Varchar2;
        //                PROVIDERCODE_VAR.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        //                PROVIDERCODE_VAR.Value = del_aff;
        //                PROVIDERCODE_VAR.Size = del_aff_count;
        //                delcmd.Parameters.AddWithValue("@FIELDDOCID_VAR", docname);
        //                delcmd.Parameters.Add(PROVIDERCODE_VAR);
        //                delcmd.ExecuteNonQuery();
        //            }
        //            conn.Close();
        //            Lblmsg.Text = "Affiliation for Field Doctor " + DdlGroup.SelectedItem.Text + " has been Updated.";



        //            for (int i = 0; i < update_aff.Length; i++)
        //            {
        //                if (update_aff[i] != null)
        //                {
        //                    if (update_aff[i].Length > 2)
        //                    {
        //                        Payer.CreateFieldDoctor(payercode, update_aff[i]);
        //                    }
        //                }
        //            }

        //            for (int i = 0; i < del_aff.Length; i++)
        //            {
        //                if (del_aff[i] != null)
        //                {
        //                    if (del_aff[i].Length > 2)
        //                    {
        //                        Payer.CreateFieldDoctor(payercode, del_aff[i]);
        //                    }
        //                }
        //            }
        //        }

        //        finally
        //        {
        //            if (conn != null)
        //                conn.Close();
        //        }
        //    }
        //    else
        //    {
        //        Lblmsg.Text = "Please Select Field Doctor.";
        //    }
    }

    protected void DdlGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlGroup.SelectedIndex > 0)
        {
            BtnUpdate.Visible = true;
            FillAffiliationGrid1();
        }
        else
        {           
            Lblmsg.Text = "Please Select a Provider.";
        }
    }

    public void FillAffiliationGrid1()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        string Payercode = Session["entitycode"].ToString();
        string providercode = DdlGroup.SelectedValue.Trim();
        string cachkey = Payercode + "_" + providercode + "_" + "FD";
        if (Cache[cachkey] == null)
        {
            objCampDoctorBAL.CreateFieldDoctor(Payercode, providercode);
        }
        if (Cache[cachkey] != null)
        {
            DataTable dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count > 0)
            {
                try
                {
                    DataTable newDt = dt.Clone();
                    newDt.Columns.Add("MOBILE");
                    newDt.Columns.Add("EMAIL");
                    string[] EmailMob = new string[] { };
                    DataRow newRow;
                    foreach (DataRow Drow in dt.Rows)
                    {
                        newRow = newDt.NewRow();
                        newRow["FIELDDOCID"] = Convert.ToString(Drow["FIELDDOCID"]);
                        newRow["DOCNAME"] = Convert.ToString(Drow["DOCNAME"]);
                        EmailMob = Convert.ToString(Drow["USERDATA"]).Split('|');
                        if (EmailMob.Length == 3)
                        {
                            newRow["MOBILE"] = EmailMob[1];
                            newRow["EMAIL"] = EmailMob[2];
                        }
                        newDt.Rows.Add(newRow);
                    }

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string cacheKey = "FieldDocHospAff_" + entitycode;
                    Cache.Insert(cacheKey, newDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                    Affiliation.DataSource = newDt;
                    Affiliation.DataBind();

                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception.";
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
                Affiliation.DataSource = null;
                Affiliation.DataBind();
                Lblmsg.Text = "There is no Camp doctor Affiliated to " + DdlGroup.SelectedItem.Text + ".";
            }
        }
        else
        {
            Affiliation.DataSource = null;
            Affiliation.DataBind();
            Lblmsg.Text = "There is no Camp doctor Affiliated to " + DdlGroup.SelectedItem.Text + ".";
        }
    }

    public void FillAffiliationGrid()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        string entitycode = Session["entitycode"].ToString();
        DataTable dt = null;
        string docname = DdlGroup.SelectedValue.Trim();
        //int count = 0;
        dt = new DataTable();
        dt = objCampDoctorBAL.FillAffiliationProvoiderGrid(entitycode, docname);
        Affiliation.DataSource = dt;
        Affiliation.DataBind();        


        if (dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no Camp doctor Affiliated to " + DdlGroup.SelectedItem.Text + ".";
        }      
    }
      
    public void getAffHospitals()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        string entitycode = Session["entitycode"].ToString();
        DataTable getAffHospDT = null;
        try
        {         
            string keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {              
                getAffHospDT = new DataTable();
                getAffHospDT = objCampDoctorBAL.getAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlGroup.DataSource = getAffHospDT;
            DdlGroup.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlGroup.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlGroup.DataBind();
            DdlGroup.Items.Insert(0, "Select Provider");
        }
        finally
        {
            objCampDoctorBAL = null;
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }
}