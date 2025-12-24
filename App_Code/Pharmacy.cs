using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Data.OleDb;
using System.Net.Mail;
using System.Net;

public class Pharmacy
{

    public Pharmacy()
    {

    }

    public static ListItem[] GetPHZone()
    {
        ListItem[] Zone = new ListItem[10];
        Zone[0] = new ListItem("Select Zone", "0");
        Zone[1] = new ListItem("BANGALORE");
        Zone[2] = new ListItem("CHENNAI");
        Zone[3] = new ListItem("COCHIN");
        Zone[4] = new ListItem("COIMBATORE");
        Zone[5] = new ListItem("HYDERABAD");
        Zone[6] = new ListItem("KOLKATA");
        Zone[7] = new ListItem("MUMBAI");
        Zone[8] = new ListItem("NCR/DELHI");
        Zone[9] = new ListItem("PUNE");

        return Zone;
    }

    public static DataTable CreatePharmaVendorCache()
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT VENDORCODE,VENDORNAME FROM PHVENDOR WHERE ENTITYCODE=:vENTITYCODE AND STATUS=:vSTATUS";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode);
        cmd.Parameters.Add("@vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cachkey = "PHVendor_" + entitycode;
        HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        return dt;
    }

    public static DataTable GetPHCatalog(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT a.AID,a.ANAME,a.GNAME,a.INITIALSTOCK,b.SOLDSTOCK,(b.INITIALSTOCK+b.RECEIVEDSTOCK+b.REFUNDSTOCK-(b.SOLDSTOCK+b.EXPIREDSTOCK)-(NVL(c.SOLDQTY,0)+NVL(c.LOSTQTY,0))) CURRENTSTOCK,b.EXPIREDSTOCK,a.MINREQSTOCK,a.STATUS,a.LICNO,a.DRUGSTRENGTH,a.DESCRIPTION,a.PRICE,CASE WHEN (a.DISCOUNT>0 AND (SYSDATE BETWEEN a.DISCPRDFR AND a.DISCPRDTO+1)) THEN DISCOUNT ELSE 0 END DISCOUNT,CASE WHEN (a.DISCOUNT>0 AND (SYSDATE BETWEEN a.DISCPRDFR AND a.DISCPRDTO+1)) THEN (a.PRICE-(a.PRICE*a.DISCOUNT/100)) ELSE a.PRICE END DISC_PRICE,a.MINORDER,a.MAXORDER,a.CATEGORY,CASE WHEN d.QTYCOMPUTETYPE IS NULL THEN 'N' ELSE d.QTYCOMPUTETYPE END QTYCOMPUTETYPE,NVL(a.PICSPERORDER,1) PACKING FROM PHPRODUCTCATALOG b,PHARTICLETYPE d RIGHT OUTER JOIN PHPRODUCTINFO a ON (d.ARTICLETYPE=a.CATEGORY) LEFT OUTER JOIN PHSTOCKADJUST c ON (a.AID=c.AID) WHERE a.AID=b.AID AND a.ENTITYCODE=:vENTITYCODE AND STATUS=:vSTATUS ORDER BY LOWER(ANAME)";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode);
        cmd.Parameters.Add("@vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);
        string cachkey = "PHCatalog_" + entitycode;
        HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        return dt;
    }

    public static ListItem[] GetPharmaStatus()
    {
        ListItem[] pharma = new ListItem[7];
        pharma[0] = new ListItem("Select Status");
        pharma[1] = new ListItem("Requested");
        pharma[2] = new ListItem("Accepted");
        pharma[3] = new ListItem("No Delivery");
        pharma[4] = new ListItem("Delivered");
        pharma[5] = new ListItem("Refunded");
        pharma[6] = new ListItem("Cancel");

        return pharma;
    }

    public static string OrderPharmacy()
    {
        string userid = HttpContext.Current.Session["userid"].ToString();
        string sessionid = HttpContext.Current.Session.SessionID.ToString();
        string cachekey = sessionid + "_phOrderData";
        DataTable AppDataTable = (DataTable)HttpRuntime.Cache[cachekey];
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        OracleCommand OrdCmd = null;
        bool emailSend = false;
        string App_time = "";
        string apptid = "";
        string msg = "";
        int flag = 2;

        conn.Open();
        OrdCmd = conn.CreateCommand();
        OrdCmd.CommandType = CommandType.StoredProcedure;
        OrdCmd.CommandText = "HCON_PHARMAORDER.ORDERPHARMACY";

        DataRow AppDR = AppDataTable.Rows[0];

        string cusname = AppDR["CUS_NAME"].ToString().Trim();
        string tomobile = AppDR["MOBILE"].ToString().Trim();
        string email = AppDR["EMAIL"].ToString().Trim();
        string orderid = AppDR["ORDERID"].ToString().Trim();
        string entiyname = AppDR["ENTITYNAME"].ToString().Trim();
        string reqitems = AppDR["REQ_ITEM"].ToString().Trim();
        string qty = AppDR["REQ_QUANTITY"].ToString().Trim();
        string price = AppDR["ITEM_COST"].ToString().Trim();
        string discount = AppDR["ITEM_DISCOUNT"].ToString().Trim();
        string aname = AppDR["ITEM_NAME"].ToString().Trim();

        OrdCmd.Parameters.Add("@ORDERID_VAR", AppDR["ORDERID"].ToString());
        OrdCmd.Parameters.Add("@CUS_NAME_VAR", AppDR["CUS_NAME"].ToString());
        OrdCmd.Parameters.Add("@CUS_PHARMAID_VAR", AppDR["CUS_PHARMAID"].ToString());
        OrdCmd.Parameters.Add("@ADDRESS_VAR", AppDR["ADDRESS"].ToString());

        OrdCmd.Parameters.Add("@CITY_VAR", AppDR["CITY"].ToString());
        OrdCmd.Parameters.Add("@PINCODE_VAR", AppDR["PINCODE"].ToString());
        OrdCmd.Parameters.Add("@LANDMARK1_VAR", AppDR["LANDMARK1"].ToString());
        OrdCmd.Parameters.Add("@MOBILE_VAR", AppDR["MOBILE"].ToString());
        OrdCmd.Parameters.Add("@PHONE_VAR", AppDR["PHONE"].ToString());
        OrdCmd.Parameters.Add("@EMAIL_VAR", AppDR["EMAIL"].ToString());
        OrdCmd.Parameters.Add("@REQ_ITEM_VAR", AppDR["REQ_ITEM"].ToString());
        OrdCmd.Parameters.Add("@REQ_QUANTITY_VAR", AppDR["REQ_QUANTITY"].ToString());
        OrdCmd.Parameters.Add("@STRENGTH_VAR", AppDR["STRENGTH"].ToString());

        OrdCmd.Parameters.Add("@PRE_DOCTOR_VAR", AppDR["PRE_DOCTOR"].ToString());
        OrdCmd.Parameters.Add("@PRE_FILE_VAR", AppDR["PRE_FILE"].ToString());
        OrdCmd.Parameters.Add("@FILE_REMARKS_VAR", AppDR["FILE_REMARKS"].ToString());

        OrdCmd.Parameters.Add("@STATUS_VAR", AppDR["STATUS"].ToString());
        OrdCmd.Parameters.Add("@SCHED_BY_VAR", userid);
        OrdCmd.Parameters.Add("@ENTITYCODE_VAR", AppDR["ENTITYCODE"].ToString());
        OrdCmd.Parameters.Add("@LOCATION_VAR", AppDR["LOCATION"].ToString());
        OrdCmd.Parameters.Add("@GROUPCOE_VAR", AppDR["GROUPCOE"].ToString());
        OrdCmd.Parameters.Add("@ORDERTYPE_VAR", flag);
        OrdCmd.Parameters.Add("@TOTALCOST_VAR", flag);
        OrdCmd.Parameters.Add("@ITEM_COST_VAR", price);
        OrdCmd.Parameters.Add("@ITEM_DISCOUNT_VAR", discount);
        OrdCmd.Parameters.Add("@ITEM_NAME_VAR", aname);

        OrdCmd.Parameters.Add("@PID_VAR", "");
        OrdCmd.Parameters.Add("@HID_VAR", "");
        OrdCmd.Parameters.Add("@PTYPE_VAR", "");
        OrdCmd.Parameters.Add("@MDID_VAR", "");
        OrdCmd.Parameters.Add("@DOSAGE_VAR", "");
        OrdCmd.Parameters.Add("@DOSAGEPRD_VAR", "");

        OrdCmd.Parameters.Add("@PRES_NOTES_VAR", "");
        OrdCmd.Parameters.Add("@ORDER_REMARKS_VAR", "");
        OrdCmd.Parameters.Add("@DRUGREMARKS_VAR", "");
        OrdCmd.Parameters.Add("@CATEGORY_VAR", "");

        OrdCmd.ExecuteNonQuery();
        conn.Close();

        HttpRuntime.Cache.Remove(cachekey);
        msg = "Pharmacy Order for " + cusname + " is Submitted !!";
        emailSend = true;

        if (emailSend)
        {
            try
            {
                String[] items = aname.Split('|');
                String[] quantity = qty.Split('|');
                string req_item = "";
                for (int i = 0; i < items.Length; i++)
                {
                    req_item = req_item + "," + items[i] + " - " + quantity[i];
                }

                if (tomobile.Length > 9)
                {
                    string smsmessage = "CUSTOMER: " + cusname +
                                       "\nORDER ID: " + orderid +
                                          "\nPHARMACY: " + entiyname +
                   "\nITEMS: " + req_item.Trim(',') +
                   "\nPOWERED BY www.remedinet.com";
                    string sender = "ePharmacy";
                    Helper.SMSGen(tomobile, smsmessage, sender);
                }
                if (email.Length > 3)
                {
                    string cc = "";
                    string subject = "Pharmacy Order Status";
                    string message = "CUSTOMER: " + cusname +
                                       "\nORDER ID: " + orderid +
                                          "\nPHARMACY: " + entiyname +
                   "\nITEMS: " + req_item.Trim(',') +
                   "\nPOWERED BY www.remedinet.com";

                    string disclaimer = "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                              "POWERED BY REMEDINET TECHNOLOGIES PRIVATE LIMITED (www.remedinet.com).\n\n\n" +
                              "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                    message = message + disclaimer;
                    Helper.EmailGenerator(email, cc, subject, message);
                }
            }
            catch
            {

            }
            finally
            {
                // return msg;
            }
        }
        else
        {
            msg = "Request Cannot be Submitted";
        }

        return msg;
    }

    public static void GetConsultant(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        //string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        //string sql = "SELECT a.consultantid,( a.firstname || ' ' || a.secondname) AS CONSULTANTNAME,c.HOSPNAME,a.SPECIALITY SPECIALITYNAME,a.city FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b,MASTERHOSPITAL c where a.CONSULTANTID=b.CONSULTANTID and b.HOSPCODE=c.HOSPCODE and b.HOSPCODE=:vENTITYCODE order by a.firstname asc";

        string sql = "SELECT a.consultantid,( a.firstname || ' ' || a.secondname) AS CONSULTANTNAME,a.SPECIALITY AS MEDICALSPECIALITY,a.SUBSPECIALITY,a.MOBILE,CASE WHEN a.CON_STATUS='N' THEN 'N' ELSE 'Y' END CON_STATUS FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE b.HOSPCODE=:vHOSPCODE AND a.CONSULTANTID=b.CONSULTANTID ORDER BY LOWER(a.firstname) ASC";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cachekey = entitycode + "_CONSULTANTS";
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }

    public static ListItem[] GetServiceBill()
    {
        ListItem[] ServiceBill = new ListItem[134];

        ServiceBill[0] = new ListItem(" Select Service", "0");
        ServiceBill[1] = new ListItem("Room Rent", "1");
        ServiceBill[2] = new ListItem("Nursing Charges", "2");
        ServiceBill[3] = new ListItem("ICU Charges", "3");
        ServiceBill[4] = new ListItem("ICU Nursing Charges", "4");
        ServiceBill[5] = new ListItem("Labour Room Charges", "5");
        ServiceBill[6] = new ListItem("Post operative Charges", "6");
        ServiceBill[7] = new ListItem("Specialist", "7");
        ServiceBill[8] = new ListItem("Visit Charges", "8");
        ServiceBill[9] = new ListItem("DMO Charges", "9");
        ServiceBill[10] = new ListItem("Medical Attendance", "10");
        ServiceBill[11] = new ListItem("Duty Doctors", "11");
        ServiceBill[12] = new ListItem("Surgeon Charges", "12");
        ServiceBill[13] = new ListItem("Asistant Surgeon", "13");
        ServiceBill[14] = new ListItem("Anaesthaetist Charges", "14");
        ServiceBill[15] = new ListItem("Other Consultation Charges", "15");
        ServiceBill[16] = new ListItem("X-Ray", "16");
        ServiceBill[17] = new ListItem("ECG", "17");
        ServiceBill[18] = new ListItem("USG", "18");
        ServiceBill[19] = new ListItem("MRI/CT/PET", "19");
        ServiceBill[20] = new ListItem("HPE", "20");
        ServiceBill[21] = new ListItem("LAB", "21");
        ServiceBill[22] = new ListItem("Haematology", "22");
        ServiceBill[23] = new ListItem("Other Diagnostic Materials", "23");
        ServiceBill[24] = new ListItem("OT Consumables", "24");
        ServiceBill[25] = new ListItem("Consumables", "25");
        ServiceBill[26] = new ListItem("Implants", "26");
        ServiceBill[27] = new ListItem("Miscellaneous Pharmacy Bills", "27");
        ServiceBill[28] = new ListItem("Artificial Limbs", "28");
        ServiceBill[29] = new ListItem("External Durable Appliances", "29");
        ServiceBill[30] = new ListItem("IV Fluids", "30");
        ServiceBill[31] = new ListItem("Operation Charges", "31");
        ServiceBill[32] = new ListItem("Instrument Charges", "32");
        ServiceBill[33] = new ListItem("Surgery Charges", "33");
        ServiceBill[34] = new ListItem("Other Surgical Items", "34");
        ServiceBill[35] = new ListItem("Dialysis Charges", "35");
        ServiceBill[36] = new ListItem("Chemotherapy", "36");
        ServiceBill[37] = new ListItem("Radiotherapy", "37");
        ServiceBill[38] = new ListItem("Admission", "38");
        ServiceBill[39] = new ListItem("Administration", "39");
        ServiceBill[40] = new ListItem("Service Charges", "40");
        ServiceBill[41] = new ListItem("Telephone Charges", "41");
        ServiceBill[42] = new ListItem("Diet Charges", "42");
        ServiceBill[43] = new ListItem("Ambulance Charges", "43");
        ServiceBill[44] = new ListItem("Procedure Charges", "44");
        ServiceBill[45] = new ListItem("MLC Charges", "45");
        ServiceBill[46] = new ListItem("Phototherapy", "46");
        ServiceBill[47] = new ListItem("Physiotherapy", "47");
        ServiceBill[48] = new ListItem("Dressing", "48");
        ServiceBill[49] = new ListItem("Nebulization", "49");
        ServiceBill[50] = new ListItem("Oxygen Charges", "50");
        ServiceBill[51] = new ListItem("Monitor Charges", "51");
        ServiceBill[52] = new ListItem("Ventilator Charges", "52");
        ServiceBill[53] = new ListItem("Miscellaneous Charges", "53");
        ServiceBill[54] = new ListItem("Establishment Charges", "54");
        ServiceBill[55] = new ListItem("Other Miscellaneous Charges", "55");
        ServiceBill[56] = new ListItem("Documentation Charges", "56");
        ServiceBill[57] = new ListItem("TPA Charges", "57");
        ServiceBill[58] = new ListItem("Surcharges", "58");
        ServiceBill[59] = new ListItem("Luxury Tax", "59");
        ServiceBill[60] = new ListItem("Other Taxes Levied By Hospital", "60");

        ServiceBill[61] = new ListItem("Physiotherapy: Antenatal Programme", "61");
        ServiceBill[62] = new ListItem("Physiotherapy: Bedside Limb P.T.", "62");
        ServiceBill[63] = new ListItem("Physiotherapy: Cervical Traction (C.T.)", "63");
        ServiceBill[64] = new ListItem("Physiotherapy: Chest Physiotherapy", "64");
        ServiceBill[65] = new ListItem("Physiotherapy: Combination Therapy", "65");
        ServiceBill[66] = new ListItem("Physiotherapy: Crutch Rent", "66");
        ServiceBill[67] = new ListItem("Physiotherapy: Cryotherapy", "67");
        ServiceBill[68] = new ListItem("Physiotherapy: Day Care Physiotherapy", "68");
        ServiceBill[69] = new ListItem("Physiotherapy: Electro + Exersise", "69");
        ServiceBill[70] = new ListItem("Physiotherapy: Exersise - Active", "70");
        ServiceBill[71] = new ListItem("Physiotherapy: Exersise - Active and Passive", "71");
        ServiceBill[72] = new ListItem("Physiotherapy: Exersise - Passive", "72");
        ServiceBill[73] = new ListItem("Physiotherapy: Gait Training", "73");
        ServiceBill[74] = new ListItem("Physiotherapy: Interferential Therapy", "74");
        ServiceBill[75] = new ListItem("Physiotherapy: Infra Red Radiation", "75");
        ServiceBill[76] = new ListItem("Physiotherapy: Lumber Traction", "76");
        ServiceBill[77] = new ListItem("Physiotherapy: Leg Traction", "77");
        ServiceBill[78] = new ListItem("Physiotherapy: Mobilisation", "78");
        ServiceBill[79] = new ListItem("Physiotherapy: Parrafin Wax Bath", "79");
        ServiceBill[80] = new ListItem("Physiotherapy: Post Natal Exersise", "80");
        ServiceBill[81] = new ListItem("Physiotherapy: Short Wave Diathermy", "81");
        ServiceBill[82] = new ListItem("Physiotherapy: Stimulation", "82");
        ServiceBill[83] = new ListItem("Physiotherapy: Stimulation and Massage", "83");
        ServiceBill[84] = new ListItem("Physiotherapy: Tens", "84");
        ServiceBill[85] = new ListItem("Physiotherapy: Ultra Sound", "85");
        ServiceBill[86] = new ListItem("Physiotherapy: Walker Training", "86");
        ServiceBill[87] = new ListItem("Physiotherapy: Walker Rent", "87");
        ServiceBill[88] = new ListItem("Physiotherapy: Wheel Chair Moblization", "88");

        ServiceBill[89] = new ListItem("TMT Stress Test", "89");
        ServiceBill[90] = new ListItem("PFT: Pre-Medication Test", "90");
        ServiceBill[91] = new ListItem("PFT: Pre & Post-Medication Test", "91");
        ServiceBill[92] = new ListItem("TreadMill", "92");
        ServiceBill[93] = new ListItem("Echo", "93");
        ServiceBill[94] = new ListItem("Patient Education & Yoga", "94");
        ServiceBill[95] = new ListItem("Diet Lecture", "95");
        ServiceBill[96] = new ListItem("Foot Pressure Study", "96");
        ServiceBill[97] = new ListItem("Vibrotherm", "97");
        ServiceBill[98] = new ListItem("Dopplar Study", "98");
        ServiceBill[99] = new ListItem("Newcans", "99");
        ServiceBill[100] = new ListItem("Nail Trimming", "100");
        ServiceBill[101] = new ListItem("Cheropody", "101");
        ServiceBill[102] = new ListItem("Chappals: Model G-1  Sizes 6 to 11", "102");
        ServiceBill[103] = new ListItem("Chappals: Model G-2  Sizes 6 to 11", "103");
        ServiceBill[104] = new ListItem("Chappals: Model G-3  Sizes 6 to 11", "104");
        ServiceBill[105] = new ListItem("Chappals: Model G-4  Sizes 6 to 11", "105");
        ServiceBill[106] = new ListItem("Chappals: Model G-5  Sizes 6 to 11", "106");
        ServiceBill[107] = new ListItem("Chappals: Model G-6  Sizes 6 to 11", "107");
        ServiceBill[108] = new ListItem("Chappals: Model G-10 Sizes 6 to 11", "108");
        ServiceBill[109] = new ListItem("Chappals: Model G-12  Sizes 6 to 11", "109");
        ServiceBill[110] = new ListItem("Chappals: Model G-21  Sizes 6 to 11", "110");
        ServiceBill[111] = new ListItem("Chappals: Model G-32  Sizes 6 to 11", "111");
        ServiceBill[112] = new ListItem("Chappals: Model G-33  Sizes 6 to 11", "112");
        ServiceBill[113] = new ListItem("Shoes: Model WS-2  Sizes 6 to 11", "113");
        ServiceBill[114] = new ListItem("Shoes: Model WS-7  Sizes 6 to 11", "114");
        ServiceBill[115] = new ListItem("Shoes: Model ES-4   Sizes 6 to 11", "115");
        ServiceBill[116] = new ListItem("Shoes: Model ES-5   Sizes 6 to 11", "116");
        ServiceBill[117] = new ListItem("Shoes: Model ES-6   Sizes 6 to 11", "117");
        ServiceBill[118] = new ListItem("Socks", "118");
        ServiceBill[119] = new ListItem("Insole Sizes 6 to 11", "119");
        ServiceBill[120] = new ListItem("Chappals: Model L-1 Sizes 6 to 11", "120");
        ServiceBill[121] = new ListItem("Chappals: Model L-3 Sizes 6 to 11", "121");
        ServiceBill[122] = new ListItem("Chappals: Model L-4 Sizes 6 to 11", "122");
        ServiceBill[123] = new ListItem("Chappals: Model L-5 Sizes 6 to 11", "123");
        ServiceBill[124] = new ListItem("Chappals: Model L-7 Sizes 6 to 11", "124");
        ServiceBill[125] = new ListItem("Chappals: Model L-8 Sizes 6 to 11", "125");
        ServiceBill[126] = new ListItem("Chappals: Model L-13 Sizes 6 to 11", "126");
        ServiceBill[127] = new ListItem("Chappals: Model L-15 Sizes 6 to 11", "127");
        ServiceBill[128] = new ListItem("Chappals: Model L-16 Sizes 6 to 11", "128");
        ServiceBill[129] = new ListItem("Chappals: Model WS-11  Sizes 6 to 11", "129");
        ServiceBill[130] = new ListItem("Chappals: Model WS-13  Sizes 6 to 11", "130");
        ServiceBill[131] = new ListItem("Customize Charges for Shoes/Chappals", "131");
        ServiceBill[132] = new ListItem("Courier Charges for Shoes/Chappals", "132");

        ServiceBill[133] = new ListItem("Others", "133");

        return ServiceBill;
    }

    public static void CreateServiceBillCache()
    {
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "masterservicebill_" + entityCode;

        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

        string sql = "SELECT * FROM MASTERSERVICE_BILL WHERE HOSPCODE=:vENTITYCODE ORDER BY LOWER(SERVICENAME)";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void GetSurgeonAssocProc(string conId)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT a.CPTCODE,b.DESCRIPTION PROCEDURE,a.RATE1,a.RATE2,a.RATE3,a.RATE4 FROM SURGEON_ASSOC_PROC a,ICD10PCS b WHERE a.CPTCODE=b.ICDCODE AND a.CONSULTANTID=:vCONSULTANTID";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vCONSULTANTID", conId);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = conId + "_AssocProcedureRate";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }

