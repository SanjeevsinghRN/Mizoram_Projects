using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using Oracle.ManagedDataAccess.Client;
public partial class LabSync_ClaimsValidationScoreCardWeight : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    int cachexp = 5;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
            TextBox[] scoredcard = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox9, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, Txtepilepsy, txtcancer, txtarthiritis, txtcongenital, txtsmoking };
            for (int i = 0; i < scoredcard.Length; i++)
            {
                scoredcard[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                scoredcard[i].Attributes.Add("onpaste", "JavaScript:return false;");
            }
            if (!IsPostBack)
            {
                Fillrule();
                if (Application["AllTPA"] == null)
                {
                    Application["AllTPA"] = Helper.GetALLTPA();
                }
                if (Application["AllInsuranceCompany"] == null)
                {
                    Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
                }

                DataTable tpadt = (DataTable)Application["AllTPA"];
                DataTable allinsdt = (DataTable)Application["AllInsuranceCompany"];
                DataTable payerdt = new DataTable();
                payerdt.Merge(tpadt);
                payerdt.Merge(allinsdt);
                ddlTPA.DataSource = payerdt;
                ddlTPA.DataTextField = payerdt.Columns[1].ToString();
                ddlTPA.DataValueField = payerdt.Columns[0].ToString();
                payerdt.DefaultView.Sort = payerdt.Columns[1].ColumnName;
                ddlTPA.DataBind();
                ddlTPA.Items.Insert(0, "Select Payer");
                ddlTPA.Items[0].Value = "0";
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    FillScoreCardWeights();
                }
                else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin") || userRole.Contains("Manager"))
                {
                    string entitycode = Session["entitycode"].ToString();
                    if (ddlTPA.Items.FindByValue(entitycode) != null)
                    {
                        ddlTPA.ClearSelection();
                        ddlTPA.Items.FindByValue(entitycode).Selected = true;
                        ddlTPA.Enabled = false;
                        FillScoreCardWeightstextbox();
                        BTNCANCEl.Visible = false;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                }
            }
        }
    }
    private void Fillrule()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string sql = "";
        bool flag = false;
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            sql = "SELECT RULEID,RULENAME,RULEDESC,'' DCCOST  FROM  PPN_CLAIMVALIDATION_RULES order by lower(RULENAME)asc";
        }
        else
        {
            flag = true;
            sql = "SELECT a.RULEID,RULENAME,RULEDESC,(CASE WHEN WEIGHT IS NULL THEN NULL ELSE WEIGHT END) DCCOST  FROM (SELECT RULEID,RULENAME,RULEDESC FROM PPN_CLAIMVALIDATION_RULES) a LEFT OUTER JOIN(SELECT * FROM PPN_SCORECARD_RULE_WEIGHTS WHERE ENTITYCODE=:ventitycode )b ON (a.RULEID=b.RULEID) ORDER BY LOWER(RULENAME)ASC ";
        }
        OracleCommand cmd = new OracleCommand(sql, conn);
        if (flag)
        {
            cmd.Parameters.Add("ventitycode", entitycode);
        }
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        try
        {
            adpt.Fill(columnDt);
            GVRules.DataSource = columnDt;
            GVRules.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!";
        }
        finally
        {
            columnDt.Dispose();
            cmd.Dispose();
            adpt.Dispose();
        }
    }
    private void FillScoreCardWeights()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string sql = "";
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            sql = "SELECT a.*,ENTITYNAME FROM PPN_SCORECARD_WEIGHTS a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ";
        }
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        try
        {
            adpt.Fill(columnDt);
            string cachkey = "PPNScoreCard_Weight" + Session.SessionID;
            Cache.Insert(cachkey, columnDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            GV1.DataSource = columnDt;
            GV1.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!";
        }
        finally
        {
            columnDt.Dispose();
            cmd.Dispose();
            adpt.Dispose();
        }
    }
    protected void GV1_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
       
        string entitycode = GV1.SelectedDataKey.Values["ENTITYCODE"].ToString();
        string sql1 = "SELECT a.RULEID,RULENAME,RULEDESC,(CASE WHEN WEIGHT IS NULL THEN 1 ELSE WEIGHT END) DCCOST  FROM (SELECT RULEID,RULENAME,RULEDESC FROM PPN_CLAIMVALIDATION_RULES) a LEFT OUTER JOIN(SELECT * FROM PPN_SCORECARD_RULE_WEIGHTS WHERE ENTITYCODE=:ventitycode )b ON (a.RULEID=b.RULEID) ORDER BY LOWER(RULENAME)ASC ";
        OracleCommand cmd = new OracleCommand(sql1, conn);
        cmd.Parameters.Add("ventitycode", entitycode);
        OracleDataAdapter adpt1 = new OracleDataAdapter(cmd);
        DataTable columnDt = new DataTable();
        adpt1.Fill(columnDt);
        GVRules.DataSource = columnDt;
        GVRules.DataBind();

        string sql = "select * from PPN_SCORECARD_WEIGHTS where ENTITYCODE=:ventitycode ";
        OracleCommand cmd1 = new OracleCommand(sql, conn);
        cmd1.Parameters.Add("vENTITYCODE", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd1);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            DataRow gvrow = dt.Rows[0];
            if (ddlTPA.Items.FindByValue(entitycode) != null)
            {
                ddlTPA.ClearSelection();
                ddlTPA.Items.FindByValue(entitycode).Selected = true;
            }
            ddlTPA.Enabled = false;
            TextBox1.Text = gvrow["VALIDPOLICY"].ToString();
            TextBox2.Text = gvrow["REMAINSUM"].ToString();
            TextBox3.Text = gvrow["OPENPREAUTH"].ToString();
            TextBox4.Text = gvrow["OPENCLAIM"].ToString();
            TextBox5.Text = gvrow["STAYDUR"].ToString();
            TextBox6.Text = gvrow["PACKBILL"].ToString();
            TextBox7.Text = gvrow["ROOMRENT"].ToString();
            TextBox8.Text = gvrow["ICURENT"].ToString();
            TextBox9.Text = gvrow["SURGEN"].ToString();
            TextBox10.Text = gvrow["DOCTOR"].ToString();
            TextBox11.Text = gvrow["NURSING"].ToString();
            TextBox12.Text = gvrow["PHARMACY"].ToString();
            TextBox13.Text = gvrow["LABCHARGE"].ToString();
            TextBox14.Text = gvrow["IMPLANT"].ToString();
            TextBox15.Text = gvrow["OT"].ToString();
            TextBox16.Text = gvrow["DIALYSIS"].ToString();
            TextBox17.Text = gvrow["HYPERTENSION"].ToString();
            TextBox18.Text = gvrow["DIABETIC"].ToString();
            TextBox19.Text = gvrow["HEART"].ToString();
            TextBox20.Text = gvrow["COPD"].ToString();
            TextBox21.Text = gvrow["STD"].ToString();
            TextBox22.Text = gvrow["ASTHAMA"].ToString();
            TextBox23.Text = gvrow["PEDOTHERS"].ToString();
            TextBox24.Text = gvrow["DRUGS"].ToString();
            TextBox25.Text = gvrow["GREENSCORE"].ToString();
            TextBox26.Text = gvrow["REDCORE"].ToString();
            LblOrangeThre.Text = gvrow["REDCORE"].ToString() + " - " + gvrow["GREENSCORE"].ToString();
            
            //new add field

            Txtepilepsy.Text = gvrow["EPILEPSY"].ToString();
            txtcancer.Text = gvrow["CANCER"].ToString();
            txtarthiritis.Text = gvrow["ARTHRITIS"].ToString();
            txtcongenital.Text = gvrow["CONGENITAL"].ToString();
            txtsmoking.Text = gvrow["SMOKING"].ToString();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('setFocustoTxt()',300);", true);
        }
    }
    protected void GV1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cachkey = "PPNScoreCard_Weight" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillScoreCardWeights();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        GV1.PageIndex = e.NewPageIndex;
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string entitycode = ddlTPA.SelectedValue.Trim();
            string Member = TextBox1.Text.Trim();
            string Sum = TextBox2.Text.Trim();
            string preauth = TextBox3.Text.Trim();
            string claims = TextBox4.Text.Trim();
            string Duration = TextBox5.Text.Trim();
            string Difference = TextBox6.Text.Trim();
            string RoomRent = TextBox7.Text.Trim();
            string ICU = TextBox8.Text.Trim();
            string Surgeon = TextBox9.Text.Trim();
            string Doctor = TextBox10.Text.Trim();
            string Nursing = TextBox11.Text.Trim();
            string Pharmacy = TextBox12.Text.Trim();
            string Investigation = TextBox13.Text.Trim();
            string Implant = TextBox14.Text.Trim();
            string OT = TextBox15.Text.Trim();
            string Dialysis = TextBox16.Text.Trim();
            string Hypertension = TextBox17.Text.Trim();
            string Diabetic = TextBox18.Text.Trim();
            string Heart = TextBox19.Text.Trim();
            string COPD = TextBox20.Text.Trim();
            string STD = TextBox21.Text.Trim();
            string Asthama = TextBox22.Text.Trim();
            string Others = TextBox23.Text.Trim();
            string Alcohol = TextBox24.Text.Trim();
            string Green = TextBox25.Text.Trim();
            string Red = TextBox26.Text.Trim();
            //new add field
            string Epilepsy = Txtepilepsy.Text.Trim();
            string Cancer = txtcancer.Text.Trim();
            string Arthritis = txtarthiritis.Text.Trim();
            string Congenital = txtcongenital.Text.Trim();
            string Smoking = txtsmoking.Text.Trim();

            string[] new_aff = new string[100];
            int new_aff_count = 0;
            int rowcount = GVRules.Rows.Count;
            TextBox txtcost;
            string[] DCcost = new string[100];
            for (int i = 0; i < rowcount; i++)
            {
                new_aff[new_aff_count] = GVRules.DataKeys[i].Value.ToString();
                txtcost = ((TextBox)GVRules.Rows[i].Cells[3].FindControl("Txtcost"));
                if (txtcost.Text.Trim().Length > 0)
                {
                    DCcost[new_aff_count] = txtcost.Text.Trim();
                }
                else
                {
                    DCcost[new_aff_count] = "1";
                }
                new_aff_count++;
            }
            string msg = "";
            OracleCommand cmd = null;
            OracleCommand affcmd = null;
            string value = "";
            try
            {
                conn.Open();
                cmd = new OracleCommand("PPN_SCORECARD_RULES.SCORECARD_WEIGHTRULES", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (BTNUpdate.Text == "Save")
                {
                    cmd.Parameters.Add("@vFlag", "INSERT");
                    msg = "Claims Validation ScoreCard Weights has been Created !!";
                }
                else
                {
                    cmd.Parameters.Add("@vFlag", "UPDATE");
                    msg = "Claims Validation ScoreCard Weights has been Updated !!";
                }
                cmd.Parameters.Add("@vENTITYCODE", entitycode);
                cmd.Parameters.Add("@vVALIDPOLICY", Member);
                cmd.Parameters.Add("@vREMAINSUM", Sum);
                cmd.Parameters.Add("@vOPENPREAUTH", preauth);
                cmd.Parameters.Add("@vOPENCLAIM", claims);
                cmd.Parameters.Add("@vSTAYDUR", Duration);
                cmd.Parameters.Add("@vPACKBILL", Difference);
                cmd.Parameters.Add("@vROOMRENT", RoomRent);
                cmd.Parameters.Add("@vICURENT", ICU);
                cmd.Parameters.Add("@vSURGEN", Surgeon);
                cmd.Parameters.Add("@vDOCTOR", Doctor);
                cmd.Parameters.Add("@vNURSING", Nursing);
                cmd.Parameters.Add("@vPHARMACY", Pharmacy);
                cmd.Parameters.Add("@vLABCHARGE", Investigation);
                cmd.Parameters.Add("@vIMPLANT", Implant);
                cmd.Parameters.Add("@vOT", OT);
                cmd.Parameters.Add("@vDIALYSIS", Dialysis);
                cmd.Parameters.Add("@vHYPERTENSION", Hypertension);
                cmd.Parameters.Add("@vDIABETIC", Diabetic);
                cmd.Parameters.Add("@vHEART", Heart);
                cmd.Parameters.Add("@vCOPD", COPD);
                cmd.Parameters.Add("@vSTD", STD);
                cmd.Parameters.Add("@vASTHAMA", Asthama);
                cmd.Parameters.Add("@vPEDOTHERS", Others);
                cmd.Parameters.Add("@vDRUGS", Alcohol);
                cmd.Parameters.Add("@vGREENSCORE", Green);
                cmd.Parameters.Add("@vREDCORE", Red);
                
                //new add field
                cmd.Parameters.Add("@vEPILEPSY", Epilepsy);
                cmd.Parameters.Add("@vCANCER", Cancer);
                cmd.Parameters.Add("@vARTHRITIS", Arthritis);
                cmd.Parameters.Add("@vCONGENITAL", Congenital);
                cmd.Parameters.Add("@vSMOKING", Smoking);

                int paramcnt = cmd.Parameters.Count;
                for (int i = 0; i < paramcnt; i++)
                {
                    if (cmd.Parameters[i].Value.ToString().Length <1)
                    {
                        cmd.Parameters[i].Value = "1";
                    }
                }
                cmd.ExecuteNonQuery();
                affcmd = conn.CreateCommand();
                affcmd.CommandText = "PPN_SCORECARD_RULES.Add_SCORECARD";
                affcmd.CommandType = CommandType.StoredProcedure;

                affcmd.Parameters.Add("@hospcode_var", entitycode);
                OracleParameter TestIDArr = new OracleParameter();
                TestIDArr.OracleDbType = OracleDbType.Int32;
                TestIDArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                TestIDArr.Value = new_aff;
                TestIDArr.Size = new_aff_count;
                affcmd.Parameters.Add(TestIDArr);
                
                OracleParameter CostArr = new OracleParameter();
                CostArr.OracleDbType = OracleDbType.Double;
                CostArr.CollectionType =  OracleCollectionType.PLSQLAssociativeArray;
                CostArr.Value = DCcost;
                CostArr.Size = new_aff_count;
                affcmd.Parameters.Add(CostArr);

                affcmd.ExecuteNonQuery();
                conn.Close();
                
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    ddlTPA.ClearSelection();
                    ddlTPA.Enabled = true;
                    FillScoreCardWeights();
                    ResetFields();
                    BTNUpdate.Text = "Save";
                }
                else
                {
                    BTNUpdate.Text = "UPDATE";
                }
                
                Fillrule();
                Lblmsg.Text = msg;
            }
            catch (System.Exception ex)
            {
                Lblmsg.Text = "There seems to be an exception !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                    conn.Close();
                if (cmd != null)
                    cmd.Dispose();
                if (affcmd != null)
                    affcmd.Dispose();
            }
        }
    }
    private void FillScoreCardWeightstextbox()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string sql = "select * from PPN_SCORECARD_WEIGHTS where ENTITYCODE=:ventitycode ";
        OracleCommand cmd1 = new OracleCommand(sql, conn);
        cmd1.Parameters.Add("vENTITYCODE", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd1);
        DataTable dt = new DataTable();
        adpt.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            BTNUpdate.Text = "Update";
            DataRow gvrow = dt.Rows[0];
            if (ddlTPA.Items.FindByValue(entitycode) != null)
            {
                ddlTPA.ClearSelection();
                ddlTPA.Items.FindByValue(entitycode).Selected = true;
            }
            TextBox1.Text = gvrow["VALIDPOLICY"].ToString();
            TextBox2.Text = gvrow["REMAINSUM"].ToString();
            TextBox3.Text = gvrow["OPENPREAUTH"].ToString();
            TextBox4.Text = gvrow["OPENCLAIM"].ToString();
            TextBox5.Text = gvrow["STAYDUR"].ToString();
            TextBox6.Text = gvrow["PACKBILL"].ToString();
            TextBox7.Text = gvrow["ROOMRENT"].ToString();
            TextBox8.Text = gvrow["ICURENT"].ToString();
            TextBox9.Text = gvrow["SURGEN"].ToString();
            TextBox10.Text = gvrow["DOCTOR"].ToString();
            TextBox11.Text = gvrow["NURSING"].ToString();
            TextBox12.Text = gvrow["PHARMACY"].ToString();
            TextBox13.Text = gvrow["LABCHARGE"].ToString();
            TextBox14.Text = gvrow["IMPLANT"].ToString();
            TextBox15.Text = gvrow["OT"].ToString();
            TextBox16.Text = gvrow["DIALYSIS"].ToString();
            TextBox17.Text = gvrow["HYPERTENSION"].ToString();
            TextBox18.Text = gvrow["DIABETIC"].ToString();
            TextBox19.Text = gvrow["HEART"].ToString();
            TextBox20.Text = gvrow["COPD"].ToString();
            TextBox21.Text = gvrow["STD"].ToString();
            TextBox22.Text = gvrow["ASTHAMA"].ToString();
            TextBox23.Text = gvrow["PEDOTHERS"].ToString();
            TextBox24.Text = gvrow["DRUGS"].ToString();
            TextBox25.Text = gvrow["GREENSCORE"].ToString();
            TextBox26.Text = gvrow["REDCORE"].ToString();
            LblOrangeThre.Text = gvrow["REDCORE"].ToString() + " - " + gvrow["GREENSCORE"].ToString();
            
            //new add field
            Txtepilepsy.Text = gvrow["EPILEPSY"].ToString();
            txtcancer.Text = gvrow["CANCER"].ToString();
            txtarthiritis.Text = gvrow["ARTHRITIS"].ToString();
            txtcongenital.Text = gvrow["CONGENITAL"].ToString();
            txtsmoking.Text = gvrow["SMOKING"].ToString();


        }
        else
        {
            BTNUpdate.Text = "Save";
        }

    }
    private bool FinalValidation()
    {
        TextBox[] scoredcard = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox9, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, Txtepilepsy, txtcancer, txtarthiritis, txtcongenital, txtsmoking };
       
        string userRole = Session["userrole"].ToString().Trim();
        string cachkey = "PPNScoreCard_Weight" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillScoreCardWeights();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        string tpacode = ddlTPA.SelectedItem.Value.Trim();
        string tpaname = ddlTPA.SelectedItem.Text.Trim();
        long result1;
        for (int i = 0; i < scoredcard.Length; i++)
        {
            if (scoredcard[i].Text.Trim().Length > 0)
            {
                if (!Int64.TryParse(scoredcard[i].Text.Trim(), out result1))
                {
                    Lblmsg.Text = "Please Enter Valid Claims Validation ScoreCard Weights Value in Number !!";
                    return false;
                }
            }
        }
        if (ddlTPA.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer !!";
            return false;
        }
        else if (TextBox1.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Member & Policy!!";
            return false;
        }
        else if ((int.Parse(TextBox1.Text.Trim())) < 1)
        {
            Lblmsg.Text = "Please Enter Enter Valid Member & Policy value should be greater than 0 value !!";
            return false;
        }
        else if (TextBox2.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Remaining Sum Assured !!";
            return false;
        }
        else if (TextBox5.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Stay Duration !!";
            return false;
        }
        else if (TextBox6.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Package Bill Difference !!";
            return false;
        }
        else if (TextBox25.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Green Score Threshould value !!";
            return false;
        }
        else if (TextBox26.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Valid Red Score Threshould value !!";
            return false;
        }
        else if ((TextBox26.Text.Trim().Length > 1) && (TextBox25.Text.Trim().Length > 1))
        {
            if ((int.Parse(TextBox26.Text.Trim())) >= (int.Parse(TextBox25.Text.Trim())))
            {
                Lblmsg.Text = "Please Enter Red Score Threshould value less than Green Score Threshould value!!";
                return false;
            }
        }
        if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (BTNUpdate.Text == "Save")
                    {
                        if (Convert.ToString(dr["ENTITYCODE"]) == tpacode)
                        {
                            Lblmsg.Text = "Payer:" + tpaname + " Claims Validation ScoreCard Weights already Added please update information !!";
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
    protected void TextBox_Load(object sender, EventArgs e)
    {
        ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
        ((System.Web.UI.WebControls.TextBox)sender).Attributes.Add("onpaste", "JavaScript:return false;");
    }
    private void ResetFields()
    {
        TextBox[] scoredcard = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox9, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, Txtepilepsy, txtcancer, txtarthiritis, txtcongenital, txtsmoking };
        for (int i = 0; i < scoredcard.Length; i++)
        {
            scoredcard[i].Text = "";
        }
        LblOrangeThre.Text = "";
    }
    protected void BTNCANCEl_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        ddlTPA.ClearSelection();
        ddlTPA.Enabled = true;
        Fillrule();
        TextBox[] scoredcard = new TextBox[] { TextBox1, TextBox2, TextBox3, TextBox4, TextBox5, TextBox6, TextBox7, TextBox8, TextBox9, TextBox10, TextBox11, TextBox12, TextBox13, TextBox14, TextBox15, TextBox16, TextBox17, TextBox18, TextBox19, TextBox20, TextBox21, TextBox22, TextBox23, TextBox24, TextBox25, TextBox26, Txtepilepsy, txtcancer, txtarthiritis, txtcongenital, txtsmoking };
        for (int i = 0; i < scoredcard.Length; i++)
        {
            scoredcard[i].Text = "";
        }
        LblOrangeThre.Text = "";
    }
}
