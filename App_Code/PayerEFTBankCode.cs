using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.IO;
using System.Text;
using Microsoft.Office.Core;
using System.Net;
public class PayerEFTBankCode
{
    #region CONSTRUCTOR
    public PayerEFTBankCode()
    {
    }
    #endregion

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    //OracleConnection conn1 = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    string IOBCode = "F_18590";
    string LVBCode = "F_13802";
    string axiscode = "AXIS001";
    string TCMBank = "F_15343";
    string TCMBank1 = "F_22284";
    PayerEFTFileBO ObjEFTFileBo = new PayerEFTFileBO();
    EPaymentBAL ObjEPaymentBAL = new EPaymentBAL();
    //EPaymentBAL ObjEPaymentBAL1 = new EPaymentBAL();
    PayerBankAccountBAL objPayerBankAccountBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 19-04-2016 - file upload download
    #endregion

    #region PUBLIC METHODS
    #region Cassless payment
public string[] EFTCreation_KMB(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string webform, string Userid, string TpaEmail, string h2hmapping, out string message)
    {
        string[] attactFilesArr = null;
        try
        {
            HttpRequest currentRequest = HttpContext.Current.Request;
            string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (ipAddress == null || ipAddress.ToLower() == "unknown")
                ipAddress = currentRequest.ServerVariables["REMOTE_ADDR"];

            if (payer_bankcode.Equals(TCMBank1) || payer_bankcode.Equals(TCMBank))
            {
                attactFilesArr = CPTextEFTCreationTCMBank_KMB(entryType, reqType, reqEFTFILEID, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, h2hmapping, ipAddress, out message);
            }
            else
            {
                attactFilesArr = CPExcelEFTCreation_KMB(entryType, reqType, reqEFTFILEID, EftdDt, EftEntryCnt, payeraccno, payerbank, Userid, ipAddress, out message);
            }
        }
        finally
        { }
        return attactFilesArr;
    }

