using DBPAPI.Crypto;
using DBPAPI.Data;
using DBPAPI.Entitie.Common;
using java.time;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using static System.Net.Mime.MediaTypeNames;
using NLog;

namespace DBPAPI.Business
{



    public class HRMSApiClient
    {
        Logger _logger = LogManager.GetLogger("HRMSAPI");
        private readonly HttpClient _httpClient;

        public HRMSApiClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };
            _httpClient = new HttpClient(handler);
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", ConfigurationManager.AppSettings["HRMSAPIBasicCreds"].ToString());// "UE5CX01PQl9QT1JUQUw6QWJjQDEyMzQ=");
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /*private string PostEncrypted(string url, string plainJson)
        {
            string encrypted = HRMSAesEncryptionService.Encrypt(plainJson);
            var requestPayload = new JObject { ["request"] = encrypted };
            string body = requestPayload.ToString(Formatting.None);

            var content = new StringContent(body, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _httpClient.PostAsync(url, content).Result;
            string jsonResponse = response.Content.ReadAsStringAsync().Result;

            try
            {
                var obj = JObject.Parse(jsonResponse);
                if (obj.TryGetValue("encresponse", out JToken encResp))
                {
                    string encData = encResp.ToString();
                    return HRMSAesEncryptionService.Decrypt(encData);
                }
            }
            catch
            {
                // If not encrypted or invalid JSON, return as-is
            }

            return jsonResponse;
        }

        private string GetEncrypted(string url)
        {

            HttpResponseMessage response = _httpClient.GetAsync(url).Result;
            string jsonResponse = response.Content.ReadAsStringAsync().Result;
            // string abc= HRMSAesEncryptionService.Decrypt(jsonResponse);
            try
            {
                var obj = JObject.Parse(jsonResponse);
                if (obj.TryGetValue("encresponse", out JToken encResp))
                {
                    string encData = encResp.ToString();
                    return HRMSAesEncryptionService.Decrypt(encData);
                }
            }
            catch
            {
                // If not encrypted or invalid JSON, return as-is
            }

            return jsonResponse;
        }*/

