using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for ExtendedClaimsBO
/// </summary>
public class ExtendedClaimsBO
{
	public ExtendedClaimsBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    private string _HID = string.Empty;
    private string _FINALDIAG = string.Empty;
    private string _PKGNAME_CODE = string.Empty;

    private string _PROVIDER_REMRKS  = string.Empty;
    private string _COPAYMNET = string.Empty;
    private string _PACKAGE_APL = string.Empty;
    private string _CLAIMVAL_REMRKS = string.Empty;

    private string _RENTDETAILS = string.Empty;
    private string _RENT_BILLAMNT = string.Empty;
    private string _RENT_ISPKG = string.Empty;
    private string _RENT_PKGCONF = string.Empty;
    
    private double _RENT_PAYABLE = 0;
    private double _RENT_NPAYABLE = 0;
    private string _RENT_PREMARKS = string.Empty;
    private string _NURSINGDETAILS = string.Empty;

    private double _NURSING_BILLAMNT = 0;
    private string _NURSING_ISPKG = string.Empty;
    private string _NURSING_PKGCONF = string.Empty;
    private double _NURSING_PAYABLE = 0;

    private double _NURSING_NPAYABLE = 0;
    private string _NURSING_PREMARKS = string.Empty;
    private string _ICUDETAILS = string.Empty;
    private double _ICU_BILLAMNT = 0;

    private string _ICU_ISPKG = string.Empty;
    private string _ICU_PKGCONF = string.Empty;
    private double _ICU_PAYABLE = 0;
    private double _ICU_NPAYABLE = 0;

    private string _ICU_PREMARKS = string.Empty;
    private string _ICUNURSEDETAILS = string.Empty;
    private double _ICUNURSE_BILLAMNT = 0;
    private string _ICUNURSE_ISPKG = string.Empty;

    private string _ICUNURSE_PKGCONF = string.Empty;
    private double _ICUNURSE_PAYABLE = 0;
    private double _ICUNURSE_NPAYABLE = 0;
    private string _ICUNURSE_PREMARKS = string.Empty;
    
    private string _LROOMDETAILS = string.Empty;
    private double _LROOM_BILLAMNT = 0;
    private string _LROOM_ISPKG = string.Empty;
    private string _LROOM_PKGCONF = string.Empty;

    private double _LROOM_PAYABLE = 0;
    private double _LROOM_NPAYABLE = 0;
    private string _LROOM_PREMARKS = string.Empty;
    private string _POSTOPDETAILS = string.Empty;

    private double _POSTOP_BILLAMNT = 0;
    private string _POSTOP_ISPKG = string.Empty;
    private string _POSTOP_PKGCONF = string.Empty;
    private double _POSTOP_PAYABLE = 0;

    private double _POSTOP_NPAYABLE = 0;
    private string _POSTOP_PREMARKS = string.Empty;
    private string _SPECIALISTDETAILS = string.Empty;
    private double _SPECIALIST_BILLAMNT = 0;

    private string _SPECIALIST_ISPKG = string.Empty;
    private string _SPECIALIST_PKGCONF = string.Empty;
    private double _SPECIALIST_PAYABLE = 0;
    private double _SPECIALIST_NPAYABLE = 0;

    private string _SPECIALIST_PREMARKS = string.Empty;
    private string _VISITCHARGEDETAILS = string.Empty;
    private double _VISITCHARGE_BILLAMNT = 0;
    private string _VISITCHARGE_ISPKG = string.Empty;

    private string _VISITCHARGE_PKGCONF = string.Empty;
    private double _VISITCHARGE_PAYABLE = 0;
    private double _VISITCHARGE_NPAYABLE = 0;
    private string _VISITCHARGE_PREMARKS = string.Empty;

    private string _DMODETAILS = string.Empty;
    private double _DMO_BILLAMNT = 0;
    private string _DMO_ISPKG = string.Empty;
    private string _DMO_PKGCONF = string.Empty;

    private double _DMO_PAYABLE = 0;
    private double _DMO_NPAYABLE = 0;
    private string _DMO_PREMARKS = string.Empty;
    private string _MATTENDANCEDETAILS = string.Empty;

    private double _MATTENDANCE_BILLAMNT = 0;
    private string _MATTENDANCE_ISPKG = string.Empty;
    private string _MATTENDANCE_PKGCONF = string.Empty;
    private double _MATTENDANCE_PAYABLE = 0;

    private double _MATTENDANCE_NPAYABLE = 0;
    private string _MATTENDANCE_PREMARKS = string.Empty;
    private string _DUTYDOCDETAILS = string.Empty;
    private double _DUTYDOC_BILLAMNT = 0;

    private string _DUTYDOC_ISPKG = string.Empty;
    private string _DUTYDOC_PKGCONF = string.Empty;
    private double _DUTYDOC_PAYABLE = 0;
    private double _DUTYDOC_NPAYABLE = 0;

    private string _DUTYDOC_PREMARKS = string.Empty;
    private string _SURGENDETAILS = string.Empty;
    private double _SURGEN_BILLAMNT = 0;
    private string _SURGEN_ISPKG = string.Empty;

    private string _SURGEN_PKGCONF = string.Empty;
    private double _SURGEN_PAYABLE = 0;
    private double _SURGEN_NPAYABLE = 0;
    private string _SURGEN_PREMARKS = string.Empty;

    private string _ASURGENDETAILS = string.Empty;
    private double _ASURGEN_BILLAMNT = 0;
    private string _ASURGEN_ISPKG = string.Empty;
    private string _ASURGEN_PKGCONF = string.Empty;

    private double _ASURGEN_PAYABLE = 0;
    private double _ASURGEN_NPAYABLE = 0;
    private string _ASURGEN_PREMARKS = string.Empty;
    private string _ANAESTHAESTISTDETAILS = string.Empty;

    private double _ANAESTHAESTIST_BILLAMNT = 0;
    private string _ANAESTHAESTIST_ISPKG = string.Empty;
    private string _ANAESTHAESTIST_PKGCONF = string.Empty;
    private double _ANAESTHAESTIST_PAYABLE = 0;

    private double _ANAESTHAESTIST_NPAYABLE = 0;
    private string _ANAESTHAESTIST_PREMARKS = string.Empty;
    private string _OTHCONSDETAILS = string.Empty;
    private double _OTHCONS_BILLAMNT = 0;

    private string _OTHCONS_ISPKG = string.Empty;
    private string _OTHCONS_PKGCONF = string.Empty;
    private double _OTHCONS_PAYABLE = 0;
    private double _OTHCONS_NPAYABLE = 0;

    private string _OTHCONS_PREMARKS = string.Empty;
    private string _XRAYDETAILS = string.Empty;
    private double _XRAY_BILLAMNT = 0;
    private string _XRAY_ISPKG = string.Empty;

    private string _XRAY_PKGCONF = string.Empty;
    private double _XRAY_PAYABLE = 0;
    private double _XRAY_NPAYABLE = 0;
    private string _XRAY_PREMARKS = string.Empty;

    private string _ECGDETAILS = string.Empty;
    private double _ECG_BILLAMNT = 0;
    private string _ECG_ISPKG = string.Empty;
    private string _ECG_PKGCONF = string.Empty;

    private double _ECG_PAYABLE = 0;
    private double _ECG_NPAYABLE = 0;
    private string _ECG_PREMARKS = string.Empty;
    private string _USGDETAILS = string.Empty;

    private double _USG_BILLAMNT = 0;
    private string _USG_ISPKG =  string.Empty;
    private string _USG_PKGCONF = string.Empty;
    private double _USG_PAYABLE = 0;

    private double _USG_NPAYABLE = 0;
    private string _USG_PREMARKS = string.Empty;
    private string _MRIDETAILS = string.Empty;
    private double _MRI_BILLAMNT  = 0;

    private string _MRI_ISPKG = string.Empty;
    private string _MRI_PKGCONF = string.Empty;
    private double _MRI_PAYABLE = 0;
    private double _MRI_NPAYABLE = 0;

    private string _MRI_PREMARKS = string.Empty;
    private string _HPEDETAILS = string.Empty;
    private double _HPE_BILLAMNT = 0;
    private string _HPE_ISPKG = string.Empty;

    private string _HPE_PKGCONF = string.Empty;
    private double _HPE_PAYABLE = 0;
    private double _HPE_NPAYABLE = 0;
    private string _HPE_PREMARKS = string.Empty;

    private string _LABDETAILS = string.Empty;
    private double _LAB_BILLAMNT = 0;
    private string _LAB_ISPKG = string.Empty;
    private string _LAB_PKGCONF = string.Empty;

    private double _LAB_PAYABLE =0;
    private double _LAB_NPAYABLE = 0;
    private string _LAB_PREMARKS = string.Empty;
    private string _BIOCHEMDETAILS = string.Empty;

    private double _BIOCHEM_BILLAMNT = 0;
    private string _BIOCHEM_ISPKG = string.Empty;
    private string _BIOCHEM_PKGCONF = string.Empty;
    private double _BIOCHEM_PAYABLE = 0;

    private double _BIOCHEM_NPAYABLE = 0;
    private string _BIOCHEM_PREMARKS = string.Empty;
    private string _HAEMATOLOGYDETAILS = string.Empty;
    private double _HAEMATOLOGY_BILLAMNT = 0;

    private string _HAEMATOLOGY_ISPKG =  string.Empty;
    private string _HAEMATOLOGY_PKGCONF = string.Empty;
    private double _HAEMATOLOGY_PAYABLE =0;
    private double _HAEMATOLOGY_NPAYABLE = 0;

    private string _HAEMATOLOGY_PREMARKS = string.Empty;
    private string _MICRODETAILS = string.Empty;
    private double _MICRO_BILLAMNT = 0;
    private string _MICRO_ISPKG = string.Empty;

    private string _MICRO_PKGCONF = string.Empty;
    private double _MICRO_PAYABLE = 0;
    private double _MICRO_NPAYABLE = 0;
    private string _MICRO_PREMARKS = string.Empty;

    private string _OTHDIAGDETAILS = string.Empty;
    private double _OTHDIAG_BILLAMNT = 0;
    private double _OTHDIAG_ISPKG = 0;
    private string _OTHDIAG_PKGCONF = string.Empty;

    private double _OTHDIAG_PAYABLE = 0;
    private double _OTHDIAG_NPAYABLE = 0;
    private string _OTHDIAG_PREMARKS =string.Empty ;
    private string _BLOODDETAILS = string.Empty;

    private double _BLOOD_BILLAMNT = 0;
    private string _BLOOD_ISPKG = string.Empty ;
    private string _BLOOD_PKGCONF = string.Empty;
    private double _BLOOD_PAYABLE = 0;

    private double _BLOOD_NPAYABLE = 0;
    private string _BLOOD_PREMARKS = string.Empty;
    private string _DRUGSDETAILS = string.Empty;
    private double _DRUGS_BILLAMNT = 0;

    private string _DRUGS_ISPKG = string.Empty;
    private string _DRUGS_PKGCONF = string.Empty;
    private double _DRUGS_PAYABLE = 0;
    private double _DRUGS_NPAYABLE = 0;

    private string _DRUGS_PREMARKS = string.Empty;
    private string _OTDETAILS = string.Empty;
    private double _OT_BILLAMNT = 0;
    private string _OT_ISPKG = string.Empty;

    private string _CONSUMABLESDETAILS = string.Empty;
    private double _CONSUMABLES_BILLAMNT =  0;
    private string _CONSUMABLES_ISPKG = string.Empty;
    private string _CONSUMABLES_PKGCONF = string.Empty;

    private double _CONSUMABLES_PAYABLE = 0;
    private double _CONSUMABLES_NPAYABLE = 0;
    private string _CONSUMABLES_PREMARKS = string.Empty;
    private string _IMPLANTSDETAILS = string.Empty;

    private double _IMPLANTS_BILLAMNT = 0;
    private double _IMPLANTS_ISPKG = 0;
    private string _IMPLANTS_PKGCONF = string.Empty;
    private double _IMPLANTS_PAYABLE = 0;

    private double _IMPLANTS_NPAYABLE = 0;
    private string _IMPLANTS_PREMARKS =string.Empty;
    private string _MISCPHARMADETAILS = string.Empty;
    private double _MISCPHARMA_BILLAMNT = 0;

    private string _MISCPHARMA_ISPKG = string.Empty;
    private string _MISCPHARMA_PKGCONF = string.Empty;
    private double _MISCPHARMA_PAYABLE = 0;
    private double _MISCPHARMA_NPAYABLE = 0;

    private string _MISCPHARMA_PREMARKS = string.Empty;
    private string _ARLIMBSDETAILS = string.Empty;
    private double _ARLIMBS_BILLAMNT = 0;
    private string _ARLIMBS_ISPKG = string.Empty;

    private string _ARLIMBS_PKGCONF = string.Empty;
    private double _ARLIMBS_PAYABLE = 0;
    private double _ARLIMBS_NPAYABLE = 0;
    private string _ARLIMBS_PREMARKS = string.Empty;

    private string _EXTDURAPPDETAILS = string.Empty;
    private double _EXTDURAPP_BILLAMNT = 0;
    private string _EXTDURAPP_ISPKG =  string.Empty;
    private string _EXTDURAPP_PKGCONF = string.Empty;

    private double _EXTDURAPP_PAYABLE = 0;
    private double _EXTDURAPP_NPAYABLE = 0;
    private string _EXTDURAPP_PREMARKS  = string.Empty;
    private string _IVFDETAILS = string.Empty;

    private double _IVF_BILLAMNT = 0;
    private string _IVF_ISPKG =string.Empty;
    private string _IVF_PKGCONF = string.Empty;
    private double _IVF_PAYABLE = 0;

    private double _IVF_NPAYABLE = 0;
    private string _IVF_PREMARKS = string.Empty;
    private string _OPCHARGEDETAILS = string.Empty;
    private double _OPCHARGE_BILLAMNT = 0;
    
    private string _OPCHARGE_ISPKG = string.Empty;
    private string _OPCHARGE_PKGCONF = string.Empty;
    private double  _OPCHARGE_PAYABLE = 0;
    private double _OPCHARGE_NPAYABLE = 0;

    private string _OPCHARGE_PREMARKS = string.Empty;
    private string _INSTRUMENTDETAILS = string.Empty;
    private double _INSTRUMENT_BILLAMNT = 0;
    private string _INSTRUMENT_ISPKG = string.Empty;

    private string _INSTRUMENT_PKGCONF = string.Empty;
    private double _INSTRUMENT_PAYABLE = 0;
    private double _INSTRUMENT_NPAYABLE = 0;
    private string _INSTRUMENT_PREMARKS = string.Empty;

    private string _SURGERYDETAILS = string.Empty;
    private double _SURGERY_BILLAMNT = 0;
    private string _SURGERY_ISPKG = string.Empty;
    private string _SURGERY_PKGCONF = string.Empty;

    private double _SURGERY_PAYABLE =  0;
    private double _SURGERY_NPAYABLE = 0;
    private string _SURGERY_PREMARKS = string.Empty;
    private string _OTCHDETAILS = string.Empty;

    private double _OTCH_BILLAMNT = 0;
    private string _OTCH_ISPKG = string.Empty;
    private string _OTCH_PKGCONF = string.Empty;
    private double _OTCH_PAYABLE = 0;

    private double _OTCH_NPAYABLE = 0;
    private string _OTCH_PREMARKS = string.Empty;
    private string _OTHSURDETAILS = string.Empty;
    private double _OTHSUR_BILLAMNT = 0;

    private string _OTHSUR_ISPKG = string.Empty;
    private string _OTHSUR_PKGCONF = string.Empty;
    private double _OTHSUR_PAYABLE =  0;
    private double _OTHSUR_NPAYABLE = 0;

    private string _OTHSUR_PREMARKS = string.Empty;
    private string _DIALYSISDETAILS = string.Empty;
    private double _DIALYSIS_BILLAMNT = 0;
    private string _DIALYSIS_ISPKG = string.Empty;

    private string _DIALYSIS_PKGCONF = string.Empty;
    private double _DIALYSIS_PAYABLE =0;
    private double _DIALYSIS_NPAYABLE = 0;
    private string _DIALYSIS_PREMARKS = string.Empty;

    private string _CHEMOTHERAPYDETAILS = string.Empty;
    private double _CHEMOTHERAPY_BILLAMNT = 0;
    private string _CHEMOTHERAPY_ISPKG = string.Empty;
    private string _CHEMOTHERAPY_PKGCONF = string.Empty;

    private double _CHEMOTHERAPY_PAYABLE = 0;
    private double _CHEMOTHERAPY_NPAYABLE = 0;
    private string _CHEMOTHERAPY_PREMARKS = string.Empty;
    private string _RADIOTHERAPYDETAILS = string.Empty;

    private double _RADIOTHERAPY_BILLAMNT = 0;
    private string _RADIOTHERAPY_ISPKG = string.Empty;
    private string _RADIOTHERAPY_PKGCONF = string.Empty;
    private double _RADIOTHERAPY_PAYABLE = 0;

    private double _RADIOTHERAPY_NPAYABLE = 0;
    private string _RADIOTHERAPY_PREMARKS = string.Empty;
    private string _ADMISSIONDETAILS = string.Empty;
    private double _ADMISSION_BILLAMNT = 0;

    private string _ADMISSION_ISPKG = string.Empty;
    private string _ADMISSION_PKGCONF = string.Empty;
    private double _ADMISSION_PAYABLE = 0;
    private double _ADMISSION_NPAYABLE = 0;

    private string _ADMISSION_PREMARKS = string.Empty;
    private string _ADMINDETAILS = string.Empty;
    private double _ADMIN_BILLAMNT = 0;
    private string _ADMIN_ISPKG = string.Empty;

    private string _ADMIN_PKGCONF = string.Empty;
    private double _ADMIN_PAYABLE =  0;
    private double _ADMIN_NPAYABLE = 0;
    private string _ADMIN_PREMARKS = string.Empty;

    private string _REGDETAILS = string.Empty;
    private double _REG_BILLAMNT = 0;
    private string _REG_ISPKG = string.Empty;
    private string _REG_PKGCONF = string.Empty;

    private double _REG_PAYABLE = 0;
    private double _REG_NPAYABLE = 0;
    private string _REG_PREMARKS = string.Empty;
    private string _SERVICECHRGDETAILS = string.Empty;

    private double _SERVICECHRG_BILLAMNT = 0;
    private string _SERVICECHRG_ISPKG = string.Empty;
    private string _SERVICECHRG_PKGCONF = string.Empty;
    private double _SERVICECHRG_PAYABLE = 0;