    public string[] EFTCreation(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string webform, string Userid, string TpaEmail, string h2hmapping, out string message)
    {
        string[] attactFilesArr = null;
        try
        {
            HttpRequest currentRequest = HttpContext.Current.Request;
            string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (ipAddress == null || ipAddress.ToLower() == "unknown")
                ipAddress = currentRequest.ServerVariables["REMOTE_ADDR"];

            if (payer_bankcode.Equals(TCMBank) || payer_bankcode.Equals(TCMBank1))
            {
                attactFilesArr = CPTextEFTCreationTCMBank(entryType, reqType, reqEFTFILEID, EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, h2hmapping, ipAddress, out message);
            }
            else
            {
                attactFilesArr = CPExcelEFTCreation(entryType, reqType, reqEFTFILEID, EftdDt, EftEntryCnt, payeraccno, payerbank, Userid, ipAddress, out message);
            }
        }
        finally
        { }
        return attactFilesArr;
    }

public string[] CPTextEFTCreationTCMBank_KMB(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, string h2hmapping, string ipAddress, out string message)
    {
        DataTable Dt1 = null;
        DataTable Dt = null;//nn
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        int actualCreatecnt = 0;//nn
        int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        int noofrecord = 1500;
        DataTable Extdt = null;
        DataTable Ftpdt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;//check with new var.
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    string bankcode = grow["bankcode"].ToString();                   
                    actualCreatecnt1++;
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt + actualCreatecnt1) / noofrecord));
            }
            if (actualCreatecnt + actualCreatecnt1 < 1)//need to change 
            {
                bool iscreated = true;
            }
            else
            {
                if (Convert.ToInt16(actualCreatecnt1) < Convert.ToInt16(noofrecord))
                {
                    #region variable
                    Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                    string RecordType = "";
                    string StrCountryCode = "";
                    string StrCityCode = "";
                    string StrPaymentCurrency = "";
                    if (Extdt.Rows.Count > 0)
                    {
                        RecordType = Extdt.Rows[0]["RecordType"].ToString();
                        StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                        StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                        StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                    }
                    string StrProcessingMode = "";
                    string StrProvBeneficiaryName = "";
                    string StrPaymentType = "";
                    string provider_branchcode = "";
                    int IOBcode_length = 4;//nn
                    string sep_eftfilefield = "|";//nn
                    double result = 0;
                    string appamt = "";
                    string appamt1 = "";
                    string refno = "";
                    string IFSC = "";
                    string accno = "";
                    string accname = "";
                    string eftrefid1 = "";//nn
                    string eftrefid2 = "";
                    string efttxtfileid = "";
                    string strFile1 = "";//nn
                    string strFile2 = "";
                    string accno1 = "";
                    string hospEmail = "";
                    string StrPaymentDate = "";
                    string StrHearder = "H";
                    string StrHearder1 = "P";
                    decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                    if (Daytime < Convert.ToDecimal("16"))
                    {
                        StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                    }
                    string StrProvBeneficiaryACNo = "";
                    string appamt2 = "";
                    //string message = "";
                    int filecount = 0;
                    int slno = 0;
                    int slno2 = 0;
                    string bankcode = "";
                    string accTypeId = string.Empty;
                    int createcount = 0;
                    int createcount1 = 0;
                    double totalamt1 = 0;
                    double totalamt2 = 0;
                    #endregion

                    Boolean isEFTCreated = true; //added by Nithya on 1/9/2014 - incomplete EFT ID

                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        string[] Arrayrefnos = new string[actualCreatecnt];//nn
                        string[] Arrayrefnos1 = new string[actualCreatecnt1];
                        bool isinternalfilecreated = false;
                        bool isexternalfilecreated = false;

                        string payer_branchcode = Payer_IFSCCODE;
                        if (payer_branchcode.Length > 3)
                        {
                            payer_branchcode = Payer_IFSCCODE.Substring(Payer_IFSCCODE.Length - IOBcode_length, IOBcode_length);
                        }
                        //eftrefid2 = genratesequence();
                        if (reqEFTFILEID.Length > 0)
                        {
                            eftrefid2 = reqEFTFILEID;
                            efttxtfileid = "RE_" + eftrefid2;
                        }
                        else
                        {
                            eftrefid2 = genratesequence();
                            efttxtfileid = entitycode + eftrefid2 + "EFT";
                        }

                        if (String.IsNullOrEmpty(eftrefid2)) //Added by Nithya on 17/9/2014 - incomplete EFT ID
                        {
                            isEFTCreated = false;
                            break;
                        }


                        DataTable dtBank = new DataTable();
                        dtBank.Columns.Add("PARENT_REFNO");
                        dtBank.Columns.Add("CASEREFNO");
                        dtBank.Columns.Add("HOSPCODE");
                        dtBank.Columns.Add("H2HMAPPING");
                        dtBank.Columns.Add("RECORDTYPE");
                        dtBank.Columns.Add("PAYMENTTYPE");
                        dtBank.Columns.Add("PROCESSINGMODE");
                        dtBank.Columns.Add("REFNO");
                        dtBank.Columns.Add("COUNTRYCODE");
                        dtBank.Columns.Add("CITYCODE");
                        dtBank.Columns.Add("PAYERACCNO");
                        dtBank.Columns.Add("PAYMENTDATE");
                        dtBank.Columns.Add("ACCNAME");
                        dtBank.Columns.Add("BANKCODE");
                        dtBank.Columns.Add("ACCTYPEID");
                        dtBank.Columns.Add("IFSC");
                        dtBank.Columns.Add("ACCNO");
                        dtBank.Columns.Add("PAYMENTCURRENCY");
                        dtBank.Columns.Add("APPAMT");
                        dtBank.Columns.Add("REFNO1");
                        dtBank.Columns.Add("HOSPEMAIL");
                        dtBank.Columns.Add("ACTUAL_REFNO");

                        foreach (DataRow grow1 in EftdDt.Rows)
                        {
                            appamt = grow1["NETPAYBLE"].ToString();
                            bankcode = grow1["bankcode"].ToString();
                            accTypeId = grow1["ACCTYPEID"].ToString();
                            provider_branchcode = grow1["IFSCCODE"].ToString().Trim();
                            if (provider_branchcode.Length > 3)
                            {
                                provider_branchcode = provider_branchcode.Substring(provider_branchcode.Length - IOBcode_length, IOBcode_length);
                            }
                            appamt1 = grow1["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                            appamt2 = grow1["NETPAYBLE"].ToString();
                            refno = grow1["REFNO"].ToString();
                            hospEmail = grow1["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();

                           
                            accno = grow1["ACCNO"].ToString().Trim();

                            accname = replacespecialchar(grow1["BENEFICIARY"].ToString());
                            accname = accname.PadRight(35).Substring(0, 35).Trim();
                            accno1 = grow1["ACCNO"].ToString();
                            

                            string refno_new = refno;

                            if (refno.Contains("_"))
                            {
                                refno = refno.Replace("_", "");
                            }

                            string refno1 = grow1["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                            if (bankcode.Equals(payer_bankcode))
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "ON";
                                StrPaymentType = "BT";
                            }
                            else
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "BA";
                                StrPaymentType = "ACH";
                            }
                            if (grow1["ACCNO"].ToString().Length > 3)
                            {
                                if (Double.TryParse(appamt, out result))
                                {
                                    slno2++;
                                    totalamt2 += result;
                                }
                                if (!isexternalfilecreated)
                                {
                                    double daysequence = 0;
                                    string daysequencestr = "";
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                
                                Arrayrefnos1[createcount1] = grow1["REFNO"].ToString();
                                createcount1++;

                                int i = ObjEPaymentBAL.RefnoCount(refno_new);
                                int hid = i + 2; 

                                DataRow drBank = dtBank.NewRow();
                                drBank["PARENT_REFNO"] = refno_new + "R" + hid; 
                                drBank["CASEREFNO"] = grow1["REFNO"].ToString();
                                drBank["HOSPCODE"] = grow1["HOSPCODE"].ToString();
                                drBank["H2HMAPPING"] = h2hmapping;
                                drBank["RECORDTYPE"] = RecordType;
                                drBank["PAYMENTTYPE"] = StrPaymentType;
                                drBank["PROCESSINGMODE"] = StrProcessingMode;
                                drBank["REFNO"] = refno;
                                drBank["COUNTRYCODE"] = StrCountryCode;
                                drBank["CITYCODE"] = StrCityCode;
                                drBank["PAYERACCNO"] = payeraccno;
                                drBank["PAYMENTDATE"] = StrPaymentDate;
                                //drBank["ACCNAME"] = accname;
                                drBank["ACCNAME"] = grow1["CreatedBy"].ToString();
                                drBank["BANKCODE"] = bankcode;
                                drBank["ACCTYPEID"] = accTypeId;
                                drBank["IFSC"] = IFSC;
                                drBank["ACCNO"] = accno1;
                                drBank["PAYMENTCURRENCY"] = StrPaymentCurrency;
                                drBank["APPAMT"] = appamt1;
                                drBank["REFNO1"] = refno1;
                                drBank["HOSPEMAIL"] = hospEmail;
                                drBank["ACTUAL_REFNO"] = refno_new;
                                dtBank.Rows.Add(drBank);
                            }
                        }
                        //}
                        int totalrow = slno + slno2;
                        double totalamount = totalamt1 + totalamt2;
                        
                        int count = 0;
                        attactFilesArr = new string[filecount];
                        
                        if (createcount > 0)
                        {
                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile1;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt1;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;                           
                           
                            ObjEPaymentBAL.CreateEftPayment_KMB(ObjEFTFileBo, Dt, ipAddress, entryType, reqType, dtBank);

                            attactFilesArr[j] = EFTFileLoc + strFile1;

                        }
                        if (createcount1 > 0)
                        {
                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile2;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt2;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;

                            ObjEPaymentBAL.CreateEftPayment_KMB(ObjEFTFileBo, Dt1, ipAddress, entryType, reqType, dtBank);

                            attactFilesArr[j] = EFTFileLoc + strFile2;

                        }
                    } // eft file loop
                    double totcount = createcount + createcount1;
                    double totamount3 = totalamt1 + totalamt2;
                    //message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();

                    //Added by Nithya on 17/9/2014 - incomplete EFT ID
                    if (isEFTCreated)
                        message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();
                    else
                        message = "Not able to create EFT. Please try after some time!!";
                }
                else
                {
                    message = "Please Select Max 500 Cases For EFT Creation !!";
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (Dt1 != null)
            {
                Dt1.Dispose();
            }
        }
        return attactFilesArr;
    }

    public string[] CPTextEFTCreationTCMBank(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, string h2hmapping, string ipAddress, out string message)
    {
        StreamWriter SW1 = null;//nn
        StreamWriter SW2 = null;
        DataTable Dt1 = null;
        DataTable Dt = null;//nn
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        int actualCreatecnt = 0;//nn
        int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        int noofrecord = 1500;
        DataTable Extdt = null;
        DataTable Ftpdt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;//check with new var.
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    string bankcode = grow["bankcode"].ToString();
                    //if (bankcode.Equals(payer_bankcode))
                    //{
                    //    actualCreatecnt++;
                    //}
                    //else
                    //{
                    actualCreatecnt1++;
                    // }
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt + actualCreatecnt1) / noofrecord));
            }
            if (actualCreatecnt + actualCreatecnt1 < 1)//need to change 
            {
                bool iscreated = true;
            }
            else
            {
                if (Convert.ToInt16(actualCreatecnt1) < Convert.ToInt16(noofrecord))
                {
                    #region variable
                    Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                    string RecordType = "";
                    string StrCountryCode = "";
                    string StrCityCode = "";
                    string StrPaymentCurrency = "";
                    if (Extdt.Rows.Count > 0)
                    {
                        RecordType = Extdt.Rows[0]["RecordType"].ToString();
                        StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                        StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                        StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                    }
                    string StrProcessingMode = "";
                    string StrProvBeneficiaryName = "";
                    string StrPaymentType = "";
                    string provider_branchcode = "";
                    int IOBcode_length = 4;//nn
                    string sep_eftfilefield = "|";//nn
                    double result = 0;
                    string appamt = "";
                    string appamt1 = "";
                    string refno = "";
                    string IFSC = "";
                    string accno = "";
                    string accname = "";
                    string eftrefid1 = "";//nn
                    string eftrefid2 = "";
                    string efttxtfileid = "";
                    string strFile1 = "";//nn
                    string strFile2 = "";
                    string accno1 = "";
                    string hospEmail = "";
                    string StrPaymentDate = "";
                    string StrHearder = "H";
                    string StrHearder1 = "P";
                    decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                    if (Daytime < Convert.ToDecimal("16"))
                    {
                        StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                    }
                    string StrProvBeneficiaryACNo = "";
                    string appamt2 = "";
                    //string message = "";
                    int filecount = 0;
                    int slno = 0;
                    int slno2 = 0;
                    string bankcode = "";
                    string accTypeId = string.Empty;
                    int createcount = 0;
                    int createcount1 = 0;
                    double totalamt1 = 0;
                    double totalamt2 = 0;
                    #endregion

                    Boolean isEFTCreated = true; //added by Nithya on 1/9/2014 - incomplete EFT ID

                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        string[] Arrayrefnos = new string[actualCreatecnt];//nn
                        string[] Arrayrefnos1 = new string[actualCreatecnt1];
                        bool isinternalfilecreated = false;
                        bool isexternalfilecreated = false;

                        string payer_branchcode = Payer_IFSCCODE;
                        if (payer_branchcode.Length > 3)
                        {
                            payer_branchcode = Payer_IFSCCODE.Substring(Payer_IFSCCODE.Length - IOBcode_length, IOBcode_length);
                        }
                        //eftrefid2 = genratesequence();
                        if (reqEFTFILEID.Length > 0)
                        {
                            eftrefid2 = reqEFTFILEID;
                            efttxtfileid = "RE_" + eftrefid2;
                        }
                        else
                        {
                            eftrefid2 = genratesequence();
                            efttxtfileid = entitycode + eftrefid2 + "EFT";
                        }

                        if (String.IsNullOrEmpty(eftrefid2)) //Added by Nithya on 17/9/2014 - incomplete EFT ID
                        {
                            isEFTCreated = false;
                            break;
                        }

                        //efttxtfileid = entitycode + eftrefid2 + "EFT";
                        strFile2 = efttxtfileid + ".csv";
                        SW2 = File.CreateText(EFTFileLoc + strFile2);


                        SW2.WriteLine("\"" + StrHearder + "\",\"" + StrHearder1 + "\"");  //add Header

                        DataTable dtBank = new DataTable();
                        dtBank.Columns.Add("PARENT_REFNO");
                        dtBank.Columns.Add("CASEREFNO");
                        dtBank.Columns.Add("HOSPCODE");
                        dtBank.Columns.Add("H2HMAPPING");
                        dtBank.Columns.Add("RECORDTYPE");
                        dtBank.Columns.Add("PAYMENTTYPE");
                        dtBank.Columns.Add("PROCESSINGMODE");
                        dtBank.Columns.Add("REFNO");
                        dtBank.Columns.Add("COUNTRYCODE");
                        dtBank.Columns.Add("CITYCODE");
                        dtBank.Columns.Add("PAYERACCNO");
                        dtBank.Columns.Add("PAYMENTDATE");
                        dtBank.Columns.Add("ACCNAME");
                        dtBank.Columns.Add("BANKCODE");
                        dtBank.Columns.Add("ACCTYPEID");
                        dtBank.Columns.Add("IFSC");
                        dtBank.Columns.Add("ACCNO");
                        dtBank.Columns.Add("PAYMENTCURRENCY");
                        dtBank.Columns.Add("APPAMT");
                        dtBank.Columns.Add("REFNO1");
                        dtBank.Columns.Add("HOSPEMAIL");
                        dtBank.Columns.Add("ACTUAL_REFNO");

                        foreach (DataRow grow1 in EftdDt.Rows)
                        {
                            appamt = grow1["NETPAYBLE"].ToString();
                            bankcode = grow1["bankcode"].ToString();
                            accTypeId = grow1["ACCTYPEID"].ToString();
                            provider_branchcode = grow1["IFSCCODE"].ToString().Trim();
                            if (provider_branchcode.Length > 3)
                            {
                                provider_branchcode = provider_branchcode.Substring(provider_branchcode.Length - IOBcode_length, IOBcode_length);
                            }
                            appamt1 = grow1["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                            appamt2 = grow1["NETPAYBLE"].ToString();
                            refno = grow1["REFNO"].ToString();
                            hospEmail = grow1["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();

                            //accno = grow1["ACCNO"].ToString().PadRight(IOBPAD_35).Substring(0, IOBPAD_35);
                            //Above line commented by SHiv on 2012-03-14 and added below line
                            accno = grow1["ACCNO"].ToString().Trim();

                            accname = replacespecialchar(grow1["BENEFICIARY"].ToString());
                            accname = accname.PadRight(35).Substring(0, 35).Trim();
                            accno1 = grow1["ACCNO"].ToString();
                            //All below lines commented by SHiv on 2012-03-14 
                            //if (accno1.Length > 15)
                            //{
                            //    accno1 = accno1.Substring(0, 15);
                            //}
                            //else if (accno1.Length < 15)
                            //{
                            //    accno1 = accno1.ToString().PadLeft(15, '0').Substring(0, 15);
                            //}
                            //All Above lines commented by SHiv on 2012-03-14 

                            string refno_new = refno;

                            if (refno.Contains("_"))
                            {
                                refno = refno.Replace("_", "");
                            }

                            string refno1 = grow1["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                            if (bankcode.Equals(payer_bankcode))
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "ON";
                                StrPaymentType = "BT";
                            }
                            else
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "BA";
                                StrPaymentType = "ACH";
                            }
                            if (grow1["ACCNO"].ToString().Length > 3)
                            {
                                if (Double.TryParse(appamt, out result))
                                {
                                    slno2++;
                                    totalamt2 += result;
                                }
                                if (!isexternalfilecreated)
                                {
                                    double daysequence = 0;
                                    string daysequencestr = "";
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                if (createcount1 == actualCreatecnt1 - 1)
                                {
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                else
                                {
                                    // SW2.WriteLine("\"" + RecordType + "\" , \"" + StrPaymentType + "\" , '" + StrProcessingMode + "' , '" + "" + "' , '" + StrCountryCode + "' , '" + StrCityCode + "' , '" + payer_bankcode + "' , '" + appamt1 + "' , '" + refno + "' , '" + IFSC + "' , '" + accno + "' , '" + accname);
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                Arrayrefnos1[createcount1] = grow1["REFNO"].ToString();
                                createcount1++;

                                DataRow drBank = dtBank.NewRow();
                                drBank["PARENT_REFNO"] = grow1["PARENT_REFNO"].ToString();
                                drBank["CASEREFNO"] = grow1["REFNO"].ToString();
                                drBank["HOSPCODE"] = grow1["HOSPCODE"].ToString();
                                drBank["H2HMAPPING"] = h2hmapping;
                                drBank["RECORDTYPE"] = RecordType;
                                drBank["PAYMENTTYPE"] = StrPaymentType;
                                drBank["PROCESSINGMODE"] = StrProcessingMode;
                                drBank["REFNO"] = refno;
                                drBank["COUNTRYCODE"] = StrCountryCode;
                                drBank["CITYCODE"] = StrCityCode;
                                drBank["PAYERACCNO"] = payeraccno;
                                drBank["PAYMENTDATE"] = StrPaymentDate;
                                drBank["ACCNAME"] = accname;
                                drBank["BANKCODE"] = bankcode;
                                drBank["ACCTYPEID"] = accTypeId;
                                //drBank["IFSC"] = IFSC;
                                drBank["IFSC"] = grow1["IFSCCODE"].ToString();
                                drBank["ACCNO"] = accno1;
                                drBank["PAYMENTCURRENCY"] = StrPaymentCurrency;
                                drBank["APPAMT"] = appamt1;
                                drBank["REFNO1"] = refno1;
                                drBank["HOSPEMAIL"] = hospEmail;
                                drBank["ACTUAL_REFNO"] = refno_new;
                                dtBank.Rows.Add(drBank);
                            }
                        }
                        //}
                        int totalrow = slno + slno2;
                        double totalamount = totalamt1 + totalamt2;
                        SW2.WriteLine("\"" + StrTotal + "\"," + totalrow + "," + totalamount + ".00");
                        int count = 0;
                        attactFilesArr = new string[filecount];
                        if (isinternalfilecreated)
                        {
                            SW1.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile1;
                            count++;
                        }
                        if (isexternalfilecreated)
                        {
                            SW2.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile2;
                            count++;
                        }
                        if (createcount > 0)
                        {

                            Dt = new DataTable();
                            Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                            DataRow Dr = null;

                            for (int i = 0; i < Arrayrefnos.Length; i++)
                            {
                                Dr = Dt.NewRow();
                                Dr[0] = Arrayrefnos[i];
                                Dt.Rows.Add(Dr);
                            }

                            Dt.AcceptChanges();

                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile1;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt1;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;
                            objPayerBankAccountBAL = new PayerBankAccountBAL();
                            //Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                           // string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                            //if (h2hmapping.Equals("1"))
                            //{
                            //    if (Ftpdt != null )
                            //    {
                            //        Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                            //        string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                            //        string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                            //        string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                            //        string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                            //        SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                            //    }
                            //    else
                            //    {
                            //        message = "Please Add Ftp Setting Information In Power User !!";
                            //    }
                            //}

                            //if (reqType != "recreate")
                            //{
                                ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt, ipAddress, entryType, reqType, dtBank);
                            //}

                            attactFilesArr[j] = EFTFileLoc + strFile1;

                        }
                        if (createcount1 > 0)
                        {

                            Dt1 = new DataTable();
                            Dt1.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                            DataRow Dr = null;

                            for (int i = 0; i < Arrayrefnos1.Length; i++)
                            {
                                Dr = Dt1.NewRow();
                                Dr[0] = Arrayrefnos1[i];
                                Dt1.Rows.Add(Dr);
                            }

                            Dt1.AcceptChanges();

                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile2;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt2;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;

                           // Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                           //// string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                           // if (h2hmapping.Equals("1") )
                           // {
                           //     if (Ftpdt.Rows.Count>0)
                           //     {
                           //         Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                           //         string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                           //         string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                           //         string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                           //         string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                           //         SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                           //     }
                           // }

                            //if (reqType != "recreate")
                            //{
                                ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt1, ipAddress, entryType, reqType, dtBank);
                            //}

                            attactFilesArr[j] = EFTFileLoc + strFile2;

                        }
                    } // eft file loop
                    double totcount = createcount + createcount1;
                    double totamount3 = totalamt1 + totalamt2;
                    //message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();

                    //Added by Nithya on 17/9/2014 - incomplete EFT ID
                    if (isEFTCreated)
                        message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();
                    else
                        message = "Not able to create EFT. Please try after some time!!";
                }
                else
                {
                    message = "Please Select Max 500 Cases For EFT Creation !!";
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (Dt1 != null)
            {
                Dt1.Dispose();
            }
        }
        return attactFilesArr;
    }

public string[] CPExcelEFTCreation_KMB(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, int EftEntryCnt, string payeraccno, string payerbank, string userid, string ipAddress, out string message)
    {
        //OracleConnection conn1 = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        OleDbCommand cmd = null;
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        int actualCreatecnt = 0;
        bool iscreated = true;
        int createcount = 0;
        double result = 0;
        string appamt = "";
        double totalamt = 0;
        message = "";
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    actualCreatecnt++;
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }

            string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
            if (actualCreatecnt < 1)
            {
                iscreated = true;
            }
            else
            {
                string strFile = "";
                // string message = "";
                int TotalCreateCount = 0;
                attactFilesArr = new string[noOfEftfiles];
                string eftrefid = "";

                Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID

                DataTable dtBank = new DataTable();
                dtBank.Columns.Add("PARENT_REFNO");
                dtBank.Columns.Add("CASEREFNO");
                dtBank.Columns.Add("HOSPCODE");
                dtBank.Columns.Add("H2HMAPPING");
                dtBank.Columns.Add("RECORDTYPE");
                dtBank.Columns.Add("PAYMENTTYPE");
                dtBank.Columns.Add("PROCESSINGMODE");
                dtBank.Columns.Add("REFNO");
                dtBank.Columns.Add("COUNTRYCODE");
                dtBank.Columns.Add("CITYCODE");
                dtBank.Columns.Add("PAYERACCNO");
                dtBank.Columns.Add("PAYMENTDATE");
                dtBank.Columns.Add("ACCNAME");
                dtBank.Columns.Add("BANKCODE");
                dtBank.Columns.Add("ACCTYPEID");
                dtBank.Columns.Add("IFSC");
                dtBank.Columns.Add("ACCNO");
                dtBank.Columns.Add("PAYMENTCURRENCY");
                dtBank.Columns.Add("APPAMT");
                dtBank.Columns.Add("REFNO1");
                dtBank.Columns.Add("HOSPEMAIL");
                dtBank.Columns.Add("ACTUAL_REFNO");

                for (int j = 0; j < noOfEftfiles; j++)
                {
                    //eftrefid = genratesequence();
                    if (reqEFTFILEID.Length > 0)
                    {
                        eftrefid = reqEFTFILEID;
                        eftrefid = "RE_" + eftrefid;
                    }
                    else
                    {
                        eftrefid = genratesequence();
                        eftrefid = entitycode + eftrefid + "EFT";
                    }

                    if (String.IsNullOrEmpty(eftrefid)) //Added by Nithya on 1/9/2014 - incomplete EFT ID
                    {
                        isEFTCreated = false;
                        break;
                    }

                    //eftrefid = entitycode + eftrefid + "EFT";
                    oXL = new Excel.Application();
                    //Create Sheet 3
                    oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TRANSACTIONS";
                    for (int i = 0; i < Sheet3Header.Length; i++)
                    {
                        oSheet.Cells[1, i + 1] = Sheet3Header[i];
                    }
                    //details 
                    string[] Arrayrefnos = new string[actualCreatecnt];


                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                    int rowcount = 2;

                    DataRow grow;
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                Arrayrefnos[createcount] = grow["REFNO"].ToString();
                                createcount++;
                                for (int i = 0; i < Sheet3Header.Length; i++)
                                {
                                    oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                }

                                rowcount++;
                                result = 0;
                                appamt = grow["NETPAYBLE"].ToString();
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;
                                }
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;

                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();

                    totalamt = Math.Round(totalamt);
                    //Create Sheet 2
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "SENDER_DETAILS";

                    oSheet.Cells[1, 1] = "REFERENCE_NO";
                    oSheet.Cells[1, 2] = "DAY";
                    oSheet.Cells[1, 3] = "MONTH";
                    oSheet.Cells[1, 4] = "YEAR";
                    oSheet.Cells[1, 5] = "ACCOUNT_NO";
                    oSheet.Cells[1, 6] = "TOTAL_COUNT";
                    oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                    oSheet.Cells[1, 8] = "FILE_STATUS";

                    oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                    oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                    oSheet.Cells[2, 1] = eftrefid;
                    oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                    oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                    oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                    oSheet.Cells[2, 5] = payeraccno;
                    oSheet.Cells[2, 6] = createcount.ToString();
                    oSheet.Cells[2, 7] = totalamt.ToString();
                    oSheet.Cells[2, 8] = "VALID";
                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oSheet.get_Range("A2", "Z2").Font.Size = 9;
                    oRng = oSheet.get_Range("A1", "Z1");
                    oRng.EntireColumn.AutoFit();

                    //Create Sheet 1
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";

                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);
                    string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                    int strlength = term_cond.Length;
                    shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                    strlength += term_cond.Length;
                    shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n\n TERMS & CONDITIONS";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                    term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    strFile = eftrefid + ".xls";
                    oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                    //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                    oSheet = null;
                    oWB.Close(null, null, null);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                    oWB = null;
                    oXL.Workbooks.Close();
                    oXL.Application.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                    oXL = null;

                    DataTable Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                    DataRow Dr = null;
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dt.Rows.Add(Dr);
                    }
                    Dt.AcceptChanges();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.EFTFile = strFile;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;
                    //if (reqType != "recreate")
                    //{
                    ObjEPaymentBAL.CreateEftPayment_KMB(ObjEFTFileBo, Dt, ipAddress, entryType, reqType, dtBank);
                    //}
                    attactFilesArr[j] = EFTFileLoc + strFile;

                } // eft file loop
                //message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();

                if (isEFTCreated)
                    message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();
                else
                    message = "Not able to create EFT. Please try after some time!!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }
        return attactFilesArr;
    }

    public string[] CPExcelEFTCreation(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, int EftEntryCnt, string payeraccno, string payerbank, string userid, string ipAddress, out string message)
    {
        //OracleConnection conn1 = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        OleDbCommand cmd = null;
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        int actualCreatecnt = 0;
        bool iscreated = true;
        int createcount = 0;
        double result = 0;
        string appamt = "";
        double totalamt = 0;
        message = "";
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    actualCreatecnt++;
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }

            string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
            if (actualCreatecnt < 1)
            {
                iscreated = true;
            }
            else
            {
                string strFile = "";
                // string message = "";
                int TotalCreateCount = 0;
                attactFilesArr = new string[noOfEftfiles];
                string eftrefid = "";

                Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID

                DataTable dtBank = new DataTable();
                dtBank.Columns.Add("PARENT_REFNO");
                dtBank.Columns.Add("CASEREFNO");
                dtBank.Columns.Add("HOSPCODE");
                dtBank.Columns.Add("H2HMAPPING");
                dtBank.Columns.Add("RECORDTYPE");
                dtBank.Columns.Add("PAYMENTTYPE");
                dtBank.Columns.Add("PROCESSINGMODE");
                dtBank.Columns.Add("REFNO");
                dtBank.Columns.Add("COUNTRYCODE");
                dtBank.Columns.Add("CITYCODE");
                dtBank.Columns.Add("PAYERACCNO");
                dtBank.Columns.Add("PAYMENTDATE");
                dtBank.Columns.Add("ACCNAME");
                dtBank.Columns.Add("BANKCODE");
                dtBank.Columns.Add("ACCTYPEID");
                dtBank.Columns.Add("IFSC");
                dtBank.Columns.Add("ACCNO");
                dtBank.Columns.Add("PAYMENTCURRENCY");
                dtBank.Columns.Add("APPAMT");
                dtBank.Columns.Add("REFNO1");
                dtBank.Columns.Add("HOSPEMAIL");
                dtBank.Columns.Add("ACTUAL_REFNO");

                for (int j = 0; j < noOfEftfiles; j++)
                {
                    //eftrefid = genratesequence();
                    if (reqEFTFILEID.Length > 0)
                    {
                        eftrefid = reqEFTFILEID;
                        eftrefid = "RE_" + eftrefid;
                    }
                    else
                    {
                        eftrefid = genratesequence();
                        eftrefid = entitycode + eftrefid + "EFT";
                    }

                    if (String.IsNullOrEmpty(eftrefid)) //Added by Nithya on 1/9/2014 - incomplete EFT ID
                    {
                        isEFTCreated = false;
                        break;
                    }
                    
                    //eftrefid = entitycode + eftrefid + "EFT";
                    oXL = new Excel.Application();
                    //Create Sheet 3
                    oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TRANSACTIONS";
                    for (int i = 0; i < Sheet3Header.Length; i++)
                    {
                        oSheet.Cells[1, i + 1] = Sheet3Header[i];
                    }
                    //details 
                    string[] Arrayrefnos = new string[actualCreatecnt];


                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                    int rowcount = 2;

                    DataRow grow;
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                Arrayrefnos[createcount] = grow["REFNO"].ToString();
                                createcount++;
                                for (int i = 0; i < Sheet3Header.Length; i++)
                                {
                                    oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                }

                                rowcount++;
                                result = 0;
                                appamt = grow["NETPAYBLE"].ToString();
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;
                                }
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;

                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();

                    totalamt = Math.Round(totalamt);
                    //Create Sheet 2
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "SENDER_DETAILS";

                    oSheet.Cells[1, 1] = "REFERENCE_NO";
                    oSheet.Cells[1, 2] = "DAY";
                    oSheet.Cells[1, 3] = "MONTH";
                    oSheet.Cells[1, 4] = "YEAR";
                    oSheet.Cells[1, 5] = "ACCOUNT_NO";
                    oSheet.Cells[1, 6] = "TOTAL_COUNT";
                    oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                    oSheet.Cells[1, 8] = "FILE_STATUS";

                    oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                    oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                    oSheet.Cells[2, 1] = eftrefid;
                    oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                    oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                    oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                    oSheet.Cells[2, 5] = payeraccno;
                    oSheet.Cells[2, 6] = createcount.ToString();
                    oSheet.Cells[2, 7] = totalamt.ToString();
                    oSheet.Cells[2, 8] = "VALID";
                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oSheet.get_Range("A2", "Z2").Font.Size = 9;
                    oRng = oSheet.get_Range("A1", "Z1");
                    oRng.EntireColumn.AutoFit();

                    //Create Sheet 1
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";

                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);
                    string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                    int strlength = term_cond.Length;
                    shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                    strlength += term_cond.Length;
                    shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n\n TERMS & CONDITIONS";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                    term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    strFile = eftrefid + ".xls";
                    oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                    //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                    oSheet = null;
                    oWB.Close(null, null, null);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                    oWB = null;
                    oXL.Workbooks.Close();
                    oXL.Application.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                    oXL = null;

                    DataTable Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                    DataRow Dr = null;
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dt.Rows.Add(Dr);
                    }
                    Dt.AcceptChanges();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.EFTFile = strFile;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;
                    //if (reqType != "recreate")
                    //{
                        ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt, ipAddress, entryType, reqType, dtBank);
                    //}
                    attactFilesArr[j] = EFTFileLoc + strFile;

                } // eft file loop
                //message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();

                if (isEFTCreated)
                    message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();
                else
                    message = "Not able to create EFT. Please try after some time!!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }
        return attactFilesArr;
    }


    public string genratesequence()
    {
        OleDbDataAdapter EftidAdpt = null;
        string eftrefid = "";
        DataTable EftIddt = null;
        try
        {
            int count = 0;
            while (count < 5) //Changes done by Nithya on 1/9/2014 - InComplete EFT ID
            {
                EftidAdpt = new OleDbDataAdapter("select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo',N'SEQREF_No')", conn);
                EftIddt = new DataTable();
                EftidAdpt.Fill(EftIddt);
                eftrefid = Convert.ToString(EftIddt.Rows[0].ItemArray.GetValue(0));
                count++;
                if (Convert.ToInt32(eftrefid.Length) > 0) break;
            }
        }
        finally
        {
            if (EftIddt != null)
            {
                EftIddt.Dispose();
            }
            if (EftidAdpt != null)
            {
                EftidAdpt.Dispose();
            }
        }
        return eftrefid;
    }

    //public double genratedaysequence()
    //{
    //    double serialno = 1;
    //    OleDbDataReader dr = null;
    //    OleDbCommand cmd = null;
    //    string sql = "";
    //    string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
    //    try
    //    {
    //        sql = "select * from payereftfile_serialno where  payercode=? and generatedate=?";
    //        cmd = new OleDbCommand(sql, conn);
    //        cmd.Parameters.AddWithValue("@entitycode", entitycode);
    //        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("dd/MM/yyyy"));
    //        conn.Open();
    //        dr = cmd.ExecuteReader();
    //        if (dr.Read())
    //        {
    //            serialno = Convert.ToDouble(dr["serialno"]);
    //            serialno = serialno + 1;
    //            sql = "UPDATE  payereftfile_serialno SET serialno=? WHERE  payercode =? and  GENERATEDATE =?";
    //        }
    //        else
    //        {
    //            sql = "INSERT INTO payereftfile_serialno(SERIALNO,PAYERCODE,GENERATEDATE) VALUES(?,?,?)";
    //        }
    //        cmd = new OleDbCommand(sql, conn);
    //        cmd.Parameters.AddWithValue("@serialno", serialno);
    //        cmd.Parameters.AddWithValue("@payercode", entitycode);
    //        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("dd/MM/yyyy"));
    //        cmd.ExecuteNonQuery();
    //    }
    //    finally
    //    {
    //        if (dr != null)
    //        {
    //            dr.Close();
    //            dr.Dispose();
    //        }
    //        if (cmd != null) cmd.Dispose();
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //    }
    //    return serialno;
    //}

    public string replacespecialchar(string value)
    {
        char[] specialchar = "!@#$%^&*()+=[]\\\',/{}|\":<>?;_~`".ToCharArray();
        for (int i = 0; i < specialchar.Length; i++)
        {
            if (value.Contains(specialchar[i].ToString()))
            {
                value = value.Replace(specialchar[i].ToString(), "");
            }
        }
        return value;
    }

    private string NullvalueString(int value)
    {
        string Strvalue = string.Empty;
        try
        {

            for (int i = 0; i < value; i++)
            {
                Strvalue = Strvalue + ",\"\"";
            }
        }
        finally
        {
        }
        return Strvalue;
    }
    #endregion

    #region multiptlpayment
    public string[] MultiplEFTCreation(DataTable EftdDt, string entitycode, string eftrefid, int actualCreatecnt, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string webform, string Userid, string TpaEmail, out string message)
    {
        string[] attactFilesArr = null;
        message = "";
        try
        {
            if (payer_bankcode.Equals(TCMBank))
            {
                //attactFilesArr = CPTextEFTCreateEFTMultipleTCMBank(EftdDt, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, out message);
                // attactFilesArr = CPTextEFTCreationMultipleTCMBank(EftdDt, entitycode, eftrefid, actualCreatecnt, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, out message);
                attactFilesArr = CPTextEFTCreationMultipleTCMBank(EftdDt, entitycode, eftrefid, actualCreatecnt, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, out message);
            }
            else
            {
                attactFilesArr = CPExcelCreateEFTMultiple(EftdDt, entitycode, eftrefid, actualCreatecnt, EftEntryCnt, payeraccno, payerbank, Userid, out message);
            }
        }
        finally
        { }
        return attactFilesArr;
    }

    public string[] CPExcelCreateEFTMultiple(DataTable EftdDt, string entitycode, string eftrefid, int actualCreatecnt, int EftEntryCnt, string payeraccno, string payerbank, string userid, out string message)
    {
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        double TotalPaidAmt = 0;
        string[] attactFilesArr = null;
        DataTable Dt = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
        message = "";
        int noOfEftfiles = 1;
        try
        {
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }
            if (actualCreatecnt < 1)
            {
                message = "EFT File Cannot be created as Bank Account for Selected Providers are not Created...Please add Account Details and Create the EFT File !! ";
            }
            else
            {
                string strFile = "";
                int TotalCreateCount = 0;
                attactFilesArr = new string[noOfEftfiles];
                int totalcount = EftdDt.Rows.Count;
                for (int j = 0; j < noOfEftfiles; j++)
                {
                    if (j > 0)
                    {

                        string EftIddt = ObjEPaymentBAL.GetSequenceNo();
                        eftrefid = entitycode + Convert.ToString(EftIddt) + "EFT";
                    }
                    oXL = new Excel.Application();
                    //Create Sheet 3
                    oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TRANSACTIONS";
                    for (int i = 0; i < Sheet3Header.Length; i++)
                    {
                        oSheet.Cells[1, i + 1] = Sheet3Header[i];
                    }
                    //details 
                    string[] Arrayrefnos = new string[actualCreatecnt];

                    string[] ArrayHospcode = new string[actualCreatecnt];
                    string[] ArrayBillAmt = new string[actualCreatecnt];
                    string[] ArrayHid = new string[actualCreatecnt];
                    string[] ArrayST = new string[actualCreatecnt];
                    string[] ArrayTDS = new string[actualCreatecnt];
                    string[] ArrayNetPayable = new string[actualCreatecnt];

                    string[] ArrayTotalST = new string[actualCreatecnt];
                    string[] ArrayTotalTDS = new string[actualCreatecnt];
                    string[] ArrayTotalNetPayable = new string[actualCreatecnt];
                    string[] ArrayPayAmt = new string[actualCreatecnt];

                    int createcount = 0;
                    double result = 0;
                    string appamt = "";
                    double totalamt = 0;

                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                    int rowcount = 2;
                    DataRow grow;
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                Arrayrefnos[createcount] = grow["REFNO"].ToString();

                                ArrayHospcode[createcount] = grow["HOSPCODE"].ToString();
                                ArrayBillAmt[createcount] = grow["BILLAMT"].ToString();
                                ArrayHid[createcount] = grow["HISTORYID"].ToString();
                                ArrayST[createcount] = grow["ST"].ToString();
                                ArrayTDS[createcount] = grow["TDS"].ToString();
                                appamt = grow["NETPAYBLE"].ToString();
                                ArrayNetPayable[createcount] = appamt;

                                ArrayTotalTDS[createcount] = grow["TOTALTDS"].ToString();
                                ArrayTotalST[createcount] = grow["TOTALST"].ToString();
                                ArrayTotalNetPayable[createcount] = grow["TOTALNETPAYABLE"].ToString();
                                ArrayPayAmt[createcount] = grow["PAYAMT"].ToString();
                                createcount++;
                                for (int i = 0; i < Sheet3Header.Length; i++)
                                {
                                    oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                }

                                rowcount++;
                                result = 0;
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;//netamount(tds) 
                                }
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;

                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();

                    totalamt = Math.Round(totalamt);
                    //Create Sheet 2
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "SENDER_DETAILS";

                    oSheet.Cells[1, 1] = "REFERENCE_NO";
                    oSheet.Cells[1, 2] = "DAY";
                    oSheet.Cells[1, 3] = "MONTH";
                    oSheet.Cells[1, 4] = "YEAR";
                    oSheet.Cells[1, 5] = "ACCOUNT_NO";
                    oSheet.Cells[1, 6] = "TOTAL_COUNT";
                    oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                    oSheet.Cells[1, 8] = "FILE_STATUS";

                    oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                    oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                    oSheet.Cells[2, 1] = eftrefid;
                    oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                    oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                    oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                    oSheet.Cells[2, 5] = payeraccno;
                    oSheet.Cells[2, 6] = createcount.ToString();
                    oSheet.Cells[2, 7] = totalamt.ToString();
                    oSheet.Cells[2, 8] = "VALID";
                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oSheet.get_Range("A2", "Z2").Font.Size = 9;
                    oRng = oSheet.get_Range("A1", "Z1");
                    oRng.EntireColumn.AutoFit();
                    //Create Sheet 1
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";

                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);

                    string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                    int strlength = term_cond.Length;
                    shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                    strlength += term_cond.Length;
                    shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n\n TERMS & CONDITIONS";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                    term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    strFile = eftrefid + ".xls";
                    oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                    //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                    oSheet = null;
                    oWB.Close(null, null, null);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                    oWB = null;
                    oXL.Workbooks.Close();
                    oXL.Application.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                    oXL = null;

                    Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("REFNOS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("HOSPCODE", typeof(string)));
                    Dt.Columns.Add(new DataColumn("BILLAMT", typeof(string)));
                    Dt.Columns.Add(new DataColumn("HIDVALUES", typeof(string)));
                    Dt.Columns.Add(new DataColumn("PAYAMT", typeof(string)));
                    Dt.Columns.Add(new DataColumn("SRVTAX", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TDS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("NETPAYABLE", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALST", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALTDS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALNETPAYABLE", typeof(string)));
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        DataRow Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dr[1] = ArrayHospcode[i];
                        Dr[2] = ArrayBillAmt[i];
                        Dr[3] = ArrayHid[i];
                        Dr[4] = ArrayPayAmt[i];
                        Dr[5] = ArrayST[i];
                        Dr[6] = ArrayTDS[i];
                        Dr[7] = ArrayNetPayable[i];
                        Dt.Rows.Add(Dr);
                    }
                    ObjEFTFileBo = new PayerEFTFileBO();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.EFTFile = strFile;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;
                    EPaymentBAL objEPaymentBAL = new EPaymentBAL();
                    objEPaymentBAL.CreateEFTMultiplePayment(ObjEFTFileBo, Dt);
                    attactFilesArr[j] = EFTFileLoc + strFile;
                }
                message = Convert.ToString(noOfEftfiles) + " EFT file(s) has been created.<br>Total No. of Claims: " + actualCreatecnt.ToString() + " And Total Amount: " + TotalPaidAmt.ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return attactFilesArr;
    }

    public string[] CPTextEFTCreationMultipleTCMBank(DataTable EftdDt, string entitycode, string eftrefid, int actualCreatecnt, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, out string message)
    {
        StreamWriter SW2 = null;
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        //int actualCreatecnt = 0;
        //int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        double TotalPaidAmt = 0;
        int TotalCreateCount = 0;
        DataTable Dt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        DataTable Extdt = null;
        try
        {
            int totalcount = EftdDt.Rows.Count;
            #region test
            //double TotalPaidAmt = 0;//check with new var.
            //bool isDiscard = false;
            //foreach (DataRow grow in EftdDt.Rows)
            //{
            //    if (grow["ACCNO"].ToString().Length > 3)
            //    {
            //        string bankcode = grow["bankcode"].ToString();
            //        if (bankcode.Equals(payer_bankcode))
            //        {
            //            actualCreatecnt++;
            //        }
            //        else
            //        {
            //            actualCreatecnt1++;
            //        }
            //    }
            //    else
            //    {
            //        isDiscard = true;
            //    }
            //}
            #endregion
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }
            if (actualCreatecnt < 1)
            {
                bool iscreated = true;
            }
            else
            {
                #region variable
                Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                string RecordType = "";
                string StrCountryCode = "";
                string StrCityCode = "";
                string StrPaymentCurrency = "";
                // string RecordType = "P";//need to fech from master 
                if (Extdt.Rows.Count > 0)
                {
                    RecordType = Extdt.Rows[0]["RecordType"].ToString();
                    //string StrCountryCode = "IN";//need to fech from master 
                    StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                    //string StrCityCode = "BOM";//need to fech from master 
                    StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                    //string StrPaymentCurrency = "INR";//need to fech from master 
                    StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                }
                //string RecordType = "P";
                string StrPaymentType = "";
                string StrProcessingMode = "";
                string StrProvBeneficiaryName = "";
                string provider_branchcode = "";
                string StrHearder = "H";
                string StrHearder1 = "P";
                int IOBcode_length = 4;
                //string sep_eftfilefield = "|";
                // double result = 0;
                //  string appamt = "";
                string appamt1 = "";
                string refno = "";
                string IFSC = "";
                string accno = "";
                string accname = "";
                string eftrefid1 = "";
                // string eftrefid2 = "";
                string efttxtfileid = "";
                string strFile1 = "";
                string strFile2 = "";
                string accno1 = "";
                string hospEmail = "";
                string StrPaymentDate = "";

                decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                if (Daytime < Convert.ToDecimal("16"))
                {
                    StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                }
                string StrProvBeneficiaryACNo = "";
                string appamt2 = "";
                //string message = "";
                int filecount = 0;
                int slno = 0;
                int slno2 = 0;
                string bankcode = "";
                //int createcount = 0;
                int createcount1 = 0;
                double totalamt1 = 0;
                double totalamt2 = 0;
                #endregion
                for (int j = 0; j < noOfEftfiles; j++)
                {
                    // string[] Arrayrefnos = new string[actualCreatecnt];//d
                    //  string[] Arrayrefnos1 = new string[actualCreatecnt1];
                    //bool isinternalfilecreated = false;//d
                    bool isexternalfilecreated = false;//d
                    string[] Arrayrefnos = new string[actualCreatecnt];

                    string[] ArrayHospcode = new string[actualCreatecnt];
                    string[] ArrayBillAmt = new string[actualCreatecnt];
                    string[] ArrayHid = new string[actualCreatecnt];
                    string[] ArrayST = new string[actualCreatecnt];
                    string[] ArrayTDS = new string[actualCreatecnt];
                    string[] ArrayNetPayable = new string[actualCreatecnt];

                    string[] ArrayTotalST = new string[actualCreatecnt];
                    string[] ArrayTotalTDS = new string[actualCreatecnt];
                    string[] ArrayTotalNetPayable = new string[actualCreatecnt];
                    string[] ArrayPayAmt = new string[actualCreatecnt];

                    int createcount = 0;
                    double result = 0;
                    string appamt = "";
                    double totalamt = 0;
                    int rowcount = 2;
                    DataRow grow;
                    eftrefid1 = genratesequence();
                    efttxtfileid = entitycode + eftrefid1 + "EFT";
                    //eftrefid2 = payer_branchcode + daysequencestr + "." + DayOfYear;
                    strFile2 = efttxtfileid + ".csv";
                    SW2 = File.CreateText(EFTFileLoc + strFile2);
                    //add Header
                    SW2.WriteLine("\"" + StrHearder + "\",\"" + StrHearder1 + "\"");
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                bankcode = Convert.ToString(grow["BANKCODE"]);
                                Arrayrefnos[createcount] = grow["REFNO"].ToString();
                                ArrayHospcode[createcount] = grow["HOSPCODE"].ToString();
                                ArrayBillAmt[createcount] = grow["BILLAMT"].ToString();
                                ArrayHid[createcount] = grow["HISTORYID"].ToString();
                                ArrayST[createcount] = grow["ST"].ToString();
                                ArrayTDS[createcount] = grow["TDS"].ToString();
                                appamt = grow["NETPAYBLE"].ToString();
                                ArrayNetPayable[createcount] = appamt;

                                ArrayTotalTDS[createcount] = grow["TOTALTDS"].ToString();
                                ArrayTotalST[createcount] = grow["TOTALST"].ToString();
                                ArrayTotalNetPayable[createcount] = grow["TOTALNETPAYABLE"].ToString();
                                ArrayPayAmt[createcount] = grow["PAYAMT"].ToString();


                                appamt1 = grow["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                                appamt2 = grow["NETPAYBLE"].ToString();
                                refno = grow["REFNO"].ToString();
                                hospEmail = grow["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();
                                //hospEmail = "Email";

                                accno = grow["ACCNO"].ToString().PadRight(IOBPAD_35).Substring(0, IOBPAD_35);
                                accname = replacespecialchar(grow["BENEFICIARY"].ToString());
                                accname = accname.PadRight(35).Substring(0, 35).Trim();
                                accno1 = grow["ACCNO"].ToString();
                                if (accno1.Length > 15)
                                {
                                    accno1 = accno1.Substring(0, 15);
                                }
                                else if (accno1.Length < 15)
                                {
                                    accno1 = accno1.ToString().PadLeft(15, '0').Substring(0, 15);
                                }
                                if (refno.Contains("_"))
                                {
                                    refno = refno.Replace("_", "");
                                }
                                string refno1 = grow["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                                if (bankcode.Equals(payer_bankcode))
                                {
                                    IFSC = "SCBLINBBXXX";
                                    StrProcessingMode = "ON";
                                    StrPaymentType = "BT";
                                }
                                else
                                {
                                    IFSC = grow["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                    StrProcessingMode = "BA";
                                    StrPaymentType = "ACH";
                                }
                                createcount++;
                                rowcount++;
                                result = 0;
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;//netamount(tds) 
                                }
                                if (!isexternalfilecreated)
                                {
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                StrBilder = StrBilder + NullvalueString(1);
                                StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                StrBilder = StrBilder + NullvalueString(1);
                                StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                StrBilder = StrBilder + NullvalueString(4);
                                StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                StrBilder = StrBilder + NullvalueString(3);
                                StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                StrBilder = StrBilder + NullvalueString(2);
                                StrBilder = StrBilder + ",";
                                StrBilder = StrBilder + NullvalueString(6);
                                StrBilder = StrBilder + "," + ",";
                                StrBilder = StrBilder + NullvalueString(2);
                                StrBilder = StrBilder + "," + "," + ",";
                                StrBilder = StrBilder + NullvalueString(1);
                                StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                StrBilder = StrBilder + NullvalueString(22);
                                StrBilder = StrBilder + ",\"" + refno1.Trim() + "\",\"" + hospEmail + "\"";
                                StrBilder = StrBilder + NullvalueString(47);
                                StrBilder = StrBilder + "," + ",";
                                StrBilder = StrBilder + NullvalueString(3);
                                SW2.WriteLine(StrBilder);
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;
                    SW2.WriteLine("\"" + StrTotal + "\"," + TotalCreateCount + "," + TotalPaidAmt + ".00");
                    int count = 0;
                    attactFilesArr = new string[filecount];
                    if (isexternalfilecreated)
                    {
                        SW2.Close();
                        attactFilesArr[count] = EFTFileLoc + strFile1;
                        count++;
                    }

                    Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("REFNOS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("HOSPCODE", typeof(string)));
                    Dt.Columns.Add(new DataColumn("BILLAMT", typeof(string)));
                    Dt.Columns.Add(new DataColumn("HIDVALUES", typeof(string)));
                    Dt.Columns.Add(new DataColumn("PAYAMT", typeof(string)));
                    Dt.Columns.Add(new DataColumn("SRVTAX", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TDS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("NETPAYABLE", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALST", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALTDS", typeof(string)));
                    Dt.Columns.Add(new DataColumn("TOTALNETPAYABLE", typeof(string)));
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        DataRow Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dr[1] = ArrayHospcode[i];
                        Dr[2] = ArrayBillAmt[i];
                        Dr[3] = ArrayHid[i];
                        Dr[4] = ArrayPayAmt[i];
                        Dr[5] = ArrayST[i];
                        Dr[6] = ArrayTDS[i];
                        Dr[7] = ArrayNetPayable[i];
                        Dt.Rows.Add(Dr);
                    }
                    ObjEFTFileBo = new PayerEFTFileBO();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.EFTFile = strFile2;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;
                    EPaymentBAL objEPaymentBAL = new EPaymentBAL();
                    objEPaymentBAL.CreateEFTMultiplePayment(ObjEFTFileBo, Dt);
                    attactFilesArr[j] = EFTFileLoc + strFile2;
                }
                message = Convert.ToString(noOfEftfiles) + " CSV file(s) has been created.<br>Total No. of Claims: " + TotalCreateCount.ToString() + " And Total Amount: " + TotalPaidAmt.ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return attactFilesArr;
    }
    #endregion

    #region Host To Host Maping

    public void SaveFileftp(string Content, string FileName, Uri FTPServer, string UserName, string Password, string foldername)
    {
        FtpWebRequest FTPRequest = null;
        Stream TempStream = null;
        try
        {
            Uri TempURI = new Uri(Path.Combine(FTPServer + foldername, FileName));
            FTPRequest = (FtpWebRequest)FtpWebRequest.Create(TempURI);
            FTPRequest.Credentials = new NetworkCredential(UserName, Password);
            FTPRequest.KeepAlive = false;
            FTPRequest.Method = WebRequestMethods.Ftp.UploadFile;
            FTPRequest.UseBinary = true;
            FTPRequest.ContentLength = Content.Length;
            FTPRequest.Proxy = null;
            using (TempStream = FTPRequest.GetRequestStream())
            {
                System.Text.ASCIIEncoding TempEncoding = new System.Text.ASCIIEncoding();
                byte[] TempBytes = TempEncoding.GetBytes(Content);
                TempStream.Write(TempBytes, 0, TempBytes.Length);

            }
            FTPRequest.GetResponse();
        }
        catch (Exception ex)
        {
            //throw ex;
            throw new System.Exception("Please check your ftp connection." );
        }
        finally
        {
            TempStream.Dispose();
            TempStream.Close();
        }
    }

    #endregion

    #region Tax Payment
    public string[] CPTextEFTTaxCreationTCMBank(string entryType, string reqType, string reqEFTFILEID, DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, string h2hmapping, string ipAddress, out string message)
    {
        StreamWriter SW1 = null;//nn
        StreamWriter SW2 = null;
        DataTable Dt1 = null;
        DataTable Dt = null;//nn
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        int actualCreatecnt = 0;//nn
        int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        int noofrecord = 500;
        DataTable Extdt = null;
        DataTable Ftpdt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;//check with new var.
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    string bankcode = grow["bankcode"].ToString();
                    //if (bankcode.Equals(payer_bankcode))
                    //{
                    //    actualCreatecnt++;
                    //}
                    //else
                    //{
                    actualCreatecnt1++;
                    // }
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt + actualCreatecnt1) / noofrecord));
            }
            if (actualCreatecnt + actualCreatecnt1 < 1)//need to change 
            {
                bool iscreated = true;
            }
            else
            {
                if (Convert.ToInt16(actualCreatecnt1) < Convert.ToInt16(noofrecord))
                {
                    #region variable
                    Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                    string RecordType = "";
                    string StrCountryCode = "";
                    string StrCityCode = "";
                    string StrPaymentCurrency = "";
                    if (Extdt.Rows.Count > 0)
                    {
                        RecordType = Extdt.Rows[0]["RecordType"].ToString();
                        StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                        StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                        StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                    }
                    string StrProcessingMode = "";
                    string StrProvBeneficiaryName = "";
                    string StrPaymentType = "";
                    string provider_branchcode = "";
                    int IOBcode_length = 4;//nn
                    string sep_eftfilefield = "|";//nn
                    double result = 0;
                    string appamt = "";
                    string appamt1 = "";
                    string refno = "";
                    string IFSC = "";
                    string accno = "";
                    string accname = "";
                    string eftrefid1 = "";//nn
                    string eftrefid2 = "";
                    string efttxtfileid = "";
                    string strFile1 = "";//nn
                    string strFile2 = "";
                    string accno1 = "";
                    string hospEmail = "";
                    string StrPaymentDate = "";
                    string StrHearder = "H";
                    string StrHearder1 = "P";
                    decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                    if (Daytime < Convert.ToDecimal("16"))
                    {
                        StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                    }
                    string StrProvBeneficiaryACNo = "";
                    string appamt2 = "";
                    //string message = "";
                    int filecount = 0;
                    int slno = 0;
                    int slno2 = 0;
                    string bankcode = "";
                    string accTypeId = string.Empty;
                    int createcount = 0;
                    int createcount1 = 0;
                    double totalamt1 = 0;
                    double totalamt2 = 0;
                    #endregion
                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        string[] Arrayrefnos = new string[actualCreatecnt];//nn
                        string[] Arrayrefnos1 = new string[actualCreatecnt1];
                        bool isinternalfilecreated = false;
                        bool isexternalfilecreated = false;

                        string payer_branchcode = Payer_IFSCCODE;
                        if (payer_branchcode.Length > 3)
                        {
                            payer_branchcode = Payer_IFSCCODE.Substring(Payer_IFSCCODE.Length - IOBcode_length, IOBcode_length);
                        }
                        //eftrefid2 = genratesequence();
                        //efttxtfileid = entitycode + eftrefid2 + "EFT";

                        if (reqEFTFILEID.Length > 0)
                        {
                            eftrefid2 = reqEFTFILEID;
                            efttxtfileid = "RE_" + eftrefid2;
                        }
                        else
                        {
                            eftrefid2 = genratesequence();
                            efttxtfileid = entitycode + eftrefid2 + "EFT";
                        }
                        strFile2 = efttxtfileid + ".csv";
                        SW2 = File.CreateText(EFTFileLoc + strFile2);


                        SW2.WriteLine("\"" + StrHearder + "\",\"" + StrHearder1 + "\"");  //add Header

                        DataTable dtBank = new DataTable();
                        dtBank.Columns.Add("PARENT_REFNO");
                        dtBank.Columns.Add("CASEREFNO");
                        dtBank.Columns.Add("HOSPCODE");
                        dtBank.Columns.Add("H2HMAPPING");
                        dtBank.Columns.Add("RECORDTYPE");
                        dtBank.Columns.Add("PAYMENTTYPE");
                        dtBank.Columns.Add("PROCESSINGMODE");
                        dtBank.Columns.Add("REFNO");
                        dtBank.Columns.Add("COUNTRYCODE");
                        dtBank.Columns.Add("CITYCODE");
                        dtBank.Columns.Add("PAYERACCNO");
                        dtBank.Columns.Add("PAYMENTDATE");
                        dtBank.Columns.Add("ACCNAME");
                        dtBank.Columns.Add("BANKCODE");
                        dtBank.Columns.Add("ACCTYPEID");
                        dtBank.Columns.Add("IFSC");
                        dtBank.Columns.Add("ACCNO");
                        dtBank.Columns.Add("PAYMENTCURRENCY");
                        dtBank.Columns.Add("APPAMT");
                        dtBank.Columns.Add("REFNO1");
                        dtBank.Columns.Add("HOSPEMAIL");

                        foreach (DataRow grow1 in EftdDt.Rows)
                        {
                            appamt = grow1["NETPAYBLE"].ToString();
                            bankcode = grow1["bankcode"].ToString();
                            accTypeId = grow1["ACCTYPEID"].ToString();
                            provider_branchcode = grow1["IFSCCODE"].ToString().Trim();
                            if (provider_branchcode.Length > 3)
                            {
                                provider_branchcode = provider_branchcode.Substring(provider_branchcode.Length - IOBcode_length, IOBcode_length);
                            }
                            appamt1 = grow1["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                            appamt2 = grow1["NETPAYBLE"].ToString();
                            refno = grow1["REFNO"].ToString();
                            hospEmail = grow1["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();

                            //accno = grow1["ACCNO"].ToString().PadRight(IOBPAD_35).Substring(0, IOBPAD_35);
                            //Above line commented by SHiv on 2012-03-14 and added below line
                            accno = grow1["ACCNO"].ToString().Trim();

                            accname = replacespecialchar(grow1["BENEFICIARY"].ToString());
                            accname = accname.PadRight(35).Substring(0, 35).Trim();
                            accno1 = grow1["ACCNO"].ToString();
                            //All below lines commented by SHiv on 2012-03-14 
                            //if (accno1.Length > 15)
                            //{
                            //    accno1 = accno1.Substring(0, 15);
                            //}
                            //else if (accno1.Length < 15)
                            //{
                            //    accno1 = accno1.ToString().PadLeft(15, '0').Substring(0, 15);
                            //}
                            //All Above lines commented by SHiv on 2012-03-14 



                            if (refno.Contains("_"))
                            {
                                refno = refno.Replace("_", "");
                            }

                            string refno1 = grow1["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                            if (bankcode.Equals(payer_bankcode))
                            {
                                IFSC = "SCBLINBBXXX";
                                StrProcessingMode = "ON";
                                StrPaymentType = "BT";
                            }
                            else
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "BA";
                                StrPaymentType = "ACH";
                            }
                            if (grow1["ACCNO"].ToString().Length > 3)
                            {
                                if (Double.TryParse(appamt, out result))
                                {
                                    slno2++;
                                    totalamt2 += result;
                                }
                                if (!isexternalfilecreated)
                                {
                                    double daysequence = 0;
                                    string daysequencestr = "";
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                if (createcount1 == actualCreatecnt1 - 1)
                                {
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                else
                                {
                                    // SW2.WriteLine("\"" + RecordType + "\" , \"" + StrPaymentType + "\" , '" + StrProcessingMode + "' , '" + "" + "' , '" + StrCountryCode + "' , '" + StrCityCode + "' , '" + payer_bankcode + "' , '" + appamt1 + "' , '" + refno + "' , '" + IFSC + "' , '" + accno + "' , '" + accname);
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                Arrayrefnos1[createcount1] = grow1["REFNO"].ToString();
                                createcount1++;

                                DataRow drBank = dtBank.NewRow();
                                drBank["PARENT_REFNO"] = grow1["PARENT_REFNO"].ToString();
                                drBank["CASEREFNO"] = grow1["REFNO"].ToString();
                                drBank["HOSPCODE"] = grow1["HOSPCODE"].ToString();
                                drBank["H2HMAPPING"] = h2hmapping;
                                drBank["RECORDTYPE"] = RecordType;
                                drBank["PAYMENTTYPE"] = StrPaymentType;
                                drBank["PROCESSINGMODE"] = StrProcessingMode;
                                drBank["REFNO"] = refno;
                                drBank["COUNTRYCODE"] = StrCountryCode;
                                drBank["CITYCODE"] = StrCityCode;
                                drBank["PAYERACCNO"] = payeraccno;
                                drBank["PAYMENTDATE"] = StrPaymentDate;
                                drBank["ACCNAME"] = accname;
                                drBank["BANKCODE"] = bankcode;
                                drBank["ACCTYPEID"] = accTypeId;
                                drBank["IFSC"] = IFSC;
                                drBank["ACCNO"] = accno1;
                                drBank["PAYMENTCURRENCY"] = StrPaymentCurrency;
                                drBank["APPAMT"] = appamt1;
                                drBank["REFNO1"] = refno1;
                                drBank["HOSPEMAIL"] = hospEmail;
                                dtBank.Rows.Add(drBank);
                            }
                        }
                        //}
                        int totalrow = slno + slno2;
                        double totalamount = totalamt1 + totalamt2;
                        SW2.WriteLine("\"" + StrTotal + "\"," + totalrow + "," + totalamount + ".00");
                        int count = 0;
                        attactFilesArr = new string[filecount];
                        if (isinternalfilecreated)
                        {
                            SW1.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile1;
                            count++;
                        }
                        if (isexternalfilecreated)
                        {
                            SW2.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile2;
                            count++;
                        }
                        if (createcount > 0)
                        {

                            Dt = new DataTable();
                            Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                            DataRow Dr = null;

                            for (int i = 0; i < Arrayrefnos.Length; i++)
                            {
                                Dr = Dt.NewRow();
                                Dr[0] = Arrayrefnos[i];
                                Dt.Rows.Add(Dr);
                            }

                            Dt.AcceptChanges();

                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile1;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt1;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;
                            objPayerBankAccountBAL = new PayerBankAccountBAL();
                            Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                            // string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                            if (h2hmapping.Equals("1"))
                            {
                                if (Ftpdt != null)
                                {
                                    Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                                    string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                                    string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                                    string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                                    string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                                    SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                                }
                                else
                                {
                                    message = "Please Add Ftp Setting Information In Power User !!";
                                }
                            }
                            //if (reqType != "recreate")
                            //{
                                ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt, ipAddress, entryType, reqType, dtBank);
                            //}

                            attactFilesArr[j] = EFTFileLoc + strFile1;

                        }
                        if (createcount1 > 0)
                        {

                            Dt1 = new DataTable();
                            Dt1.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                            DataRow Dr = null;

                            for (int i = 0; i < Arrayrefnos1.Length; i++)
                            {
                                Dr = Dt1.NewRow();
                                Dr[0] = Arrayrefnos1[i];
                                Dt1.Rows.Add(Dr);
                            }

                            Dt1.AcceptChanges();

                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile2;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamt2;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;

                            Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                            // string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                            if (h2hmapping.Equals("1"))
                            {
                                if (Ftpdt.Rows.Count > 0)
                                {
                                    Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                                    string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                                    string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                                    string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                                    string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                                    SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                                }
                            }
                            //if (reqType != "recreate")
                            //{
                                ObjEPaymentBAL.CreateEftPayment(ObjEFTFileBo, Dt1, ipAddress, entryType, reqType, dtBank);
                            //}

                            attactFilesArr[j] = EFTFileLoc + strFile2;

                        }
                    } // eft file loop
                    double totcount = createcount + createcount1;
                    double totamount3 = totalamt1 + totalamt2;
                    message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();
                }
                else
                {
                    message = "Please Select Max 500 Cases For EFT Creation !!";
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (Dt1 != null)
            {
                Dt1.Dispose();
            }
        }
        return attactFilesArr;
    }

    #endregion

    #region Other Payment

public string[] CPTextOtherPaymentEFTCreationTCMBank_KMB(DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, string h2hmapping, out string message, string type)
    {       
        DataTable Dt1 = null;
        DataTable Dt = null;//nn
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        int actualCreatecnt = 0;//nn
        int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        int noofrecord = 1500;
        DataTable Extdt = null;
        DataTable Ftpdt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;//check with new var.
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    string bankcode = grow["bankcode"].ToString();
                    
                    actualCreatecnt1++;

                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt + actualCreatecnt1) / noofrecord));
            }
            if (actualCreatecnt + actualCreatecnt1 < 1)//need to change 
            {
                bool iscreated = true;
            }
            else
            {
                if (Convert.ToInt16(actualCreatecnt1) < Convert.ToInt16(noofrecord))
                {
                    #region variable
                    Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                    string RecordType = "";
                    string StrCountryCode = "";
                    string StrCityCode = "";
                    string StrPaymentCurrency = "";
                    if (Extdt.Rows.Count > 0)
                    {
                        RecordType = Extdt.Rows[0]["RecordType"].ToString();
                        StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                        StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                        StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                    }
                    string StrProcessingMode = "";
                    string StrProvBeneficiaryName = "";
                    string StrPaymentType = "";
                    string provider_branchcode = "";
                    int IOBcode_length = 4;//nn
                    string sep_eftfilefield = "|";//nn
                    double result = 0;
                    string appamt = "";
                    string appamt1 = "";
                    string refno = "";
                    string IFSC = "";
                    string accno = "";
                    string accname = "";
                    string eftrefid1 = "";//nn
                    string eftrefid2 = "";
                    string efttxtfileid = "";
                    string strFile1 = "";//nn
                    string strFile2 = "";
                    string accno1 = "";
                    string hospEmail = "";
                    string StrPaymentDate = "";
                    string StrHearder = "H";
                    string StrHearder1 = "P";
                    decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                    if (Daytime < Convert.ToDecimal("16"))
                    {
                        StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                    }
                    string StrProvBeneficiaryACNo = "";
                    string appamt2 = "";
                    //string message = "";
                    int filecount = 0;
                    int slno = 0;
                    int slno2 = 0;
                    string bankcode = "";
                    int createcount = 0;
                    int createcount1 = 0;
                    double totalamt1 = 0;
                    double totalamt2 = 0;
                    #endregion

                    Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID

                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        string[] Arrayrefnos = new string[actualCreatecnt];//nn
                        string[] Arrayrefnos1 = new string[actualCreatecnt1];
                        bool isinternalfilecreated = false;
                        bool isexternalfilecreated = false;

                        string payer_branchcode = Payer_IFSCCODE;
                        if (payer_branchcode.Length > 3)
                        {
                            payer_branchcode = Payer_IFSCCODE.Substring(Payer_IFSCCODE.Length - IOBcode_length, IOBcode_length);
                        }
                        eftrefid2 = genratesequence();

                        //Added by Nithya on 17/9/2014 - incomplete EFT ID
                        if (String.IsNullOrEmpty(eftrefid2))
                        {
                            isEFTCreated = false;
                            break;
                        }

                        

                        Dt = new DataTable();
                        Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ALTREFNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("BANKCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ACCTYPEID", typeof(string)));
                        Dt.Columns.Add(new DataColumn("IFSCCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ACCNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("REFNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("HOSPCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("HOSPNAME", typeof(string)));
                        Dt.Columns.Add(new DataColumn("EMAIL", typeof(string)));
                        Dt.Columns.Add(new DataColumn("NETPAYBLE", typeof(string)));

                        foreach (DataRow grow1 in EftdDt.Rows)
                        {
                            appamt = grow1["NETPAYBLE"].ToString();
                            bankcode = grow1["bankcode"].ToString();
                            provider_branchcode = grow1["IFSCCODE"].ToString().Trim();
                            if (provider_branchcode.Length > 3)
                            {
                                provider_branchcode = provider_branchcode.Substring(provider_branchcode.Length - IOBcode_length, IOBcode_length);
                            }
                            appamt1 = grow1["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                            appamt2 = grow1["NETPAYBLE"].ToString();
                            refno = grow1["ALTREFNO"].ToString();
                            hospEmail = grow1["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();

                            
                            accno = grow1["ACCNO"].ToString().Trim();

                            accname = replacespecialchar(grow1["BENEFICIARY"].ToString());
                            accname = accname.PadRight(35).Substring(0, 35).Trim();
                            accno1 = grow1["ACCNO"].ToString();
                           

                            if (refno.Contains("_"))
                            {
                                refno = refno.Replace("_", "");
                            }

                            string refno1 = grow1["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                            if (bankcode.Equals(payer_bankcode))
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "ON";
                                StrPaymentType = "BT";
                            }
                            else
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "BA";
                                StrPaymentType = "ACH";
                            }
                            if (grow1["ACCNO"].ToString().Length > 3)
                            {
                                if (Double.TryParse(appamt, out result))
                                {
                                    slno2++;
                                    totalamt2 += result;
                                }
                                if (!isexternalfilecreated)
                                {
                                    double daysequence = 0;
                                    string daysequencestr = "";
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                string refno_new = grow1["ALTREFNO1"].ToString();

                                int i = ObjEPaymentBAL.RefnoCount(refno_new);
                                int hid = i + 1; 

                                DataRow drBank = Dt.NewRow();
                                drBank["EFTFILEID"] = grow1["ALTREFNO"].ToString();
                                drBank["ALTREFNO"] = grow1["ALTREFNO1"].ToString();
                                drBank["BANKCODE"] = grow1["BANKCODE"].ToString();
                                drBank["ACCTYPEID"] = refno_new + "_R" + hid; ;
                                drBank["IFSCCODE"] = grow1["IFSCCODE"].ToString();
                                drBank["ACCNO"] = grow1["ACCNO"].ToString();
                                drBank["REFNO"] = grow1["REFNO"].ToString();
                                drBank["HOSPCODE"] = grow1["CreatedBy"].ToString();
                                drBank["HOSPNAME"] = grow1["BENEFICIARY"].ToString();
                                drBank["EMAIL"] = grow1["EMAIL"].ToString();
                                drBank["NETPAYBLE"] = grow1["NETPAYBLE"].ToString();
                                Dt.Rows.Add(drBank);

                               
                                createcount1++;
                            }
                        }
                        //}
                        int totalrow = slno + slno2;
                        double totalamount = totalamt1 + totalamt2;
                        
                        int count = 0;
                        attactFilesArr = new string[filecount];
                       
                       

                        double totalamount1 = totalamt1 + totalamt2;

                        ObjEFTFileBo.EFTRefId = efttxtfileid;
                        ObjEFTFileBo.EFTFile = strFile1;
                        ObjEFTFileBo.PayerCode = entitycode;
                        ObjEFTFileBo.TotalAmt = totalamount1;
                        ObjEFTFileBo.TotalCount = createcount;
                        ObjEFTFileBo.CreatedBy = userid;
                        ObjEFTFileBo.Type = "DIPOP";
                        ObjEPaymentBAL.CreateEftOtherPayment_KMB(ObjEFTFileBo, Dt);
                                               
                    } // eft file loop
                    double totcount = createcount + createcount1;
                    double totamount3 = totalamt1 + totalamt2;
                    //message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();

                    if (isEFTCreated)
                        message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();
                    else
                        message = "Not able to create EFT. Please try after some time.";
                }
                else
                {
                    message = "Please Select Max 500 Cases For EFT Creation !!";
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (Dt1 != null)
            {
                Dt1.Dispose();
            }
        }
        return attactFilesArr;
    }

public string[] CPExcelOtherEFTCreation_KMB(DataTable EftdDt, int EftEntryCnt, string payeraccno, string payerbank, string userid, out string message)
    {
        //OracleConnection conn1 = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        OleDbCommand cmd = null;
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        int actualCreatecnt = 0;
        bool iscreated = true;
        int createcount = 0;
        double result = 0;
        string appamt = "";
        double totalamt = 0;
        message = "";
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    actualCreatecnt++;
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }

            string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
            if (actualCreatecnt < 1)
            {
                iscreated = true;
            }
            else
            {
                string strFile = "";
                // string message = "";
                int TotalCreateCount = 0;
                attactFilesArr = new string[noOfEftfiles];
                string eftrefid = "";

                Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID

                for (int j = 0; j < noOfEftfiles; j++)
                {
                    eftrefid = genratesequence();

                    //Added by Nithya on 17/9/2014 - incomplete EFT ID
                    if (String.IsNullOrEmpty(eftrefid))
                    {
                        isEFTCreated = false;
                        break;
                    }

                    eftrefid = entitycode + eftrefid + "EFT";
                    oXL = new Excel.Application();
                    //Create Sheet 3
                    oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TRANSACTIONS";
                    for (int i = 0; i < Sheet3Header.Length; i++)
                    {
                        oSheet.Cells[1, i + 1] = Sheet3Header[i];
                    }
                    //details 
                    string[] Arrayrefnos = new string[actualCreatecnt];


                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                    int rowcount = 2;

                    DataRow grow;
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                Arrayrefnos[createcount] = grow["ALTREFNO"].ToString();
                                createcount++;
                                for (int i = 0; i < Sheet3Header.Length; i++)
                                {
                                    oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                }

                                rowcount++;
                                result = 0;
                                appamt = grow["NETPAYBLE"].ToString();
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;
                                }
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;

                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();

                    totalamt = Math.Round(totalamt);
                    //Create Sheet 2
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "SENDER_DETAILS";

                    oSheet.Cells[1, 1] = "REFERENCE_NO";
                    oSheet.Cells[1, 2] = "DAY";
                    oSheet.Cells[1, 3] = "MONTH";
                    oSheet.Cells[1, 4] = "YEAR";
                    oSheet.Cells[1, 5] = "ACCOUNT_NO";
                    oSheet.Cells[1, 6] = "TOTAL_COUNT";
                    oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                    oSheet.Cells[1, 8] = "FILE_STATUS";

                    oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                    oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                    oSheet.Cells[2, 1] = eftrefid;
                    oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                    oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                    oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                    oSheet.Cells[2, 5] = payeraccno;
                    oSheet.Cells[2, 6] = createcount.ToString();
                    oSheet.Cells[2, 7] = totalamt.ToString();
                    oSheet.Cells[2, 8] = "VALID";
                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oSheet.get_Range("A2", "Z2").Font.Size = 9;
                    oRng = oSheet.get_Range("A1", "Z1");
                    oRng.EntireColumn.AutoFit();

                    //Create Sheet 1
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";

                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);
                    string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                    int strlength = term_cond.Length;
                    shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                    strlength += term_cond.Length;
                    shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n\n TERMS & CONDITIONS";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                    term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    strFile = eftrefid + ".xls";
                    oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                    //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                    oSheet = null;
                    oWB.Close(null, null, null);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                    oWB = null;
                    oXL.Workbooks.Close();
                    oXL.Application.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                    oXL = null;

                    DataTable Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                    DataRow Dr = null;
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dt.Rows.Add(Dr);
                    }
                    Dt.AcceptChanges();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.EFTFile = strFile;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;

                    ObjEPaymentBAL.CreateEftOtherPayment_KMB(ObjEFTFileBo, Dt);
                    attactFilesArr[j] = EFTFileLoc + strFile;

                } // eft file loop
                //message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();

                if (isEFTCreated)
                    message = message.Length > 0 ? message : "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();
                else
                    message = "Not able to create EFT. Please try after some time";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }
        return attactFilesArr;
    }    

public string[] CPTextOtherPaymentEFTCreationTCMBank(DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string userid, string TpaEmail, string h2hmapping, out string message, string type)
    {
        StreamWriter SW1 = null;//nn
        StreamWriter SW2 = null;
        DataTable Dt1 = null;
        DataTable Dt = null;//nn
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        int actualCreatecnt = 0;//nn
        int actualCreatecnt1 = 0;
        int IOBPAD_35 = 35;//check with Shiv...
        string StrTotal = "T";
        message = "";
        int noofrecord = 1500;
        DataTable Extdt = null;
        DataTable Ftpdt = null;
        objPayerBankAccountBAL = new PayerBankAccountBAL();
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;//check with new var.
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    string bankcode = grow["bankcode"].ToString();
                    //if (bankcode.Equals(payer_bankcode))
                    //{
                    //    actualCreatecnt++;
                    //}
                    //else
                    //{
                    actualCreatecnt1++;
                    // }
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt + actualCreatecnt1) / noofrecord));
            }
            if (actualCreatecnt + actualCreatecnt1 < 1)//need to change 
            {
                bool iscreated = true;
            }
            else
            {
                if (Convert.ToInt16(actualCreatecnt1) < Convert.ToInt16(noofrecord))
                {
                    #region variable
                    Extdt = objPayerBankAccountBAL.GetPayerBankExtraInfo(entitycode, payer_bankcode, payeraccno);
                    string RecordType = "";
                    string StrCountryCode = "";
                    string StrCityCode = "";
                    string StrPaymentCurrency = "";
                    if (Extdt.Rows.Count > 0)
                    {
                        RecordType = Extdt.Rows[0]["RecordType"].ToString();
                        StrCountryCode = Extdt.Rows[0]["DEBITACCOUNTRYCODE"].ToString();
                        StrCityCode = Extdt.Rows[0]["DEBITACCITYCODE"].ToString();
                        StrPaymentCurrency = Extdt.Rows[0]["PAYMENTCURRENCY"].ToString();
                    }
                    string StrProcessingMode = "";
                    string StrProvBeneficiaryName = "";
                    string StrPaymentType = "";
                    string provider_branchcode = "";
                    int IOBcode_length = 4;//nn
                    string sep_eftfilefield = "|";//nn
                    double result = 0;
                    string appamt = "";
                    string appamt1 = "";
                    string refno = "";
                    string IFSC = "";
                    string accno = "";
                    string accname = "";
                    string eftrefid1 = "";//nn
                    string eftrefid2 = "";
                    string efttxtfileid = "";
                    string strFile1 = "";//nn
                    string strFile2 = "";
                    string accno1 = "";
                    string hospEmail = "";
                    string StrPaymentDate = "";
                    string StrHearder = "H";
                    string StrHearder1 = "P";
                    decimal Daytime = Convert.ToDecimal(DateTime.Now.Hour.ToString() + "." + DateTime.Now.Minute.ToString());
                    if (Daytime < Convert.ToDecimal("16"))
                    {
                        StrPaymentDate = DateTime.Now.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        StrPaymentDate = DateTime.Now.AddDays(1).ToString("dd/MM/yyyy"); ;
                    }
                    string StrProvBeneficiaryACNo = "";
                    string appamt2 = "";
                    //string message = "";
                    int filecount = 0;
                    int slno = 0;
                    int slno2 = 0;
                    string bankcode = "";
                    int createcount = 0;
                    int createcount1 = 0;
                    double totalamt1 = 0;
                    double totalamt2 = 0;
                    #endregion

                    Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID

                    for (int j = 0; j < noOfEftfiles; j++)
                    {
                        string[] Arrayrefnos = new string[actualCreatecnt];//nn
                        string[] Arrayrefnos1 = new string[actualCreatecnt1];
                        bool isinternalfilecreated = false;
                        bool isexternalfilecreated = false;

                        string payer_branchcode = Payer_IFSCCODE;
                        if (payer_branchcode.Length > 3)
                        {
                            payer_branchcode = Payer_IFSCCODE.Substring(Payer_IFSCCODE.Length - IOBcode_length, IOBcode_length);
                        }
                        eftrefid2 = genratesequence();

                        //Added by Nithya on 17/9/2014 - incomplete EFT ID
                        if (String.IsNullOrEmpty(eftrefid2))
                        {
                            isEFTCreated = false;
                            break;
                        }

                        efttxtfileid = entitycode + eftrefid2 + "EFT";
                        strFile2 = efttxtfileid + ".csv";
                        SW2 = File.CreateText(EFTFileLoc + strFile2);

                        Dt = new DataTable();
                        Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ALTREFNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("BANKCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ACCTYPEID", typeof(string)));
                        Dt.Columns.Add(new DataColumn("IFSCCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("ACCNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("REFNO", typeof(string)));
                        Dt.Columns.Add(new DataColumn("HOSPCODE", typeof(string)));
                        Dt.Columns.Add(new DataColumn("HOSPNAME", typeof(string)));
                        Dt.Columns.Add(new DataColumn("EMAIL", typeof(string)));
                        Dt.Columns.Add(new DataColumn("NETPAYBLE", typeof(string)));


                        SW2.WriteLine("\"" + StrHearder + "\",\"" + StrHearder1 + "\"");  //add Header

                        foreach (DataRow grow1 in EftdDt.Rows)
                        {
                            appamt = grow1["NETPAYBLE"].ToString();
                            bankcode = grow1["bankcode"].ToString();
                            provider_branchcode = grow1["IFSCCODE"].ToString().Trim();
                            if (provider_branchcode.Length > 3)
                            {
                                provider_branchcode = provider_branchcode.Substring(provider_branchcode.Length - IOBcode_length, IOBcode_length);
                            }
                            appamt1 = grow1["NETPAYBLE"].ToString().PadLeft(12, '0').Substring(0, 12);
                            appamt2 = grow1["NETPAYBLE"].ToString();
                            refno = grow1["ALTREFNO"].ToString();
                            hospEmail = grow1["EMAIL"].ToString().Trim() + "," + TpaEmail.ToString().Trim();

                            //accno = grow1["ACCNO"].ToString().PadRight(IOBPAD_35).Substring(0, IOBPAD_35);
                            //Above line commented by SHiv on 2012-03-14 and added below line
                            accno = grow1["ACCNO"].ToString().Trim();

                            accname = replacespecialchar(grow1["BENEFICIARY"].ToString());
                            accname = accname.PadRight(35).Substring(0, 35).Trim();
                            accno1 = grow1["ACCNO"].ToString();
                            //All below lines commented by SHiv on 2012-03-14 
                            //if (accno1.Length > 15)
                            //{
                            //    accno1 = accno1.Substring(0, 15);
                            //}
                            //else if (accno1.Length < 15)
                            //{
                            //    accno1 = accno1.ToString().PadLeft(15, '0').Substring(0, 15);
                            //}
                            //All Above lines commented by SHiv on 2012-03-14 



                            if (refno.Contains("_"))
                            {
                                refno = refno.Replace("_", "");
                            }

                            string refno1 = grow1["HOSPCODE"].ToString().Trim() + "_" + refno.PadRight(50).Substring(0, 50);
                            if (bankcode.Equals(payer_bankcode))
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "ON";
                                StrPaymentType = "BT";
                            }
                            else
                            {
                                IFSC = grow1["IFSCCODE"].ToString().PadRight(11).Substring(0, 11).Trim();
                                StrProcessingMode = "BA";
                                StrPaymentType = "ACH";
                            }
                            if (grow1["ACCNO"].ToString().Length > 3)
                            {
                                if (Double.TryParse(appamt, out result))
                                {
                                    slno2++;
                                    totalamt2 += result;
                                }
                                if (!isexternalfilecreated)
                                {
                                    double daysequence = 0;
                                    string daysequencestr = "";
                                    filecount++;
                                    isexternalfilecreated = true;
                                }
                                if (createcount1 == actualCreatecnt1 - 1)
                                {
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                else
                                {
                                    // SW2.WriteLine("\"" + RecordType + "\" , \"" + StrPaymentType + "\" , '" + StrProcessingMode + "' , '" + "" + "' , '" + StrCountryCode + "' , '" + StrCityCode + "' , '" + payer_bankcode + "' , '" + appamt1 + "' , '" + refno + "' , '" + IFSC + "' , '" + accno + "' , '" + accname);
                                    if (h2hmapping.Equals("1"))
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",0" + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(21);
                                        StrBilder = StrBilder + ",\"SCBLINBBXXX" + "\",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(48);
                                        StrBilder = StrBilder + ",0" + ",0";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        SW2.WriteLine(StrBilder);
                                    }
                                    else
                                    {
                                        string StrBilder = "\"" + RecordType + "\",\"" + StrPaymentType + "\",\"" + StrProcessingMode + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + refno.Trim() + "\"";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrCountryCode + "\",\"" + StrCityCode + "\",\"" + payeraccno + "\",\"" + StrPaymentDate + "\",\"" + accname + "\"";
                                        StrBilder = StrBilder + NullvalueString(4);
                                        StrBilder = StrBilder + ",\"" + IFSC + "\"";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        StrBilder = StrBilder + ",\"" + accno1 + "\"";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + ",";
                                        StrBilder = StrBilder + NullvalueString(6);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(2);
                                        StrBilder = StrBilder + "," + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(1);
                                        StrBilder = StrBilder + ",\"" + StrPaymentCurrency + "\"," + appamt1;
                                        StrBilder = StrBilder + NullvalueString(22);
                                        StrBilder = StrBilder + ",\"" + refno1.Substring(0, 34).Trim() + "\",\"" + hospEmail + "\"";
                                        StrBilder = StrBilder + NullvalueString(47);
                                        StrBilder = StrBilder + "," + ",";
                                        StrBilder = StrBilder + NullvalueString(3);
                                        SW2.WriteLine(StrBilder);
                                    }
                                }
                                //Arrayrefnos1[createcount1] = grow1["ALTREFNO"].ToString();
                                
                                DataRow drBank = Dt.NewRow();
                                drBank["EFTFILEID"] = grow1["ALTREFNO"].ToString();
                                drBank["ALTREFNO"] = grow1["ALTREFNO1"].ToString();
                                drBank["BANKCODE"] = grow1["BANKCODE"].ToString();
                                drBank["ACCTYPEID"] = grow1["ACCTYPEID"].ToString();
                                drBank["IFSCCODE"] = grow1["IFSCCODE"].ToString();
                                drBank["ACCNO"] = grow1["ACCNO"].ToString();
                                drBank["REFNO"] = grow1["REFNO"].ToString();
                                drBank["HOSPCODE"] = grow1["HOSPCODE"].ToString();
                                drBank["HOSPNAME"] = grow1["BENEFICIARY"].ToString();
                                drBank["EMAIL"] = grow1["EMAIL"].ToString();
                                drBank["NETPAYBLE"] = grow1["NETPAYBLE"].ToString();
                                Dt.Rows.Add(drBank);

                                createcount1++;
                            }
                        }
                        //}
                        int totalrow = slno + slno2;
                        double totalamount = totalamt1 + totalamt2;
                        SW2.WriteLine("\"" + StrTotal + "\"," + totalrow + "," + totalamount + ".00");
                        int count = 0;
                        attactFilesArr = new string[filecount];
                        if (isinternalfilecreated)
                        {
                            SW1.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile1;
                            count++;
                        }
                        if (isexternalfilecreated)
                        {
                            SW2.Close();
                            attactFilesArr[count] = EFTFileLoc + strFile2;
                            count++;
                        }
                        //if (createcount > 0)
                        //{

                        //    Dt = new DataTable();
                        //    Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                        //    DataRow Dr = null;

                        //    for (int i = 0; i < Arrayrefnos.Length; i++)
                        //    {
                        //        Dr = Dt.NewRow();
                        //        Dr[0] = Arrayrefnos[i];
                        //        Dt.Rows.Add(Dr);
                        //    }

                        //    Dt.AcceptChanges();

                        double totalamount1 = totalamt1 + totalamt2;

                            ObjEFTFileBo.EFTRefId = efttxtfileid;
                            ObjEFTFileBo.EFTFile = strFile1;
                            ObjEFTFileBo.PayerCode = entitycode;
                            ObjEFTFileBo.TotalAmt = totalamount1;
                            ObjEFTFileBo.TotalCount = createcount;
                            ObjEFTFileBo.CreatedBy = userid;
                            ObjEFTFileBo.Type = type;
                           // objPayerBankAccountBAL = new PayerBankAccountBAL();
                           // Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                            //// string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                            //if (h2hmapping.Equals("1"))
                            //{
                            //    if (Ftpdt != null)
                            //    {
                            //        Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                            //        string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                            //        string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                            //        string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                            //        string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                            //        SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                            //    }
                            //    else
                            //    {
                            //        message = "Please Add Ftp Setting Information In Power User !!";
                            //    }
                            //}


                            ObjEPaymentBAL.CreateEftOtherPayment(ObjEFTFileBo, Dt);

                           // attactFilesArr[j] = EFTFileLoc + strFile1;

                       // }
                        //if (createcount1 > 0)
                        //{

                        //    Dt1 = new DataTable();
                        //    Dt1.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                        //    DataRow Dr = null;

                        //    for (int i = 0; i < Arrayrefnos1.Length; i++)
                        //    {
                        //        Dr = Dt1.NewRow();
                        //        Dr[0] = Arrayrefnos1[i];
                        //        Dt1.Rows.Add(Dr);
                        //    }

                        //    Dt1.AcceptChanges();

                        //    ObjEFTFileBo.EFTRefId = efttxtfileid;
                        //    ObjEFTFileBo.EFTFile = strFile2;
                        //    ObjEFTFileBo.PayerCode = entitycode;
                        //    ObjEFTFileBo.TotalAmt = totalamt2;
                        //    ObjEFTFileBo.TotalCount = createcount;
                        //    ObjEFTFileBo.CreatedBy = userid;

                            //Ftpdt = objPayerBankAccountBAL.Getdetailforcopyfile(entitycode, payer_bankcode, payeraccno);
                            //// string foldername = entitycode + "_" + payer_bankcode + "_" + payeraccno;
                            //if (h2hmapping.Equals("1"))
                            //{
                            //    if (Ftpdt.Rows.Count > 0)
                            //    {
                            //        Uri ftpuri = new Uri(Convert.ToString(Ftpdt.Rows[0]["FTPServer"]));
                            //        string Username = Convert.ToString(Ftpdt.Rows[0]["FtploginID"]);
                            //        string Userpass = Convert.ToString(Ftpdt.Rows[0]["Ftppassword"]);
                            //        string strcontants = File.ReadAllText(EFTFileLoc + strFile2);
                            //        string foldername = Convert.ToString(Ftpdt.Rows[0]["ftpfolder"]);
                            //        SaveFileftp(strcontants, strFile2, ftpuri, Username, Userpass, foldername);
                            //    }
                            //}

                            //ObjEPaymentBAL.CreateEftOtherPayment(ObjEFTFileBo, Dt1);

                            //attactFilesArr[j] = EFTFileLoc + strFile2;

                       // }
                    } // eft file loop
                    double totcount = createcount + createcount1;
                    double totamount3 = totalamt1 + totalamt2;
                    //message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();

                    if (isEFTCreated)
                        message = "CSV file(s) has been created.<br> " + "Total Records: " + totcount.ToString() + " Total Amt: " + totamount3.ToString();
                    else
                        message = "Not able to create EFT. Please try after some time.";
                }
                else
                {
                    message = "Please Select Max 500 Cases For EFT Creation !!";
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Dt != null)
            {
                Dt.Dispose();
            }
            if (Dt1 != null)
            {
                Dt1.Dispose();
            }
        }
        return attactFilesArr;
    }