        private string PostEncrypted(string url, string plainJson)
        {
            try
            {
                _logger.Info($"POST URL : {url}");
                _logger.Info($"POST Plain Request : {plainJson}");

                string encrypted = HRMSAesEncryptionService.Encrypt(plainJson);

                _logger.Info($"POST Encrypted Request : {encrypted}");

                var requestPayload = new JObject { ["request"] = encrypted };
                string body = requestPayload.ToString(Formatting.None);

                var content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response = _httpClient.PostAsync(url, content).Result;
                string jsonResponse = response.Content.ReadAsStringAsync().Result;

                _logger.Info($"POST Encrypted Response : {jsonResponse}");

                try
                {
                    var obj = JObject.Parse(jsonResponse);

                    if (obj.TryGetValue("encresponse", out JToken encResp))
                    {
                        string encData = encResp.ToString();

                        string decrypted = HRMSAesEncryptionService.Decrypt(encData);

                        string printResp = string.IsNullOrEmpty(decrypted) ? string.Empty : (decrypted.Length > 500 ? decrypted.Substring(0, 500) : decrypted);
                        _logger.Info($"POST Decrypted Response : {printResp}");

                        return decrypted;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "POST Response Decryption Failed");
                }

                return jsonResponse;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "POST API Call Failed");
                throw;
            }
        }

        private string GetEncrypted(string url)
        {
            try
            {
                _logger.Info($"GET URL : {url}");

                HttpResponseMessage response = _httpClient.GetAsync(url).Result;
                string jsonResponse = response.Content.ReadAsStringAsync().Result;

                _logger.Info($"GET Encrypted Response : {jsonResponse}");

                try
                {
                    var obj = JObject.Parse(jsonResponse);

                    if (obj.TryGetValue("encresponse", out JToken encResp))
                    {
                        string encData = encResp.ToString();

                        string decrypted = HRMSAesEncryptionService.Decrypt(encData);

                        string printResp = string.IsNullOrEmpty(decrypted) ? string.Empty : (decrypted.Length > 500 ? decrypted.Substring(0, 500) : decrypted);
                        _logger.Info($"POST Decrypted Response : {printResp}");

                        return decrypted;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "GET Response Decryption Failed");
                }

                return jsonResponse;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "GET API Call Failed");
                throw;
            }
        }


        public string GetUserInfo(string empId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "GETUser.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId });
            return PostEncrypted(url, req);
        }

        public string GetPayslip(string empId, string year, string month)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_PAYSLIP.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId, Year = year, Month = month });
            return PostEncrypted(url, req);
        }

        public string LocateEmployee(string empId, string name, string deptId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_GET_LOCATE_EMPLOYEE.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId, NAME = name, DEPTID = deptId });
            return PostEncrypted(url, req);
        }

        public string GetPensionSlip(string empId, string year, string month)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_PENSION_SLIP.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId, Year = year, Month = month });
            return PostEncrypted(url, req);
        }

        public string GetLeaveHistory(string empId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_LEAVE_HISTORY.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId });
            return PostEncrypted(url, req);
        }



        public string GetSOLIDList(string deptId, string descr)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_DEPTID_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { DEPTID = $"%{deptId}%", DESCR = $"%{descr}%" });
            return PostEncrypted(url, req);
        }


        public string LocateEmployeeDetails(string empId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_LOCATE_EMPLOYEE_DETAILS.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = empId });
            return PostEncrypted(url, req);
        }

        public string GetHolidayHomeIdList()
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "GET_HOLIDAY_ID_LIST.v1/";
            return GetEncrypted(url);
        }

        public string GetHolidayRoomAvailability(string _HolidayHomeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "GET_ROOM_HOLIDAY_HOME.v1/";
            string req = JsonConvert.SerializeObject(new { HolidayHomeID = _HolidayHomeId });
            return PostEncrypted(url, req);
        }
        public string GetNoticeBoardList()
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_GET_NOTICE_BOARD.v1/";
            return GetEncrypted(url);
        }


        public string GetNoticeDataContent(string _SOL, string _Section, string _Upload_Date, string _SEQ_NUM)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString() + "PNB_FILE_NOTICE_BOARD.v1/";
            var payload = new JObject
            {
                ["SOL"] = _SOL,
                ["Section"] = _Section,
                ["Upload_Date"] = _Upload_Date,
                ["SEQ_NUM"] = _SEQ_NUM
            };

            string req = payload.ToString();

            return PostEncrypted(url, req);
        }

        public string GetITRegisterList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_IT_REGISTER_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetITRegister(string employeeId, string prdId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                + "PNB_IT_REGISTER.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["PRD_ID"] = prdId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetELearningMarksList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                + "PNB_ELEARNING_MARKS_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetELearningMarks(string employeeId, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                + "PNB_ELEARNING_MARKS.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["YEAR"] = year
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetEmployeeQualifications(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_Qualification_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req); // API is with encryption
        }

        public string GetGratuityNomination(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_GRATUITY_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req); // API is without encryption
        }

        public string GetPensionNomination(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_PENSION_NOMINATION.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req); // API is without encryption
        }


        // 1. Dependent Details
        public string GetEmployeeDependentDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_DEPENDENT_DETAILS.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req); // No encryption
        }

        // 2. Account Details
        public string GetEmployeeAccountDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_account_Details.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 3. Employee PREQ List
        public string GetEmployeePreqList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_EMP_PREQ_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 4. Employee PREQ
        public string GetEmployeePreq(string employeeId, string budgetPeriod)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_EMP_PREQ.v1/";
            //string req = JsonConvert.SerializeObject(new
            //{
            //    EMPLOYEE_ID = employeeId,
            //    Budget_Period = budgetPeriod
            //});



            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Budget_Period"] = budgetPeriod
            };
            return PostEncrypted(url, payload.ToString());
        }

        // 5. SFF Details
        public string GetEmployeeSffDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_SFF_DETAILS.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 1. Relationship List (GET)
        public string GetRelationshipList()
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_relationship.v1/";
            return GetEncrypted(url); // GET without encryption
        }

        // 2. Dependent Definition
        public string GetDependentDefinition(string relationship)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_Dependent_definition_list.v1/";
            string req = JsonConvert.SerializeObject(new { Relationship = relationship });
            return PostEncrypted(url, req);
        }

        // 3. Add Medical Dependent
        public string AddMedicalDependent(dynamic data)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_Medical_insurance_ADDITION.v1";
            string req = JsonConvert.SerializeObject(data);
            return PostEncrypted(url, req);
        }

        // 1. NPS Details
        public string GetNpsDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NPS_DETAILS.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 2. PF Nomination
        public string GetPfNomination(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_PF_NOMINATION.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 3. PF Status List
        public string GetPfStatusList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_PF_STATUS_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 4. PF Status
        public string GetPfStatus(string employeeId, string year, string month)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_PF_STATUS.v1/";
            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId,
                YEAR = year,
                MONTH = month
            });
            return PostEncrypted(url, req);
        }

        // 5. Lease View
        public string GetLeaseView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LEASE_VIEW.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        public string GetNocLoanRequestList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_LOAN_OUTSIDE_VIEW.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        public string GetNocLoanDetails(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_LOAN_OUTSIDE_VIEW1.v1/";
            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId,
                REQUEST_ID = requestId,
                Application_Date = applicationDate
            });

            return PostEncrypted(url, req);
        }

        public string AddLoanOutsideNOCRequest(
    string employeeId,
    string loanAmount,
    string loanType,
    string loanPeriodMonths,
    string rateOfInterest,
    string emiAmount,
    string institutionName,
    string reason,
    string declaration,
    string anyOtherLoanFromPNB,
    JArray pnbLoanDetails)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_LOAN_OUTSIDE_ADD.v1/";

            JObject payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Loan Amount"] = loanAmount,
                ["Type of Loan"] = loanType,
                ["Period of loan (In Months)"] = loanPeriodMonths,
                ["Rate of Interest"] = rateOfInterest,
                ["EMI Amount"] = emiAmount,
                ["Institution Name"] = institutionName,
                ["Reasons for taking loan from other institute"] = reason,
                ["Declartion"] = declaration,
                ["Any other loan availed from PNB"] = anyOtherLoanFromPNB
            };

            // Send array ONLY if flag = Y
            if (anyOtherLoanFromPNB == "Y" && pnbLoanDetails != null)
            {
                payload["PNB Loan Details"] = pnbLoanDetails;
            }

            return PostEncrypted(url, payload.ToString());
        }

        public string CancelNocLoanOutside(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_LOAN_OUTSIDE_CANCEL.v1/";

            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId,
                REQUEST_ID = requestId,
                Application_Date = applicationDate
            });

            return PostEncrypted(url, req);
        }

        // 1. List of Requests
        public string GetImmovableNocRequestList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_IMMOVEABLE_NOC.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 2. View Request
        public string GetImmovableNocView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_IMMOVABLE_VIEW.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }


        // 3. Property List for Sell
        public string GetImmovablePropertyListForSell(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_IMMOVABLE_PROPERTY_LIST_SE.v1/";

            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 4. Add NOC Request
        public string AddImmovableNOCRequest(string requestJson)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_IMMOVABLE_ADD.v1/";

            JObject payload = JObject.Parse(requestJson);

            return PostEncrypted(url, payload.ToString());
        }


        // 1. List of Requests
        public string GetGuarantorNocList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_Guarantor_LIST.v1/";

            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 2. View Request
        public string GetGuarantorNocView(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_Guarantor_ViEW.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId },
        { "Application Date", applicationDate }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }

        // 3. Add Request
        public string AddGuarantorNOCRequest(
    string employeeId,
    string borrowerName,
    string relationship,
    string loanType,
    string amount,
    string otherLoanDesc,
    string emiAmount,
    string loanPeriodMonths,
    string rateOfInterest,
    string bankName,
    string reasonToBeGuarantor,
    string loanAvailedFromPNB,
    JArray loanDetails)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_GUARANTOR_ADD.v1/";

            JObject payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Name of Borrower"] = borrowerName,
                ["Relationship to Employee"] = relationship,
                ["Type of Loan"] = loanType,
                ["Amount"] = amount,
                ["Other loan description"] = otherLoanDesc,
                ["EMI Amount"] = emiAmount,
                ["Period of loan (Months)"] = loanPeriodMonths,
                ["Rate of Interest"] = rateOfInterest,
                ["Bank/ Financial Institute Name"] = bankName,
                ["Reason to be Guarantor"] = reasonToBeGuarantor,
                ["Loan availed by staff member by our Bank"] = loanAvailedFromPNB
            };

            // Send loan details ONLY if flag = Y
            if (loanAvailedFromPNB == "Y" && loanDetails != null)
            {
                payload["loan details"] = loanDetails;
            }

            return PostEncrypted(url, payload.ToString());
        }


        // 4. Cancel Request
        public string CancelGuarantorNoc(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_GUARANTOR_CANCEL.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId },
        { "Application Date", applicationDate }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }

        public string GetPassportNOCList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_PASSPORT_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        public string GetPassportNOCView(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_PASSPORT_VIEW.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId },
        { "Application Date", applicationDate }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }


        public string AddPassportNOCRequest(
    string employeeId,
    string requestType,
    string attachmentFileName,
    string attachmentFileBase64,
    JArray dependentDetails)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_PASSPORT_ADD.v1/";

            JObject payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request Type"] = requestType,
                ["Attachment File name"] = attachmentFileName,
                ["Attachment File"] = attachmentFileBase64
            };

            // Send Dependent details only if provided
            if (dependentDetails != null && dependentDetails.Count > 0)
            {
                payload["Dependent deatils"] = dependentDetails;
            }

            return PostEncrypted(url, payload.ToString());
        }


        public string CancelPassportNOC(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_PASSPORT_CANCEL.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId },
        { "Application Date", applicationDate }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }

        public string GetAttachment(string attachmentRef, string systemFileName, string recordName)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_attachment_API.v1/";

            var payload = new Dictionary<string, object>
    {
        { "Attachment Reference", attachmentRef },
        { "Attachment System File Name", systemFileName },
        { "Record Name", recordName }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req); // API is with encryption
        }

        public string GetMoveableNOCList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_MOVEABLE_LIST.v1/";

            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        public string GetMoveableNOCView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_MOVEABLE_VIEW.v1/";

            var payload = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request ID", requestId }
    };

            string req = JsonConvert.SerializeObject(payload);
            return PostEncrypted(url, req);
        }

        public string AddMoveableNOCRequest(string jsonBody)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_MOVEABLE_ADD.v1/";

            return PostEncrypted(url, jsonBody);
        }

        public string GetHigherStudyNOCList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "pnb_higher_study_NOC_list.v1/";

            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId
            });

            return PostEncrypted(url, req);
        }

        public string GetHigherStudyNOCView(string employeeId, string requestId, string applicationDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_HIGHER_STUDY_VIEW.v1/";

            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId,
                REQUEST_ID = requestId,
                Application_Date = applicationDate
            });

            return PostEncrypted(url, req);
        }

        public string AddHigherStudyNOCRequest(
    string employeeId,
    string courseBeginDate,
    string courseEndDate,
    string qualificationCode,
    string boardUniversityInstitution,
    string collegeName)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_HIGHER_STUDY.v1/";

            JObject payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Course_Begin_Date"] = courseBeginDate,
                ["Course_End_Date"] = courseEndDate,
                ["Qualification_Code"] = qualificationCode,
                ["Board_University_Institution"] = boardUniversityInstitution,
                ["College_Name"] = collegeName
            };

            return PostEncrypted(url, payload.ToString());
        }


        public string GetPPOList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PPO_LIST.v1/";

            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId
            });

            return PostEncrypted(url, req); // Encrypted API call
        }
        public string GetPPOReport(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PPO_REPORT.v1/";

            var reqObj = new Dictionary<string, object>
    {
        { "EMPLOYEE_ID", employeeId },
        { "Request Id", requestId }
    };

            string req = JsonConvert.SerializeObject(reqObj);

            return PostEncrypted(url, req); // Encrypted API call
        }

        #region Officer - Outside Employment

        public string GetOutsideEmploymentOfficerList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_OUTSIDE_EMPLOYMENT_OFR_LIS.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetOfficerOutsideEmploymentView(string employeeId, string submissionDate, string calendarYear, string sno)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_OUTSIDE_EMPLOYEMET_VIE.v1/";

            var requestObj = new Dictionary<string, object>();
            requestObj.Add("EMPLOYEE_ID", employeeId);
            requestObj.Add("Date of submission", submissionDate);
            requestObj.Add("Calendar Year", calendarYear);
            requestObj.Add("S No.", sno);

            string req = JsonConvert.SerializeObject(requestObj);

            return PostEncrypted(url, req);
        }
        public string GetOutsideEmploymentOfficerView(
    string employeeId,
    string submissionDate,
    string calendarYear,
    string sNo)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_OUTSIDE_EMPLOYEMET_VIE.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Date of submission"] = submissionDate,
                ["Calendar Year"] = calendarYear,
                ["S No."] = sNo
            };

            return PostEncrypted(url, payload.ToString());
        }


        public string AddOutsideEmploymentOfficer(
    string employeeId,
    string nocType,
    string deputation,
    string postApplied,
    string organisation,
    string lastDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_EMPLOYMENT_ADD_OFR.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["NOC for appearing in Exam/Interview"] = nocType,
                ["whether post applied is on deputation"] = deputation,
                ["Post Applied For"] = postApplied,
                ["Organisation in which the application is to be made"] = organisation,
                ["Last date for applying for the said Post"] = lastDate
            };

            return PostEncrypted(url, payload.ToString());
        }

        #endregion

        #region Workman - Outside Employment

        public string GetWorkmanOutsideEmploymentList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_OUTSIDE_EMPLO_WRK_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetWorkmanOutsideEmploymentView(string employeeId, string submissionDate, string calendarYear, string sno)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_OUTSIDE_EMPL_WRK_VIEW.v1/";

            var requestObj = new Dictionary<string, object>();
            requestObj.Add("EMPLOYEE_ID", employeeId);
            requestObj.Add("Date of submission", submissionDate);
            requestObj.Add("Calendar Year", calendarYear);
            requestObj.Add("S No.", sno);

            string req = JsonConvert.SerializeObject(requestObj);

            return PostEncrypted(url, req);
        }


        public string AddWorkmanOutsideEmployment(
      string employeeId,
      string nocType,
      string deputation,
      string postApplied,
      string organisation,
      string lastDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_EMPLY_WRK_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["NOC for appearing in Exam/Interview"] = nocType,
                ["whether post applied is on deputation"] = deputation,
                ["Post Applied For"] = postApplied,
                ["Organisation in which the application is to be made"] = organisation,
                ["Last date for applying for the said Post"] = lastDate
            };

            return PostEncrypted(url, payload.ToString());
        }

        #endregion


        #region Gift NOC APIs

        public string GetGiftNOCList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_GIFT_LIST.v1/";

            var reqObj = new Dictionary<string, object>();
            reqObj.Add("EMPLOYEE_ID", employeeId);

            string req = JsonConvert.SerializeObject(reqObj);
            return PostEncrypted(url, req);
        }

        public string GetGiftNOCView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_GIFT_VIEW.v1/";

            var reqObj = new Dictionary<string, object>();
            reqObj.Add("EMPLOYEE_ID", employeeId);
            reqObj.Add("Request ID", requestId);

            string req = JsonConvert.SerializeObject(reqObj);
            return PostEncrypted(url, req);
        }

        public string AddGiftNOC(dynamic data)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_NOC_GIFT_ADD.v1/";

            return PostEncrypted(url, JsonConvert.SerializeObject(data));
        }

        #endregion

        private readonly string _baseUrl =
        ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"];

        // 1️⃣ LIST
        public string GetForeignVisitNocList(string employeeId)
        {
            string url = _baseUrl + "PNB_NOC_Foreign_VISIT_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        // 2️⃣ VIEW
        public string GetForeignVisitNocView(
            string employeeId,
            string requestId,
            string applicationDate)
        {
            string url = _baseUrl + "PNB_NOC_FRGN_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Application Date"] = applicationDate
            };


            return PostEncrypted(url, payload.ToString());
        }

        // 3️⃣ ADD
        public string AddForeignVisitNoc(object requestPayload)
        {
            string url = _baseUrl + "PNB_NOC_FRGN_ADD.v1/";
            return PostEncrypted(url, JsonConvert.SerializeObject(requestPayload));
        }

        // 4️⃣ CANCEL
        public string CancelForeignVisitNoc(
            string employeeId,
            string requestId,
            string applicationDate)
        {
            string url = _baseUrl + "PNB_FRGN_VISIT_CANCEL.v1/";

            //string req = JsonConvert.SerializeObject(new
            //{
            //    EMPLOYEE_ID = employeeId,
            //    Request_ID = requestId,
            //    Application_Date = applicationDate
            //});
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Application Date"] = applicationDate
            };


            return PostEncrypted(url, payload.ToString());
        }

        private static dynamic ParseRequestData(string requestData)
        {
            return JsonConvert.DeserializeObject<dynamic>(requestData);
        }

        public string GetEmployeeTourList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TOUR_LIST.v1/";
            string req = JsonConvert.SerializeObject(new
            {
                EMPLOYEE_ID = employeeId
            });

            return PostEncrypted(url, req);
        }
        public string GetEmployeeTourView(string employeeId, string beginDate, string endDate, string seqNum)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TOUR_VIEW.v1/";
            //string req = JsonConvert.SerializeObject(new
            //{
            //    EMPLOYEE_ID = employeeId,
            //    Begin Date = beginDate,
            //    End Date = endDate,
            //    Seq num = seqNum
            //});

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Begin Date"] = beginDate,
                ["End Date"] = endDate,
                ["Seq num"] = seqNum,
            };


            return PostEncrypted(url, payload.ToString());
        }
        public string AddEmployeeTour(object requestData)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NOC_TOUR_ADD.v1/";

            string req = JsonConvert.SerializeObject(requestData);
            return PostEncrypted(url, req);
        }
        public string GetTourApproverList(string approverId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TOUR_APPROVER_LIST.v1/";

            string req = JsonConvert.SerializeObject(new
            {
                Approver_ID = approverId
            });

            return PostEncrypted(url, req);
        }
        public string TourApprovalAction(object requestData)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TOUR_APPROVED.v1/";

            string req = JsonConvert.SerializeObject(requestData);
            return PostEncrypted(url, req);
        }
        public string GetLFCBlockDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_BLOCK_DEATILS.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }

        public string GetLFCEncashmentList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_ENCASMENT_LIST.v1/";
            string req = JsonConvert.SerializeObject(new { EMPLOYEE_ID = employeeId });
            return PostEncrypted(url, req);
        }


        public string GetLFCEncashmentView(string employeeId, string applicationId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_ENCASHMENT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = applicationId
            };
            return PostEncrypted(url, payload.ToString());
        }
        public string AddLFCEncashment(object requestData)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_ENCASH_ADD.v1/";
            string req = JsonConvert.SerializeObject(requestData);
            return PostEncrypted(url, req);
        }
        public string CancelLFCEncashment(string employeeId, string applicationId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_ENCASH_CANCEL.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = applicationId
            };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetLFCJourneyList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLFCJourneyView(string employeeId, string applicationId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = applicationId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string AddLFCJourney(JObject payload)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_ADD.v1/";

            // payload already contains keys with spaces
            return PostEncrypted(url, payload.ToString());
        }
        public string AddLFCJourney1(
            string employeeId,
            string purposeOfVisit,
            string destination,
            string modeOfTravel,
            string claimingFor,
            string journeyFromDate,
            string journeyToDate,
            string spanBlockPeriod,
            string plEncashDays,
            string advanceRequired,
            string advanceAmount,
            string approvedAdvanceAmount,
            string competentAuthorityId,
            JArray familyDetails
        )
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Purpose of Visit"] = purposeOfVisit,
                ["Destination"] = destination,
                ["Mode Of Travel"] = modeOfTravel,
                ["Claiming For"] = claimingFor,
                ["Journey From Date"] = journeyFromDate,
                ["Journey To Date"] = journeyToDate,
                ["Span / Block Period"] = spanBlockPeriod,
                ["No of Days of Encashment of PL"] = plEncashDays,
                ["Advance Required"] = advanceRequired,
                ["Advance Amount"] = advanceAmount,
                ["Approved Advance Amount"] = approvedAdvanceAmount,
                ["Employee Id of Competent Authority"] = competentAuthorityId,
                ["Declartion"] = "Y",
                ["Family deatils"] = familyDetails
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string CancelLFCJourney(string employeeId, string applicationId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_CANCEL.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = applicationId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLFCHomeTown(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_HOME_TOWN.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLFCCompetentAuthority(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_LFC_JOURNEY_COMPENET_AUTH.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        #region Emergency Contact APIs – Client Layer

        public string GetEmergencyContactView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_EMERGENCY_CONTACT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string UpdateEmergencyContact(JObject payload)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"].ToString()
                         + "PNB_EMERGENCY_CONTACT_UPDATE.v1/";

            // payload contains space & slash keys → JObject mandatory
            return PostEncrypted(url, payload.ToString());
        }

        #endregion
        public string GetEmployeeBiodata(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_BIODATA.v1/";

            JObject payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetLanguageKnown(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LANGUAGE_KNOWN.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetConductRiskList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CONDUCT_RISK_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetRiskIndicatorView(string employeeId, string year, string description)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_RISK_INDICATOR_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Year"] = year,
                ["Description"] = description
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetSpouseDetailsView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SPOUSE_DETAILS_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string AddSpouseDetails(
    string employeeId,
    string spouseEmployed,
    string others,
    string workingInOtherOrg,
    string workingInPNB,
    string organisationType,
    string emplidOfSpouse,
    string details)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SPOUSE_DETAILS_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Spouse Employed"] = spouseEmployed,
                ["Others"] = others,
                ["Working in Other Organisation"] = workingInOtherOrg,
                ["Working in PNB"] = workingInPNB,
                ["Organisation Type"] = organisationType,
                ["Emplid of Spouse"] = emplidOfSpouse,
                ["Details"] = details
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetEmployeeBasicDetails(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_EMPLOYEE_BASIC_DETAILS.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string UpdateEmployeeBasicDetails(
    string employeeId,
    string foodHabits,
    string bloodGroup,
    string mobileNo,
    string emailPersonal,
    string emailCorporate,
    string address1,
    string address2,
    string address3,
    string district,
    string city,
    string state,
    string postal,
    string emergencyName,
    string emergencyNumber,
    string emergencyRelation)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_EMPLOYEE_BASIC_DETAILS_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Food Habits"] = foodHabits,
                ["Blood Group"] = bloodGroup,
                ["Mobile No."] = mobileNo,
                ["Email Address Personal"] = emailPersonal,
                ["Email Address Corporate"] = emailCorporate,
                ["Address 1:"] = address1,
                ["Address 2:"] = address2,
                ["Address 3:"] = address3,
                ["District"] = district,
                ["City"] = city,
                ["State"] = state,
                ["POSTAL"] = postal,
                ["Emergency Contact Name"] = emergencyName,
                ["Emergency Contact Number"] = emergencyNumber,
                ["Relationship to Emergency Contact"] = emergencyRelation
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetHomeTownAttachmentList(string homeUpdateReason, string effectiveDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_HOME_TOW_ATTACHMENT_LIST.v1/";

            var payload = new JObject
            {
                ["Home Update Reason"] = homeUpdateReason,
                ["effective date"] = effectiveDate
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetHomeTownView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_HOEMTOWN_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string AddHomeTownUpdate(
    string employeeId,
    string effectiveDate,
    string homeTown,
    string remarks,
    string homeUpdateReason,
    JArray attachmentDetails)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_HOMETOWN_UPDATE_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Effective Date"] = effectiveDate,
                ["Home Town"] = homeTown,
                ["Remarks"] = remarks,
                ["Home Update Reason"] = homeUpdateReason,
                ["Attachment Details"] = attachmentDetails
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetPersonalInformationView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_personal_Information_View.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetSalaryChange(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SALARY_CHNAGE.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLeaveBalance(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LEAVE_BALANCE.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLeavePinList()
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PIN_LEAVE_PIN.v1/";

            return GetEncrypted(url);
        }
        // Method 1: VIEW (List)
        public string GetPerqUndertakingList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PERQ_UNDERTAKING_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method 2: ADD
        public string AddPerqUndertaking(string employeeId, string accommodation, string decl1, string decl2)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PERQ_UNDERTAKING_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Furnished/Unfurnished Accommodation"] = accommodation,
                ["Declation 1"] = decl1,
                ["Declation 2"] = decl2
            };

            return PostEncrypted(url, payload.ToString());
        }
        // Method for LIST
        public string GetNewspaperUndertakingList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NEWSPAPER_UNDERTAKING_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };
            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetNewspaperUndertakingDetails(string employeeId, string requestId, string period)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_NEWSPAPER_undertaking.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Period"] = period
            };
            return PostEncrypted(url, payload.ToString());
        }
        // Method for LIST
        public string GetCreditCardList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Credit_card_list.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetCreditCardView(string employeeId, string requestDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Credit_card_view.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request date"] = requestDate
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method 1: LIST
        public string GetGroupPlanList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_GROUP_PLAN_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method 2: VIEW
        public string GetGroupTermPlanView(string employeeId, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_GROUP_TERM_PLAN_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Year"] = year
            };

            return PostEncrypted(url, payload.ToString());
        }
        // Method for LIST
        public string GetCapacityBuildingList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CAPACITY_BUILDING_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetCapacityBuildingView(string employeeId, string appId, string appDate, string courseId, string courseName)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CAPACITY_BULIDING_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = appId,
                ["Application Date"] = appDate,
                ["Course ID"] = courseId,
                ["Course Name"] = courseName
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for LIST
        public string GetFuelReimbursementList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_FUEL_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetFuelReimbursementView(string employeeId, string requestId, string month, string year, string requestDate)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_FUEL_REMB_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request Id"] = requestId,
                ["Month"] = month,
                ["Year"] = year,
                ["Request Date"] = requestDate
            };

            return PostEncrypted(url, payload.ToString());
        }
        // Method for LIST
        public string GetAntenatalCheckupList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Antenatal_Check_up_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetAntenatalCheckupView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Antenatal_Check_up_View.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["REQUEST_ID"] = requestId
            };

            return PostEncrypted(url, payload.ToString());
        }
        // Method for LIST
        public string GetCleansingAllowanceList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CLEANSING_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetCleansingAllowanceView(string employeeId, string requestId, string quarter, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CLEANSING_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Quarter"] = quarter,
                ["Year"] = year
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for LIST
        public string GetEntertainmentList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_ENTERTAINMENT_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetEntertainmentView(string employeeId, string requestId, string month, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_ENTERTAINMENT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Month"] = month,
                ["Year"] = year
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for LIST
        public string GetStationeryList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_STATIONERY_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        // Method for VIEW
        public string GetStationeryView(string employeeId, string requestId, string requestDate, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_STATIONERY_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Request Date"] = requestDate,
                ["year"] = year
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetHealthCheckupList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_HELATHCHEECKUP_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetHealthCheckupView(
    string employeeId,
    string requestId,
    string year,
    string claimedFor)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_HELATHCHECKUP_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Year"] = year,
                ["Claimed For"] = claimedFor
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetTelephoneList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TELEPHONE_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetTelephoneView(
    string employeeId,
    string requestId,
    string month,
    string year,
    string phoneType)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TELEPHONE_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Month"] = month,
                ["Year"] = year,
                ["Phone Type"] = phoneType
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetBusinessAttireList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_BUSINESS_ATTIRE_list.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetBusinessAttireView(string employeeId, string requestId, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_BUSINESS_ATTIRE_VIEW.v1/";
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Year"] = year
            };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetElectricityList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_ELECTRICITY_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetElectricityView(string employeeId, string requestId, string month, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_ELECTRICITY_VIEW.v1/";
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Month"] = month,
                ["Year"] = year
            };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetScholarshipList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_SCHOLARSHIP_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetScholarshipView(string employeeId, string serialNo, string courseId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_SCHOLARSHIP_VIEW.v1/";
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Serial no."] = serialNo,
                ["Course id"] = courseId
            };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetMedicalAidView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_MEDICAL_AID.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }
        // TOP UP Methods
        public string GetTopUpList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_TOP_UP_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetTopUpView(string employeeId, string requestId, string appDate, string year)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_TOP_UP_VIEW.v1/";
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Application Date"] = appDate,
                ["Policy Year"] = year
            };
            return PostEncrypted(url, payload.ToString());
        }

        // CHILD CARE Methods
        public string GetChildCareList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_CHILD_CARE_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetChildCareView(string employeeId, string requestId, string reqDate, string year, string month)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_CHILD_CARE_VIEW.v1/";
            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Request Date"] = reqDate,
                ["Year"] = year,
                ["Month"] = month
            };
            return PostEncrypted(url, payload.ToString());
        }

        // CRECHE Methods
        public string GetCrecheList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_CRECHE_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetCrecheView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_Creche_VIEW.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId, ["Request ID"] = requestId };
            return PostEncrypted(url, payload.ToString());
        }

        // BRIEFCASE Methods
        public string GetBriefcaseList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_BRIEFCASE_LIST.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetBriefcaseView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"] + "PNB_BRIEFCASE_VIEW.v1/";
            var payload = new JObject { ["EMPLOYEE_ID"] = employeeId, ["Request ID"] = requestId };
            return PostEncrypted(url, payload.ToString());
        }

        public string GetCreditCardAddress(string employeeId, string deliveryAddress)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CC_ADDRESS_DATA.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Delivery Address"] = deliveryAddress
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string AddCreditCardRequest(JObject requestPayload)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CREDIT_CARD_ADD.v1/";

            return PostEncrypted(url, requestPayload.ToString());
        }

        public string GetFlatRequestList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Request_FLAT_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetFlatRequestView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_REQUEST_FLAT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string AddFlatRequest(
    string employeeId,
    string requestingForLocation,
    string locationName)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_REQUEST_FLAT_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Requesting For Location"] = requestingForLocation,
                ["Location Name"] = locationName
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetFlatLocationList()
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_REQUEST_FLAT_LOCATION_lIST.v1/";

            return GetEncrypted(url);
        }
        public string GetFlatLocationNameList(
    string location,
    string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_REQUEST_FLAT_LOCATION_NAME.v1/";

            var payload = new JObject
            {
                ["Location"] = location,
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetCreditCardDefaultValue(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CC_DEFAULT_VALUE.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string ApplyLeave(JObject payload)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_leave_applied.v1/";

            return PostEncrypted(url, payload.ToString());
        }
        public string GetAbsenceReasonList(string pinName, string gender)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Leave_absence_reason.v1/";

            var payload = new JObject
            {
                ["Pin Name"] = pinName,
                ["Gender"] = gender
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetLeaveApproverList(string oprid)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LEAVE_APPROVER_LIST.v1/";

            var payload = new JObject
            {
                ["OPRID"] = oprid
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string LeaveApproverAction(
    string employeeId,
    string requestId,
    string approverId,
    string comments,
    string action)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LEAVE_APPROVE.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId,
                ["Approver ID"] = approverId,
                ["Comments"] = comments,
                ["Action"] = action
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetSpanDetails(string employeeId, string encashmentDate, string spanBlock)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LFC_SPAN_DEATILS.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Encashment Date"] = encashmentDate,
                ["Span / Block"] = spanBlock
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetMedicalInsuranceView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Medical_insurance_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetPAFView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PAF_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetDematAccountView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_DEMAT_ACCOUNT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetComplianceMonitoringList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CMT_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetComplianceMonitoringView(string employeeId, string date)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CMT_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Date"] = date
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetPLEncashList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "pnb_pl_ENCASH_list.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetPLEncashView(string employeeId, string applicationId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PL_ENCASH_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Application ID"] = applicationId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string AddEmotionalState(string employeeId, string emotionalState)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_EMOTIONAL_STATE_ADD.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["How are you feeling today?"] = emotionalState
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetEmotionalStateView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_EMOTIONAL_STATE_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetAwardView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_AWARD_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetSportsSkillsView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SPORTS_SKILLS.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetInventoryView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_INVENTORY_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetGBPAView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_GBPA_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetUnionView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_UNION_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetTDSCalculationList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TDS_CALCULATION_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetTDSCalculationView(string employeeId, string budgetPeriod)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_TDS_CALCULATION.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["BUDGET_PERIOD"] = budgetPeriod
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetRelativeInBankView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_Relative_IN_BANK.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetPLIView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PLI_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetPhysicalHandicapView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_PHYSICAL_HANDICAP_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetJagritiView(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_JAGRITI_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }
        public string GetSabbaticalList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SABBTICAL_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetSabbaticalView(string employeeId, string requestId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_SABBTICAL_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Request ID"] = requestId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string AddCyberDrishtiRequest(
    string employeeId,
    string initialIndicator,
    string systemAffected,
    string likelyIncidentType,
    string incidentDescription,
    string businessHalted)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CYBER_Drishti.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Initial Indicator"] = initialIndicator,
                ["System Affected"] = systemAffected,
                ["Likely Incident Type(s)"] = likelyIncidentType,
                ["Incident Description"] = incidentDescription,
                ["Business Halted"] = businessHalted
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetCyberDrishtiList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CYBER_DRISTHI_LIST.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string GetCyberDrishtiView(string employeeId, string incidentId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_CYBER_DRISTHI_VIEW.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Incident ID"] = incidentId
            };

            return PostEncrypted(url, payload.ToString());
        }

        public string ApplyLeave(
    string employeeId,
    string pin,
    string beginDate,
    string endDate,
    string reason,
    string comments,
    string proposedArrangement,
    string officialAddressFlag,
    string leaveHQPermission,
    string address,
    string hqBeginDate,
    string hqEndDate,
    string leaveStationTime,
    string arrivingTime,
    string visitType,
    string foreignVisitId,
    string attachmentFileName,
    string attachmentFile
)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_leave_applied.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId,
                ["Pin_num"] = pin,
                ["bgn_dt"] = beginDate,
                ["end_dt"] = endDate,
                ["reason"] = reason,
                ["Comments"] = comments,
                ["proposed arrangment"] = proposedArrangement,
                ["Address As Per Official Record"] = officialAddressFlag,
                ["Permission to Leave Head Quarter"] = leaveHQPermission,
                ["Address"] = address,
                ["Leave Head Quarter Begin Date"] = hqBeginDate,
                ["Leave Head Quarter end date"] = hqEndDate,
                ["Leave Station Time"] = leaveStationTime,
                ["Arriving Station Time"] = arrivingTime,
                ["Visit Type"] = visitType,
                ["Foreign visit ID"] = foreignVisitId,
                ["Attachment File name"] = attachmentFileName,
                ["Attachment File"] = attachmentFile
            };

            return PostEncrypted(url, payload.ToString());
        }


        public string GetForeignVisitList(string employeeId)
        {
            string url = ConfigurationManager.AppSettings["HRMS_APP_BASE_URI"]
                         + "PNB_LEAVE_VISIT_API.v1/";

            var payload = new JObject
            {
                ["EMPLOYEE_ID"] = employeeId
            };

            return PostEncrypted(url, payload.ToString());
        }

    }



}