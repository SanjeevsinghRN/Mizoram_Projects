using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_MemberNominee : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    MemberBAL objMemberBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                LblMessage.Text = "";
                objHelperBAL = new HelperBAL();

                if (!IsPostBack)
                {
                    BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    TxtAge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    DdlIdCard.Items.AddRange(objHelperBAL.GetCustomerIdcard());
                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());

                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);
                        if (objHelperBAL.CheckBlackList(memberid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid MemberID !!');window.close();", true);
                        }
                        else
                        {
                            FillNominees();
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GVNominees_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtName.Text = GVNominees.SelectedRow.Cells[0].Text.Trim();

            string relation = GVNominees.SelectedRow.Cells[1].Text.Trim();
            if (DdlRelation.Items.FindByText(relation) != null)
            {
                DdlRelation.ClearSelection();
                DdlRelation.Items.FindByText(relation).Selected = true;
            }

            TxtAge.Text = GVNominees.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");

            string idcard = GVNominees.SelectedRow.Cells[3].Text.Trim();
            if (idcard.Contains("-"))
            {
                string[] idcardArr = idcard.Split('-');
                string cardtype = Convert.ToString(idcardArr.GetValue(0));
                string cardno = Convert.ToString(idcardArr.GetValue(1));
                if (DdlIdCard.Items.FindByText(cardtype) != null)
                {
                    DdlIdCard.ClearSelection();
                    DdlIdCard.Items.FindByText(cardtype).Selected = true;
                }
                TxtIdCard.Text = cardno;
            }

            TxtPhone.Text = GVNominees.SelectedRow.Cells[4].Text.Replace("&nbsp;", "");
            TxtAddress.Text = ((Label)GVNominees.SelectedRow.FindControl("LblAddress")).Text.Replace("&nbsp;", "");
            TxtGuardian.Text = GVNominees.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string msg = "";
            int flag = 1;
            bool fldsizecheck = true;
            PayerMembNomineeBO objNomineeBO = null;
            
            try
            {
                objNomineeBO = new PayerMembNomineeBO();
                objMemberBAL = new MemberBAL();
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                string name = "";
                string relation = "";
                string age = "";
                string idcard = "";
                string phone = "";
                string address = "";
                string guardian = "";
                string addstr = TxtAddress.Text.Trim();
                if (addstr.Length > 100)
                {
                    addstr = addstr.Substring(0, 100);
                }

                int cnt = GVNominees.Rows.Count;
                string nominee = TxtName.Text.Trim();

                if (cnt > 0)
                {
                    if (BtnSaveUpdate.Text == "Save")
                    {
                        msg = "Nominee " + nominee + " has been added !!";

                        for (int i = 0; i < cnt; i++)
                        {
                            name = name + "|" + GVNominees.Rows[i].Cells[0].Text.Trim();
                            relation = relation + "|" + GVNominees.Rows[i].Cells[1].Text.Trim();
                            age = age + "|" + GVNominees.Rows[i].Cells[2].Text.Trim().Replace("&nbsp;", "");
                            idcard = idcard + "|" + GVNominees.Rows[i].Cells[3].Text.Trim();
                            phone = phone + "|" + GVNominees.Rows[i].Cells[4].Text.Trim().Replace("&nbsp;", "");
                            address = address + "|" + ((Label)GVNominees.Rows[i].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                            guardian = guardian + "|" + GVNominees.Rows[i].Cells[6].Text.Trim().Replace("&nbsp;", "");
                        }

                        name = name + "|" + TxtName.Text.Trim();
                        if (DdlRelation.SelectedIndex > 0)
                        {
                            relation = relation + "|" + DdlRelation.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            relation = relation + "|";
                        }
                        age = age + "|" + TxtAge.Text.Trim();
                        idcard = idcard + "|" + DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                        phone = phone + "|" + TxtPhone.Text.Trim();
                        address = address + "|" + addstr;
                        guardian = guardian + "|" + TxtGuardian.Text.Trim();
                    }
                    else
                    {
                        msg = "Nominee " + nominee + "'s details has been Updated !!";
                        int rowindex = GVNominees.SelectedIndex;

                        for (int j = 0; j < cnt; j++)
                        {
                            if (j != rowindex)
                            {
                                name = name + "|" + GVNominees.Rows[j].Cells[0].Text.Trim();
                                relation = relation + "|" + GVNominees.Rows[j].Cells[1].Text.Trim();
                                age = age + "|" + GVNominees.Rows[j].Cells[2].Text.Trim().Replace("&nbsp;", "");
                                idcard = idcard + "|" + GVNominees.Rows[j].Cells[3].Text.Trim();
                                phone = phone + "|" + GVNominees.Rows[j].Cells[4].Text.Trim().Replace("&nbsp;", "");
                                address = address + "|" + ((Label)GVNominees.Rows[j].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                                guardian = guardian + "|" + GVNominees.Rows[j].Cells[6].Text.Trim().Replace("&nbsp;", "");
                            }
                            else
                            {
                                name = name + "|" + TxtName.Text.Trim();
                                if (DdlRelation.SelectedIndex > 0)
                                {
                                    relation = relation + "|" + DdlRelation.SelectedItem.Text.Trim();
                                }
                                else
                                {
                                    relation = relation + "|";
                                }
                                age = age + "|" + TxtAge.Text.Trim();
                                idcard = idcard + "|" + DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                                phone = phone + "|" + TxtPhone.Text.Trim();
                                address = address + "|" + addstr;
                                guardian = guardian + "|" + TxtGuardian.Text.Trim();
                            }
                        }
                    }
                    name = name.Remove(0, 1);
                    relation = relation.Remove(0, 1);
                    age = age.Remove(0, 1);
                    idcard = idcard.Remove(0, 1);
                    phone = phone.Remove(0, 1);
                    address = address.Remove(0, 1);
                    guardian = guardian.Remove(0, 1);
                }
                else
                {
                    msg = "Nominee " + nominee + " has been added !!";

                    name = TxtName.Text.Trim();
                    if (DdlRelation.SelectedIndex > 0)
                    {
                        relation = DdlRelation.SelectedItem.Text.Trim();
                    }
                    else
                    {
                        relation = "";
                    }
                    age = TxtAge.Text.Trim();
                    idcard = DdlIdCard.SelectedItem.Text.Trim() + "-" + TxtIdCard.Text.Trim();
                    phone = TxtPhone.Text.Trim();
                    address = addstr;
                    guardian = TxtGuardian.Text.Trim();
                }

                if (name.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (relation.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (age.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (idcard.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (phone.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (address.Length > 4000)
                {
                    fldsizecheck = false;
                }
                else if (guardian.Length > 4000)
                {
                    fldsizecheck = false;
                }

                if (fldsizecheck)
                {

                    objNomineeBO.MEMBERID = memberid;
                    objNomineeBO.NOMINEE = name;
                    objNomineeBO.NOM_RELATION = relation;
                    objNomineeBO.NOM_AGE = age;
                    objNomineeBO.NOM_IDCARD = idcard;
                    objNomineeBO.NOM_PHONE = phone;
                    objNomineeBO.NOM_ADDRESS = address;
                    objNomineeBO.NOM_GUARDIAN = guardian;
                    objMemberBAL.PayerNomineeDepentUpdate(objNomineeBO, flag);
                }
                else
                {
                    msg = "You cannot Add/Update any more Dependants !!";
                }

                LblMessage.Text = msg;
                ClearFields();
                FillNominees();
            }
            catch (HttpException ex)
            {
                LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
            }
            finally
            {
                objNomineeBO = null;
                objMemberBAL = null;
            }
        }
    }

    protected void GVNominees_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        int flag = 1;

        string name = "";
        string relation = "";
        string age = "";
        string idcard = "";
        string phone = "";
        string address = "";
        string guardian = "";

        int cnt = GVNominees.Rows.Count;
        string nominee = "";
        PayerMembNomineeBO objNomineeBO = null;
        try
        {
            objNomineeBO = new PayerMembNomineeBO();
            objMemberBAL = new MemberBAL();
            for (int j = 0; j < cnt; j++)
            {
                if (j != e.RowIndex)
                {
                    name = name + "|" + GVNominees.Rows[j].Cells[0].Text.Trim();
                    relation = relation + "|" + GVNominees.Rows[j].Cells[1].Text.Trim();
                    age = age + "|" + GVNominees.Rows[j].Cells[2].Text.Trim().Replace("&nbsp;", "");
                    idcard = idcard + "|" + GVNominees.Rows[j].Cells[3].Text.Trim();
                    phone = phone + "|" + GVNominees.Rows[j].Cells[4].Text.Trim().Replace("&nbsp;", "");
                    address = address + "|" + ((Label)GVNominees.Rows[j].FindControl("LblAddress")).Text.Replace("&nbsp;", "");
                    guardian = guardian + "|" + GVNominees.Rows[j].Cells[6].Text.Trim().Replace("&nbsp;", "");
                }
                else
                {
                    nominee = GVNominees.Rows[j].Cells[0].Text.Trim();
                }
            }
            if (name.Length > 2)
            {
                name = name.Remove(0, 1);
                relation = relation.Remove(0, 1);
                age = age.Remove(0, 1);
                idcard = idcard.Remove(0, 1);
                phone = phone.Remove(0, 1);
                address = address.Remove(0, 1);
                guardian = guardian.Remove(0, 1);
            }

        
            objNomineeBO.MEMBERID = memberid;
            objNomineeBO.NOMINEE = name;
            objNomineeBO.NOM_RELATION = relation;
            objNomineeBO.NOM_AGE = age;
            objNomineeBO.NOM_IDCARD = idcard;
            objNomineeBO.NOM_PHONE = phone;
            objNomineeBO.NOM_ADDRESS = address;
            objNomineeBO.NOM_GUARDIAN = guardian;
            objMemberBAL.PayerNomineeDepentUpdate(objNomineeBO, flag);

            LblMessage.Text = "Nominee " + nominee + " has been deleted !!";
            FillNominees();
            ClearFields();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception Ex)
        {
            LblMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + Ex.ToString();
        }
        finally
        {
            objNomineeBO = null;
            objMemberBAL = null;
        }
    }

    protected void GVNominees_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[8].Controls[0];
                string nominee = e.Row.Cells[0].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the nominee " + nominee + " ?');");
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }

    }

    protected void BtnClear_OnClick(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        BtnSaveUpdate.Text = "Save";
        TxtName.Text = "";
        DdlRelation.ClearSelection();
        TxtAge.Text = "";
        DdlIdCard.ClearSelection();
        TxtIdCard.Text = "";
        TxtPhone.Text = "";
        TxtAddress.Text = "";
        TxtGuardian.Text = "";
    }

    private bool FinalValidation()
    {
        try
        {
            long result = 0;

            if (TxtName.Text.Length < 3)
            {
                LblMessage.Text = "Please Enter Nominee Name !!";
                return false;
            }
            else if (DdlRelation.SelectedIndex < 1)
            {
                LblMessage.Text = "Please Select Nominee's Relation with Member !!";
                return false;
            }
            else if (TxtAge.Text.Trim().Length > 1)
            {
                if (!Int64.TryParse(TxtAge.Text.Trim(), out result))
                {
                    LblMessage.Text = "Please Enter Age in Numbers !!";
                    return false;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return true;
    }

    private void FillNominees()
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        
        DataTable dt = null;
        try
        {
            if (memberid != null)
            {
                objMemberBAL = new MemberBAL();
                if (memberid.Length > 2 && memberid.Length < 50)
                {
                    dt = new DataTable();
                    dt = objMemberBAL.FillNominee(memberid);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        string nominee = Convert.ToString(dr["NOMINEE"]);
                        string relation = Convert.ToString(dr["NOM_RELATION"]);
                        string age = Convert.ToString(dr["NOM_AGE"]);
                        string idcard = Convert.ToString(dr["NOM_IDCARD"]);
                        string phone = Convert.ToString(dr["NOM_PHONE"]);
                        string address = Convert.ToString(dr["NOM_ADDRESS"]);
                        string guardian = Convert.ToString(dr["NOM_GUARDIAN"]);

                        DataTable newdt = dt.Clone();
                        dr = null;

                        if (nominee.Contains("|"))
                        {
                            char[] ch = new char[] { '|' };
                            string[] nomineeArr = nominee.Split(ch);
                            string[] relationArr = relation.Split(ch);
                            string[] ageArr = age.Split(ch);
                            string[] idcardArr = idcard.Split(ch);
                            string[] phoneArr = phone.Split(ch);
                            string[] addressArr = address.Split(ch);
                            string[] guardianArr = guardian.Split(ch);
                            int cnt = nomineeArr.Length;

                            for (int i = 0; i < cnt; i++)
                            {
                                dr = newdt.NewRow();
                                dr["NOMINEE"] = Convert.ToString(nomineeArr[i]);
                                dr["NOM_RELATION"] = Convert.ToString(relationArr[i]);
                                dr["NOM_AGE"] = Convert.ToString(ageArr[i]);
                                dr["NOM_IDCARD"] = Convert.ToString(idcardArr[i]);
                                dr["NOM_PHONE"] = Convert.ToString(phoneArr[i]);
                                if (addressArr[i].Length > 100)
                                {
                                    addressArr[i] = addressArr[i].Substring(0, 100);
                                }
                                dr["ADDRESS"] = Convert.ToString(addressArr[i]);
                                if (addressArr[i].Length > 50)
                                {
                                    addressArr[i] = addressArr[i].Substring(0, 50);
                                }
                                dr["NOM_ADDRESS"] = Convert.ToString(addressArr[i]);
                                dr["NOM_GUARDIAN"] = Convert.ToString(guardianArr[i]);

                                newdt.Rows.Add(dr);
                            }
                        }
                        else if (nominee.Length > 2 && relation.Length > 2)
                        {
                            dr = newdt.NewRow();
                            dr["NOMINEE"] = nominee;
                            dr["NOM_RELATION"] = relation;
                            dr["NOM_AGE"] = age;
                            dr["NOM_IDCARD"] = idcard;
                            dr["NOM_PHONE"] = phone;
                            if (address.Length > 100)
                            {
                                address = address.Substring(0, 100);
                            }
                            dr["ADDRESS"] = address;
                            if (address.Length > 50)
                            {
                                address = address.Substring(0, 50);
                            }
                            dr["NOM_ADDRESS"] = address;
                            dr["NOM_GUARDIAN"] = guardian;

                            newdt.Rows.Add(dr);
                        }

                        GVNominees.DataSource = newdt;
                        GVNominees.DataBind();
                    }
                }
            }
        }
        finally
        {
            objMemberBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    #endregion
}
