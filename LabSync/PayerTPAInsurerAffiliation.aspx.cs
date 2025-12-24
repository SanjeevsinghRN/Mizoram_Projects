using System;
using System.Data;
using System.Configuration;
using System.Web;        
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_PayerTPAInsurerAffiliation : System.Web.UI.Page
{
    #region Private Fields
    double CacheExp = 5;
    PayerAffentityTpaBO TpAAffBO = null;
    PayerTPAInsurerAffiliationBAL TpAAffBAL = null;
    #endregion

    #region Event Methods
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
                Lblmsg.Text = "";
                Labtpamsg.Text = "";

                BtnUpdate1.Attributes.Add("onClick", "javascript:return  BtnTPAVisibility();");
                Updatebtn.Attributes.Add("onClick", "javascript:return BtnInsuVisibility();");

                if (!IsPostBack)
                {
                    FillAffiliationGrid();
                    FillInsuranceAffiliationGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnUpdate1_Click(object sender, EventArgs e)
    {
        string status = "";
        TpAAffBO = new PayerAffentityTpaBO();
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
        //DataTable table =null;
        // DataTable dt1 =null;
        if (GridAffTPA.Rows.Count > 0)
        {
            try
            {
                DataTable table = new DataTable("temp");
                DataColumn ENTITYCODE = new DataColumn("ENTITYCODE", System.Type.GetType("System.String"));
                DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
                table.Columns.Add(ENTITYCODE);
                table.Columns.Add(TPACODE);
                string entityCode = Convert.ToString(Session["entitycode"]);
                DataTable dt1 = new DataTable();

                long prevCnt = 0;
                long newCnt = 0;

                string[] newAff = new string[5000];
                TpAAffBO.EntityCode = entityCode;
                dt1 = TpAAffBAL.FillUpdateTPA(TpAAffBO);
                prevCnt = dt1.Rows.Count;
                string[] prevAff = new string[prevCnt];
                string[] newAffAff = new string[newCnt];
                for (int i = 0; i < prevCnt; i++)
                {
                    prevAff[i] = Convert.ToString(dt1.Rows[i].ItemArray.GetValue(0));
                }

                for (int i = 0; i < GridAffTPA.Rows.Count; i++)
                {
                    if (((CheckBox)GridAffTPA.Rows[i].FindControl("chkSelect")).Checked)
                    {
                        newAff[newCnt] = Convert.ToString(GridAffTPA.Rows[i].Cells[2].Text.Trim());
                        newCnt++;
                    }
                }

                bool flag = false;
                int del_aff_count = 0;
                string[] del_aff = new string[5000];
                int update_aff_count = 0;
                string[] update_aff = new string[5000];
                if (prevCnt > 0)
                {
                    for (int i = 0; i < prevCnt; i++)
                    {
                        flag = false;
                        for (int j = 0; j < newCnt; j++)
                        {
                            if (prevAff[i].Equals(newAff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            del_aff[del_aff_count] = prevAff[i];
                            DataRow drow = table.NewRow();
                            drow[0] = entityCode.ToString();
                            drow[1] = prevAff[i].ToString();
                            table.Rows.Add(drow);
                            del_aff_count++;
                            
                        }
                      
                    }
                    if (del_aff[0] != null)
                    {
                        status = "Del";
                        TpAAffBAL.UpdateTPAAff(entityCode, table, status);
                    }
                    table.Clear();
                }

                if (newCnt > 0)
                {
                    for (int i = 0; i < newCnt; i++)
                    {
                        flag = false;
                        for (int j = 0; j < prevCnt; j++)
                        {
                            if (newAff[i].Equals(prevAff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            update_aff[update_aff_count] = newAff[i];
                            DataRow drow = table.NewRow();
                            drow[0] = entityCode.ToString();
                            drow[1] = newAff[i].ToString();
                            table.Rows.Add(drow);
                            update_aff_count++;
                            
                        }
                    }
                    if (update_aff[0] != null)
                    {
                        status = "Update";
                        TpAAffBAL.UpdateTPAAff(entityCode, table, status);
                    }
                    table.Clear();

                }
                Labtpamsg.Text = "Affiliation for Entity " + Convert.ToString(Session["entityname"]) + " has been Updated !!";
               GetPayerInsuranceAff();
                GetPayerTPAAff();
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                //if (table != null) { table.Dispose(); }
                //if (dt1 != null) { dt1.Dispose(); }
                TpAAffBO = null;
                TpAAffBAL = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200); ", true);
            }
        }
        else
        {
            Labtpamsg.Text = "There Is No TPA Exists To Affiliate !!!";
        }
    }

    protected void Updatebtn_OnClick(object sender, EventArgs e)
    {
        string status = "";
        TpAAffBO = new PayerAffentityTpaBO();
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
        DataTable table = null;
        DataTable dt1 = null;
        if (GridAffInsurance.Rows.Count > 0)
        {
            try
            {
                 table = new DataTable("temp");
                DataColumn ENTITYCODE = new DataColumn("ENTITYCODE", System.Type.GetType("System.String"));
                DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
                table.Columns.Add(ENTITYCODE);
                table.Columns.Add(TPACODE);
                string entityCode = Convert.ToString(Session["entitycode"]);
                dt1 = new DataTable();

                long prevCnt = 0;
                long newCnt = 0;

                string[] newAff = new string[5000];


                TpAAffBO.EntityCode = entityCode;
                dt1 = TpAAffBAL.FillUpdateINS(TpAAffBO);
                prevCnt = dt1.Rows.Count;
                string[] prevAff = new string[prevCnt];
                string[] newAffAff = new string[newCnt];
                for (int i = 0; i < prevCnt; i++)
                {
                    prevAff[i] = Convert.ToString(dt1.Rows[i].ItemArray.GetValue(0));
                }

                for (int i = 0; i < GridAffInsurance.Rows.Count; i++)
                {
                    if (((CheckBox)GridAffInsurance.Rows[i].FindControl("chkSelect1")).Checked)
                    {
                        newAff[newCnt] = Convert.ToString(GridAffInsurance.Rows[i].Cells[2].Text.Trim());
                        newCnt++;
                    }
                }

                bool flag = false;
                int del_aff_count = 0;
                string[] del_aff = new string[5000];
                int update_aff_count = 0;
                string[] update_aff = new string[5000];
                if (prevCnt > 0)
                {
                    for (int i = 0; i < prevCnt; i++)
                    {
                        flag = false;
                        for (int j = 0; j < newCnt; j++)
                        {
                            if (prevAff[i].Equals(newAff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            del_aff[del_aff_count] = prevAff[i];
                            DataRow drow = table.NewRow();
                            drow[0] = entityCode.ToString();
                            drow[1] = prevAff[i].ToString();
                            table.Rows.Add(drow);
                            del_aff_count++;
                            status = "Del";
                        }
                    }
                    if (del_aff[0] != null)
                    {
                        status = "Del";
                        TpAAffBAL.UpdateINSAff(entityCode, table, status); 
                    }
                    table.Clear();
                }

                if (newCnt > 0)
                {
                    for (int i = 0; i < newCnt; i++)
                    {
                        flag = false;
                        for (int j = 0; j < prevCnt; j++)
                        {
                            if (newAff[i].Equals(prevAff[j]))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (!flag)
                        {
                            update_aff[update_aff_count] = newAff[i];
                            DataRow drow = table.NewRow();
                            drow[0] = entityCode.ToString();
                            drow[1] = newAff[i].ToString();
                            table.Rows.Add(drow);
                            update_aff_count++;
                            status = "Update";
                        }
                    }
                    if (update_aff[0] != null)
                    {
                        status = "Update";
                        TpAAffBAL.UpdateINSAff(entityCode, table, status);
                    }
                    table.Clear();
                }
                TpAAffBO.EntityCode = entityCode;
                TpAAffBO.UpdateAff = update_aff;
                TpAAffBO.UpdateTPACnt = update_aff_count;
                TpAAffBO.DeleteAff = del_aff;
                TpAAffBO.DeleteTPACnt = del_aff_count;
            //    TpAAffBAL.UpdateINSAff(entityCode, table, status);
                Lblmsg.Text = "Affiliation for Entity " + Convert.ToString(Session["entityname"]) + " has been Updated !!";
               string cachekey1 = entityCode + "EnablePayerInsuranceAff";
                if (Cache[cachekey1] != null)
                {
                    Cache.Remove(cachekey1);
                }
                string cachekey2 = entityCode + "_PayerInsuranceAff";
                if (Cache[cachekey2] != null)
                {
                    Cache.Remove(cachekey2);
                }               
               GetPayerInsuranceAff();
                GetPayerTPAAff();   
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                if (table != null) { table.Dispose(); }
                if (dt1 != null) { dt1.Dispose(); }            
                TpAAffBO = null;
                TpAAffBAL = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200); ", true);
            }
        }
        else
        {
            Lblmsg.Text = "There Is No Insurance Company Exists To Affiliate !!!";
        }
    }
    #endregion

    #region Private Methods
    private void GetPayerInsuranceAff()
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
         try
         {

            dt = new DataTable();
            dt = TpAAffBAL.GetPayerInsuranceAff(entityCode);
             string cachekey = entityCode + "_PayerInsuranceAff";
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Insurance has been Selected !!";
            }

        }
        finally 
        {
            if (dt != null) { dt.Dispose(); }
            TpAAffBAL = null;
        }
    }

    private void GetPayerTPAAff()
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
        try
        {
            dt = new DataTable();
            dt = TpAAffBAL.GetPayerTPAAff(entityCode);
            string cachekey = entityCode + "_PayerTPAAff";
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Item To Show !!";
            }

        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            TpAAffBAL = null;
        }
    }

    public void FillAffiliationGrid()
    {
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
        string entityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt1 = null;
        long affCnt;
        TpAAffBO = new PayerAffentityTpaBO();
        TpAAffBO.EntityCode = entityCode;
        try
        {
            
            dt1 = new DataTable();          
            dt1 = TpAAffBAL.FillAffiliationGrid(TpAAffBO);
            affCnt = TpAAffBO.AffCnt;
            GridAffTPA.DataSource = dt1;
            GridAffTPA.DataBind();
            if (affCnt > 0)
            {
                for (int i = 0; i < affCnt; i++)
                {
                    GridViewRow row = GridAffTPA.Rows[i];
                    ((CheckBox)row.FindControl("chkSelect")).Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            TpAAffBO = null;
            TpAAffBAL = null;
            if (dt1 != null) { dt1.Dispose(); }
        }
    }

    // insurance company affiliation
    public void FillInsuranceAffiliationGrid()
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        long affCnt;
        TpAAffBO = new PayerAffentityTpaBO();
        TpAAffBO.EntityCode = entityCode;
        DataTable dt1 = null;
        TpAAffBAL = new PayerTPAInsurerAffiliationBAL();
        try
        {
           
            dt1 = new DataTable();
            dt1 = TpAAffBAL.FillInsuranceAffiliationGrid(TpAAffBO);
            affCnt = TpAAffBO.AffCnt;
            GridAffInsurance.DataSource = dt1;
            GridAffInsurance.DataBind();
            if (affCnt > 0)
            {
                for (int i = 0; i < affCnt; i++)
                {
                    GridViewRow row = GridAffInsurance.Rows[i];
                    ((CheckBox)row.FindControl("chkSelect1")).Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if(dt1 != null) dt1.Dispose();
            TpAAffBO = null;
            TpAAffBAL = null;
        }
    }
    #endregion
}
