using DBPAPI.Entitie.CBS.Response.RetailDedupeResponse;
using javax.smartcardio;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Web;

namespace DBPAPI.Entitie.Platform
{
    public class PlatformRequest
    {
    }
    public class PANRequest
    {
        public string PANNumber { get; set; }
    }

    public class SRMInquiryResponse
    {
        public List<SRMInquiryData> SRMInquiryData { get; set; }
    }

    public class SRMInquiryData
    {
        public string AccountNumber { get; set; }
        public string ApportionedValue { get; set; }
        public string SecuSrlNum { get; set; }
        public string SecuCode { get; set; }
        public string SecuValue { get; set; }
        public string MarketValue { get; set; }
        public string AssessedValue { get; set; }
        public string MaxCeilingLim { get; set; }
        public string SecuGroupCode { get; set; }
        public string SecuClassCode { get; set; }
        public string InvoiceValue { get; set; }
        public string DelFlag { get; set; }
        public string RetainMarginPcnt { get; set; }
        public string SecuTypeInd { get; set; }

    }

    public class ObligationResponse
    {
        public List<Obligationdata> ObligationData { get; set; }
    }

    public class Obligationdata
    {
        public string AccountNumber { get; set; }
        public string SchmCode { get; set; }
        public string SchmType { get; set; }
        public string SectorCode { get; set; }
        public string SebSectorCode { get; set; }
        public string SanctionLimit { get; set; }
        public string CurrentBalance { get; set; }
        public string InstallementAmount { get; set; }
        public string InterestRate { get; set; }
        public string LoanTenure { get; set; }
        public string ODFlag { get; set; }
        public string intOverduePeriod { get; set; }
        public string NonintOverduePeriod { get; set; }
        public string SanctionDate { get; set; }
        public string AssetClassification { get; set; }
        public string DP { get; set; }
        public string SolId { get; set; }
        public string DebtDate { get; set; }
        public string ModeOper { get; set; }

        public RelatedPartiesResponse RelatedParties { get; set; }

    }
    public class RelatedPartiesResponse
    {
        public List<RelatedPartyDetails> RelatedPartyDetails { get; set; }
    }

    public class RelatedPartyDetails
    {
        public string aactno { get; set; }
        public string party_type { get; set; }
        public string party_type_desc { get; set; }
        public string cust_id { get; set; }
        public string party_name { get; set; }
        public string rel_code { get; set; }
        public string rel_code_desc { get; set; }
    }
    public class CustomerEnq
    {
        public string AccountNumber { get; set; }
        public string CustomerId { get; set; }
        public string AadharNumber { get; set; }
        public string PanNumber { get; set; }
    }

    public class SRMInquiry
    {
        public string AccountNumber { get; set; }
        public string SecuSrlNum { get; set; }
    }

    public class PullCIBILDocumentAPIReq
    {
        public string PMSNo { get; set; }
        public string JourneyID { get; set; }
        public string ApplicationID { get; set; }
        public string DocumentID { get; set; }
    }

    public class PullConsumerCibilAPIReq
    {
        public string PMSNo { get; set; }
        public string JourneyID { get; set; }
        public string CICXMLRequest { get; set; }
    }

    public class LakhPatiDidiEligibilityRequest
    {
        [RegularExpression(@"^[A-Za-z0-9]{13,16}$",
            ErrorMessage = "AccountNumber must be 13 to 16 alphanumeric characters.")]
        public string AccountNumber { get; set; }

        [RegularExpression(@"^[A-Za-z0-9]{9}$",
            ErrorMessage = "CustomerId must be exactly 9 alphanumeric characters.")]
        public string CustomerId { get; set; }

        /// <summary>
        /// Validate that only one of AccountNumber or CustomerId is provided,
        /// and that the provided one matches its regex.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(AccountNumber) && !string.IsNullOrEmpty(CustomerId))
            {
                yield return new ValidationResult(
                    "Only one of AccountNumber or CustomerId should be provided.",
                    new[] { nameof(AccountNumber), nameof(CustomerId) });
            }