    private double _SERVICECHRG_NPAYABLE = 0;
    private string _SERVICECHRG_PREMARKS = string.Empty;
    private string _PHONECHRGDETAILS = string.Empty;
    private double _PHONECHRG_BILLAMNT = 0;

    private string _PHONECHRG_ISPKG =string.Empty;
    private string _PHONECHRG_PKGCONF = string.Empty;
    private double _PHONECHRG_PAYABLE = 0;
    private double _PHONECHRG_NPAYABLE = 0;

    private string _PHONECHRG_PREMARKS = string.Empty;
    private string _DIETDETAILS = string.Empty;
    private double _DIET_BILLAMNT = 0;
    private double _DIET_ISPKG = 0;

    private string _DIET_PKGCONF = string.Empty;
    private double _DIET_PAYABLE = 0;
    private double _DIET_NPAYABLE = 0;
    private string _DIET_PREMARKS = string.Empty;

    private string _AMBULANCEDETAILS = string.Empty;
    private double _AMBULANCE_BILLAMNT = 0;
    private string _AMBULANCE_ISPKG = string.Empty;
    private string _AMBULANCE_PKGCONF = string.Empty;

    private double _AMBULANCE_PAYABLE = 0;
    private double _AMBULANCE_NPAYABLE = 0;
    private string _AMBULANCE_PREMARKS = string.Empty;
    private string _PROCEDUREDETAILS = string.Empty;

    private double _PROCEDURE_BILLAMNT = 0;
    private string _PROCEDURE_ISPKG =  string.Empty;
    private string _PROCEDURE_PKGCONF = string.Empty;
    private double _PROCEDURE_PAYABLE = 0;

    private double _PROCEDURE_NPAYABLE = 0;
    private string _PROCEDURE_PREMARKS = string.Empty;
    private string _MLCCHRGDETAILS = string.Empty;
    private double _MLCCHRG_BILLAMNT = 0;

    private string _MLCCHRG_ISPKG = string.Empty;
    private string _MLCCHRG_PKGCONF = string.Empty;
    private double _MLCCHRG_PAYABLE = 0;
    private double _MLCCHRG_NPAYABLE = 0;

    private string _MLCCHRG_PREMARKS = string.Empty;
    private string _PHOTOTHERAPYDETAILS = string.Empty;
    private double _PHOTOTHERAPY_BILLAMNT = 0;
    private string _PHOTOTHERAPY_ISPKG = string.Empty;

    private string _PHOTOTHERAPY_PKGCONF = string.Empty;
    private double _PHOTOTHERAPY_PAYABLE = 0;
    private double _PHOTOTHERAPY_NPAYABLE = 0;
    private string _PHOTOTHERAPY_PREMARKS = string.Empty;

    private string _PHYSIODETAILS = string.Empty;
    private double _PHYSIO_BILLAMNT = 0;
    private string _PHYSIO_ISPKG = string.Empty;
    private string _PHYSIO_PKGCONF = string.Empty;

    private double _PHYSIO_PAYABLE = 0;
    private double _PHYSIO_NPAYABLE = 0;
    private string _PHYSIO_PREMARKS = string.Empty;
    private string _DRESSINGDETAILS = string.Empty;

    private double _DRESSING_BILLAMNT = 0;
    private string _DRESSING_ISPKG = string.Empty;
    private string _DRESSING_PKGCONF = string.Empty;
    private double _DRESSING_PAYABLE = 0;

    private double _DRESSING_NPAYABLE = 0;
    private string _DRESSING_PREMARKS = string.Empty;
    private string _NEBULIZATIONDETAILS = string.Empty;
    private double _NEBULIZATION_BILLAMNT = 0;

    private string _NEBULIZATION_ISPKG = string.Empty;
    private string _NEBULIZATION_PKGCONF = string.Empty;
    private double _NEBULIZATION_PAYABLE = 0;
    private double _NEBULIZATION_NPAYABLE = 0;

    private string _NEBULIZATION_PREMARKS = string.Empty;
    private string _OXYGENDETAILS = string.Empty;
    private double _OXYGEN_BILLAMNT = 0;
    private string _OXYGEN_ISPKG =  string.Empty;

    private string _OXYGEN_PKGCONF = string.Empty;
    private double _OXYGEN_PAYABLE = 0;
    private double _OXYGEN_NPAYABLE = 0;
    private string _OXYGEN_PREMARKS = string.Empty;

    private string _MONITORDETAILS = string.Empty;
    private double _MONITOR_BILLAMNT = 0;
    private string _MONITOR_ISPKG = string.Empty;
    private string _MONITOR_PKGCONF = string.Empty;

    private double _MONITOR_PAYABLE = 0;
    private double _MONITOR_NPAYABLE = 0;
    private string _MONITOR_PREMARKS = string.Empty;
    private string _VENTILATORDETAILS = string.Empty;

    private double _VENTILATOR_NPAYABLE = 0;
    private string _VENTILATOR_PREMARKS = string.Empty;
    private string _MISCELLANEOUSDETAILS = string.Empty;
    private double _MISCELLANEOUS_BILLAMNT = 0;

    private string _MISCELLANEOUS_ISPKG = string.Empty;
    private string _MISCELLANEOUS_PKGCONF = string.Empty;
    private double _MISCELLANEOUS_PAYABLE = 0;
    private double _MISCELLANEOUS_NPAYABLE = 0;

    private string _MISCELLANEOUS_PREMARKS = string.Empty;
    private string _ESTABLISHMENTDETAILS = string.Empty;
    private double _ESTABLISHMENT_BILLAMNT = 0;
    private string _ESTABLISHMENT_ISPKG = string.Empty;

    private string _ESTABLISHMENT_PKGCONF = string.Empty;
    private double _ESTABLISHMENT_PAYABLE = 0;
    private double _ESTABLISHMENT_NPAYABLE = 0;
    private string _ESTABLISHMENT_PREMARKS = string.Empty;

    private string _MISCOTHCHRGDETAILS = string.Empty;
    private double _MISCOTHCHRG_BILLAMNT = 0;
    private string _MISCOTHCHRG_ISPKG = string.Empty;
    private string _MISCOTHCHRG_PKGCONF = string.Empty;

    private double _MISCOTHCHRG_PAYABLE = 0;
    private double _MISCOTHCHRG_NPAYABLE = 0;
    private string _MISCOTHCHRG_PREMARKS = string.Empty;
    private string _DOCUMENTATIONDETAILS = string.Empty;

    private double _DOCUMENTATION_BILLAMNT = 0;
    private string _DOCUMENTATION_ISPKG = string.Empty;
    private string _DOCUMENTATION_PKGCONF = string.Empty;
    private double _DOCUMENTATION_PAYABLE =  0;

    private double _DOCUMENTATION_NPAYABLE = 0;
    private string _DOCUMENTATION_PREMARKS = string.Empty;
    private string _TPACHRGDETAILS = string.Empty;
    private double _TPACHRG_BILLAMNT = 0;

    private string _TPACHRG_ISPKG = string.Empty;
    private string _TPACHRG_PKGCONF = string.Empty;
    private double _TPACHRG_PAYABLE = 0;
    private double _TPACHRG_NPAYABLE = 0;

    private string _TPACHRG_PREMARKS = string.Empty;
    private string _SURCHRGDETAILS = string.Empty;
    private double _SURCHRG_BILLAMNT = 0;
    private string _SURCHRG_ISPKG = string.Empty;

    private string _SURCHRG_PKGCONF = string.Empty;
    private double _SURCHRG_PAYABLE = 0;
    private double _SURCHRG_NPAYABLE = 0;
    private string _SURCHRG_PREMARKS = string.Empty;

    private string _LUXURYTAXDETAILS = string.Empty;
    private double _LUXURYTAX_BILLAMNT = 0;
    private string _LUXURYTAX_ISPKG = string.Empty;
    private string _LUXURYTAX_PKGCONF = string.Empty;

    private double _LUXURYTAX_PAYABLE = 0;
    private double _LUXURYTAX_NPAYABLE = 0;
    private string _LUXURYTAX_PREMARKS = string.Empty;
    private string _OTHTAXBYHOSPDETAILS = string.Empty;

    private double _OTHTAXBYHOSP_BILLAMNT = 0;
    private string _OTHTAXBYHOSP_ISPKG = string.Empty;
    private string _OTHTAXBYHOSP_PKGCONF = string.Empty;
    private double _OTHTAXBYHOSP_PAYABLE = 0;

    private double _OTHTAXBYHOSP_NPAYABLE = 0;
    private string _OTHTAXBYHOSP_PREMARKS = string.Empty;
    private string _ADDITIONAL1_DESC = string.Empty;
    private string _ADDITIONAL1_DETAIL = string.Empty;

    private double _ADDITIONAL1_BILLAMNT = 0;
    private string _ADDITIONAL1_ISPKG = string.Empty;
    private string _ADDITIONAL1_PKGCONF = string.Empty;
    private double _ADDITIONAL1_PAYABLE = 0;

    private double _ADDITIONAL1_NPAYABLE = 0;
    private string _ADDITIONAL1_PREMARKS = string.Empty;
    private string _ADDITIONAL2_DESC = string.Empty;
    private string _ADDITIONAL2_DETAIL = string.Empty;

    private double _ADDITIONAL2_BILLAMNT = 0;
    private string _ADDITIONAL2_ISPKG = string.Empty;
    private string _ADDITIONAL2_PKGCONF = string.Empty;
    private double _ADDITIONAL2_PAYABLE = 0;

    private double _ADDITIONAL2_NPAYABLE = 0;
    private string _ADDITIONAL2_PREMARKS = string.Empty;
    private string _ADDITIONAL3_DESC = string.Empty;
    private string _ADDITIONAL3_DETAIL = string.Empty;

    private double _ADDITIONAL3_BILLAMNT = 0;
    private string _ADDITIONAL3_ISPKG = string.Empty;
    private string _ADDITIONAL3_PKGCONF = string.Empty;
    private double _ADDITIONAL3_PAYABLE = 0;

    private double _ADDITIONAL3_NPAYABLE = 0;
    private string _ADDITIONAL3_PREMARKS = string.Empty;
    private string _ADDITIONAL4_DESC = string.Empty;
    private string _ADDITIONAL4_DETAIL = string.Empty;

    private double _ADDITIONAL4_BILLAMNT = 0;
    private string _ADDITIONAL4_ISPKG = string.Empty;
    private string _ADDITIONAL4_PKGCONF = string.Empty;
    private double _ADDITIONAL4_PAYABLE = 0;

    private double _ADDITIONAL4_NPAYABLE = 0;
    private string _ADDITIONAL4_PREMARKS = string.Empty;
    private string _ADDITIONAL5_DESC = string.Empty;
    private string _ADDITIONAL5_DETAIL = string.Empty;

    private double _ADDITIONAL5_BILLAMNT = 0;
    private string _ADDITIONAL5_ISPKG = string.Empty;
    private string _ADDITIONAL5_PKGCONF = string.Empty;
    private double _ADDITIONAL5_PAYABLE = 0;

    private double _ADDITIONAL5_NPAYABLE = 0;
    private string _ADDITIONAL5_PREMARKS = string.Empty;
    private string _TOTALPKG = string.Empty;
    private string _BILLTOT = string.Empty;

    private string _PRINCIPAL_DIAG = string.Empty;
    private string _DIFFERENTIAL_DIAG = string.Empty;
    private string _PACKAGE_RATE1 = string.Empty;
    private string _PACKAGE_PROC2 = string.Empty;

    private string _PACKAGE_RATE2 = string.Empty;
    private string _PACKAGE_PROC3 = string.Empty;
    private string _PACKAGE_RATE3 = string.Empty;
    private string _PACKAGE_PROC4 = string.Empty;

    private string _PACKAGE_RATE4 = string.Empty;
    private string _PACKAGE_PROC5 = string.Empty;
    private string _PACKAGE_RATE5 = string.Empty;

    private string _PACKAGE_PROC6 = string.Empty;
    private string _PACKAGE_RATE6 = string.Empty;

    private string _PACKAGE_PROC7 = string.Empty;
    private string _PACKAGE_RATE7 = string.Empty;

    private string _PACKAGE_PROC8 = string.Empty;
    private string _PACKAGE_RATE8 = string.Empty;

    private string _PACKAGE_PROC9 = string.Empty;
    private string _PACKAGE_RATE9 = string.Empty;

    private string _PACKAGE_PROC10 = string.Empty;
    private string _PACKAGE_RATE10 = string.Empty;

    private string _PACKAGE_PROC11 = string.Empty;
    private string _PACKAGE_RATE11 = string.Empty;

    private string _PACKAGE_PROC12 = string.Empty;
    private string _PACKAGE_RATE12 = string.Empty;

    private string _PACKAGE_PROC13 = string.Empty;
    private string _PACKAGE_RATE13 = string.Empty;

    private string _PACKAGE_PROC14 = string.Empty;
    private string _PACKAGE_RATE14 = string.Empty;

    private string _PACKAGE_PROC15 = string.Empty;
    private string _PACKAGE_RATE15 = string.Empty;

    private string _PACKAGE_PROC16 = string.Empty;
    private string _PACKAGE_RATE16 = string.Empty;

    private string _PACKAGE_PROC17 = string.Empty;
    private string _PACKAGE_RATE17 = string.Empty;

    private string _PACKAGE_PROC18 = string.Empty;
    private string _PACKAGE_RATE18 = string.Empty;

    private string _PACKAGE_PROC19 = string.Empty;
    private string _PACKAGE_RATE19 = string.Empty;

    private string _PACKAGE_PROC20 = string.Empty;
    private string _PACKAGE_RATE20 = string.Empty;
    private string _PATDISPHOTO = string.Empty;

    private string _PATSATLETTER = string.Empty;
    private string _FIELD_DOCTOR = string.Empty;
    private string _FIELD_REMARKS = string.Empty;
    private string _FIELD_REPORT = string.Empty;

    private string _REPORTTIME = string.Empty;
    private string _REPORTBY = string.Empty;
    private string _ASSIGNED_DOCTOR = string.Empty;
    private string _ASSIGNED_REMARKS = string.Empty;

    private string _ASSIGNEDTIME = string.Empty;
    private string _ASSIGNEDBY = string.Empty;
    private string _FIELD_DOCTORID = string.Empty;
    private string _ASSIGNED_DOCTORID = string.Empty;

    private string _PACKAGEAPL_PROC1 = string.Empty;
    private string _PACKAGEAPL_RATE1 = string.Empty;
    private string _PACKAGEAPL_PROC2 = string.Empty;
    private string _PACKAGEAPL_RATE2 = string.Empty;

    private string _PACKAGEAPL_PROC3 = string.Empty;
    private string _PACKAGEAPL_RATE3 = string.Empty;
    private string _PACKAGEAPL_PROC4 = string.Empty;
    private string _PACKAGEAPL_RATE4 = string.Empty;

    private string _PACKAGEAPL_PROC5 = string.Empty;
    private string _PACKAGEAPL_RATE5 = string.Empty;
    private string _FVSTATUS = string.Empty;
    private double _APVR_AMT = 0;

    private string _APVR_AMTWORDS = string.Empty;
    private string _APVR_STATUS = string.Empty;
    private string _APVR_REMARKS = string.Empty;
    private string _APVR_BY = string.Empty;

    private string _APVR_TIME = string.Empty;
    private double _CMO_AMT = 0;
    private string _CMO_AMTWORDS = string.Empty;
    private string _CMO_STATUS = string.Empty;

    private string _CMO_REMARKS = string.Empty;
    private string _CMO_BY = string.Empty;
    private string _CMO_TIME = string.Empty;
    private double _CLAIMHEAD_AMT = 0;

    private string _CLAIMHEAD_AMTWORDS = string.Empty;
    private string _CLAIMHEAD_STATUS = string.Empty;
    private string _CLAIMHEAD_REMARKS = string.Empty;
    private string _CLAIMHEAD_BY = string.Empty;

    private string _CLAIMHEAD_TIME;
    private string _DEATH_DETAILS = string.Empty;
    private double _CLAIM_ICUCHARGES_CAP = 0;
    private double _CLAIM_MEDICINE_CAP = 0;

    private double _CLAIM_INVESTIGATION_CAP = 0;
    private double _CLAIM_SURGEON_CAP = 0;
    private double _CLAIM_ASSTSURGEON_CAP = 0;
    private double _CLAIM_ANESTHESIA_CAP = 0;

    private double _CLAIM_OT_CAP = 0;
    private double _CLAIM_DUR_STAY_CAP = 0;
    private double _CLAIM_OT_PACKAGECAP = 0;
    private double _CLAIM_OTHER_CAP = 0;

    private string _CLAIM_COPAYMENT = string.Empty;
    private string _CLAIM_COPAYMENT_TYPE = string.Empty;
    private double _CLAIM_COPAYMENT_PERC = 0;
    private double _CLAIM_COPAYMENT_AMT = 0;

    private string _CLAIM_COPAYMENT_REMARKS = string.Empty;
    
    private string _DISCHARGE_TYPE = string.Empty;

    //Added by Nithya on 25/3/2014 - Implants Used
    private string _IMPLANTSUSED = string.Empty;
    private string _IMPLANTSTYPE = string.Empty;
    private string _IMPLANTSNAME = string.Empty;
    //END

    private string _IMPLANTSOPTION = string.Empty;
    private int _IMPLANTSCOUNT = 0;
    private string _IMPLANTSBARCODE = string.Empty;
    private string _IMPLANTSEXPIRYDATE = string.Empty;
    private string _IMPLANTSBARCODEFILE = string.Empty;
    private string _IMPLANTSTYPE2 = string.Empty;
    private string _IMPLANTSNAME2 = string.Empty;
    private string _IMPLANTSBARCODE2 = string.Empty;
    private string _IMPLANTSEXPIRYDATE2 = string.Empty;
    private string _IMPLANTSBARCODEFILE2 = string.Empty;
    private string _IMPLANTSTYPE3 = string.Empty;
    private string _IMPLANTSNAME3 = string.Empty;
    private string _IMPLANTSBARCODE3 = string.Empty;
    private string _IMPLANTSEXPIRYDATE3 = string.Empty;
    private string _IMPLANTSBARCODEFILE3 = string.Empty;
    private string _IMPLANTSTYPE4 = string.Empty;
    private string _IMPLANTSNAME4 = string.Empty;
    private string _IMPLANTSBARCODE4 = string.Empty;
    private string _IMPLANTSEXPIRYDATE4 = string.Empty;
    private string _IMPLANTSBARCODEFILE4 = string.Empty;
    private string _IMPLANTSTYPE5 = string.Empty;
    private string _IMPLANTSNAME5 = string.Empty;
    private string _IMPLANTSBARCODE5 = string.Empty;
    private string _IMPLANTSEXPIRYDATE5 = string.Empty;
    private string _IMPLANTSBARCODEFILE5 = string.Empty;

