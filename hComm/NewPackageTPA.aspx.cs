/*'**************************************************************************************************
'   File Name			: NewPackageTPA.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: New Package For TPA
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 09/05/2011           Rex                     Added 6 New Fields
' **************************************************************************************************/
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;

public partial class hComm_NewPackage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackageBAL objPackageBAL = null;
    HospitalBillPackageTPABO objHospitalBillPackageTPABO = new HospitalBillPackageTPABO();
    RoomTypeMasterBAL objRoomType = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                LblMessage.Text = "";
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    txtCorporate.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    txtTpa.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    txtInsurComp.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtTotalCharge.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtTotalCharge.Attributes.Add("OnPaste", "javascript:return false;");

                    HidEntityCode.Value = Convert.ToString(Session["entitycode"]).Trim();
                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());
                    DdlPkgPriority.Items.AddRange(objHelperBAL.GetPackagePriority());
                    DdlEmpStatus.Items.AddRange(objHelperBAL.GetEmploymentStatus());
                    RoomTypeDetails();

                    GetBillPackage();

                    DdlEmpGrade.Items.Insert(0, "Select Employment Grade");
                    DdlEmpGrade.Items[0].Value = "0";

                    if (Request.QueryString["pkgtpaId"] != null)
                    {
                        string pkgId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
                        if (pkgId.Length > 2 && pkgId.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(pkgId))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "alert(Invalid Bill Package ID !!');window.close();", true);
                            }
                            else
                            {
                                string userrole = Convert.ToString(Session["userrole"]).Trim();
                                if (userrole.Contains("Group") || userrole.Contains("Region") || userrole.Contains("Zone"))
                                {
                                    BtnNewPackage.Visible = false;
                                    GVPkgItem.Columns[4].Visible = false;
                                }
                                else
                                {
                                    //Tab_Items.Visible = true;
                                    if (userrole.Contains("Admin") || userrole.Contains("Package") || userrole.Contains("Power") || userrole.Contains("Finance"))
                                    {
                                        BtnActive.Visible = true;
                                    }
                                    else
                                    {
                                        BtnNewPackage.Visible = false;
                                        GVPkgItem.Columns[4].Visible = false;
                                    }
                                }
                                FillPackageData();
                                FillPackageItemData();
                                FillGVPkgTPAPackageData();
                                DdlPackage.Enabled = false;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "alert(Invalid Bill Package ID !!');window.close();", true);
                        }
                    }
                    else
                    {
                        GVPkgItem.Columns[4].Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objHelperBAL = null;
        }
    }

    protected void BtnNewPackage_OnClick(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        bool emailSend = false;
        string msg = "";
        try
        {
            if (FinalPackageValidate())
            {
                string pkgId = DdlPackage.SelectedValue.Trim();
                string tpaid = "";
                string corpid = "";
                string pkgtpaId = null;
                if (Request.QueryString["pkgtpaId"] != null)
                {
                    pkgtpaId = Request.QueryString["pkgtpaId"].Trim();
                }
                tpaid = HidTpaCode.Value.Trim();

                corpid = hidCorporate.Value.Trim();
                string opType = "";
                if (BtnNewPackage.Text.Trim().Equals("Add New TPA Package Rate"))
                {
                    opType = "save";
                }
                else
                {
                    opType = "update";
                }
                string todate = "";
                string fromdate = "";
                if (txtFromDate.Value.Length == 10)
                {
                    fromdate = txtFromDate.Value.ToString().Trim();
                }
                if (txtToDate.Value.Length == 10)
                {
                    todate = txtToDate.Value.ToString().Trim();
                }
                string histFlag = "";
                if (HidTPA.Value.Equals(tpaid) && hidCorporate.Value.Equals(corpid) && HidFromDate.Value.Equals(fromdate) && HidToDate.Value.Equals(todate))
                {
                    histFlag = "U";
                }
                else
                {
                    histFlag = "I";
                    if (pkgtpaId != "")
                    {
                        if ((HidFromDate.Value != fromdate && HidToDate.Value == todate) || (HidFromDate.Value == fromdate && HidToDate.Value != todate))
                            histFlag = "U";
                    }
                }
                int cnt = GVPkgItem.Rows.Count;
                string itemcode = "";
                string itemchg = "";
                if (cnt > 0)
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        itemcode += Convert.ToString(GVPkgItem.DataKeys[i].Value) + "|";
                        itemchg += ((TextBox)GVPkgItem.Rows[i].Cells[4].FindControl("TxtItemCharge")).Text.Trim() + "|";
                    }
                }
                objPackageBAL = new PackageBAL();
                objHospitalBillPackageTPABO.CORPID = corpid;
                objHospitalBillPackageTPABO.TPAID = tpaid;
                objHospitalBillPackageTPABO.SDATE = fromdate;
                objHospitalBillPackageTPABO.EDATE = todate;
                objHospitalBillPackageTPABO.EMPLOYMENTGRADE = DdlEmpGrade.SelectedItem.Text;
                objHospitalBillPackageTPABO.TOTALCHARGE = Convert.ToDouble(TxtTotalCharge.Text);
                objHospitalBillPackageTPABO.EN_DIS_BY = Convert.ToString(Session["userid"]);
                objHospitalBillPackageTPABO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                objHospitalBillPackageTPABO.EMPLOYMENTSTATUS = "Y";
                objHospitalBillPackageTPABO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                objHospitalBillPackageTPABO.INSCOMP_CODE = HidInsCode.Value.Trim();
                objHospitalBillPackageTPABO.PACKAGEID = DdlPackage.SelectedValue.Trim();
                objHospitalBillPackageTPABO.PACKAGEPRIORITY = DdlPkgPriority.SelectedItem.Text;
                objHospitalBillPackageTPABO.PKGTPAID = pkgtpaId;
                objHospitalBillPackageTPABO.RELATION = DdlRelation.SelectedItem.Text;
                objPackageBAL.HCOMM_BILLPACKAGEMANAGE(objHospitalBillPackageTPABO, opType, cnt, histFlag, itemcode, itemchg, HidInsCode.Value.Trim(), DdlPkgPriority.SelectedIndex, DdlEmpStatus.SelectedIndex, DdlEmpGrade.SelectedIndex, DdlRelation.SelectedIndex);
                emailSend = true;
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (emailSend)
            {
                objPackageBAL = null;
                msg = "Bill Package " + DdlPackage.SelectedItem.Text.Trim() + " For " + txtTpa.Text.Trim() + " For " + txtCorporate.Text.Trim();
                if (BtnNewPackage.Text.Trim().Equals("Add New TPA Package Rate"))
                {
                    BtnNewPackage.Text = "Update Package";
                    msg = msg + " has been Created !!";
                }
                else
                {
                    msg = msg + " has been Updated !!";

                }
                Session["msg"] = msg;
                Response.Redirect("BillingPackageTPA.aspx");
            }
        }
    }

    protected void OnSelectedIndexChanged_DdlPackage(object sender, EventArgs e)
    {
        try
        {
            if (DdlPackage.Enabled = true)
            {
                FillPackageItemData();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        bool emailSend = false;
        string status = "";
        objPackageBAL = new PackageBAL();
        try
        {
            string pkgtpaId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
           
            if (BtnActive.Text.Trim().Equals("Activate"))
            {
                status = "Y";
            }
            else
            {
                status = "N";
            }
            objPackageBAL.EnableBillPackage(status, TxtEnableRem.Text.Trim(), Convert.ToString(Session["userid"]).Trim(), pkgtpaId, Convert.ToString(Session["entitycode"]).Trim());
            emailSend = true;
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objPackageBAL = null;
            if (emailSend)
            {
                if (BtnActive.Text.Trim().Equals("Activate"))
                {
                    Lblmsg.Text = "Package " + DdlPackage.SelectedItem.Text.Trim() + " has been Activated !!";
                    BtnActive.Text = "De-Activate";
                }
                else
                {
                    Lblmsg.Text = "Package " + DdlPackage.SelectedItem.Text.Trim() + " has been De-Activated !!";
                    BtnActive.Text = "Activate";
                }
                
                ModalPopupExtender2.Hide();
                TxtEnableRem.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
            }
        }
    }

    protected void GVPkgItem_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                TextBox tb1 = (TextBox)e.Row.FindControl("TxtItemCharge");
                tb1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                tb1.Attributes.Add("OnPaste", "javascript:return DigitValidate(event);");

                LinkButton Lb = (LinkButton)e.Row.Cells[4].Controls[0];
                int index = e.Row.RowIndex + 1;
                Lb.Attributes.Add("OnClick", "javascript:return UpdateValidate1(" + index + ");");
            }
            catch (HttpException ex)
            {
                LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            }
        }
    }

    protected void GVPkgItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        bool emailSend = false;
        try
        {
            string entityCode = "";
            string pkgtpaId = "";
            string itemamt = "";
            string itemid = "";
            string userrole = "";
            string amt = ((TextBox)GVPkgItem.SelectedRow.FindControl("TxtItemCharge")).Text.Trim();
            if (amt.Length > 0)
            {
                itemamt = amt;
            }
            pkgtpaId = Request.QueryString["pkgtpaId"].Trim();
            entityCode = Convert.ToString(Session["entitycode"]);
            itemid = Convert.ToString(GVPkgItem.SelectedDataKey.Values[0]).Trim();
            userrole = Convert.ToString(Session["userrole"]).Trim();

            objPackageBAL.UpdatePackageItemCharge(itemamt, userrole, itemid, pkgtpaId, entityCode);
            emailSend = true;
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objPackageBAL = null;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
            if (emailSend)
            {
                string itmname = Convert.ToString(GVPkgItem.SelectedDataKey.Values[1]).Trim();
                LblMessage.Text = "Item Charges For The Package Item " + itmname + " Has Benn Updated !!";
            }
        }
    }

    protected void LBPkg_OnCommand(object sender, CommandEventArgs e)
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            string hid = "";
            string sql = "";
            string entityCode = Convert.ToString(Session["entitycode"]);
            string pkgtpaId = "";
            string pkgname = "";
            if (Request.QueryString["pkgtpaId"] != null)
            {
                pkgtpaId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
            }
            if (e.CommandArgument.ToString().Trim().Length > 0)
            {
                hid = e.CommandArgument.ToString();
            }
            dt = objPackageBAL.GetPackageItemCharges(pkgtpaId, entityCode, hid);
            GVPopUp.DataSource = dt;
            GVPopUp.DataBind();

            if (dt.Rows.Count > 0)
            {
                DataRow pkgDr = dt.Rows[0];
                pkgname = Convert.ToString(pkgDr["PACKAGENAME"]);
                LblPopup.Text = "Items Charges For The Package " + pkgname + " For History " + hid + " !!";
                ModalPopupExtender5.Show();
            }
            else
            {
                LblPopup.Text = "There Exists No Item Charges For The Package " + pkgname + " For History " + hid + " !!";
                ModalPopupExtender5.Show();
            }
            
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }

    }

    protected void txtCorporate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (hidCorporate.Value.Trim().Length > 1)
            {
                FillEmployeeGrade(hidCorporate.Value.Trim());
            }
            UpdatePanel2.Update();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void FillPackageData()
    {
        DataTable dt = null;
        string entityCode = Convert.ToString(Session["entitycode"]).Trim();
        string pkgtpaId = Convert.ToString(Request.QueryString["pkgtpaId"]).Trim();
        objPackageBAL = new PackageBAL();
        try
        {
            if (pkgtpaId.Length > 2)
            {
                dt = objPackageBAL.FillPackageData(pkgtpaId,entityCode);
                if (dt.Rows.Count > 0)
                {
                    DataRow pkgDr = dt.Rows[0];
                    string pkgid = Convert.ToString(pkgDr["PACKAGEID"]);
                    if (DdlPackage.Items.FindByValue(pkgid) != null)
                    {
                        DdlPackage.Items.FindByValue(pkgid).Selected = true;
                        HidPkg.Value = pkgid;
                    }
                    else
                    {
                        HidPkg.Value = "";
                    }
                    string tpaid = Convert.ToString(pkgDr["TPAID"]);
                    txtTpa.Text = Convert.ToString(pkgDr["TPANAME"]);
                    HidTpaCode.Value = tpaid;
                    HidTPA.Value = tpaid;
                  
                    string corpid = Convert.ToString(pkgDr["CORPID"]).Trim();
                    hidCorporate.Value = corpid;
                    HidCorp.Value = corpid;
                    txtCorporate.Text = Convert.ToString(pkgDr["CORPNAME"]);
                    if (corpid.Length > 1)
                    FillEmployeeGrade(hidCorporate.Value.Trim());

                    txtInsurComp.Text = Convert.ToString(pkgDr["INSCOMPNAME"]);
                    HidInsCode.Value = Convert.ToString(pkgDr["INSCOMP_CODE"]);
                    Hidcompcode1.Value = Convert.ToString(pkgDr["INSCOMP_CODE"]);

                    if (DdlPkgPriority.Items.FindByText(Convert.ToString(pkgDr["PACKAGEPRIORITY"])) != null)
                        DdlPkgPriority.Items.FindByText(Convert.ToString(pkgDr["PACKAGEPRIORITY"])).Selected = true;
                    if (DdlEmpStatus.Items.FindByText(Convert.ToString(pkgDr["EMPLOYMENTSTATUS"])) != null)
                        DdlEmpStatus.Items.FindByText(Convert.ToString(pkgDr["EMPLOYMENTSTATUS"])).Selected = true;
                    if (DdlEmpGrade.Items.FindByText(Convert.ToString(pkgDr["EMPLOYMENTGRADE"])) != null)
                        DdlEmpGrade.Items.FindByText(Convert.ToString(pkgDr["EMPLOYMENTGRADE"])).Selected = true;
                    if (DdlRoomType.Items.FindByText(Convert.ToString(pkgDr["ROOMTYPE"])) != null)
                    {
                        DdlRoomType.Items.FindByText(Convert.ToString(pkgDr["ROOMTYPE"])).Selected = true;
                        Hidroomtype.Value = Convert.ToString(pkgDr["ROOMTYPE"]);
                    }
                    if (DdlRelation.Items.FindByText(Convert.ToString(pkgDr["RELATION"])) != null)
                        DdlRelation.Items.FindByText(Convert.ToString(pkgDr["RELATION"])).Selected = true;

                    TxtTotalCharge.Text = Convert.ToString(pkgDr["TOTALCHARGE"]);
                    string fromdat = txtFromDate.Value = Convert.ToString(pkgDr["SDATE"]);
                    if (txtFromDate.Value.Length == 10)
                    {
                        txtFromDate.Value = Convert.ToString(pkgDr["SDATE"]);
                        HidFromDate.Value = fromdat;
                    }
                    else
                    {
                        HidFromDate.Value = "";
                    }
                    string todat = txtToDate.Value = Convert.ToString(pkgDr["EDATE"]);
                    if (txtToDate.Value.Length == 10)
                    {
                        txtToDate.Value = Convert.ToString(pkgDr["EDATE"]);
                        HidToDate.Value = todat;
                    }
                    else
                    {
                        HidToDate.Value = "";
                    }

                    BtnNewPackage.Text = "Update TPA Package Rate";

                    if (Convert.ToString(pkgDr["STATUS"]).Equals("N"))
                    {
                        BtnActive.Text = "Activate";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void FillPackageItemData()
    {
        DataTable dt = null;
        string pkgtpaId = "";
        objPackageBAL = new PackageBAL();
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string pkgId = "";
            if (DdlPackage.SelectedIndex > 0)
            {
                pkgId = DdlPackage.SelectedValue.Trim();
            }
            pkgtpaId = Request.QueryString["pkgtpaId"];
            dt = new DataTable();
            dt = objPackageBAL.FillPackageItemData(pkgId, pkgtpaId, entityCode);
            GVPkgItem.DataSource = dt;
            GVPkgItem.DataBind();
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow pkgdr = dt.Rows[0];
                    TxtTotalCharge.Text = Convert.ToString(pkgdr["TOTALCHARGE"]).Trim();
                }
                double totalChage = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i].ItemArray.GetValue(2) != DBNull.Value)
                    {
                        totalChage += Convert.ToDouble(dt.Rows[i].ItemArray.GetValue(2));
                    }
                }
                LblMessage.Text += "<br />The Sum of Package Item Charges: " + totalChage.ToString();
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillGVPkgTPAPackageData()
    {
        DataTable dt = null;
        string entityCode = "";
        string pkgtpaId = "";
        string sql = "";
        objPackageBAL = new PackageBAL();
        try
        {
            pkgtpaId = Request.QueryString["pkgtpaId"].Trim();
            entityCode = Convert.ToString(Session["entitycode"]);
            if (pkgtpaId != null)
            {
                dt = objPackageBAL.FillGVPkgTPAPackageData(pkgtpaId, entityCode);
                GVPkgTPA.DataSource = dt;
                GVPkgTPA.DataBind();
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private void GetBillPackage()
    {
        DataTable dt = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string status = "Y";
        objPackageBAL = new PackageBAL();
        try
        {
            dt = objPackageBAL.GetBillPackage(entitycode, status);
            
            DdlPackage.DataSource = dt;
            DdlPackage.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlPackage.DataTextField = Convert.ToString(dt.Columns[1]);
            DdlPackage.DataBind();  
            DdlPackage.Items.Insert(0, "Select Bill Package");
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    private bool FinalPackageValidate()
    {
        try
        {
            if (ExistingPkgTPA())
            {
                long fees;
                if (DdlPackage.SelectedIndex < 1)
                {
                    Lblmsg.Text = "Please Select Package Name !!";
                    return false;
                }
                else if (HidTpaCode.Value.Trim().Length < 1 && hidCorporate.Value.Trim().Length < 1)
                {
                    Lblmsg.Text = "Please Select Payer/TPA OR Corporate !!";
                    return false;
                }
                if (DdlRoomType.SelectedIndex < 1)
                {
                    Lblmsg.Text = "Please Select Room Type !!";
                    return false;
                }
                if (TxtTotalCharge.Text.Trim().Length < 1)
                {
                    Lblmsg.Text = "Please Enter Total Package Charges !!";
                    return false;
                }
                else if (!Int64.TryParse(TxtTotalCharge.Text.Trim(), out fees))
                {
                    Lblmsg.Text = "Please Enter Valid Total Package Charges [ in Number ] !!";
                    return false;
                }

                CultureInfo cul = new CultureInfo("ru-RU"); //date validation >
                DateTime dt;
                if (txtFromDate.Value.Trim().Length < 1)
                {
                    Lblmsg.Text = "Please Enter From Date !!";
                    return false;
                }
                else if (!DateTime.TryParse(txtFromDate.Value.Trim(), cul, DateTimeStyles.None, out dt))
                {
                    Lblmsg.Text = "Please Enter Valid From Date  [ DD/MM/YYYY ] !!";
                    return false;
                }
                else if (txtToDate.Value.Trim().Length < 1)
                {
                    Lblmsg.Text = "Please Enter To Date !!";
                    return false;
                }
                else if (!DateTime.TryParse(txtToDate.Value.Trim(), cul, DateTimeStyles.None, out dt))
                {
                    Lblmsg.Text = "Please Enter Valid To Date [ DD/MM/YYYY ] !!";
                    return false;
                }

                string sDate = txtFromDate.Value.Trim();
                string eDate = txtToDate.Value.Trim();

                DateTime SDate = Convert.ToDateTime(sDate, cul);
                DateTime EDate = Convert.ToDateTime(eDate, cul);
                if (SDate > EDate)
                {
                    Lblmsg.Text = "To Date should be greater than or equal to From Date ";
                }

                return true;
            }
            else
            {
                string pkgnam = DdlPackage.SelectedItem.Text.Trim();
                Lblmsg.Text = "Package " + pkgnam + " With The Chosen combination Already Exists !!";
                return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }


    private bool ExistingPkgTPA()
    {
        objPackageBAL = new PackageBAL();
        try
        {
            bool flag = true;
            bool dbCheck = true;
            string tpa = "";
            string corp = "";
            string todate = "";
            string fromdate = "";
            if (BtnNewPackage.Text.Trim().Equals("Update TPA Package Rate"))
            {
                if (HidTpaCode.Value.Trim().Length > 0)
                {
                    tpa = HidTpaCode.Value.Trim();
                }

                if (hidCorporate.Value.Trim().Length > 0)
                {
                    corp = hidCorporate.Value.Trim();
                }

                if (txtFromDate.Value.Length == 10)
                {
                    fromdate = txtFromDate.Value.ToString().Trim();
                }
                if (txtToDate.Value.Length == 10)
                {
                    todate = txtToDate.Value.ToString().Trim();
                }
                if (HidPkg.Value.Equals(DdlPackage.SelectedValue) && Hidcompcode1.Value.Equals(HidInsCode.Value) && Hidroomtype.Value.Equals(DdlRoomType.SelectedItem.Text) && HidTPA.Value.Equals(tpa) && hidCorporate.Value.Equals(corp) && HidFromDate.Value.Equals(fromdate) && HidToDate.Value.Equals(todate))
                {
                    dbCheck = false;
                }
            }

            if (dbCheck)
            {
                DataTable dt = null;
                try
                {
                    string sql = "";
                    string conditionQry = "";
                    objHospitalBillPackageTPABO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                    objHospitalBillPackageTPABO.PACKAGEID = DdlPackage.SelectedValue.Trim();
                    if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                    {
                        objHospitalBillPackageTPABO.SDATE = txtFromDate.Value;
                        objHospitalBillPackageTPABO.EDATE = txtToDate.Value;
                    }
                    if (HidTpaCode.Value.Trim().Length > 0)
                    {
                        objHospitalBillPackageTPABO.TPAID = HidTpaCode.Value.Trim();
                    }
                    if (hidCorporate.Value.Trim().Length > 0)
                    {
                        objHospitalBillPackageTPABO.CORPID = hidCorporate.Value.Trim();
                    }
                    if (HidInsCode.Value.Trim().Length > 0)
                    {
                        objHospitalBillPackageTPABO.INSCOMP_CODE = HidInsCode.Value.Trim();
                    }
                    if (DdlRoomType.SelectedIndex > 0)
                    {
                        objHospitalBillPackageTPABO.ROOMTYPE = DdlRoomType.SelectedItem.Text.Trim();
                    }
                    if (HidPkg.Value.Equals(DdlPackage.SelectedValue) && HidTPA.Value.Equals(tpa) && Hidcompcode1.Value.Equals(HidInsCode.Value) && Hidroomtype.Value.Equals(DdlRoomType.SelectedItem.Text) && hidCorporate.Value.Equals(corp) && (HidFromDate.Value != fromdate || HidToDate.Value != todate))
                    {
                        if ((HidFromDate.Value != fromdate && HidToDate.Value == todate) || (HidFromDate.Value == fromdate && HidToDate.Value != todate))
                            objHospitalBillPackageTPABO.ENTRYBY = Convert.ToString(Session["userid"]);
                    }
                    dt = new DataTable();
                    int hidTpaCodeLength = HidTpaCode.Value.Trim().Length;
                    int hidCorporateLength = hidCorporate.Value.Trim().Length;
                    int HidInsCodeLength = HidInsCode.Value.Trim().Length;
                    int iRoomType = DdlRoomType.SelectedIndex;
                    string Package = DdlPackage.SelectedValue;
                    int SDateLength = txtFromDate.Value.Length;
                    int TDateLength = txtToDate.Value.Length;
                    string hidPkg = HidPkg.Value.Trim();
                    string hidTPA = HidTPA.Value;
                    tpa = HidTpaCode.Value.Trim();
                    string hidcompcode1 = Hidcompcode1.Value;
                    string hidroomtype = Hidroomtype.Value;
                    string RoomType = DdlRoomType.SelectedItem.Text;
                    string hidTpaCode = HidTpaCode.Value;
                    string HidCorporate = hidCorporate.Value;
                    string hidFromDate = HidFromDate.Value;
                    string hidToDate = HidToDate.Value;
                    string FromDate = txtFromDate.Value.ToString().Trim();
                    string ToDate = txtToDate.Value.ToString().Trim();
                    string hidInsCode = HidInsCode.Value;
                    dt = objPackageBAL.ExistingPkgTPA(objHospitalBillPackageTPABO, hidTpaCodeLength, hidCorporate.Value.Trim().Length, HidInsCode.Value.Trim().Length, DdlRoomType.SelectedIndex, DdlPackage.SelectedValue, txtFromDate.Value.Length, txtToDate.Value.Length, HidPkg.Value, HidTPA.Value, HidTpaCode.Value.Trim(), Hidcompcode1.Value, Hidroomtype.Value, DdlRoomType.SelectedItem.Text, HidTpaCode.Value, hidCorporate.Value, HidFromDate.Value, HidToDate.Value, txtFromDate.Value.ToString().Trim(), txtToDate.Value.ToString().Trim(), HidInsCode.Value);
                    if (dt.Rows.Count > 0)
                    {
                        flag = false;
                    }
                }
                catch (Exception ex)
                {
                    LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
                }
                finally
                {
                    objPackageBAL = null;
                    if (dt != null)
                    {
                        dt.Dispose();
                    }
                }
            }
            return flag;
        }
        catch (Exception ex)
        {
            return false;
        }
    }


    private void RoomTypeDetails()
    {
        DataTable dt = null;
        objRoomType = new RoomTypeMasterBAL();
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entityCode + "_RoomtypeMaster";
            if (Cache[Cachekey] == null)
            {
                objRoomType.CreateRoomTypeMasterCache(entityCode);
            }
            dt = (DataTable)Cache[Cachekey];

            if (dt != null)
            {
                DdlRoomType.DataSource = dt;
                DdlRoomType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlRoomType.DataTextField = Convert.ToString(dt.Columns[0]);
                DdlRoomType.DataBind();
            }
            DdlRoomType.Items.Insert(0, "Select Room Type");
            DdlRoomType.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objRoomType = null;
            if (dt != null)
                dt.Dispose();
        }
        
    }

    private void FillEmployeeGrade(string CORPID)
    {
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            dt = new DataTable();
            dt = objPackageBAL.FillEmployeeGrade(CORPID);
            if (dt.Rows.Count > 1)
            {
                DdlEmpGrade.DataSource = dt;
                DdlEmpGrade.DataValueField = Convert.ToString(dt.Columns[0]); 
                DdlEmpGrade.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlEmpGrade.DataBind();
                DdlEmpGrade.Items.Insert(0, "Select Employment Grade");
            }
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    #endregion
}