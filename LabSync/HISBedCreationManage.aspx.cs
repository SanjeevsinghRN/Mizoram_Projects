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

public partial class HealthsprintAdmin_HISBedCreationManage : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    double CacheExp = 5;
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
            LblMsg.Text = "";
            string userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (!IsPostBack)
                {
                    TxtMax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtMax.Attributes.Add("OnPaste", "javascript:return false;");
                    BtnSave.Attributes.Add("OnClick", "javascript:return SaveValidate();");

                    FillEntityCode();
                    FillBedStrength();
                }
            }
            else
            {
                Response.Redirect(logoutUrl);
            }
        }
    }

    private void FillEntityCode()
    {
        DataTable EntitynameDT = null;
        if (Application["AllHospitals"] == null)
        {
            Application["AllHospitals"] = Helper.GetALLHospitals();
        }
        EntitynameDT = (DataTable)Application["AllHospitals"];

        if (EntitynameDT != null)
        {
            DdlEntity.DataSource = EntitynameDT;
            DdlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns["ENTITYNAME"]);
            DdlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns["ENTITYCODE"]);
            DdlEntity.DataBind();
        }

        DdlEntity.Items.Insert(0, "Select Hospital");
    }

    private void FillBedStrength()
    {
        string selectQry = "SELECT a.ENTITYCODE,b.HOSPNAME ENTITYNAME,a.MAXBEDS,a.CURRENTBEDS,a.ENTRYBY,TO_CHAR(a.ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM HCOMM_BEDSTRENGTH a,MASTERHOSPITAL b WHERE a.ENTITYCODE=b.HOSPCODE ORDER BY LOWER(b.HOSPNAME)";

        OracleDataAdapter da = new OracleDataAdapter(selectQry, conn);
        DataTable dt = new DataTable();
        da.Fill(dt);

        GVBed.DataSource = dt;
        GVBed.DataBind();

        da.Dispose();
    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        string entityCode = DdlEntity.SelectedValue.Trim();
        if (FinalValidation())
        {
            OracleCommand cmd = null;
            bool emailSend = false;
            string sql = "";
            string msg = "";

            
            double maxBed = Convert.ToDouble(TxtMax.Text.Trim());
            double currBed = 0;
            if (LblCurrent.Text.Trim().Length > 0)
            {
                currBed = Convert.ToDouble(LblCurrent.Text.Trim());
            }

            bool flag = false;
            if (BtnSave.Text.Trim().Equals("Save"))
            {
                int gridCnt = GVBed.Rows.Count;
                for (int i = 0; i < gridCnt; i++)
                {
                    if (entityCode.Equals(GVBed.Rows[i].Cells[0].Text.Trim()))
                    {
                        flag = true;
                        break;
                    }
                }
            }

            if (flag)
            {
                LblMsg.Text = "Bed Allocation for the Hospital <i>" + DdlEntity.SelectedItem.Text + "</i> Already Exist ...  You Can Update !!";
            }
            else
            {
                if (BtnSave.Text.Trim().Equals("Save"))
                {
                    sql = "INSERT INTO HCOMM_BEDSTRENGTH(ENTITYCODE,MAXBEDS,CURRENTBEDS,ENTRYBY,ENTRYDATE) VALUES (:vENTITYCODE,:vMAXBEDS,:vCURRENTBEDS,:vENTRYBY,SYSDATE)";
                    msg = "Maximum Bed Strength has been Added for the Hospital: " + DdlEntity.SelectedItem.Text;

                    cmd = new OracleCommand(sql, conn);
                    cmd.Parameters.Add("@vENTITYCODE", entityCode);
                    cmd.Parameters.Add("@vMAXBEDS", maxBed);
                    cmd.Parameters.Add("@vCURRENTBEDS", currBed);
                    cmd.Parameters.Add("@vENTRYBY", Convert.ToString(Session["userid"]));
                }
                else
                {
                    if (currBed > maxBed)
                    {
                        LblMsg.Text = "Maximum Bed Allocation Should not be Less Than Current Bed Allocation !!";
                        return;
                    }

                    sql = "UPDATE HCOMM_BEDSTRENGTH SET MAXBEDS=:vMAXBEDS,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE ENTITYCODE=:vENTITYCODE";
                    msg = "Maximum Bed Strength has been Updated for the Hospital: " + DdlEntity.SelectedItem.Text;

                    cmd = new OracleCommand(sql, conn);
                    cmd.Parameters.Add("@vMAXBEDS", maxBed);
                    cmd.Parameters.Add("@vENTRYBY", Convert.ToString(Session["userid"]));
                    cmd.Parameters.Add("@vENTITYCODE", entityCode);
                }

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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There Seems to be an Exception. Please Inform the IT Team !!');", true);
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                    if (emailSend)
                    {
                        string entitycode = Session["entitycode"].ToString();
                        string cachkey = "BedStrength_" + entitycode;
                        Cache.Remove(cachkey);
                        LblMsg.Text = msg;
                        FillBedStrength();
                        ClearFields();
                    }
                }
            }
        }
    }

    protected void GVBed_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSave.Text = "Update";
        DdlEntity.Enabled = false;
        string entityCode = Convert.ToString(GVBed.SelectedRow.Cells[0].Text.Trim());
        if (DdlEntity.Items.FindByValue(entityCode) != null)
        {
            DdlEntity.ClearSelection();
            DdlEntity.Items.FindByValue(entityCode).Selected = true;
        }
        TxtMax.Text = GVBed.SelectedRow.Cells[2].Text.Trim();
        LblCurrent.Text = GVBed.SelectedRow.Cells[3].Text.Trim();

        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('MoveToTop()',500);", true);
    }

    private void ClearFields()
    {
        BtnSave.Text = "Save";
        DdlEntity.Enabled = true;
        TxtMax.Text = "";
        LblCurrent.Text = "";
        DdlEntity.ClearSelection();
    }

    private bool FinalValidation()
    {
        long result = 0;

        if (DdlEntity.SelectedIndex < 1)
        {
            LblMsg.Text = "Please Select Hospital !!";
            return false;
        }
        if (TxtMax.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Maximum Bed Alloation !!";
            return false;
        }
        else if (!(Int64.TryParse(TxtMax.Text.Trim(), out result)))
        {
            LblMsg.Text = "Please Enter Valid Maximum Bed Alloation [ in Numbers ] !!";
            return false;
        }

        return true;
    }

}