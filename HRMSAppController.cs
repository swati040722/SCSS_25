using DBPAPI.Business;
using DBPAPI.Crypto;
using DBPAPI.DashboardAuthenticator;
using DBPAPI.Data;
using DBPAPI.Entitie.Common;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace DBPAPI.Controllers
{
    [DBPDashboardAuthenticator]
    [Authorize(Roles = "HRMD")]
    public class HRMSAppController : ApiController
    {
        public static Logger _logger = LogManager.GetLogger("PlatformHRMSApp");

        [HttpPost]
        public IHttpActionResult ProcessRequest()
        {
            string newId = Guid.NewGuid().ToString();
            string TrackingId = HttpContext.Current.Items["reqId"].ToString();
            string log_OperationName = "";
            string log_JourneyId = "";

            PMSRequest req = null;

            // MOCK DATA



            if (string.IsNullOrEmpty(Request.Content.ReadAsStringAsync().Result))
            {
                LogLayer.UpdateResponse(400, "No Input Payload Available");
                return BadRequest("No Input Payload Available");
            }
            else
            {
                var comreq = JsonConvert.DeserializeObject<MainRequest>(Request.Content.ReadAsStringAsync().Result);
                if (comreq == null)
                {
                    LogLayer.UpdateResponse(400, "Invalid Input Payload Available");
                    return BadRequest("Invalid Input Payload Available");
                }
                else
                {
                    if (!Regex.IsMatch(comreq.EncReqData, @"^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$"))
                    {
                        LogLayer.UpdateResponse(400, "Invalid Base-64 Payload");
                        return BadRequest("Invalid Base-64 Payload");
                    }
                    else
                    {
                        req = JsonConvert.DeserializeObject<PMSRequest>(DigiCrypto.Decrypt(comreq.EncReqData));
                    }
                }
            }

            MainResponse response = new MainResponse();
            try
            {

                //req.OperationName = "DebitCardInquiry";
                if (req == null || string.IsNullOrEmpty(req.OperationName) || string.IsNullOrEmpty(req.RequestData))
                {
                    LogLayer.UpdateResponse(400, "Invalid Request format");
                    return BadRequest("Invalid Request format");
                }
                else
                {
                    _logger.Info($"\n*****************************************************************************************************************");
                    _logger.Info($"\nUnique Id: {newId} Fresh Request Received on ProcessRequest API for OperationName {req.OperationName} and JourneyId {req.JourneyId} and RequestData is below \n{req.RequestData}\n");
                    log_OperationName = req.OperationName;
                    log_JourneyId = req.JourneyId;

                    //Implementation of API Rate Limit based on different requests 29.12.2025
                    /*
                    string operation = req.OperationName;
                    string identity = SqlRateLimiter.ResolveRateLimitIdentity(req);

                    if (RateLimitRules.Rules.ContainsKey(operation))
                    {
                        var rule = RateLimitRules.Rules[operation];

                        string rateKey = $"HRMS:{identity}:{operation}";

                        bool isExceeded = SqlRateLimiter.IsRateLimitExceeded(
                            rateKey,
                            rule.limit,
                            rule.seconds,
                            ConfigurationManager.ConnectionStrings["RateLimitDB"].ConnectionString
                        );

                        if (isExceeded)
                        {
                            LogLayer.UpdateResponse(429, "Rate limit exceeded");

                            return Content(
                                (HttpStatusCode)429,
                                new
                                {
                                    ErrorCode = "429",
                                    ErrorMsg = "Too many requests. Please try again after some time."
                                }
                            );
                        }
                    }
                    */

                    #region APIs for HRMS App 
                    if (req.OperationName == "GetDummyReviewStatus")
                    {
                        response.EncRespData = HRMSAPIHelper.GetDummyReviewStatus(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetUserInfo")
                    {
                        response.EncRespData = HRMSAPIHelper.GetUserInfo(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPaySlip")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPayslip(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "LocateEmployee")
                    {
                        response.EncRespData = HRMSAPIHelper.LocateEmployee(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPensionSlip")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPensionSlip(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLeaveHistory")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLeaveHistory(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "LocateEmployeeDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.LocateEmployeeDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSOLIDList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetSOLIDList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "RegisterDevice")
                    {
                        response.EncRespData = HRMSAPIHelper.RegisterDevice(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "ValidateAdminDevice")
                    {
                        response.EncRespData = HRMSAPIHelper.ValidateAdminDevice(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "VerifyDeviceOtp")
                    {
                        response.EncRespData = HRMSAPIHelper.VerifyDeviceOtp(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHolidayHomeIdList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetHolidayHomeIdList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "HolidayRoomAvailability")
                    {
                        response.EncRespData = HRMSAPIHelper.HolidayRoomAvailability(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "PunchIn")
                    {
                        response.EncRespData = HRMSAPIHelper.PunchIn(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "PunchOut")
                    {
                        response.EncRespData = HRMSAPIHelper.PunchOut(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBlueCircular")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBlueCircular(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "UploadBlueCircular")
                    {
                        response.EncRespData = HRMSAPIHelper.UploadBlueCircular(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetDailyQuote")
                    {
                        response.EncRespData = HRMSAPIHelper.GetDailyQuote(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetNoticeBoardList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNoticeBoardList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetNoticeDataContent")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNoticeDataContent(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "VerifyUserForResetPin")
                    {
                        response.EncRespData = HRMSAPIHelper.VerifyUserForResetPin(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetUserLocationBySolId")
                    {
                        response.EncRespData = HRMSAPIHelper.GetUserLocationBySolId(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetITRegisterList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetITRegisterList(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetITRegister")
                    {
                        response.EncRespData = HRMSAPIHelper.GetITRegister(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetELearningMarksList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetELearningMarksList(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetELearningMarks")
                    {
                        response.EncRespData = HRMSAPIHelper.GetELearningMarks(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeQualifications")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeQualifications(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetGratuityNomination")
                    {
                        response.EncRespData = HRMSAPIHelper.GetGratuityNomination(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPensionNomination")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPensionNomination(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeDependentDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeDependentDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeAccountDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeAccountDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeePreqList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeePreqList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeePreq")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeePreq(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeSffDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeSffDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetRelationshipList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetRelationshipList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetDependentDefinition")
                    {
                        response.EncRespData = HRMSAPIHelper.GetDependentDefinition(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddMedicalDependent")
                    {
                        response.EncRespData = HRMSAPIHelper.AddMedicalDependent(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetNpsDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNpsDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPfNomination")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPfNomination(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPfStatusList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPfStatusList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPfStatus")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPfStatus(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLeaseView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLeaseView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetNocLoanRequestList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNocLoanRequestList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetNocLoanDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNocLoanDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddLoanOutsideNOCRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddLoanOutsideNOCRequest(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "CancelNocLoanOutside")
                    {
                        response.EncRespData = HRMSAPIHelper.CancelNocLoanOutside(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetImmovableNocRequestList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetImmovableNocRequestList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetImmovableNocView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetImmovableNocView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetImmovablePropertyListForSell")
                    {
                        response.EncRespData = HRMSAPIHelper.GetImmovablePropertyListForSell(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddImmovableNOCRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddImmovableNOCRequest(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetGuarantorNocList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetGuarantorNocList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetGuarantorNocView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetGuarantorNocView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddGuarantorNOCRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddGuarantorNOCRequest(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "CancelGuarantorNoc")
                    {
                        response.EncRespData = HRMSAPIHelper.CancelGuarantorNoc(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPassportNOCList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPassportNOCList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPassportNOCView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPassportNOCView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddPassportNOCRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddPassportNOCRequest(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "CancelPassportNOC")
                    {
                        response.EncRespData = HRMSAPIHelper.CancelPassportNOC(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetAttachment")
                    {
                        response.EncRespData = HRMSAPIHelper.GetAttachment(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMoveableNOCList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetMoveableNOCList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMoveableNOCView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetMoveableNOCView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddMoveableNOCRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddMoveableNOCRequest(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHigherStudyNOCList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetHigherStudyNOCList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHigherStudyNOCView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetHigherStudyNOCView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddHigherStudyNOCRequest")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddHigherStudyNOCRequest(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPPOList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetPPOList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPPOReport")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetPPOReport(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetOutsideEmploymentOfficerList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetOutsideEmploymentOfficerList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetOutsideEmploymentOfficerView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetOutsideEmploymentOfficerView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddOutsideEmploymentOfficer")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddOutsideEmploymentOfficer(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetWorkmanOutsideEmploymentList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetWorkmanOutsideEmploymentList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetWorkmanOutsideEmploymentView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetWorkmanOutsideEmploymentView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddWorkmanOutsideEmployment")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddWorkmanOutsideEmployment(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetGiftNOCList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetGiftNOCList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetGiftNOCView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetGiftNOCView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddGiftNOC")
                    {
                        response.EncRespData = HRMSAPIHelper.AddGiftNoc(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeAttendanceHistory")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeAttendanceHistory(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetForeignVisitNocList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetForeignVisitNocList(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetForeignVisitNocView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetForeignVisitNocView(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "AddForeignVisitNoc")
                    {
                        response.EncRespData = HRMSAPIHelper.AddForeignVisitNoc(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "CancelForeignVisitNoc")
                    {
                        response.EncRespData = HRMSAPIHelper.CancelForeignVisitNoc(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetXlatEffLov")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetXlatEffLov(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMobLovT1")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetMobLovT1(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMobLovT2")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetMobLovT2(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCountryLov")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetCountryLov(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetStateLov")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetStateLov(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeTourList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeTourList(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetEmployeeTourView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeTourView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddEmployeeTour")
                    {
                        response.EncRespData = HRMSAPIHelper.AddEmployeeTour(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTourApproverList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTourApproverList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "TourApprovalAction")
                    {
                        response.EncRespData = HRMSAPIHelper.TourApprovalAction(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCBlockDetails")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCBlockDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCEncashmentList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCEncashmentList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCEncashmentView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCEncashmentView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddLFCEncashment")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddLFCEncashment(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "CancelLFCEncashment")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.CancelLFCEncashment(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCJourneyList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCJourneyList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCJourneyView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCJourneyView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddLFCJourney")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddLFCJourney(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "CancelLFCJourney")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.CancelLFCJourney(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCHomeTown")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCHomeTown(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLFCCompetentAuthority")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLFCCompetentAuthority(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmergencyContactView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmergencyContactView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "UpdateEmergencyContact")
                    {
                        response.EncRespData = HRMSAPIHelper.UpdateEmergencyContact(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeBiodata")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmployeeBiodata(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLanguageKnown")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLanguageKnown(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetConductRiskList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetConductRiskList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetRiskIndicatorView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetRiskIndicatorView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSpouseDetailsView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetSpouseDetailsView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddSpouseDetails")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddSpouseDetails(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetQualificationList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetQualificationList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBoardUniversityList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetBoardUniversityList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmployeeBasicDetails")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetEmployeeBasicDetails(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "UpdateEmployeeBasicDetails")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.UpdateEmployeeBasicDetails(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHomeTownAttachmentList")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetHomeTownAttachmentList(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHomeTownView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetHomeTownView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddHomeTownUpdate")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.AddHomeTownUpdate(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPersonalInformationView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetPersonalInformationView(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSalaryChange")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetSalaryChange(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLeaveBalance")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetLeaveBalance(
                                req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLeavePinList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLeavePinList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPerqUndertakingList")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessPerqUndertaking(req, newId, TrackingId, false);
                    }
                    else if (req.OperationName == "AddPerqUndertaking")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessPerqUndertaking(req, newId, TrackingId, true);
                    }
                    else if (req.OperationName == "GetNewspaperUndertakingList" || req.OperationName == "GetNewspaperUndertakingDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetNewspaperUndertaking(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetCreditCardList" || req.OperationName == "GetCreditCardView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessCreditCardRequest(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetGroupPlanList" || req.OperationName == "GetGroupTermPlanView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetGroupPlanDetails(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetCapacityBuildingList" || req.OperationName == "GetCapacityBuildingView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessCapacityBuilding(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetFuelReimbursementList" || req.OperationName == "GetFuelReimbursementView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessFuelRequest(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetAntenatalCheckupList" || req.OperationName == "GetAntenatalCheckupView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessAntenatalRequest(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetCleansingAllowanceList" || req.OperationName == "GetCleansingAllowanceView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessCleansingAllowance(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetEntertainmentList" || req.OperationName == "GetEntertainmentView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessEntertainmentRequest(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetStationeryList" || req.OperationName == "GetStationeryView")
                    {
                        response.EncRespData = HRMSAPIHelper.ProcessStationeryRequest(req, newId, TrackingId, req.OperationName);
                    }
                    else if (req.OperationName == "GetHealthCheckupList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetHealthCheckupList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHealthCheckupView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetHealthCheckupView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTelephoneList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTelephoneList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTelephoneView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTelephoneView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBusinessAttireList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBusinessAttireList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBusinessAttireView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBusinessAttireView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetElectricityList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetElectricityList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetElectricityView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetElectricityView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetScholarshipList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetScholarshipList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetScholarshipView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetScholarshipView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMedicalAidView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetMedicalAidView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTopUpList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTopUpList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTopUpView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTopUpView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetChildCareList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetChildCareList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetChildCareView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetChildCareView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCrecheList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCrecheList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCrecheView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCrecheView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBriefcaseList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBriefcaseList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBriefcaseView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBriefcaseView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCreditCardAddress")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCreditCardAddress(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddCreditCardRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddCreditCardRequest(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCreditCardVariantList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCreditCardVariantList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetAddressTypeList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetAddressTypeList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetFlatRequestList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetFlatRequestList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetFlatRequestView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetFlatRequestView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddFlatRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddFlatRequest(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetFlatLocationList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetFlatLocationList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetFlatLocationNameList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetFlatLocationNameList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCreditCardDefaultValue")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCreditCardDefaultValue(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "ApplyLeave")
                    {
                        response.EncRespData = HRMSAPIHelper.ApplyLeave(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetAbsenceReasonList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetAbsenceReasonList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLeaveApproverList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLeaveApproverList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "LeaveApproverAction")
                    {
                        response.EncRespData = HRMSAPIHelper.LeaveApproverAction(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSpanDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetSpanDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetMedicalInsuranceView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetMedicalInsuranceView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPAFView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPAFView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetDematAccountView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetDematAccountView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetComplianceMonitoringList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetComplianceMonitoringList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetComplianceMonitoringView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetComplianceMonitoringView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPLEncashList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPLEncashList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPLEncashView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPLEncashView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddEmotionalState")
                    {
                        response.EncRespData = HRMSAPIHelper.AddEmotionalState(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetEmotionalStateView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetEmotionalStateView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetAwardView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetAwardView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSportsSkillsView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetSportsSkillsView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetInventoryView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetInventoryView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetGBPAView")
                    {
                        response.EncRespData =
                            HRMSAPIHelper.GetGBPAView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetUnionView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetUnionView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTDSCalculationList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTDSCalculationList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetTDSCalculationView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetTDSCalculationView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetRelativeInBankView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetRelativeInBankView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPLIView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPLIView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetPhysicalHandicapView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetPhysicalHandicapView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetJagritiView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetJagritiView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSabbaticalList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetSabbaticalList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSabbaticalView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetSabbaticalView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "AddCyberDrishtiRequest")
                    {
                        response.EncRespData = HRMSAPIHelper.AddCyberDrishtiRequest(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCyberDrishtiList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCyberDrishtiList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCyberDrishtiView")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCyberDrishtiView(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCyberIncidentTypeList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCyberIncidentTypeList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCyberIncidentSubTypeList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCyberIncidentSubTypeList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCircularMetadataDateWise")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCircularMetadataDateWise(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetCircularContent")
                    {
                        response.EncRespData = HRMSAPIHelper.GetCircularContent(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetLocationHoliday")
                    {
                        response.EncRespData = HRMSAPIHelper.GetLocationHoliday(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetBranchLocationDetails")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBranchLocationDetails(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "DeleteDeviceRegistration")
                    {
                        response.EncRespData = HRMSAPIHelper.DeleteDeviceRegistration(req, req.JourneyId, newId, TrackingId);
                    }

                    else if (req.OperationName == "GetBlueCircularList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetBlueCircularList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetAppVersion")
                    {
                        response.EncRespData = HRMSAPIHelper.GetAppVersion(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetDeviceRegistrationList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetDeviceRegistrationList(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "ValidateRegisteredDevice")
                    {
                        response.EncRespData = HRMSAPIHelper.ValidateRegisteredDevice(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "MakeAdmin")
                    {
                        response.EncRespData = HRMSAPIHelper.MakeAdmin(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "UpdateAppVersion")
                    {
                        response.EncRespData = HRMSAPIHelper.UpdateAppVersion(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "RemoveAdmin")
                    {
                        response.EncRespData = HRMSAPIHelper.RemoveAdmin(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetSolMaster")
                    {
                        response.EncRespData = HRMSAPIHelper.GetSolMaster(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "InsertSolMaster")
                    {
                        response.EncRespData = HRMSAPIHelper.InsertSolMaster(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetHitByRequestId")
                    {
                        response.EncRespData = Platformbusiness.GetHitByRequestId(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "UpdateSolMasterComprehensive")
                    {
                        response.EncRespData = HRMSAPIHelper.UpdateSolMasterComprehensive(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "ToggleSolUpdate")
                    {
                        response.EncRespData = HRMSAPIHelper.ToggleSolUpdate(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "ApplyLeaveV1")
                    {
                        response.EncRespData = HRMSAPIHelper.ApplyLeaveV1(req, req.JourneyId, newId, TrackingId);
                    }
                    else if (req.OperationName == "GetForeignVisitList")
                    {
                        response.EncRespData = HRMSAPIHelper.GetForeignVisitList(req, req.JourneyId, newId, TrackingId);
                    }

                    #endregion

                    else
                    {
                        response.EncRespData = "Invalid Operation Name";
                    }
                }
                return Ok(response);
            }

            catch (Exception ex)
            {

                // Log the error
                _logger.Error($"\nUniqueId {newId}: Error Received at ProcessRequest API as {ex.Message}\n");
                _logger.Info($"\n*****************************************************************************************************************");

                // Prepare the error response for the client
                Entitie.Common.PMSReponse mainresponse = new Entitie.Common.PMSReponse();

                mainresponse.Status = "Exception";
                mainresponse.ResponseData = JsonConvert.SerializeObject(new { Message = $"Some Error Occurred. Please contact PNB Team. | {ex.Message}" });
                mainresponse.TrackingId = TrackingId;

                response.EncRespData = DigiCrypto.Encrypt(JsonConvert.SerializeObject(mainresponse));
                LogLayer.UpdateResponse(500, JsonConvert.SerializeObject(mainresponse));

                // Send the error details in an email
                bool emailSent = ErrorHandler.SendErrorEmail(newId, ex.Message, ex.StackTrace, log_OperationName, log_JourneyId);

                // Return the error response
                return Ok(response);
            }


        }
    }
}

