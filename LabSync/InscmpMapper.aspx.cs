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
public partial class LabSync_InscmpMapper : System.Web.UI.Page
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

                    if (Application["AllInsuranceCompany"] == null)
                    {
                        Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
                    }
                    DataTable getAffTPAdT = new DataTable();
                    getAffTPAdT = (DataTable)Application["AllInsuranceCompany"];
                    DdlInsComp.DataSource = getAffTPAdT;
                    DdlInsComp.DataTextField = getAffTPAdT.Columns[1].ToString();
                    DdlInsComp.DataValueField = getAffTPAdT.Columns[0].ToString();
                    DdlInsComp.DataBind();
                    DdlInsComp.Items.Insert(0, "Select Insurance Comp.");
                    DdlInsComp.Items[0].Value = "0";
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
        DdlInsComp.ClearSelection();
        DdlInsComp.Enabled = true;
        TxtMapperinscode.Text = "";
        TxtMapperinsname.Text = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (DdlInsComp.SelectedIndex > 0)
            {

                string inscode = DdlInsComp.SelectedValue.Trim();
                string insname = DdlInsComp.SelectedItem.Text;
                string mapperinscode = TxtMapperinscode.Text.Trim();
                string mapperinsname = TxtMapperinsname.Text.Trim();
                string sql = "";
                OleDbCommand cmd;
                try
                {
                    if (BTNUpdate.Text.Equals("Save"))
                    {
                        sql = "INSERT INTO INSURANCE_MAPPER(ENTITYCODE,HSINSCMPCODE,HSINSCMPNAME,MAPPERINSCMPCODE,MAPPERINSCMPNAME) VALUES(?,?,?,?,?)";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vinscode", inscode);
                        cmd.Parameters.AddWithValue("@vinsname", insname);
                        cmd.Parameters.AddWithValue("@vmapperinscode", mapperinscode);
                        cmd.Parameters.AddWithValue("@vmapperinsname", mapperinsname);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Insurance Company:" + insname + "-" + " is Mapped to Mapper Insurance Name: " + mapperinsname + " !!";
                    }
                    else
                    {
                        sql = "UPDATE INSURANCE_MAPPER set MAPPERINSCMPCODE=?,MAPPERINSCMPNAME=? where ENTITYCODE=? and HSINSCMPCODE=?  ";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vmapperinscode", mapperinscode);
                        cmd.Parameters.AddWithValue("@vmapperinsname", mapperinsname);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vinscode", inscode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Insurance Company:" + insname + "-" + " is Mapped to Mapper Insurance Name: " + mapperinsname + " is Updated !!";
                        BTNUpdate.Text = "Save";
                    }
                }
                catch (System.Exception ex)
                {
                    Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                }
                DdlInsComp.Enabled = true;
                DdlInsComp.ClearSelection();
                TxtMapperinscode.Text = "";
                TxtMapperinsname.Text = "";
              //  PowerUser.XMlInscmpMapping_Entity(payercode);
                FillTemplate();
            }
            else
            {
                Lblmsg.Text = "Please Select a Insurance Company ";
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
        string inscode = GVinscmp.SelectedDataKey.Value.ToString().Trim();
        if (DdlInsComp.Items.FindByValue(inscode) != null)
        {
            DdlInsComp.ClearSelection();
            DdlInsComp.Items.FindByValue(inscode).Selected = true;
        }
        DdlInsComp.Enabled = false;
        TxtMapperinscode.Text = GVinscmp.SelectedRow.Cells[2].Text;
        TxtMapperinsname.Text = GVinscmp.SelectedRow.Cells[3].Text.Replace("amp;","");
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            string sql = "SELECT * FROM INSURANCE_MAPPER where ENTITYCODE=? ORDER BY HSINSCMPNAME ASC ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVinscmp.DataSource = columnDt;
                GVinscmp.DataBind();
            }
            else
            {
                GVinscmp.DataSource = "";
                GVinscmp.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVinscmp.DataSource = "";
            GVinscmp.DataBind();
        }
    }
}
