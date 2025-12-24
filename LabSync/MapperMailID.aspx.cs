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

public partial class LabSync_MapperMailID : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                string userRole = Session["userRole"].ToString();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = Helper.GetALLTPA();
                    }
                    DataTable zonedt = (DataTable)Application["AllTPA"];
                    ddlTPA.DataSource = zonedt;
                    ddlTPA.DataTextField = Convert.ToString(zonedt.Columns[1]);
                    ddlTPA.DataValueField = Convert.ToString(zonedt.Columns[0]);
                    ddlTPA.DataBind();
                    ddlTPA.Items.Insert(0, "Select Payer");
                    ddlTPA.Items[0].Value = "0";
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string payercode = ddlTPA.SelectedValue;
            string payername = ddlTPA.SelectedItem.Text;
            string itteam = txtboxit.Text.Trim();
            string opteam = txtopteam.Text.Trim();
            string mange = txtmanage.Text.Trim();
            string sql = "";
            OleDbCommand cmd;
            try
            {
                if (BTNUpdate.Text.Equals("Save"))
                {
                    sql = "INSERT INTO MAPPER_PAYEREMAILID(ENTITYCODE,ENTITYNAME,ITTEAM,OPTEAM,MANTEAM) VALUES(?,?,?,?,?)";
                    cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@vpayercode", payercode);
                    cmd.Parameters.AddWithValue("@vpayername", payername);
                    cmd.Parameters.AddWithValue("@vitteam", itteam);
                    cmd.Parameters.AddWithValue("@vopteam", opteam);
                    cmd.Parameters.AddWithValue("@vmange", mange);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Lblmsg.Text = "Payer Email Id has been Created !!";
                }
                else
                {
                    sql = "UPDATE MAPPER_PAYEREMAILID set ITTEAM=?,OPTEAM=?,MANTEAM=? where ENTITYCODE=? ";
                    cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@vitteam", itteam);
                    cmd.Parameters.AddWithValue("@vopteam", opteam);
                    cmd.Parameters.AddWithValue("@vmange", mange);
                    cmd.Parameters.AddWithValue("@vpayercode", payercode);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    BTNUpdate.Text = "Save";
                    Lblmsg.Text = "Payer Email Id has been Updated !!";
                }
            }
            catch (System.Exception ex)
            {
                Lblmsg.Text = "There seems to be an exception !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            txtboxit.Text = "";
            txtmanage.Text = "";
            txtopteam.Text = "";
            FillemailTemplate();
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        ddlTPA.ClearSelection();
        txtboxit.Text = "";
        txtmanage.Text = "";
        txtopteam.Text = "";
    }
    private bool FinalValidation()
    {
        if (ddlTPA.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer !!";
            return false;
        }
        else if (txtboxit.Text.Trim().Length < 5)
        {
            Lblmsg.Text = "Please Enter IT Team Email !!";
            return false;
        }
        return true;
    }
    protected void GVExcelTemplate_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
        string payer = GVhospital.SelectedDataKey[0].ToString().Trim();
        if (ddlTPA.Items.FindByValue(payer) != null)
        {
            ddlTPA.ClearSelection();
            ddlTPA.Items.FindByValue(payer).Selected = true;
        }
        ddlTPA.Enabled = false;
        txtboxit.Text = GVhospital.SelectedRow.Cells[2].Text.Replace("&nbsp;","");
        txtopteam.Text = GVhospital.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
        txtmanage.Text = GVhospital.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillemailTemplate();
    }
    private void FillemailTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            string sql = "SELECT * FROM MAPPER_PAYEREMAILID where ENTITYCODE=? ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVhospital.DataSource = columnDt;
                GVhospital.DataBind();
            }
            else
            {
                GVhospital.DataSource = "";
                GVhospital.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVhospital.DataSource = "";
            GVhospital.DataBind();
        }
    }
}
