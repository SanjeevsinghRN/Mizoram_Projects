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

public partial class LabSync_UserNumbersManagement : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    double cachexp = 5;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            LblMsg.Text = "";            

            if (!IsPostBack)
            {
                TxtVolume.Attributes.Add("OnKeyPress", "return DigitValidate(event);");
                TxtVolume.Attributes.Add("OnPaste", "return false;");

                DdlPlatform.Items.AddRange(PowerUser.PlatformPayer());
                DdlEntity.Items.Insert(0, "Select");
                FillEntityType();
                FillGVAll();
            }
        }
    }

    private void FillGVAll()
    {
        try
        {
            string selectQuery = "SELECT a.ENTITYNAME,a.ENTITYTYPE_DISPLAY,b.ENTITYCODE,b.ENTITYTYPE,b.PLATFORM,b.USERCOUNT,b.STATUS FROM hsentity_view a RIGHT OUTER JOIN PLATFORMUSERCOUNT b ON(a.ENTITYCODE=b.ENTITYCODE) ORDER BY (a.ENTITYNAME)";

            OleDbDataAdapter oda = new OleDbDataAdapter(selectQuery, conn);
            DataTable dt = new DataTable();
            oda.Fill(dt);

            //string sessionid = Session.SessionID;
            //string cachekey = sessionid + "_";
            //Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));

            GVServModel.DataSource = dt;
            GVServModel.DataBind();
            
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There is no Item to Show !!";
            }
            oda.Dispose();           
        }
        catch (Exception ex) 
        {
            LblMsg.Text = "There seems to be an exception. Please Inform IT Team !!";
        }
        finally
        {
        }
    }

    public void FillEntityType()
    {
        string userRole = Session["userrole"].ToString().Trim();
        if (Application["EntityNames"] == null)
        {
            Application["EntityNames"] = Helper.GetEntityNames();
        }
        DataTable hospDT = (DataTable)Application["EntityNames"];
        DDLEntitytype.DataSource = hospDT;
        DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
        DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
        DDLEntitytype.DataBind();

        DDLEntitytype.Items.Insert(0, "Select");
        DDLEntitytype.Items[0].Value = "0";

        if ((userRole.Contains("HS Power User")) || (userRole.Contains("Super")))
        {
            DDLEntitytype.Items.Insert(DDLEntitytype.Items.Count, "HEALTH SPRINT");
            DDLEntitytype.Items[DDLEntitytype.Items.Count - 1].Value = "HS";
        }
    }

    protected void DDLEntitytype_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        FillEntityName();
    }

    private void FillEntityName()
    {
        if (DDLEntitytype.SelectedIndex > 0)
        {
            DdlEntity.Items.Clear();

            DataTable EntitynameDT = new DataTable();
            string entitytype = DDLEntitytype.SelectedValue.ToString();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userRole = Convert.ToString(Session["userrole"]);
            string cacheKey = "";

            string sql = "";
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                switch (entitytype)
                {
                    case "H":
                        if (Application["AllHospitals"] == null)
                        {
                            Application["AllHospitals"] = Helper.GetALLHospitals();
                        }
                        EntitynameDT = (DataTable)Application["AllHospitals"];
                        break;
                    case "T":
                        if (Application["AllTPA"] == null)
                        {
                            Application["AllTPA"] = Helper.GetALLTPA();
                        }
                        EntitynameDT = (DataTable)Application["AllTPA"];
                        break;
                    case "I":
                        if (Application["AllInsuranceCompany"] == null)
                        {
                            Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
                        }
                        EntitynameDT = (DataTable)Application["AllInsuranceCompany"];
                        break;
                    case "D":
                        if (Application["AllDCLabs"] == null)
                        {
                            Application["AllDCLabs"] = Helper.GetALLDCLabs();
                        }
                        EntitynameDT = (DataTable)Application["AllDCLabs"];
                        break;
                    case "C":
                        if (Application["AllCorporate"] == null)
                        {
                            Application["AllCorporate"] = Helper.GetALLCorporate();
                        }
                        EntitynameDT = (DataTable)Application["AllCorporate"];
                        break;

                    case "P":
                        if (Application["AllPharmacy"] == null)
                        {
                            Application["AllPharmacy"] = Helper.GetALLPharmacy();
                        }
                        EntitynameDT = (DataTable)Application["AllPharmacy"];
                        break;
                    case "B":
                        if (Application["AllBloodbank"] == null)
                        {
                            Application["AllBloodbank"] = Helper.GetALLBloodBank();
                        }
                        EntitynameDT = (DataTable)Application["AllBloodbank"];
                        break;
                }
            }
            else if (userRole.Contains("LabSync"))
            {
                switch (entitytype)
                {
                    case "L":
                        cacheKey = "LabsyncAllLabs" + entitycode;
                        if (Cache[cacheKey] == null)
                        {
                            PowerUser.GetALLLabsyncLabs();
                        }
                        EntitynameDT = (DataTable)Cache[cacheKey];
                        break;
                    case "V":
                        cacheKey = "LabsyncAllVendor" + entitycode;
                        if (Cache[cacheKey] == null)
                        {
                            PowerUser.GetALLLabsyncVendor();
                        }
                        EntitynameDT = (DataTable)Cache[cacheKey];
                        break;
                }
            }
            else
            {
                sql = "SELECT ENTITYCODE,ENTITYNAME FROM power_entityview WHERE entitytype=? and CREATEDBY=?";
            }

            if (sql.Length > 10)
            {
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ventitytype", entitytype);
                cmd.Parameters.AddWithValue("@vCREATEDBY", entitycode);
                OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(EntitynameDT);
            }

            if (EntitynameDT != null)
            {
                if (EntitynameDT.Rows.Count > 0)
                {
                    DdlEntity.DataSource = EntitynameDT;
                    DdlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);

                    DdlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                    DdlEntity.DataBind();
                }
            }
            DdlEntity.Items.Insert(0, "Select");
            DdlEntity.Items[0].Value = "0";

            if (DDLEntitytype.SelectedValue.ToString() == "HS")
            {
                DdlEntity.Items.Insert(DdlEntity.Items.Count, "HEALTH SPRINT");
                DdlEntity.Items[DdlEntity.Items.Count - 1].Value = "HSPRINT";
            }
        }
        else
        {
            DdlEntity.Items.Clear();
            DdlEntity.Items.Insert(0, "Select");
            DdlEntity.Items[0].Value = "0";
        }
    }

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        ClearFormFields();
    }

    private void ClearFormFields()
    {
        BtnSave.Text = "Save";       
        BtnSave.Visible = true;

        DDLEntitytype.ClearSelection();
        DdlEntity.ClearSelection();
        DdlPlatform.ClearSelection();

        DDLEntitytype.Enabled = true;
        DdlEntity.Enabled = true;
        DdlPlatform.Enabled = true;
        
        TxtVolume.Text = "";
    }
    
    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string type = BtnSave.Text.Trim();
            OleDbCommand cmd = null;
            string entityname = DdlEntity.SelectedItem.Text;
            bool isTrue = false;
            string msg = "";
            try
            {
                string entitycode = DdlEntity.SelectedValue.ToString().Trim();
                string platform = DdlPlatform.SelectedItem.ToString().Trim();
                int iteration = 0;
                int flag = 0;
                cmd = new OleDbCommand("Power_ManagePFUserCnt", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
                cmd.Parameters.AddWithValue("@vPLATFORM", platform);
                cmd.Parameters.AddWithValue("@vENTITYTYPE", DDLEntitytype.SelectedValue.ToString().Trim());
                cmd.Parameters.AddWithValue("@USERCOUNT", TxtVolume.Text.Trim());
                cmd.Parameters.AddWithValue("@UPDATECNT", iteration);
                cmd.Parameters.AddWithValue("@vSTATUS", "Y");
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));

                if (type.Equals("Save"))
                {
                    string entityname1 = DdlEntity.SelectedItem.Text.Trim();
                    string entitytype1 = DDLEntitytype.SelectedItem.Text.Trim();                    

                    int gvrow = GVServModel.Rows.Count;
                    for (int i = 0; i < gvrow; i++)
                    {                        
                        if (entityname1.Equals(GVServModel.Rows[i].Cells[0].Text.Trim()))
                        {                            
                            if (entitytype1.Equals(GVServModel.Rows[i].Cells[1].Text.Trim())) 
                            {
                                if (platform.Equals(GVServModel.Rows[i].Cells[2].Text.Trim()))
                                {
                                    LblMsg.Text = "User Subscription Management Already Exists for " + entityname1 + " with " + platform + " Platform ... You can Update the Subscription !!";
                                    return;
                                }
                            }
                        }
                    }

                    conn.Open();
                    flag = 1;
                    cmd.Parameters.AddWithValue("@vFlag", flag);
                    cmd.ExecuteNonQuery();
                    isTrue = true;
                    // cmd.Dispose();
                    LblMsg.Text = "User Subscription Management Has Been Created For " + entityname + " !!";
                    conn.Close();
                }
                else
                {
                    flag = 2;
                    cmd.Parameters.AddWithValue("@vFlag", flag);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    isTrue = true;
                    conn.Close();
                    // cmd.Dispose();
                    LblMsg.Text = "User Subscription Management Has Been Updated For " + entityname + " !!";
                }
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();                    
                }
                if (isTrue)
                {
                    //string cachekey = "";
                    //Cache.Remove(cachekey);
                   // msg = "User Subscription Management Updated for " + entityname + " !!";
                    FillGVAll();
                    ClearFormFields();
                }
            }
        }
    }

    private bool FinalValidation()
    {
        bool flag = true;
        long result = 0;

        if (DDLEntitytype.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Entity Type !!";
            flag = false;
        }
        else if (DdlEntity.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Entity !!";
            flag = false;
        }
        else if (DdlPlatform.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Online Platform !!";
            flag = false;
        }

        else if (TxtVolume.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Maximun No. Of User in Numbers !!";
            flag = false;
        }

        if (TxtVolume.Text.Trim().Length > 0 && flag)
        {
            if (!(Int64.TryParse(TxtVolume.Text.Trim(), out result)))
            {
                LblMsg.Text = "Please Enter Valid No. Of User [ Number ] !!";
                flag = false;
            }
        }        

        return flag;
    }

    protected void GVServModel_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        DDLEntitytype.Enabled = false;
        DdlEntity.Enabled = false;
        DdlPlatform.Enabled = false;
        string status = GVServModel.SelectedDataKey.Values[2].ToString().Trim();
        BtnEnable.Visible = true;
        if (status.Equals("Y"))
        {
            BtnEnable.Text = "Disable";
        }
        else
        {
            BtnEnable.Text = "Enable";
        }             

        string entitytype = GVServModel.SelectedDataKey.Values[1].ToString().Trim();
        if (DDLEntitytype.Items.FindByValue(entitytype) != null)
        {
            DDLEntitytype.ClearSelection();
            DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
            FillEntityName();
        }

        string entitycode = Convert.ToString(GVServModel.SelectedDataKey.Values[0].ToString().Trim());
        if (DdlEntity.Items.FindByValue(entitycode) != null)
        {
            DdlEntity.ClearSelection();
            DdlEntity.Items.FindByValue(entitycode).Selected = true;
        }

        string platform = GVServModel.SelectedRow.Cells[2].Text.Trim();
        if (DdlPlatform.Items.FindByText(platform) != null)
        {
            DdlPlatform.ClearSelection();
            DdlPlatform.Items.FindByText(platform).Selected = true;
        }

        BtnSave.Text = "Update";
        TxtVolume.Text = GVServModel.SelectedDataKey.Values[3].ToString().Trim();

    }

    protected void BtnSearch_OnClick(object sender, EventArgs e)
    {
        if (DDLEntitytype.SelectedIndex > 0 || DdlEntity.SelectedIndex > 0 || DdlPlatform.SelectedIndex > 0)
        {
            string searchQuery = "";
            OleDbCommand cmd = null; 
            try
            {
                if (DDLEntitytype.SelectedIndex > 0)
                {
                    searchQuery = searchQuery + " AND a.ENTITYTYPE=:vENTITYTYPE";                    
                }
                if (DdlEntity.SelectedIndex > 0)
                {
                    searchQuery = searchQuery + " AND b.ENTITYCODE=:vENTITYCODE";                   
                }
                if (DdlPlatform.SelectedIndex > 0)
                {
                    searchQuery = searchQuery + " AND b.PLATFORM=:vPLATFORM";                   
                }

                string selectQuery = "SELECT a.ENTITYNAME,a.ENTITYTYPE_DISPLAY,b.ENTITYCODE,b.ENTITYTYPE,b.PLATFORM,b.USERCOUNT,b.STATUS FROM hsentity_view a RIGHT OUTER JOIN PLATFORMUSERCOUNT b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE 1=1" + searchQuery + " ORDER BY (a.ENTITYNAME)";
                
                cmd = new OleDbCommand(selectQuery, conn);
                if (DDLEntitytype.SelectedIndex > 0)
                {                    
                    cmd.Parameters.AddWithValue("@vENTITYTYPE", DDLEntitytype.SelectedValue.ToString().Trim());                    
                }
                if (DdlEntity.SelectedIndex > 0)
                {                    
                    cmd.Parameters.AddWithValue("@vENTITYCODE", DdlEntity.SelectedValue.ToString().Trim());
                }
                if (DdlPlatform.SelectedIndex > 0)
                {                    
                    cmd.Parameters.AddWithValue("@vPLATFORM", DdlPlatform.SelectedItem.ToString().Trim());
                }
                
                OleDbDataAdapter oda = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                oda.Fill(dt);

                GVServModel.DataSource = dt;
                GVServModel.DataBind();

                if (dt.Rows.Count < 1)
                {
                    LblMsg.Text = "There is no Item to Show !!";
                }
                oda.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblMsg.Text ="There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
            }
        }
        else
        {
            GVServModel.DataSource = null;
            GVServModel.DataBind();
            LblMsg.Text = "Please Select Atleast One Search Criteria [ Entity Type/Entity/Online Platform ] !!";
        }
    }

    protected void BtnAll_OnClick(object sender, EventArgs e)
    {
        FillGVAll();
    }

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        string status = BtnEnable.Text.Trim();
        LblDisMsg.Text = "Are You Sure to " + status + " the Entity ?";
        LblDisRemark.Text = "Please Enter Entity " + status + " Remarks:";
        MPEDisable.Show();
    }
    protected void BtnOK_OnClick(object sender, EventArgs e)
    {
        string entitycode = DdlEntity.SelectedValue.ToString();
        string platform = DdlPlatform.SelectedItem.ToString().Trim();
        string entityname = DdlEntity.SelectedItem.Text.Trim();
        string userid = Convert.ToString(Session["userid"]);
        bool emailsend = false;
        string msg = "";
        string status = "";
        try
        {
            if (BtnEnable.Text.Trim().Equals("Enable"))
            {
                status = "Y";
                msg = "Entity " + entityname + " has been Enabled !!";
            }
            else
            {
                status = "N";
                msg = "Entity " + entityname + " has been Disabled !!";
            }
            string sql = "UPDATE PLATFORMUSERCOUNT SET STATUS=:vSTATUS,EN_DIS_DATE=SYSDATE,EN_DIS_BY=:vEN_DIS_BY,EN_DIS_REM=:vEN_DIS_REM WHERE ENTITYCODE=:vENTITYCODE AND PLATFORM=:vPLATFORM";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status.Trim());
            cmd.Parameters.AddWithValue("@vEN_DIS_BY", userid);
            cmd.Parameters.AddWithValue("@vEN_DIS_REM", TxtDisRemarks.Text.Trim());
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vPLATFORM", platform);

            conn.Open();
            cmd.ExecuteNonQuery();
            emailsend = true;
            cmd.Dispose();
            conn.Close();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an exception. Please Inform IT Team !!";
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();                
            }
            if (emailsend)
            {                
                //Session["msg"] = msg;   
                LblMsg.Text = msg;
            }
            BtnEnable.Visible = false;
            FillGVAll();
        }
    }

    //protected void BtnRemSMS_OnClick(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string sqlquery = "UPDATE PREPAIDREMAINDER SET SDATE=SYSDATE";
    //        conn.Open();
    //        OleDbCommand cmd = new OleDbCommand(sqlquery, conn);
    //        cmd.ExecuteScalar();
    //        conn.Close();
    //        cmd.Dispose();

    //        sqlquery = "SELECT ENTITYCODE,ENTITYTYPE,ENTITYNAME,PLATFORM,ENTITYMOB,ENDDATE,GRACEPRDDATE,CASEVOLUME-USEDVOL REMVOL,CASE WHEN (REMTIMEPRD<30 AND REMTIMEPRD>=0 AND CASEVOLUME-USEDVOL>=1) OR ((CASEVOLUME-USEDVOL)<(CASEVOLUME/TIMEPERIOD) AND CASEVOLUME-USEDVOL>=1 AND REMTIMEPRD>=0) THEN 'Y' ELSE 'N' END RENEWAL,CASE WHEN (REMTIMEPRD<0 AND REMGRACEPRD>=0) OR (CASEVOLUME-USEDVOL<1 AND REMGRACEPRD>=0) THEN 'Y' ELSE 'N' END EXPIRED,CASE WHEN REMGRACEPRD<0 THEN 'Y' ELSE 'N' END GRACEPRDEXPIRED,REMTIMEPRD FROM (SELECT a.ENTITYCODE,a.PLATFORM,SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1) ENDDATE,SUBSTR(a.GRACEPRDDATE,1,INSTR(a.GRACEPRDDATE,'|',1,1)-1) GRACEPRDDATE,TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')-TO_DATE(TO_CHAR(SYSDATE,'dd/MM/yyyy'),'dd/MM/yyyy') REMTIMEPRD,TO_DATE(SUBSTR(a.GRACEPRDDATE,1,INSTR(a.GRACEPRDDATE,'|',1,1)-1),'dd/MM/yyyy')-TO_DATE(TO_CHAR(SYSDATE,'dd/MM/yyyy'),'dd/MM/yyyy') REMGRACEPRD,SUBSTR(a.CASEVOLUME,1,INSTR(a.CASEVOLUME,'|',1,1)-1) CASEVOLUME,SUBSTR(a.TIMEPERIOD,1,INSTR(a.TIMEPERIOD,'|',1,1)-1) TIMEPERIOD,a.STATUS,a.PLAN,CASE WHEN a.PLATFORM='PPN' THEN (SELECT COUNT(p.REFNO) FROM PATIENTINFODETAILS p WHERE p.TPACODE=a.ENTITYCODE AND a.ENTITYTYPE='T' AND TO_DATE(TO_CHAR(TO_DATE(p.DATETIME,'MM/dd/yyyy HH:MI:SS AM'),'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) + (SELECT COUNT(p.REFNO) FROM PATIENTINFODETAILS p,TPADETAILS t WHERE p.REFNO=t.REFNO AND a.ENTITYTYPE='H' AND t.HOSPCODE=a.ENTITYCODE AND TO_DATE(TO_CHAR(TO_DATE(p.datetime,'MM/dd/yyyy HH:MI:SS AM'),'dd/MM/yyyy'),'dd/MM/yyyy') " +
    //                   "BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN a.PLATFORM='hConnect' THEN (SELECT COUNT(APPID) FROM APPOINTMENT_DETAILS WHERE PROVIDERCODE=a.ENTITYCODE AND TO_DATE(TO_CHAR(SUBMISSIONDATE,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN a.PLATFORM='Pharmacy' THEN (SELECT COUNT(p.ORDERID) FROM PHARMA_ORDERDETAILS p WHERE p.ENTITYCODE=a.ENTITYCODE AND TO_DATE(TO_CHAR(p.REQ_TIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN a.PLATFORM='PrePolicy' THEN (SELECT COUNT(REFID) FROM CUSTOMERINFODETAILS WHERE DCCODE=a.ENTITYCODE AND TO_DATE(TO_CHAR(SUBTIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) + (SELECT COUNT(c.REFID) FROM CUSTOMERINFODETAILS c,DCRESPONSE d WHERE c.REFID=d.REFID AND d.INSCOMPCODE=a.ENTITYCODE AND TO_DATE(TO_CHAR(c.SUBTIME,'dd/MM/yyyy'),'dd/MM/yyyy') BETWEEN TO_DATE(SUBSTR(a.STARTDATE,1,INSTR(a.STARTDATE,'|',1,1)-1),'dd/MM/yyyy') AND TO_DATE(SUBSTR(a.ENDDATE,1,INSTR(a.ENDDATE,'|',1,1)-1),'dd/MM/yyyy')+1) WHEN a.PLATFORM='hComm' THEN 0 END USEDVOL,e.ENTITYTYPE_DISPLAY ENTITYTYPE,e.ENTITYNAME,e.PHONE2 ENTITYMOB FROM SERVICEMODEL a,HSENTITY_VIEW e WHERE a.ENTITYCODE=e.ENTITYCODE AND a.PLAN='PRE') WHERE REMTIMEPRD<30 OR (CASEVOLUME-USEDVOL)<(CASEVOLUME/TIMEPERIOD)";

    //        OleDbDataAdapter oda = new OleDbDataAdapter(sqlquery, conn);
    //        DataTable dt = new DataTable();
    //        oda.Fill(dt);

    //        DataRow dr = null;

    //        for (int i = 0; i < dt.Rows.Count; i++)
    //        {
    //            dr = dt.Rows[i];

    //            string entityname = Convert.ToString(dr["ENTITYNAME"]);
    //            string platform = Convert.ToString(dr["PLATFORM"]);
    //            string entitymob = Convert.ToString(dr["ENTITYMOB"]);

    //            string enddate = Convert.ToString(dr["ENDDATE"]);
    //            string graceprddate = Convert.ToString(dr["GRACEPRDDATE"]);

    //            string renewal = Convert.ToString(dr["RENEWAL"]);
    //            string expired = Convert.ToString(dr["EXPIRED"]);
    //            string graceexpired = Convert.ToString(dr["GRACEPRDEXPIRED"]);

    //            if (entitymob.Length > 9)
    //            {
    //                string tomob = "";
    //                string smsmsg = "";

    //                if (entitymob.Trim().Length > 9)
    //                {
    //                    tomob = entitymob.Substring(entitymob.Length - 10, 10);
    //                }

    //                if (platform.Equals("PPN"))
    //                {
    //                    platform = "PPN - Health Insurance Claims Management Platform";
    //                }
    //                else if (platform.Equals("PrePolicy"))
    //                {
    //                    platform = "Pre-Policy Insurance Information Exchange Platform";
    //                }
    //                else if (platform.Equals("hComm"))
    //                {
    //                    platform = "Web HMS - Online EMR and Claims Management";
    //                }
    //                else if (platform.Equals("hConnect"))
    //                {
    //                    platform = "hConnect - Online Appointment Scheduler, Search & PHR Engine";
    //                }


    //                smsmsg = smsmsg + "\nPOWERED BY www.remedinet.com";

    //                string mailsender = "HSprint";
    //                string mailsender = "HealthSprnt";
    //                if (tomob.Length > 9)
    //                {
    //                    Helper.SMSGen(tomob, smsmsg, mailsender);
    //                    System.Threading.Thread.Sleep(200);
    //                }
    //            }
    //        }
    //        msgLB.Text = "SMS Sent to the PrePaid Model Customers within Expired/Renewal Period.";

    //        oda.Dispose();
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Message Center Problem ... SMS cannot send to some of the Prepaid Customers')", true);
    //    }
    //    finally
    //    {
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //        CheckRemainderSend();
    //    }
    //}

}
