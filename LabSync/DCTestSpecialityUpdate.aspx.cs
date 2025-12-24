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
using Oracle.ManagedDataAccess.Client;

public partial class DCTestSpecialityUpdate : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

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
                DdlSpeciality.Items.AddRange(Helper.GetDCTestMedicalSpeciality());
                DdlSpeciality1.Items.AddRange(Helper.GetDCTestMedicalSpeciality());
                FillDCTest("default");
            }
        }
    }

    protected void DdlSpeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlSpeciality.SelectedIndex > 0)
        {
            FillDCTest(DdlSpeciality.SelectedItem.Text.Trim());
        }
        else
        {
            FillDCTest("default");
        }
    }

    private void FillDCTest(string speciality)
    {
        string conditionQry = "";
        if (!speciality.Equals("default"))
        {
            conditionQry = " WHERE SPECIALITY=:vSPECIALITY ";
        }
        string sqlQuery = "SELECT DCTESTID,DCTESTNAME FROM MASTERDCTEST";
        sqlQuery += conditionQry;
        sqlQuery += " ORDER BY LOWER(DCTESTNAME)";

        OracleCommand cmd = new OracleCommand(sqlQuery, conn);
        if (!speciality.Equals("default"))
        {
            cmd.Parameters.Add("@vSPECIALITY", speciality);
        }
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable DCTestDt = new DataTable();
        da.Fill(DCTestDt);

        da.Dispose();
        cmd.Dispose();

        LBXDcTest.DataSource = DCTestDt;
        LBXDcTest.DataValueField = Convert.ToString(DCTestDt.Columns[0]);
        LBXDcTest.DataTextField = Convert.ToString(DCTestDt.Columns[1]);
        LBXDcTest.DataBind();
    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {
        if (DdlSpeciality1.SelectedIndex > 0)
        {
            int itemCnt = LBXDcTest.Items.Count;
            bool emailSend = false;
            int[] testIds = new int[itemCnt];
            int testCnt = 0;

            for (int i = 0; i < itemCnt; i++)
            {
                if (LBXDcTest.Items[i].Selected)
                {
                    testIds[i] = Convert.ToInt32(LBXDcTest.Items[i].Value.Trim());
                    testCnt++;
                }
            }

            if (testCnt > 0)
            {
                OracleCommand cmd = new OracleCommand();
                cmd = conn.CreateCommand();
                cmd.CommandText = "Dctestupdate.Dctest_Specialityupdate";
                cmd.CommandType = CommandType.StoredProcedure;

                OracleParameter DCTestIds = new OracleParameter();
                DCTestIds.OracleDbType = OracleDbType.Int32;
                DCTestIds.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                DCTestIds.Value = testIds;
                DCTestIds.Size = testCnt;

                cmd.Parameters.Add(DCTestIds);
                cmd.Parameters.Add("@vSPECIALITY", DdlSpeciality1.SelectedItem.Text.Trim());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    emailSend = true;

                    cmd.Dispose();
                    conn.Close();
                }
                catch (Exception ex)
                {
                }
                finally
                {
                    if (emailSend)
                    {
                        LblMsg.Text = "Speciality has been updated for the selected Diagnostic Tests !!";
                    }
                }
            }
            else
            {
                LblMsg.Text = "Please Select Diagnostic Test !!";
            }
        }
        else
        {
            LblMsg.Text = "Please Select New Speciality !!";
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
    }

}