    String _PACKAGE_PRO_NOOFSTAY = String.Empty;
    String _PACKAGE_PRO_SUB_TOTAL = String.Empty;
    String _PACKAGE_PRO_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC2_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC2_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC2_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC3_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC3_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC3_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC4_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC4_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC4_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC5_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC5_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC5_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC6_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC6_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC6_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC7_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC7_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC7_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC8_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC8_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC8_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC9_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC9_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC9_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC10_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC10_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC10_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC11_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC11_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC11_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC12_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC12_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC12_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC13_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC13_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC13_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC14_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC14_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC14_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC15_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC15_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC15_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC16_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC16_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC16_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC17_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC17_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC17_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC18_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC18_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC18_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC19_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC19_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC19_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC20_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC20_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC20_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PRO_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC2_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC3_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC4_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC5_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC6_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC7_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC8_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC9_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC10_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC11_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC12_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC13_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC14_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC15_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC16_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC17_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC18_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC19_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC20_NOOFSTAY_COUNT = String.Empty;


    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string FINALDIAG
    {
        get { return _FINALDIAG; }
        set { _FINALDIAG = value; }
    }
    public string PKGNAME_CODE
    {
        get { return _PKGNAME_CODE; }
        set { _PKGNAME_CODE = value; }
    }

    public string PROVIDER_REMRKS
    {
        get { return _PROVIDER_REMRKS; }
        set { _PROVIDER_REMRKS = value; }
    }
    public string COPAYMNET
    {
        get { return _COPAYMNET; }
        set { _COPAYMNET = value; }
    }
    public string PACKAGE_APL
    {
        get { return _PACKAGE_APL; }
        set { _PACKAGE_APL = value; }
    }
    public string CLAIMVAL_REMRKS
    {
        get { return _CLAIMVAL_REMRKS; }
        set { _CLAIMVAL_REMRKS = value; }
    }

    public string RENTDETAILS
    {
        get { return _RENTDETAILS; }
        set { _RENTDETAILS = value; }
    }
    public string RENT_BILLAMNT 
    {
        get { return _RENT_BILLAMNT; }
        set { _RENT_BILLAMNT = value; }
    }
    public string RENT_ISPKG
    {
        get { return _RENT_ISPKG; }
        set { _RENT_ISPKG = value; }
    }
    public string RENT_PKGCONF
    {
        get { return _RENT_PKGCONF; }
        set { _RENT_PKGCONF = value; }
    }

    public double RENT_PAYABLE
    {
        get { return _RENT_PAYABLE; }
        set { _RENT_PAYABLE = value; }
    }
    public double RENT_NPAYABLE
    {
        get { return _RENT_NPAYABLE; }
        set { _RENT_NPAYABLE = value; }
    }
    public string RENT_PREMARKS
    {
        get { return _RENT_PREMARKS; }
        set { _RENT_PREMARKS = value; }
    }
    public string NURSINGDETAILS
    {
        get { return _NURSINGDETAILS; }
        set { _NURSINGDETAILS = value; }
    }

    public double NURSING_BILLAMNT 
    {
        get { return _NURSING_BILLAMNT; }
        set { _NURSING_BILLAMNT = value; }
    }
    public string NURSING_ISPKG 
    {
        get { return _NURSING_ISPKG; }
        set { _NURSING_ISPKG = value; }
    }
    public string NURSING_PKGCONF 
    {
        get { return _NURSING_PKGCONF; }
        set { _NURSING_PKGCONF = value; }
    }
    public double NURSING_PAYABLE 
    {
        get { return _NURSING_PAYABLE; }
        set { _NURSING_PAYABLE = value; }
    }

    public double NURSING_NPAYABLE
    {
        get { return _NURSING_NPAYABLE; }
        set { _NURSING_NPAYABLE = value; }
    }
    public string NURSING_PREMARKS
    {
        get { return _NURSING_PREMARKS; }
        set { _NURSING_PREMARKS = value; }
    }
    public string ICUDETAILS
    {
        get { return _ICUDETAILS; }
        set { _ICUDETAILS = value; }
    }
    public double ICU_BILLAMNT
    {
        get { return _ICU_BILLAMNT; }
        set { _ICU_BILLAMNT = value; }
    }

    public string ICU_ISPKG
    {
        get { return _ICU_ISPKG; }
        set { _ICU_ISPKG = value; }
    }
    public string ICU_PKGCONF
    {
        get { return _ICU_PKGCONF; }
        set { _ICU_PKGCONF = value; }
    }
    public double ICU_PAYABLE 
    {
        get { return _ICU_PAYABLE; }
        set { _ICU_PAYABLE = value; }
    }
    public double ICU_NPAYABLE
    {
        get { return _ICU_NPAYABLE; }
        set { _ICU_NPAYABLE = value; }
    }

    public string ICU_PREMARKS 
    {
        get { return _ICU_PREMARKS; }
        set { _ICU_PREMARKS = value; }
    }
    public string ICUNURSEDETAILS
    {
        get { return _ICUNURSEDETAILS; }
        set { _ICUNURSEDETAILS = value; }
    }
    public double ICUNURSE_BILLAMNT 
    {
        get { return _ICUNURSE_BILLAMNT; }
        set { _ICUNURSE_BILLAMNT = value; }
    }
    public string ICUNURSE_ISPKG
    {
        get { return _ICUNURSE_ISPKG; }
        set { _ICUNURSE_ISPKG = value; }
    }

    public string ICUNURSE_PKGCONF
    {
        get { return _ICUNURSE_PKGCONF; }
        set { _ICUNURSE_PKGCONF = value; }
    }
    public double ICUNURSE_PAYABLE
    {
        get { return _ICUNURSE_PAYABLE; }
        set { _ICUNURSE_PAYABLE = value; }
    }
    public double ICUNURSE_NPAYABLE
    {
        get { return _ICUNURSE_NPAYABLE; }
        set { _ICUNURSE_NPAYABLE = value; }
    }
    public string ICUNURSE_PREMARKS
    {
        get { return _ICUNURSE_PREMARKS; }
        set { _ICUNURSE_PREMARKS = value; }
    }

    public string LROOMDETAILS
    {
        get { return _LROOMDETAILS; }
        set { _LROOMDETAILS = value; }
    }
    public double LROOM_BILLAMNT 
    {
        get { return _LROOM_BILLAMNT; }
        set { _LROOM_BILLAMNT = value; }
    }
    public string LROOM_ISPKG 
    {
        get { return _LROOM_ISPKG; }
        set { _LROOM_ISPKG = value; }
    }
    public string LROOM_PKGCONF
    {
        get { return _LROOM_PKGCONF; }
        set { _LROOM_PKGCONF = value; }
    }

    public double LROOM_PAYABLE 
    {
        get { return _LROOM_PAYABLE; }
        set { _LROOM_PAYABLE = value; }
    }
    public double LROOM_NPAYABLE
    {
        get { return _LROOM_NPAYABLE; }
        set { _LROOM_NPAYABLE = value; }
    }
    public string LROOM_PREMARKS
    {
        get { return _LROOM_PREMARKS; }
        set { _LROOM_PREMARKS = value; }
    }
    public string POSTOPDETAILS
    {
        get { return _POSTOPDETAILS; }
        set { _POSTOPDETAILS = value; }
    }

    public double POSTOP_BILLAMNT
    {
        get { return _POSTOP_BILLAMNT; }
        set { _POSTOP_BILLAMNT = value; }
    }
    public string POSTOP_ISPKG
    {
        get { return _POSTOP_ISPKG; }
        set { _POSTOP_ISPKG = value; }
    }
    public string POSTOP_PKGCONF
    {
        get { return _POSTOP_PKGCONF; }
        set { _POSTOP_PKGCONF = value; }
    }
    public double POSTOP_PAYABLE
    {
        get { return _POSTOP_PAYABLE; }
        set { _POSTOP_PAYABLE = value; }
    }

    public double POSTOP_NPAYABLE
    {
        get { return _POSTOP_NPAYABLE; }
        set { _POSTOP_NPAYABLE = value; }
    }
    public string POSTOP_PREMARKS 
    {
        get { return _POSTOP_PREMARKS; }
        set { _POSTOP_PREMARKS = value; }
    }
    public string SPECIALISTDETAILS
    {
        get { return _SPECIALISTDETAILS; }
        set { _SPECIALISTDETAILS = value; }
    }
    public double SPECIALIST_BILLAMNT
    {
        get { return _SPECIALIST_BILLAMNT; }
        set { _SPECIALIST_BILLAMNT = value; }
    }

    public string SPECIALIST_ISPKG 
    {
        get { return _SPECIALIST_ISPKG; }
        set { _SPECIALIST_ISPKG = value; }
    }
    public string SPECIALIST_PKGCONF  
    {
        get { return _SPECIALIST_PKGCONF; }
        set { _SPECIALIST_PKGCONF = value; }
    }
    public double SPECIALIST_PAYABLE
    {
        get { return _SPECIALIST_PAYABLE; }
        set { _SPECIALIST_PAYABLE = value; }
    }
    public double SPECIALIST_NPAYABLE
    {
        get { return _SPECIALIST_NPAYABLE; }
        set { _SPECIALIST_NPAYABLE = value; }
    }

    public string SPECIALIST_PREMARKS
    {
        get { return _SPECIALIST_PREMARKS; }
        set { _SPECIALIST_PREMARKS = value; }
    }
    public string VISITCHARGEDETAILS
    {
        get { return _VISITCHARGEDETAILS; }
        set { _VISITCHARGEDETAILS = value; }
    }
    public double VISITCHARGE_BILLAMNT
    {
        get { return _VISITCHARGE_BILLAMNT; }
        set { _VISITCHARGE_BILLAMNT = value; }
    }
    public string VISITCHARGE_ISPKG
    {
        get { return _VISITCHARGE_ISPKG; }
        set { _VISITCHARGE_ISPKG = value; }
    }

    public string VISITCHARGE_PKGCONF
    {
        get { return _VISITCHARGE_PKGCONF; }
        set { _VISITCHARGE_PKGCONF = value; }
    }
    public double VISITCHARGE_PAYABLE
    {
        get { return _VISITCHARGE_PAYABLE; }
        set { _VISITCHARGE_PAYABLE = value; }
    }
    public double VISITCHARGE_NPAYABLE
    {
        get { return _VISITCHARGE_NPAYABLE; }
        set { _VISITCHARGE_NPAYABLE = value; }
    }
    public string VISITCHARGE_PREMARKS
    {
        get { return _VISITCHARGE_PREMARKS; }
        set { _VISITCHARGE_PREMARKS = value; }
    }

    public string DMODETAILS
    {
        get { return _DMODETAILS; }
        set { _DMODETAILS = value; }
    }
    public double DMO_BILLAMNT
    {
        get { return _DMO_BILLAMNT; }
        set { _DMO_BILLAMNT = value; }
    }
    public string DMO_ISPKG 
    {
        get { return _DMO_ISPKG; }
        set { _DMO_ISPKG = value; }
    }
    public string DMO_PKGCONF
    {
        get { return _DMO_PKGCONF; }
        set { _DMO_PKGCONF = value; }
    }

    public double DMO_PAYABLE
    {
        get { return _DMO_PAYABLE; }
        set { _DMO_PAYABLE = value; }
    }
    public double DMO_NPAYABLE
    {
        get { return _DMO_NPAYABLE; }
        set { _DMO_NPAYABLE = value; }
    }
    public string DMO_PREMARKS
    {
        get { return _DMO_PREMARKS; }
        set { _DMO_PREMARKS = value; }
    }
    public string MATTENDANCEDETAILS
    {
        get { return _MATTENDANCEDETAILS; }
        set { _MATTENDANCEDETAILS = value; }
    }

    public double MATTENDANCE_BILLAMNT
    {
        get { return _MATTENDANCE_BILLAMNT; }
        set { _MATTENDANCE_BILLAMNT = value; }
    }
    public string MATTENDANCE_ISPKG
    {
        get { return _MATTENDANCE_ISPKG; }
        set { _MATTENDANCE_ISPKG = value; }
    }
    public string MATTENDANCE_PKGCONF
    {
        get { return _MATTENDANCE_PKGCONF; }
        set { _MATTENDANCE_PKGCONF = value; }
    }
    public double MATTENDANCE_PAYABLE
    {
        get { return _MATTENDANCE_PAYABLE; }
        set { _MATTENDANCE_PAYABLE = value; }
    }

    public double MATTENDANCE_NPAYABLE
    {
        get { return _MATTENDANCE_NPAYABLE; }
        set { _MATTENDANCE_NPAYABLE = value; }
    }
    public string MATTENDANCE_PREMARKS
    {
        get { return _MATTENDANCE_PREMARKS; }
        set { _MATTENDANCE_PREMARKS = value; }
    }
    public string DUTYDOCDETAILS
    {
        get { return _DUTYDOCDETAILS; }
        set { _DUTYDOCDETAILS = value; }
    }
    public double DUTYDOC_BILLAMNT
    {
        get { return _DUTYDOC_BILLAMNT; }
        set { _DUTYDOC_BILLAMNT = value; }
    }

    public string DUTYDOC_ISPKG
    {
        get { return _DUTYDOC_ISPKG; }
        set { _DUTYDOC_ISPKG = value; }
    }
    public string DUTYDOC_PKGCONF
    {
        get { return _DUTYDOC_PKGCONF; }
        set { _DUTYDOC_PKGCONF = value; }
    }
    public double DUTYDOC_PAYABLE
    {
        get { return _DUTYDOC_PAYABLE; }
        set { _DUTYDOC_PAYABLE = value; }
    }
    public double DUTYDOC_NPAYABLE
    {
        get { return _DUTYDOC_NPAYABLE; }
        set { _DUTYDOC_NPAYABLE = value; }
    }

    public string DUTYDOC_PREMARKS
    {
        get { return _DUTYDOC_PREMARKS; }
        set { _DUTYDOC_PREMARKS = value; }
    }
    public string SURGENDETAILS
    {
        get { return _SURGENDETAILS; }
        set { _SURGENDETAILS = value; }
    }
    public double SURGEN_BILLAMNT
    {
        get { return _SURGEN_BILLAMNT; }
        set { _SURGEN_BILLAMNT = value; }
    }
    public string SURGEN_ISPKG
    {
        get { return _SURGEN_ISPKG; }
        set { _SURGEN_ISPKG = value; }
    }

    public string SURGEN_PKGCONF
    {
        get { return _SURGEN_PKGCONF; }
        set { _SURGEN_PKGCONF = value; }
    }
    public double SURGEN_PAYABLE
    {
        get { return _SURGEN_PAYABLE; }
        set { _SURGEN_PAYABLE = value; }
    }
    public double SURGEN_NPAYABLE
    {
        get { return _SURGEN_NPAYABLE; }
        set { _SURGEN_NPAYABLE = value; }
    }
    public string SURGEN_PREMARKS
    {
        get { return _SURGEN_PREMARKS; }
        set { _SURGEN_PREMARKS = value; }
    }

    public string ASURGENDETAILS
    {
        get { return _ASURGENDETAILS; }
        set { _ASURGENDETAILS = value; }
    }
    public double ASURGEN_BILLAMNT
    {
        get { return _ASURGEN_BILLAMNT; }
        set { _ASURGEN_BILLAMNT = value; }
    }
    public string ASURGEN_ISPKG
    {
        get { return _ASURGEN_ISPKG; }
        set { _ASURGEN_ISPKG = value; }
    }
    public string ASURGEN_PKGCONF
    {
        get { return _ASURGEN_PKGCONF; }
        set { _ASURGEN_PKGCONF = value; }
    }

    public double ASURGEN_PAYABLE 
    {
        get { return _ASURGEN_PAYABLE; }
        set { _ASURGEN_PAYABLE = value; }
    }
    public double ASURGEN_NPAYABLE
    {
        get { return _ASURGEN_NPAYABLE; }
        set { _ASURGEN_NPAYABLE = value; }
    }
    public string ASURGEN_PREMARKS
    {
        get { return _ASURGEN_PREMARKS; }
        set { _ASURGEN_PREMARKS = value; }
    }
    public string ANAESTHAESTISTDETAILS
    {
        get { return _ANAESTHAESTISTDETAILS; }
        set { _ANAESTHAESTISTDETAILS = value; }
    }

    public double ANAESTHAESTIST_BILLAMNT
    {
        get { return _ANAESTHAESTIST_BILLAMNT; }
        set { _ANAESTHAESTIST_BILLAMNT = value; }
    }
    public string ANAESTHAESTIST_ISPKG
    {
        get { return _ANAESTHAESTIST_ISPKG; }
        set { _ANAESTHAESTIST_ISPKG = value; }
    }
    public string ANAESTHAESTIST_PKGCONF 
    {
        get { return _ANAESTHAESTIST_PKGCONF; }
        set { _ANAESTHAESTIST_PKGCONF = value; }
    }
    public double ANAESTHAESTIST_PAYABLE
    {
        get { return _ANAESTHAESTIST_PAYABLE; }
        set { _ANAESTHAESTIST_PAYABLE = value; }
    }

    public double ANAESTHAESTIST_NPAYABLE
    {
        get { return _ANAESTHAESTIST_NPAYABLE; }
        set { _ANAESTHAESTIST_NPAYABLE = value; }
    }
    public string ANAESTHAESTIST_PREMARKS
    {
        get { return _ANAESTHAESTIST_PREMARKS; }
        set { _ANAESTHAESTIST_PREMARKS = value; }
    }
    public string OTHCONSDETAILS
    {
        get { return _OTHCONSDETAILS; }
        set { _OTHCONSDETAILS = value; }
    }
    public double OTHCONS_BILLAMNT
    {
        get { return _OTHCONS_BILLAMNT; }
        set { _OTHCONS_BILLAMNT = value; }
    }

    public string OTHCONS_ISPKG
    {
        get { return _OTHCONS_ISPKG; }
        set { _OTHCONS_ISPKG = value; }
    }
    public string OTHCONS_PKGCONF
    {
        get { return _OTHCONS_PKGCONF; }
        set { _OTHCONS_PKGCONF = value; }
    }
    public double OTHCONS_PAYABLE 
    {
        get { return _OTHCONS_PAYABLE; }
        set { _OTHCONS_PAYABLE = value; }
    }
    public double OTHCONS_NPAYABLE
    {
        get { return _OTHCONS_NPAYABLE; }
        set { _OTHCONS_NPAYABLE = value; }
    }

