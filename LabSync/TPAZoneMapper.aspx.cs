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

public partial class LabSync_TPAZoneMapper : System.Web.UI.Page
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
    private void FillHospDdl()
    {
        string entitycode = ddlTPA.SelectedValue.Trim();
        if (Cache["AffZone"] == null)
        {
            Helper.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        bool flag = false;
        int i = 0;
        if (entitycode.Contains("CGHS"))
        {
            DdlProvider.Items.Insert(i, "Select CGHS Dispensary");
            DdlProvider.Items[i].Value = "0";
        }
        else if (entitycode.Contains("ECHS"))
        {
            DdlProvider.Items.Insert(i, "Select ECHS Polyclinics");
            DdlProvider.Items[i].Value = "0";
        }
        else
        {
            DdlProvider.Items.Insert(i, "Select Payer Zone");
            DdlProvider.Items[i].Value = "0";
        }
        foreach (DataRow row in zonedt.Rows)
        {
            if (row["PAYERCODE"].ToString().Equals(entitycode))
            {
                flag = true;
                string[] Zonename = row["ZONENAME"].ToString().Split('|');
                for (i = 0; i < Zonename.Length; i++)
                {
                    DdlProvider.Items.Insert(i + 1, Zonename[i]);
                    DdlProvider.Items[i + 1].Value = Zonename[i];
                }
                break;
            }
        }
        if (!flag)
        {
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = Helper.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DdlProvider.DataSource = zonedt;
            DdlProvider.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select Payer Zone");
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        DdlProvider.ClearSelection();
        DdlProvider.Enabled = true;
        TxtMapperHospcode.Text = "";
        TxtMapperHospname.Text = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (DdlProvider.SelectedIndex > 0)
            {

                string providercode = DdlProvider.SelectedItem.Text;
                string mappercode = TxtMapperHospcode.Text.Trim();
                string mappername = TxtMapperHospname.Text.Trim();
                string sql = "";
                OleDbCommand cmd;
                try
                {
                    if (BTNUpdate.Text.Equals("Save"))
                    {
                        sql = "INSERT INTO ZONE_MAPPER(ENTITYCODE,HSPAYERZONE,MAPPERZONECODE,MAPPERZONENAME) VALUES(?,?,?,?)";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vHSPAYERZONE", providercode);
                        cmd.Parameters.AddWithValue("@vMAPPERZONECODE", mappercode);
                        cmd.Parameters.AddWithValue("@vMAPPERZONENAME", mappername);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "Payer Zone:" + providercode + "-" + " is Mapped to Mapper Zone Name: " + mappername + " !!";
                    }
                    else
                    {
                        sql = "UPDATE ZONE_MAPPER set MAPPERZONECODE=?,MAPPERZONENAME=? where ENTITYCODE=? and HSPAYERZONE=?  ";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vMAPPERZONECODE", mappercode);
                        cmd.Parameters.AddWithValue("@vMAPPERZONENAME", mappername);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vHSPAYERZONE", providercode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "Payer Zone:" + providercode + "-" + " is Mapped to Mapper Zone Name: " + mappername + " is Updated !!";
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
                DdlProvider.Enabled = true;
                DdlProvider.ClearSelection();
                TxtMapperHospcode.Text = "";
                TxtMapperHospname.Text = "";
                //PowerUser.XMlZoneMapping_Entity(payercode);
                FillTemplate();
            }
            else
            {
                Lblmsg.Text = "Please Select a Payer Zone ";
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

        string provider = GVhospital.SelectedDataKey.Value.ToString().Trim();
        if (DdlProvider.Items.FindByValue(provider) != null)
        {
            DdlProvider.ClearSelection();
            DdlProvider.Items.FindByValue(provider).Selected = true;
        }
        DdlProvider.Enabled = false;
        TxtMapperHospcode.Text = GVhospital.SelectedRow.Cells[1].Text;
        TxtMapperHospname.Text = GVhospital.SelectedRow.Cells[2].Text;
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            FillHospDdl();
            string sql = "SELECT * FROM ZONE_MAPPER where ENTITYCODE=? ORDER BY HSPAYERZONE ASC ";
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
