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

public partial class LabSync_StatusMapper : System.Web.UI.Page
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

                    ListItem[] status = Helper.GetTpastatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    status = Helper.GetHospitalStatus();
                    foreach (ListItem item in status)
                    {
                        statusDDL.Items.Add(item.Text);
                    }
                    statusDDL.Items.Insert(0, "All status");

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
                    DDLEntitytype.Items.Insert(DDLEntitytype.Items.Count, "HEALTH SPRINT");
                    DDLEntitytype.Items[DDLEntitytype.Items.Count - 1].Value = "HS";
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        DDLEntitytype.ClearSelection();
        statusDDL.Enabled = true;
        statusDDL.ClearSelection();
        TxtMapperstatus.Text = "";
        TxtMapperstatus.Enabled = true;
        TxtMapperstatusid.Text = "";
        ViewState["mapid"] = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (statusDDL.SelectedIndex > 0)
            {
                string hsstatus = statusDDL.SelectedItem.Text;
                string mapperstatusid = TxtMapperstatusid.Text.Trim();
                string mapperstatus = TxtMapperstatus.Text.Trim();
                string entitype = DDLEntitytype.SelectedValue.Trim();
                string sql = "";
                OleDbCommand cmd;
                try
                {
                    if (BTNUpdate.Text.Equals("Save"))
                    {
                        sql = "INSERT INTO STATUS_MAPPER(ENTITYCODE,HSSTATUS,MAPPERSTATUSID,MAPPERSTATUS,STATUSBY  ) VALUES(?,?,?,?,?)";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vhsstatus", hsstatus);
                        cmd.Parameters.AddWithValue("@vMAPPERSTATUSID", mapperstatusid);
                        cmd.Parameters.AddWithValue("@vmapperstatus", mapperstatus);
                        cmd.Parameters.AddWithValue("@ventitype", entitype);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Status:" + hsstatus + "-" + " is Mapped to Mapper Status: " + mapperstatus + " !!";
                    }
                    else
                    {
                        sql = "UPDATE STATUS_MAPPER set MAPPERSTATUSID= ?, MAPPERSTATUS=?,STATUSBY=?  where ENTITYCODE=? and HSSTATUS=? and MAPPERSTATUSID=?   ";
                        cmd = new OleDbCommand(sql, conn);

                        cmd.Parameters.AddWithValue("@vMAPPERSTATUSID", mapperstatusid);
                        cmd.Parameters.AddWithValue("@vmapperstatus", mapperstatus);
                        cmd.Parameters.AddWithValue("@ventitype", entitype);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vhsstatus", hsstatus);
                        cmd.Parameters.Add("vMAPPERSTATUSID", Convert.ToString(ViewState["mapid"]));


                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Status:" + hsstatus + "-" + " is Mapped to Mapper Status:" + mapperstatus + " is Updated !!";
                        BTNUpdate.Text = "Save";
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
                statusDDL.Enabled = true;
                statusDDL.ClearSelection();
                TxtMapperstatus.Text = "";
                TxtMapperstatusid.Text = "";
                DDLEntitytype.ClearSelection();
                //PowerUser.XMlStatusMapping_Entity(payercode);
                FillTemplate();
            }
            else
            {
                Lblmsg.Text = "Please Select a HS Status ";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select a Payer";
        }
    }
    protected void GVExcelTemplate_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
        ViewState["mapid"] = GVstatus.SelectedDataKey.Value.ToString().Trim();
        string hsstatus = GVstatus.SelectedRow.Cells[0].Text;
        string mapperstatusid = GVstatus.SelectedRow.Cells[1].Text;
        string mapperstatus = GVstatus.SelectedRow.Cells[2].Text;
        string entitype = GVstatus.SelectedRow.Cells[3].Text;
        statusDDL.ClearSelection();
        if (statusDDL.Items.FindByText(hsstatus) != null)
        {
            statusDDL.Items.FindByText(hsstatus).Selected = true;
        }
        statusDDL.Enabled = false;
        DDLEntitytype.ClearSelection();
        if (DDLEntitytype.Items.FindByValue(entitype) != null)
        {
            DDLEntitytype.Items.FindByValue(entitype).Selected = true;
        }
        TxtMapperstatusid.Text = mapperstatusid;
        TxtMapperstatus.Text = mapperstatus.Replace("amp;","");
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {

            string sql = "SELECT * FROM STATUS_MAPPER where ENTITYCODE=? ORDER BY HSSTATUS ASC ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVstatus.DataSource = columnDt;
                GVstatus.DataBind();
            }
            else
            {
                GVstatus.DataSource = "";
                GVstatus.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVstatus.DataSource = "";
            GVstatus.DataBind();
        }

    }
}