    public static void GetReferrer()
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT refid,refname,mobile FROM MASTER_REFERRER";

        OracleDataAdapter adpt = new OracleDataAdapter(sql, conn);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = "REFERRER";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }
    public static void GetConsultantFees(string conId)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT CONSULTATIONFEES,FEESNOAPPT,REVISITFEES,FEESAFTERPERIOD,SURGERYFEES FROM CONSULTANTFEES WHERE CONSULTANTID=:vCONID";
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        cmd.Parameters.Add("@vCONID", conId);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = conId + "_Fees";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        adpt.Dispose();
        cmd.Dispose();
    }
    public static void GetsanctionedBedStrength(string entitycode)
    {
        OracleConnection con = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string cachkey = "BedStrength_" + entitycode;
        string sql = " SELECT MAXBEDS,CURRENTBEDS FROM HCOMM_BEDSTRENGTH WHERE ENTITYCODE=:vENTITYCODE";
        OracleCommand cmd = new OracleCommand(sql, con);
        cmd.Parameters.Add("@vENTITYCODE", entitycode);
        con.Open();
        OracleDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            string maxcurrent = (Convert.ToString(dr["MAXBEDS"]) + "|" + Convert.ToString(dr["CURRENTBEDS"])).Trim('|');
            HttpRuntime.Cache.Insert(cachkey, maxcurrent, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        con.Close();
    }

    public static string[] GetDirectAdmitData()
    {
        string[] DirectData = new string[5];

        DirectData[0] = "25";
        DirectData[1] = "DIRECT";
        DirectData[2] = "DIRECT";
        DirectData[3] = "DIRECT";
        DirectData[4] = "Out-Patient";

        return DirectData;
    }
    public static void GetAnesthetistFees(string conId)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT ANESTHESIATYPE,RATE1,RATE2,RATE3,RATE4,RATE5 FROM HCOMM_ANESTHETISTFEES WHERE ENTITYCODE=:vENTITYCODE AND CONSULTANTID=:vCONSULTANTID";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        cmd.Parameters.Add("@vCONSULTANTID", conId);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "AnesthetistFees_" + conId;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }
    public static void GetPrintHeaderImage(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT HEADERIMG,FOOTERIMG FROM HCOMMPRINTHEADER WHERE ENTITYCODE=:ENTITYCODE";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@ENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        if (dt.Rows.Count < 1)
        {
            DataRow dr = dt.NewRow();
            dr["HEADERIMG"] = "NoImage";
            dt.Rows.Add(dr);
        }

        string cacheKey = entityCode + "_PrintHeaderImage";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

        adpt.Dispose();
        cmd.Dispose();
    }


    public static void GetHospDCAffCache(string entitycode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT ENABLED FROM HOSP_DCAFFILIATE WHERE ENTITYCODE=:vENTITYCODE";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string enabled = "N";
        if (dt.Rows.Count == 1)
        {
            if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Equals("Y"))
            {
                enabled = "Y";
            }
        }

        string cachkey = "HospDCAff_" + entitycode;
        HttpRuntime.Cache.Insert(cachkey, enabled, null, DateTime.MaxValue, TimeSpan.FromDays(1));
    }

    public static void CreateOTInstrumentsCache(string entityCode, string packageId)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT a.INSTRUMENTID,a.INSTRUMENT,a.DESCRIPTION FROM HCOMM_OTINSTRUMENTS a,HCOMM_OTPACKAGEAFF b WHERE a.INSTRUMENTID=b.INSTRUMENTID AND a.ENTITYCODE=:vENTITYCODE AND b.PACKAGEID=:vPACKAGEID";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        cmd.Parameters.Add("@vPACKAGEID", packageId);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = entityCode + "_" + packageId + "_OTInstruPackage";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateOTPackagesCache(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string sql = "SELECT PACKAGEID,PACKAGENAME,DESCRIPTION,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM HCOMM_OTINSTRUPACKAGE WHERE ENTITYCODE=:vENTITYCODE ORDER BY LOWER(PACKAGENAME)";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = entityCode + "_OTInstruPackage";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateOTNameCache(string entityCode)
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string selectQuery = "SELECT OTID,OTNAME FROM OTINFO WHERE HOSPCODE=:vHOSPCODE AND STATUS='Active' ORDER BY LOWER(OTNAME)";

        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@vHOSPCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = entityCode + "_OT";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateDiagnosticTestCache()
    {
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string selectQuery = "SELECT b.ASSO_TESTID TESTID,(b.SPECIALITY||' - '|| a.DCTESTNAME) DCTESTNAME,b.SPECIALITY,a.DCTESTNAME DCTEST FROM MASTERDCTEST a,HOSP_ASSOC_TEST b WHERE a.DCTESTID=b.ASSO_TESTID AND b.HOSPCODE=:vHOSPCODE AND b.SPECIALITY=a.SPECIALITY";

        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@vHOSPCODE", entityCode);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = entityCode + "_DiagnosticTest";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreatePatientAdmitClassCache(string pid, string hid)
    {
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "AdmitClass_" + pid + "_" + hid;
        string roomType = "R0";

        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

        string sql = "SELECT a.RATEID FROM HCOMM_ROOMRENTMASTER a,PATIENTADMISSION b WHERE a.RID=b.RID AND a.WID=b.WID AND a.ENTITYCODE=b.HOSPCODE AND a.ENTITYCODE=:vENTITYCODE AND b.PID=:vPID";

        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        cmd.Parameters.Add("@vPID", pid);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        cmd.Dispose();
        da.Dispose();

        if (dt.Rows.Count > 0)
        {
            roomType = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }
        HttpRuntime.Cache.Insert(cacheKey, roomType, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateBioMicroLabTestsCache()
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT CHKID,TESTNAME,TESTNAME1,LAB FROM (SELECT CHKID,TESTNAME,TESTNAME TESTNAME1,'Micro-Biology' LAB FROM BACTLABMASTER WHERE HOSPCODE=:vHOSPCODE AND ACTIVE='Y' UNION ALL SELECT REPLACE(CHKID,'cb','') CHKID,PARAMETER TESTNAME,CATEGORY||' - '||PARAMETER TESTNAME1,'Bio-Chemistry' LAB FROM BIOMASTER WHERE HOSPCODE=:vHOSPCODE AND ACTIVE='Y' UNION ALL SELECT PACKAGEID CHKID,PACKAGENAME TESTNAME,PACKAGENAME TESTNAME1,'package' LAB FROM H_LABTESTPACKAGE WHERE ENTITYCODE=:vHOSPCODE AND ACTIVE='Y') ORDER BY LOWER(TESTNAME)";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vHOSPCODE", entitycode);
        cmd.Parameters.Add("@vHOSPCODE", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        cmd.Dispose();
        adpt.Dispose();

        string cachekey = "BioMicroLabTests_" + entitycode;
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateEntityCorporateCache()
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT CORPCODE,CORPNAME FROM CORPORATE_ENTITY WHERE ENTITYCODE=:vENTITYCODE ORDER BY LOWER(CORPNAME)";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        cmd.Dispose();
        adpt.Dispose();

        DataRow dRow = dt.NewRow();
        dRow["CORPCODE"] = "0";
        dRow["CORPNAME"] = "Select Corporate";
        dt.Rows.InsertAt(dRow, 0);

        string cachekey = "EntityCorporate_" + entityCode;
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateBillPkgNameCache()
    {
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT PACKAGEID,PACKAGENAME FROM HCOMM_BILLPACKAGE WHERE ENTITYCODE=:vENTITYCODE AND STATUS=:vSTATUS";
        OracleCommand cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add("@vENTITYCODE", entityCode);
        cmd.Parameters.Add("@vSTATUS", "Y");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        cmd.Dispose();
        adpt.Dispose();

        DataRow dRow = dt.NewRow();
        dRow["PACKAGEID"] = "0";
        dRow["PACKAGENAME"] = "Select Bill Package";
        dt.Rows.InsertAt(dRow, 0);

        string cachekey = "hCommBillPkgName_" + entityCode;
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateIVFEnableCheckCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT CASE WHEN COUNT(TESTID)>0 THEN 'y' ELSE 'n' END IVF_ENABLED FROM H_IVFHORMONEMASTER WHERE ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        cmd.Dispose();
        da.Dispose();

        string enabled = "n";

        if (dt.Rows.Count > 0)
        {
            enabled = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }
        cmd.Dispose();
        da.Dispose();

        string cacheKey = "HMS_IVFEnable_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, enabled, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    // For Medical Diagnosis Management - Master Data

    public static void CreateSubjectiveDiagnosisCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT a.DIAGID,a.DIAG_SUBJECTIVE,a.SPECIALITY,b.SPECIALITYNAME,a.DIAG_DESC FROM H_MEDICALDIAG_SUB a,MEDICALSPECIALITY b WHERE a.SPECIALITY=b.SPECIALITYID AND a.ENTITYCODE=? ORDER BY b.SPECIALITYNAME,LOWER(a.DIAG_SUBJECTIVE)";

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_MedicalDiagSub_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateObjectiveDiagnosisCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT a.DIAGID,a.DIAG_OBJECTIVE,a.SPECIALITY,b.SPECIALITYNAME,a.DIAG_DESC FROM H_MEDICALDIAG_OBJ a,MEDICALSPECIALITY b WHERE a.SPECIALITY=b.SPECIALITYID AND a.ENTITYCODE=? ORDER BY b.SPECIALITYNAME,LOWER(a.DIAG_OBJECTIVE)";

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_MedicalDiagObj_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateMedicalBodyPartCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT a.BODYPARTID,a.BODYPART,a.SPECIALITY,b.SPECIALITYNAME FROM H_MEDICAL_BODYPART a,MEDICALSPECIALITY b WHERE a.SPECIALITY=b.SPECIALITYID AND a.ENTITYCODE=? ORDER BY b.SPECIALITYNAME,a.BODYPART";

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_MedicalBodyPart_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateMedicalBodySubPartCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT a.BODYSUBPARTID,a.BODYSUBPART,c.BODYPARTID,c.BODYPART,a.SPECIALITY,b.SPECIALITYNAME FROM H_MEDICAL_BODYSUBPART a,MEDICALSPECIALITY b,H_MEDICAL_BODYPART c WHERE a.SPECIALITY=b.SPECIALITYID AND a.BODYPART=c.BODYPARTID AND a.ENTITYCODE=? ORDER BY b.SPECIALITYNAME,c.BODYPART,a.BODYSUBPART";

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_MedicalBodySubPart_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateMedicalBodyPartImageCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT a.IMAGEID,a.IMAGE,a.SPECIALITY,b.SPECIALITYNAME,c.BODYPARTID,c.BODYPART,d.BODYSUBPARTID,d.BODYSUBPART FROM MEDICALSPECIALITY b,H_MEDICAL_BODYPART c,H_MEDICAL_BODYPARTIMAGE a LEFT OUTER JOIN H_MEDICAL_BODYSUBPART d ON (a.BODYSUBPART=d.BODYSUBPARTID) WHERE a.SPECIALITY=b.SPECIALITYID AND a.BODYPART=c.BODYPARTID AND a.ENTITYCODE=? ORDER BY b.SPECIALITYNAME,c.BODYPART,d.BODYSUBPART";

        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_MedicalBodyPartImage_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateSpecialitySegmentCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT b.SEGMENTID,b.SEGMENTS,b.SPECIALITY,a.SPECIALITYNAME FROM MEDICALSPECIALITY a,H_SPECIALITYSEGMENTS b WHERE b.ENTITYCODE=? AND a.SPECIALITYID=b.SPECIALITY";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_SpecialitySegments_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    //For Integrated Scheduling 

    public static void CreateIntegratedSchUnitConsultantCache(string entityCode)
    {
        string selectQry = "SELECT a.CONSULTANTID,a.SUBSPECIALITY FROM MASTERCONSULTANT a,AFF_CONSULTANT_HOSP b WHERE a.CONSULTANTID=b.CONSULTANTID AND a.SPECIALITY='OPTHALMOLOGY' AND a.SUBSPECIALITY IN ('A R UNIT','REFRACTION UNIT','CONSULTATION UNIT') AND (a.CON_STATUS IS NULL OR a.CON_STATUS='Y') AND b.HOSPCODE=?";
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        da.Dispose();
        cmd.Dispose();

        string cacheARUnit = entityCode + "_Consultant_ARUnit";
        string cacheRUnit = entityCode + "_Consultant_RUnit";
        string cacheConsultUnit = entityCode + "_Consultant_ConsultUnit";

        string ARUnit = "|";
        string RUnit = "|";
        string ConsultUnit = "|";

        int rowCnt = dt.Rows.Count;
        string subSpeciality = "";

        for (int i = 0; i < rowCnt; i++)
        {
            subSpeciality = Convert.ToString(dt.Rows[i].ItemArray.GetValue(1));
            if (subSpeciality.Equals("A R UNIT"))
            {
                ARUnit += Convert.ToString(dt.Rows[i].ItemArray.GetValue(0)) + "|";
            }
            else if (subSpeciality.Equals("REFRACTION UNIT"))
            {
                RUnit += Convert.ToString(dt.Rows[i].ItemArray.GetValue(0)) + "|";
            }
            else if (subSpeciality.Equals("CONSULTATION UNIT"))
            {
                ConsultUnit += Convert.ToString(dt.Rows[i].ItemArray.GetValue(0)) + "|";
            }
        }

        HttpRuntime.Cache.Insert(cacheARUnit, ARUnit, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        HttpRuntime.Cache.Insert(cacheRUnit, RUnit, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        HttpRuntime.Cache.Insert(cacheConsultUnit, ConsultUnit, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateIntegratedSchEnableCache(string entityCode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string selectQry = "SELECT VSTATUS FROM ENTITY_INTEGRATEDSCHEDULE WHERE ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string status = "N";
        if (dt.Rows.Count > 0)
        {
            status = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }

        string Cachekey = entityCode + "_IntegratedSchEnabled";
        HttpRuntime.Cache.Insert(Cachekey, status, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateIntegratedSchDurationCache(string entitycode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string selectQry = "SELECT (AR_R_UNIT || '|' || R_CONSULT_UNIT) DURATION FROM ENTITY_INTEGRATEDSCHDURATION WHERE ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string duration = "|";
        if (dt.Rows.Count > 0)
        {
            duration = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }
        string CacheKey = entitycode + "_IntegratedSchDuration";
        HttpRuntime.Cache.Insert(CacheKey, duration, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateSpecialityLabTestCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT b.TESTID,b.LABTEST,b.SPECIALITY,a.SPECIALITYNAME ,b.TESTDESC,b.NORMALRANGE,b.RATE1,b.RATE2,b.RATE3,b.RATE4,b.RATE5,b.RATE5 FROM MEDICALSPECIALITY a,H_SPECIALITY_LABTEST b WHERE a.SPECIALITYID=b.SPECIALITY AND b.ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cacheKey = "HMS_SpecialityLabTest_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }
    public static void CreateSpecialityLabSubCategoryCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT c.SUBTESTID,c.SUBCATEGORY,c.SPECIALITY,a.SPECIALITYNAME,c.TESTID,b.LABTEST,c.NORMALRANGE FROM MEDICALSPECIALITY a,H_SPECIALITY_LABTEST b,H_SPECIALITY_LABSUBCATEGORY c WHERE a.SPECIALITYID=b.SPECIALITY AND b.TESTID=c.TESTID AND b.ENTITYCODE=c.ENTITYCODE AND c.ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ENTITYCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string cahceKey = "HMS_SpecialityLabSubCategory_" + entityCode;
        HttpRuntime.Cache.Insert(cahceKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateSpecialityEMRHeaderCache(string mdId)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string sql = "SELECT b.HEADER_UNIT1,b.HEADER_UNIT2,b.HEADER_UNIT3,a.SPECIALITYID MDID FROM SPECIALITY_EMRHEADER b,MEDICALSPECIALITY a WHERE a.SPECIALITYID=b.MDID AND b.MDID=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MDID", mdId);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count < 1)
        {
            DataRow dRow = dt.NewRow();
            dRow["MDID"] = mdId;
            dt.Rows.Add(dRow);
        }

        string cacheKey = "HMS_SpecialityEMRHeader_" + mdId;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateConsultantUnitCache(string conId)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string selectQry = "SELECT SUBSPECIALITY FROM MASTERCONSULTANT WHERE CONSULTANTID=?";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("@vCONSULTANTID", conId);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string subSpeciality = "|";
        if (dt.Rows.Count > 0)
        {
            subSpeciality = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
        }
        string CacheKey = conId + "_ConsultantSubSpeciality";
        HttpRuntime.Cache.Insert(CacheKey, subSpeciality, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreatePharmacyArticleTypeCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string selectQry = "SELECT ARTICLETYPE,CASE WHEN (QTYCOMPUTETYPE='N' OR QTYCOMPUTETYPE IS NULL) THEN 'Multiple' ELSE QTYCOMPUTETYPE END QTYCOMPUTETYPE FROM PHARTICLETYPE ORDER BY ARTICLETYPE";
        OleDbDataAdapter da = new OleDbDataAdapter(selectQry, conn);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string CacheKey = "PharmacyArticleType";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void GetMicroBiologyTest()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT CHKID,TESTNAME,COST,COST2,COST3,COST4,COST5 FROM BACTLABMASTER WHERE HOSPCODE=? AND ACTIVE='Y' ORDER BY LOWER(TESTNAME)";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        da.Dispose();
        cmd.Dispose();

        string CacheKey = entityCode + "HMS_MicroBiologyTests";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void GetBioChemistryTest()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT * FROM BIOMASTER WHERE HOSPCODE=? AND ACTIVE='Y' ORDER BY LOWER(CATEGORY),LOWER(PARAMETER)";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        da.Dispose();
        cmd.Dispose();

        string CacheKey = entityCode + "HMS_BioChemistryTests";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateLabPackageItemsCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        //string selectQry = "SELECT a.PACKAGEID,a.TESTID,CASE WHEN a.LAB='Micro-Biology' THEN b.TESTNAME ELSE a.TESTNAME END TESTNAME,a.LAB,a.PACKAGENAME FROM (SELECT a.PACKAGEID,b.TESTID,CASE WHEN INSTR(b.TESTID,'cb')>0 THEN c.PARAMETER END TESTNAME,CASE WHEN INSTR(b.TESTID,'cb')>0 THEN 'Bio-Chemistry' ELSE 'Micro-Biology' END LAB,a.PACKAGENAME FROM H_LABTESTPACKAGE a,H_LABTESTPACKAGEITEM b LEFT OUTER JOIN BIOMASTER c ON (b.TESTID=c.CHKID AND c.HOSPCODE=?) WHERE a.PACKAGEID=b.PACKAGEID AND a.ENTITYCODE=?) a LEFT OUTER JOIN BACTLABMASTER b ON (a.TESTID=b.CHKID AND b.HOSPCODE=?) ORDER BY PACKAGEID";
        string selectQry = "SELECT a.PACKAGEID,a.TESTID,CASE WHEN a.LAB='Micro-Biology' THEN b.TESTNAME ELSE a.TESTNAME END TESTNAME,a.LAB,a.PACKAGENAME FROM (SELECT a.PACKAGEID,b.TESTID,CASE WHEN INSTR(b.TESTID,'cb')>0 THEN c.PARAMETER END TESTNAME,CASE WHEN INSTR(b.TESTID,'cb')>0 THEN 'Bio-Chemistry' ELSE 'Micro-Biology' END LAB,a.PACKAGENAME,b.ITEMORDER FROM H_LABTESTPACKAGE a,H_LABTESTPACKAGEITEM b LEFT OUTER JOIN BIOMASTER c ON (b.TESTID=c.CHKID AND c.HOSPCODE=?) WHERE a.PACKAGEID=b.PACKAGEID AND a.ENTITYCODE=?) a LEFT OUTER JOIN BACTLABMASTER b ON (a.TESTID=b.CHKID AND b.HOSPCODE=?) ORDER BY PACKAGEID,ITEMORDER";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        da.Dispose();
        cmd.Dispose();

        string CacheKey = entityCode + "HMS_LabTestPackageItems";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void GetMicroLabAntibioticSensitivity()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string selectQry = "SELECT DRUGNAME,DRUGID FROM H_MICROLAB_DRUGS WHERE ENTITYCODE=? ORDER BY LOWER(DRUGNAME)";
        OleDbCommand cmd = new OleDbCommand(selectQry, conn);
        cmd.Parameters.AddWithValue("vHOSPCODE", entityCode);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        DataRow dRow = dt.NewRow();
        dRow[0] = "Select";
        dt.Rows.InsertAt(dRow, 0);

        string cacheKey = "HMS_MicorLab_Drugs_" + entityCode;
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void EmailGenerator(string to, string cc, string subject, string message)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];

        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            Helper.CreateEntitySMSMessageCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
        if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)).Length > 2)
        {
            int index = message.IndexOf("POWERED BY ");
            if (index > 0)
            {
                string hspower = message.Substring(index);
                message = message.Substring(0, index) + Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)) + "<br/>" + hspower;
            }
        }

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;
        mail.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        try
        {
            smtp.Send(mail);
        }
        catch (Exception ex)
        {

        }
        finally
        {
        }
    }

    public static void CreateUserRoleCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string selectQry = "SELECT ROLE,ENTITYTYPE FROM ENTITY_URL_VIEW ORDER BY LOWER(ROLE)";
        OleDbDataAdapter da = new OleDbDataAdapter(selectQry, conn);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string CacheKey = "MasterUserRoles";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

        da.Dispose();
    }

    public static void CreateWebFormsCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string sql = "SELECT FORMID,FORMNAME,FORMLOCATION,ENTRYBY,ENTRYDT,TO_CHAR(ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT1 FROM MASTER_WEBFORM ORDER BY LOWER(FORMNAME)";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string CacheKey = "HSPPN_WebForms";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

        da.Dispose();
        cmd.Dispose();
    }

    public static void CreateControlIdCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string sql = "SELECT a.FORMNAME,b.*,TO_CHAR(b.ENTRYDT,'dd/MM/yyyy HH:MI:SS AM') ENTRYDT1 FROM  MASTER_WEBFORM a,MASTER_WEBCONTROL b WHERE a.FORMID=b.FORMID ORDER BY LOWER(FORMNAME),LOWER(WEBCONTROLID)";

        OleDbCommand cmd = new OleDbCommand(sql, conn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string CacheKey = "HSPPN_WebControlIds";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

        da.Dispose();
        cmd.Dispose();
    }

    public static void CreateRBAuthorizationCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string sql = "SELECT a.*,b.FORMNAME,c.WEBCONTROLID,d.ENTITYTYPE_DISPLAY AS ENTITYTYPEDISPLAY,e.ENTITYNAME FROM MASTER_FORM_AUTHORIZATION a,MASTER_WEBFORM b,MASTER_WEBCONTROL c,ENTITYTYPEINFORMATION d, HSENTITY_VIEW e WHERE a.FORMID=b.FORMID AND a.CONTROLID=c.CONTROLID AND a.ENTITYTYPE=d.ENTITYTYPE AND a.ENTITYCODE=e.ENTITYCODE ORDER BY d.ENTITYTYPE_DISPLAY,a.USERROLE,LOWER(b.FORMNAME),LOWER(c.WEBCONTROLID)";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        string CacheKey = "HSPPN_RoleBasedAuthorization";
        HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);

        da.Dispose();
        cmd.Dispose();
    }

    public static void CreateCourierCompanyCache()
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string sql = "SELECT COURIERID,COURIERNAME FROM COURIER_COMPANY WHERE ENTITYCODE=? AND STATUS=? ORDER BY LOWER(COURIERNAME)";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
        cmd.Parameters.AddWithValue("@vSTATUS", "Active");
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cachekey = "CourierCompany_" + entitycode;
        HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

    public static void CreateHospAffPayerCache(string entitycode)
    {
        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
        string sql = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN (SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?)";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
        OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        string cacheKey = entitycode + "_AFF";
        HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
    }

}