    public string OTHCONS_PREMARKS
    {
        get { return _OTHCONS_PREMARKS; }
        set { _OTHCONS_PREMARKS = value; }
    }
    public string XRAYDETAILS 
    {
        get { return _XRAYDETAILS; }
        set { _XRAYDETAILS = value; }
    }
    public double XRAY_BILLAMNT
    {
        get { return _XRAY_BILLAMNT; }
        set { _XRAY_BILLAMNT = value; }
    }
    public string XRAY_ISPKG 
    {
        get { return _XRAY_ISPKG; }
        set { _XRAY_ISPKG = value; }
    }

    public string XRAY_PKGCONF
    {
        get { return _XRAY_PKGCONF; }
        set { _XRAY_PKGCONF = value; }
    }
    public double XRAY_PAYABLE
    {
        get { return _XRAY_PAYABLE; }
        set { _XRAY_PAYABLE = value; }
    }
    public double XRAY_NPAYABLE
    {
        get { return _XRAY_NPAYABLE; }
        set { _XRAY_NPAYABLE = value; }
    }
    public string XRAY_PREMARKS
    {
        get { return _XRAY_PREMARKS; }
        set { _XRAY_PREMARKS = value; }
    }

    public string ECGDETAILS
    {
        get { return _ECGDETAILS; }
        set { _ECGDETAILS = value; }
    }
    public double ECG_BILLAMNT
    {
        get { return _ECG_BILLAMNT; }
        set { _ECG_BILLAMNT = value; }
    }
    public string ECG_ISPKG
    {
        get { return _ECG_ISPKG; }
        set { _ECG_ISPKG = value; }
    }
    public string ECG_PKGCONF
    {
        get { return _ECG_PKGCONF; }
        set { _ECG_PKGCONF = value; }
    }

    public double ECG_PAYABLE 
    {
        get { return _ECG_PAYABLE; }
        set { _ECG_PAYABLE = value; }
    }
    public double ECG_NPAYABLE
    {
        get { return _ECG_NPAYABLE; }
        set { _ECG_NPAYABLE = value; }
    }
    public string ECG_PREMARKS
    {
        get { return _ECG_PREMARKS; }
        set { _ECG_PREMARKS = value; }
    }
    public string USGDETAILS
    {
        get { return _USGDETAILS; }
        set { _USGDETAILS = value; }
    }

    public double USG_BILLAMNT
    {
        get { return _USG_BILLAMNT; }
        set { _USG_BILLAMNT = value; }
    }
    public string USG_ISPKG
    {
        get { return _USG_ISPKG; }
        set { _USG_ISPKG = value; }
    }
    public string USG_PKGCONF
    {
        get { return _USG_PKGCONF; }
        set { _USG_PKGCONF = value; }
    }
    public double USG_PAYABLE
    {
        get { return _USG_PAYABLE; }
        set { _USG_PAYABLE = value; }
    }

    public double USG_NPAYABLE 
    {
        get { return _USG_NPAYABLE; }
        set { _USG_NPAYABLE = value; }
    }
    public string USG_PREMARKS
    {
        get { return _USG_PREMARKS; }
        set { _USG_PREMARKS = value; }
    }
    public string MRIDETAILS
    {
        get { return _MRIDETAILS; }
        set { _MRIDETAILS = value; }
    }
    public double MRI_BILLAMNT
    {
        get { return _MRI_BILLAMNT; }
        set { _MRI_BILLAMNT = value; }
    }

    public string MRI_ISPKG
    {
        get { return _MRI_ISPKG; }
        set { _MRI_ISPKG = value; }
    }
    public string MRI_PKGCONF
    {
        get { return _MRI_PKGCONF; }
        set { _MRI_PKGCONF = value; }
    }
    public double MRI_PAYABLE
    {
        get { return _MRI_PAYABLE; }
        set { _MRI_PAYABLE = value; }
    }
    public double MRI_NPAYABLE
    {
        get { return _MRI_NPAYABLE; }
        set { _MRI_NPAYABLE = value; }
    }

    public string MRI_PREMARKS
    {
        get { return _MRI_PREMARKS; }
        set { _MRI_PREMARKS = value; }
    }
    public string HPEDETAILS
    {
        get { return _HPEDETAILS; }
        set { _HPEDETAILS = value; }
    }
    public double HPE_BILLAMNT
    {
        get { return _HPE_BILLAMNT; }
        set { _HPE_BILLAMNT = value; }
    }
    public string HPE_ISPKG
    {
        get { return _HPE_ISPKG; }
        set { _HPE_ISPKG = value; }
    }

    public string HPE_PKGCONF
    {
        get { return _HPE_PKGCONF; }
        set { _HPE_PKGCONF = value; }
    }
    public double HPE_PAYABLE
    {
        get { return _HPE_PAYABLE; }
        set { _HPE_PAYABLE = value; }
    }
    public double HPE_NPAYABLE
    {
        get { return _HPE_NPAYABLE; }
        set { _HPE_NPAYABLE = value; }
    }
    public string HPE_PREMARKS
    {
        get { return _HPE_PREMARKS; }
        set { _HPE_PREMARKS = value; }
    }

    public string LABDETAILS
    {
        get { return _LABDETAILS; }
        set { _LABDETAILS = value; }
    }
    public double LAB_BILLAMNT
    {
        get { return _LAB_BILLAMNT; }
        set { _LAB_BILLAMNT = value; }
    }
    public string LAB_ISPKG
    {
        get { return _LAB_ISPKG; }
        set { _LAB_ISPKG = value; }
    }
    public string LAB_PKGCONF
    {
        get { return _LAB_PKGCONF; }
        set { _LAB_PKGCONF = value; }
    }

    public double LAB_PAYABLE
    {
        get { return _LAB_PAYABLE; }
        set { _LAB_PAYABLE = value; }
    }
    public double LAB_NPAYABLE
    {
        get { return _LAB_NPAYABLE; }
        set { _LAB_NPAYABLE = value; }
    }
    public string LAB_PREMARKS
    {
        get { return _LAB_PREMARKS; }
        set { _LAB_PREMARKS = value; }
    }
    public string BIOCHEMDETAILS
    {
        get { return _BIOCHEMDETAILS; }
        set { _BIOCHEMDETAILS = value; }
    }

    public double BIOCHEM_BILLAMNT
    {
        get { return _BIOCHEM_BILLAMNT; }
        set { _BIOCHEM_BILLAMNT = value; }
    }
    public string BIOCHEM_ISPKG
    {
        get { return _BIOCHEM_ISPKG; }
        set { _BIOCHEM_ISPKG = value; }
    }
    public string BIOCHEM_PKGCONF
    {
        get { return _BIOCHEM_PKGCONF; }
        set { _BIOCHEM_PKGCONF = value; }
    }
    public double BIOCHEM_PAYABLE
    {
        get { return _BIOCHEM_PAYABLE; }
        set { _BIOCHEM_PAYABLE = value; }
    }

    public double BIOCHEM_NPAYABLE
    {
        get { return _BIOCHEM_NPAYABLE; }
        set { _BIOCHEM_NPAYABLE = value; }
    }
    public string BIOCHEM_PREMARKS
    {
        get { return _BIOCHEM_PREMARKS; }
        set { _BIOCHEM_PREMARKS = value; }
    }
    public string HAEMATOLOGYDETAILS
    {
        get { return _HAEMATOLOGYDETAILS; }
        set { _HAEMATOLOGYDETAILS = value; }
    }
    public double HAEMATOLOGY_BILLAMNT
    {
        get { return _HAEMATOLOGY_BILLAMNT; }
        set { _HAEMATOLOGY_BILLAMNT = value; }
    }

    public string HAEMATOLOGY_ISPKG
    {
        get { return _HAEMATOLOGY_ISPKG; }
        set { _HAEMATOLOGY_ISPKG = value; }
    }
    public string HAEMATOLOGY_PKGCONF
    {
        get { return _HAEMATOLOGY_PKGCONF; }
        set { _HAEMATOLOGY_PKGCONF = value; }
    }
    public double HAEMATOLOGY_PAYABLE
    {
        get { return _HAEMATOLOGY_PAYABLE; }
        set { _HAEMATOLOGY_PAYABLE = value; }
    }
    public double HAEMATOLOGY_NPAYABLE
    {
        get { return _HAEMATOLOGY_NPAYABLE; }
        set { _HAEMATOLOGY_NPAYABLE = value; }
    }

    public string HAEMATOLOGY_PREMARKS
    {
        get { return _HAEMATOLOGY_PREMARKS; }
        set { _HAEMATOLOGY_PREMARKS = value; }
    }
    public string MICRODETAILS
    {
        get { return _MICRODETAILS; }
        set { _MICRODETAILS = value; }
    }
    public double MICRO_BILLAMNT
    {
        get { return _MICRO_BILLAMNT; }
        set { _MICRO_BILLAMNT = value; }
    }
    public string MICRO_ISPKG
    {
        get { return _MICRO_ISPKG; }
        set { _MICRO_ISPKG = value; }
    }

    public string MICRO_PKGCONF
    {
        get { return _MICRO_PKGCONF; }
        set { _MICRO_PKGCONF = value; }
    }
    public double MICRO_PAYABLE
    {
        get { return _MICRO_PAYABLE; }
        set { _MICRO_PAYABLE = value; }
    }
    public double MICRO_NPAYABLE
    {
        get { return _MICRO_NPAYABLE; }
        set { _MICRO_NPAYABLE = value; }
    }
    public string MICRO_PREMARKS
    {
        get { return _MICRO_PREMARKS; }
        set { _MICRO_PREMARKS = value; }
    }

    public string OTHDIAGDETAILS
    {
        get { return _OTHDIAGDETAILS; }
        set { _OTHDIAGDETAILS = value; }
    }
    public double OTHDIAG_BILLAMNT
    {
        get { return _OTHDIAG_BILLAMNT; }
        set { _OTHDIAG_BILLAMNT = value; }
    }
    public double OTHDIAG_ISPKG
    {
        get { return _OTHDIAG_ISPKG; }
        set { _OTHDIAG_ISPKG = value; }
    }
    public string OTHDIAG_PKGCONF
    {
        get { return _OTHDIAG_PKGCONF; }
        set { _OTHDIAG_PKGCONF = value; }
    }

    public double OTHDIAG_PAYABLE
    {
        get { return _OTHDIAG_PAYABLE; }
        set { _OTHDIAG_PAYABLE = value; }
    }
    public double OTHDIAG_NPAYABLE
    {
        get { return _OTHDIAG_NPAYABLE; }
        set { _OTHDIAG_NPAYABLE = value; }
    }
    public string OTHDIAG_PREMARKS
    {
        get { return _OTHDIAG_PREMARKS; }
        set { _OTHDIAG_PREMARKS = value; }
    }
    public string BLOODDETAILS
    {
        get { return _BLOODDETAILS; }
        set { _BLOODDETAILS = value; }
    }

    public double BLOOD_BILLAMNT 
    {
        get { return _BLOOD_BILLAMNT; }
        set { _BLOOD_BILLAMNT = value; }
    }
    public string BLOOD_ISPKG 
    {
        get { return _BLOOD_ISPKG; }
        set { _BLOOD_ISPKG = value; }
    }
    public string BLOOD_PKGCONF
    {
        get { return _BLOOD_PKGCONF; }
        set { _BLOOD_PKGCONF = value; }
    }
    public double BLOOD_PAYABLE
    {
        get { return _BLOOD_PAYABLE; }
        set { _BLOOD_PAYABLE = value; }
    }

    public double BLOOD_NPAYABLE
    {
        get { return _BLOOD_NPAYABLE; }
        set { _BLOOD_NPAYABLE = value; }
    }
    public string BLOOD_PREMARKS
    {
        get { return _BLOOD_PREMARKS; }
        set { _BLOOD_PREMARKS = value; }
    }
    public string DRUGSDETAILS
    {
        get { return _DRUGSDETAILS; }
        set { _DRUGSDETAILS = value; }
    }
    public double DRUGS_BILLAMNT
    {
        get { return _DRUGS_BILLAMNT; }
        set { _DRUGS_BILLAMNT = value; }
    }

    public string DRUGS_ISPKG 
    {
        get { return _DRUGS_ISPKG; }
        set { _DRUGS_ISPKG = value; }
    }
    public string DRUGS_PKGCONF
    {
        get { return _DRUGS_PKGCONF; }
        set { _DRUGS_PKGCONF = value; }
    }
    public double DRUGS_PAYABLE
    {
        get { return _DRUGS_PAYABLE; }
        set { _DRUGS_PAYABLE = value; }
    }
    public double DRUGS_NPAYABLE
    {
        get { return _DRUGS_NPAYABLE; }
        set { _DRUGS_NPAYABLE = value; }
    }

    public string DRUGS_PREMARKS
    {
        get { return _DRUGS_PREMARKS; }
        set { _DRUGS_PREMARKS = value; }
    }
    public string OTDETAILS
    {
        get { return _OTDETAILS; }
        set { _OTDETAILS = value; }
    }
    public double OT_BILLAMNT
    {
        get { return _OT_BILLAMNT; }
        set { _OT_BILLAMNT = value; }
    }
    public string OT_ISPKG
    {
        get { return _OT_ISPKG; }
        set { _OT_ISPKG = value; }
    }

    public string CONSUMABLESDETAILS
    {
        get { return _CONSUMABLESDETAILS; }
        set { _CONSUMABLESDETAILS = value; }
    }
    public double CONSUMABLES_BILLAMNT
    {
        get { return _CONSUMABLES_BILLAMNT; }
        set { _CONSUMABLES_BILLAMNT = value; }
    }
    public string CONSUMABLES_ISPKG
    {
        get { return _CONSUMABLES_ISPKG; }
        set { _CONSUMABLES_ISPKG = value; }
    }
    public string CONSUMABLES_PKGCONF 
    {
        get { return _CONSUMABLES_PKGCONF; }
        set { _CONSUMABLES_PKGCONF = value; }
    }

    public double CONSUMABLES_PAYABLE 
    {
        get { return _CONSUMABLES_PAYABLE; }
        set { _CONSUMABLES_PAYABLE = value; }
    }
    public double CONSUMABLES_NPAYABLE
    {
        get { return _CONSUMABLES_NPAYABLE; }
        set { _CONSUMABLES_NPAYABLE = value; }
    }
    public string CONSUMABLES_PREMARKS
    {
        get { return _CONSUMABLES_PREMARKS; }
        set { _CONSUMABLES_PREMARKS = value; }
    }
    public string IMPLANTSDETAILS
    {
        get { return _IMPLANTSDETAILS; }
        set { _IMPLANTSDETAILS = value; }
    }

    public double IMPLANTS_BILLAMNT
    {
        get { return _IMPLANTS_BILLAMNT; }
        set { _IMPLANTS_BILLAMNT = value; }
    }
    public double IMPLANTS_ISPKG 
    {
        get { return _IMPLANTS_ISPKG; }
        set { _IMPLANTS_ISPKG = value; }
    }
    public string IMPLANTS_PKGCONF
    {
        get { return _IMPLANTS_PKGCONF; }
        set { _IMPLANTS_PKGCONF = value; }
    }
    public double IMPLANTS_PAYABLE
    {
        get { return _IMPLANTS_PAYABLE; }
        set { _IMPLANTS_PAYABLE = value; }
    }

    public double IMPLANTS_NPAYABLE
    {
        get { return _IMPLANTS_NPAYABLE; }
        set { _IMPLANTS_NPAYABLE = value; }
    }
    public string IMPLANTS_PREMARKS
    {
        get { return _IMPLANTS_PREMARKS; }
        set { _IMPLANTS_PREMARKS = value; }
    }
    public string MISCPHARMADETAILS
    {
        get { return _MISCPHARMADETAILS; }
        set { _MISCPHARMADETAILS = value; }
    }
    public double MISCPHARMA_BILLAMNT
    {
        get { return _MISCPHARMA_BILLAMNT; }
        set { _MISCPHARMA_BILLAMNT = value; }
    }

    public string MISCPHARMA_ISPKG
    {
        get { return _MISCPHARMA_ISPKG; }
        set { _MISCPHARMA_ISPKG = value; }
    }
    public string MISCPHARMA_PKGCONF
    {
        get { return _MISCPHARMA_PKGCONF; }
        set { _MISCPHARMA_PKGCONF = value; }
    }
    public double MISCPHARMA_PAYABLE 
    {
        get { return _MISCPHARMA_PAYABLE; }
        set { _MISCPHARMA_PAYABLE = value; }
    }
    public double MISCPHARMA_NPAYABLE
    {
        get { return _MISCPHARMA_NPAYABLE; }
        set { _MISCPHARMA_NPAYABLE = value; }
    }

    public string MISCPHARMA_PREMARKS
    {
        get { return _MISCPHARMA_PREMARKS; }
        set { _MISCPHARMA_PREMARKS = value; }
    }
    public string ARLIMBSDETAILS
    {
        get { return _ARLIMBSDETAILS; }
        set { _ARLIMBSDETAILS = value; }
    }
    public double ARLIMBS_BILLAMNT
    {
        get { return _ARLIMBS_BILLAMNT; }
        set { _ARLIMBS_BILLAMNT = value; }
    }
    public string ARLIMBS_ISPKG
    {
        get { return _ARLIMBS_ISPKG; }
        set { _ARLIMBS_ISPKG = value; }
    }

    public string ARLIMBS_PKGCONF
    {
        get { return _ARLIMBS_PKGCONF; }
        set { _ARLIMBS_PKGCONF = value; }
    }
    public double ARLIMBS_PAYABLE
    {
        get { return _ARLIMBS_PAYABLE; }
        set { _ARLIMBS_PAYABLE = value; }
    }
    public double ARLIMBS_NPAYABLE
    {
        get { return _ARLIMBS_NPAYABLE; }
        set { _ARLIMBS_NPAYABLE = value; }
    }
    public string ARLIMBS_PREMARKS
    {
        get { return _ARLIMBS_PREMARKS; }
        set { _ARLIMBS_PREMARKS = value; }
    }

    public string EXTDURAPPDETAILS 
    {
        get { return _EXTDURAPPDETAILS; }
        set { _EXTDURAPPDETAILS = value; }
    }
    public double EXTDURAPP_BILLAMNT 
    {
        get { return _EXTDURAPP_BILLAMNT; }
        set { _EXTDURAPP_BILLAMNT = value; }
    }
    public string EXTDURAPP_ISPKG 
    {
        get { return _EXTDURAPP_ISPKG; }
        set { _EXTDURAPP_ISPKG = value; }
    }
    public string EXTDURAPP_PKGCONF
    {
        get { return _EXTDURAPP_PKGCONF; }
        set { _EXTDURAPP_PKGCONF = value; }
    }