            if (string.IsNullOrEmpty(AccountNumber) && string.IsNullOrEmpty(CustomerId))
            {
                yield return new ValidationResult(
                    "Either AccountNumber or CustomerId must be provided.",
                    new[] { nameof(AccountNumber), nameof(CustomerId) });
            }
        }
    }

    public class DebitCardInqReq
    {
        public string JourneyId { get; set; }
        public string RequestId { get; set; }
        public string AccountNumber { get; set; }

    }

    public class DebitCardInqRes
    {
        public string STATUS { get; set; }
        public string REMARKS { get; set; }
        public string DEBIT_CARD_STATUS { get; set; }
        public string MOBILE_LINK_STATUS { get; set; }

    }

    public class AccountEnq
    {
        public string CustomerID { get; set; }
        public string AccountNo { get; set; }
    }

    public class RetailDedupeRequest
    {
        public string Value { get; set; }
        public string Criteria { get; set; }
    }
    public class RetailDedupeRequestNew
    {
        public string DocCode1 { get; set; }
        public string IdNum1 { get; set; }
        public string DocCode2 { get; set; }
        public string IdNum2 { get; set; }
        public string DocCode3 { get; set; }
        public string IdNum3 { get; set; }
        public string DocCode4 { get; set; }
        public string IdNum4 { get; set; }
        public string CustId { get; set; }
        public string PanNo { get; set; }
        public string AadharNo { get; set; }
        public string ShortName { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string MobileNo { get; set; }

    }
    public class CorpDedupeRequest
    {

        public string entityName { get; set; }
        public string IEC { get; set; }
        public string PANNo { get; set; }
        public string AadharNo { get; set; }
        public string gst { get; set; }
    }
    public class MSMENonSchematicCorpDedupe_Request
    {

        public string entityName { get; set; }
        public string IEC { get; set; }
        public string PANNo { get; set; }
        public string AadharNo { get; set; }
        public string gst { get; set; }
        public string udyam { get; set; }
    }

    public class SignatureUpload
    {

        public string AcctId { get; set; }
        public string CustId { get; set; }
        public string AcctCode { get; set; }
        public string BankCode { get; set; }
        public string SigPowerNum { get; set; }
        public string BankId { get; set; }
        public string ImageAccessCode { get; set; }
        public string SigExpDt { get; set; }
        public string SigEffDt { get; set; }
        public string SigFile { get; set; }
        public string SigGrpId { get; set; }
        public string PictureExpDt { get; set; }
        public string PictureEffDt { get; set; }
    }

    public class RetCustRequest
    {
        public string ExpAnnCredit { get; set; }

        public string ReferenceNum { get; set; }

        public string SolId { get; set; }

        public string Salutation { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string DOB { get; set; }

        public string Gender { get; set; }

        public string IsMinor { get; set; }

        public string Mobile { get; set; }

        public string PermAddr1 { get; set; }

        public string PermAddr2 { get; set; }

        public string PermAddr3 { get; set; }

        public string PermCity { get; set; }

        public string PermState { get; set; }

        public string PermDistrict { get; set; }

        public string PermSubDistrict { get; set; }

        public string PermTown { get; set; }

        public string PermCountry { get; set; }

        public string PermZIP { get; set; }

        public string CommAddr1 { get; set; }

        public string CommAddr2 { get; set; }

        public string CommAddr3 { get; set; }

        public string CommCity { get; set; }

        public string CommState { get; set; }

        public string CommDistrict { get; set; }

        public string CommSubDistrict { get; set; }

        public string CommTown { get; set; }

        public string CommCountry { get; set; }

        public string CommZIP { get; set; }

        public string Occupation { get; set; }

        public string CustType { get; set; }

        public string ProfAct { get; set; }

        public string GuardianCustId { get; set; }

        public string GuardianCode { get; set; }

        public string PanNo { get; set; }
        public string LinkageFlag { get; set; }

        public string AddrDoc { get; set; }

        public string AddrNo { get; set; }

        public string AddrExpDate { get; set; }

        public string AddIssDate { get; set; }

        public string AddPlaceOfIssue { get; set; }

        public string IdDoc { get; set; }

        public string IdNo { get; set; }

        public string IdExpDate { get; set; }

        public string IdIssDate { get; set; }

        public string IdPlaceOfIssue { get; set; }

        public string AnnualIncome { get; set; }

        public string AnnualTurnover { get; set; }

        public string Sector { get; set; }

        public string SubSector { get; set; }

        public string Rating { get; set; }

        public string CustCommCode { get; set; }

        public string CustStatus { get; set; }

        public string CustCaste { get; set; }

        public string EmailId { get; set; }

        public string EmailIdAvbl { get; set; }

        public string Currency { get; set; }

        public string MaritalStatus { get; set; }

        public string FatherName { get; set; }

        public string MotherName { get; set; }

        public string LeadSource { get; set; }

        public string SpouseName { get; set; }

        public string AgriIncome { get; set; }

        public string NonAgriIncome { get; set; }

        public string BirthCity { get; set; }

        public string Qualification { get; set; }

        public string Employment_type { get; set; }

        public string Channel { get; set; }

        public double? AbsoluteAnnualIncome { get; set; }

        public string CKYCNumber { get; set; }

        public string CKYCRefId { get; set; }

        public string MaidenName { get; set; }

        public string ResidentialStatus { get; set; }

        public string isIBSEnable { get; set; }

        public string isMBSEnable { get; set; }

        public string relatedStaffID { get; set; }

        public string relationWStaff { get; set; }
        public string NreInd { get; set; }
        public string NREBecomingDt { get; set; }
        public string NRERelativeAddr1 { get; set; }
        public string NRERelativeAddr2 { get; set; }
        public string NRERelativeAddr3 { get; set; }
        public string NRERelativeCity { get; set; }
        public string NRERelativeState { get; set; }
        public string NRERelativeCountry { get; set; }
        public string NRERelativeZIP { get; set; }
        public string NoOfDependents { get; set; }
        public string GrossMonthlySalary { get; set; }
        public string ProfDoc { get; set; }
        public string ProfNo { get; set; }
        public string ProfIssDate { get; set; }
        public string ProfPlaceOfIssue { get; set; }
        public string ProfExpDate { get; set; }

        public string SMSAlertFlg { get; set; }

        public string physicalState { get; set; }
        public string disabType { get; set; }
        public string disabNature { get; set; }
        public string disabPercent { get; set; }
        public string udidNumb { get; set; }
        public string udidNumAvail { get; set; }
        public string certNumb { get; set; }
        public string certIssAuth { get; set; }
        public string certIssDate { get; set; }
        public string certValTill { get; set; }

        public string StaffFlag { get; set; }

        public string StaffEmpId { get; set; }
        public string maskedUid { get; set; }

        public string staffBcRelation { get; set; }

        public string staffBcKey { get; set; }


    }

    public class SBAccountOpen
    {
        public string CustId { get; set; }

        public Address Nomineeaddress { get; set; }

        public string NomineeName { get; set; }

        public string NomineeRelation { get; set; }

        public string Solid { get; set; }

        public string SchemeCode { get; set; }

    }
    public class CurrentAccountOpen
    {
        public string Channel { get; set; }
        public string Solid { get; set; }
        public string CustId { get; set; }
        public string SchemeCode { get; set; }
        public string PAN { get; set; }
        public string ModeOfOpearation { get; set; }
        public string TDSCustId { get; set; }
        public string Currency { get; set; }
        public string AuthSign1 { get; set; }
        public string CntAuthSign { get; set; }


        public string NomAvailableFlg { get; set; }
        public string NomReltnCode { get; set; }

        public string NomName { get; set; }
        public string NomMobile { get; set; }
        public string NomAddr1 { get; set; }
        public string NomAddr2 { get; set; }
        public string NomAddr3 { get; set; }

        public string NomCityCode { get; set; }
        public string NomStateCode { get; set; }
        public string NomCntyCode { get; set; }
        public string NomPinCode { get; set; }
        public string NomReason { get; set; }
        public string NomMinorFlg { get; set; }
        public string NomDOB { get; set; }
        public string NomGuardName { get; set; }
        public string NomMinorGuardCode { get; set; }
        public string NomGuardAddr1 { get; set; }
        public string NomGuardAddr2 { get; set; }
        public string NomGuardAddr3 { get; set; }

        public string NomGuardCityCode { get; set; }

        public string NomGuardStateCode { get; set; }
        public string NomGuardCntyCode { get; set; }
        public string NomGuardPinCode { get; set; }

        public string PBPSFLG { get; set; }

        public string DocInc { get; set; }
        public string ExpAnnCr { get; set; }
        public string ReferralCode { get; set; }
        public string chqbkflg { get; set; }
        public string dcardflg { get; set; }
        public string PrintNomName { get; set; }

    }

    public class SBAccountOpenNew
    {
        public string AppRefNumber { get; set; }

        public string CustId { get; set; }

        public string Solid { get; set; }

        public string SchemeCode { get; set; }

        public string ModeOfOperation { get; set; }

        public string AccountName { get; set; }

        public string PBPFlag { get; set; }

        public string ExpAnnualCredits { get; set; }

        public string IncomeDocAvailable { get; set; }

        public string EmploymentType { get; set; }

        public string EmployeerName { get; set; }

        public string CessationDate { get; set; }

        public string JointCustId1 { get; set; }
        public string JointCustIdRelationType1 { get; set; }

        public string JointCustIdRelationCode1 { get; set; }

        public string JointCustId2 { get; set; }

        public string JointCustIdRelationType2 { get; set; }

        public string JointCustIdRelationCode2 { get; set; }

        public string IsNomineeAvailable { get; set; }

        public string NomineeName { get; set; }

        public string NomineeDOB { get; set; }

        public string NomineeRalationCode { get; set; }

        public string NomineeMobile { get; set; }

        public Address Nomineeaddress { get; set; }

        public string NomineeGuardianName { get; set; }

        public string NomineeGuardianRalationCode { get; set; }

        public string GuardianNomineeMobile { get; set; }

        public Address NomineeGuardianaddress { get; set; }

        public string Freetext13 { get; set; }

        public string Freetext14 { get; set; }

        public string DCARDFlag { get; set; }

        public string CHQBKflag { get; set; }

        public string availSweep { get; set; }

        //sweep tags
        public string AUTO_SWEEP_FLG { get; set; }
        public string ISTUESDAY { get; set; }
        public string SWEEP_DATE1 { get; set; }
        public string SWEEP_DATE2 { get; set; }
        public string SWEEP_DATE3 { get; set; }
        public string SWEEP_DATE4 { get; set; }

    }

    public class SBAccountOpenV1
    {
        public string AppRefNumber { get; set; }

        public string Journey { get; set; }

        public string CustId { get; set; }

        public string Solid { get; set; }

        public string SchemeCode { get; set; }

        public string ModeOfOperation { get; set; }

        public string AccountName { get; set; }

        public string PBPFlag { get; set; }

        public string ExpAnnualCredits { get; set; }

        public string IncomeDocAvailable { get; set; }

        public string EmploymentType { get; set; }

        public string EmployeerName { get; set; }

        public string CessationDate { get; set; }

        public string JointCustId1 { get; set; }
        public string JointCustIdRelationType1 { get; set; }

        public string JointCustIdRelationCode1 { get; set; }

        public string JointCustId2 { get; set; }

        public string JointCustIdRelationType2 { get; set; }

        public string JointCustIdRelationCode2 { get; set; }

        public string IsNomineeAvailable { get; set; }

        public string NomineeReason { get; set; }


        public string NomineeName { get; set; }

        public string NomineeDOB { get; set; }

        public string NomineeRalationCode { get; set; }

        public string NomineeMobile { get; set; }

        public Address Nomineeaddress { get; set; }

        public string NomineeGuardianName { get; set; }

        public string NomineeGuardianRalationCode { get; set; }

        public string GuardianNomineeMobile { get; set; }

        public Address NomineeGuardianaddress { get; set; }

        public string Freetext13 { get; set; }

        public string Freetext14 { get; set; }

        public string DCARDFlag { get; set; }

        public string DCARDVariant { get; set; }

        public string CHQBKflag { get; set; }

        public string CHQLeaves { get; set; }

        public string availSweep { get; set; }

        //sweep tags
        public string AUTO_SWEEP_FLG { get; set; }
        public string ISTUESDAY { get; set; }
        public string SWEEP_DATE1 { get; set; }
        public string SWEEP_DATE2 { get; set; }
        public string SWEEP_DATE3 { get; set; }
        public string SWEEP_DATE4 { get; set; }
        public string CUSTOM_ACC { get; set; }
        public string EStatement { get; set; }
        public string emailId { get; set; }
        public string CreditCardFlag { get; set; }
        public string TieUpFlag { get; set; }
        public string EmployerCode { get; set; }
        public string EmployerName { get; set; }

        //Credit Card

        public string EducationQualification { get; set; }

        public string Designation { get; set; }

        public string CardSubType { get; set; }

        //Four Nomination

        public string NomineeType { get; set; }
        public string NomineePercent1 { get; set; }
        public string NomineePercent2 { get; set;}

        public string NomineePercent3 { get; set; }

        public string NomineePercent4 { get; set; }

        public string Nominee2Name { get; set; }

        public string Nominee2DOB { get; set; }

        public string Nominee2RelationCode { get; set; }

        public string Nominee2Mobile { get; set; }

        public Address Nominee2address { get; set; }
        public string Nominee2MinorFlag { get; set; }
        public string Nominee2GuardianName { get; set; }

        public string Nominee2GuardianRelationCode { get; set; }

        public Address Nominee2Guardianaddress { get; set; }

        public string Nominee3Name { get; set; }

        public string Nominee3DOB { get; set; }

        public string Nominee3RelationCode { get; set; }

        public string Nominee3Mobile { get; set; }

        public Address Nominee3address { get; set; }

        public string Nominee3MinorFlag { get; set; }

        public string Nominee3GuardianName { get; set; }

        public string Nominee3GuardianRelationCode { get; set; }

        public Address Nominee3Guardianaddress { get; set; }

        public string Nominee4Name { get; set; }

        public string Nominee4DOB { get; set; }

        public string Nominee4RelationCode { get; set; }

        public string Nominee4Mobile { get; set; }

        public Address Nominee4address { get; set; }

        public string Nominee4MinorFlag { get; set; }
        public string Nominee4GuardianName { get; set; }

        public string Nominee4GuardianRelationCode { get; set; }

        public Address Nominee4Guardianaddress { get; set; }



    }

    public class TDAccountOpening
    {
        public string AccountType { get; set; }

        public string ApplicationId { get; set; }

        public string Journey { get; set; }

        public string CustId { get; set; }

        public string Solid { get; set; }

        public string SchemeCode { get; set; }

        public string Months { get; set; }

        public string Days { get; set; }

        public string DepositAmount { get; set; }

        public string AutoRenewal { get; set; }

        public string AutoClosure { get; set; }

        public string RepaymentAccount { get; set; }

        public string DebitAccount { get; set; }

        public string ModeOfOperation { get; set; }

        public string JointCustId1 { get; set; }

        public string JointCustIdRelationType1 { get; set; }

        public string JointCustIdRelationCode1 { get; set; }

        public string JointCustId2 { get; set; }

        public string JointCustIdRelationType2 { get; set; }

        public string JointCustIdRelationCode2 { get; set; }

        public string IsNomineeAvailable { get; set; }

        public string NomineeName { get; set; }

        public string NomineeDOB { get; set; }

        public string NomineeRelationCode { get; set; }

        public string NomineeMobile { get; set; }

        public Address NomineeAddress { get; set; }

        public string NomineeGuardianName { get; set; }

        public string NomineeGuardianRelationCode { get; set; }


        public Address NomineeGuardianAddress { get; set; }

        public string Freetext1 { get; set; }

        public string Freetext2 { get; set; }

        public string Freetext3 { get; set; }

        public string Freetext4 { get; set; }

        public string Freetext5 { get; set; }

        public string Freetext6 { get; set; }

        public string Freetext7 { get; set; }

        public string Freetext8 { get; set; }

        public string Freetext9 { get; set; }

        public string Freetext10 { get; set; }

        public string NameMatchStatus { get; set; }

        public string DOBMatchStatus { get; set; }
    }

    public class QRRequest
    {
        public string AccountNumber { get; set; }

        public string MerchantName { get; set; }

        public string Mobile { get; set; }

        public string DOB { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string Address3 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PIN { get; set; }

        public string SolId { get; set; }

        public string EmailId { get; set; }
        public string Source { get; set; }
    }

    public class CGPANReq
    {
        public string ApplicationId { get; set; }

        public string AccountNumber { get; set; }

        public string CGPAN { get; set; }

        public string CoverAmount { get; set; }

        public string CoverStartDate { get; set; }

        public string CoverEndDate { get; set; }
    }

    public class UANReq
    {
        public string ApplicationId { get; set; }
        public string Sol_Id { get; set; }

        public string Custid { get; set; }

        public string UdyamRegNo { get; set; }

        public string RegDate { get; set; }

        public string AcctCategory { get; set; }

        public string AcctSubCategory { get; set; }

        public string TurnOver { get; set; }

        public string PlantValue { get; set; }

        public string EquipmentValue { get; set; }

        public string UdyamRegClsDate { get; set; }
    }

    public class ChargeCollection
    {
        public string ApplicationId { get; set; }

        public string Journey { get; set; }

        public string Cicchk { get; set; }

        public string Cicamt { get; set; }

        public string Procchk { get; set; }

        public string Procamt { get; set; }

        public string Stampchk { get; set; }

        public string Stampamt { get; set; }

        public string Cgtmsechk { get; set; }

        public string CgtmseDebitAmount { get; set; }

        public string CgtmseDebitAccount { get; set; }

        public string CgtmseCreditAccount1 { get; set; }

        public string CgtmseCreditAmount1 { get; set; }

        public string CgtmseCreditAccount2 { get; set; }

        public string CgtmseCreditAmount2 { get; set; }

        public string Docchk { get; set; }

        public string Docamt { get; set; }

        public string Otherchk { get; set; }

        public string Otheramt { get; set; }

        public string Otherchgacct { get; set; }

        public string Otherremark { get; set; }

        public string Othergst { get; set; }

        public string Loanacct { get; set; }

        public string Opracct { get; set; }

        public string SolId { get; set; }

        public string Loanschm { get; set; }

        public string Applnum { get; set; }

    }

    //public class TLChargeCollectionReq
    //{
    //    public string cicchk { get; set; }
    //    public string cicamt { get; set; }
    //    public string procchk { get; set; }
    //    public string procamt { get; set; }
    //    public string stampchk { get; set; }
    //    public string stampamt { get; set; }
    //    public string cgtmsechk { get; set; }
    //    public string cgtmseamt { get; set; }
    //    public string docchk { get; set; }
    //    public string docamt { get; set; }
    //    public string otherchk { get; set; }
    //    public string otheramt { get; set; }
    //    public string otherremark { get; set; }
    //    public string othergst { get; set; }
    //    public string otherchgacct { get; set; }
    //    public string loanacct { get; set; }
    //    public string opracct { get; set; }
    //    public string solId { get; set; }
    //    public string ApplicationRefNo { get; set; }
    //    public string ApplicationName { get; set; }
    //}

    public class DisburseReq
    {
        public string loanAcct { get; set; }
        public string crAcct { get; set; }
        public string loanAmt { get; set; }
        public string loanPeriod { get; set; }
        public string solId { get; set; }
        public string sanctLim { get; set; }
        public string custId { get; set; }
        public string schmCode { get; set; }
        public string uniqueRefNo { get; set; }

        public string ApplicationId { get; set; }
    }


    public class PABL_SRM_REQ
    {
        public string acctNo { get; set; }
        public string collCode { get; set; }
        public string collVal { get; set; }
        public string SecurityName { get; set; }
        public string margin { get; set; }
        public string assetId { get; set; }
        public string receiptDt { get; set; }
        public string chrgAmt { get; set; }
    }


    public class CorpCIFExternalReq
    {
        public string SolId { get; set; }
        public string FirmName { get; set; }
        public string CustomerType { get; set; }
        public string CustConstitution { get; set; }
        public string Leadsource { get; set; }

        public string LinkageFlag { get; set; }
        public string Status { get; set; }
        public string FirmRegFlag { get; set; }
        public string FirmRegDate { get; set; }
        public string BusinessType { get; set; }
        public string TradeFlg { get; set; }
        public string InlandTradeAllowed { get; set; }
        public string CustNative { get; set; }
        public string FatcaFlg { get; set; }
        public string FatcaCountry { get; set; }
        public string FatcaNo { get; set; }
        public string FatcaStatus { get; set; }
        public string FirmRegNo { get; set; }
        public string Taxdoc { get; set; }
        public string PanApplied { get; set; }
        public string PanAckNo { get; set; }
        public string DateOfCommencement { get; set; }
        public string TaxIdNo { get; set; }
        public string TaxIssplace { get; set; }
        public string TaxIssCountry { get; set; }
        public string TaxIssdate { get; set; }
        public string ProffAct { get; set; }
        public string Risk { get; set; }
        public string Currency { get; set; }
        public string DocInc { get; set; }
        public string LEINo { get; set; }
        public string Legalentity { get; set; }
        public string cinNo { get; set; }
        public string totalMembers { get; set; }
        public string SourceOfFunds { get; set; }
        public string PlaceOperation { get; set; }
        public string IncorpDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Docid1 { get; set; }
        public string DocIdNo1 { get; set; }
        public string DocIdPlace1 { get; set; }
        public string DocidCountry1 { get; set; }
        public string Docissuedate1 { get; set; }
        public string Docexpdate1 { get; set; }

        public string Docid2 { get; set; }
        public string DocIdNo2 { get; set; }
        public string DocIdPlace2 { get; set; }
        public string DocidCountry2 { get; set; }
        public string Docissuedate2 { get; set; }
        public string Docexpdate2 { get; set; }

        public int CountOfBenOwner { get; set; }
        public List<BanOwner> BenOwners { get; set; }

        public List<RelatedPartiesDetails> RelatedParty { get; set; }
        public string ExpctedAnnualCredit { get; set; }
        public string TurnOver { get; set; }
        public string Regaddr1 { get; set; }
        public string Regaddr2 { get; set; }
        public string Regaddr3 { get; set; }
        public string Regcity { get; set; }
        public string Regdist { get; set; }
        public string Regstate { get; set; }
        public string Regcountry { get; set; }
        public string Regpin { get; set; }
        public string Commaddr1 { get; set; }
        public string Commaddr2 { get; set; }
        public string Commaddr3 { get; set; }
        public string Commdist { get; set; }
        public string Commcity { get; set; }
        public string Commstate { get; set; }
        public string Commcountry { get; set; }
        public string Commpin { get; set; }
        public string AnnualTurnoverSlab { get; set; }
        public string ckycno { get; set; }

        public string CKYCRefId {get; set;} 
    }

    public class BanOwner
    {
        public string BenOwnerCustID { get; set; }
        public string Percentagebenefit { get; set; }
    }

    public class RelatedPartiesDetails
    {
        public string CustomerId { get; set; }
        public string Designation { get; set; }
        public string PassportAvailable { get; set; }
        public string PassportNo { get; set; }
        public string PassportExpdate { get; set; }
        public string DINNo { get; set; }


    }
    public class UpdateFarmScore
    {
        public string GuarCoverCodeFlg { get; set; }
        public string GuarCoverCode { get; set; }
        public string FarmScoreFlg { get; set; }
        public string FarmScoreId { get; set; }
        public string AccountNumber { get; set; }
        public string Journey { get; set; }
    }

    public class CCAccountEnq
    {
        public string AccountNumber { get; set; }

        public string Sol_id { get; set; }
    }

    public class DebitCardIssueanceReqExternal
    {
        public string CardType { get; set; }
        public string channel_id { get; set; }
        public string reqid { get; set; }
        public string ReplaceFlag { get; set; }

        public string ReplaceType { get; set; }
        public string EntryUser { get; set; }
        public string VerifyUser { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
    }
    public class AccountSchemeTrfReqExternal
    {

        public string source { get; set; }
        public string reqid { get; set; }
        public string foracid { get; set; }
        public string fromSchm { get; set; }
        public string toSchm { get; set; }


    }


    public class CCReviewReq
    {
        public string ApplicationId { get; set; }
        public string loanAcct { get; set; }
        public string NextReviewDate { get; set; }
        public string NextExpDate { get; set; }
        public string SanctionDate { get; set; }
        public string DocumentDate { get; set; }
        public string SanctionLimit { get; set; }
        public string solId { get; set; }
        public string RecommendingAuth { get; set; }
        public string SanctionAuthCode { get; set; }
        public string SanctionAuthority { get; set; }
        public string SanctionLevelCode { get; set; }
        public string supercedeFlg { get; set; }
    }
    public class PMSBYCustomerRecordReq
    {
        public string AccountNumber { get; set; }
        public string URN { get; set; }
        public string custid { get; set; }
    }
    public class PMSBYPremiumDeductionReq
    {
        public string CIF { get; set; }
        public string ACCOUNT { get; set; }
        public string AMOUNT { get; set; }
        public string SCHEME { get; set; }
        public string InsurerCode { get; set; }
        public string Branch_code { get; set; }
        public string UserId { get; set; }
        public string URN { get; set; }
        public string CHANNEL { get; set; }
    }

    public class CCDPUpdateReq
    {
        public string RequestId { get; set; }
        public string loanAcct { get; set; }
        public string NewDP { get; set; }
        public string solId { get; set; }
    }

    public class AccountCDEnq
    {
        public string AccountNo { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }
    }

    public class SRMModificationOthers
    {
        public string RequestId { get; set; }

        public string Journey { get; set; }

        public string CollateralId { get; set; }

        public string CollateralType { get; set; }

        public string CeilingLim { get; set; }

        public string DueDate { get; set; }
        public string ReviewDate { get; set; }
        public string CollateralValue { get; set; }

        public string ApportionedValue { get; set; }

    }

    public partial class StandardSRMCreationReq
    {
        public string collVal { get; set; }

        public string stockName { get; set; }

        public string acctNo { get; set; }

        public string margin { get; set; }

        public string dueDate { get; set; }

        public string collCode { get; set; }

        public string collClass { get; set; }

        public string collGrp { get; set; }

        public string coltrlType { get; set; }

        public string natureOfCharge { get; set; }

        public string crncyCode { get; set; }

        public string receiveDate { get; set; }

        public string applicationId { get; set; }

        public string reviewDate { get; set; }

        public string distNumFrom { get; set; }

        public string distNumTo { get; set; }

        public string unitValue { get; set; }

        public string noOfUnits { get; set; }

        public string freetext1 { get; set; }

        public string freetext2 { get; set; }

        public string freetext3 { get; set; }

        public string freetext4 { get; set; }

        public string freetext5 { get; set; }

        public string freetext6 { get; set; }

        public string freetext7 { get; set; }

        public string freetext8 { get; set; }

        public string freetext9 { get; set; }

        public string freetext10 { get; set; }

        public string ISINNumber { get; set; }

        public string DescSecurity { get; set; }

        public string IssueDate { get; set; }

        public string CeilingLimit { get; set; }

        public string ApportionedValue { get; set; }


        public string DPId { get; set; }

        public string ClientId { get; set; }

        public string SecurityType { get; set; }

        public string RequestId { get; set; }
        public string SRMId { get; set; }
        public string fdrAcct { get; set; }


        public string totalPouches { get; set; }

        public string goldInvType1 { get; set; }

        public string pouchSrNum1 { get; set; }
        public string pouchSrNum2 { get; set; }
        public string goldInvType2 { get; set; }

        public string pouchSrNum3 { get; set; }
        public string goldInvType3 { get; set; }
        public string pouchUserId { get; set; }

        public string assessedValue { get; set; }

        public string CollApplicationNum { get; set; }

        public string distNumFrom1 { get; set; }

        public string distNumFrom2 { get; set; }
        public string distNumTo1 { get; set; }
        public string distNumTo2 { get; set; }

        public string noOfUnits2 { get; set; }

        public string noOfUnits1 { get; set; }

        public string totalnoOfUnits { get; set; }


        public string insutypecode { get; set; }
        public string policynum { get; set; }

        public string policyamt { get; set; }
        public string premiumamt { get; set; }
        public string riskcoverstartdate { get; set; }
        public string riskcoverenddate { get; set; }
        public string premFreq { get; set; }
        public string insuDetail { get; set; }
        public string valueflg { get; set; }
        public string LPPDate { get; set; }
        public string apportionedValue { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string City { get; set; }
        public string companyName { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string country { get; set; }
        public string surrenderValue { get; set; }


        public string FREE_TEXT1 { get; set; }


        public string FREE_TEXT2 { get; set; }


        public string FREE_TEXT3 { get; set; }


        public string FREE_TEXT4 { get; set; }



        public string FREE_TEXT5 { get; set; }



        public string FREE_TEXT6 { get; set; }


        public string FREE_TEXT7 { get; set; }


        public string FREE_TEXT8 { get; set; }


        public string FREE_TEXT9 { get; set; }


        public string FREE_TEXT10 { get; set; }

        public string PROPDOCNUM { get; set; }


        public string PROPAddress1 { get; set; }


        public string PROPAddress2 { get; set; }


        public string ValuationAmt { get; set; }

        public string ValuationAmt2 { get; set; }

        public string ValuationAmt3 { get; set; }


        public string ValuationDate { get; set; }

        public string ValuationDate2 { get; set; }

        public string ValuationDate3 { get; set; }

        public string measurbuilt { get; set; }

        public string BuiltArea { get; set; }


        public string measurarea { get; set; }

        public string LandArea { get; set; }

        public string owner { get; set; }
        public string derivedVal { get; set; }

        public string stockFreqType { get; set; }

        public string stockFreqStartDd { get; set; }

        public string stockFreqHldyStat { get; set; }

        public string stockStockStDt { get; set; }

        public string netValueTotalFields { get; set; }

        public string compValue1 { get; set; }

        public string ltvPcnt1 { get; set; }

        public string remarks1 { get; set; }

        public string amount1 { get; set; }

        public string addSubFlg1 { get; set; }

        public string grossValue { get; set; }

        public string bookDebtFreqType { get; set; }

        public string bookDebtFreqStartDd { get; set; }

        public string bookDebtFreqHldyStat { get; set; }

        public string bookDebtStockStDt { get; set; }
    }
    //public class ELASSRMModReq
    //{
    //    public string CollateralType { get; set; }
    //    public string AcctNo { get; set; }
    //    public string CollateralId { get; set; }
    //    public string NoOfUnits { get; set; }
    //}
    public partial class NeftTxnReq
    {

        public string paySysId { get; set; }

        public string tranType { get; set; }

        public string solId { get; set; }

        public string drAcctForacid { get; set; }

        public string tranCrncy { get; set; }

        public string tranAmt { get; set; }

        public string recvBankCode { get; set; }

        public string recvBrCode { get; set; }

        public string recvBankBranchISOCode { get; set; }

        public string beneficiaryCustAcct { get; set; }

        public string beneficiaryCustName { get; set; }

        public string beneficiaryCustAddress1 { get; set; }

        public string senderToRecvInfo1 { get; set; }

        public string orderingBankCode { get; set; }

        public string orderingBrCode { get; set; }

        public string orderingInstId { get; set; }

        public string orderingInstName { get; set; }

        public string orderingInstAddress1 { get; set; }

        public string orderingInstAddress2 { get; set; }

        public string orderingInstAddress3 { get; set; }

        public string orderingCustAddress2 { get; set; }

        public string orderingCustAddress3 { get; set; }

        public string beneficiaryCustAddress2 { get; set; }

        public string beneficiaryCustAddress3 { get; set; }

        public string detOfPaymnt1 { get; set; }

        public string detOfPaymnt2 { get; set; }

        public string detOfPaymnt3 { get; set; }

        public string detOfPaymnt4 { get; set; }

        public string senderToRecvInfo2 { get; set; }

        public string senderToRecvInfo3 { get; set; }

        public string senderToRecvInfo4 { get; set; }

        public string senderToRecvInfo5 { get; set; }

        public string senderToRecvInfo6 { get; set; }

        public string instType { get; set; }

        public string instrAlpha { get; set; }

        public string instrNum { get; set; }

        public string instrDate { get; set; }

        public string emailID { get; set; }

        public string phoneNumField { get; set; }



    }

    public partial class NeftEnqReq
    {
        public string pymtRefNum { get; set; }
    }

    public partial class CifStatusInfoReq
    {
        public string accountNumber { get; set; }
        public string customerId { get; set; }
        public string aadharNumber { get; set; }
        public string journeyIdentifier { get; set; }
        public string panNumber { get; set; }
    }

    public partial class CifCorporateEnqReq
    {
        public string custId { get; set; }
    }

    public partial class SHGEnq
    {
        public string SHGName { get; set; }

        public string SolId { get; set; }
    }

    public partial class LEIEnq
    {
        public string CustId { get; set; }

    }
    public partial class OutBalEnqReq
    {
        public string custId { get; set; }
        public string accountNumber { get; set; }
    }

    public partial class CifStatusEnqReq
    {
        public string aadharPANNumber { get; set; }
        public string SchemeCode { get; set; }
    }

    public partial class ApplicationStatusEnqReq
    {
        public string applicationId { get; set; }
    }

    public partial class LinkWithSHGCustIdReq
    {
        public string applicationId { get; set; }
        public string functionId { get; set; }
        public string customerId { get; set; }
        public string retailCustId { get; set; }
        public string retailCustDesig { get; set; }
        public string NewRetailCustDesig { get; set; }

        public string accountId { get; set; }
        public string shguniqId { get; set; }
        public string freeTextField1 { get; set; }
        public string freeTextField2 { get; set; }
        public string freeTextField3 { get; set; }
        public string freeTextField4 { get; set; }
        public string freeTextField5 { get; set; }
        public string freeTextField6 { get; set; }
        public string freeTextField7 { get; set; }
        public string freeTextField8 { get; set; }
        public string freeTextField9 { get; set; }
        public string freeTextField10 { get; set; }
    }
    public class EMandateOutwardRequest
    {
        public string LoanAccountNumber { get; set; }
        public string SourceChannel { get; set; }
        public string SourceUniqueRefID { get; set; }
    }

    public class elasbatchfirerequest
    {
        public string ExecutionDate { get; set; }
    }

    public class batchfirerequest
    {
        public string FileName { get; set; }
    }
    public class isinNavrequest
    {
        public string ISIN { get; set; }
        public string ISINNav { get; set; }
    }
    public class elasNAVUpdateStatusRequest
    {
        public string FileName { get; set; }
    }

    public class elasReportRequest
    {
        public string reportId { get; set; }
    }
    public class ELasNAVUpdateStatus
    {
        public string Filename { get; set; }

    }
    public class elasReportRequestFilename
    {
        public string reportId { get; set; }
        public string FileName { get; set; }
        public string clsDate { get; set; }
    }

    public partial class RetailCIFModification
    {

        public string ReferenceNum { get; set; }
        public string Freetext1 { get; set; }
        public string Freetext2 { get; set; }
        public string Freetext3 { get; set; }
        public string Freetext4 { get; set; }
        public string Freetext5 { get; set; }
        public string Freetext6 { get; set; }
        public string Freetext7 { get; set; }
        public string Freetext8 { get; set; }
        public string Freetext9 { get; set; }
        public string Freetext10 { get; set; }
        public string CustID { get; set; }
        public string SolId { get; set; }
        public string Salutation { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string IsMinor { get; set; }
        public string Mobile { get; set; }
        public string EmailIdAvbl { get; set; }
        public string Email { get; set; }
        public string PermAddr1 { get; set; }
        public string PermAddr2 { get; set; }
        public string PermAddr3 { get; set; }
        public string PermCity { get; set; }
        public string PermState { get; set; }
        public string PermDistrict { get; set; }
        public string PermSubDistrict { get; set; }
        public string PermTown { get; set; }
        public string PermCountry { get; set; }
        public string PermZIP { get; set; }
        public string CommAddr1 { get; set; }
        public string CommAddr2 { get; set; }
        public string CommAddr3 { get; set; }
        public string CommCity { get; set; }
        public string CommState { get; set; }
        public string CommDistrict { get; set; }
        public string CommSubDistrict { get; set; }
        public string CommTown { get; set; }
        public string CommCountry { get; set; }
        public string CommZIP { get; set; }
        public string AdhrAddr1 { get; set; }
        public string AdhrAddr2 { get; set; }
        public string AdhrAddr3 { get; set; }
        public string AdhrCity { get; set; }
        public string AdhrState { get; set; }
        public string AdhrDistrict { get; set; }
        public string AdhrSubDistrict { get; set; }
        public string AdhrTown { get; set; }
        public string AdhrCountry { get; set; }
        public string AdhrZIP { get; set; }
        public string ModeOfOpr { get; set; }
        public string Occupation { get; set; }
        public string CustType { get; set; }
        public string ProfAct { get; set; }
        public string GuardianCustId { get; set; }
        public string GuardianCode { get; set; }
        public string PanNo { get; set; }

        public string LinkageFlag { get; set; }
        public string AddrDoc { get; set; }
        public string AddrNo { get; set; }
        public string AddrExpDate { get; set; }
        public string AddIssDate { get; set; }
        public string AddPlaceOfIssue { get; set; }
        public string IdDoc { get; set; }
        public string IdNo { get; set; }
        public string IdExpDate { get; set; }
        public string IdIssDate { get; set; }
        public string IdPlaceOfIssue { get; set; }
        public string AnnualIncome { get; set; }
        public string AnnualTurnover { get; set; }
        public string Sector { get; set; }
        public string SubSector { get; set; }
        public string Rating { get; set; }
        public string CustCommCode { get; set; }
        public string CustStatus { get; set; }
        public string CustCaste { get; set; }
        public string EmailId { get; set; }
        public string MaritalStatus { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string LeadSource { get; set; }
        public string Channel { get; set; }
        public string Ckycno { get; set; }

        public string CKYCRefId { get; set; }
        public string Fatca_req { get; set; }
        public string Fatca_cntry { get; set; }
        public string Fatca_stat { get; set; }
        public string FatcaRevwdate { get; set; }
        public string FatcaDate { get; set; }
        public string FatcaRemarks { get; set; }
        public string FatcaDoc { get; set; }
        public string FatcaNo { get; set; }
        public string FatcaExpDt { get; set; }
        public string Fatcaaddr1 { get; set; }
        public string Fatcaaddr2 { get; set; }
        public string Fatcaaddr3 { get; set; }
        public string Fatcacity { get; set; }
        public string Fatcadist { get; set; }
        public string Fatcastate { get; set; }
        public string Fatcacountry { get; set; }
        public string Fatcapin { get; set; }
        public string FatcaPlaceOfIssue { get; set; }
        public string FatcaIssDate { get; set; }
        public string NREBecomingDt { get; set; }
        public string LINKAGE_FLG { get; set; }
        public string PhnCountryCode { get; set; }
        public string NRERelativeAddr1 { get; set; }
        public string NRERelativeAddr2 { get; set; }
        public string NRERelativeAddr3 { get; set; }
        public string NRERelativeCity { get; set; }
        public string NRERelativeState { get; set; }
        public string NRERelativeCountry { get; set; }
        public string NRERelativeZIP { get; set; }
        public string StaffFlag { get; set; }
        public string StaffEmpId { get; set; }
        public string NreInd { get; set; }
        public string Res_stat { get; set; }
        public string Cersai_consent { get; set; }
        public string Gross_monthly_salary { get; set; }
        public string Date_of_retirement { get; set; }
        public string SpouseName { get; set; }

        public string AbsoluteAnnualIncome { get; set; }
        public string ProfDoc { get; set; }
        public string ProfNo { get; set; }
        public string ProfIssDate { get; set; }
        public string ProfPlaceOfIssue { get; set; }
        public string ProfExpDate { get; set; }
        public string NoOfDependents { get; set; }

        public string SMSAlertFlg { get; set; }
        public string physicalState { get; set; }
        public string disabType { get; set; }
        public string disabNature { get; set; }
        public string disabPercent { get; set; }
        public string udidNumb { get; set; }
        public string udidNumAvail { get; set; }
        public string certNumb { get; set; }
        public string certIssAuth { get; set; }
        public string certIssDate { get; set; }
        public string certValTill { get; set; }

        public string maskedUid { get; set; }

        public string staffBcKey { get; set; }

        public string staffBcRelation { get; set; }

    }
    public partial class CorporateCIFModification
    {
        public string SolId { get; set; }
        public string CustConst { get; set; }
        public string FirmName { get; set; }
        public string CustId { get; set; }
        public string Legalentity { get; set; }
        public string ShortName { get; set; }
        public string CustType { get; set; }
        public string ConstCode { get; set; }

        public string LinkageFlag { get; set; }
        public string Status { get; set; }
        public string StatusAsOn { get; set; }
        public string FirmRegistered { get; set; }
        public string RegistrationNo { get; set; }
        public string RegistrationDate { get; set; }
        public string BusinessType { get; set; }
        public string CityOfIncorptn { get; set; }
        public string CountryOfIncorptn { get; set; }
        public string IncorptnDate { get; set; }
        public string TotAnnualTurnovr { get; set; }
        public string CommencementDate { get; set; }
        public string TradeServicesAvailed { get; set; }
        public string Profession { get; set; }
        public string Riskcategory { get; set; }
        public string RiskCategorisationDate { get; set; }
        public string TaxId { get; set; }
        public string AsgndPriority { get; set; }
        public string PreferredPhone { get; set; }
        public string Notes { get; set; }
        public string FundSource { get; set; }
        public string Cin { get; set; }
        public string Lei { get; set; }
        public string Bankcode { get; set; }
        public string UpdateKYC { get; set; }
        public string Fcra { get; set; }
        public string Dateofexpiry { get; set; }
        public string Ccy { get; set; }
        public string Withholdtaxflrlmt { get; set; }
        public string Creditdiscpcnt { get; set; }
        public string Debitdiscpcnt { get; set; }
        public string Withholdtaxpcnt { get; set; }
        public string Preferentialexprydate { get; set; }
        public string Prfrdaddrtype { get; set; }
        public string Addrtype { get; set; }
        public string Addresscategory { get; set; }
        public string AddrLine1 { get; set; }
        public string RaddrLine2 { get; set; }
        public string RaddrLine3 { get; set; }
        public string Rcountry { get; set; }
        public string Rcity { get; set; }
        public string Rstate { get; set; }
        public string Rdistrict { get; set; }
        public string Rpincode { get; set; }
        public string Raddrvalidfrom { get; set; }
        public string Rholdmail { get; set; }
        public string MaddrLine1 { get; set; }
        public string MaddrLine2 { get; set; }
        public string MaddrLine3 { get; set; }
        public string Mcountry { get; set; }
        public string Mcity { get; set; }
        public string Mstate { get; set; }
        public string Mdistrict { get; set; }
        public string Mpincode { get; set; }
        public string Maddrvalidfrom { get; set; }
        public string Mholdmail { get; set; }
        public string Phnoremail1 { get; set; }
        public string Phnemailtype1 { get; set; }
        public string PhoneNum1 { get; set; }
        public string PrefferedFlag1 { get; set; }
        public string Phnoremail2 { get; set; }
        public string Phnemailtype2 { get; set; }
        public string PhoneNum2 { get; set; }
        public string PrefferedFlag2 { get; set; }
        public string Phnoremail3 { get; set; }
        public string Phnemailtype3 { get; set; }
        public string PhoneNum3 { get; set; }
        public string PrefferedFlag3 { get; set; }
        public string Phnoremail4 { get; set; }
        public string Phnemailtype4 { get; set; }
        public string PhoneNum4 { get; set; }
        public string PrefferedFlag4 { get; set; }
        public string Phnoremail5 { get; set; }
        public string Phnemailtype5 { get; set; }
        public string PhoneNum5 { get; set; }
        public string PrefferedFlag5 { get; set; }
        public string Phnoremail11 { get; set; }
        public string Phnemailtype11 { get; set; }
        public string Email11 { get; set; }
        public string PrefferedFlag11 { get; set; }
        public string Phnoremail12 { get; set; }
        public string Phnemailtype12 { get; set; }
        public string Email12 { get; set; }
        public string PrefferedFlag12 { get; set; }
        public string Phnoremail13 { get; set; }
        public string Phnemailtype13 { get; set; }
        public string Email13 { get; set; }
        public string PrefferedFlag13 { get; set; }
        public string Phnoremail14 { get; set; }
        public string Phnemailtype14 { get; set; }
        public string Email14 { get; set; }
        public string PrefferedFlag14 { get; set; }
        public string Phnoremail15 { get; set; }
        public string Phnemailtype15 { get; set; }
        public string Email15 { get; set; }
        public string PrefferedFlag15 { get; set; }
        public string Doccode { get; set; }
        public string Doctypecode { get; set; }
        public string Referencenumber { get; set; }
        public string Placeofissue { get; set; }
        public string Countryofissue { get; set; }
        public string Docissuedate { get; set; }
        public string Docid2 { get; set; }
        public string DocidNo2 { get; set; }
        public string Docidplace2 { get; set; }
        public string DocidCountry2 { get; set; }
        public string Docissuedate2 { get; set; }
        public string Docexpdate2 { get; set; }
        public string Sbsmldoccode { get; set; }
        public string Sbsmldoctypecode { get; set; }
        public string Sbsmlreferencenumber { get; set; }
        public string Sbsmlplaceofissue { get; set; }
        public string Sbsmlcountryofissue { get; set; }
        public string Sbsmldocissuedate { get; set; }
        public string Adprdoccode { get; set; }
        public string Adprdoctypecode { get; set; }
        public string Adprreferencenumber { get; set; }
        public string Adprplaceofissue { get; set; }
        public string Adprcountryofissue { get; set; }
        public string Adprdocissuedate { get; set; }
        public string Idprdoccode { get; set; }
        public string Idprdoctypecode { get; set; }
        public string Idprreferencenumber { get; set; }
        public string Idprplaceofissue { get; set; }
        public string Idprcountryofissue { get; set; }
        public string Idprdocissuedate { get; set; }
        public string Taxprdoccode { get; set; }
        public string Taxprdoctypecode { get; set; }
        public string Taxprreferencenumber { get; set; }
        public string Taxprplaceofissue { get; set; }
        public string Taxprcountryofissue { get; set; }
        public string Taxprdocissuedate { get; set; }
        public string Regpermdoccode { get; set; }
        public string Regpermdoctypecode { get; set; }
        public string Regpermreferencenumber { get; set; }
        public string Regpermplaceofissue { get; set; }
        public string Regpermcountryofissue { get; set; }
        public string Regpermdocissuedate { get; set; }
        public string Fatcadoccode { get; set; }
        public string Fatcadoctypecode { get; set; }
        public string Fatcareferencenumber { get; set; }
        public string Fatcaplaceofissue { get; set; }
        public string Fatcacountryofissue { get; set; }
        public string Fatcadocissuedate { get; set; }
        public string Panapplied { get; set; }
        public string Pan { get; set; }
        public string FatcaReq { get; set; }
        public string ForeignTaxReportingCountry { get; set; }
        public string ForeignTaxReportingStatus { get; set; }
        public string FatcaDate { get; set; }
        public string FatcaRevwdate { get; set; }
        public string FatcaRemarks { get; set; }
        public string Tradefinance { get; set; }

        public string CustNative { get; set; }


        public string InlandTradeAllowed { get; set; }


        public string Financial { get; set; }


        public string TypeOfStatement { get; set; }


        public string FinancialYear { get; set; }


        public string FinancialYearEnd { get; set; }


        public string Period { get; set; }


        public string Netprofitaftertax { get; set; }


        public string RelationType { get; set; }


        public string CifType1 { get; set; }


        public string EntityType1 { get; set; }


        public string Salutation1 { get; set; }


        public string LastName1 { get; set; }


        public string FirstName1 { get; set; }


        public string BeneficiaryCifId1 { get; set; }


        public string Dob1 { get; set; }


        public string Percentagebenefited1 { get; set; }


        public string CifType2 { get; set; }


        public string EntityType2 { get; set; }

        public string Salutation2 { get; set; }

        public string LastName2 { get; set; }

        public string FirstName2 { get; set; }

        public string BeneficiaryCifId2 { get; set; }

        public string Dob2 { get; set; }

        public string Percentagebenefited2 { get; set; }

        public string CifType3 { get; set; }
        public string EntityType3 { get; set; }

        public string Salutation3 { get; set; }

        public string LastName3 { get; set; }

        public string FirstName3 { get; set; }

        public string BeneficiaryCifId3 { get; set; }

        public string Dob3 { get; set; }

        public string Percentagebenefited3 { get; set; }

        public string CifType4 { get; set; }

        public string EntityType4 { get; set; }

        public string Salutation4 { get; set; }

        public string LastName4 { get; set; }

        public string FirstName4 { get; set; }

        public string BeneficiaryCifId4 { get; set; }

        public string Dob4 { get; set; }

        public string Percentagebenefited4 { get; set; }

        public string CifType5 { get; set; }

        public string EntityType5 { get; set; }

        public string Salutation5 { get; set; }

        public string LastName5 { get; set; }

        public string FirstName5 { get; set; }

        public string BeneficiaryCifId5 { get; set; }

        public string Dob5 { get; set; }

        public string Percentagebenefited5 { get; set; }
        public string CifType6 { get; set; }

        public string EntityType6 { get; set; }

        public string Salutation6 { get; set; }
        public string LastName6 { get; set; }

        public string FirstName6 { get; set; }

        public string BeneficiaryCifId6 { get; set; }

        public string Dob6 { get; set; }

        public string Percentagebenefited6 { get; set; }

        public string CifType7 { get; set; }

        public string EntityType7 { get; set; }

        public string Salutation7 { get; set; }

        public string LastName7 { get; set; }

        public string FirstName7 { get; set; }

        public string BeneficiaryCifId7 { get; set; }

        public string Dob7 { get; set; }

        public string Percentagebenefited7 { get; set; }

        public string CifType8 { get; set; }

        public string EntityType8 { get; set; }

        public string Salutation8 { get; set; }

        public string LastName8 { get; set; }

        public string FirstName8 { get; set; }

        public string BeneficiaryCifId8 { get; set; }

        public string Dob8 { get; set; }

        public string Percentagebenefited8 { get; set; }

        public string CifType9 { get; set; }

        public string EntityType9 { get; set; }

        public string Salutation9 { get; set; }

        public string LastName9 { get; set; }

        public string FirstName9 { get; set; }

        public string BeneficiaryCifId9 { get; set; }

        public string Dob9 { get; set; }

        public string Percentagebenefited9 { get; set; }

        public string CifType10 { get; set; }

        public string EntityType10 { get; set; }

        public string Salutation10 { get; set; }

        public string LastName10 { get; set; }

        public string FirstName10 { get; set; }

        public string BeneficiaryCifId10 { get; set; }

        public string Dob10 { get; set; }

        public string Percentagebenefited10 { get; set; }

        public string Otherrelationship { get; set; }

        public string Orltn1CifType { get; set; }

        public string Orltn1EntityType { get; set; }

        public string Orltn1Designation { get; set; }

        public string Orltn1LastName { get; set; }

        public string Orltn1FirstName { get; set; }

        public string Orltn1CifId { get; set; }
        public string Orltn1Salutation { get; set; }

        public string Orltn1Psprt { get; set; }

        public string Orltn1Dinno { get; set; }

        public string Orltn1PsprtExpdt { get; set; }

        public string Orltn2CifType { get; set; }

        public string Orltn2EntityType { get; set; }

        public string Orltn2Designation { get; set; }

        public string Orltn2LastName { get; set; }

        public string Orltn2FirstName { get; set; }

        public string Orltn2CifId { get; set; }

        public string Orltn2Salutation { get; set; }

        public string Orltn2Psprt { get; set; }

        public string Orltn2Dinno { get; set; }

        public string Orltn2PsprtExpdt { get; set; }

        public string Orltn3CifType { get; set; }

        public string Orltn3EntityType { get; set; }

        public string Orltn3Designation { get; set; }

        public string Orltn3LastName { get; set; }

        public string Orltn3FirstName { get; set; }

        public string Orltn3CifId { get; set; }

        public string Orltn3Salutation { get; set; }

        public string Orltn3Psprt { get; set; }

        public string Orltn3Dinno { get; set; }

        public string Orltn3PsprtExpdt { get; set; }

        public string Orltn4CifType { get; set; }

        public string Orltn4EntityType { get; set; }

        public string Orltn4Designation { get; set; }

        public string Orltn4LastName { get; set; }

        public string Orltn4FirstName { get; set; }

        public string Orltn4CifId { get; set; }

        public string Orltn4Salutation { get; set; }

        public string Orltn4Psprt { get; set; }

        public string Orltn4Dinno { get; set; }

        public string Orltn4PsprtExpdt { get; set; }

        public string Orltn5CifType { get; set; }

        public string Orltn5EntityType { get; set; }

        public string Orltn5Designation { get; set; }

        public string Orltn5LastName { get; set; }

        public string Orltn5FirstName { get; set; }

        public string Orltn5CifId { get; set; }

        public string Orltn5Salutation { get; set; }

        public string Orltn5Psprt { get; set; }

        public string Orltn5Dinno { get; set; }

        public string Orltn5PsprtExpdt { get; set; }

        public string Orltn6CifType { get; set; }

        public string Orltn6EntityType { get; set; }

        public string Orltn6Designation { get; set; }

        public string Orltn6LastName { get; set; }

        public string Orltn6FirstName { get; set; }

        public string Orltn6CifId { get; set; }

        public string Orltn6Salutation { get; set; }

        public string Orltn6Psprt { get; set; }

        public string Orltn6Dinno { get; set; }

        public string Orltn6PsprtExpdt { get; set; }

        public string Orltn7CifType { get; set; }

        public string Orltn7EntityType { get; set; }

        public string Orltn7Designation { get; set; }

        public string Orltn7LastName { get; set; }

        public string Orltn7FirstName { get; set; }

        public string Orltn7CifId { get; set; }

        public string Orltn7Salutation { get; set; }

        public string Orltn7Psprt { get; set; }

        public string Orltn7Dinno { get; set; }

        public string Orltn7PsprtExpdt { get; set; }

        public string Orltn8CifType { get; set; }

        public string Orltn8EntityType { get; set; }

        public string Orltn8Designation { get; set; }

        public string Orltn8LastName { get; set; }

        public string Orltn8FirstName { get; set; }

        public string Orltn8CifId { get; set; }

        public string Orltn8Salutation { get; set; }

        public string Orltn8Psprt { get; set; }

        public string Orltn8Dinno { get; set; }
        public string Orltn8PsprtExpdt { get; set; }

        public string Orltn9CifType { get; set; }

        public string Orltn9EntityType { get; set; }

        public string Orltn9Designation { get; set; }

        public string Orltn9LastName { get; set; }

        public string Orltn9FirstName { get; set; }

        public string Orltn9CifId { get; set; }

        public string Orltn9Salutation { get; set; }

        public string Orltn9Psprt { get; set; }

        public string Orltn9Dinno { get; set; }

        public string Orltn9PsprtExpdt { get; set; }

        public string Orltn10CifType { get; set; }

        public string Orltn10EntityType { get; set; }

        public string Orltn10Designation { get; set; }

        public string Orltn10LastName { get; set; }

        public string Orltn10FirstName { get; set; }

        public string Orltn10CifId { get; set; }

        public string Orltn10Salutation { get; set; }

        public string Orltn10Psprt { get; set; }

        public string Orltn10Dinno { get; set; }

        public string Orltn10PsprtExpdt { get; set; }

        public string Corpdoccode1 { get; set; }

        public string Corpdoctypecode1 { get; set; }

        public string Corpreferencenumber1 { get; set; }

        public string Corpplaceofissue1 { get; set; }

        public string Corpcountryofissue1 { get; set; }

        public string Corpdocissuedate1 { get; set; }

        public string Corpdoccode2 { get; set; }

        public string Corpdoctypecode2 { get; set; }

        public string Corpreferencenumber2 { get; set; }

        public string Corpplaceofissue2 { get; set; }
        public string Corpcountryofissue2 { get; set; }

        public string Corpdocissuedate2 { get; set; }

        public string Corpdoccode3 { get; set; }

        public string Corpdoctypecode3 { get; set; }

        public string Corpreferencenumber3 { get; set; }

        public string Corpplaceofissue3 { get; set; }

        public string Corpcountryofissue3 { get; set; }

        public string Corpdocissuedate3 { get; set; }

        public string Corpdoccode4 { get; set; }

        public string Corpdoctypecode4 { get; set; }

        public string Corpreferencenumber4 { get; set; }

        public string Corpplaceofissue4 { get; set; }

        public string Corpcountryofissue4 { get; set; }

        public string Corpdocissuedate4 { get; set; }

        public string Corpdoccode5 { get; set; }

        public string Corpdoctypecode5 { get; set; }

        public string Corpreferencenumber5 { get; set; }

        public string Corpplaceofissue5 { get; set; }

        public string Corpcountryofissue5 { get; set; }

        public string Corpdocissuedate5 { get; set; }

        public string ContactCifid { get; set; }

        public string CoparcenerCifid { get; set; }

        public string CorpRepCifid { get; set; }

        public string GuarantorCifid { get; set; }

        public string GuarantorKnownYears { get; set; }

        public string IntroducerCifid { get; set; }

        public string IntroducerKnownYears { get; set; }

        public string IntroducerStatus { get; set; }

        public string PrimaryIntroducer { get; set; }

        public string ShareholderType { get; set; }

        public string ShareholderCifid { get; set; }

        public string Channel { get; set; }

        public string NameMatchStatus { get; set; }

        public string DOBMatchStatus { get; set; }

        public string AnnualTurnoverSlab { get; set; }

        public string LeadSource { get; set; }

        public string ckycno { get; set; }

        public string CKYCRefId { get; set; }   



    }
    public partial class CorporateCIFModificationOld
    {
        public string Channel { get; set; }
        public string LeadSource { get; set; }
        public string RetCustIdFlg { get; set; }
        public string RetCustId { get; set; }
        public string CorpCustIdFlg { get; set; }
        public string CorpCustId { get; set; }
        public string Solid { get; set; }
        public string ReferenceNum { get; set; }
        public string Salutation { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string IsMinor { get; set; }
        public string Mobile { get; set; }
        public string EmailIdAvbl { get; set; }
        public string Email { get; set; }
        public string PermAddr1 { get; set; }
        public string PermAddr2 { get; set; }
        public string PermAddr3 { get; set; }
        public string PermCity { get; set; }
        public string PermState { get; set; }
        public string PermDistrict { get; set; }
        public string PermSubDistrict { get; set; }
        public string PermTown { get; set; }
        public string PermCountry { get; set; }
        public string PermZIP { get; set; }
        public string BirthCity { get; set; }
        public string CommAddr1 { get; set; }
        public string CommAddr2 { get; set; }
        public string CommAddr3 { get; set; }
        public string CommCity { get; set; }
        public string CommState { get; set; }
        public string CommDistrict { get; set; }
        public string CommSubDistrict { get; set; }
        public string CommTown { get; set; }
        public string CommCountry { get; set; }
        public string CommZIP { get; set; }
        public string Occupation { get; set; }
        public string CustType { get; set; }
        public string ProfAct { get; set; }
        public string GuardianCustId { get; set; }
        //public string GuardianCode { get; set; }
        public string PanNo { get; set; }
        public string AddrDoc { get; set; }
        public string AddrNo { get; set; }
        public string AddIssDate { get; set; }
        public string AddPlaceOfIssue { get; set; }
        public string AddrExpDate { get; set; }
        public string IdDoc { get; set; }
        public string IdNo { get; set; }
        public string IdIssDate { get; set; }
        public string IdPlaceOfIssue { get; set; }
        public string IdExpDate { get; set; }
        public string AnnualIncome { get; set; }
        public string AnnualTurnover { get; set; }
        public string Sector { get; set; }
        public string SubSector { get; set; }
        public string Rating { get; set; }
        public string CustStatus { get; set; }
        public string CustCommCode { get; set; }
        public string CustCaste { get; set; }
        public string EmailId { get; set; }
        public string Currency { get; set; }
        public string MaritalStatus { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string SpouseName { get; set; }
        public string NonMandAlert { get; set; }
        public string Ibs { get; set; }
        public string Mbs { get; set; }
        public string IbsType { get; set; }
        public string MbsType { get; set; }
        public string Qualification { get; set; }
        public string FatcaReq { get; set; }
        public string FatcaCntry { get; set; }
        public string FatcaStat { get; set; }
        public string FatcaRevwdate { get; set; }
        public string FatcaDate { get; set; }
        public string FatcaDoc { get; set; }
        public string FatcaNoRet { get; set; }
        public string FatcaIssDate { get; set; }
        public string FatcaPlaceOfIssue { get; set; }
        public string FatcaExpDate { get; set; }
        public string Fatcaaddr1 { get; set; }
        public string Fatcaaddr2 { get; set; }
        public string Fatcaaddr3 { get; set; }
        public string Fatcacity { get; set; }
        public string Fatcadist { get; set; }
        public string Fatcastate { get; set; }
        public string Fatcacountry { get; set; }
        public string Fatcapin { get; set; }
        public string BirthCountry { get; set; }
        public string FirmName { get; set; }
        public string CustConst { get; set; }
        public string CustomerType { get; set; }
        public string Status { get; set; }
        public string FirmRegFlag { get; set; }
        public string FirmRegDate { get; set; }
        public string BusinessType { get; set; }
        public string TradeFlg { get; set; }
        public string InlandTradeAlwd { get; set; }
        public string CustNative { get; set; }
        public string FatcaFlg { get; set; }
        public string FatcaCountry { get; set; }
        public string Fatcano { get; set; }
        public string FatcaStatus { get; set; }
        public string FirmRegNo { get; set; }
        public string Taxdoc { get; set; }
        public string PanApplied { get; set; }
        public string DateOfCommencement { get; set; }
        public string PanAckNo { get; set; }
        public string TaxIdNo { get; set; }
        public string TaxIssplace { get; set; }
        public string TaxIssCountry { get; set; }
        public string TaxIssdate { get; set; }
        public string ProffAct { get; set; }
        public string Risk { get; set; }
        public string Cur { get; set; }
        public string LeiNo { get; set; }
        public string CinNo { get; set; }
        public string Legalentity { get; set; }
        public string SourceOfFunds { get; set; }
        public string PlaceOperation { get; set; }
        public string IncorpDate { get; set; }
        public string Phone { get; set; }
        public string Docid1 { get; set; }
        public string DocidNo1 { get; set; }
        public string Docidplace1 { get; set; }
        public string DocidCountry1 { get; set; }
        public string Docissuedate1 { get; set; }
        public string Docexpdate1 { get; set; }
        public string CntBenOwner { get; set; }
        public string ExpctAnnCr { get; set; }
        public string TurnOver { get; set; }
        public string Regaddr1 { get; set; }
        public string Regaddr2 { get; set; }
        public string Regaddr3 { get; set; }
        public string Regcity { get; set; }
        public string Regdist { get; set; }
        public string Regstate { get; set; }
        public string Regcountry { get; set; }
        public string Regpin { get; set; }
        public string Corpcommaddr1 { get; set; }
        public string Corpcommaddr2 { get; set; }
        public string Corpcommaddr3 { get; set; }
        public string Corpcommdist { get; set; }
        public string Corpcommcity { get; set; }
        public string Corpcommstate { get; set; }
        public string Corpcommcountry { get; set; }
        public string Corpcommpin { get; set; }
        public string TotalMembers { get; set; }
        public string BenOwner1 { get; set; }
        public string Percentagebenefited1 { get; set; }
        public string RelCustId1 { get; set; }
        public string RelDesgn1 { get; set; }
        public string RelPassportAvl1 { get; set; }
        public string RelPassportNo1 { get; set; }
        public string RelExpDate1 { get; set; }
        public string DinNo1 { get; set; }
        public string SchmCode { get; set; }
        public string ModeOpr { get; set; }
        public string Undertaking { get; set; }
        public string IncorpCountry { get; set; }
        public string ExpAnnCr { get; set; }
        public string DocInc { get; set; }
        public string Docid2 { get; set; }
        public string DocidNo2 { get; set; }
        public string Docidplace2 { get; set; }
        public string DocidCountry2 { get; set; }
        public string Docissuedate2 { get; set; }
        public string Docexpdate2 { get; set; }
        public string NomAvailableFlg { get; set; }
        public string NomReltnCode { get; set; }
        public string NomName { get; set; }
        public string NomAddr1 { get; set; }
        public string NomAddr2 { get; set; }
        public string NomCityCode { get; set; }
        public string NomStateCode { get; set; }
        public string NomCntyCode { get; set; }
        public string NomPinCode { get; set; }
        public string NomMinorFlg { get; set; }
        public string NomDateOfBirth { get; set; }
        public string NomGuardName { get; set; }
        public string NomMinorGuardCode { get; set; }
        public string NomGuardAddr1 { get; set; }
        public string NomGuardAddr2 { get; set; }
        public string NomGuardCityCode { get; set; }
        public string NomGuardStateCode { get; set; }
        public string NomGuardCntyCode { get; set; }
        public string NomGuardPinCode { get; set; }
        public string BovisitOfficialPF { get; set; }
        public string BovisitDate { get; set; }
        public string NameMatchStatus { get; set; }
        public string DOBMatchStatus { get; set; }
        public string DcardFlg { get; set; }
        public string ChqbkFlg { get; set; }
        public string RetHighriskIndicators { get; set; }
        public string CorpHighriskIndicators { get; set; }

    }


    //public class RetailAccountOpeningRequest
    //{
    //    public string ApplicationId { get; set; }
    //    public string CustId { get; set; }

    //    public string SolId { get; set; }

    //    public string LoanAmount { get; set; }

    //    public string SchemeCode { get; set; }

    //    public string IntTableCode { get; set; }

    //    public string LoanDays { get; set; }

    //    public string LoanMonths { get; set; }

    //    public string SanctAuth { get; set; }

    //    public string SanctLvl { get; set; }

    //    public string OperativeAcct { get; set; }

    //    public string SanctDate { get; set; }

    //    public string DocDate { get; set; }

    //    public string dpAmt { get; set; }

    //    public string dpInd { get; set; }

    //    public string dpPcnt { get; set; }

    //    public string Borrowercat { get; set; }

    //    public string NtbFlg { get; set; }

    //    public string PurpofAdv { get; set; }

    //    public string LoanPeriod { get; set; }

    //    public string Projectfinance { get; set; }

    //    public string Takeoverflg { get; set; }

    //    public string Flowstartdate { get; set; }

    //    public string Sectorcode { get; set; }

    //    public string Subsectorcode { get; set; }

    //    public string Occupationcode { get; set; }

    //    public string Purpofadvnance { get; set; }

    //    public string NatureofAdvn { get; set; }

    //    public string ModeOfAdvn { get; set; }

    //    public string Typeofadvn { get; set; }

    //    public string Peggedflg { get; set; }

    //    public string Pegfrequencyinmonths { get; set; }

    //    public string Sancref { get; set; }

    //    public string Expirydate { get; set; }

    //    public string Freecode2 { get; set; }

    //    public string Freecode3 { get; set; }

    //    public string Freecode4 { get; set; }

    //    public string Freecode10 { get; set; }

    //    public string Freecode5 { get; set; }

    //    public string Freecode6 { get; set; }

    //    public string Freecode7 { get; set; }

    //    public string Freetext1 { get; set; }

    //    public string Freetext2 { get; set; }

    //    public string Freetext4 { get; set; }

    //    public string Freetext5 { get; set; }

    //    public string Freetext7 { get; set; }

    //    public string Freetext8 { get; set; }

    //    public string Freetext9 { get; set; }

    //    public string Freetext10 { get; set; }

    //    public string Freetext12 { get; set; }

    //    public string GuaranteeCode { get; set; }

    //    public string Modoper { get; set; }

    //    public string ValAsset { get; set; }

    //    public string FlowFreqType { get; set; }

    //    public string AcctLabelId { get; set; }

    //}
    public class RetailAccountOpeningRequest
    {
        public string ApplicationId { get; set; }
        public string CustId { get; set; }

        public string SolId { get; set; }

        public string LoanAmount { get; set; }

        public string SchemeCode { get; set; }

        public string IntTableCode { get; set; }

        public string LoanDays { get; set; }

        public string LoanMonths { get; set; }

        public string SanctAuth { get; set; }

        public string SanctLvl { get; set; }

        public string OperativeAcct { get; set; }

        public string SanctDate { get; set; }

        public string DocDate { get; set; }

        public string dpAmt { get; set; }

        public string dpInd { get; set; }

        public string dpPcnt { get; set; }

        public string Borrowercat { get; set; }

        public string NtbFlg { get; set; }

        public string PurpofAdv { get; set; }

        public string LoanPeriod { get; set; }

        public string Projectfinance { get; set; }

        public string Takeoverflg { get; set; }

        public string Flowstartdate { get; set; }

        public string Sectorcode { get; set; }

        public string Subsectorcode { get; set; }

        public string Occupationcode { get; set; }

        public string Purpofadvnance { get; set; }

        public string NatureofAdvn { get; set; }

        public string ModeOfAdvn { get; set; }

        public string Typeofadvn { get; set; }

        public string Peggedflg { get; set; }

        public string Pegfrequencyinmonths { get; set; }

        public string Sancref { get; set; }

        public string Expirydate { get; set; }

        public string Freecode2 { get; set; }

        public string Freecode3 { get; set; }

        public string Freecode4 { get; set; }

        public string Freecode10 { get; set; }

        public string Freecode5 { get; set; }

        public string Freecode6 { get; set; }

        public string Freecode7 { get; set; }

        public string Freetext1 { get; set; }

        public string Freetext2 { get; set; }

        public string Freetext4 { get; set; }

        public string Freetext5 { get; set; }

        public string Freetext7 { get; set; }

        public string Freetext8 { get; set; }

        public string Freetext9 { get; set; }

        public string Freetext10 { get; set; }

        public string Freetext12 { get; set; }

        public string GuaranteeCode { get; set; }

        public string Modoper { get; set; }

        public string ValAsset { get; set; }

        public string FlowFreqType { get; set; }

        public string AcctLabelId { get; set; }
        public string Crncycode { get; set; }
        public string Nonmisfreetext1 { get; set; }
        public string Nonmisfreetext2 { get; set; }
        public string Nonmisfreetext3 { get; set; }
        public string Nonmisfreetext4 { get; set; }
        public string Nonmisfreetext5 { get; set; }
        public string Nonmisfreetext6 { get; set; }
        public string Nonmisfreetext7 { get; set; }
        public string Nonmisfreetext8 { get; set; }
        public string Nonmisfreetext9 { get; set; }
        public string Nonmisfreetext10 { get; set; }
        public string revDate { get; set; }

    }


    public class TransferReq
    {
        public string Dbaccount { get; set; }
        public string Amount { get; set; }
        public string Remarks { get; set; }
        public string Craccount { get; set; }
        public string TranParticular { get; set; }
        public string Sol_id { get; set; }
    }

    public class MobileCheck
    {
        public string MobileNumber { get; set; }
    }

    public class EmailDedupeCheck
    {
        public string email { get; set; }
    }

    public class EmailRepositoryCheck
    {
        public string email { get; set; }
       public string channel { get; set; }

        public string refnum { get; set; }
    }

    public class FI_CUSTOMACC_INQ
    {
        public string channel { get; set; }
        public string acctno { get; set; }
        public string solid { get; set; }
        public string refnum { get; set; }
        public string custid { get; set; }

    }


    public class AccountStatementExternal
    {

        public string RequestUUID { get; set; }
        public string Purpose { get; set; }
        public string AccNo { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DateOfBirth { get; set; }
        public string AcctName { get; set; }
    }


    #region LAD Request Classes

    public class LADCMEnquiryRequest
    {
        public string SolId { get; set; }            // VARCHAR(6)
        public string CustId { get; set; }           // VARCHAR2(9)
        public List<string> AccountList { get; set; } // VARRAY(500) of VARCHAR2(16)
        public string Scheme { get; set; }           // OD/DL
        public string Owner { get; set; }            // S/T
        public string Identifier { get; set; }       // FI_PROC_LOANLADCMINQ
        public string Channel { get; set; }          // DBP
    }

    public class LAD_RefNo_And_Collatreral_Creation_Request
    {
        public string reqId { get; set; }
        public string custId { get; set; }
        public string scheme { get; set; }
        public string owner { get; set; }
        public int noofacct { get; set; }
        public string tdacct1 { get; set; }
        public string tdacct2 { get; set; }
        public string tdacct3 { get; set; }
        public string tdacct4 { get; set; }
        public string solId { get; set; }
        public string rcre { get; set; }
        public string vfd { get; set; }
        public string channel { get; set; }
    }


    public class LADAccountOpenRequest
    {
        public string journey { get; set; }
        public string custId { get; set; }
        public string solId { get; set; }
        public decimal loanAmt { get; set; }
        public string schmCode { get; set; }
        public string intTblCode { get; set; }
        public string sanctAuth { get; set; }
        public string sanctLvl { get; set; }
        public string operativeAcct { get; set; }
        public string sanctDate { get; set; }
        public string docDate { get; set; }
        public string borrcat { get; set; }
        public string ntbFlg { get; set; }
        public string purpofAdv { get; set; }
        public int loanPeriod { get; set; }
        public string projectfinance { get; set; }
        public string takeoverflg { get; set; }
        public string flowstartdate { get; set; }
        public string sectorcode { get; set; }
        public string subsectorcode { get; set; }
        public string occupationcode { get; set; }
        public string natureofadvn { get; set; }
        public string modeofadvn { get; set; }
        public string typeofadvn { get; set; }
        public string peggedflg { get; set; }
        public string sancref { get; set; }
        public string expirydate { get; set; }
        public string freecode5 { get; set; }
        public string freecode7 { get; set; }
        public string guaranteecode { get; set; }
        public string crncycode { get; set; }
        public string modoper { get; set; }
        public string flowfreqtype { get; set; }
        public string applicationId { get; set; }
        public string dpInd { get; set; }
        public int loanmonths { get; set; }
        public decimal acctDrPrefPcnt { get; set; }
        public string freetext10 { get; set; }
        public string nonmisfreetext1 { get; set; }
        public string nonmisfreetext2 { get; set; }
        public string nonmisfreetext3 { get; set; }
        public string nonmisfreetext4 { get; set; }
        public string nonmisfreetext5 { get; set; }
        public string nonmisfreetext6 { get; set; }
        public string nonmisfreetext7 { get; set; }
        public string nonmisfreetext8 { get; set; }
        public string nonmisfreetext9 { get; set; }
        public string nonmisfreetext10 { get; set; }
    }

    public class LADSRMLinkageRequest
    {
        public string reqId { get; set; }
        public string channel { get; set; }
        public string loanacct { get; set; }
        public int noofrec { get; set; }
        public List<decimal> apprVal { get; set; }
        public List<decimal> marVal { get; set; }
        public List<string> secuSrlNum { get; set; }
        public string freeText1 { get; set; }
    }

    public class FDAccountRequest
    {
        public string CustId { get; set; }
    }

    public class LADDisburseReq
    {
        public string loanAcct { get; set; }
        public string crAcct { get; set; }
        public string loanAmt { get; set; }
        public string loanPeriod { get; set; }
        public string solId { get; set; }
        public string sanctLim { get; set; }
        public string custId { get; set; }
        public string schmCode { get; set; }
        public string uniqueRefNo { get; set; }

        public string ApplicationId { get; set; }
        public string freetext1 { get; set; }
        public string freetext2 { get; set; }
        public string freetext3 { get; set; }
        public string freetext4 { get; set; }
        public string freetext5 { get; set; }
        public string freetext6 { get; set; }
        public string freetext7 { get; set; }
        public string freetext8 { get; set; }
        public string freetext9 { get; set; }
        public string freetext10 { get; set; }
    }
    #endregion
    public class CheckJunkMobile
    {
        public string mobile { get; set; }
    }


    public class NonFundDeatailsResponse
    {
        public List<NonFunddetailsdata> NonFundDetailsData { get; set; }
    }

    public class NonFunddetailsdata
    {
        public string EntityID { get; set; }
        public string CurrentOutstanding { get; set; }
        public string SchmType { get; set; }
        public string SchemeCode { get; set; }
        public string SebSectorCode { get; set; }
        public string SanctionTenure { get; set; }
        public string SanctionTenure1 { get; set; }
        public string OverdueAmount { get; set; }
        public string ExpiryDate { get; set; }
        public string AssetClassification { get; set; }
        public string DaysPastDue { get; set; }
        public string IssuedDate { get; set; }
        public string LCNumber { get; set; }
        public string Sanctioned_Amount { get; set; }
        //public string LCIssued { get; set; }
        //public string NotAvailable { get; set; }
    }



    public class NonIndividualCustDedupeResponse
    {
        public List<NonIndividualCustdata> NonIndividualCustData { get; set; }
    }




    public class NonIndividualCustdata
    {
        public string CustId { get; set; }
        public string CUSTDOB { get; set; }
        public string CUSTMOBILE { get; set; }
        public string STAFFFLAG { get; set; }
        public string CUSTNAME { get; set; }
        public string GENDER { get; set; }

        public string MINOR_FLAG { get; set; }
        public string AADHAR { get; set; }
        public string PAN { get; set; }
        public string DEDUPE_STATUS { get; set; }

        public string REMARKS { get; set; }
    }

    public partial class TRVEnq
    {
        public string CustId { get; set; }
        public string Qtrstartdate { get; set; }
        public string Qtrenddate { get; set; }



    }


    public class ApiMetricsRequest
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OperationName { get; set; }
    }

    public class LastHitsRequest
    {
        /// <summary>
        /// Name of the API/Operation to fetch hits for
        /// </summary>
        public string OperationName { get; set; }

        /// <summary>
        /// Status filter: 'Success', 'Failure', or 'Both'
        /// </summary>
        public string Status { get; set; }
    }

    public class HitByRequestIdRequest
    {
        /// <summary>
        /// The RequestId to fetch the log for
        /// </summary>
        public long RequestId { get; set; }
    }

    public class SendHitByRequestIdEmailRequest
    {
        /// <summary>
        /// Encrypted response from GetHitByRequestId API
        /// </summary>
        //public string EncryptedResponse { get; set; }
        public string RequestId { get; set; }

        /// <summary>
        /// Comma-separated email addresses of recipients
        /// </summary>
        public string Recipients { get; set; }

        /// <summary>
        /// Optional: Subject of the email
        /// </summary>
        public string Subject { get; set; } = "API Hit Details";
    }

}