public string[] OtherPaymentEFTCreation_KMB(DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string webform, string Userid, string TpaEmail, string h2hmapping, out string message, string type)
    {
        string[] attactFilesArr = null;
        try
        {
            if (payer_bankcode.Equals(TCMBank) || payer_bankcode.Equals(TCMBank1))
            {
                attactFilesArr = CPTextOtherPaymentEFTCreationTCMBank_KMB(EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, h2hmapping, out message, type);
            }
            else
            {
                attactFilesArr = CPExcelOtherEFTCreation_KMB(EftdDt, EftEntryCnt, payeraccno, payerbank, Userid, out message);
            }
        }
        finally
        { }
        return attactFilesArr;
    }

    public string[] OtherPaymentEFTCreation(DataTable EftdDt, string entitycode, int EftEntryCnt, string payeraccno, string payerbank, string payer_bankcode, string Payer_IFSCCODE, string webform, string Userid, string TpaEmail, string h2hmapping, out string message, string type)
    {
        string[] attactFilesArr = null;
        try
        {
            if (payer_bankcode.Equals(TCMBank) || payer_bankcode.Equals(TCMBank1))
            {
                attactFilesArr = CPTextOtherPaymentEFTCreationTCMBank(EftdDt, entitycode, EftEntryCnt, payeraccno, payerbank, payer_bankcode, Payer_IFSCCODE, Userid, TpaEmail, h2hmapping, out message, type);
            }
            else
            {
                attactFilesArr = CPExcelOtherEFTCreation(EftdDt, EftEntryCnt, payeraccno, payerbank, Userid, out message);
            }
        }
        finally
        { }
        return attactFilesArr;
    }

    public string[] CPExcelOtherEFTCreation(DataTable EftdDt, int EftEntryCnt, string payeraccno, string payerbank, string userid, out string message)
    {
        //OracleConnection conn1 = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        OleDbCommand cmd = null;
        string[] attactFilesArr = null;
        string EFTFileLoc = fBAL.getUploadPath("PG"); //added by Karthick on 19-04-2016 - file upload download
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        int actualCreatecnt = 0;
        bool iscreated = true;
        int createcount = 0;
        double result = 0;
        string appamt = "";
        double totalamt = 0;
        message = "";
        try
        {
            int totalcount = EftdDt.Rows.Count;
            double TotalPaidAmt = 0;
            bool isDiscard = false;
            foreach (DataRow grow in EftdDt.Rows)
            {
                if (grow["ACCNO"].ToString().Length > 3)
                {
                    actualCreatecnt++;
                }
                else
                {
                    isDiscard = true;
                }
            }
            int noOfEftfiles = 1;
            if (EftEntryCnt > 0)
            {
                noOfEftfiles = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(actualCreatecnt) / EftEntryCnt));
            }

            string[] Sheet3Header = new string[] { "SL_NO", "IFSC_CODE", "ACCOUNT_TYPE", "ACCOUNT_NO", "BENEFICIERY_NAME", "ADDRESS1", "ADDRESS2", "CITY", "ZIP_PIN", "NEFT_AMOUNT", "TRANSACTION_DETAILS", "RECORD_STATUS" };
            if (actualCreatecnt < 1)
            {
                iscreated = true;
            }
            else
            {
                string strFile = "";
                // string message = "";
                int TotalCreateCount = 0;
                attactFilesArr = new string[noOfEftfiles];
                string eftrefid = "";

                Boolean isEFTCreated = true; //Added by Nithya on 17/9/2014 - incomplete EFT ID
                
                for (int j = 0; j < noOfEftfiles; j++)
                {
                    eftrefid = genratesequence();

                    //Added by Nithya on 17/9/2014 - incomplete EFT ID
                    if (String.IsNullOrEmpty(eftrefid))
                    {
                        isEFTCreated = false;
                        break;
                    }

                    eftrefid = entitycode + eftrefid + "EFT";
                    oXL = new Excel.Application();
                    //Create Sheet 3
                    oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TRANSACTIONS";
                    for (int i = 0; i < Sheet3Header.Length; i++)
                    {
                        oSheet.Cells[1, i + 1] = Sheet3Header[i];
                    }
                    //details 
                    string[] Arrayrefnos = new string[actualCreatecnt];


                    oSheet.get_Range("B2", "B1000").NumberFormat = "@";
                    oSheet.get_Range("D2", "D1000").NumberFormat = "@";

                    int rowcount = 2;

                    DataRow grow;
                    for (int rowid = TotalCreateCount; rowid < totalcount; rowid++)
                    {
                        if ((createcount < EftEntryCnt) || (EftEntryCnt == 0))
                        {
                            grow = EftdDt.Rows[rowid];
                            if (grow["ACCNO"].ToString().Length > 3)
                            {
                                Arrayrefnos[createcount] = grow["ALTREFNO"].ToString();
                                createcount++;
                                for (int i = 0; i < Sheet3Header.Length; i++)
                                {
                                    oSheet.Cells[rowcount, i + 1] = grow[i].ToString();
                                }

                                rowcount++;
                                result = 0;
                                appamt = grow["NETPAYBLE"].ToString();
                                if (Double.TryParse(appamt, out result))
                                {
                                    totalamt += result;
                                }
                            }
                        }
                        else
                        {
                            break;
                        }

                        TotalCreateCount++;

                    }
                    TotalPaidAmt += totalamt;

                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oRng = oSheet.get_Range("A2", "Z2");
                    oRng.EntireColumn.AutoFit();

                    totalamt = Math.Round(totalamt);
                    //Create Sheet 2
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "SENDER_DETAILS";

                    oSheet.Cells[1, 1] = "REFERENCE_NO";
                    oSheet.Cells[1, 2] = "DAY";
                    oSheet.Cells[1, 3] = "MONTH";
                    oSheet.Cells[1, 4] = "YEAR";
                    oSheet.Cells[1, 5] = "ACCOUNT_NO";
                    oSheet.Cells[1, 6] = "TOTAL_COUNT";
                    oSheet.Cells[1, 7] = "TOTAL_AMOUNT";
                    oSheet.Cells[1, 8] = "FILE_STATUS";

                    oSheet.get_Range("E2", "E1000").NumberFormat = "@";
                    oSheet.get_Range("G2", "G1000").NumberFormat = "@";


                    oSheet.Cells[2, 1] = eftrefid;
                    oSheet.Cells[2, 2] = DateTime.Now.Day.ToString();
                    oSheet.Cells[2, 3] = DateTime.Now.ToString("MMM").ToUpper();
                    oSheet.Cells[2, 4] = DateTime.Now.Year.ToString();
                    oSheet.Cells[2, 5] = payeraccno;
                    oSheet.Cells[2, 6] = createcount.ToString();
                    oSheet.Cells[2, 7] = totalamt.ToString();
                    oSheet.Cells[2, 8] = "VALID";
                    oSheet.get_Range("A1", "Z1").Font.Bold = true;
                    oSheet.get_Range("A1", "Z1").Font.Size = 9;
                    oSheet.get_Range("A2", "Z2").Font.Size = 9;
                    oRng = oSheet.get_Range("A1", "Z1");
                    oRng.EntireColumn.AutoFit();

                    //Create Sheet 1
                    oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                    oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                    oSheet.Name = "TERMS_AND_CONDTIONS";

                    Excel.Shape shape = oSheet.Shapes.AddTextbox(Microsoft.Office.Core.MsoTextOrientation.msoTextOrientationHorizontal, 20, 20, 600, 400);
                    string term_cond = "\n\n\n\nNEFT BULK TRANSACTION DATA ENTRY SHEET.";
                    int strlength = term_cond.Length;
                    shape.TextFrame.Characters(0, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n Version 1.1.0.0 dated " + DateTime.Now.ToString("dd-MMM-yyyy").ToUpper() + "\n\n Copyright (c) 2009 " + payerbank;
                    strlength += term_cond.Length;
                    shape.TextFrame.Characters(strlength - term_cond.Length, strlength - 1).Insert(term_cond);
                    term_cond = "\n\n\n TERMS & CONDITIONS";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    term_cond = "\n\nUnauthorized usage of this file is illegal.Distributing without obtaining prior permission from " + payerbank + " is illegal.Any modification or reproduction of this file is illegal. Using this file for purposes other than actually intended is illegal.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);
                    term_cond = "\n\n\nCAUTION\n\n\nThis file should be used for internal purpose and testing only.\nDo not distribute to customers or others.";
                    strlength += term_cond.Length;
                    // shape.TextFrame.Characters(strlength - term_cond.Length, strlength).Insert(term_cond);                    
                    strFile = eftrefid + ".xls";
                    oWB.SaveAs(EFTFileLoc + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
                    //  oWB.SaveCopyAs(EFTFileLoc + strFile);

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
                    oSheet = null;
                    oWB.Close(null, null, null);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
                    oWB = null;
                    oXL.Workbooks.Close();
                    oXL.Application.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
                    oXL = null;

                    DataTable Dt = new DataTable();
                    Dt.Columns.Add(new DataColumn("EFTFILEID", typeof(string)));
                    DataRow Dr = null;
                    for (int i = 0; i < Arrayrefnos.Length; i++)
                    {
                        Dr = Dt.NewRow();
                        Dr[0] = Arrayrefnos[i];
                        Dt.Rows.Add(Dr);
                    }
                    Dt.AcceptChanges();
                    ObjEFTFileBo.EFTRefId = eftrefid;
                    ObjEFTFileBo.EFTFile = strFile;
                    ObjEFTFileBo.PayerCode = entitycode;
                    ObjEFTFileBo.TotalAmt = totalamt;
                    ObjEFTFileBo.TotalCount = createcount;
                    ObjEFTFileBo.CreatedBy = userid;

                    ObjEPaymentBAL.CreateEftOtherPayment(ObjEFTFileBo, Dt);
                    attactFilesArr[j] = EFTFileLoc + strFile;

                } // eft file loop
                //message = "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();

                if (isEFTCreated)
                    message = message.Length > 0 ? message : "EFT file(s) has been created.<br> " + "Total Records: " + createcount.ToString() + " Total Amt: " + totalamt.ToString();
                else
                    message = "Not able to create EFT. Please try after some time";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }
        return attactFilesArr;
    }

#endregion
    #endregion
}