    public double EXTDURAPP_PAYABLE
    {
        get { return _EXTDURAPP_PAYABLE; }
        set { _EXTDURAPP_PAYABLE = value; }
    }
    public double EXTDURAPP_NPAYABLE
    {
        get { return _EXTDURAPP_NPAYABLE; }
        set { _EXTDURAPP_NPAYABLE = value; }
    }
    public string EXTDURAPP_PREMARKS
    {
        get { return _EXTDURAPP_PREMARKS; }
        set { _EXTDURAPP_PREMARKS = value; }
    }
    public string IVFDETAILS
    {
        get { return _IVFDETAILS; }
        set { _IVFDETAILS = value; }
    }

    public double IVF_BILLAMNT 
    {
        get { return _IVF_BILLAMNT; }
        set { _IVF_BILLAMNT = value; }
    }
    public string IVF_ISPKG 
    {
        get { return _IVF_ISPKG; }
        set { _IVF_ISPKG = value; }
    }
    public string IVF_PKGCONF
    {
        get { return _IVF_PKGCONF; }
        set { _IVF_PKGCONF = value; }
    }
    public double IVF_PAYABLE 
    {
        get { return _IVF_PAYABLE; }
        set { _IVF_PAYABLE = value; }
    }

    public double IVF_NPAYABLE
    {
        get { return _IVF_NPAYABLE; }
        set { _IVF_NPAYABLE = value; }
    }
    public string IVF_PREMARKS
    {
        get { return _IVF_PREMARKS; }
        set { _IVF_PREMARKS = value; }
    }
    public string OPCHARGEDETAILS
    {
        get { return _OPCHARGEDETAILS; }
        set { _OPCHARGEDETAILS = value; }
    }
    public double OPCHARGE_BILLAMNT
    {
        get { return _OPCHARGE_BILLAMNT; }
        set { _OPCHARGE_BILLAMNT = value; }
    }

    public string OPCHARGE_ISPKG
    {
        get { return _OPCHARGE_ISPKG; }
        set { _OPCHARGE_ISPKG = value; }
    }
    public string OPCHARGE_PKGCONF
    {
        get { return _OPCHARGE_PKGCONF; }
        set { _OPCHARGE_PKGCONF = value; }
    }
    public double OPCHARGE_PAYABLE
    {
        get { return _OPCHARGE_PAYABLE; }
        set { _OPCHARGE_PAYABLE = value; }
    }
    public double OPCHARGE_NPAYABLE
    {
        get { return _OPCHARGE_NPAYABLE; }
        set { _OPCHARGE_NPAYABLE = value; }
    }

    public string OPCHARGE_PREMARKS
    {
        get { return _OPCHARGE_PREMARKS; }
        set { _OPCHARGE_PREMARKS = value; }
    }
    public string INSTRUMENTDETAILS
    {
        get { return _INSTRUMENTDETAILS; }
        set { _INSTRUMENTDETAILS = value; }
    }
    public double INSTRUMENT_BILLAMNT 
    {
        get { return _INSTRUMENT_BILLAMNT; }
        set { _INSTRUMENT_BILLAMNT = value; }
    }
    public string INSTRUMENT_ISPKG 
    {
        get { return _INSTRUMENT_ISPKG; }
        set { _INSTRUMENT_ISPKG = value; }
    }

    public string INSTRUMENT_PKGCONF
    {
        get { return _INSTRUMENT_PKGCONF; }
        set { _INSTRUMENT_PKGCONF = value; }
    }
    public double INSTRUMENT_PAYABLE
    {
        get { return _INSTRUMENT_PAYABLE; }
        set { _INSTRUMENT_PAYABLE = value; }
    }
    public double INSTRUMENT_NPAYABLE
    {
        get { return _INSTRUMENT_NPAYABLE; }
        set { _INSTRUMENT_NPAYABLE = value; }
    }
    public string INSTRUMENT_PREMARKS
    {
        get { return _INSTRUMENT_PREMARKS; }
        set { _INSTRUMENT_PREMARKS = value; }
    }

    public string SURGERYDETAILS
    {
        get { return _SURGERYDETAILS; }
        set { _SURGERYDETAILS = value; }
    }
    public double SURGERY_BILLAMNT
    {
        get { return _SURGERY_BILLAMNT; }
        set { _SURGERY_BILLAMNT = value; }
    }
    public string SURGERY_ISPKG 
    {
        get { return _SURGERY_ISPKG; }
        set { _SURGERY_ISPKG = value; }
    }
    public string SURGERY_PKGCONF
    {
        get { return _SURGERY_PKGCONF; }
        set { _SURGERY_PKGCONF = value; }
    }

    public double SURGERY_PAYABLE
    {
        get { return _SURGERY_PAYABLE; }
        set { _SURGERY_PAYABLE = value; }
    }
    public double SURGERY_NPAYABLE
    {
        get { return _SURGERY_NPAYABLE; }
        set { _SURGERY_NPAYABLE = value; }
    }
    public string SURGERY_PREMARKS
    {
        get { return _SURGERY_PREMARKS; }
        set { _SURGERY_PREMARKS = value; }
    }
    public string OTCHDETAILS
    {
        get { return _OTCHDETAILS; }
        set { _OTCHDETAILS = value; }
    }

    public double OTCH_BILLAMNT
    {
        get { return _OTCH_BILLAMNT; }
        set { _OTCH_BILLAMNT = value; }
    }
    public string OTCH_ISPKG
    {
        get { return _OTCH_ISPKG; }
        set { _OTCH_ISPKG = value; }
    }
    public string OTCH_PKGCONF
    {
        get { return _OTCH_PKGCONF; }
        set { _OTCH_PKGCONF = value; }
    }
    public double OTCH_PAYABLE
    {
        get { return _OTCH_PAYABLE; }
        set { _OTCH_PAYABLE = value; }
    }

    public double OTCH_NPAYABLE
    {
        get { return _OTCH_NPAYABLE; }
        set { _OTCH_NPAYABLE = value; }
    }
    public string OTCH_PREMARKS
    {
        get { return _OTCH_PREMARKS; }
        set { _OTCH_PREMARKS = value; }
    }
    public string OTHSURDETAILS
    {
        get { return _OTHSURDETAILS; }
        set { _OTHSURDETAILS = value; }
    }
    public double OTHSUR_BILLAMNT
    {
        get { return _OTHSUR_BILLAMNT; }
        set { _OTHSUR_BILLAMNT = value; }
    }

    public string OTHSUR_ISPKG
    {
        get { return _OTHSUR_ISPKG; }
        set { _OTHSUR_ISPKG = value; }
    }
    public string OTHSUR_PKGCONF 
    {
        get { return _OTHSUR_PKGCONF; }
        set { _OTHSUR_PKGCONF = value; }
    }
    public double OTHSUR_PAYABLE
    {
        get { return _OTHSUR_PAYABLE; }
        set { _OTHSUR_PAYABLE = value; }
    }
    public double OTHSUR_NPAYABLE 
    {
        get { return _OTHSUR_NPAYABLE; }
        set { _OTHSUR_NPAYABLE = value; }
    }

    public string OTHSUR_PREMARKS
    {
        get { return _OTHSUR_PREMARKS; }
        set { _OTHSUR_PREMARKS = value; }
    }
    public string DIALYSISDETAILS
    {
        get { return _DIALYSISDETAILS; }
        set { _DIALYSISDETAILS = value; }
    }
    public double DIALYSIS_BILLAMNT
    {
        get { return _DIALYSIS_BILLAMNT; }
        set { _DIALYSIS_BILLAMNT = value; }
    }
    public string DIALYSIS_ISPKG
    {
        get { return _DIALYSIS_ISPKG; }
        set { _DIALYSIS_ISPKG = value; }
    }

    public string DIALYSIS_PKGCONF 
    {
        get { return _DIALYSIS_PKGCONF; }
        set { _DIALYSIS_PKGCONF = value; }
    }
    public double DIALYSIS_PAYABLE
    {
        get { return _DIALYSIS_PAYABLE; }
        set { _DIALYSIS_PAYABLE = value; }
    }
    public double DIALYSIS_NPAYABLE
    {
        get { return _DIALYSIS_NPAYABLE; }
        set { _DIALYSIS_NPAYABLE = value; }
    }
    public string DIALYSIS_PREMARKS
    {
        get { return _DIALYSIS_PREMARKS; }
        set { _DIALYSIS_PREMARKS = value; }
    }

    public string CHEMOTHERAPYDETAILS  
    {
        get { return _CHEMOTHERAPYDETAILS; }
        set { _CHEMOTHERAPYDETAILS = value; }
    }
    public double CHEMOTHERAPY_BILLAMNT
    {
        get { return _CHEMOTHERAPY_BILLAMNT; }
        set { _CHEMOTHERAPY_BILLAMNT = value; }
    }
    public string CHEMOTHERAPY_ISPKG
    {
        get { return _CHEMOTHERAPY_ISPKG; }
        set { _CHEMOTHERAPY_ISPKG = value; }
    }
    public string CHEMOTHERAPY_PKGCONF 
    {
        get { return _CHEMOTHERAPY_PKGCONF; }
        set { _CHEMOTHERAPY_PKGCONF = value; }
    }

    public double CHEMOTHERAPY_PAYABLE
    {
        get { return _CHEMOTHERAPY_PAYABLE; }
        set { _CHEMOTHERAPY_PAYABLE = value; }
    }
    public double CHEMOTHERAPY_NPAYABLE
    {
        get { return _CHEMOTHERAPY_NPAYABLE; }
        set { _CHEMOTHERAPY_NPAYABLE = value; }
    }
    public string CHEMOTHERAPY_PREMARKS
    {
        get { return _CHEMOTHERAPY_PREMARKS; }
        set { _CHEMOTHERAPY_PREMARKS = value; }
    }
    public string RADIOTHERAPYDETAILS
    {
        get { return _RADIOTHERAPYDETAILS; }
        set { _RADIOTHERAPYDETAILS = value; }
    }

    public double RADIOTHERAPY_BILLAMNT
    {
        get { return _RADIOTHERAPY_BILLAMNT; }
        set { _RADIOTHERAPY_BILLAMNT = value; }
    }
    public string RADIOTHERAPY_ISPKG
    {
        get { return _RADIOTHERAPY_ISPKG; }
        set { _RADIOTHERAPY_ISPKG = value; }
    }
    public string RADIOTHERAPY_PKGCONF
    {
        get { return _RADIOTHERAPY_PKGCONF; }
        set { _RADIOTHERAPY_PKGCONF = value; }
    }
    public double RADIOTHERAPY_PAYABLE
    {
        get { return _RADIOTHERAPY_PAYABLE; }
        set { _RADIOTHERAPY_PAYABLE = value; }
    }

    public double RADIOTHERAPY_NPAYABLE 
    {
        get { return _RADIOTHERAPY_NPAYABLE; }
        set { _RADIOTHERAPY_NPAYABLE = value; }
    }
    public string RADIOTHERAPY_PREMARKS
    {
        get { return _RADIOTHERAPY_PREMARKS; }
        set { _RADIOTHERAPY_PREMARKS = value; }
    }
    public string ADMISSIONDETAILS
    {
        get { return _ADMISSIONDETAILS; }
        set { _ADMISSIONDETAILS = value; }
    }
    public double ADMISSION_BILLAMNT
    {
        get { return _ADMISSION_BILLAMNT; }
        set { _ADMISSION_BILLAMNT = value; }
    }

    public string ADMISSION_ISPKG
    {
        get { return _ADMISSION_ISPKG; }
        set { _ADMISSION_ISPKG = value; }
    }
    public string ADMISSION_PKGCONF
    {
        get { return _ADMISSION_PKGCONF; }
        set { _ADMISSION_PKGCONF = value; }
    }
    public double ADMISSION_PAYABLE
    {
        get { return _ADMISSION_PAYABLE; }
        set { _ADMISSION_PAYABLE = value; }
    }
    public double ADMISSION_NPAYABLE
    {
        get { return _ADMISSION_NPAYABLE; }
        set { _ADMISSION_NPAYABLE = value; }
    }

    public string ADMISSION_PREMARKS
    {
        get { return _ADMISSION_PREMARKS; }
        set { _ADMISSION_PREMARKS = value; }
    }
    public string ADMINDETAILS
    {
        get { return _ADMINDETAILS; }
        set { _ADMINDETAILS = value; }
    }
    public double ADMIN_BILLAMNT
    {
        get { return _ADMIN_BILLAMNT; }
        set { _ADMIN_BILLAMNT = value; }
    }
    public string ADMIN_ISPKG
    {
        get { return _ADMIN_ISPKG; }
        set { _ADMIN_ISPKG = value; }
    }

    public string ADMIN_PKGCONF
    {
        get { return _ADMIN_PKGCONF; }
        set { _ADMIN_PKGCONF = value; }
    }
    public double ADMIN_PAYABLE
    {
        get { return _ADMIN_PAYABLE; }
        set { _ADMIN_PAYABLE = value; }
    }
    public double ADMIN_NPAYABLE
    {
        get { return _ADMIN_NPAYABLE; }
        set { _ADMIN_NPAYABLE = value; }
    }
    public string ADMIN_PREMARKS
    {
        get { return _ADMIN_PREMARKS; }
        set { _ADMIN_PREMARKS = value; }
    }

    public string REGDETAILS
    {
        get { return _REGDETAILS; }
        set { _REGDETAILS = value; }
    }
    public double REG_BILLAMNT
    {
        get { return _REG_BILLAMNT; }
        set { _REG_BILLAMNT = value; }
    }
    public string REG_ISPKG 
    {
        get { return _REG_ISPKG; }
        set { _REG_ISPKG = value; }
    }
    public string REG_PKGCONF
    {
        get { return _REG_PKGCONF; }
        set { _REG_PKGCONF = value; }
    }

    public double REG_PAYABLE 
    {
        get { return _REG_PAYABLE; }
        set { _REG_PAYABLE = value; }
    }
    public double REG_NPAYABLE
    {
        get { return _REG_NPAYABLE; }
        set { _REG_NPAYABLE = value; }
    }
    public string REG_PREMARKS
    {
        get { return _REG_PREMARKS; }
        set { _REG_PREMARKS = value; }
    }
    public string SERVICECHRGDETAILS
    {
        get { return _SERVICECHRGDETAILS; }
        set { _SERVICECHRGDETAILS = value; }
    }

    public double SERVICECHRG_BILLAMNT
    {
        get { return _SERVICECHRG_BILLAMNT; }
        set { _SERVICECHRG_BILLAMNT = value; }
    }
    public string SERVICECHRG_ISPKG
    {
        get { return _SERVICECHRG_ISPKG; }
        set { _SERVICECHRG_ISPKG = value; }
    }
    public string SERVICECHRG_PKGCONF
    {
        get { return _SERVICECHRG_PKGCONF; }
        set { _SERVICECHRG_PKGCONF = value; }
    }
    public double SERVICECHRG_PAYABLE
    {
        get { return _SERVICECHRG_PAYABLE; }
        set { _SERVICECHRG_PAYABLE = value; }
    }

    public double SERVICECHRG_NPAYABLE
    {
        get { return _SERVICECHRG_NPAYABLE; }
        set { _SERVICECHRG_NPAYABLE = value; }
    }
    public string SERVICECHRG_PREMARKS
    {
        get { return _SERVICECHRG_PREMARKS; }
        set { _SERVICECHRG_PREMARKS = value; }
    }
    public string PHONECHRGDETAILS
    {
        get { return _PHONECHRGDETAILS; }
        set { _PHONECHRGDETAILS = value; }
    }
    public double PHONECHRG_BILLAMNT
    {
        get { return _PHONECHRG_BILLAMNT; }
        set { _PHONECHRG_BILLAMNT = value; }
    }

    public string PHONECHRG_ISPKG
    {
        get { return _PHONECHRG_ISPKG; }
        set { _PHONECHRG_ISPKG = value; }
    }
    public string PHONECHRG_PKGCONF
    {
        get { return _PHONECHRG_PKGCONF; }
        set { _PHONECHRG_PKGCONF = value; }
    }
    public double PHONECHRG_PAYABLE
    {
        get { return _PHONECHRG_PAYABLE; }
        set { _PHONECHRG_PAYABLE = value; }
    }
    public double PHONECHRG_NPAYABLE
    {
        get { return _PHONECHRG_NPAYABLE; }
        set { _PHONECHRG_NPAYABLE = value; }
    }

    public string PHONECHRG_PREMARKS 
    {
        get { return _PHONECHRG_PREMARKS; }
        set { _PHONECHRG_PREMARKS = value; }
    }
    public string DIETDETAILS 
    {
        get { return _DIETDETAILS; }
        set { _DIETDETAILS = value; }
    }
    public double DIET_BILLAMNT
    {
        get { return _DIET_BILLAMNT; }
        set { _DIET_BILLAMNT = value; }
    }
    public double DIET_ISPKG
    {
        get { return _DIET_ISPKG; }
        set { _DIET_ISPKG = value; }
    }

    public string AMBULANCEDETAILS
    {
        get { return _AMBULANCEDETAILS; }
        set { _AMBULANCEDETAILS = value; }
    }
    public double AMBULANCE_BILLAMNT
    {
        get { return _AMBULANCE_BILLAMNT; }
        set { _AMBULANCE_BILLAMNT = value; }
    }
    public string AMBULANCE_ISPKG
    {
        get { return _AMBULANCE_ISPKG; }
        set { _AMBULANCE_ISPKG = value; }
    }
    public string AMBULANCE_PKGCONF
    {
        get { return _AMBULANCE_PKGCONF; }
        set { _AMBULANCE_PKGCONF = value; }
    }

    public double AMBULANCE_PAYABLE 
    {
        get { return _AMBULANCE_PAYABLE; }
        set { _AMBULANCE_PAYABLE = value; }
    }
    public double AMBULANCE_NPAYABLE 
    {
        get { return _AMBULANCE_NPAYABLE; }
        set { _AMBULANCE_NPAYABLE = value; }
    }
    public string AMBULANCE_PREMARKS 
    {
        get { return _AMBULANCE_PREMARKS; }
        set { _AMBULANCE_PREMARKS = value; }
    }
    public string PROCEDUREDETAILS 
    {
        get { return _PROCEDUREDETAILS; }
        set { _PROCEDUREDETAILS = value; }
    }

