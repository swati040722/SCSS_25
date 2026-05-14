using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DBPAPI.Entitie.Platform
{
    public class PlatformResponse
    {
    }
    public class PANResponse
    {
        public string TitlePrefix { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string LName { get; set; }
        public string Status { get; set; }
        public string NameOnCard { get; set; }
        public string LastActivityOn { get; set; }
        public string AadhaarSeedingStatus { get; set; }
    }

    public class SHGNameCheckResponse
    {
        public string Name { get; set; }
        public string Sol_id { get; set; }
        public string CIFId { get; set; }
    }

    public class LEICheckResponse
    {
        public string LEI { get; set; }
    }
    public class CBSCustomerDetails
    {
        public string Cust_Name_Prefix { get; set; }

        public string Cust_First_Name { get; set; }

        public string Cust_Middle_Name { get; set; }

        public string Cust_Last_Name { get; set; }

        public string Cust_Full_Name { get; set; }

        public string Date_of_Birth { get; set; }

        public string F_H_Name { get; set; }

        public string Mother_Name { get; set; }

        public string Gender { get; set; }

        public int Age { get; set; }

        public string Religion { get; set; }

        public string PANCard { get; set; }

        public string CKYCNo { get; set; }

        public string AadharNO { get; set; }

        public string Constitution_Type { get; set; }

        public string Occupation_Type { get; set; }

        public string MobileNo { get; set; }

        public string Email_ID { get; set; }

        public string Minor { get; set; }
        public string IncomeCategory { get; set; }

        public string Staff_Flag { get; set; }

        public string CIFStatus { get; set; }

        public string Education { get; set; }

        public string CustCastCode { get; set; }

        public string RelationShipDate { get; set; }

        public string AvgBalance { get; set; }

        public string KYCSTATUS { get; set; }

        public string NPAFlag { get; set; }

        public string NREFlag { get; set; }

        public string LeadSource { get; set; }

        public Address CommunicationAddress { get; set; }

        public Address PermanentAddress { get; set; }

        public string CasteCode { get; set; }

        public string CasteDesc { get; set; }
    }

    #region Lakhpati Didi
    public class LakhPatiDidiEligibilityResponse
    {
        public string Gender { get; set; }
        public string CustomerMinor { get; set; }
        public int AgeYears { get; set; }
        public string ComputedMinorFlag { get; set; }
        public string UniqueId { get; set; }
        public string UIDAINo { get; set; }
        public int ExistingExposure { get; set; }
        
        public string RmnMobile { get; set; }
        public int ExistingNRLExposure { get; set; }
    }

    public class LoanExposureResponse
    {
        public string Foracid { get; set; }
        public string SolId { get; set; }
        public string SHGName { get; set; }
        public string SHGCustId { get; set; }
        public string SHGUniqueCode { get; set; }
        public string SchmType { get; set; }
        public string SchmCode { get; set; }
        public string SectorCode { get; set; }
        public string SubSectorCode { get; set; }
        public decimal SanctLim { get; set; }
        public decimal ClrBalAmt { get; set; }
        public decimal FlowAmt { get; set; }
        public decimal AdvInt { get; set; }
        public int LimitRange { get; set; }
        public string OdFlg { get; set; }
        public int IntOvduPerd { get; set; }
        public int NonIntOvduPerd { get; set; }
        public string SanctDate { get; set; }
        public string SmaFlg { get; set; }
        public decimal DrwngPower { get; set; }
        public string AcctClsFlg { get; set; }
        public string Status { get; set; }
        public string DebtDate { get; set; }
        public string ModeOfOperCode { get; set; }
        public DateTime AcctOpnDate { get; set; }
        public string PurposeOfAdvn { get; set; }
        public int RemLoanPrd { get; set; }
        public string FreeCode7 { get; set; }
        public string ConstitutionCode { get; set; }
    }


    #endregion

    public class Address
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PINCode { get; set; }
        public string Country { get; set; }
    }

    public class AccountExtended
    {
        public string CustomerID { get; set; }

        public string AccountName { get; set; }

        public string JointHolders { get; set; }

        public string SolId { get; set; }

        public string SchemeType { get; set; }

        public string SchemeCode { get; set; }

        public string AccountStatus { get; set; }

        public string FreezeCode { get; set; }

        public string AccountClosed { get; set; }

        public string IsMinor { get; set; }

        public string RCRETime { get; set; }

        public string ModeOfOperCode { get; set; }

        public string RiskRating { get; set; }

        public string BusinessNature { get; set; }

        public string TotalTurnOver { get; set; }

        public string TotalAnnualIncome { get; set; }

        public string RingFenced { get; set; }

        public string KYCDocumentsAvailable { get; set; }

        public string NPAFlag { get; set; }

        public string PrimaryAcntHldrAadhaar { get; set; }

        public string CLR_BAL_AMT { get; set; }

    }
    public class CustomerDataResponse
    {

        public string custID { get; set; }
        public string CustName { get; set; }
        //Extra parameter for Campaign
        //public string DOB { get; set; }
        //public string AccountNumber { get; set; }
        //public string ModeOfoperation { get; set; }
        //public string SolId { get; set; }

        //public string Status { get; set; }
        //public string SchemeCode { get; set; }

        //public string AccountName { get; set; }

        //public string Citycode { get; set; }

        //public string Pin { get; set; }

        //public string Kyc { get; set; }

        //public string Constitution { get; set; }

        //public string PMJJBY { get; set; }

        //public string PMSBY { get; set; }

        //public string mobilenumber { get; set; }
        public List<AccountData> accList { get; set; }

    }
    public class AccountData
    {
        public string CustomerId { get; set; }
        public string AccountName { get; set; }
        public string accNo { get; set; }
        public string schemeCode { get; set; }
        public string SOL { get; set; }
        public string FrezReasonCode { get; set; }
        public string ClrBalAmt { get; set; }
        public string SchemeType { get; set; }
    }
    public class CBSDedupeResponse
    {
        public int CustIdCount { get; set; }
        public string CustomerId { get; set; }

        public string MobileNO { get; set; }

        public string StaffFalg { get; set; }

        public string ShortName { get; set; }

        public string DOB { get; set; }

        public string Gender { get; set; }

        public string MinorFlag { get; set; }

        public string Aadhar { get; set; }

        public string PAN { get; set; }

        public string DedupeStatus { get; set; }

        public string Remarks { get; set; }
    }

    public class CBSDedupeResponseV2
    {
        public int CustIdCount { get; set; }

        public string DedupeStatus { get; set; }

        public string Remarks { get; set; }

        public List<CustDedupeResponse> CustDedupeResponse { get; set; }
    }

    public class CustDedupeResponse
    {
        public string CustomerId { get; set; }

        public string MobileNO { get; set; }

        public string StaffFalg { get; set; }

        public string ShortName { get; set; }

        public string DOB { get; set; }

        public string Gender { get; set; }

        public string MinorFlag { get; set; }

        public string Aadhar { get; set; }

        public string PAN { get; set; }

    }

    public class CorpCBSDedupeResponse
    {
        public string DedupeStatus { get; set; }
        public string Remarks { get; set; }

    }
    public class MSMENonSchematicCorpDedupe_Response
    {
        public string DedupeStatus { get; set; }
        public string Remarks { get; set; }

    }

    public class RetailDedupeResponseNew
    {
        public string Custid { get; set; }
        public string Shortname { get; set; }
        public string Dob { get; set; }
        public string Gender { get; set; }
        public string Minor { get; set; }
        public string StaffFlag { get; set; }
        public string Mobile { get; set; }
        public string Pan { get; set; }
        public string Aadhaar { get; set; }
        public string Remarks { get; set; }
    }
    public class CIFResJson
    {
        public string Status { get; set; }
        public string CustID { get; set; }
        public string Remarks { get; set; }
    }

    public class SignUploadJson
    { 
        public string AcctId { get; set; }
        public string AcctCode { get; set; }
        public string EmployeeIdent { get; set; }
        public string BankCode { get; set; }
        public string SigPowerNum { get; set; }
        public string SigAddStatusCode { get; set; }
        public string ErrorCode { get; set; }

    }

    public class QRStatus
    {
        public string Status { get; set; }

        public string Remarks { get; set; }
    }

    public class RelatedParty
    {
        public string DOB { get; set; }
        public string IDProof { get; set; }
        public string IDDocumentNo { get; set; }
        public string AddressProof { get; set; }
        public string AddressDocumentNo { get; set; }
        public string CIF { get; set; }
        public string Name { get; set; }
        public string Relation { get; set; }
        public string RelationshipCode { get; set; }
    }


    public class CORPCIFResponse
    {
        public string CorpName { get; set; }
        public string DateOfIncorporation { get; set; }
        public Address RegisteredAddress { get; set; }
        public string Constitution { get; set; }
        public string SolId { get; set; }
        public string MobileNo { get; set; }
        public string KYCStatus { get; set; }
        public string KYCUpdationDate { get; set; }
        public string NPAFlag { get; set; }

        public List<RelatedParty> RelatedParty { get; set; }
    }

    public class PMPolicyResponse
    {
        public string PolicyExists { get; set; }
        public string PolicyHolderName { get; set; }
        public string AccountNumber { get; set; }
        public string Sol_Id { get; set; }
    }

    public class AccountCDInfo
    {
        public string AccountNo { get; set; }
        public string Credits { get; set; }
        public string Debits { get; set; }
    }

    public class RetCustResponse
    {
        public string Status { get; set; }

        public string Remarks { get; set; }

        //public List<string> CustomerId { get; set; }

        public string CustomerId { get; set; }
        //public string ResponseCode { get; set; }
    }

    public class CCRenewResponse
    {
        public string AccountNumber { get; set; }

        public string NewReviewDate { get; set; }

        public string NewExpDate { get; set; }

        public string SanctionLimit { get; set; }

        public string Remarks { get; set; }
    }

    public class CCEnqResponse
    {
        public string Status { get; set; }
        public string SanctionDate { get; set; }
        public string ExpiryDate { get; set; }
        public string OutstandingBalance { get; set; }
        public string SanctionLimit { get; set; }
        public string AccountCloseFlag { get; set; }
        public string OverdueAmount { get; set; }
        public string ReviewDate { get; set; }
        public string DocumentDate { get; set; }
        public string CurrentDrwngPwr { get; set; }
        public string RecommendAuthority { get; set; }
        public string SanctionAuthority { get; set; }

        public string SanctLevelCode { get; set; }

        public string SanctLevelCodeDescription { get; set; }
        public string SanctionAuthorityCode { get; set; }

        public string SanctionAuthorityDescription { get; set; }
       


    }

    public class DebitCardIssuanceResponse
    {
        public string status { get; set; }
        public string Response { get; set; }

    }

    public class AccountSchemeTrfReqResponse
    {
        public string status { get; set; }
        public string Response { get; set; }

    }

    public class PMSBYCustomerRecordResponse
    {
        public string Response { get; set; }
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string HusbandName { get; set; }
        public string MobileRegistered { get; set; }
        public string RegisteredEmail { get; set; }
        public string PermAddr1 { get; set; }
        public string PermAddr2 { get; set; }
        public string PermAddr3 { get; set; }
        public string PermZIP { get; set; }
        public string PermState { get; set; }
        public string PermDist { get; set; }
        public string PermDistLGDCode { get; set; }
        public string PermCity { get; set; }
        public string CKYC { get; set; }
        public string CKYCNo { get; set; }
        public string Pan { get; set; }
        public string PanNo { get; set; }
        public string Aadhaar { get; set; }
        public string AadhaarNumber { get; set; }
        public string IdDoc { get; set; }
        public string IdNo { get; set; }
        public string AddrDoc { get; set; }
        public string AddrNo { get; set; }
        public string IFSC { get; set; }
        public string RuralUrban { get; set; }
        public string CityCode { get; set; }
        public string StateCode { get; set; }
        public string CountryCode { get; set; }
        public NOM1 nom1 { get; set; }
        public string AccountStatus { get; set; }

    }
    public class NOM1
    {
        public string NOM_FIRSTNAME { get; set; }
        public string NOM_MIDDLENAME { get; set; }
        public string NOM_LASTNAME { get; set; }
        public string NOM_DATE_OF_BIRTH { get; set; }
        public string NOM_RELTNCODE { get; set; }
        public string NOM_RELTN_ADDRESSLINE1 { get; set; }
        public string NOM_RELTN_ADDRESSLINE2 { get; set; }
        public string NOM_RELTN_CITY { get; set; }
        public string NOM_RELTN_CITY_LGDCODE { get; set; }
        public string NOM_RELTN_DIST { get; set; }
        public string NOM_RELTN_DIST_LGDCODE { get; set; }
        public string NOM_RELTN_STATE { get; set; }
        public string NOM_RELTN_STATE_LGDCODE { get; set; }
        public string NOM_RELTN_PIN { get; set; }
        public string NOM_RELTN_COUNTRY { get; set; }
        public string NOM_GUARD_NAME { get; set; }
        public string NOM_GUARD_ADDR1 { get; set; }
        public string NOM_GUARD_ADDR2 { get; set; }
        public string NOM_GUARD_CITY_CODE { get; set; }
        public string NOM_GUARD_STATE_CODE { get; set; }
        public string NOM_GUARD_CNTRY_CODE { get; set; }
        public string NOM_GUARD_PIN_CODE { get; set; }
        public string NOM_GUARD_RELTN { get; set; }
        public string NOM_GUARD_MOB { get; set; }
        public string NOM_GUARD_EMAIL { get; set; }
        public string MINOR_GUARD_CODE { get; set; }
    }
    public class DPUpdateResponse
    {
        public string NewDP { get; set; }

        public string Status { get; set; }

    }

    public class StandardSRMCreationResponse
    {
        public string SuccessOrFailure { get; set; }
        public string Error_02 { get; set; }
        public string status { get; set; }
        public string ColNum { get; set; }

    }

    public class SRMModOthersResp
    {

        public string Status { get; set; }
        public string ColNum { get; set; }
    }
    public class ELASSRMModResp
    {

        public string Status { get; set; }
        public string ColNum { get; set; }
    }
    public class ElasSRMModificationResponse
    {
        public string SuccessOrFailure { get; set; }
        public string Error_02 { get; set; }
        public string status { get; set; }
        public string ColNum { get; set; }

    }

    public partial class NeftTxnRes
    {
        public string SuccessOrFailure { get; set; }
        public string tranId { get; set; }
        public string tranDate { get; set; }
        public string poNo { get; set; }
        public string utrNo { get; set; }
    }

    public partial class NeftEnqRes
    {
        public string SuccessOrFailure { get; set; }
        public string tranId { get; set; }
        public string tranDate { get; set; }
        public string utrNo { get; set; }
    }

    public partial class OutBalEnqRes
    {
        public string sanctionLimit { get; set; }
        public string drawingPower { get; set; }
        public string outstandingBalance { get; set; }
        public string overdueAmt { get; set; }
        public string field1 { get; set; }
        public string field2 { get; set; }
    }

    public partial class ApplicationStatusEnqRes
    {

        public string AccountName { get; set; }

        public string AccountNumber { get; set; }

        public string SanctionAmount { get; set; }

        public string CloseFlag { get; set; }

        public string AccountOpenDt { get; set; }

        public string CurrentOutstanding { get; set; }

        public string OverDueAmount { get; set; }

        public string CollId1 { get; set; }

        public string CollId2 { get; set; }
    }

    public partial class CifStatusInfoRes
    {
        public string KYCStatus { get; set; }
        public string MonthlyAverageBalance { get; set; }
        public string CustomerID { get; set; }
        public string Salutation { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string DateofBirth { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string ConstitutionCode { get; set; }
        public string Occupation { get; set; }
        public string Mobile { get; set; }
        public string MinorFlag { get; set; }
        public string Caddress_line1 { get; set; }
        public string Caddress_line2 { get; set; }
        public string Caddress_line3 { get; set; }
        public string CCity { get; set; }
        public string Czip { get; set; }
        public string Cstate { get; set; }
        public string Ccountry { get; set; }
        public string Paddress_line1 { get; set; }
        public string Paddress_line2 { get; set; }
        public string Paddress_line3 { get; set; }
        public string PCity { get; set; }
        public string Pzip { get; set; }
        public string Pstate { get; set; }
        public string Pcountry { get; set; }
        public string PrimarySolID { get; set; }
        public string PrimarySolIDDescription { get; set; }
        public string Age { get; set; }
        public string Religion { get; set; }
        public string PAN { get; set; }
        public string Aadhar { get; set; }
        public string CKYCNumber { get; set; }
        public string TotalAnnualIncome { get; set; }

    }

    public partial class CifStatusEnqRes
    {
        public string Account_Exists { get; set; }
        public string Account_Status { get; set; }
        public string Account_Number { get; set; }
        public string Acct_opn_Date { get; set; }
        public string SRM_Creation_Date { get; set; }
        public string SRM_Number { get; set; }
        public string Loan_Amount { get; set; }
        public string IsFundTransferred { get; set; }
        public string CIC_Charged { get; set; }
        public string CIC_Collection_Date { get; set; }
        public string CGTMSE_Charged { get; set; }
        public string CGTMSE_Collection_Date { get; set; }

    }

    public class LinkWithSHGLinkRes
    {
        public string Status { get; set; }

        public string StatusMsg { get; set; }

    }

    public class elasbatchfireResponse
    {
        public string Status { get; set; }

        public string StatusMsg { get; set; }

    }
    public class ElasNAVUpdateStatusResponse
    {

        public string Status { get; set; }
        public string TotalRecords { get; set; }
        public string TotalProcessed { get; set; }

    }
    public class EMandateOutwardResponse
    {
        public string NPCIRefID { get; set; }
        public string MandateRequestID { get; set; }
        public string LoanAccountNumber { get; set; }
        public string SourceChannel { get; set; }
        public string SourceUniqueRefID { get; set; }
        public string UMRN { get; set; }
        public string MandateAcceptFlag { get; set; }
        public string AcceptanceRefNo { get; set; }
        public string RejectBy { get; set; }
        public string RejectReasonCode { get; set; }
        public string RejectReasonDesc { get; set; }
    }
    public class elasNAVUpdateStatusResponse
    {
        public string ResponseStatus { get; set; }

    }
    public class TransferResponse
    {
        public string TransactionId { get; set; }

        public string TransactionDate { get; set; }

        public string OverdueBalance { get; set; }

        public string Status { get; set; }

        public string Remarks { get; set; }

    }

    public class AccountStatementCustInfo
    {
        public string br_name { get; set; }
        public string br_addr { get; set; }
        public string br_city { get; set; }
        public string br_state { get; set; }
        public string br_ifsc { get; set; }
        public string br_pin { get; set; }
        public string cust_id { get; set; }
        public string acct_name { get; set; }
        public string mode { get; set; }
        public string cust_acct { get; set; }
        public string cust_addr { get; set; }
        public string cust_city { get; set; }
        public string cust_pincode { get; set; }
        public string open_bal { get; set; }
        public string nom_flg { get; set; }
        public string uid_num { get; set; }
    }

    public class AccountStatementRecord
    {
        public string TransactionDate { get; set; }       // <tran_date>
        public string ValueDate { get; set; }              // <value_date>
        public string InstrumentNumber { get; set; }       // <instrument_num>
        public decimal TransactionAmount { get; set; }     // <tran_amt>
        public string TransactionParticular { get; set; }  // <tran_particular>
        public string TransactionRemarks { get; set; }     // <tran_rmks>
        public string TransactionType { get; set; }        // <part_tran_type>
        public decimal Balance { get; set; } // <balance>
    }

    public class AccountStatementExternalResponse
    {
        public AccountStatementCustInfo CustInfo { get; set; }
        public List<AccountStatementRecord> AccountStatementRecords { get; set; }
    }

    #region LAD Response Classes
    public class LADCMResponse
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

        // Only if IsSuccess == true
        public decimal? WeightedAvgROI { get; set; }
        public decimal? LoanAmount { get; set; }
        public decimal? Markup { get; set; }
        public decimal? EffectiveROI { get; set; }
        public string ExpiryDate { get; set; }
    }




    public class LADCMCreationAPIResponse
    {
        public UpiwsInfo LADCMCollatralInfo { get; set; }
        public CustomerInfo CollateralDetails { get; set; }
    }

    public class UpiwsInfo
    {
        // From first <UPIWS>
        public string Status { get; set; }
        public string RefNo { get; set; }

        public string errorMsg { get; set; }
        // From second <UPIWS>
        public decimal? Wroi { get; set; }
        public decimal? MaxLoanAmt { get; set; }
        public string MaxExpiryDate { get; set; }
        public decimal? Markup { get; set; }
        public decimal? Effroi { get; set; }
        public decimal? extWroi { get; set; }
        public decimal? extMarkup { get; set; }
        public decimal? extLoanamt { get; set; }
        public string extLoanexp { get; set; }
    }

    public class CustomerInfo
    {
        public List<CustomerRecord> Records { get; set; }
    }

    public class CustomerRecord
    {
        public string tdact { get; set; }
        public string secuSrlNum { get; set; }
        public decimal apporVal { get; set; }
        public decimal margin { get; set; }
        public string extTenure { get; set; }
    }

    public class LADAccountOpenResponse
    {
        public string Status { get; set; }
        public string AcctNum { get; set; }
    }

    public class LADSRMLinkageResponse
    {

        public List<LADSRMLinkageRecords> Records { get; set; }

    }

    public class LADSRMLinkageRecords
    {
        public string Response { get; set; }


        public string SecuSrlNum { get; set; }
    }

    public class FDAccountDetailsResponse
    {
        public string Foracid { get; set; }
        public string CustId { get; set; }
        public string AcctName { get; set; }
        public string ModeOfOperCode { get; set; }
        public string OpenEffectiveDate { get; set; }
        public string DepositAmount { get; set; }
        public string ClrBalAmt { get; set; }
        public string Roi { get; set; }
        public string MaturityDate { get; set; }
        public string DepositPeriodMths { get; set; }
        public string DepositStatus { get; set; }
        public string CustMinorFlg { get; set; }
        public string CustConst { get; set; }
        public string FdSol { get; set; }
        public string DepositType { get; set; }
        public string Mobile { get; set; }
        public string Lien { get; set; }
        public string Is_Lien_Marked { get; set; }
    }

    public class UDYAMVIEWResponse
    {
        public string UREGNUM { get; set; }


        public string CIF_ID { get; set; }
    }


    #endregion
    public class TRVResponse
    {
        public string TRV { get; set; }
    }


    public class ApiMetricsResponse
    {
        public string OperationName { get; set; }
        public int TotalHits { get; set; }
        public int SuccessHits { get; set; }
        public int FailureHits { get; set; }
        public int AvgResponseTimeMs { get; set; }
    }

    public class OperationNameResponse
    {
        public string OperationName { get; set; }
    }

    public class LastHitResponse
    {
        public string RequestId { get; set; }
        public string Operation { get; set; }
        public string RequestTime { get; set; }
        public string RequestIP { get; set; }
        public string Caller { get; set; }
        public string PlainRequest { get; set; }
        public string ResponseCode { get; set; }
        public string Response { get; set; }
        public string ResponseTime { get; set; }
        public string HitStatus { get; set; }
        public string FICallReq { get; set; }
        public string FICallRes { get; set; }
    }

    public class HitByRequestIdResponse
    {
        public string RequestId { get; set; }
        public string Operation { get; set; }
        public string RequestTime { get; set; }
        public string RequestIP { get; set; }
        public string Caller { get; set; }
        public string PlainRequest { get; set; }
        public string ResponseCode { get; set; }
        public string Response { get; set; }
        public string ResponseTime { get; set; }
        public string HitStatus { get; set; }
        public string FICallReq { get; set; }
        public string FICallRes { get; set; }
    }



}