    public double PROCEDURE_BILLAMNT
    {
        get { return _PROCEDURE_BILLAMNT; }
        set { _PROCEDURE_BILLAMNT = value; }
    }
    public string PROCEDURE_ISPKG 
    {
        get { return _PROCEDURE_ISPKG; }
        set { _PROCEDURE_ISPKG = value; }
    }
    public string PROCEDURE_PKGCONF
    {
        get { return _PROCEDURE_PKGCONF; }
        set { _PROCEDURE_PKGCONF = value; }
    }
    public double PROCEDURE_PAYABLE
    {
        get { return _PROCEDURE_PAYABLE; }
        set { _PROCEDURE_PAYABLE = value; }
    }

    public double PROCEDURE_NPAYABLE 
    {
        get { return _PROCEDURE_NPAYABLE; }
        set { _PROCEDURE_NPAYABLE = value; }
    }
    public string PROCEDURE_PREMARKS
    {
        get { return _PROCEDURE_PREMARKS; }
        set { _PROCEDURE_PREMARKS = value; }
    }
    public string MLCCHRGDETAILS
    {
        get { return _MLCCHRGDETAILS; }
        set { _MLCCHRGDETAILS = value; }
    }
    public double MLCCHRG_BILLAMNT
    {
        get { return _MLCCHRG_BILLAMNT; }
        set { _MLCCHRG_BILLAMNT = value; }
    }

    public string MLCCHRG_ISPKG
    {
        get { return _MLCCHRG_ISPKG; }
        set { _MLCCHRG_ISPKG = value; }
    }
    public string MLCCHRG_PKGCONF 
    {
        get { return _MLCCHRG_PKGCONF; }
        set { _MLCCHRG_PKGCONF = value; }
    }
    public double MLCCHRG_PAYABLE 
    {
        get { return _MLCCHRG_PAYABLE; }
        set { _MLCCHRG_PAYABLE = value; }
    }
    public double MLCCHRG_NPAYABLE 
    {
        get { return _MLCCHRG_NPAYABLE; }
        set { _MLCCHRG_NPAYABLE = value; }
    }

    public string MLCCHRG_PREMARKS 
    {
        get { return _MLCCHRG_PREMARKS; }
        set { _MLCCHRG_PREMARKS = value; }
    }
    public string PHOTOTHERAPYDETAILS
    {
        get { return _PHOTOTHERAPYDETAILS; }
        set { _PHOTOTHERAPYDETAILS = value; }
    }
    public double PHOTOTHERAPY_BILLAMNT
    {
        get { return _PHOTOTHERAPY_BILLAMNT; }
        set { _PHOTOTHERAPY_BILLAMNT = value; }
    }
    public string PHOTOTHERAPY_ISPKG
    {
        get { return _PHOTOTHERAPY_ISPKG; }
        set { _PHOTOTHERAPY_ISPKG = value; }
    }

    public string PHOTOTHERAPY_PKGCONF
    {
        get { return _PHOTOTHERAPY_PKGCONF; }
        set { _PHOTOTHERAPY_PKGCONF = value; }
    }
    public double PHOTOTHERAPY_PAYABLE
    {
        get { return _PHOTOTHERAPY_PAYABLE; }
        set { _PHOTOTHERAPY_PAYABLE = value; }
    }
    public double PHOTOTHERAPY_NPAYABLE
    {
        get { return _PHOTOTHERAPY_NPAYABLE; }
        set { _PHOTOTHERAPY_NPAYABLE = value; }
    }
    public string PHOTOTHERAPY_PREMARKS
    {
        get { return _PHOTOTHERAPY_PREMARKS; }
        set { _PHOTOTHERAPY_PREMARKS = value; }
    }

    public string PHYSIODETAILS
    {
        get { return _PHYSIODETAILS; }
        set { _PHYSIODETAILS = value; }
    }
    public double PHYSIO_BILLAMNT
    {
        get { return _PHYSIO_BILLAMNT; }
        set { _PHYSIO_BILLAMNT = value; }
    }
    public string PHYSIO_ISPKG
    {
        get { return _PHYSIO_ISPKG; }
        set { _PHYSIO_ISPKG = value; }
    }
    public string PHYSIO_PKGCONF
    {
        get { return _PHYSIO_PKGCONF; }
        set { _PHYSIO_PKGCONF = value; }
    }

    public double PHYSIO_PAYABLE 
    {
        get { return _PHYSIO_PAYABLE; }
        set { _PHYSIO_PAYABLE = value; }
    }
    public double PHYSIO_NPAYABLE 
    {
        get { return _PHYSIO_NPAYABLE; }
        set { _PHYSIO_NPAYABLE = value; }
    }
    public string PHYSIO_PREMARKS
    {
        get { return _PHYSIO_PREMARKS; }
        set { _PHYSIO_PREMARKS = value; }
    }
    public string DRESSINGDETAILS
    {
        get { return _DRESSINGDETAILS; }
        set { _DRESSINGDETAILS = value; }
    }

    public double DRESSING_BILLAMNT
    {
        get { return _DRESSING_BILLAMNT; }
        set { _DRESSING_BILLAMNT = value; }
    }
    public string DRESSING_ISPKG
    {
        get { return _DRESSING_ISPKG; }
        set { _DRESSING_ISPKG = value; }
    }
    public string DRESSING_PKGCONF
    {
        get { return _DRESSING_PKGCONF; }
        set { _DRESSING_PKGCONF = value; }
    }
    public double DRESSING_PAYABLE
    {
        get { return _DRESSING_PAYABLE; }
        set { _DRESSING_PAYABLE = value; }
    }

    public double DRESSING_NPAYABLE 
    {
        get { return _DRESSING_NPAYABLE; }
        set { _DRESSING_NPAYABLE = value; }
    }
    public string DRESSING_PREMARKS 
    {
        get { return _DRESSING_PREMARKS; }
        set { _DRESSING_PREMARKS = value; }
    }
    public string NEBULIZATIONDETAILS 
    {
        get { return _NEBULIZATIONDETAILS; }
        set { _NEBULIZATIONDETAILS = value; }
    }
    public double NEBULIZATION_BILLAMNT
    {
        get { return _NEBULIZATION_BILLAMNT; }
        set { _NEBULIZATION_BILLAMNT = value; }
    }

    public string NEBULIZATION_ISPKG  
    {
        get { return _NEBULIZATION_ISPKG; }
        set { _NEBULIZATION_ISPKG = value; }
    }
    public string NEBULIZATION_PKGCONF
    {
        get { return _NEBULIZATION_PKGCONF; }
        set { _NEBULIZATION_PKGCONF = value; }
    }
    public double NEBULIZATION_PAYABLE
    {
        get { return _NEBULIZATION_PAYABLE; }
        set { _NEBULIZATION_PAYABLE = value; }
    }
    public double NEBULIZATION_NPAYABLE
    {
        get { return _NEBULIZATION_NPAYABLE; }
        set { _NEBULIZATION_NPAYABLE = value; }
    }

    public string NEBULIZATION_PREMARKS
    {
        get { return _NEBULIZATION_PREMARKS; }
        set { _NEBULIZATION_PREMARKS = value; }
    }
    public string OXYGENDETAILS
    {
        get { return _OXYGENDETAILS; }
        set { _OXYGENDETAILS = value; }
    }
    public double OXYGEN_BILLAMNT
    {
        get { return _OXYGEN_BILLAMNT; }
        set { _OXYGEN_BILLAMNT = value; }
    }
    public string OXYGEN_ISPKG
    {
        get { return _OXYGEN_ISPKG; }
        set { _OXYGEN_ISPKG = value; }
    }

    public string OXYGEN_PKGCONF 
    {
        get { return _OXYGEN_PKGCONF; }
        set { _OXYGEN_PKGCONF = value; }
    }
    public double OXYGEN_PAYABLE
    {
        get { return _OXYGEN_PAYABLE; }
        set { _OXYGEN_PAYABLE = value; }
    }
    public double OXYGEN_NPAYABLE
    {
        get { return _OXYGEN_NPAYABLE; }
        set { _OXYGEN_NPAYABLE = value; }
    }
    public string OXYGEN_PREMARKS
    {
        get { return _OXYGEN_PREMARKS; }
        set { _OXYGEN_PREMARKS = value; }
    }

    public string MONITORDETAILS
    {
        get { return _MONITORDETAILS; }
        set { _MONITORDETAILS = value; }
    }
    public double MONITOR_BILLAMNT
    {
        get { return _MONITOR_BILLAMNT; }
        set { _MONITOR_BILLAMNT = value; }
    }
    public string MONITOR_ISPKG
    {
        get { return _MONITOR_ISPKG; }
        set { _MONITOR_ISPKG = value; }
    }
    public string MONITOR_PKGCONF
    {
        get { return _MONITOR_PKGCONF; }
        set { _MONITOR_PKGCONF = value; }
    }

    public double MONITOR_PAYABLE
    {
        get { return _MONITOR_PAYABLE; }
        set { _MONITOR_PAYABLE = value; }
    }
    public double MONITOR_NPAYABLE
    {
        get { return _MONITOR_NPAYABLE; }
        set { _MONITOR_NPAYABLE = value; }
    }
    public string MONITOR_PREMARKS
    {
        get { return _MONITOR_PREMARKS; }
        set { _MONITOR_PREMARKS = value; }
    }
    public string VENTILATORDETAILS
    {
        get { return _VENTILATORDETAILS; }
        set { _VENTILATORDETAILS = value; }
    }

    public double VENTILATOR_NPAYABLE
    {
        get { return _VENTILATOR_NPAYABLE; }
        set { _VENTILATOR_NPAYABLE = value; }
    }
    public string VENTILATOR_PREMARKS
    {
        get { return _VENTILATOR_PREMARKS; }
        set { _VENTILATOR_PREMARKS = value; }
    }
    public string MISCELLANEOUSDETAILS
    {
        get { return _MISCELLANEOUSDETAILS; }
        set { _MISCELLANEOUSDETAILS = value; }
    }
    public double MISCELLANEOUS_BILLAMNT
    {
        get { return _MISCELLANEOUS_BILLAMNT; }
        set { _MISCELLANEOUS_BILLAMNT = value; }
    }

    public string MISCELLANEOUS_ISPKG
    {
        get { return _MISCELLANEOUS_ISPKG; }
        set { _MISCELLANEOUS_ISPKG = value; }
    }
    public string MISCELLANEOUS_PKGCONF
    {
        get { return _MISCELLANEOUS_PKGCONF; }
        set { _MISCELLANEOUS_PKGCONF = value; }
    }
    public double MISCELLANEOUS_PAYABLE
    {
        get { return _MISCELLANEOUS_PAYABLE; }
        set { _MISCELLANEOUS_PAYABLE = value; }
    }
    public double MISCELLANEOUS_NPAYABLE
    {
        get { return _MISCELLANEOUS_NPAYABLE; }
        set { _MISCELLANEOUS_NPAYABLE = value; }
    }

    public string MISCELLANEOUS_PREMARKS
    {
        get { return _MISCELLANEOUS_PREMARKS; }
        set { _MISCELLANEOUS_PREMARKS = value; }
    }
    public string ESTABLISHMENTDETAILS
    {
        get { return _ESTABLISHMENTDETAILS; }
        set { _ESTABLISHMENTDETAILS = value; }
    }
    public double ESTABLISHMENT_BILLAMNT
    {
        get { return _ESTABLISHMENT_BILLAMNT; }
        set { _ESTABLISHMENT_BILLAMNT = value; }
    }
    public string ESTABLISHMENT_ISPKG
    {
        get { return _ESTABLISHMENT_ISPKG; }
        set { _ESTABLISHMENT_ISPKG = value; }
    }

    public string ESTABLISHMENT_PKGCONF 
    {
        get { return _ESTABLISHMENT_PKGCONF; }
        set { _ESTABLISHMENT_PKGCONF = value; }
    }
    public double ESTABLISHMENT_PAYABLE 
    {
        get { return _ESTABLISHMENT_PAYABLE; }
        set { _ESTABLISHMENT_PAYABLE = value; }
    }
    public double ESTABLISHMENT_NPAYABLE
    {
        get { return _ESTABLISHMENT_NPAYABLE; }
        set { _ESTABLISHMENT_NPAYABLE = value; }
    }
    public string ESTABLISHMENT_PREMARKS
    {
        get { return _ESTABLISHMENT_PREMARKS; }
        set { _ESTABLISHMENT_PREMARKS = value; }
    }

    public string MISCOTHCHRGDETAILS
    {
        get { return _MISCOTHCHRGDETAILS; }
        set { _MISCOTHCHRGDETAILS = value; }
    }
    public double MISCOTHCHRG_BILLAMNT
    {
        get { return _MISCOTHCHRG_BILLAMNT; }
        set { _MISCOTHCHRG_BILLAMNT = value; }
    }
    public string MISCOTHCHRG_ISPKG
    {
        get { return _MISCOTHCHRG_ISPKG; }
        set { _MISCOTHCHRG_ISPKG = value; }
    }
    public string MISCOTHCHRG_PKGCONF
    {
        get { return _MISCOTHCHRG_PKGCONF; }
        set { _MISCOTHCHRG_PKGCONF = value; }
    }

    public double MISCOTHCHRG_PAYABLE 
    {
        get { return _MISCOTHCHRG_PAYABLE; }
        set { _MISCOTHCHRG_PAYABLE = value; }
    }
    public double MISCOTHCHRG_NPAYABLE
    {
        get { return _MISCOTHCHRG_NPAYABLE; }
        set { _MISCOTHCHRG_NPAYABLE = value; }
    }
    public string MISCOTHCHRG_PREMARKS
    {
        get { return _MISCOTHCHRG_PREMARKS; }
        set { _MISCOTHCHRG_PREMARKS = value; }
    }
    public string DOCUMENTATIONDETAILS
    {
        get { return _DOCUMENTATIONDETAILS; }
        set { _DOCUMENTATIONDETAILS = value; }
    }

    public double DOCUMENTATION_BILLAMNT
    {
        get { return _DOCUMENTATION_BILLAMNT; }
        set { _DOCUMENTATION_BILLAMNT = value; }
    }
    public string DOCUMENTATION_ISPKG
    {
        get { return _DOCUMENTATION_ISPKG; }
        set { _DOCUMENTATION_ISPKG = value; }
    }
    public string DOCUMENTATION_PKGCONF
    {
        get { return _DOCUMENTATION_PKGCONF; }
        set { _DOCUMENTATION_PKGCONF = value; }
    }
    public double DOCUMENTATION_PAYABLE
    {
        get { return _DOCUMENTATION_PAYABLE; }
        set { _DOCUMENTATION_PAYABLE = value; }
    }

    public double DOCUMENTATION_NPAYABLE
    {
        get { return _DOCUMENTATION_NPAYABLE; }
        set { _DOCUMENTATION_NPAYABLE = value; }
    }
    public string DOCUMENTATION_PREMARKS
    {
        get { return _DOCUMENTATION_PREMARKS; }
        set { _DOCUMENTATION_PREMARKS = value; }
    }
    public string TPACHRGDETAILS
    {
        get { return _TPACHRGDETAILS; }
        set { _TPACHRGDETAILS = value; }
    }
    public double TPACHRG_BILLAMNT
    {
        get { return _TPACHRG_BILLAMNT; }
        set { _TPACHRG_BILLAMNT = value; }
    }

    public string TPACHRG_ISPKG
    {
        get { return _TPACHRG_ISPKG; }
        set { _TPACHRG_ISPKG = value; }
    }
    public string TPACHRG_PKGCONF
    {
        get { return _TPACHRG_PKGCONF; }
        set { _TPACHRG_PKGCONF = value; }
    }
    public double TPACHRG_PAYABLE 
    {
        get { return _TPACHRG_PAYABLE; }
        set { _TPACHRG_PAYABLE = value; }
    }
    public double TPACHRG_NPAYABLE
    {
        get { return _TPACHRG_NPAYABLE; }
        set { _TPACHRG_NPAYABLE = value; }
    }

    public string TPACHRG_PREMARKS
    {
        get { return _TPACHRG_PREMARKS; }
        set { _TPACHRG_PREMARKS = value; }
    }
    public string SURCHRGDETAILS 
    {
        get { return _SURCHRGDETAILS; }
        set { _SURCHRGDETAILS = value; }
    }
    public double SURCHRG_BILLAMNT
    {
        get { return _SURCHRG_BILLAMNT; }
        set { _SURCHRG_BILLAMNT = value; }
    }
    public string SURCHRG_ISPKG
    {
        get { return _SURCHRG_ISPKG; }
        set { _SURCHRG_ISPKG = value; }
    }

    public string SURCHRG_PKGCONF
    {
        get { return _SURCHRG_PKGCONF; }
        set { _SURCHRG_PKGCONF = value; }
    }
    public double SURCHRG_PAYABLE 
    {
        get { return _SURCHRG_PAYABLE; }
        set { _SURCHRG_PAYABLE = value; }
    }
    public double SURCHRG_NPAYABLE
    {
        get { return _SURCHRG_NPAYABLE; }
        set { _SURCHRG_NPAYABLE = value; }
    }
    public string SURCHRG_PREMARKS
    {
        get { return _SURCHRG_PREMARKS; }
        set { _SURCHRG_PREMARKS = value; }
    }

    public string LUXURYTAXDETAILS 
    {
        get { return _LUXURYTAXDETAILS; }
        set { _LUXURYTAXDETAILS = value; }
    }
    public double LUXURYTAX_BILLAMNT
    {
        get { return _LUXURYTAX_BILLAMNT; }
        set { _LUXURYTAX_BILLAMNT = value; }
    }
    public string LUXURYTAX_ISPKG
    {
        get { return _LUXURYTAX_ISPKG; }
        set { _LUXURYTAX_ISPKG = value; }
    }
    public string LUXURYTAX_PKGCONF
    {
        get { return _LUXURYTAX_PKGCONF; }
        set { _LUXURYTAX_PKGCONF = value; }
    }

    public double LUXURYTAX_PAYABLE
    {
        get { return _LUXURYTAX_PAYABLE; }
        set { _LUXURYTAX_PAYABLE = value; }
    }
    public double LUXURYTAX_NPAYABLE
    {
        get { return _LUXURYTAX_NPAYABLE; }
        set { _LUXURYTAX_NPAYABLE = value; }
    }
    public string LUXURYTAX_PREMARKS
    {
        get { return _LUXURYTAX_PREMARKS; }
        set { _LUXURYTAX_PREMARKS = value; }
    }
    public string OTHTAXBYHOSPDETAILS
    {
        get { return _OTHTAXBYHOSPDETAILS; }
        set { _OTHTAXBYHOSPDETAILS = value; }
    }

    public double OTHTAXBYHOSP_BILLAMNT
    {
        get { return _OTHTAXBYHOSP_BILLAMNT; }
        set { _OTHTAXBYHOSP_BILLAMNT = value; }
    }
    public string OTHTAXBYHOSP_ISPKG
    {
        get { return _OTHTAXBYHOSP_ISPKG; }
        set { _OTHTAXBYHOSP_ISPKG = value; }
    }
    public string OTHTAXBYHOSP_PKGCONF
    {
        get { return _OTHTAXBYHOSP_PKGCONF; }
        set { _OTHTAXBYHOSP_PKGCONF = value; }
    }
    public double OTHTAXBYHOSP_PAYABLE
    {
        get { return _OTHTAXBYHOSP_PAYABLE; }
        set { _OTHTAXBYHOSP_PAYABLE = value; }
    }

    public double OTHTAXBYHOSP_NPAYABLE
    {
        get { return _OTHTAXBYHOSP_NPAYABLE; }
        set { _OTHTAXBYHOSP_NPAYABLE = value; }
    }
    public string OTHTAXBYHOSP_PREMARKS
    {
        get { return _OTHTAXBYHOSP_PREMARKS; }
        set { _OTHTAXBYHOSP_PREMARKS = value; }
    }
    public string ADDITIONAL1_DESC
    {
        get { return _ADDITIONAL1_DESC; }
        set { _ADDITIONAL1_DESC = value; }
    }
    public string ADDITIONAL1_DETAIL
    {
        get { return _ADDITIONAL1_DETAIL; }
        set { _ADDITIONAL1_DETAIL = value; }
    }

    public double ADDITIONAL1_BILLAMNT
    {
        get { return _ADDITIONAL1_BILLAMNT; }
        set { _ADDITIONAL1_BILLAMNT = value; }
    }
    public string ADDITIONAL1_ISPKG
    {
        get { return _ADDITIONAL1_ISPKG; }
        set { _ADDITIONAL1_ISPKG = value; }
    }
    public string ADDITIONAL1_PKGCONF
    {
        get { return _ADDITIONAL1_PKGCONF; }
        set { _ADDITIONAL1_PKGCONF = value; }
    }
    public double ADDITIONAL1_PAYABLE
    {
        get { return _ADDITIONAL1_PAYABLE; }
        set { _ADDITIONAL1_PAYABLE = value; }
    }

    public double ADDITIONAL1_NPAYABLE
    {
        get { return _ADDITIONAL1_NPAYABLE; }
        set { _ADDITIONAL1_NPAYABLE = value; }
    }
    public string ADDITIONAL1_PREMARKS
    {
        get { return _ADDITIONAL1_PREMARKS; }
        set { _ADDITIONAL1_PREMARKS = value; }
    }
    public string ADDITIONAL2_DESC
    {
        get { return _ADDITIONAL2_DESC; }
        set { _ADDITIONAL2_DESC = value; }
    }
    public string ADDITIONAL2_DETAIL
    {
        get { return _ADDITIONAL2_DETAIL; }
        set { _ADDITIONAL2_DETAIL = value; }
    }

    public double ADDITIONAL2_BILLAMNT
    {
        get { return _ADDITIONAL2_BILLAMNT; }
        set { _ADDITIONAL2_BILLAMNT = value; }
    }
    public string ADDITIONAL2_ISPKG
    {
        get { return _ADDITIONAL2_ISPKG; }
        set { _ADDITIONAL2_ISPKG = value; }
    }
    public string ADDITIONAL2_PKGCONF
    {
        get { return _ADDITIONAL2_PKGCONF; }
        set { _ADDITIONAL2_PKGCONF = value; }
    }
    public double ADDITIONAL2_PAYABLE
    {
        get { return _ADDITIONAL2_PAYABLE; }
        set { _ADDITIONAL2_PAYABLE = value; }
    }

    public double ADDITIONAL2_NPAYABLE
    {
        get { return _ADDITIONAL2_NPAYABLE; }
        set { _ADDITIONAL2_NPAYABLE = value; }
    }
    public string ADDITIONAL2_PREMARKS
    {
        get { return _ADDITIONAL2_PREMARKS; }
        set { _ADDITIONAL2_PREMARKS = value; }
    }
    public string ADDITIONAL3_DESC  
    {
        get { return _ADDITIONAL3_DESC; }
        set { _ADDITIONAL3_DESC = value; }
    }
    public string ADDITIONAL3_DETAIL
    {
        get { return _ADDITIONAL3_DETAIL; }
        set { _ADDITIONAL3_DETAIL = value; }
    }

    public double ADDITIONAL3_BILLAMNT
    {
        get { return _ADDITIONAL3_BILLAMNT; }
        set { _ADDITIONAL3_BILLAMNT = value; }
    }
    public string ADDITIONAL3_ISPKG  
    {
        get { return _ADDITIONAL3_ISPKG; }
        set { _ADDITIONAL3_ISPKG = value; }
    }
    public string ADDITIONAL3_PKGCONF
    {
        get { return _ADDITIONAL3_PKGCONF; }
        set { _ADDITIONAL3_PKGCONF = value; }
    }
    public double ADDITIONAL3_PAYABLE
    {
        get { return _ADDITIONAL3_PAYABLE; }
        set { _ADDITIONAL3_PAYABLE = value; }
    }

    public double ADDITIONAL3_NPAYABLE
    {
        get { return _ADDITIONAL3_NPAYABLE; }
        set { _ADDITIONAL3_NPAYABLE = value; }
    }
    public string ADDITIONAL3_PREMARKS
    {
        get { return _ADDITIONAL3_PREMARKS; }
        set { _ADDITIONAL3_PREMARKS = value; }
    }
    public string ADDITIONAL4_DESC
    {
        get { return _ADDITIONAL4_DESC; }
        set { _ADDITIONAL4_DESC = value; }
    }
    public string ADDITIONAL4_DETAIL 
    {
        get { return _ADDITIONAL4_DETAIL; }
        set { _ADDITIONAL4_DETAIL = value; }
    }

    public double ADDITIONAL4_BILLAMNT
    {
        get { return _ADDITIONAL4_BILLAMNT; }
        set { _ADDITIONAL4_BILLAMNT = value; }
    }
    public string ADDITIONAL4_ISPKG 
    {
        get { return _ADDITIONAL4_ISPKG; }
        set { _ADDITIONAL4_ISPKG = value; }
    }
    public string ADDITIONAL4_PKGCONF
    {
        get { return _ADDITIONAL4_PKGCONF; }
        set { _ADDITIONAL4_PKGCONF = value; }
    }
    public double ADDITIONAL4_PAYABLE
    {
        get { return _ADDITIONAL4_PAYABLE; }
        set { _ADDITIONAL4_PAYABLE = value; }
    }

    public double ADDITIONAL4_NPAYABLE
    {
        get { return _ADDITIONAL4_NPAYABLE; }
        set { _ADDITIONAL4_NPAYABLE = value; }
    }
    public string ADDITIONAL4_PREMARKS
    {
        get { return _ADDITIONAL4_PREMARKS; }
        set { _ADDITIONAL4_PREMARKS = value; }
    }
    public string ADDITIONAL5_DESC 
    {
        get { return _ADDITIONAL5_DESC; }
        set { _ADDITIONAL5_DESC = value; }
    }
    public string ADDITIONAL5_DETAIL 
    {
        get { return _ADDITIONAL5_DETAIL; }
        set { _ADDITIONAL5_DETAIL = value; }
    }

    public double ADDITIONAL5_BILLAMNT
    {
        get { return _ADDITIONAL5_BILLAMNT; }
        set { _ADDITIONAL5_BILLAMNT = value; }
    }
    public string ADDITIONAL5_ISPKG   
    {
        get { return _ADDITIONAL5_ISPKG; }
        set { _ADDITIONAL5_ISPKG = value; }
    }
    public string ADDITIONAL5_PKGCONF 
    {
        get { return _ADDITIONAL5_PKGCONF; }
        set { _ADDITIONAL5_PKGCONF = value; }
    }
    public double ADDITIONAL5_PAYABLE 
    {
        get { return _ADDITIONAL5_PAYABLE; }
        set { _ADDITIONAL5_PAYABLE = value; }
    }

    public double ADDITIONAL5_NPAYABLE
    {
        get { return _ADDITIONAL5_NPAYABLE; }
        set { _ADDITIONAL5_NPAYABLE = value; }
    }
    public string ADDITIONAL5_PREMARKS
    {
        get { return _ADDITIONAL5_PREMARKS; }
        set { _ADDITIONAL5_PREMARKS = value; }
    }
    public string TOTALPKG  
    {
        get { return _TOTALPKG; }
        set { _TOTALPKG = value; }
    }
    public string BILLTOT  
    {
        get { return _BILLTOT; }
        set { _BILLTOT = value; }
    }

    public string PRINCIPAL_DIAG  
    {
        get { return _PRINCIPAL_DIAG; }
        set { _PRINCIPAL_DIAG = value; }
    }
    public string DIFFERENTIAL_DIAG
    {
        get { return _DIFFERENTIAL_DIAG; }
        set { _DIFFERENTIAL_DIAG = value; }
    }
    public string PACKAGE_RATE1   
    {
        get { return _PACKAGE_RATE1; }
        set { _PACKAGE_RATE1 = value; }
    }
    public string PACKAGE_PROC2   
    {
        get { return _PACKAGE_PROC2; }
        set { _PACKAGE_PROC2 = value; }
    }

    public string PACKAGE_RATE2
    {
        get { return _PACKAGE_RATE2; }
        set { _PACKAGE_RATE2 = value; }
    }
    public string PACKAGE_PROC3
    {
        get { return _PACKAGE_PROC3; }
        set { _PACKAGE_PROC3 = value; }
    }
    public string PACKAGE_RATE3
    {
        get { return _PACKAGE_RATE3; }
        set { _PACKAGE_RATE3 = value; }
    }
    public string PACKAGE_PROC4
    {
        get { return _PACKAGE_PROC4; }
        set { _PACKAGE_PROC4 = value; }
    }

    public string PACKAGE_RATE4
    {
        get { return _PACKAGE_RATE4; }
        set { _PACKAGE_RATE4 = value; }
    }
    public string PACKAGE_PROC5
    {
        get { return _PACKAGE_PROC5; }
        set { _PACKAGE_PROC5 = value; }
    }
    public string PACKAGE_PROC6
    {
        get { return _PACKAGE_PROC6; }
        set { _PACKAGE_PROC6 = value; }
    }
    public string PACKAGE_PROC7
    {
        get { return _PACKAGE_PROC7; }
        set { _PACKAGE_PROC7 = value; }
    }
    public string PACKAGE_PROC8
    {
        get { return _PACKAGE_PROC8; }
        set { _PACKAGE_PROC8 = value; }
    }
    public string PACKAGE_PROC9
    {
        get { return _PACKAGE_PROC9; }
        set { _PACKAGE_PROC9 = value; }
    }
    public string PACKAGE_PROC10
    {
        get { return _PACKAGE_PROC10; }
        set { _PACKAGE_PROC10 = value; }
    }
    public string PACKAGE_PROC11
    {
        get { return _PACKAGE_PROC11; }
        set { _PACKAGE_PROC11 = value; }
    }
    public string PACKAGE_PROC12
    {
        get { return _PACKAGE_PROC12; }
        set { _PACKAGE_PROC12 = value; }
    }
    public string PACKAGE_PROC13
    {
        get { return _PACKAGE_PROC13; }
        set { _PACKAGE_PROC13 = value; }
    }
    public string PACKAGE_PROC14
    {
        get { return _PACKAGE_PROC14; }
        set { _PACKAGE_PROC14 = value; }
    }
    public string PACKAGE_PROC15
    {
        get { return _PACKAGE_PROC15; }
        set { _PACKAGE_PROC15 = value; }
    }
    public string PACKAGE_PROC16
    {
        get { return _PACKAGE_PROC16; }
        set { _PACKAGE_PROC16 = value; }
    }
    public string PACKAGE_PROC17
    {
        get { return _PACKAGE_PROC17; }
        set { _PACKAGE_PROC17 = value; }
    }
    public string PACKAGE_PROC18
    {
        get { return _PACKAGE_PROC18; }
        set { _PACKAGE_PROC18 = value; }
    }
    public string PACKAGE_PROC19
    {
        get { return _PACKAGE_PROC19; }
        set { _PACKAGE_PROC19 = value; }
    }
    public string PACKAGE_PROC20
    {
        get { return _PACKAGE_PROC20; }
        set { _PACKAGE_PROC20 = value; }
    }

    public string PACKAGE_RATE5
    {
        get { return _PACKAGE_RATE5; }
        set { _PACKAGE_RATE5 = value; }
    }
    public string PACKAGE_RATE6
    {
        get { return _PACKAGE_RATE6; }
        set { _PACKAGE_RATE6 = value; }
    }

    public string PACKAGE_RATE7
    {
        get { return _PACKAGE_RATE7; }
        set { _PACKAGE_RATE7 = value; }
    }

    public string PACKAGE_RATE8
    {
        get { return _PACKAGE_RATE8; }
        set { _PACKAGE_RATE8 = value; }
    }

    public string PACKAGE_RATE9
    {
        get { return _PACKAGE_RATE9; }
        set { _PACKAGE_RATE9 = value; }
    }

    public string PACKAGE_RATE10
    {
        get { return _PACKAGE_RATE10; }
        set { _PACKAGE_RATE10 = value; }
    }

    public string PACKAGE_RATE11
    {
        get { return _PACKAGE_RATE11; }
        set { _PACKAGE_RATE11 = value; }
    }

    public string PACKAGE_RATE12
    {
        get { return _PACKAGE_RATE12; }
        set { _PACKAGE_RATE12 = value; }
    }

    public string PACKAGE_RATE13
    {
        get { return _PACKAGE_RATE13; }
        set { _PACKAGE_RATE13 = value; }
    }

    public string PACKAGE_RATE14
    {
        get { return _PACKAGE_RATE14; }
        set { _PACKAGE_RATE14 = value; }
    }

    public string PACKAGE_RATE15
    {
        get { return _PACKAGE_RATE15; }
        set { _PACKAGE_RATE15 = value; }
    }

    public string PACKAGE_RATE16
    {
        get { return _PACKAGE_RATE16; }
        set { _PACKAGE_RATE16 = value; }
    }

    public string PACKAGE_RATE17
    {
        get { return _PACKAGE_RATE17; }
        set { _PACKAGE_RATE17 = value; }
    }

    public string PACKAGE_RATE18
    {
        get { return _PACKAGE_RATE18; }
        set { _PACKAGE_RATE18 = value; }
    }

    public string PACKAGE_RATE19
    {
        get { return _PACKAGE_RATE19; }
        set { _PACKAGE_RATE19 = value; }
    }

    public string PACKAGE_RATE20
    {
        get { return _PACKAGE_RATE20; }
        set { _PACKAGE_RATE20 = value; }
    }

    public string PATDISPHOTO 
    {
        get { return _PATDISPHOTO; }
        set { _PATDISPHOTO = value; }
    }

    public string PATSATLETTER 
    {
        get { return _PATSATLETTER; }
        set { _PATSATLETTER = value; }
    }
    public string FIELD_DOCTOR 
    {
        get { return _FIELD_DOCTOR; }
        set { _FIELD_DOCTOR = value; }
    }
    public string FIELD_REMARKS
    {
        get { return _FIELD_REMARKS; }
        set { _FIELD_REMARKS = value; }
    }
    public string FIELD_REPORT 
    {
        get { return _FIELD_REPORT; }
        set { _FIELD_REPORT = value; }
    }

    public string REPORTTIME  
    {
        get { return _REPORTTIME; }
        set { _REPORTTIME = value; }
    }
    public string REPORTBY  
    {
        get { return _REPORTBY; }
        set { _REPORTBY = value; }
    }
    public string ASSIGNED_DOCTOR
    {
        get { return _ASSIGNED_DOCTOR; }
        set { _ASSIGNED_DOCTOR = value; }
    }
    public string ASSIGNED_REMARKS
    {
        get { return _ASSIGNED_REMARKS; }
        set { _ASSIGNED_REMARKS = value; }
    }

    public string ASSIGNEDTIME
    {
        get { return _ASSIGNEDTIME; }
        set { _ASSIGNEDTIME = value; }
    }
    public string ASSIGNEDBY
    {
        get { return _ASSIGNEDBY; }
        set { _ASSIGNEDBY = value; }
    }
    public string FIELD_DOCTORID
    {
        get { return _FIELD_DOCTORID; }
        set { _FIELD_DOCTORID = value; }
    }
    public string ASSIGNED_DOCTORID
    {
        get { return _ASSIGNED_DOCTORID; }
        set { _ASSIGNED_DOCTORID = value; }
    }

    public string PACKAGEAPL_PROC1
    {
        get { return _PACKAGEAPL_PROC1; }
        set { _PACKAGEAPL_PROC1 = value; }
    }
    public string PACKAGEAPL_RATE1
    {
        get { return _PACKAGEAPL_RATE1; }
        set { _PACKAGEAPL_RATE1 = value; }
    }
    public string PACKAGEAPL_PROC2
    {
        get { return _PACKAGEAPL_PROC2; }
        set { _PACKAGEAPL_PROC2 = value; }
    }
    public string PACKAGEAPL_RATE2
    {
        get { return _PACKAGEAPL_RATE2; }
        set { _PACKAGEAPL_RATE2 = value; }
    }

    public string PACKAGEAPL_PROC3
    {
        get { return _PACKAGEAPL_PROC3; }
        set { _PACKAGEAPL_PROC3 = value; }
    }
    public string PACKAGEAPL_RATE3
    {
        get { return _PACKAGEAPL_RATE3; }
        set { _PACKAGEAPL_RATE3 = value; }
    }
    public string PACKAGEAPL_PROC4
    {
        get { return _PACKAGEAPL_PROC4; }
        set { _PACKAGEAPL_PROC4 = value; }
    }
    public string PACKAGEAPL_RATE4
    {
        get { return _PACKAGEAPL_RATE4; }
        set { _PACKAGEAPL_RATE4 = value; }
    }

    public string PACKAGEAPL_PROC5
    {
        get { return _PACKAGEAPL_PROC5; }
        set { _PACKAGEAPL_PROC5 = value; }
    }
    public string PACKAGEAPL_RATE5
    {
        get { return _PACKAGEAPL_RATE5; }
        set { _PACKAGEAPL_RATE5 = value; }
    }
    public string FVSTATUS
    {
        get { return _FVSTATUS; }
        set { _FVSTATUS = value; }
    }
    public double APVR_AMT
    {
        get { return _APVR_AMT; }
        set { _APVR_AMT = value; }
    }

    public string APVR_AMTWORDS
    {
        get { return _APVR_AMTWORDS; }
        set { _APVR_AMTWORDS = value; }
    }
    public string APVR_STATUS
    {
        get { return _APVR_STATUS; }
        set { _APVR_STATUS = value; }
    }
    public string APVR_REMARKS
    {
        get { return _APVR_REMARKS; }
        set { _APVR_REMARKS = value; }
    }
    public string APVR_BY
    {
        get { return _APVR_BY; }
        set { _APVR_BY = value; }
    }

    public string APVR_TIME
    {
        get { return _APVR_TIME; }
        set { _APVR_TIME = value; }
    }
    public double CMO_AMT
    {
        get { return _CMO_AMT; }
        set { _CMO_AMT = value; }
    }
    public string CMO_AMTWORDS
    {
        get { return _CMO_AMTWORDS; }
        set { _CMO_AMTWORDS = value; }
    }
    public string CMO_STATUS
    {
        get { return _CMO_STATUS; }
        set { _CMO_STATUS = value; }
    }

    public string CMO_REMARKS
    {
        get { return _CMO_REMARKS; }
        set { _CMO_REMARKS = value; }
    }
    public string CMO_BY
    {
        get { return _CMO_BY; }
        set { _CMO_BY = value; }
    }
    public string CMO_TIME
    {
        get { return _CMO_TIME;; }
        set { _CMO_TIME = value; }
    }
    public double CLAIMHEAD_AMT
    {
        get { return _CLAIMHEAD_AMT; }
        set { _CLAIMHEAD_AMT = value; }
    }

    public string CLAIMHEAD_AMTWORDS
    {
        get { return _CLAIMHEAD_AMTWORDS; }
        set { _CLAIMHEAD_AMTWORDS = value; }
    }
    public string CLAIMHEAD_STATUS
    {
        get { return _CLAIMHEAD_STATUS; }
        set { _CLAIMHEAD_STATUS = value; }
    }
    public string CLAIMHEAD_REMARKS
    {
        get { return _CLAIMHEAD_REMARKS ; }
        set { _CLAIMHEAD_REMARKS = value; }
    }
    public string CLAIMHEAD_BY  
    {
        get { return _CLAIMHEAD_BY; }
        set { _CLAIMHEAD_BY = value; }
    }

    public string CLAIMHEAD_TIME
    {
        get { return _CLAIMHEAD_TIME; }
        set { _CLAIMHEAD_TIME = value; }
    }
    public string DEATH_DETAILS
    {
        get { return _DEATH_DETAILS; }
        set { _DEATH_DETAILS = value; }
    }
    public double CLAIM_ICUCHARGES_CAP
    {
        get { return _CLAIM_ICUCHARGES_CAP; }
        set { _CLAIM_ICUCHARGES_CAP = value; }
    }
    public double CLAIM_MEDICINE_CAP
    {
        get { return _CLAIM_MEDICINE_CAP; }
        set { _CLAIM_MEDICINE_CAP = value; }
    }

    public double CLAIM_INVESTIGATION_CAP
    {
        get { return _CLAIM_INVESTIGATION_CAP; }
        set { _CLAIM_INVESTIGATION_CAP = value; }
    }
    public double CLAIM_SURGEON_CAP
    {
        get { return _CLAIM_SURGEON_CAP; }
        set { _CLAIM_SURGEON_CAP = value; }
    }
    public double CLAIM_ASSTSURGEON_CAP
    {
        get { return _CLAIM_ASSTSURGEON_CAP; }
        set { _CLAIM_ASSTSURGEON_CAP = value; }
    }
    public double CLAIM_ANESTHESIA_CAP
    {
        get { return _CLAIM_ANESTHESIA_CAP; }
        set { _CLAIM_ANESTHESIA_CAP = value; }
    }

    public double CLAIM_OT_CAP  
    {
        get { return _CLAIM_OT_CAP; }
        set { _CLAIM_OT_CAP = value; }
    }
    public double CLAIM_DUR_STAY_CAP 
    {
        get { return _CLAIM_DUR_STAY_CAP; }
        set { _CLAIM_DUR_STAY_CAP = value; }
    }
    public double CLAIM_OT_PACKAGECAP
    {
        get { return _CLAIM_OT_PACKAGECAP; }
        set { _CLAIM_OT_PACKAGECAP = value; }
    }
    public double CLAIM_OTHER_CAP  
    {
        get { return _CLAIM_OTHER_CAP; }
        set { _CLAIM_OTHER_CAP = value; }
    }

    public string CLAIM_COPAYMENT
    {
        get { return _CLAIM_COPAYMENT; }
        set { _CLAIM_COPAYMENT = value; }
    }
    public string CLAIM_COPAYMENT_TYPE
    {
        get { return _CLAIM_COPAYMENT_TYPE; }
        set { _CLAIM_COPAYMENT_TYPE = value; }
    }
    public double CLAIM_COPAYMENT_PERC
    {
        get { return _CLAIM_COPAYMENT_PERC; }
        set { _CLAIM_COPAYMENT_PERC = value; }
    }
    public double CLAIM_COPAYMENT_AMT 
    {
        get { return _CLAIM_COPAYMENT_AMT; }
        set { _CLAIM_COPAYMENT_AMT = value; }
    }

    public string CLAIM_COPAYMENT_REMARKS
    {
        get { return _CLAIM_COPAYMENT_REMARKS; }
        set { _CLAIM_COPAYMENT_REMARKS = value; }
    }

    public string DISCHARGE_TYPE
    {
        get { return _DISCHARGE_TYPE; }
        set { _DISCHARGE_TYPE = value; }
    }

    //Added by Nithya on 25/3/2014 - Implants Used
    public string IMPLANTSUSED
    {
        get { return _IMPLANTSUSED; }
        set { _IMPLANTSUSED = value; }
    }

    public string IMPLANTSTYPE
    {
        get { return _IMPLANTSTYPE; }
        set { _IMPLANTSTYPE = value; }
    }

    public string IMPLANTSNAME
    {
        get { return _IMPLANTSNAME; }
        set { _IMPLANTSNAME = value; }
    }
    //END

    public string IMPLANTSOPTION
    {
        get { return _IMPLANTSOPTION; }
        set { _IMPLANTSOPTION = value; }
    }
    public int IMPLANTSCOUNT
    {
        get { return _IMPLANTSCOUNT; }
        set { _IMPLANTSCOUNT = value; }
    }
    public string IMPLANTSBARCODE
    {
        get { return _IMPLANTSBARCODE; }
        set { _IMPLANTSBARCODE = value; }
    }
    public string IMPLANTSEXPIRYDATE
    {
        get { return _IMPLANTSEXPIRYDATE; }
        set { _IMPLANTSEXPIRYDATE = value; }
    }
    public string IMPLANTSBARCODEFILE
    {
        get { return _IMPLANTSBARCODEFILE; }
        set { _IMPLANTSBARCODEFILE = value; }
    }
    public string IMPLANTSTYPE2
    {
        get { return _IMPLANTSTYPE2; }
        set { _IMPLANTSTYPE2 = value; }
    }
    public string IMPLANTSNAME2
    {
        get { return _IMPLANTSNAME2; }
        set { _IMPLANTSNAME2 = value; }
    }
    public string IMPLANTSBARCODE2
    {
        get { return _IMPLANTSBARCODE2; }
        set { _IMPLANTSBARCODE2 = value; }
    }
    public string IMPLANTSEXPIRYDATE2
    {
        get { return _IMPLANTSEXPIRYDATE2; }
        set { _IMPLANTSEXPIRYDATE2 = value; }
    }
    public string IMPLANTSBARCODEFILE2
    {
        get { return _IMPLANTSBARCODEFILE2; }
        set { _IMPLANTSBARCODEFILE2 = value; }
    }
    public string IMPLANTSTYPE3
    {
        get { return _IMPLANTSTYPE3; }
        set { _IMPLANTSTYPE3 = value; }
    }
    public string IMPLANTSNAME3
    {
        get { return _IMPLANTSNAME3; }
        set { _IMPLANTSNAME3 = value; }
    }
    public string IMPLANTSBARCODE3
    {
        get { return _IMPLANTSBARCODE3; }
        set { _IMPLANTSBARCODE3 = value; }
    }
    public string IMPLANTSEXPIRYDATE3
    {
        get { return _IMPLANTSEXPIRYDATE3; }
        set { _IMPLANTSEXPIRYDATE3 = value; }
    }
    public string IMPLANTSBARCODEFILE3
    {
        get { return _IMPLANTSBARCODEFILE3; }
        set { _IMPLANTSBARCODEFILE3 = value; }
    }


    public string IMPLANTSTYPE4
    {
        get { return _IMPLANTSTYPE4; }
        set { _IMPLANTSTYPE4 = value; }
    }
    public string IMPLANTSNAME4
    {
        get { return _IMPLANTSNAME4; }
        set { _IMPLANTSNAME4 = value; }
    }
    public string IMPLANTSBARCODE4
    {
        get { return _IMPLANTSBARCODE4; }
        set { _IMPLANTSBARCODE4 = value; }
    }
    public string IMPLANTSEXPIRYDATE4
    {
        get { return _IMPLANTSEXPIRYDATE4; }
        set { _IMPLANTSEXPIRYDATE4 = value; }
    }
    public string IMPLANTSBARCODEFILE4
    {
        get { return _IMPLANTSBARCODEFILE4; }
        set { _IMPLANTSBARCODEFILE4 = value; }
    }

    public string IMPLANTSTYPE5
    {
        get { return _IMPLANTSTYPE5; }
        set { _IMPLANTSTYPE5 = value; }
    }
    public string IMPLANTSNAME5
    {
        get { return _IMPLANTSNAME5; }
        set { _IMPLANTSNAME5 = value; }
    }
    public string IMPLANTSBARCODE5
    {
        get { return _IMPLANTSBARCODE5; }
        set { _IMPLANTSBARCODE5 = value; }
    }
    public string IMPLANTSEXPIRYDATE5
    {
        get { return _IMPLANTSEXPIRYDATE5; }
        set { _IMPLANTSEXPIRYDATE5 = value; }
    }
    public string IMPLANTSBARCODEFILE5
    {
        get { return _IMPLANTSBARCODEFILE5; }
        set { _IMPLANTSBARCODEFILE5 = value; }
    }

    public string PACKAGE_PRO_NOOFSTAY
    {
        get { return _PACKAGE_PRO_NOOFSTAY; }
        set { _PACKAGE_PRO_NOOFSTAY = value; }
    }
    public string PACKAGE_PRO_SUB_TOTAL
    {
        get { return _PACKAGE_PRO_SUB_TOTAL; }
        set { _PACKAGE_PRO_SUB_TOTAL = value; }
    }

    public string PACKAGE_PRO_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PRO_NOOFSTAY_FLAG; }
        set { _PACKAGE_PRO_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC2_NOOFSTAY
    {
        get { return _PACKAGE_PROC2_NOOFSTAY; }
        set { _PACKAGE_PROC2_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC2_SUB_TOTAL
    {
        get { return _PACKAGE_PROC2_SUB_TOTAL; }
        set { _PACKAGE_PROC2_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC2_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC2_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC3_NOOFSTAY
    {
        get { return _PACKAGE_PROC3_NOOFSTAY; }
        set { _PACKAGE_PROC3_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC3_SUB_TOTAL
    {
        get { return _PACKAGE_PROC3_SUB_TOTAL; }
        set { _PACKAGE_PROC3_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC3_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC3_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC4_NOOFSTAY
    {
        get { return _PACKAGE_PROC4_NOOFSTAY; }
        set { _PACKAGE_PROC4_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC4_SUB_TOTAL
    {
        get { return _PACKAGE_PROC4_SUB_TOTAL; }
        set { _PACKAGE_PROC4_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC4_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC4_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC5_NOOFSTAY
    {
        get { return _PACKAGE_PROC5_NOOFSTAY; }
        set { _PACKAGE_PROC5_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC5_SUB_TOTAL
    {
        get { return _PACKAGE_PROC5_SUB_TOTAL; }
        set { _PACKAGE_PROC5_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC5_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC5_NOOFSTAY_FLAG = value; }
    }

      public string PACKAGE_PRO_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PRO_NOOFSTAY_COUNT; }
        set { _PACKAGE_PRO_NOOFSTAY_COUNT = value; }
    }

      public string PACKAGE_PROC2_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC2_NOOFSTAY_COUNT = value; }
    }

       public string PACKAGE_PROC3_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC3_NOOFSTAY_COUNT = value; }
    }
       public string PACKAGE_PROC4_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC4_NOOFSTAY_COUNT = value; }
    }

      public string PACKAGE_PROC5_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC5_NOOFSTAY_COUNT = value; }
    }


      public string PACKAGE_PROC6_NOOFSTAY
      {
          get { return _PACKAGE_PROC6_NOOFSTAY; }
          set { _PACKAGE_PROC6_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC7_NOOFSTAY
      {
          get { return _PACKAGE_PROC7_NOOFSTAY; }
          set { _PACKAGE_PROC7_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC8_NOOFSTAY
      {
          get { return _PACKAGE_PROC8_NOOFSTAY; }
          set { _PACKAGE_PROC8_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC9_NOOFSTAY
      {
          get { return _PACKAGE_PROC9_NOOFSTAY; }
          set { _PACKAGE_PROC9_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC10_NOOFSTAY
      {
          get { return _PACKAGE_PROC10_NOOFSTAY; }
          set { _PACKAGE_PROC10_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC11_NOOFSTAY
      {
          get { return _PACKAGE_PROC11_NOOFSTAY; }
          set { _PACKAGE_PROC11_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC12_NOOFSTAY
      {
          get { return _PACKAGE_PROC12_NOOFSTAY; }
          set { _PACKAGE_PROC12_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC13_NOOFSTAY
      {
          get { return _PACKAGE_PROC13_NOOFSTAY; }
          set { _PACKAGE_PROC13_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC14_NOOFSTAY
      {
          get { return _PACKAGE_PROC14_NOOFSTAY; }
          set { _PACKAGE_PROC14_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC15_NOOFSTAY
      {
          get { return _PACKAGE_PROC15_NOOFSTAY; }
          set { _PACKAGE_PROC15_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC16_NOOFSTAY
      {
          get { return _PACKAGE_PROC16_NOOFSTAY; }
          set { _PACKAGE_PROC16_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC17_NOOFSTAY
      {
          get { return _PACKAGE_PROC17_NOOFSTAY; }
          set { _PACKAGE_PROC17_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC18_NOOFSTAY
      {
          get { return _PACKAGE_PROC18_NOOFSTAY; }
          set { _PACKAGE_PROC18_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC19_NOOFSTAY
      {
          get { return _PACKAGE_PROC19_NOOFSTAY; }
          set { _PACKAGE_PROC19_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC20_NOOFSTAY
      {
          get { return _PACKAGE_PROC20_NOOFSTAY; }
          set { _PACKAGE_PROC20_NOOFSTAY = value; }
      }

      public string PACKAGE_PROC6_SUB_TOTAL
      {
          get { return _PACKAGE_PROC6_SUB_TOTAL; }
          set { _PACKAGE_PROC6_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC6_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC6_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC6_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC6_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC6_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC6_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC7_SUB_TOTAL
      {
          get { return _PACKAGE_PROC7_SUB_TOTAL; }
          set { _PACKAGE_PROC7_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC7_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC7_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC7_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC7_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC7_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC7_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC8_SUB_TOTAL
      {
          get { return _PACKAGE_PROC8_SUB_TOTAL; }
          set { _PACKAGE_PROC8_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC8_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC8_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC8_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC8_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC8_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC8_NOOFSTAY_COUNT = value; }
      }
      public string PACKAGE_PROC9_SUB_TOTAL
      {
          get { return _PACKAGE_PROC9_SUB_TOTAL; }
          set { _PACKAGE_PROC9_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC9_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC9_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC9_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC9_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC9_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC9_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC10_SUB_TOTAL
      {
          get { return _PACKAGE_PROC10_SUB_TOTAL; }
          set { _PACKAGE_PROC10_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC10_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC10_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC10_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC10_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC10_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC10_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC11_SUB_TOTAL
      {
          get { return _PACKAGE_PROC11_SUB_TOTAL; }
          set { _PACKAGE_PROC11_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC11_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC11_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC11_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC11_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC11_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC11_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC12_SUB_TOTAL
      {
          get { return _PACKAGE_PROC12_SUB_TOTAL; }
          set { _PACKAGE_PROC12_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC12_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC12_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC12_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC12_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC12_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC12_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC13_SUB_TOTAL
      {
          get { return _PACKAGE_PROC13_SUB_TOTAL; }
          set { _PACKAGE_PROC13_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC13_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC13_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC13_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC13_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC13_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC13_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC14_SUB_TOTAL
      {
          get { return _PACKAGE_PROC14_SUB_TOTAL; }
          set { _PACKAGE_PROC14_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC14_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC14_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC14_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC14_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC14_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC14_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC15_SUB_TOTAL
      {
          get { return _PACKAGE_PROC15_SUB_TOTAL; }
          set { _PACKAGE_PROC15_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC15_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC15_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC15_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC15_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC15_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC15_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC16_SUB_TOTAL
      {
          get { return _PACKAGE_PROC16_SUB_TOTAL; }
          set { _PACKAGE_PROC16_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC16_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC16_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC16_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC16_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC16_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC16_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC17_SUB_TOTAL
      {
          get { return _PACKAGE_PROC17_SUB_TOTAL; }
          set { _PACKAGE_PROC17_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC17_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC17_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC17_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC17_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC17_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC17_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC18_SUB_TOTAL
      {
          get { return _PACKAGE_PROC18_SUB_TOTAL; }
          set { _PACKAGE_PROC18_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC18_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC18_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC18_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC18_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC18_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC18_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC19_SUB_TOTAL
      {
          get { return _PACKAGE_PROC19_SUB_TOTAL; }
          set { _PACKAGE_PROC19_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC19_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC19_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC19_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC19_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC19_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC19_NOOFSTAY_COUNT = value; }
      }

      public string PACKAGE_PROC20_SUB_TOTAL
      {
          get { return _PACKAGE_PROC20_SUB_TOTAL; }
          set { _PACKAGE_PROC20_SUB_TOTAL = value; }
      }
      public string PACKAGE_PROC20_NOOFSTAY_FLAG
      {
          get { return _PACKAGE_PROC20_NOOFSTAY_FLAG; }
          set { _PACKAGE_PROC20_NOOFSTAY_FLAG = value; }
      }

      public string PACKAGE_PROC20_NOOFSTAY_COUNT
      {
          get { return _PACKAGE_PROC20_NOOFSTAY_COUNT; }
          set { _PACKAGE_PROC20_NOOFSTAY_COUNT = value; }
      }
}





